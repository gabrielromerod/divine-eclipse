using System;
using DivineEclipse.Arena;
using DivineEclipse.Net;

namespace DivineEclipse.Match
{
    /// <summary>What the prediction layer needs from the connection. The live backend implements it.</summary>
    public interface INetFeed
    {
        float PingMs { get; }
        float RttMs { get; }
        float RttJitterMs { get; }
        NetRow Net { get; }
        bool PredictMovement { get; }
        bool PredictAbilities { get; }
        bool AdaptiveInterpolation { get; }
        int MoveSeq { get; }
        GroundPoint MoveAxis { get; }
        void Input(GroundPoint axis);
        void Cast(int slot, GroundPoint aim, bool assist, long tick, int fraction = 0, int target = -1, int id = 0);
    }

    /// <summary>
    /// Joins the mirror, the cast prediction and the connection for one networked match. It sends what
    /// the player asks for, shows it at once and lets the server's answer stand. It awards nothing.
    /// </summary>
    public sealed class PredictedLink
    {
        public readonly PracticeSession Game;
        public readonly SnapshotMirror Mirror;
        public readonly CastPrediction Casts;
        readonly INetFeed feed;
        double stamp, nextAttack;

        public SnapshotMessage Received { get; private set; }

        /// <summary>
        /// Press to the first thing the player sees, and press to the server's own Start. Prediction
        /// shortens the first. Only the network can shorten the second.
        /// </summary>
        public float FeltMs { get; private set; }
        public float ConfirmMs { get; private set; }
        double pressed = -1, posed = -1;

        void Press(double now, bool predicted)
        {
            if (pressed < 0 || now - pressed > 2) pressed = now;
            if (predicted) posed = now;
        }

        static float Blend(float old, double seconds) => old <= 0 ? (float)(seconds * 1000) : old + ((float)(seconds * 1000) - old) * .3f;

        public PredictedLink(PracticeSession game, SnapshotMirror mirror, INetFeed feed)
        {
            Game = game; Mirror = mirror; this.feed = feed;
            Casts = new CastPrediction(game);
        }

        /// <summary>Apply one snapshot. Call for every frame in arrival order.</summary>
        public void Take(SnapshotMessage frame, double now)
        {
            Received = frame; stamp = now;
            Mirror.Now = now;
            Mirror.ExactReplay = feed.PredictMovement && feed.Net.ack;
            Mirror.Adaptive = feed.AdaptiveInterpolation;
            if (frame.seconds >= Game.Climate.preparation && !Game.Clock.Combat) Game.Skip();
            SyncTime(frame.seconds);
            Mirror.Apply(frame, feed.PingMs);
        }

        /// <summary>An older frame of a burst: interpolation samples only.</summary>
        public void Sample(SnapshotMessage frame, double now) { Mirror.Now = now; Mirror.Sample(frame); }

        public void Smooth(float dt, double now)
        {
            if (Received == null) return;
            // The predicted pose is on screen with this frame.
            if (posed >= 0) { FeltMs = Blend(FeltMs, Math.Max(now - posed, dt)); posed = -1; }
            Mirror.Now = now;
            SyncTime(Received.seconds + Math.Min(.3, now - stamp));
            Mirror.Smooth(dt);
        }

        void SyncTime(double time)
        {
            var target = Math.Min(time, Game.Clock.DurationSeconds);
            while (!Game.Clock.Finished && target - Game.Clock.MatchSeconds + .00001 >= Game.Clock.Step)
                Game.Clock.Advance();
        }

        /// <summary>True when a prediction already showed this Start or Release, so it must not play again.</summary>
        public bool Shown(EventRow item, double now)
        {
            if (item.unit < 0 || Mirror.Local(item.unit) != 0 || !Enum.TryParse(item.kind, out Signal kind)) return false;
            bool shown = Casts.Enabled && Casts.Absorb(kind, item.slot, now);
            if (kind == Signal.Start && pressed >= 0)
            {
                ConfirmMs = Blend(ConfirmMs, now - pressed);
                // Without a prediction the server's Start is also the first thing the player sees.
                if (!shown) FeltMs = Blend(FeltMs, now - pressed);
                pressed = -1;
            }
            return shown;
        }

        /// <summary>After this frame's events: read the cast status and advance the local windup.</summary>
        public void Settle(double now)
        {
            Casts.Enabled = feed.PredictAbilities && feed.Net.casts;
            Casts.Lead = feed.RttMs * .001f;
            Casts.Jitter = Math.Max(feed.RttJitterMs * .001f, Mirror.Net.Jitter);
            Casts.BufferSteps = feed.Net.buffer; Casts.Pace = Mirror.Pace;
            // Cast answers have their own fields. A movement acknowledgment never settles a cast.
            if (Received?.you != null) Casts.Status(Received.you.castId, (CastState)Received.you.castState, now);
            // A refused request has no Start. Its press must not be timed against a later cast.
            if (Received?.you != null && Received.you.castId == Casts.LastId && (CastState)Received.you.castState == CastState.Rejected) pressed = -1;
            Casts.Advance(now, Mirror.Moved);
        }

        public void Steer(GroundPoint axis)
        {
            feed.Input(axis);
            // Predict with the direction the server was actually sent, tagged with its sequence.
            if (Mirror.ExactReplay) Mirror.Steer(feed.MoveAxis, feed.MoveSeq);
            else Mirror.Steer(axis);
        }

        int Hint(int local) => local < 0 || !feed.Net.target ? -1 : Mirror.Server(local);

        public void Attack(GroundPoint at, int target, double now)
        {
            if (!Casts.Enabled)
            {
                if (now < nextAttack) return;
                nextAttack = now + .12;
                Press(now, false);
                feed.Cast(0, at, true, Mirror.AimStep, Mirror.AimFraction, Hint(target));
                return;
            }
            // A held attack waits for its cooldown instead of resending eight times a second.
            if (!Casts.Timely(0, now)) return;
            var point = at;
            int id = Casts.Begin(0, ref point, true, target, now, out int locked);
            if (id == 0 && now < nextAttack) return;
            nextAttack = now + .12;
            Press(now, id != 0);
            feed.Cast(0, at, true, Mirror.AimStep, Mirror.AimFraction, Hint(locked >= 0 ? locked : target), id != 0 ? id : Casts.Unpredicted());
        }

        public void Ability(int slot, GroundPoint at, bool assist, double now)
        {
            int id = 0, locked = -1;
            if (Casts.Enabled)
            {
                var point = at;
                id = Casts.Begin(slot, ref point, assist, -1, now, out locked);
                Press(now, id != 0);
                // Sent even when nothing was predicted: the server sees a fresher arena than this client.
                if (id == 0) id = Casts.Unpredicted();
            }
            else Press(now, false);
            feed.Cast(slot, at, assist, Mirror.AimStep, Mirror.AimFraction, Hint(locked), id);
        }
    }
}
