using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>The equipment screen: see what you wear and choose the item on each slot before paying.</summary>
    public static class ArmorEndpoints
    {
        public static void MapArmor(this IEndpointRouteBuilder app)
        {
            app.MapGet("/matches/{id}/armor", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) => Results.Ok(ArmorViews.Loadout(entry, wallet))));

            app.MapPost("/matches/{id}/loadout", (string id, LoadoutRequest body, HttpContext http, AuthService auth, MatchDirector director, Divine.Persistence.ProofStore proofs) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    if(entry.Mode=="solana" && proofs.Quotes(id).Any(q=>q.Wallet==wallet))throw new InvalidOperationException("QUOTE_LOCKED");
                    entry.Match.SetLoadout(wallet, body.Pieces ?? Array.Empty<long>());
                    return Results.Ok(ArmorViews.Loadout(entry, wallet));
                }));
        }

        public sealed class LoadoutRequest { public long[]? Pieces { get; set; } }
    }
}
