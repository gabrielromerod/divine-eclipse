using Divine.Core;
using Divine.Persistence;
using Divine.Solana;
using Divine.Api.Http;

namespace Divine.Api.Chain
{
    public sealed class TicketService(ProofStore proofs,ChainJobs jobs,Composition.BotFunds funds)
    {
        public object Intent(MatchEntry e,string wallet)
        {
            var p=proofs.Get(e.Id)??throw new InvalidOperationException("MODE_UNAVAILABLE");
            if(p.Status=="held"||p.CancelRequested||e.Match.Now>=e.Match.PhaseEndsAt)
                throw new InvalidOperationException("PAYMENT_EXPIRED");
            int seat=e.Match.Roster.ToList().IndexOf(wallet);
            var job=jobs.All(e.Id).SingleOrDefault(j=>j.Id==SeatFunding.Ticket(seat));
            if(e.Match.Paid.Count==0 && job==null && !funds.CanStart(e.Id))
                throw new InvalidOperationException("TREASURY_RESERVE");
            long amount=Usdc.Ticket+e.Match.StakeOf(wallet);
            ArmorTiers.Validate(e.Match.PiecesOf(wallet));
            proofs.Quote(e.Id,seat,wallet,amount);
            string state=e.Match.Paid.Contains(wallet)?"confirmed":job?.State??"preparing";
            return new {
                treasury=DevnetBridge.Authority,mint=Composition.ChainSetup.DevnetUsdc,cluster="devnet",
                program=DevnetBridge.ProgramId,room=p.Room,matchKey=p.Key,seat,state,
                until=job==null?0:JobPump.Decode(job).Until,wire=state=="offered"?job!.Wire:"",
                signature=job?.Signature??""
            };
        }

        public IResult Confirm(MatchEntry e,string wallet,PaymentConfirmRequest input)
        {
            int seat=e.Match.Roster.ToList().IndexOf(wallet);
            var job=jobs.All(e.Id).SingleOrDefault(j=>j.Id==SeatFunding.Ticket(seat))
                ??throw new InvalidOperationException("PAYMENT_NOT_FOUND");
            string signature=job.Signature;
            if(job.State=="offered")
            {
                var spec=JobPump.Decode(job);
                var now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if(e.Match.State!=MatchState.Funding||now>=spec.Until||proofs.Get(e.Id)?.Status=="held")
                    throw new InvalidOperationException("PAYMENT_EXPIRED");
                if(spec.Amount!=Usdc.Ticket+e.Match.StakeOf(wallet)||spec.Players[seat]!=wallet||spec.Bot)
                    throw new InvalidOperationException("PAYMENT_MISMATCH");
                var signed=TicketWire.Complete(job.Wire,wallet,input.SignedTransaction,input.Signature);
                jobs.Update(job,job with {State="signed",Wire=signed.Wire,Signature=signed.Signature,Changed=now});
                signature=signed.Signature;
            }
            else if(job.State is "failed" or "expired")throw new InvalidOperationException("PAYMENT_EXPIRED");
            else if(job.State=="planned")throw new InvalidOperationException("PAYMENT_NOT_FOUND");
            else TicketWire.CheckRetry(wallet,signature,job.Wire,input.SignedTransaction,input.Signature);
            bool paid=e.Match.Paid.Contains(wallet);
            return Results.Json(new {payment=paid?"Collected":"Pending",state=e.Match.State.ToString(),signature},
                statusCode:paid?200:202);
        }
    }
}
