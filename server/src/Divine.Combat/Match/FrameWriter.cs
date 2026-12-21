using System;
using System.Linq;
using System.Text.Json;

namespace Divine.Combat
{
    /// <summary>
    /// Protocol 2 of the fight picture. It carries the same facts as CombatFrame, written straight to
    /// UTF-8 and limited to what changed for this viewer. Concealment is still decided per viewer.
    /// </summary>
    public static class FrameWriter
    {
        /// <summary>What one viewer already holds. A reconnect starts a new one, so nothing stale survives.</summary>
        public sealed class Baseline
        {
            internal UnitState[] Units;
            internal int Number;
            internal int[] Armor;
            internal long[] ArmorLeft;
            internal byte[] World;
            internal double Radius = -1, Rate = -1;
            internal int Tier = -1;
            internal readonly double[] Ready = { -1, -1, -1, -1 };
        }

        public static void Write(Utf8JsonWriter w, MatchCombat fight, Core.Match match, string wallet, long lastEvent, Baseline b)
        {
            var game = fight.Game;
            int mine = fight.IndexOf(wallet);
            var shared = fight.Rows();
            // Every fortieth frame is whole, as in the first protocol, so a client can never drift for long.
            bool full = b.Units == null || b.Number % 40 == 0;
            bool world = b.Number % 4 == 0;
            b.Number++;
            b.Units ??= new UnitState[shared.Length];
            w.WriteStartObject();
            w.WriteString("type", "Snapshot");
            w.WriteNumber("v", 2);
            w.WriteNumber("step", fight.Steps);
            w.WriteNumber("seconds", Math.Round(game.Clock.MatchSeconds, 2));
            w.WriteBoolean("delta", !full);
            double radius = Math.Round(game.Clock.Radius, 2), rate = game.Clock.EclipseRate;
            if (full || radius != b.Radius || rate != b.Rate || game.Clock.Tier != b.Tier)
            {
                w.WriteStartObject("zone");
                w.WriteNumber("radius", b.Radius = radius); w.WriteNumber("tier", b.Tier = game.Clock.Tier); w.WriteNumber("rate", b.Rate = rate);
                w.WriteEndObject();
            }
            w.WriteStartArray("units");
            for (int i = 0; i < shared.Length; i++)
            {
                var now = fight.VisibleTo(mine, i) ? shared[i] : shared[i].Concealed();
                int f = full ? (now.Mask ? UnitState.Masked : UnitState.Everything) : now.Changes(b.Units[i]);
                b.Units[i] = now;
                if (f != 0) now.Write(w, i, f);
            }
            w.WriteEndArray();
            var armor = Enumerable.Range(0, shared.Length).Select(i => fight.VisibleTo(mine, i) ? CombatFrame.Pieces(fight, match, i) : 0).ToArray();
            if (full || !armor.AsSpan().SequenceEqual(b.Armor))
            {
                w.WriteStartArray("armor");
                foreach (int pieces in b.Armor = armor) w.WriteNumberValue(pieces);
                w.WriteEndArray();
            }
            if (mine >= 0) You(w, fight, wallet, mine, full, b);
            byte[] seen = world ? JsonSerializer.SerializeToUtf8Bytes(WorldFrame.For(fight, match, wallet), JsonSerializerOptions.Web) : null;
            bool sendWorld = seen != null && (full || b.World == null || !seen.AsSpan().SequenceEqual(b.World));
            w.WriteBoolean("reuseWorld", !sendWorld);
            if (sendWorld) { w.WritePropertyName("world"); w.WriteRawValue(b.World = seen); }
            bool any = false;
            foreach (var e in fight.Events)
            {
                if (e.N <= lastEvent || (e.Unit >= 0 && !fight.VisibleTo(mine, e.Unit)) || (e.Other >= 0 && !fight.VisibleTo(mine, e.Other))) continue;
                if (!any) { w.WriteStartArray("events"); any = true; }
                w.WriteStartObject();
                w.WriteNumber("n", e.N); w.WriteString("kind", e.Kind); w.WriteNumber("unit", e.Unit); w.WriteNumber("other", e.Other);
                w.WriteNumber("slot", e.Slot); w.WriteNumber("amount", e.Amount); w.WriteNumber("x", Math.Round(e.X, 2)); w.WriteNumber("z", Math.Round(e.Z, 2));
                w.WriteEndObject();
            }
            if (any) w.WriteEndArray();
            w.WriteEndObject();
            w.Flush();
        }

        private static void You(Utf8JsonWriter w, MatchCombat fight, string wallet, int mine, bool full, Baseline b)
        {
            var you = fight.Game.Units[mine];
            var ack = fight.Net.InputAck ? fight.MoveAck(mine) : (-1, 0L);
            var cast = fight.Net.CastStatus ? fight.Game.CastOf(mine) : (0, DivineEclipse.Arena.CastState.None);
            w.WriteStartObject("you");
            w.WriteNumber("unit", mine); w.WriteNumber("xp", you.Xp.Experience);
            w.WriteNumber("ack", ack.Item1); w.WriteNumber("held", ack.Item2);
            w.WriteNumber("castId", cast.Item1); w.WriteNumber("castState", (int)cast.Item2);
            w.WriteNumber("pace", Math.Round(CombatFrame.Pace(you), 2));
            // A cooldown counts down on the client's synchronized clock, so it is sent only when its end moves.
            bool cooling = full;
            for (int i = 0; i < 4; i++) { cooling |= you.ready[i] != b.Ready[i]; b.Ready[i] = you.ready[i]; }
            if (cooling)
            {
                w.WriteStartArray("cooldowns");
                for (int i = 0; i < 4; i++) w.WriteNumberValue(Math.Round(you.Remaining(i), 2));
                w.WriteEndArray();
            }
            long[] left = fight.ArmorLeft(wallet);
            if (full || !left.AsSpan().SequenceEqual(b.ArmorLeft))
            {
                w.WriteStartArray("armorLeft");
                foreach (long piece in b.ArmorLeft = left) w.WriteNumberValue(piece);
                w.WriteEndArray();
            }
            w.WriteEndObject();
        }
    }
}
