using Divine.Api.Http;
using Divine.Core;
using Divine.Fakes;

namespace Divine.Api.Endpoints
{
    /// <summary>Operator tools for test money and time. They need the operator key and never ship to players.</summary>
    public static class OperatorMoneyEndpoints
    {
        public const long MaxGrant = 100 * Usdc.PerUsdc;

        public static void MapOperatorMoney(this IEndpointRouteBuilder app)
        {
            app.MapPost("/operator/grant", (GrantRequest request, HttpContext http, IConfiguration config, IFaucet faucet) =>
            {
                http.RequireOperator(config);
                if (request.Amount <= 0 || request.Amount > MaxGrant) throw new ArgumentOutOfRangeException(nameof(request));
                long balance = faucet.Grant(request.Wallet, request.Amount, request.Note ?? "operator grant");
                return Results.Ok(new { wallet = request.Wallet, balance });
            });

            // What the server owes and has sent on the chain: winnings and refunds.
            app.MapGet("/operator/transfers", (HttpContext http, IConfiguration config, Divine.Persistence.ChainTransferLog log) =>
            {
                http.RequireOperator(config);
                return Results.Ok(log.All().Select(t => new
                {
                    matchId = t.MatchId, wallet = t.Wallet, amount = t.Amount, status = t.Status,
                    signature = t.Signature, attempts = t.Attempts, error = t.Error,
                }));
            });

            app.MapPost("/operator/clock/advance", (AdvanceClockRequest request, HttpContext http,
                IConfiguration config, IClock clock, MatchDirector director) =>
            {
                http.RequireOperator(config);
                if (clock is not ManualClock manual) throw new InvalidOperationException("CLOCK_NOT_MANUAL");
                if (request.Seconds <= 0) throw new ArgumentOutOfRangeException(nameof(request));
                return director.Run(() =>
                {
                    manual.Advance(request.Seconds);
                    director.Tick();
                    return Results.Ok(new { now = clock.NowSeconds });
                });
            });
        }
    }
}
