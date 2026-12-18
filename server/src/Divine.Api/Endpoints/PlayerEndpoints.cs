using Divine.Api.Logging;
using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>The signed-in player: profile and the matchmaking queue.</summary>
    public static class PlayerEndpoints
    {
        private const long FaucetAmount = 20 * Usdc.PerUsdc;

        public static void MapPlayer(this IEndpointRouteBuilder app)
        {
            app.MapGet("/me", (HttpContext http, AuthService auth, MatchDirector director,
                ICustodyPort custody, IProfileStore profiles) =>
            {
                var user = http.Player(auth);
                string wallet = user.Wallet;
                long balance = custody.WalletBalance(wallet);
                return director.Run(() =>
                {
                    string? openMatchId = director.OpenMatchOf(wallet);
                    return Results.Ok(new
                    {
                        wallet,
                        mode = user.Mode,
                        balance,
                        name = profiles.Info(wallet).Name,
                        country = profiles.Info(wallet).Country,
                        wins = profiles.Wins(wallet),
                        queued = director.IsQueued(wallet),
                        openMatchId,
                        openMatchAbandoned = openMatchId != null && director.Get(openMatchId).Match.HasAbandoned(wallet),
                        history = MatchViews.History(director, wallet),
                    });
                });
            });

            // Sign-up details: a nickname of 2 to 20 characters and a country from the public list.
            app.MapPut("/me/profile", (ProfileRequest request, HttpContext http, AuthService auth, IProfileStore profiles) =>
            {
                string wallet = http.Wallet(auth);
                string name = (request.Name ?? "").Trim();
                if (name.Length < 2 || name.Length > 20) throw new ArgumentException("name");
                if (!Countries.Exists(request.Country ?? "")) throw new ArgumentException("country");
                profiles.SetInfo(wallet, name, request.Country!);
                return Results.Ok(new { name, country = request.Country });
            });

            // Test USDC for the signed-in player while the real wallet is not connected (rule G23).
            app.MapPost("/me/faucet", (HttpContext http, AuthService auth, ICustodyPort custody, IFaucet faucet) =>
            {
                var user = http.Player(auth);
                string wallet = user.Wallet;
                if (user.Mode == "solana") throw new InvalidOperationException("USE_DEVNET_FAUCET");
                if (custody.WalletBalance(wallet) >= FaucetAmount) throw new InvalidOperationException("FAUCET_NOT_NEEDED");
                return Results.Ok(new { balance = faucet.Grant(wallet, FaucetAmount, "player faucet") });
            });

            app.MapPost("/queue", (QueueRequest request, HttpContext http, AuthService auth, MatchDirector director, ILogger<MatchDirector> log) =>
            {
                var user = http.Player(auth);
                string wallet = user.Wallet;
                if (request.Mode != null && user.Mode != request.Mode) throw new InvalidOperationException("MODE_MISMATCH");
                // Older callers omit pieces. Check their default distribution before reserving a seat.
                if (request.Pieces == null && request.Stake is >= 0 and <= Usdc.MaxEntryStake)
                    ArmorTiers.Validate(ArmorCurve.PieceValues(request.Stake));
                return director.Run(() =>
                {
                    MatchEntry? entry = director.Enqueue(wallet, request.Stake, request.FillBots, user.Mode, request.Difficulty, request.Pieces);
                    log.LogInformation("{Wallet} joined the queue (stake {Stake}) -> {Result}", wallet.Tag(), request.Stake, entry == null ? "waiting" : "match " + entry.Id);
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
