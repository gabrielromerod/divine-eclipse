using Divine.Api.Chain;
using Divine.Persistence;

namespace Divine.Tests.Chain
{
    // No network access. A receipt double that keeps the same command order as the stdio worker.
    internal sealed class MemoryRollup : IRollup
    {
        private int _serial;
        private readonly HashSet<string> _confirmed=[];
        private readonly List<EventProof> _rows=[];
        private Receipts? _room;
        private JournalView? _log,_base;
        public string? Lost;
        public bool NoEvidence;
        public int ReturnedOffset;
        public readonly Dictionary<string,int> Attempts=[];
        public readonly HashSet<string> Readbacks=[];
        public bool Unavailable,Corrupt,DropAfterLanding;
        public Func<RollupJob,string>? Offer;
        public Func<Receipts,Receipts>? Project;
        public int Paid,Sent,Commits;
        public long[]? Net;
        public long[] Received=[2_000_000,2_000_000,2_000_000,2_000_000];
        public string? Withdrawn;
        public Task<RollupReply> Request(RollupCall call,CancellationToken stop)
        {
            if(Unavailable)throw new IOException("CHAIN_UNAVAILABLE");
            var q=call.Job;
            switch(call.Action)
            {
                case "inspect":
                    var log=Corrupt&&_base!=null?_base with {Root="invalid"}:_base;
                    if(log?.Sealed==true)log=log with {Index=log.Index+ReturnedOffset};
                    return Task.FromResult(new RollupReply{Table="table",Ledger="journal",Room=_room==null?null:Project?.Invoke(_room)??_room,Committed=log,
                        Active=_room?.Delegated==true&&_log?.Sealed!=true?_log:null});
                case "prepare":
                    bool offer=q.Op=="deposit"&&!q.Bot;
                    return Task.FromResult(new RollupReply{Signature=offer?"":"sig-"+ ++_serial,Wire=offer && Offer!=null ? Offer(q) : "private-fixture",Height=200});
                case "evidence":
                    Readbacks.Add(call.Signature);
                    if(NoEvidence||!_confirmed.Contains(call.Signature))return Task.FromResult(new RollupReply{Status="missing"});
                    return Task.FromResult(new RollupReply{Status="confirmed",Signature=call.Signature});
                case "status":
                    if(Lost==call.Signature)return Task.FromResult(new RollupReply{Status="expired"});
                    return Task.FromResult(new RollupReply{Status=_confirmed.Contains(call.Signature)?"confirmed":"missing"});
                case "broadcast":
                    Attempts[call.Signature]=Attempts.GetValueOrDefault(call.Signature)+1;
                    if(_confirmed.Add(call.Signature)){Apply(q);Sent++;}
                    if(DropAfterLanding&&q.Op=="settle"){
                        DropAfterLanding=false;throw new IOException("CHAIN_UNAVAILABLE");
                    }
                    return Task.FromResult(new RollupReply{Status="pending"});
                case "find":
                    return Task.FromResult(new RollupReply{Signature="signed-ticket-"+q.Seat});
                case "commit":
                    Readbacks.Add(call.Signature);
                    if(NoEvidence || !_confirmed.Contains(call.Signature))
                        return Task.FromResult(new RollupReply{Status="missing"});
                    return Task.FromResult(new RollupReply{Status="confirmed",Landed="base-"+call.Signature});
                default:throw new InvalidOperationException("NO_NETWORK_IN_TEST");
            }
        }

        private void Apply(RollupJob q)
        {
            switch(q.Op)
            {
                case "open":
                    _room=new Receipts(q.Mode=="solana"?Received:new long[4],false,false,false,new long[4],0,"");
                    _base=_log=new JournalView(true,0,EventProof.Roots(q.Id,q.Mode,[])[0],0,false);
                    break;
                case "deposit": Received[q.Seat]=q.Amount;break;
                case "delegate":
                    _room=_room! with {Delegated=true};
                    _base=_log=_log! with {Owned=false};break;
                case "write":
                    if(_log!.Root!=q.Root||q.Sequence!=_rows.Count)throw new InvalidDataException("BAD_ORDER");
                    _rows.AddRange(q.Rows);
                    _log=_log with {Root=EventProof.Roots(q.Id,q.Mode,_rows.ToArray())[^1],Sequence=_rows.Count};break;
                case "checkpoint":case "return":
                    Commits++;
                    _base=_log=_log! with {Sealed=q.Finish,Index=q.Index,Owned=q.Finish};
                    if(q.Finish)Withdrawn=q.Root;
                    break;
                case "settle":
                    if(!_log!.Owned||!_log.Sealed||Withdrawn!=q.Root||_room!.Closed)throw new InvalidDataException("UNSAFE");
                    if(q.Mode=="solana"){Paid++;Net=q.Amounts;}
                    _room=_room with {Closed=true,Root=q.Root,Cancelled=q.Cancelled,
                        Amounts=q.Mode=="solana"?q.Amounts:new long[4],Reserve=q.Mode=="solana"?q.Reserve:0};
                    break;
            }
        }
    }
}
