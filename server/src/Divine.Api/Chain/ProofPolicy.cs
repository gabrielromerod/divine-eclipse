using Divine.Persistence;

namespace Divine.Api.Chain
{
    public sealed class ProofPolicy(ProofStore proofs,ChainJobs jobs,ILogger<ProofPolicy> log)
    {
        public const int MaxDelay=900;

        public void Fail(ProofRecord record,long now,string detail,bool mismatch,bool funding=false)
        {
            proofs.Atomic(()=>
            {
                var p=proofs.Get(record.Match)!;
                if(p.Terminal||p.Version!=record.Version)return 0;
                long start=p.FirstFailure??now;
                int count=p.Failures+1;
                bool hold=mismatch||now-start>=MaxDelay;
                // Waiting for an already submitted transaction is normal across consecutive checkpoints.
                // Preserve the original escalation clock and full backoff for actual outages.
                bool pending=detail is "BASE_COMMIT_PENDING" or "AWAITING_REPLICATION" or
                    "VERIFYING_TRANSACTION" or "CONFIRMATION_PENDING" or "WAITING_FOR_UNDELEGATION" or
                    "WAITING_FOR_VALIDATOR";
                long wait=Math.Min(funding||pending?3:60,1L<<Math.Min(6,count-1));
                var next=p with {Status=hold?"held":"delayed", Reason=detail,
                    FirstFailure=start,Failures=count,RetryAt=Math.Min(start+MaxDelay,now+wait)};
                proofs.Save(next);
                if(hold)
                {
                    proofs.Alert(p.Match,now,detail);
                    log.LogError("Settlement held for {Match}. {Detail}",p.Match,detail);
                }
                return 0;
            });
        }

        public void Review(string id,bool cancel,long now)
        {
            proofs.Atomic(()=>
            {
                var record=proofs.Get(id)??throw new InvalidOperationException("NOT_FOUND");
                if(record.Status!="held")throw new InvalidOperationException("WRONG_STATE");
                if(cancel&&jobs.All(id).Any(j=>j.Kind=="settle"&&(j.InFlight||j.State=="complete")))
                    throw new InvalidOperationException("RECONCILE_SIGNATURE_FIRST");
                proofs.Save(record with {Status="pending",FirstFailure=null,RetryAt=now,Failures=0,
                    CancelRequested=cancel||record.CancelRequested,Reason=cancel?"REFUND_REVIEW":"REVERIFY"});
                proofs.Alert(id,now,cancel?"OPERATOR_CANCEL":"OPERATOR_RELEASE");
                return 0;
            });
        }
    }
}
