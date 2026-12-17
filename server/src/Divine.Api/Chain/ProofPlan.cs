using Divine.Core;
using Divine.Persistence;
using System.Text.Json;

namespace Divine.Api.Chain
{
    // Reconstruct economic arguments from the checked snapshot. Stored JSON is never an instruction by itself.
    internal static class ProofPlan
    {
        public static RollupJob Settlement(ProofFrame f)=>f.For("settle") with {
            Sequence=f.Book.Rows.Length,Root=f.Book.Roots[^1],Amounts=f.Book.Outgoing,
            Reserve=f.Book.Reserve,Cancelled=f.Room.State==MatchState.Cancelled};

        public static RollupJob Validate(ProofFrame f,ChainJob j)
        {
            var q=JobPump.Decode(j);
            if(j.Match!=f.Id||j.Kind!=q.Op)throw new InvalidDataException("JOB_BINDING");
            RollupJob expected=f.For(q.Op);
            string id=q.Op;
            switch(q.Op)
            {
                case "open":case "delegate":break;
                case "deposit":
                    if(!f.Funded||q.Seat is <0 or >3)throw new InvalidDataException("DEPOSIT_BINDING");
                    id=SeatFunding.Ticket(q.Seat);
                    string payer=f.Room.Roster[q.Seat];
                    long amount=Usdc.Ticket+f.Room.Pieces[q.Seat].Sum();
                    if(!f.Quotes.Contains(new ChainQuote(q.Seat,payer,amount)))
                        throw new InvalidDataException("QUOTE_MISMATCH_"+q.Seat);
                    expected=expected with {Seat=q.Seat,Amount=amount,Until=q.Until,Bot=f.Room.Bots.Contains(payer)};
                    break;
                case "write":
                    if(q.Rows is not {Length:>=1 and <=4} || q.Sequence<0 || q.Sequence>f.Book.Rows.Length-q.Rows.Length)
                        throw new InvalidDataException("WRITE_RANGE");
                    id="write:"+q.Sequence;
                    expected=expected with {Sequence=q.Sequence,Root=f.Book.Roots[q.Sequence],
                        Rows=f.Book.Rows.Skip(q.Sequence).Take(q.Rows.Length).ToArray()};
                    if(!q.Rows.SequenceEqual(expected.Rows))throw new InvalidDataException("EVENT_MISMATCH_"+(q.Sequence+1));
                    break;
                case "checkpoint":
                    if(q.Index<1||q.Index>f.Points.Length)throw new InvalidDataException("CHECKPOINT_INDEX");
                    id="checkpoint:"+q.Index;
                    int n=f.Points[q.Index-1];
                    expected=expected with {Index=q.Index,Sequence=n,Root=f.Book.Roots[n]};
                    break;
                case "return":
                    if(!f.Ended)throw new InvalidDataException("EARLY_RETURN");
                    expected=expected with {Finish=true,Sequence=f.Book.Rows.Length,Root=f.Book.Roots[^1],Index=f.Points.Length+1};
                    break;
                case "settle":
                    if(!f.Ended)throw new InvalidDataException("EARLY_SETTLEMENT");
                    expected=Settlement(f);
                    break;
                default:throw new InvalidDataException("UNKNOWN_JOB");
            }
            if(j.Id!=id || JsonSerializer.Serialize(q)!=JsonSerializer.Serialize(expected))
                throw new InvalidDataException("JOB_MISMATCH_"+expected.Op.ToUpperInvariant());
            return expected;
        }

        public static void ValidateHistory(ProofFrame f)
        {
            foreach(var job in f.Jobs)
                if(job.InFlight || job.State is "complete" or "offered")Validate(f,job);
            if(f.Jobs.Count(j=>j.InFlight && j.Kind!="deposit")>1)
                throw new InvalidDataException("MULTIPLE_SENDERS");
        }

        public static void RequireHistory(ProofFrame f,int index,int sequence)
        {
            if(f.Job("open")?.State!="complete" || f.Job("delegate")?.State!="complete")
                throw new InvalidDataException("OPEN_OR_DELEGATE_MISSING");
            int seq=0;
            while(seq<sequence){
                var batch=f.Job("write:"+seq);
                if(batch?.State!="complete")throw new InvalidDataException("MISSING_WRITE_"+seq);
                seq+=JobPump.Decode(batch).Rows.Length;
            }
            if(seq!=sequence)throw new InvalidDataException("OVERLAPPING_WRITES");
            for(int i=1;i<=index;i++)
            {
                string key=i>f.Points.Length?"return":"checkpoint:"+i;
                if(f.Job(key) is not {State:"complete",BaseSignature.Length:>0})
                    throw new InvalidDataException("MISSING_BASE_COMMIT_"+i);
            }
        }
    }
}
