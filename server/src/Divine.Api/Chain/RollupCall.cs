using Divine.Persistence;

namespace Divine.Api.Chain
{
    public record RollupJob(string Op,string Id,string Mode,string[] Players)
    {
        public int Seat { get; init; }
        public long Amount { get; init; }
        public long Until { get; init; }
        public bool Bot { get; init; }
        public int Sequence { get; init; }
        public string Root { get; init; }="";
        public int Index { get; init; }
        public bool Finish { get; init; }
        public EventProof[] Rows { get; init; }=[];
        public long[] Amounts { get; init; }=[];
        public long Reserve { get; init; }
        public bool Cancelled { get; init; }
        public bool BaseOnly { get; init; }
    }

    public record RollupCall(string Action, RollupJob Job, string Signature="", long Height=0, string Wire="");
    public record Receipts(long[] Received,bool Delegated,bool Closed,bool Cancelled,long[] Amounts,long Reserve,string Root);
    public record JournalView(bool Owned,int Sequence,string Root,int Index,bool Sealed);
    public record FundedWallet(string Wallet,long Amount,long Lamports);
    public record RollupReply
    {
        public string Error { get; init; }="";
        public string Status { get; init; }="";
        public string Wire { get; init; }="";
        public long Height { get; init; }
        public string Signature { get; init; }="";
        public string Ledger { get; init; }="";
        public string Table { get; init; }="";
        public string Landed { get; init; }="";
        public Receipts? Room { get; init; }
        public JournalView? Active { get; init; }
        public JournalView? Committed { get; init; }
        public FundedWallet[] Wallets { get; init; }=[];
    }
    public interface IRollup
    {
        Task<RollupReply> Request(RollupCall call,CancellationToken stop);
    }
}
