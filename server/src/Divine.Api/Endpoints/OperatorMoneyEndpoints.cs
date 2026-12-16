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

            app.MapPost("/operator/clock/advance", (AdvanceClockRequest request, HttpContext http,
                IConfiguration config, IClock clock, MatchDirector director) =>
            {
                http.RequireOperator(config);
                if (clock is not ManualClock manual) throw new InvalidOperationException("CLOCK_NOT_MANUAL");
                if (request.Seconds <= 0) throw new ArgumentOutOfRangeException(nameof(request));
                manual.Advance(request.Seconds);
                director.Run(() => { director.Tick(); return 0; });
                return Results.Ok(new { now = clock.NowSeconds });
            });
        }
    }
}
