namespace Divine.Api.Http
{
    public sealed record ChallengeRequest(string Wallet);

    public sealed record VerifyRequest(string Wallet, string Challenge, string Signature);

    public sealed record ProfileRequest(string Name, string Country);

    public sealed record QueueRequest(long Stake, bool FillBots = false);

    public sealed record PaymentConfirmRequest(string? Signature);
    public sealed record LinkWalletRequest(string Address, string Challenge, string Signature);

    public sealed record GrantRequest(string Wallet, long Amount, string? Note);

    public sealed record AdvanceClockRequest(long Seconds);

    public sealed record EliminateRequest(string Victim, string Eliminator);

    public sealed record AttackerRequest(string Wallet, long Damage);

    public sealed record BreakRequest(string Victim, string Piece, List<AttackerRequest> Attackers);

    public sealed record WalletRequest(string Wallet);

    public sealed record TiebreakRequest(List<string> Order);

    public sealed record BuyArmorRequest(string PurchaseId, long Amount);

    public sealed record ProposeSplitRequest(Dictionary<string, int> Shares);

    public sealed record RespondSplitRequest(bool Agree);

    public sealed record IssueContractRequest(string Kind, string? Recipient);

    public sealed record AltarTickRequest(string Wallet, int Tick);

    public sealed record CaptureRelicRequest(string Wallet, long Seconds);
}
