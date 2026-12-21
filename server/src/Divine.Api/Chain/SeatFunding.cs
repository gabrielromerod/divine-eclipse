using Divine.Core;
using Divine.Api.Composition;
using Divine.Persistence;

namespace Divine.Api.Chain
{
    public sealed class SeatFunding(MatchDirector director,ChainPaymentLog payments,ChainJobs jobs,
        ProofStore store,JobPump pump,IRollup bridge,RefundReview refunds,Composition.BotFunds funds,IConfiguration? config=null)
    {
        public static string Ticket(int seat)=>"deposit:"+seat;

        // Observe the program-owned table even when Unity died after signing.
        public async Task<bool> Step(ProofFrame f,Receipts receipts,CancellationToken stop)
        {
            for(int i=0;i<4;i++)
            {
                long amount=receipts.Received[i];
                string wallet=f.Room.Roster[i];
                if(f.Book.Incoming[i]==amount)continue;
                var job=f.Job(Ticket(i));
                if(amount==0 && job?.State=="complete")throw new IOException("RECEIPT_PENDING");
                if(amount<=0 || !f.Quotes.Contains(new ChainQuote(i,wallet,amount)) || job==null)
                    throw new InvalidDataException("DEPOSIT_MISMATCH_"+i);
                if(job.InFlight)return true;
                if(job.State!="complete")
                {
                    var proof=await bridge.Request(new("find",JobPump.Decode(job)),stop);
                    if(proof.Signature=="")throw new IOException("LOOKING_UP_RECEIPT");
                    jobs.Update(job,job with {State="complete",Signature=proof.Signature,Wire="",Changed=f.Time});
                    return true;
                }
                director.Run(()=>
                {
                    var e=director.Get(f.Id);
                    if(!payments.Record(job.Signature,e.Id,wallet,amount))throw new InvalidDataException("SIGNATURE_REUSED");
                    if(e.Match.State==MatchState.Cancelled) refunds.Late(e,wallet,amount,f.Time);
                    else
                    {
                        if(e.Match.Pay(wallet) is not (CollectStatus.Collected or CollectStatus.AlreadyCollected))
                            throw new InvalidDataException("UNCONFIRMED_SEAT");
                        director.Seats?.OnHumanPayments(e);
                        foreach(string bot in e.Bots.Where(e.StakeReasons.ContainsKey))
                            store.Quote(e.Id,Array.IndexOf(f.Room.Roster,bot),bot,Usdc.Ticket+e.Match.StakeOf(bot));
                    }
                    return 0;
                });
                return true;
            }
            if(f.Room.State!=MatchState.Funding)return false;
            long remaining=f.Room.Created+config.Sign()-f.Room.Now;

            foreach(var quote in f.Quotes)
            {
                int i=quote.Seat;
                bool bot=f.Room.Bots.Contains(quote.Wallet);
                long window=remaining+(bot?config.Grace():0);
                if(window<=0)continue;
                if(bot && f.Room.Roster.Except(f.Room.Bots).Except(f.Room.Paid).Any())continue;
                if(receipts.Received[i]>0)continue;
                var job=f.Job(Ticket(i));
                if(job?.State=="complete")throw new IOException("RECEIPT_PENDING");
                if(job?.State=="offered" && JobPump.Decode(job).Until>=f.Time)continue;
                if(job?.State=="offered"){
                    jobs.Update(job,job with {State="expired",Changed=f.Time,Wire=""});return true;
                }
                // A reserve failure cannot interrupt already signed receipts or strand a partially paid room.
                if(f.Room.Paid.Length==0 && !funds.CanStart(f.Id)) throw new IOException("TREASURY_RESERVE");
                var request=f.For("deposit") with {Amount=quote.Amount,Seat=i,
                    Until=f.Time+Math.Min(window,config.Sign()),Bot=bot};
                await pump.Prepare(f,Ticket(i),request,stop);
                return true;
            }
            // The program receipts agree with the ledger and every outstanding quote is
            // waiting for a human. Avoid polling Devnet at the sender's 200 ms cadence.
            // Signed tickets still reconcile through the in-flight path on the next read.
            store.Save(f.Record with {Status="pending",RetryAt=f.Time+1,
                FirstFailure=null,Failures=0,Reason=""});
            return true;
        }
    }
}
