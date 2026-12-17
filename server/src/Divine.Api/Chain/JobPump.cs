using System.Text.Json;
using Divine.Persistence;

namespace Divine.Api.Chain
{
    // Persist the purpose before signing and the exact signature before broadcast.
    public sealed class JobPump(ChainJobs jobs, IRollup chain)
    {
        private static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web);
        public static RollupJob Decode(ChainJob j)=>JsonSerializer.Deserialize<RollupJob>(j.Body,Json)
            ??throw new InvalidDataException("INVALID_JOB");

        public async Task Prepare(ProofFrame f,string id,RollupJob job,CancellationToken stop)
        {
            string body=JsonSerializer.Serialize(job,Json);
            var j=jobs.Plan(f.Id,id,job.Op,body,f.Time);
            if(j.State=="complete")throw new IOException("AWAITING_REPLICATION");
            if(j.State is not ("planned" or "failed" or "expired"))throw new IOException("AWAITING_RECEIPT");
            if(j.Kind!=job.Op)throw new InvalidDataException("JOB_COLLISION");
            var prepared=await chain.Request(new("prepare",job),stop);
            bool offer=job.Op=="deposit"&&!job.Bot;
            if(prepared.Wire==""||prepared.Height<=0||(!offer&&prepared.Signature==""))
                throw new InvalidDataException("BAD_PREPARATION");
            jobs.Update(j,j with {State=offer?"offered":"signed",Body=body,Wire=prepared.Wire,
                Height=prepared.Height,Signature=prepared.Signature,Changed=f.Time});
        }

        // Exactly one in-flight action advances. Requests never execute inside a combat lock.
        public async Task Reconcile(ProofFrame f,ChainJob j,bool allowSend,CancellationToken stop)
        {
            var job=Decode(j);
            if(job.Mode!=f.Record.Mode||job.Id!=f.Record.Key||!job.Players.SequenceEqual(f.Room.Roster))
                throw new InvalidDataException("JOB_BINDING");
            if(j.State=="confirming"){
                var commit=await chain.Request(new("commit",job,j.Signature),stop);
                if(commit.Status=="failed")throw new InvalidDataException("COMMIT_REJECTED_"+job.Index);
                if(commit.Status!="confirmed"||commit.Landed.Length==0)throw new IOException("BASE_COMMIT_PENDING");
                jobs.Update(j,j with {State="complete",BaseSignature=commit.Landed,Changed=f.Time,Wire=""});
                return;
            }
            var receipt=await chain.Request(new("status",job,j.Signature,j.Height),stop);
            if(receipt.Status=="missing"&&allowSend&&(j.State=="signed"||f.Time-j.Changed>=8)){
                // The bridge rechecks signature history and block height immediately before the same-wire resend.
                receipt=await chain.Request(new("broadcast",job,j.Signature,j.Height,j.Wire),stop);
                if(receipt.Status is "missing" or "pending"){
                    jobs.Update(j,j with {State="submitted",Changed=f.Time});
                    return;
                }
            }
            if(receipt.Status=="confirmed"){
                bool commit=job.Op is "checkpoint" or "return";
                jobs.Update(j,j with {State=commit?"confirming":"complete",Changed=f.Time,Wire=""});
            }
            else if(receipt.Status is "expired" or "failed"){
                jobs.Update(j,j with {State=receipt.Status,Changed=f.Time,Wire=""});
                throw new IOException(receipt.Status=="failed"?"TRANSACTION_FAILED":"BLOCKHASH_EXPIRED");
            }
            else if(f.Time-j.Changed>25)throw new IOException("CONFIRMATION_PENDING");
        }
    }
}
