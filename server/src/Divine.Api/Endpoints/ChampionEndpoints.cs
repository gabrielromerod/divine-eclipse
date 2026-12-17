using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>Choosing a champion before the match starts, while it is still open or being paid.</summary>
    public static class ChampionEndpoints
    {
        public static void MapChampions(this IEndpointRouteBuilder app)
        {
            app.MapGet("/matches/{id}/champions", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) => Results.Ok(Describe(entry, wallet))));

            app.MapPost("/matches/{id}/pick", (string id, PickRequest request, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    MatchState state = entry.Match.State;
                    if (state != MatchState.Open && state != MatchState.Funding) throw new InvalidOperationException("WRONG_STATE");
                    entry.Picks.Pick(wallet, request.Champion);
                    return Results.Ok(Describe(entry, wallet));
                }));
        }

        private static object Describe(MatchEntry entry, string wallet) => new
        {
            state = entry.Match.State.ToString(),
            open = entry.Match.State == MatchState.Open || entry.Match.State == MatchState.Funding,
            mine = new { champion = entry.Draws[wallet].Champion, locked = entry.Picks.IsLocked(wallet) },
            champions = ChampionDraw.Roster.Select(c => new
            {
                champion = c.Champion,
                pantheon = c.Pantheon,
                // Locked by another player: that player's pantheon cannot be picked at all.
                takenBy = entry.Picks.LockedBy(c.Pantheon) is string who && who != wallet ? who : null,
                mine = entry.Draws[wallet].Champion == c.Champion,
                pantheonMine = entry.Draws[wallet].Pantheon == c.Pantheon,
            }),
        };
    }

    public sealed record PickRequest(string Champion);
}
