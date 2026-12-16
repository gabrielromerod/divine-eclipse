using System.Collections.Generic;
using Divine.Core;

namespace Divine.Fakes
{
    /// <summary>
    /// In-memory ledger. It imitates the real one: repeated event IDs are ignored,
    /// events apply all or nothing, and no account except external can go negative.
    /// </summary>
    public sealed class InMemoryLedger : ILedgerPort
    {
        private readonly Dictionary<string, long> _balances = new Dictionary<string, long>();
        private readonly HashSet<string> _seen = new HashSet<string>();
        private readonly List<LedgerEvent> _events = new List<LedgerEvent>();

        public IReadOnlyList<LedgerEvent> Events => _events;

        public long Balance(string account) =>
            _balances.TryGetValue(account, out var value) ? value : 0;

        public IReadOnlyDictionary<string, long> Snapshot() =>
            new Dictionary<string, long>(_balances);

        public ApplyResult Apply(LedgerEvent ledgerEvent)
        {
            if (_seen.Contains(ledgerEvent.EventId))
                return new ApplyResult(ApplyStatus.Duplicate);

            var trial = new Dictionary<string, long>(_balances);
            foreach (var entry in ledgerEvent.Entries)
            {
                if (entry.Amount <= 0)
                    return new ApplyResult(ApplyStatus.Rejected, "Amount must be positive.");
                if (entry.From == entry.To)
                    return new ApplyResult(ApplyStatus.Rejected, "Same account on both sides.");
                trial[entry.From] = Get(trial, entry.From) - entry.Amount;
                trial[entry.To] = Get(trial, entry.To) + entry.Amount;
            }

            foreach (var pair in trial)
            {
                if (pair.Key != Accounts.External && pair.Value < 0)
                    return new ApplyResult(ApplyStatus.Rejected, "Insufficient funds in " + pair.Key + ".");
            }

            _balances.Clear();
            foreach (var pair in trial) _balances[pair.Key] = pair.Value;
            _seen.Add(ledgerEvent.EventId);
            _events.Add(ledgerEvent);
            return new ApplyResult(ApplyStatus.Applied);
        }

        private static long Get(Dictionary<string, long> map, string key) =>
            map.TryGetValue(key, out var v) ? v : 0;
    }
}
