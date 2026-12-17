namespace Divine.Persistence
{
    public sealed class ChainJobs(SqliteDatabase db)
    {
        public ChainJob[] All(string id) => db.Query(@"SELECT op_id,kind,body,state,wire,signature,valid_height,
            base_signature,changed FROM chain_jobs WHERE match_id=$i ORDER BY rowid",("$i",id))
            .Select(r=>new ChainJob(id,(string)r[0]!, (string)r[1]!, (string)r[2]!, (string)r[3]!,
                (string)r[4]!, (string)r[5]!, (long)r[6]!, (string)r[7]!, (long)r[8]!)).ToArray();

        public ChainJob Plan(string match,string id,string kind,string body,long now)
        {
            db.Execute(@"INSERT OR IGNORE INTO chain_jobs(match_id,op_id,kind,body,state,changed)
                VALUES($m,$i,$k,$b,'planned',$n)",("$m",match),("$i",id),("$k",kind),("$b",body),("$n",now));
            return All(match).Single(j=>j.Id==id);
        }

        public void Update(ChainJob before,ChainJob next) => db.InTransaction(() =>
        {
            if (db.Execute(@"UPDATE chain_jobs SET state=$s,wire=$w,signature=$g,valid_height=$h,
                base_signature=$b,changed=$t,body=$j WHERE match_id=$m AND op_id=$i AND state=$p AND signature=$o",
                ("$s",next.State),("$w",next.Wire),("$g",next.Signature),("$h",next.Height),("$b",next.BaseSignature),
                ("$t",next.Changed),("$j",next.Body),("$m",before.Match),("$i",before.Id),("$p",before.State),("$o",before.Signature))!=1)
                throw new InvalidOperationException("PROOF_CHANGED");
            if (next.Signature.Length>0)
            {
                db.Execute(@"INSERT INTO chain_attempts VALUES($g,$m,$i,$h,$s,$t,$t)
                    ON CONFLICT(signature) DO UPDATE SET status=$s,updated=$t
                    WHERE match_id=$m AND op_id=$i",("$g",next.Signature),("$m",next.Match),("$i",next.Id),
                    ("$h",next.Height),("$s",next.State),("$t",next.Changed));
                if (db.Scalar("SELECT 1 FROM chain_attempts WHERE signature=$g AND match_id=$m AND op_id=$i",
                    ("$g",next.Signature),("$m",next.Match),("$i",next.Id))==null)
                    throw new InvalidOperationException("SIGNATURE_REUSED");
            }
            if(next.BaseSignature.Length>0)
            {
                db.Execute(@"INSERT OR IGNORE INTO chain_attempts VALUES($g,$m,$i,0,'landed',$t,$t)",
                    ("$g",next.BaseSignature),("$m",next.Match),("$i",next.Id+":base"),("$t",next.Changed));
                if(db.Scalar("SELECT 1 FROM chain_attempts WHERE signature=$g AND match_id=$m AND op_id=$i AND status='landed'",
                    ("$g",next.BaseSignature),("$m",next.Match),("$i",next.Id+":base"))==null)
                    throw new InvalidDataException("BASE_SIGNATURE_REUSED");
            }
            return 0;
        });

        public long? Validate(string id,ChainJob[] jobs)
        {
            var receipts=db.Query(@"SELECT signature,op_id,status,height,created FROM chain_attempts WHERE match_id=$m",("$m",id))
                .ToDictionary(r=>(string)r[0]!);
            long? oldest=null;
            foreach(var j in jobs)
            {
                if(j.InFlight||j.State=="complete"){
                    if(j.Signature==""||!receipts.TryGetValue(j.Signature,out var a)
                        ||!Equals(a[1],j.Id)||!Equals(a[2],j.State)||!Equals(a[3],j.Height))
                        throw new InvalidDataException("ATTEMPT_MISMATCH");
                    if(j.InFlight)oldest=Math.Min(oldest??long.MaxValue,(long)a[4]!);
                }
                if(j.State=="complete"&&j.Kind is "checkpoint" or "return" &&
                    (!receipts.TryGetValue(j.BaseSignature,out var b)||!Equals(b[1],j.Id+":base")||!Equals(b[2],"landed")))
                    throw new InvalidDataException("BASE_RECEIPT_MISMATCH");
            }
            if(oldest==null)return null;
            var review=db.Scalar(@"SELECT MAX(created) FROM chain_alerts
                WHERE match_id=$m AND detail IN ('OPERATOR_RELEASE','OPERATOR_CANCEL')",("$m",id));
            return Math.Max(oldest.Value,review is long at?at:0);
        }

        public bool HasUncertain(string id)=>All(id).Any(j=>j.InFlight);
    }
}
