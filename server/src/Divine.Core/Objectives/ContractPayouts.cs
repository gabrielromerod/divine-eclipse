using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Pays contract rewards from the reserve to earnings: altar ticks and completions.</summary>
    internal sealed class ContractPayouts
    {
        private readonly MatchEconomy _economy;
        private readonly ContractBook _book;
        private readonly Func<IReadOnlyList<string>> _rosterOrder;

        public ContractPayouts(MatchEconomy economy, ContractBook book, Func<IReadOnlyList<string>> rosterOrder)
        {
            _economy = economy;
            _book = book;
            _rosterOrder = rosterOrder;
        }

        /// <summary>One verified altar tick. <paramref name="tick"/> is 1 to 8 and makes a retry harmless.</summary>
        public void AltarTick(string id, string player, int tick, long now)
        {
            Contract contract = Active(id, ContractKind.AltarOfFaith, player, now);
            if (tick <= contract.TicksPaid) return;
            if (tick != contract.TicksPaid + 1) throw new InvalidOperationException("WRONG_TICK");
            if (contract.TicksPaid >= ContractRules.AltarMaxTicks) throw new InvalidOperationException("CAP_REACHED");

            Pay(contract, $"altar:{id}:{tick}", "credit_altar_tick",
                new[] { new LedgerEntry(Accounts.ContractReserve, Accounts.Earnings(player), ContractRules.AltarTick) });
            contract.TicksPaid = tick;
            if (tick == ContractRules.AltarMaxTicks) contract.State = ContractState.Completed;
        }

        /// <summary>Verified completion of a Lost Relic or Divine Alliance contract. Pays once.</summary>
        public void Complete(string id, string player, long now)
        {
            Contract contract = _book.Get(id);
            if (contract.State == ContractState.Completed) throw new InvalidOperationException("ALREADY_PAID");
            Guard.Require(contract.Kind != ContractKind.AltarOfFaith, "WRONG_STATE");
            Active(id, contract.Kind, player, now);

            Pay(contract, "complete:" + id, "credit_contract", RewardEntries(contract, player));
            contract.State = ContractState.Completed;
        }

        private List<LedgerEntry> RewardEntries(Contract contract, string player)
        {
            if (contract.Kind != ContractKind.DivineAlliance)
                return new List<LedgerEntry> { new LedgerEntry(Accounts.ContractReserve, Accounts.Earnings(player), contract.Reward) };

            if (contract.LockedSplit.Count == 0) throw new InvalidOperationException("SPLIT_INVALID");
            List<string> order = _rosterOrder().Where(contract.LockedSplit.ContainsKey).ToList();
            long[] shares = LargestRemainder.Split(contract.Reward, order.Select(p => (long)contract.LockedSplit[p]).ToArray());
            var entries = new List<LedgerEntry>();
            for (int i = 0; i < order.Count; i++)
                if (shares[i] > 0) entries.Add(new LedgerEntry(Accounts.ContractReserve, Accounts.Earnings(order[i]), shares[i]));
            return entries;
        }

        private void Pay(Contract contract, string key, string type, IReadOnlyList<LedgerEntry> entries)
        {
            if (_economy.Record(key, type, entries)) contract.Paid += entries.Sum(e => e.Amount);
        }

        private Contract Active(string id, ContractKind kind, string player, long now)
        {
            Contract contract = _book.Get(id);
            Guard.Require(contract.Kind == kind, "WRONG_STATE");
            Guard.Require(contract.State == ContractState.Active && contract.ExpiresAt > now, "WRONG_STATE");
            Guard.Require(contract.Accepted.Contains(player), "NOT_ACCEPTED");
            return contract;
        }
    }
}
