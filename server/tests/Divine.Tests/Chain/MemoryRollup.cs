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
        private JournalView? _log;
        public bool Unavailable,Corrupt,DropAfterLanding;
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
                    var log=Corrupt&&_log!=null?_log with {Root="invalid"}:_log;
                    return Task.FromResult(new RollupReply{Table="table",Ledger="journal",Room=_room,Committed=log,
                        Active=_room?.Delegated==true?log:null});
                case "prepare":
                    bool offer=q.Op=="deposit"&&!q.Bot;
                    return Task.FromResult(new RollupReply{Signature=offer?"":"sig-"+ ++_serial,Wire="private-fixture",Height=200});
                case "status":
                    return Task.FromResult(new RollupReply{Status=_confirmed.Contains(call.Signature)?"confirmed":"missing"});
                case "broadcast":
                    if(_confirmed.Add(call.Signature)){Apply(q);Sent++;}
                    if(DropAfterLanding&&q.Op=="settle"){
                        DropAfterLanding=false;throw new IOException("CHAIN_UNAVAILABLE");
                    }
                    return Task.FromResult(new RollupReply{Status="pending"});
                case "find":
                    return Task.FromResult(new RollupReply{Signature="signed-ticket-"+q.Seat});
                case "commit":
                    return Task.FromResult(new RollupReply{Status="confirmed",Landed="base-"+call.Signature});
                default:throw new InvalidOperationException("NO_NETWORK_IN_TEST");
            }
        }

        private void Apply(RollupJob q)
        {
            switch(q.Op)
            {
                case "open":
                    _room=new Receipts(q.Mode=="solana"?Received:new long[4],false,false,false,[],0,"");
                    _log=new JournalView(true,0,EventProof.Roots(q.Id,q.Mode,[])[0],0,false);
                    break;
                case "deposit": Received[q.Seat]=q.Amount;break;
                case "delegate":
                    _room=_room! with {Delegated=true};
                    _log=_log! with {Owned=false};break;
                case "write":
                    if(_log!.Root!=q.Root||q.Sequence!=_rows.Count)throw new InvalidDataException("BAD_ORDER");
                    _rows.AddRange(q.Rows);
                    _log=_log with {Root=EventProof.Roots(q.Id,q.Mode,_rows.ToArray())[^1],Sequence=_rows.Count};break;
                case "checkpoint":case "return":
                    Commits++;
                    _log=_log! with {Sealed=q.Finish,Index=q.Index,Owned=q.Finish};
                    if(q.Finish)Withdrawn=q.Root;
                    break;
                case "settle":
                    if(!_log!.Owned||!_log.Sealed||Withdrawn!=q.Root||_room!.Closed)throw new InvalidDataException("UNSAFE");
                    if(q.Mode=="solana"){Paid++;Net=q.Amounts;}
                    _room=_room with {Closed=true,Root=q.Root,Amounts=q.Amounts,Reserve=q.Reserve,Cancelled=q.Cancelled};
                    break;
            }
        }
    }
}
