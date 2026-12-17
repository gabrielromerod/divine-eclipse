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

        private readonly int[] _kills;
        private readonly Dictionary<string, string> _defeats = new Dictionary<string, string>();
        private bool _inStep;

        private void Remember(Notice notice)
        {
            if (notice.kind != Signal.Damage || notice.other < 0 || notice.other >= _wallets.Count ||
                notice.subject >= _wallets.Count || notice.subject == notice.other) return;
            _world.Hit(notice.subject);
            _lastDamager[notice.subject] = (notice.other, Game.Clock.Now);
            _dealt[notice.other] += notice.amount;
        }

        private void Eliminated(Notice notice)
        {
            string victim = _wallets[notice.subject];
            if (_match.State != Core.MatchState.Combat && _match.State != Core.MatchState.SuddenDeath) return;
            if (!_match.Alive.Contains(victim)) return;
            int by = notice.other >= 0 && notice.other < _wallets.Count && notice.other != notice.subject
                ? notice.other : RecentDamager(notice.subject);
            string killer = by >= 0 && !_match.HasAbandoned(_wallets[by]) ? _wallets[by] : null;
            if (killer != null) _kills[by]++;
            _defeats[victim] = killer;
            if (!_inStep) ResolveDeaths();
        }

        private void ResolveDeaths()
        {
            if (_defeats.Count == 0) return;
            _match.EliminateTogether(_defeats, wallet => _dealt[IndexOf(wallet)]);
            _defeats.Clear();
        }

        private int RecentDamager(int unit) =>
            _lastDamager.TryGetValue(unit, out var hit) && Game.Clock.Now - hit.at <= LastHitWindow ? hit.by : -1;

        private void SettleTie()
        {
            var ranked = _match.Alive.Select(w => IndexOf(w))
                .GroupBy(i => (health: (double)Game.Units[i].hp / Game.Units[i].MaxHp, damage: _dealt[i], kills: _kills[i]))
                .OrderByDescending(g => g.Key.health).ThenByDescending(g => g.Key.damage).ThenByDescending(g => g.Key.kills);
            var order = new List<string>();
            foreach (var group in ranked)
            {
                int top = group.First();
                foreach (int i in group)
                {
                    order.Add(_wallets[i]);
                    if (i != top) _match.Tie(_wallets[top], _wallets[i]);
                }
            }
            _match.SetTiebreak(order);
        }
    }

    public sealed record CombatEvent(long N, string Kind, int Unit, int Other, int Slot, float Amount, float X, float Z);
}
