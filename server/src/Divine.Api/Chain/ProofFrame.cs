using Divine.Core;
using Divine.Persistence;
using System.Text.Json;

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
                string stored=db.Scalar("SELECT snapshot FROM room_snapshots WHERE id=$i",("$i",record.Match)) as string
                    ??throw new InvalidDataException("SNAPSHOT_MISSING");
                var room=JsonSerializer.Deserialize<RoomSnapshot>(stored)??throw new InvalidDataException("SNAPSHOT_MISSING");
                if(room.Mode!=record.Mode||room.Id!=record.Match||room.Roster.Length!=4)
                    throw new InvalidDataException("ROOM_IDENTITY");
                var ledger=ProofLedger.Load(db,record,room);
                var history=jobs.All(room.Id);
                foreach(var job in history.Where(j=>j.Kind=="write"&&j.State=="complete"))
                {
                    var request=JobPump.Decode(job);
                    if(!request.Rows.SequenceEqual(ledger.Rows.Skip(request.Sequence).Take(request.Rows.Length)))
                        throw new InvalidDataException("EVENT_MISMATCH_"+(request.Sequence+1));
                }
                return new ProofFrame(record,room,ledger,proofs.Checkpoints(room.Id),history,proofs.Quotes(room.Id),now);
            });
        }

        public void Verify(JournalView? view)
        {
            if(view==null)return;
            if(view.Sequence<0||view.Sequence>=Book.Roots.Length||view.Root!=Book.Roots[view.Sequence])
                throw new InvalidDataException("ANCHOR_MISMATCH_"+view.Sequence);
            if(view.Sealed && (!Ended||view.Sequence!=Book.Rows.Length))
                throw new InvalidDataException("EARLY_SEAL_"+view.Sequence);
        }

        public void VerifyQueue(ChainTransferLog transfers)
        {
            if(!Funded)return;
            var due=transfers.Room(Id);
            if(due.Any(t=>!Room.Roster.Contains(t.Wallet))||Room.Roster
                .Where((p,i)=>(due.SingleOrDefault(t=>t.Wallet==p)?.Amount??0)!=Book.Outgoing[i]).Any())
                throw new InvalidDataException("TRANSFER_MISMATCH");
        }
    }
}
