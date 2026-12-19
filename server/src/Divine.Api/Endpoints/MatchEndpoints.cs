using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>A match as its players see it: status, leaving, ledger, results and settlement.</summary>
    public static class MatchEndpoints
    {
        private static IResult Leave(MatchEntry entry, string wallet, Divine.Combat.CombatHub hub)
        {
            var game = entry.Match;
            if (game.State == MatchState.Funding) game.Cancel();
            else if (game.State != MatchState.Cancelled && !game.HasAbandoned(wallet))
            {
                if (!game.Alive.Contains(wallet)) throw new InvalidOperationException("WRONG_STATE");
                game.Abandon(wallet);
                hub.Of(entry.Id)?.Remove(wallet);
                entry.Record(wallet, "Leave", "{}");
            }
            return Results.Ok(new { state = game.State.ToString() });
        }

        public static void MapMatches(this IEndpointRouteBuilder app)
        {
            app.MapGet("/matches/{id}", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) => Results.Ok(MatchViews.Describe(entry))));

            app.MapPost("/matches/{id}/leave", (string id, HttpContext http, AuthService auth, MatchDirector director, Divine.Combat.CombatHub hub) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) => Leave(entry, wallet, hub)));

            app.MapPost("/matches/{id}/leave-reviewed", (string id, DepartureReview review, HttpContext http,
                AuthService auth, MatchDirector director, Divine.Combat.CombatHub hub) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    review.Check(entry.Match, wallet);
                    return Leave(entry, wallet, hub);
                }));

            app.MapGet("/matches/{id}/ledger", (string id, HttpContext http, AuthService auth, MatchDirector director, int? after) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) => Results.Ok(MatchViews.Ledger(entry, after ?? 0))));

            app.MapGet("/matches/{id}/result", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) => Results.Ok(MatchViews.Outcome(entry))));

            app.MapGet("/matches/{id}/settlement", (string id, HttpContext http, AuthService auth, MatchDirector director, Divine.Persistence.ChainTransferLog transfers) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) =>
                {
                    MatchState state = entry.Match.State;
                    if (state != MatchState.Settled && state != MatchState.Cancelled) throw new InvalidOperationException("NOT_SETTLED");
                    // Chain signatures are public. Only transfers the chain already paid are listed, so a
                    // player never gets a link to a transaction that may still fail.
                    var paid = transfers.All()
                        .Where(t => t.MatchId == entry.Id && t.Status == "paid" && t.Signature.Length > 0)
                        .GroupBy(t => t.Wallet)
                        .ToDictionary(g => g.Key, g => g.First().Signature);
                    return Results.Ok(MatchViews.Outcome(entry, paid));
                }));

            app.MapGet("/matches/{id}/checkpoints", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) =>
                    Results.Ok(entry.Match.Checkpoints.All.Select(ObjectiveViews.Checkpoint))));
        }
    }
}
