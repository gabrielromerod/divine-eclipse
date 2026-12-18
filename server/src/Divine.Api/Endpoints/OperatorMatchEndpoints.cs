using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>
    /// Operator tools to watch matches and drive play events by hand while the combat simulation
    /// does not exist yet. Each call goes through the same Match rules as real play.
    /// </summary>
    public static class OperatorMatchEndpoints
    {
        public static void MapOperatorMatches(this IEndpointRouteBuilder app)
        {
            app.MapGet("/operator/matches", (HttpContext http, IConfiguration config, MatchDirector director) =>
            {
                http.RequireOperator(config);
                return director.Run(() => Results.Ok(director.Matches.Select(MatchViews.Describe)));
            });

            app.MapGet("/operator/matches/{id}", (string id, HttpContext http, IConfiguration config, MatchDirector director) =>
            {
                http.RequireOperator(config);
                return director.Run(() => Results.Ok(MatchViews.Detail(director.Get(id))));
            });

            Drive<EliminateRequest>(app, "eliminate", (e, b) => e.Match.Eliminate(b.Victim, b.Eliminator));
            Drive<WalletRequest>(app, "abandon", (e, b) => e.Match.Abandon(b.Wallet));
            Drive<TiebreakRequest>(app, "tiebreak", (e, b) => e.Match.SetTiebreak(b.Order));
            Drive<BreakRequest>(app, "break", (e, b) => e.Match.BreakArmor(b.Victim, Enum.Parse<ArmorPiece>(b.Piece, true),
                b.Attackers.Select(a => new Attacker(a.Wallet, a.Damage)).ToList()));

            app.MapPost("/operator/matches/{id}/finish", (string id, HttpContext http, IConfiguration config, MatchDirector director) =>
            {
                http.RequireOperator(config);
                return director.Run(() =>
                {
                    MatchEntry entry = director.Get(id);
                    if(entry.Mode=="solana")throw new InvalidOperationException("FORBIDDEN");
                    director.Complete(entry);
                    return Results.Ok(MatchViews.Outcome(entry));
                });
            });

            app.MapPost("/operator/matches/{id}/cancel", (string id, HttpContext http, IConfiguration config, MatchDirector director) =>
            {
                http.RequireOperator(config);
                return director.Run(() =>
                {
                    MatchEntry entry = director.Get(id);
                    entry.Match.Cancel();
                    return Results.Ok(MatchViews.Outcome(entry));
                });
            });
        }

        /// <summary>Registers an operator action on a match that takes a JSON body.</summary>
        private static void Drive<TBody>(IEndpointRouteBuilder app, string name, Action<MatchEntry, TBody> action)
        {
            app.MapPost("/operator/matches/{id}/" + name, (string id, TBody body, HttpContext http,
                IConfiguration config, MatchDirector director) =>
            {
                http.RequireOperator(config);
                return director.Run(() =>
                {
                    MatchEntry entry = director.Get(id);
                    if(entry.Mode=="solana")throw new InvalidOperationException("FORBIDDEN");
                    action(entry, body);
                    return Results.Ok(MatchViews.Describe(entry));
                });
            });
        }
    }
}
