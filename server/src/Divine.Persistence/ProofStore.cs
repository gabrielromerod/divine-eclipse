using Divine.Core;

namespace Divine.Persistence
{
    public sealed class ProofStore(SqliteDatabase db)
    {
        private const string Fields = @"id,room_key,mode,status,reason,first_failure,retry_at,failures,
            room_address,ledger_address,anchor_seq,anchor_root,cancel_requested,version";

        public void Track(string id, string mode) =>
            db.Execute("INSERT OR IGNORE INTO chain_rooms(id,room_key,mode) VALUES($i,lower(hex(randomblob(32))),$m)",
                ("$i",id),("$m",mode));

        public ProofRecord? Get(string id) => db.Query($"SELECT {Fields} FROM chain_rooms WHERE id=$i",("$i",id))
            .Select(Row).SingleOrDefault();

        public IEnumerable<ProofRecord> Due(long now) => db.Query($@"SELECT {Fields} FROM chain_rooms
            WHERE status NOT IN ('confirmed','unfunded','held') AND retry_at<=$t ORDER BY retry_at,rowid",("$t",now)).Select(Row);

        private static ProofRecord Row(object?[] r) =>
            new((string)r[0]!, (string)r[1]!, (string)r[2]!, (string)r[3]!, (string)r[4]!, (long?)r[5],
                (long)r[6]!, (int)(long)r[7]!, (string)r[8]!, (string)r[9]!, (int)(long)r[10]!, (string)r[11]!,
                (long)r[12]! != 0, (long)r[13]!);

        public void Save(ProofRecord p)
        {
            if (db.Execute(@"UPDATE chain_rooms SET status=$s,reason=$r,first_failure=$f,retry_at=$a,failures=$n,
                room_address=$b,ledger_address=$l,anchor_seq=$q,anchor_root=$h,cancel_requested=$c,version=version+1
                WHERE id=$i AND version=$v", ("$s",p.Status),("$r",p.Reason),("$f",p.FirstFailure),
                ("$a",p.RetryAt),("$n",p.Failures),("$b",p.Room),("$l",p.Ledger),("$q",p.Sequence),
                ("$h",p.Root),("$c",p.CancelRequested),("$i",p.Match),("$v",p.Version))!=1)
                throw new InvalidOperationException("PROOF_CHANGED");
        }

        public void Alert(string id,long now,string detail) =>
            db.Execute("INSERT INTO chain_alerts(match_id,created,detail) VALUES($i,$t,$d)",("$i",id),("$t",now),("$d",detail));

        public object[] Alerts() => db.Query("SELECT match_id,created,detail FROM chain_alerts ORDER BY id DESC LIMIT 100")
            .Select(r=>(object)new { matchId=r[0], created=r[1], detail=r[2] }).ToArray();

        public void Quote(string id,int seat,string wallet,long amount)
        {
            db.Execute("INSERT OR IGNORE INTO chain_quotes VALUES($i,$s,$w,$a)",("$i",id),("$s",seat),("$w",wallet),("$a",amount));
            if (Quotes(id).Single(q=>q.Seat==seat)!=new ChainQuote(seat,wallet,amount))
                throw new InvalidOperationException("PAYMENT_MISMATCH");
        }

        public ChainQuote[] Quotes(string id) =>
            db.Query("SELECT seat,wallet,amount FROM chain_quotes WHERE match_id=$i ORDER BY seat",("$i",id))
                .Select(r=>new ChainQuote((int)(long)r[0]!, (string)r[1]!, (long)r[2]!)).ToArray();

        public void Checkpoint(string id,Checkpoint point) =>
            db.Execute("INSERT OR IGNORE INTO chain_checkpoints VALUES($i,$n,$e,$q)",("$i",id),
                ("$n",point.Index),("$e",point.Elapsed),("$q",point.Events));

        public RoomSnapshot Snapshot(string id)=>SnapshotGuard.ForProof(db,id);

        public int[] Checkpoints(RoomSnapshot room,int total)
        {
            var rows=db.Query("SELECT number,elapsed,events FROM chain_checkpoints WHERE match_id=$i ORDER BY number",("$i",room.Id));
            if(room.CheckpointEvents==null || room.CheckpointTimes==null ||
                rows.Count!=room.CheckpointEvents.Length || rows.Count!=room.CheckpointTimes.Length)
                throw new InvalidDataException("CHECKPOINT_COUNT");
            int previous=0;
            for(int i=0;i<rows.Count;i++)
            {
                var row=rows[i];
                if(!Equals(row[0],(long)i+1)||!Equals(row[1],room.CheckpointTimes[i])||
                    !Equals(row[2],(long)room.CheckpointEvents[i])||
                    room.CheckpointTimes[i]/CheckpointLog.EverySeconds!=i+1 ||
                    room.CheckpointEvents[i]<previous||room.CheckpointEvents[i]>total)
                    throw new InvalidDataException("CHECKPOINT_CHANGED_"+(i+1));
                previous=room.CheckpointEvents[i];
            }
            return room.CheckpointEvents;
        }

        // Unconfirmed, delayed and held rooms continue to encumber the treasury.
        public long Custody()=>Convert.ToInt64(db.Scalar(@"SELECT COALESCE(SUM(p.amount),0) FROM chain_payments p
            JOIN chain_rooms r ON p.match_id=r.id WHERE r.mode='solana' AND r.status NOT IN ('confirmed','unfunded')"));

        public long EarlierRooms(string? id)=>Convert.ToInt64(db.Scalar(@"SELECT COUNT(*) FROM chain_rooms r
            WHERE r.status NOT IN ('confirmed','unfunded') AND
            ($i='' OR r.rowid < (SELECT rowid FROM chain_rooms WHERE id=$i))",("$i",id??"")));

        public T Atomic<T>(Func<T> f)=>db.InTransaction(f);
    }
}
