using System;
using System.Text.RegularExpressions;
using DivineEclipse.Arena;
using DivineEclipse.Net;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DivineEclipse.Match
{
    /// <summary>
    /// Connects the arena view to the server. It sends what the player asks for, applies every
    /// snapshot to the mirror session and keeps the money HUD current. It decides nothing itself.
    /// </summary>
    public sealed class MatchLink : IMatchLink
    {
        readonly MatchSocket socket;
        readonly PracticeSession game;
        readonly SnapshotMirror mirror;
        readonly MatchHud hud;
        readonly string wallet;
        double serverSeconds;
        float receivedAt, nextInput, nextAttack;
        long earnings, armor, lastEvent, step = -1;
        long[] pieces;
        GroundPoint lastSteer;

        public MatchLink(MatchSocket socket, PracticeSession game, SnapshotMirror mirror, Func<Action<long>, MatchHud> hud, string wallet)
        {
            this.socket = socket; this.game = game; this.mirror = mirror; this.wallet = wallet;
            this.hud = hud(Forge);
        }

        public void Advance(float dt)
        {
            while (socket.TryRead(out string raw))
            {
                // A malformed message must never stop the arena from updating.
                try { Handle(raw); }
                catch (Exception error) { Debug.LogException(error); }
            }
            if (socket.Failure != null) { hud.Say(Words.T("screen.Offline")); hud.Lost(Quit); }
            SyncClock();
            mirror.Smooth(dt);
            hud.Money(earnings, armor, pieces);
        }

        void Handle(string raw)
        {
            string type = JsonUtility.FromJson<Typed>(raw).type;
            switch (type)
            {
                case "Snapshot": Frame(JsonUtility.FromJson<SnapshotMessage>(raw)); break;
                case "Welcome": var w = JsonUtility.FromJson<WelcomeMessage>(raw); earnings = w.earnings; armor = w.armor; break;
                case "BalanceChanged": var b = JsonUtility.FromJson<BalanceMessage>(raw); earnings = b.earnings; armor = b.armor; break;
                case "PhaseChanged": var phase="phase."+JsonUtility.FromJson<PhaseMessage>(raw).state;
                    if(Words.Has(phase))hud.Say(Words.T(phase));
                    break;
                case "Error": hud.Say(Words.Describe(JsonUtility.FromJson<Typed>(raw).code)); break;
                case "MatchEnded": Ended(raw); break;
            }
        }

        public int Frames { get; private set; }
        public string Problem => socket.Failure + " received=" + socket.Received + " state=" + socket.State;
        public double ServerSeconds => serverSeconds;

        void Frame(SnapshotMessage frame)
        {
            Frames++;
            step = frame.step;
            mirror.Apply(frame);
            serverSeconds = frame.seconds;
            receivedAt = Time.realtimeSinceStartup;
            if (frame.you?.armorLeft != null) pieces = frame.you.armorLeft;
            WorldMirror.Apply(game, frame.world);
            hud.AtShop(frame.world != null && frame.world.atShop);
            WorldMirror.Armor(game, mirror, frame.armor);
            hud.Goal(WorldMirror.Goal(frame.world));
            foreach (var row in frame.events)
            {
                if (row.n <= lastEvent) continue;
                lastEvent = row.n;
                string line = WorldMirror.Say(row.kind, (long)row.amount);
                if (line != null) { if (row.unit < 0 || (frame.you != null && row.unit == frame.you.unit)) hud.Say(line); }
                else mirror.Replay(row);
            }
        }

        // The mirror clock follows the server's, so effects, weather and the zone line up.
        void SyncClock()
        {
            if (serverSeconds <= 0) return;
            if (serverSeconds >= game.Climate.preparation && !game.Clock.Combat) game.Skip();
            double target = serverSeconds + (Time.realtimeSinceStartup - receivedAt);
            int ticks = Mathf.Min(120, (int)((target - game.Clock.MatchSeconds) * game.Climate.ticksPerSecond));
            for (int i = 0; i < ticks; i++) game.Clock.Advance();
        }

        void Ended(string raw)
        {
            var standings = JsonUtility.FromJson<EndedMessage>(raw).result.standings;
            var paid = Regex.Match(raw, "\"" + Regex.Escape(wallet) + "\":(\\d+)");
            hud.End(wallet, standings, paid.Success ? long.Parse(paid.Groups[1].Value) : 0, Quit);
        }

        void Forge(long amount) =>
            socket.Send("{\"type\":\"ForgeStart\",\"purchaseId\":\"" + Guid.NewGuid().ToString("N") + "\",\"amount\":" + amount + "}");

        public void Steer(GroundPoint direction)
        {
            if (Time.unscaledTime < nextInput || (direction - lastSteer).Norm2 < .0004f) return;
            nextInput = Time.unscaledTime + .066f;
            lastSteer = direction;
            socket.Send("{\"type\":\"Input\",\"mx\":" + F(direction.x) + ",\"mz\":" + F(direction.z) + "}");
        }

        public void Attack(GroundPoint aim)
        {
            if (Time.unscaledTime < nextAttack) return;
            nextAttack = Time.unscaledTime + .12f;
            socket.Send("{\"type\":\"Attack\",\"tick\":" + step + ",\"x\":" + F(aim.x) + ",\"z\":" + F(aim.z) + "}");
        }

        public void Ability(int slot, GroundPoint aim, bool assist) =>
            socket.Send("{\"type\":\"Ability\",\"tick\":" + step + ",\"slot\":" + slot + ",\"x\":" + F(aim.x) + ",\"z\":" + F(aim.z) +
                        ",\"assist\":" + (assist ? "true" : "false") + "}");

        public void Quit()
        {
            socket.Dispose();
            SceneManager.LoadScene("Menu");
        }

        static string F(float value) => value.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
    }
}
