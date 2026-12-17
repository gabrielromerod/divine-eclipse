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

        public int[] Checkpoints(string id) => db.Query(
            "SELECT events FROM chain_checkpoints WHERE match_id=$i ORDER BY number",("$i",id))
            .Select(r=>(int)(long)r[0]!).ToArray();

        public T Atomic<T>(Func<T> f)=>db.InTransaction(f);
    }
}
