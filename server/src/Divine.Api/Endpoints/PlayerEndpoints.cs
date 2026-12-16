using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>The signed-in player: profile and the matchmaking queue.</summary>
    public static class PlayerEndpoints
    {
        public static void MapPlayer(this IEndpointRouteBuilder app)
        {
            app.MapGet("/me", (HttpContext http, AuthService auth, MatchDirector director,
                ICustodyPort custody, IProfileStore profiles) =>
            {
                string wallet = http.Wallet(auth);
                return director.Run(() => Results.Ok(new
                {
                    wallet,
                    balance = custody.WalletBalance(wallet),
                    wins = profiles.Wins(wallet),
                    queued = director.IsQueued(wallet),
                    openMatchId = director.OpenMatchOf(wallet),
                    history = MatchViews.History(director, wallet),
                }));
            });

            app.MapPost("/queue", (QueueRequest request, HttpContext http, AuthService auth, MatchDirector director) =>
            {
                string wallet = http.Wallet(auth);
                return director.Run(() =>
                {
                    MatchEntry? entry = director.Enqueue(wallet, request.Stake);
                    return entry == null
                        ? Results.Ok(new { status = "queued" })
                        : Results.Ok(new { status = "matched", matchId = entry.Id });
                });
            });

            app.MapDelete("/queue", (HttpContext http, AuthService auth, MatchDirector director) =>
            {
                string wallet = http.Wallet(auth);
                director.Run(() => { director.LeaveQueue(wallet); return 0; });
                return Results.Ok(new { status = "left" });
            });
        }
    }
}
