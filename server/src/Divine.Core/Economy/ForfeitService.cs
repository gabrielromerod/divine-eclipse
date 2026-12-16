using System;
using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>
    /// Abandonment. The player keeps intact armor up to the original stake. Earnings and any armor
    /// value above the stake are split equally among players who did not abandon.
    /// </summary>
    internal sealed class ForfeitService
    {
        private readonly EconomyState _state;

        public ForfeitService(EconomyState state) { _state = state; }

        public void Forfeit(string player)
        {
            if (_state.Abandoned.Contains(player)) return;

            List<string> recipients = _state.Eligible(except: player);
            if (recipients.Count == 0) throw new InvalidOperationException("NO_ELIGIBLE_RECIPIENTS");

            long armor = _state.Ledger.Balance(Accounts.Armor(player));
            long returned = Math.Min(armor, _state.Stake[player]);
            long excess = armor - returned;
            long earnings = _state.Ledger.Balance(Accounts.Earnings(player));

            var entries = new List<LedgerEntry>();
            Add(entries, Accounts.Armor(player), Accounts.Returned(player), returned);
            Add(entries, Accounts.Armor(player), Accounts.Forfeit, excess);
            Add(entries, Accounts.Earnings(player), Accounts.Forfeit, earnings);
            ShareEqually(entries, excess + earnings, recipients);

            if (entries.Count == 0 || _state.Post($"forfeit:{player}", "forfeit", entries))
            {
                _state.Abandoned.Add(player);
                _state.Pieces[player] = new long[3];
            }
        }

        private static void ShareEqually(List<LedgerEntry> entries, long pool, List<string> recipients)
        {
            if (pool == 0) return;
            long[] shares = LargestRemainder.SplitEqually(pool, recipients.Count);
            for (int i = 0; i < recipients.Count; i++)
                Add(entries, Accounts.Forfeit, Accounts.Earnings(recipients[i]), shares[i]);
        }

        private static void Add(List<LedgerEntry> entries, string from, string to, long amount)
        {
            if (amount > 0) entries.Add(new LedgerEntry(from, to, amount));
        }
    }
}
