using Divine.Core;

namespace Divine.Api.Http
{
    /// <summary>Shapes the JSON about contracts, loot, the relic and checkpoints.</summary>
    public static class ObjectiveViews
    {
        public static object Contract(Contract c) => new
        {
            id = c.Id,
            kind = c.Kind.ToString(),
            state = c.State.ToString(),
            reward = c.Reward,
            paid = c.Paid,
            recipient = c.Recipient,
            issuedAt = c.IssuedAt,
            expiresAt = c.ExpiresAt,
            ticksPaid = c.TicksPaid,
            accepted = c.Accepted,
            carrier = c.Carrier,
            proposalEndsAt = c.ProposalEndsAt,
            proposal = c.Proposal,
            agreed = c.Agreed,
            lockedSplit = c.LockedSplit,
        };

        public static object Loot(LootDrop d) => new
        {
            id = d.Id,
            region = d.Region,
            value = d.Value,
            state = d.State.ToString(),
            carrier = d.Carrier,
        };

        public static object Relic(Objectives o) => new
        {
            state = o.RelicState.ToString(),
            fund = o.RelicFund,
            progress = o.RelicProgress,
            winner = o.RelicWinner,
        };

        public static object Checkpoint(Checkpoint c) => new
        {
            index = c.Index,
            elapsed = c.Elapsed,
            events = c.Events,
            balances = c.Balances,
        };

        public static ContractKind Kind(string text) =>
            Enum.TryParse(text, true, out ContractKind kind) ? kind : throw new ArgumentException("kind");
    }
}
