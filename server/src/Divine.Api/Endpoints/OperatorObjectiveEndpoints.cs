using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>
    /// Operator stand-ins for what the game server verifies in play: issuing contracts, altar ticks,
    /// completions, loot pickup and securing, and the relic capture. Each goes through the same
    /// Objectives rules as real play.
    /// </summary>
    public static class OperatorObjectiveEndpoints
    {
        private delegate object Action<TBody>(MatchEntry entry, TBody body, IReadOnlyDictionary<string, string> route);

        public static void MapOperatorObjectives(this IEndpointRouteBuilder app)
        {
            Post<IssueContractRequest>(app, "contracts/issue", (e, b, _) =>
                ObjectiveViews.Contract(e.Match.Objectives.Issue(ObjectiveViews.Kind(b.Kind), b.Recipient)));

            Post<AltarTickRequest>(app, "contracts/{cid}/altar-tick", (e, b, r) =>
            {
                e.Match.Objectives.AltarTick(r["cid"], b.Wallet, b.Tick);
                return ObjectiveViews.Contract(Find(e, r["cid"]));
            });

            Post<WalletRequest>(app, "contracts/{cid}/complete", (e, b, r) =>
            {
                e.Match.Objectives.Complete(r["cid"], b.Wallet);
                return ObjectiveViews.Contract(Find(e, r["cid"]));
            });

            Post<WalletRequest>(app, "loot/{lid}/pickup", (e, b, r) =>
            {
                e.Match.Objectives.Pickup(r["lid"], b.Wallet);
                return ObjectiveViews.Loot(e.Match.Objectives.Loot.Single(d => d.Id == r["lid"]));
            });

            Post<WalletRequest>(app, "loot/{lid}/secure", (e, b, r) =>
            {
                e.Match.Objectives.Secure(r["lid"], b.Wallet);
                return ObjectiveViews.Loot(e.Match.Objectives.Loot.Single(d => d.Id == r["lid"]));
            });

            Post<CaptureRelicRequest>(app, "relic/capture", (e, b, _) =>
            {
                e.Match.Objectives.CaptureRelic(b.Wallet, b.Seconds);
                return ObjectiveViews.Relic(e.Match.Objectives);
            });

            app.MapPost("/operator/matches/{id}/relic/fund", (string id, HttpContext http, IConfiguration config, MatchDirector director) =>
                MatchRoute.AsOperator(http, config, director, id, e =>
                {
                    e.Match.Objectives.FundRelic();
                    return Results.Ok(ObjectiveViews.Relic(e.Match.Objectives));
                }));

            app.MapPost("/operator/matches/{id}/relic/interrupt", (string id, HttpContext http, IConfiguration config, MatchDirector director) =>
                MatchRoute.AsOperator(http, config, director, id, e =>
                {
                    e.Match.Objectives.InterruptRelic();
                    return Results.Ok(ObjectiveViews.Relic(e.Match.Objectives));
                }));
        }

        private static Contract Find(MatchEntry entry, string id) => entry.Match.Objectives.Contracts.Single(c => c.Id == id);

        private static void Post<TBody>(IEndpointRouteBuilder app, string path, Action<TBody> action)
        {
            app.MapPost("/operator/matches/{id}/" + path, (string id, TBody body, HttpContext http,
                IConfiguration config, MatchDirector director) =>
                MatchRoute.AsOperator(http, config, director, id, entry =>
                {
                    var route = http.Request.RouteValues.ToDictionary(p => p.Key, p => p.Value?.ToString() ?? "");
                    return Results.Ok(action(entry, body, route));
                }));
        }
    }
}
