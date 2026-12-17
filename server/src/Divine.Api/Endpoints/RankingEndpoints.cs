using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>Public leaderboards of players and countries.</summary>
    public static class RankingEndpoints
    {
        public static void MapRankings(this IEndpointRouteBuilder app)
        {
            app.MapGet("/rankings/players", (ILeaderboard board, int? take) =>
                Results.Ok(board.Top(Math.Clamp(take ?? 10, 1, 50)).Select((p, i) => new
                {
                    rank = i + 1, name = p.Name, country = p.Country, wins = p.Wins, matches = p.Matches, totalWon = p.TotalWon,
                })));

            app.MapGet("/rankings/countries", (ILeaderboard board, int? take) =>
                Results.Ok(board.Countries(Math.Clamp(take ?? 10, 1, 50)).Select((c, i) => new
                {
                    rank = i + 1, country = c.Country, wins = c.Wins, players = c.Players,
                })));
        }
    }
}
