using System.Collections.Generic;

namespace Divine.Core
{
    public enum ContractKind { AltarOfFaith, LostRelic, DivineAlliance }

    public enum ContractState { Active, Completed, Expired }

    /// <summary>Approved amounts and timings for contracts (docs/07-economy.md).</summary>
    public static class ContractRules
    {
        public const int AltarSeconds = 15;
        public const int SplitSeconds = 30;
        public const long AltarTick = 50_000;
        public const int AltarMaxTicks = 8;
        public const long LifeSeconds = 180;
        public const long IssueEverySeconds = 90;
        public const long IssueUntilSeconds = 720;
        public const int MaxActive = 3;

        public static long Reward(ContractKind kind) =>
            kind == ContractKind.AltarOfFaith ? AltarTick * AltarMaxTicks
            : kind == ContractKind.LostRelic ? 600_000
            : 800_000;
    }

    /// <summary>One contract. Its full reward sits in the contract reserve until it is paid or expires.</summary>
    public sealed class Contract
    {
        public string Id { get; }
        public ContractKind Kind { get; }
        public long Reward { get; }
        public string? Recipient { get; }
        public long IssuedAt { get; }
        public long ExpiresAt { get; }
        public ContractState State { get; internal set; } = ContractState.Active;
        public long Paid { get; internal set; }
        public long ProposalEndsAt { get; internal set; }
        public string? Carrier { get; internal set; }
        public int TicksPaid { get; internal set; }
        public List<string> Accepted { get; } = new List<string>();
        public Dictionary<string, int> Proposal { get; internal set; } = new Dictionary<string, int>();
        public HashSet<string> Agreed { get; } = new HashSet<string>();
        public Dictionary<string, int> LockedSplit { get; internal set; } = new Dictionary<string, int>();

        internal Contract(string id, ContractKind kind, string? recipient, long issuedAt)
        {
            Id = id;
            Kind = kind;
            Reward = ContractRules.Reward(kind);
            Recipient = recipient;
            IssuedAt = issuedAt;
            ExpiresAt = issuedAt + ContractRules.LifeSeconds;
        }

        public long Unpaid => Reward - Paid;
    }
}
