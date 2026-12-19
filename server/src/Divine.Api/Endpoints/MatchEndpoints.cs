using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>A match as its players see it: status, leaving, ledger, results and settlement.</summary>
    public static class MatchEndpoints
    {
        public static void MapMatches(this IEndpointRouteBuilder app)
        {
            app.MapGet("/matches/{id}", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) => Results.Ok(MatchViews.Describe(entry))));

            app.MapPost("/matches/{id}/leave", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    if (entry.Match.State == MatchState.Funding) entry.Match.Cancel();
                    else entry.Match.Abandon(wallet);
                    return Results.Ok(new { state = entry.Match.State.ToString() });
                }));

            app.MapGet("/matches/{id}/ledger", (string id, HttpContext http, AuthService auth, MatchDirector director, int? after) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) => Results.Ok(MatchViews.Ledger(entry, after ?? 0))));

            app.MapGet("/matches/{id}/result", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) => Results.Ok(MatchViews.Outcome(entry))));

            app.MapGet("/matches/{id}/settlement", (string id, HttpContext http, AuthService auth, MatchDirector director, Divine.Persistence.ChainTransferLog transfers, Divine.Persistence.WalletLinks links) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) =>
                {
                    MatchState state = entry.Match.State;
                    if (state != MatchState.Settled && state != MatchState.Cancelled) throw new InvalidOperationException("NOT_SETTLED");
                    // Chain signatures are public. Only transfers the chain already paid are listed, so a
                    // player never gets a link to a transaction that may still fail.
                    var paid = transfers.All()
                        .Where(t => t.MatchId == entry.Id && t.Status == "paid" && t.Signature.Length > 0)
                        .GroupBy(t => links.AccountOf(t.Wallet) ?? t.Wallet)
                        .ToDictionary(g => g.Key, g => g.First().Signature);
                    return Results.Ok(MatchViews.Outcome(entry, paid));
                }));

            app.MapGet("/matches/{id}/checkpoints", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) =>
                    Results.Ok(entry.Match.Checkpoints.All.Select(ObjectiveViews.Checkpoint))));
        }
    }
}
