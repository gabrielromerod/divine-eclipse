using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>
    /// Verified server failure with nothing settled. Every ticket and every armor stake returns
    /// in full, and provisional credits are void. No reserve is charged.
    /// </summary>
    internal sealed class CancellationService
    {
        private readonly EconomyState _state;

        public CancellationService(EconomyState state) { _state = state; }

        public Settlement Cancel()
        {
            var payouts = new Dictionary<string, long>();
            foreach (string player in _state.Players)
                payouts[player] = Lamports.Ticket + _state.Stake[player];

            var entries = new List<LedgerEntry>();
            foreach (var pair in _state.Ledger.Snapshot())
                if (pair.Key != Accounts.External && pair.Value > 0)
                    entries.Add(new LedgerEntry(pair.Key, Accounts.External, pair.Value));
            if (entries.Count > 0) _state.Post("cancel", "cancel", entries);

            _state.AssertClosed();
            return new Settlement(payouts, 0);
        }
    }
}
