namespace Divine.Persistence
{
    public sealed record ProofRecord(string Match, string Key, string Mode, string Status, string Reason,
        long? FirstFailure, long RetryAt, int Failures, string Room, string Ledger,
        int Sequence, string Root, bool CancelRequested, long Version)
    {
        public bool Terminal => Status is "held" or "confirmed" or "unfunded";
    }

    public sealed record ChainJob(string Match, string Id, string Kind, string Body, string State, string Wire,
        string Signature, long Height, string BaseSignature, long Changed)
    {
        public bool InFlight => State is "signed" or "submitted" or "confirming";
    }

    public sealed record ChainQuote(int Seat, string Wallet, long Amount);
}
