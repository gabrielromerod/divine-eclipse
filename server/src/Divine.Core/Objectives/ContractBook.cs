using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>
    /// Issues contracts against the contract budget, accepts players, expires them and returns
    /// the unpaid reserve. Payments live in <see cref="ContractPayouts"/>.
    /// </summary>
    internal sealed class ContractBook
    {
        private readonly MatchEconomy _economy;
        private readonly List<Contract> _contracts = new List<Contract>();

        public ContractBook(MatchEconomy economy) { _economy = economy; }

        public IReadOnlyList<Contract> All => _contracts;

        public int ActiveCount => _contracts.Count(c => c.State == ContractState.Active);

        public Contract Get(string id) =>
            _contracts.FirstOrDefault(c => c.Id == id) ?? throw new InvalidOperationException("CONTRACT_NOT_FOUND");

        public IReadOnlyList<Contract> VisibleTo(string player) =>
            _contracts.Where(c => c.Recipient == null || c.Recipient == player).ToList();

        /// <summary>The reason a contract cannot be issued now, or null when it can.</summary>
        public string? Blocked(ContractKind kind, long elapsed)
        {
            if (elapsed >= ContractRules.IssueUntilSeconds) return "ISSUANCE_CLOSED";
            if (ActiveCount >= ContractRules.MaxActive) return "LIMIT_REACHED";
            if (_economy.Balance(Accounts.Contracts) < ContractRules.Reward(kind)) return "BUDGET_SHORT";
            return null;
        }

        public Contract Issue(ContractKind kind, string? recipient, long now, long elapsed)
        {
            string? reason = Blocked(kind, elapsed);
            if (reason != null) throw new InvalidOperationException(reason);

            var contract = new Contract("c" + (_contracts.Count + 1), kind, recipient, now);
            _economy.Record("reserve:" + contract.Id, "reserve_contract", new[]
                { new LedgerEntry(Accounts.Contracts, Accounts.ContractReserve, contract.Reward) });
            _contracts.Add(contract);
            return contract;
        }

        public void Accept(string id, string player)
        {
            Contract contract = Get(id);
            Guard.Require(contract.State == ContractState.Active, "WRONG_STATE");
            Guard.Require(contract.Recipient == null || contract.Recipient == player, "FORBIDDEN");
            if (!contract.Accepted.Contains(player)) contract.Accepted.Add(player);
        }

        /// <summary>Expire every contract past its time and return its unpaid reserve to the budget.</summary>
        public void Expire(long now) =>
            ReleaseWhere(c => c.ExpiresAt <= now, ContractState.Expired);

        /// <summary>At match end every reserve returns to the budget so settlement can share it.</summary>
        public void ReleaseAll() => ReleaseWhere(c => true, ContractState.Expired);

        private void ReleaseWhere(Func<Contract, bool> due, ContractState state)
        {
            foreach (Contract contract in _contracts.Where(c => c.State == ContractState.Active && due(c)))
            {
                if (contract.Unpaid > 0)
                    _economy.Record("release:" + contract.Id, "release_reserve", new[]
                        { new LedgerEntry(Accounts.ContractReserve, Accounts.Contracts, contract.Unpaid) });
                contract.State = state;
            }
        }
    }
}
