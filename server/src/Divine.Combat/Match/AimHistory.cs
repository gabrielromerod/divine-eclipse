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

        public (GroundPoint aim,int target) Resolve(PracticeSession game,Fighter who,GroundPoint cursor,long observed,long now)
        {
            if (observed < 0 || observed > now) return (cursor,-1);
            long tick = Math.Max(now-Steps,observed);
            int n = (int)(tick % (Steps+1));
            if (_at[n] != tick) return (cursor,-1);
            int unit = -1;
            float best = game.Combat.formation;
            foreach (var target in game.Units)
            {
                if (!_seen[n,who.Id,target.Id] || !game.Rival(who,target) || !game.Sees(who,target)) continue;
                float score = cursor.Distance(_positions[n,target.Id]);
                if (score >= best || !game.Surface.Clear(who.position,target.position)) continue;
                best = score;
                unit = target.Id;
            }
            if (unit < 0) return (cursor,-1);
            var drift = game.Units[unit].position - _positions[n,unit];
            // A dash cannot drag a stale cursor across the arena.
            float cap = (now-tick)*game.Units[unit].Speed/MatchCombat.StepsPerSecond;
            return (cursor + (drift.Length > cap ? drift.Unit * cap : drift),unit);
        }
    }
}
