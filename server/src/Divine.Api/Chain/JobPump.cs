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

        // A crash between landing and observing status must never cause a second payment.
        public async Task Reconcile(ProofFrame f,ChainJob j,RollupReply net,CancellationToken stop)
        {
            var job=ProofPlan.Validate(f,j);
            var room=net.Room;
            var ledger=net.Active??net.Committed;
            bool observed=job.Op switch {
                "open"=>room!=null,
                "delegate"=>room?.Delegated==true,
                "deposit"=>room?.Received[job.Seat]>0,
                "write"=>ledger?.Sequence>=job.Sequence+job.Rows.Length,
                "checkpoint" or "return"=>Math.Max(net.Active?.Index??0,net.Committed?.Index??0)>=job.Index,
                "settle"=>room?.Closed==true,
                _=>false
            };
            if(observed || j.State=="confirming")
            {
                if(job.Op is "checkpoint" or "return"){
                    var proof=await chain.Request(new("commit",job,j.Signature,j.Height,j.Wire),stop);
                    if(proof.Status=="failed")throw new InvalidDataException("COMMIT_REJECTED_"+job.Index);
                    if(proof.Status!="confirmed"||proof.Landed.Length==0||net.Committed?.Index!=job.Index)
                        throw new IOException("BASE_COMMIT_PENDING");
                    if(net.Committed.Root!=job.Root || net.Committed.Sequence!=job.Sequence ||
                        net.Committed.Sealed!=job.Finish)throw new InvalidDataException("BASE_COMMIT_MISMATCH_"+job.Index);
                    jobs.Update(j,j with {State="complete",BaseSignature=proof.Landed,Changed=f.Time,Wire=""});
                    return;
                }
                if(!observed)throw new IOException("AWAITING_REPLICATION");
                if(job.Op=="deposit" && room!.Received[job.Seat]!=job.Amount)
                    throw new InvalidDataException("DEPOSIT_MISMATCH_"+job.Seat);
                var landed=await chain.Request(new("evidence",job,j.Signature,j.Height,j.Wire),stop);
                if(landed.Status!="confirmed")throw new IOException("VERIFYING_TRANSACTION");
                if(landed.Signature!=j.Signature)throw new InvalidDataException("SIGNATURE_MISMATCH");
                jobs.Update(j,j with {State="complete",Changed=f.Time,Wire=""});
                return;
            }
            if(room?.Closed==true)throw new InvalidDataException("CLOSED_BEFORE_RECEIPT");
            if(job.Op!="open"&&room==null)throw new IOException("ROOM_UNAVAILABLE");
            if(job.Op is "write" or "checkpoint" or "return"){
                if(net.Active==null)throw new IOException("WAITING_FOR_VALIDATOR");
                if(net.Active.Sequence!=job.Sequence||net.Active.Root!=job.Root||net.Active.Sealed||
                    (job.Op!="write"&&net.Active.Index+1!=job.Index))
                    throw new InvalidDataException("INSTRUCTION_ORDER");
            }
            var receipt=await chain.Request(new("status",job,j.Signature,j.Height),stop);
            bool allowSend=job.Op!="deposit"||(!f.Ended && !f.Record.CancelRequested && f.Time<job.Until);
            if(receipt.Status=="missing"&&allowSend&&(j.State=="signed"||f.Time-j.Changed>=8)){
                receipt=await chain.Request(new("broadcast",job,j.Signature,j.Height,j.Wire),stop);
                if(receipt.Status is "missing" or "pending"){
                    jobs.Update(j,j with {State="submitted",Changed=f.Time});
                    return;
                }
            }
            if(receipt.Status=="confirmed"){
                // Read the corresponding state and byte-for-byte transaction on the next pass.
                jobs.Update(j,j with {State="confirming",Changed=f.Time});
            }
            else if(receipt.Status is "expired" or "failed"){
                jobs.Update(j,j with {State=receipt.Status,Changed=f.Time,Wire=""});
                throw new IOException(receipt.Status=="failed"?"TRANSACTION_FAILED":"BLOCKHASH_EXPIRED");
            }
            else if(f.Time-j.Changed>25)throw new IOException("CONFIRMATION_PENDING");
        }
    }
}
