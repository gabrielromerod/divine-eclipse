using System;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>Compensate aim on an observed target. Physics, range, concealment and cooldowns always run at the current tick.</summary>
    public sealed class AimHistory
    {
        public const int LimitMs = 200;
        public const int Steps = MatchCombat.StepsPerSecond * LimitMs / 1000;
        private readonly GroundPoint[,] _positions;
        private readonly bool[,,] _seen;
        private readonly long[] _at = new long[Steps+1];

        /// <summary>Requests whose observed tick was older than the window and had to be clamped.</summary>
        public long Clamped { get; private set; }

        public AimHistory(PracticeSession game)
        {
            _positions = new GroundPoint[Steps+1,game.Units.Length];
            _seen = new bool[Steps+1,game.Population,game.Units.Length];
            Array.Fill(_at,-1L);
        }

        public void Save(PracticeSession game,long step)
        {
            int n = (int)(step % (Steps+1));
            _at[n] = step;
            foreach (var target in game.Units)
            {
                _positions[n,target.Id] = target.position;
                for (int i=0; i<game.Population; i++) _seen[n,i,target.Id] = game.Sees(game.Units[i],target);
            }
        }

        /// <param name="hint">The unit the client says it aimed at. Used only when every check the cursor search makes also passes for it.</param>
        /// <param name="fraction">Thousandths of a step past <paramref name="observed"/> that the client was rendering.</param>
        public (GroundPoint aim,int target) Resolve(PracticeSession game,Fighter who,GroundPoint cursor,long observed,long now,
            int hint = -1,int fraction = 0)
        {
            if (observed < 0 || observed > now) return (cursor,-1);
            long tick = Math.Max(now-Steps,observed);
            if (tick != observed) { Clamped++; fraction = 0; }
            int n = (int)(tick % (Steps+1));
            if (_at[n] != tick) return (cursor,-1);
            int next = (int)((tick+1) % (Steps+1));
            float blend = tick < now && _at[next] == tick+1 ? Math.Clamp(fraction,0,999)/1000f : 0;
            GroundPoint Seen(int id) => blend > 0 ? _positions[n,id]+(_positions[next,id]-_positions[n,id])*blend : _positions[n,id];
            // Visible to this player then and now, a rival, and reachable in a straight line.
            bool Valid(Fighter target) => _seen[n,who.Id,target.Id] &&
                (blend == 0 || _seen[next,who.Id,target.Id]) && game.Rival(who,target) && game.Sees(who,target);
            int unit = -1;
            float best = game.Combat.formation;
            if (hint >= 0 && hint < game.Units.Length && hint != who.Id && Valid(game.Units[hint]) &&
                cursor.Distance(Seen(hint)) < best && game.Surface.Clear(who.position,game.Units[hint].position)) unit = hint;
            else foreach (var target in game.Units)
            {
                if (!Valid(target)) continue;
                float score = cursor.Distance(Seen(target.Id));
                if (score >= best || !game.Surface.Clear(who.position,target.position)) continue;
                best = score;
                unit = target.Id;
            }
            if (unit < 0) return (cursor,-1);
            var drift = game.Units[unit].position - Seen(unit);
            // A dash cannot drag a stale cursor across the arena.
            float cap = (now-tick)*game.Units[unit].Speed/MatchCombat.StepsPerSecond;
            return (cursor + (drift.Length > cap ? drift.Unit * cap : drift),unit);
        }
    }
}
