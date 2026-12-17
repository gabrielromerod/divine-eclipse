using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>A player's totals and latest matches, kept in the database across restarts.</summary>
    public static class StatsEndpoints
    {
        public static void MapStats(this IEndpointRouteBuilder app)
        {
            app.MapGet("/me/stats", (HttpContext http, AuthService auth, IMatchHistory history) =>
            {
                string wallet = http.Wallet(auth);
                PlayerStats s = history.Stats(wallet);
                return Results.Ok(new
                {
                    matches = s.Matches, wins = s.Wins, podiums = s.Podiums, totalWon = s.TotalWon,
                    totalStaked = s.TotalStaked, bestPlace = s.BestPlace,
                    recent = history.Recent(wallet, 10).Select(m => new
                    {
                        id = m.Id, state = m.State, endedAt = m.EndedAt, pot = m.Pot,
                        mine = m.Seats.First(x => x.Wallet == wallet),
                        seats = m.Seats.Select(x => new { wallet = x.Wallet, champion = x.Champion, place = x.Place, payout = x.Payout }),
                    }),
                });
            });
        }
    }
}
