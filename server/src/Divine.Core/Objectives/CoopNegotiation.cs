using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    public enum CoopOutcome { Pending, Locked, Rejected }

    /// <summary>
    /// Split negotiation for Divine Alliance. Shares come in 10% steps that total 100%. Every party
    /// must agree, then the split is locked until the contract resolves. It creates no extra USDC.
    /// </summary>
    internal sealed class CoopNegotiation
    {
        private readonly ContractBook _book;

        public CoopNegotiation(ContractBook book) { _book = book; }

        public void Propose(string id, string proposer, IReadOnlyDictionary<string, int> shares)
        {
            Contract contract = Open(id);
            if (!shares.ContainsKey(proposer)) throw new InvalidOperationException("FORBIDDEN");
            if (shares.Count < 2 || shares.Values.Any(s => s <= 0 || s % 10 != 0) || shares.Values.Sum() != 100)
                throw new InvalidOperationException("SPLIT_INVALID");
            if (shares.Keys.Any(p => !contract.Accepted.Contains(p))) throw new InvalidOperationException("NOT_ACCEPTED");

            contract.Proposal = shares.ToDictionary(p => p.Key, p => p.Value);
            contract.Agreed.Clear();
            contract.Agreed.Add(proposer);
        }

        public CoopOutcome Respond(string id, string player, bool agree)
        {
            Contract contract = Open(id);
            if (!contract.Proposal.ContainsKey(player)) throw new InvalidOperationException("FORBIDDEN");
            if (!agree)
            {
                contract.Proposal = new Dictionary<string, int>();
                contract.Agreed.Clear();
                return CoopOutcome.Rejected;
            }

            contract.Agreed.Add(player);
            if (contract.Agreed.Count < contract.Proposal.Count) return CoopOutcome.Pending;
            contract.LockedSplit = contract.Proposal;
            return CoopOutcome.Locked;
        }

        private Contract Open(string id)
        {
            Contract contract = _book.Get(id);
            Guard.Require(contract.Kind == ContractKind.DivineAlliance, "WRONG_STATE");
            Guard.Require(contract.State == ContractState.Active && contract.LockedSplit.Count == 0, "WRONG_STATE");
            return contract;
        }
    }
}
