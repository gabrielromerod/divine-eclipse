using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Chain
{
    public record ProofFrame(ProofRecord Record,RoomSnapshot Room,ProofLedger Book,int[] Points,
        ChainJob[] Jobs,ChainQuote[] Quotes,long Time)
    {
        public bool Funded=>Record.Mode=="solana";
        public bool Ended=>Room.Payouts!=null;
        public string Id=>Record.Match;
        public RollupJob For(string op)=>new(op,Record.Key,Record.Mode,Room.Roster);
        public ChainJob? Job(string key)=>Jobs.SingleOrDefault(j=>j.Id==key);
        public static ProofFrame Load(ProofRecord record,long now,SqliteDatabase db,ProofStore proofs,ChainJobs jobs)
        {
            return db.InTransaction(()=>
            {
                var room=proofs.Snapshot(record.Match);
                if(room.Mode!=record.Mode||room.Id!=record.Match||room.Roster.Length!=4)
                    throw new InvalidDataException("ROOM_IDENTITY");
                var ledger=ProofLedger.Load(db,record,room);
                var history=jobs.All(room.Id);
                var frame=new ProofFrame(record,room,ledger,proofs.Checkpoints(room,ledger.Rows.Length),history,
                    proofs.Quotes(room.Id),now);
                ProofPlan.ValidateHistory(frame);
                var first=jobs.Validate(room.Id,history);
                if(first.HasValue && now-first.Value>=ProofPolicy.MaxDelay)throw new InvalidDataException("RECEIPT_TIMEOUT");
                return frame;
            });
        }

        public void VerifyRoom(Receipts? receipt)
        {
            if(receipt==null)return;
            if(receipt.Received is not {Length:4} || receipt.Amounts is not {Length:4})
                throw new InvalidDataException("RECEIPT_SEATS");
            if(!Funded && receipt.Received.Any(amount=>amount!=0))
                throw new InvalidDataException("SIMULATED_DEPOSIT");
            // The simulated program attests the root only. Its payouts live solely in the local bank.
            if((!Funded || !receipt.Closed) && (receipt.Reserve!=0 || receipt.Amounts.Any(amount=>amount!=0)))
                throw new InvalidDataException(Funded?"EARLY_PAYOUT":"SIMULATED_PAYOUT");
        }

        public void Verify(JournalView? view)
        {
            if(view==null)return;
            if(view.Sequence<0||view.Sequence>=Book.Roots.Length||view.Root!=Book.Roots[view.Sequence])
                throw new InvalidDataException("ANCHOR_MISMATCH_"+view.Sequence);
            if(view.Index<0 || view.Index>Points.Length+(view.Sealed?1:0) ||
                (view.Sealed && view.Index!=Points.Length+1))throw new InvalidDataException("CHECKPOINT_INDEX");
            if(!view.Sealed && ((view.Index>0 && view.Sequence<Points[view.Index-1]) ||
                (view.Index<Points.Length && view.Sequence>Points[view.Index])))
                throw new InvalidDataException("CHECKPOINT_RANGE");
            if(view.Sealed && (!Ended||view.Sequence!=Book.Rows.Length))
                throw new InvalidDataException("EARLY_SEAL_"+view.Sequence);
        }

        public void VerifyQueue(ChainTransferLog transfers)
        {
            if(!Funded)return;
            var due=transfers.Room(Id);
            if(due.Any(t=>t.TransferId!=Id+":payout:"+t.Wallet || t.Status!="pending" || t.Signature!="" ||
                !Room.Roster.Contains(t.Wallet))||Room.Roster
                .Where((p,i)=>(due.SingleOrDefault(t=>t.Wallet==p)?.Amount??0)!=Book.Outgoing[i]).Any())
                throw new InvalidDataException("TRANSFER_MISMATCH");
        }
    }
}
