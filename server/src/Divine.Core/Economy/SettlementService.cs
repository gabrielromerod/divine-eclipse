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
        public Settlement Settle(IReadOnlyList<string> placements, Func<string, int>? place = null)
        {
            List<string> eligible = _state.Eligible();
            if (eligible.Count == 0) return EveryoneLeft();

            var entries = PrizeEntries(placements, place);
            entries.AddRange(UnclaimedEntries(Accounts.Contracts, eligible));
            entries.AddRange(UnclaimedEntries(Accounts.Loot, eligible));
            if (entries.Count > 0) _state.Post("settle:distribute", "settle_distribute", entries);

            Settlement result = PayEveryone();
            _state.AssertClosed();
            return result;
        }

        private List<LedgerEntry> PrizeEntries(IReadOnlyList<string> placements, Func<string, int>? place)
        {
            var entries = new List<LedgerEntry>();
            long fund = _state.Ledger.Balance(Accounts.Ascension);
            if (fund == 0 || placements.Count == 0) return entries;

            long[] weights = PrizeWeights.Take(Math.Min(3, placements.Count)).ToArray();
            long[] prizes = LargestRemainder.Split(fund, weights);
            int offset = 0;
            while (offset < prizes.Length)
            {
                int end = offset + 1;
                while (place != null && end < placements.Count && place(placements[end]) == place(placements[offset])) end++;
                long pool = prizes.Skip(offset).Take(end - offset).Sum();
                var shares = LargestRemainder.SplitEqually(pool, end - offset);
                for (int i = offset; i < end; i++)
                    if (shares[i - offset] > 0)
                        entries.Add(new LedgerEntry(Accounts.Ascension, Accounts.Earnings(placements[i]), shares[i - offset]));
                offset = end;
            }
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

        // Each intact stake was already set aside under returned:<wallet>. Pool everything else.
        private Settlement EveryoneLeft()
        {
            var entries = new List<LedgerEntry>();
            long total = 0;
            var protectedAccounts = new HashSet<string>(_state.Players.Select(Accounts.Returned));
            foreach (var pair in _state.Ledger.Snapshot().OrderBy(p => p.Key, StringComparer.Ordinal))
            {
                if (pair.Key == Accounts.External || protectedAccounts.Contains(pair.Key) || pair.Value <= 0) continue;
                if (pair.Key != Accounts.Pot) entries.Add(new LedgerEntry(pair.Key, Accounts.Pot, pair.Value));
                total += pair.Value;
            }
            long[] weights = _state.Players.Select(p => Usdc.Ticket + _state.Stake[p]).ToArray();
            var refunds = LargestRemainder.Split(total, weights);
            for (int i = 0; i < refunds.Length; i++)
                if (refunds[i] > 0) entries.Add(new LedgerEntry(Accounts.Pot, Accounts.Returned(_state.Players[i]), refunds[i]));
            _state.Post("settle:all-abandoned", "refund_all_abandoned", entries);
            var result = PayEveryone();
            _state.AssertClosed();
            return result;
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
