namespace Divine.Api.Http
{
    public sealed record ChallengeRequest(string Wallet);

    public sealed record VerifyRequest(string Wallet, string Challenge, string Signature);

    public sealed record QueueRequest(long Stake);

    public sealed record PaymentConfirmRequest(string Signature);

    public sealed record GrantRequest(string Wallet, long Amount, string? Note);

    public sealed record AdvanceClockRequest(long Seconds);

    public sealed record EliminateRequest(string Victim, string Eliminator);

    public sealed record AttackerRequest(string Wallet, long Damage);

    public sealed record BreakRequest(string Victim, string Piece, List<AttackerRequest> Attackers);

    public sealed record WalletRequest(string Wallet);

    public sealed record ContractRequest(string SourceId, string Wallet, long Amount);

    public sealed record TiebreakRequest(List<string> Order);
}
