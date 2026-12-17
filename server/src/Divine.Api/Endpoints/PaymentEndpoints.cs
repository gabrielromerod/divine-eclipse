using Divine.Api.Http;
using Divine.Core;
using Divine.Fakes;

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
            app.MapPost("/matches/{id}/payment-intent", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    if (entry.Match.State != MatchState.Funding) throw new InvalidOperationException("WRONG_STATE");
                    long stake = entry.Match.StakeOf(wallet);
                    long amount = Usdc.Ticket + stake;
                    return Results.Ok(new
                    {
                        amount,
                        ticket = Usdc.Ticket,
                        stake,
                        reference = SimulatedPayment.Reference(entry.Id, wallet, amount),
                        deadline = entry.Match.PhaseEndsAt,
                    });
                }));

            app.MapPost("/matches/{id}/payment-confirm", (string id, PaymentConfirmRequest body, HttpContext http,
                AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    long amount = Usdc.Ticket + entry.Match.StakeOf(wallet);
                    SimulatedPayment.Verify(SimulatedPayment.Reference(entry.Id, wallet, amount), body.Signature);

                    CollectStatus status = entry.Match.Pay(wallet);
                    // A wallet that was never funded is the same refusal: nothing was collected.
                    if (status == CollectStatus.InsufficientFunds || status == CollectStatus.UnknownWallet)
                        throw new InvalidOperationException("BALANCE_SHORT");
                    return Results.Ok(new { payment = status.ToString(), state = entry.Match.State.ToString() });
                }));
        }
    }
}
