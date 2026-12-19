using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Buying armor with earnings, breaking pieces and eliminating a player.</summary>
    internal sealed class ArmorService
    {
        private readonly EconomyState _state;

        public ArmorService(EconomyState state) { _state = state; }

        public long Value(string player) => _state.Pieces[player].Sum();

        public void Buy(string purchaseId, string player, long amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (_state.Purchases.Contains($"{player}:{purchaseId}")) return;
            if (Value(player) + amount > Lamports.MaxArmor) throw new InvalidOperationException("CAP_REACHED");
            if (_state.Ledger.Balance(Accounts.Earnings(player)) < amount) throw new InvalidOperationException("BALANCE_SHORT");

            var entries = new[] { new LedgerEntry(Accounts.Earnings(player), Accounts.Armor(player), amount) };
            if (!_state.Post($"buy:{player}:{purchaseId}", "buy_armor", entries)) return;
            _state.Purchases.Add($"{player}:{purchaseId}");

            long[] added = LargestRemainder.SplitEqually(amount, 3);
            for (int i = 0; i < 3; i++) _state.Pieces[player][i] += added[i];
        }

        /// <summary>Armor given from a budget account, such as a cache. Idempotent by event key; the cap still applies.</summary>
        public bool Grant(string eventKey, string fromAccount, string player, long amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (Value(player) + amount > Lamports.MaxArmor) throw new InvalidOperationException("CAP_REACHED");
            var entries = new[] { new LedgerEntry(fromAccount, Accounts.Armor(player), amount) };
            if (!_state.Post(eventKey, "grant_armor", entries)) return false;
            long[] added = LargestRemainder.SplitEqually(amount, 3);
            for (int i = 0; i < 3; i++) _state.Pieces[player][i] += added[i];
            return true;
        }

        public void Break(string victim, ArmorPiece piece, IReadOnlyList<Attacker> attackers)
        {
            long value = _state.Pieces[victim][(int)piece];
            if (value == 0) throw new InvalidOperationException("ALREADY_BROKEN");
            if (attackers.Any(a => a.Player == victim)) throw new InvalidOperationException("SELF_ATTACK");

            string key = $"{victim}:{piece}";
            _state.Breaks.TryGetValue(key, out int count);
            // No attacker (zone or terrain, rule G9): the whole piece goes to the Ascension fund.
            List<LedgerEntry> entries = attackers.Count == 0
                ? new List<LedgerEntry> { new LedgerEntry(Accounts.Armor(victim), Accounts.Ascension, value) }
                : PayoutEntries(victim, attackers, BreakSplit.Compute(value, attackers.Select(a => a.Damage).ToList()));

            if (!_state.Post($"break:{key}:{count}", "break_armor", entries)) return;
            _state.Pieces[victim][(int)piece] = 0;
            _state.Breaks[key] = count + 1;
        }

        /// <summary>All remaining pieces break together and pay the eliminator.</summary>
        public void Eliminate(string victim, string? eliminator)
        {
            Attacker[] by = eliminator == null ? new Attacker[0] : new[] { new Attacker(eliminator, 1) };
            for (int i = 0; i < 3; i++)
                if (_state.Pieces[victim][i] > 0)
                    Break(victim, (ArmorPiece)i, by);
        }

        private static List<LedgerEntry> PayoutEntries(string victim, IReadOnlyList<Attacker> attackers, BreakSplit split)
        {
            string from = Accounts.Armor(victim);
            var entries = new List<LedgerEntry>();
            for (int i = 0; i < attackers.Count; i++)
                if (split.AttackerShares[i] > 0)
                    entries.Add(new LedgerEntry(from, Accounts.Earnings(attackers[i].Player), split.AttackerShares[i]));
            if (split.Ascension > 0) entries.Add(new LedgerEntry(from, Accounts.Ascension, split.Ascension));
            if (split.Reserve > 0) entries.Add(new LedgerEntry(from, Accounts.Reserve, split.Reserve));
            return entries;
        }
    }
}
