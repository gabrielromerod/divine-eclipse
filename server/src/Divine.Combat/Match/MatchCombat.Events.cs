using System;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    public sealed partial class MatchCombat
    {
        private const double LastHitWindow = 10;
        private readonly List<CombatEvent> _events = new List<CombatEvent>();
        private long _eventCount;

        public IReadOnlyList<CombatEvent> Events => _events;

        /// <summary>Events the clients still need, newest last. Old ones are dropped after a few seconds.</summary>
        public IEnumerable<CombatEvent> Since(long n) => _events.Where(e => e.N > n);

        /// <summary>A world event (loot taken, altar tick, relic progress) the clients show as a message.</summary>
        private void Announce(string kind, int unit, long amount, GroundPoint point)
        {
            _events.Add(new CombatEvent(++_eventCount, kind, unit, -1, -1, amount, point.x, point.z));
        }

        private void Receive(Notice notice)
        {
            Remember(notice);
            _events.Add(new CombatEvent(++_eventCount, notice.kind.ToString(), notice.subject, notice.other,
                notice.slot, notice.amount, notice.point.x, notice.point.z));
            if (_events.Count > 400) _events.RemoveRange(0, _events.Count - 300);
            if (notice.kind == Signal.Defeat && notice.subject < _wallets.Count) Eliminated(notice);
        }

        private void Remember(Notice notice)
        {
            if (notice.kind != Signal.Damage || notice.other < 0 || notice.other >= _wallets.Count) return;
            if (notice.subject < _wallets.Count) _lastDamager[notice.subject] = (notice.other, Game.Clock.MatchSeconds);
            if (notice.slot >= -1) _dealt[notice.other] += notice.amount;
        }

        private void Eliminated(Notice notice)
        {
            string victim = _wallets[notice.subject];
            // Once the match has a winner or has not reached combat, deaths no longer move money.
            if (_match.State != Core.MatchState.Combat && _match.State != Core.MatchState.SuddenDeath) return;
            if (!_match.Alive.Contains(victim)) return;
            int by = notice.other >= 0 && notice.other < _wallets.Count ? notice.other : RecentDamager(notice.subject);
            string killer = by >= 0 && by != notice.subject ? _wallets[by] : null;
            _match.Eliminate(victim, killer);
        }

        // Rule G9: a death with no attacker credits the last player to damage the victim within 10 s.
        private int RecentDamager(int unit) =>
            _lastDamager.TryGetValue(unit, out var hit) && Game.Clock.MatchSeconds - hit.at <= LastHitWindow ? hit.by : -1;

        /// <summary>Rule G10: at the time limit, survivors rank by the damage they dealt.</summary>
        private void SettleTie()
        {
            var order = _match.Alive.OrderByDescending(w => _dealt[IndexOf(w)]).ToList();
            _match.SetTiebreak(order);
        }
    }

    public sealed record CombatEvent(long N, string Kind, int Unit, int Other, int Slot, float Amount, float X, float Z);
}
