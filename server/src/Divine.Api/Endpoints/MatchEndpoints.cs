using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>A match as its players see it: status, payment, leaving, ledger and results.</summary>
    public static class MatchEndpoints
    {
        public static void MapMatches(this IEndpointRouteBuilder app)
        {
            app.MapGet("/matches/{id}", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
            {
                string wallet = http.Wallet(auth);
                return director.Run(() => Results.Ok(MatchViews.Describe(RequestContext.MemberMatch(director, id, wallet))));
            });

            app.MapPost("/matches/{id}/payment-intent", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
            {
                string wallet = http.Wallet(auth);
                return director.Run(() =>
                {
                    MatchEntry entry = RequestContext.MemberMatch(director, id, wallet);
                    if (entry.Match.State != MatchState.Funding) throw new InvalidOperationException("WRONG_STATE");
                    return Results.Ok(new
                    {
                        amount = Usdc.Ticket + entry.Match.StakeOf(wallet),
                        ticket = Usdc.Ticket,
                        stake = entry.Match.StakeOf(wallet),
                        deadline = entry.Match.PhaseEndsAt,
                    });
                });
            });

            app.MapPost("/matches/{id}/payment-confirm", (string id, PaymentConfirmRequest body, HttpContext http,
                AuthService auth, MatchDirector director) =>
            {
                string wallet = http.Wallet(auth);
                if (string.IsNullOrWhiteSpace(body.Signature)) throw new InvalidOperationException("PAYMENT_NOT_FOUND");
                return director.Run(() =>
                {
                    MatchEntry entry = RequestContext.MemberMatch(director, id, wallet);
                    CollectStatus status = entry.Match.Pay(wallet);
                    if (status == CollectStatus.InsufficientFunds) throw new InvalidOperationException("BALANCE_SHORT");
                    return Results.Ok(new { payment = status.ToString(), state = entry.Match.State.ToString() });
                });
            });

            app.MapPost("/matches/{id}/leave", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
            {
                string wallet = http.Wallet(auth);
                return director.Run(() =>
                {
                    MatchEntry entry = RequestContext.MemberMatch(director, id, wallet);
                    if (entry.Match.State == MatchState.Funding) entry.Match.Cancel();
                    else entry.Match.Abandon(wallet);
                    return Results.Ok(new { state = entry.Match.State.ToString() });
                });
            });

            app.MapGet("/matches/{id}/ledger", (string id, HttpContext http, AuthService auth, MatchDirector director, int? after) =>
            {
                string wallet = http.Wallet(auth);
                return director.Run(() =>
                    Results.Ok(MatchViews.Ledger(RequestContext.MemberMatch(director, id, wallet), after ?? 0)));
            });

            app.MapGet("/matches/{id}/result", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
            {
                string wallet = http.Wallet(auth);
                return director.Run(() => Results.Ok(MatchViews.Outcome(RequestContext.MemberMatch(director, id, wallet))));
            });

            app.MapGet("/matches/{id}/settlement", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
            {
                string wallet = http.Wallet(auth);
                return director.Run(() => Results.Ok(MatchViews.Outcome(RequestContext.MemberMatch(director, id, wallet))));
            });
        }
    }
}
