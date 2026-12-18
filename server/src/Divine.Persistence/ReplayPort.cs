using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>No replay may collect a ticket, pay a wallet or alter the stored economic history.</summary>
    public sealed class ReplayPort(ILedgerPort ledger, ICustodyPort custody) : ILedgerPort, ICustodyPort
    {
        private readonly Dictionary<string, long> _balances = new();
        private readonly List<LedgerEvent> _events = new();
        private readonly HashSet<string> _seen = new();
        private bool _live;

        public CollectStatus Collect(string id, string player, long amount) =>
            _live ? custody.Collect(id, player, amount) : CollectStatus.AlreadyCollected;

        public void Pay(string id, string player, long amount)
        {
            if (!_live) throw new InvalidOperationException("PAYOUT_DURING_REPLAY");
            custody.Pay(id, player, amount);
        }

        public long WalletBalance(string player) => _live ? custody.WalletBalance(player) : 0;

        public long Balance(string account) => _live ? ledger.Balance(account) : _balances.GetValueOrDefault(account);
        public IReadOnlyList<LedgerEvent> Events => _live ? ledger.Events : _events;
        public IReadOnlyDictionary<string, long> Snapshot() => _live ? ledger.Snapshot() : _balances;

        public ApplyResult Apply(LedgerEvent e)
        {
            if (_live) return ledger.Apply(e);
            if (!_seen.Add(e.EventId)) return new ApplyResult(ApplyStatus.Duplicate);
            foreach (var move in e.Entries)
            {
                _balances[move.From] = checked(Balance(move.From) - move.Amount);
                _balances[move.To] = checked(Balance(move.To) + move.Amount);
            }
            _events.Add(e);
            return new ApplyResult(ApplyStatus.Applied);
        }

        public void Verify()
        {
            var original = ledger.Events;
            if (original.Count != _events.Count) throw new InvalidOperationException("REPLAY_EVENT_COUNT");
            for (int i = 0; i < _events.Count; i++)
            {
                var a = original[i];
                var b = _events[i];
                if (a.EventId != b.EventId || a.Type != b.Type ||
                    !a.Entries.Select(x => (x.From, x.To, x.Amount)).SequenceEqual(b.Entries.Select(x => (x.From, x.To, x.Amount))))
                    throw new InvalidOperationException("REPLAY_EVENT_MISMATCH_" + i);
            }
            var saved = ledger.Snapshot();
            if (_balances.Count != saved.Count || _balances.Any(p => !saved.TryGetValue(p.Key, out var v) || v != p.Value))
                throw new InvalidOperationException("REPLAY_BALANCE_MISMATCH");
        }

        public void Activate()
        {
            _live = true;
            _balances.Clear();
            _events.Clear();
            _seen.Clear();
        }
    }
}
