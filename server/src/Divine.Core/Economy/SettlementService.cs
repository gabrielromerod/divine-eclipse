using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Pays prizes and unclaimed funds, then closes the pot with one payout per player.</summary>
    internal sealed class SettlementService
    {
        private static readonly long[] PrizeWeights = { 70, 20, 10 };

        private readonly EconomyState _state;

        public SettlementService(EconomyState state) { _state = state; }

        /// <param name="placements">The top finishers in order, up to three.</param>
        public Settlement Settle(IReadOnlyList<string> placements)
        {
            List<string> eligible = _state.Eligible();
            if (eligible.Count == 0) throw new InvalidOperationException("NO_ELIGIBLE_RECIPIENTS");

            var entries = PrizeEntries(placements);
            entries.AddRange(UnclaimedEntries(Accounts.Contracts, eligible));
            entries.AddRange(UnclaimedEntries(Accounts.Loot, eligible));
            if (entries.Count > 0) _state.Post("settle:distribute", "settle_distribute", entries);

            Settlement result = PayEveryone();
            _state.AssertClosed();
            return result;
        }

        private List<LedgerEntry> PrizeEntries(IReadOnlyList<string> placements)
        {
            var entries = new List<LedgerEntry>();
            long fund = _state.Ledger.Balance(Accounts.Ascension);
            if (fund == 0 || placements.Count == 0) return entries;

            long[] weights = PrizeWeights.Take(Math.Min(3, placements.Count)).ToArray();
            long[] prizes = LargestRemainder.Split(fund, weights);
            for (int i = 0; i < prizes.Length; i++)
                if (prizes[i] > 0)
                    entries.Add(new LedgerEntry(Accounts.Ascension, Accounts.Earnings(placements[i]), prizes[i]));
            return entries;
        }

        private List<LedgerEntry> UnclaimedEntries(string bucket, List<string> eligible)
        {
            var entries = new List<LedgerEntry>();
            long left = _state.Ledger.Balance(bucket);
            if (left == 0) return entries;

            long[] shares = LargestRemainder.SplitEqually(left, eligible.Count);
            for (int i = 0; i < eligible.Count; i++)
                if (shares[i] > 0) entries.Add(new LedgerEntry(bucket, Accounts.Earnings(eligible[i]), shares[i]));
            return entries;
        }

        private Settlement PayEveryone()
        {
            var payouts = new Dictionary<string, long>();
            var entries = new List<LedgerEntry>();
            foreach (string player in _state.Players)
            {
                long total = 0;
                foreach (string account in new[] { Accounts.Earnings(player), Accounts.Armor(player), Accounts.Returned(player) })
                    total += Sweep(entries, account);
                payouts[player] = total;
            }
            long reserve = Sweep(entries, Accounts.Reserve);
            if (entries.Count > 0) _state.Post("settle:payout", "settle_payout", entries);
            return new Settlement(payouts, reserve);
        }

        private long Sweep(List<LedgerEntry> entries, string account)
        {
            long balance = _state.Ledger.Balance(account);
            if (balance > 0) entries.Add(new LedgerEntry(account, Accounts.External, balance));
            return balance > 0 ? balance : 0;
        }
    }
}
