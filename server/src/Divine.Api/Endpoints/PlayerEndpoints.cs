using Divine.Api.Logging;
using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>The signed-in player: profile and the matchmaking queue.</summary>
    public static class PlayerEndpoints
    {
        private const long FaucetAmount = 20 * Lamports.PerMilliSol;

        public static void MapPlayer(this IEndpointRouteBuilder app)
        {
            app.MapGet("/me", (HttpContext http, AuthService auth, MatchDirector director,
                ICustodyPort custody, IProfileStore profiles, Divine.Api.Composition.ChainGate gate) =>
            {
                string wallet = http.Wallet(auth);
                return director.Run(() => Results.Ok(new
                {
                    wallet,
                    payWallet = gate.PayAddress(wallet),
                    balance = custody.WalletBalance(wallet),
                    name = profiles.Info(wallet).Name,
                    country = profiles.Info(wallet).Country,
                    wins = profiles.Wins(wallet),
                    queued = director.IsQueued(wallet),
                    openMatchId = director.OpenMatchOf(wallet),
                    history = MatchViews.History(director, wallet),
                }));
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

            // Links the Solana wallet this account pays tickets from and receives winnings in. The player signs a
            // challenge issued for that address (POST /auth/challenge) to prove they hold it. It never changes afterwards.
            app.MapPost("/me/wallet", (LinkWalletRequest request, HttpContext http, AuthService auth,
                Divine.Api.Composition.ChainGate gate, Divine.Persistence.WalletLinks links, ILogger<AuthService> log) =>
            {
                string account = http.Wallet(auth);
                if (gate.Chain == null) throw new InvalidOperationException("WALLET_LINK_UNAVAILABLE");
                if (!Divine.Solana.SolanaSignatureVerifier.IsAddress(request.Address)) throw new ArgumentException("address");
                if (Divine.Solana.SolanaSignatureVerifier.IsAddress(account) && account != request.Address) throw new InvalidOperationException("WALLET_ALREADY_LINKED");
                if (!auth.Prove(request.Address, request.Challenge, request.Signature)) throw new InvalidOperationException("BAD_SIGNATURE");
                if (!links.Link(account, request.Address))
                    throw new InvalidOperationException(links.AddressOf(account) != null ? "WALLET_ALREADY_LINKED" : "WALLET_TAKEN");
                log.LogInformation("{Account} linked wallet {Address}", account.Tag(), request.Address.Tag());
                return Results.Ok(new { payWallet = request.Address });
            });

            // Simulated test SOL for the signed-in player while the real wallet is not connected (rule G23).
            app.MapPost("/me/faucet", (HttpContext http, AuthService auth, ICustodyPort custody, IFaucet faucet, Divine.Api.Composition.ChainGate gate) =>
            {
                string wallet = http.Wallet(auth);
                if (gate.Pays(wallet)) throw new InvalidOperationException("USE_DEVNET_FAUCET");
                if (custody.WalletBalance(wallet) >= FaucetAmount) throw new InvalidOperationException("FAUCET_NOT_NEEDED");
                return Results.Ok(new { balance = faucet.Grant(wallet, FaucetAmount, "player faucet") });
            });

            app.MapPost("/queue", (QueueRequest request, HttpContext http, AuthService auth, MatchDirector director, ILogger<MatchDirector> log) =>
            {
                string wallet = http.Wallet(auth);
                return director.Run(() =>
                {
                    MatchEntry? entry = director.Enqueue(wallet, request.Stake, request.FillBots);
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
