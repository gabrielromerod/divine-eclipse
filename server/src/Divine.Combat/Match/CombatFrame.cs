using System;
using System.Linq;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>The picture of a fight sent to one player: positions, health, cooldowns and new events.</summary>
    public static class CombatFrame
    {
        // Ordered, reliable WebSocket only. Each viewer needs an independent baseline
        // so concealment changes replace the entire row, including on reconnect.
        public sealed class Stream
        {
            internal object[] previous;
            internal int number;
        }

        public static object For(MatchCombat fight, Core.Match match, string wallet, long lastEvent, Stream stream = null)
        {
            var game = fight.Game;
            int mine = fight.IndexOf(wallet);
            var you = mine < 0 ? null : game.Units[mine];
            bool Visible(int id) => fight.VisibleTo(mine,id);
            bool Show(CombatEvent e) => (e.Unit < 0 || Visible(e.Unit)) && (e.Other < 0 || Visible(e.Other));
            var rows = game.Units.Select(u => Unit(u, Visible(u.Id), fight)).ToArray();
            bool delta = stream?.previous != null && stream.number % 40 != 0;
            bool reuseWorld = delta && stream.number % 4 != 0;
            var ack = fight.Net.InputAck ? fight.MoveAck(mine) : (-1, 0L);
            var cast = fight.Net.CastStatus ? game.CastOf(mine) : (0, CastState.None);
            var changed = delta ? rows.Where((row,i) => !row.Equals(stream.previous[i])).ToArray() : rows;
            if (stream != null) { stream.previous = rows; stream.number++; }
            return new
            {
                type = "Snapshot",
                step = fight.Steps,
                seconds = Math.Round(game.Clock.MatchSeconds, 2),
                zone = new { radius = Math.Round(game.Clock.Radius, 2), tier = game.Clock.Tier, rate = game.Clock.EclipseRate },
                delta, reuseWorld, units = changed,
                armor = Enumerable.Range(0, game.Units.Length).Select(i => Visible(i) ? Pieces(fight, match, i) : 0).ToArray(),
                shots = game.Impacts.Where(i => i.kind == ImpactType.Flight && Visible(i.owner.Id))
                    .Select(i => new { owner = i.owner.Id, slot = i.slot, x = R(i.position.x), z = R(i.position.z), dx = R(i.direction.x), dz = R(i.direction.z) }).ToArray(),
                you = you == null ? null : new
                {
                    unit = mine,
                    cooldowns = Enumerable.Range(0, 4).Select(i => R(you.Remaining(i))).ToArray(),
                    unlocked = Enumerable.Range(0, 4).Select(i => you.Xp.Unlocked(i)).ToArray(),
                    xp = you.Xp.Experience,
                    armorLeft = fight.ArmorLeft(wallet),
                    // Movement and cast confirmations are separate: a buffered cast is never rolled back by a movement ack.
                    ack = ack.Item1, held = ack.Item2, castId = cast.Item1, castState = (int)cast.Item2,
                    // Root, slow and haste as one factor, so local movement prediction keeps the server's pace.
                    pace = R(Pace(you)),
                },
                world = reuseWorld ? null : WorldFrame.For(fight, match, wallet),
                events = fight.Since(lastEvent).Where(Show).ToArray(),
            };
        }

        private static object Unit(Fighter u, bool visible, MatchCombat fight) => !visible ? (object)new { id = u.Id, hero = u.Hero, alive = u.Alive, masked = true } : new
        {
            id = u.Id, name = u.Name, hero = u.Hero, team = u.Team, alive = u.Alive,
            x = R(u.position.x), z = R(u.position.z), dx = R(u.direction.x), dz = R(u.direction.z),
            durability = u.Id < fight.Wallets.Count ? Durability(fight, u.Id) : 0,
            hp = R(u.hp), max = R(u.MaxHp), shield = R(u.shield), slot = u.slot, level = u.Xp.Level,
            hidden = u.Hidden, moving = u.moving,
        };

        /// <summary>How many of a champion's three armor pieces are still intact.</summary>
        internal static long Durability(MatchCombat fight, int unit) => fight.ArmorLeft(fight.Wallets[unit]).Sum();

        internal static int Pieces(MatchCombat fight, Core.Match match, int unit) => unit >= fight.Wallets.Count ? 0 :
            Enumerable.Range(0, 3).Count(p => match.Economy.PieceValue(fight.Wallets[unit], (Divine.Core.ArmorPiece)p) > 0);

        internal static float Pace(Fighter u)
        {
            float normal = u.Stats.speed * u.ground.speed;
            return normal > 0 ? u.Speed / normal : 1;
        }

        private static double R(float value) => Math.Round(value, 2);
    }
}
