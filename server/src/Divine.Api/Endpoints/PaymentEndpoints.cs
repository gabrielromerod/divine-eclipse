using Divine.Api.Logging;
using Divine.Api.Http;
using Divine.Api.Composition;
using Divine.Core;
using Divine.Fakes;
using Divine.Persistence;
using Divine.Solana;

namespace Divine.Api.Endpoints
{
    /// <summary>
    /// Paying the ticket and stake. The intent names what must be signed and the confirmation is
    /// checked against it. The money itself moves only when custody collects it from the wallet.
    /// </summary>
    public static class PaymentEndpoints
    {
        public static void MapPayments(this IEndpointRouteBuilder app)
        {
            app.MapPost("/matches/{id}/payment-intent", (string id, HttpContext http, AuthService auth, MatchDirector director, ChainGate gate) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    if (entry.Match.State != MatchState.Funding) throw new InvalidOperationException("WRONG_STATE");
                    if (gate.Pays(wallet) && gate.Chain!.Treasury.Length == 0) throw new InvalidOperationException("TREASURY_NOT_SET");
                    long stake = entry.Match.StakeOf(wallet);
                    long amount = Lamports.Ticket + stake;
                    return Results.Ok(new
                    {
                        amount,
                        ticket = Lamports.Ticket,
                        stake,
                        reference = SimulatedPayment.Reference(entry.Id, wallet, amount),
                        deadline = entry.Match.PhaseEndsAt,
                        chain = gate.Pays(wallet)
                            ? new { treasury = gate.Chain!.Treasury, cluster = gate.Chain.Cluster, payer = gate.PayAddress(wallet) } : null,
                    });
                }));

            app.MapPost("/matches/{id}/payment-confirm", (string id, PaymentConfirmRequest body, HttpContext http,
                AuthService auth, MatchDirector director, ChainGate gate, ChainPaymentLog log, ILogger<ChainPaymentLog> logger) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    long amount = Lamports.Ticket + entry.Match.StakeOf(wallet);
                    if (gate.Pays(wallet)) ConfirmOnChain(gate.Chain!, log, entry.Id, wallet, gate.PayAddress(wallet)!, amount, body.Signature);
                    else SimulatedPayment.Verify(SimulatedPayment.Reference(entry.Id, wallet, amount), body.Signature);

                    CollectStatus status = entry.Match.Pay(wallet);
                    logger.LogInformation("Ticket from {Wallet} for match {Match}: {Amount} units, collect {Status}, match {State}", wallet.Tag(), entry.Id, amount, status, entry.Match.State);
                    // A wallet that was never funded is the same refusal: nothing was collected.
                    if (status == CollectStatus.InsufficientFunds || status == CollectStatus.UnknownWallet)
                        throw new InvalidOperationException("BALANCE_SHORT");
                    return Results.Ok(new { payment = status.ToString(), state = entry.Match.State.ToString() });
                }));
        }

        /// <summary>Asks the chain whether the transaction paid exactly this ticket, and remembers it so it cannot be reused.</summary>
        private static void ConfirmOnChain(IChainPayments chain, ChainPaymentLog log, string matchId, string wallet, string payer, long amount, string? signature)
        {
            switch (chain.Verify(signature ?? "", payer, amount))
            {
                case ChainCheck.NotFound: throw new InvalidOperationException("PAYMENT_NOT_FOUND");
                case ChainCheck.Mismatch: throw new InvalidOperationException("PAYMENT_MISMATCH");
            }
            if (!log.Record(signature!, matchId, wallet, amount)) throw new InvalidOperationException("PAYMENT_MISMATCH");
        }
    }
}
