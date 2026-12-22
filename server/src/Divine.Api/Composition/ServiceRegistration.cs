using Divine.Api.Chain;
using Divine.Api.Infrastructure;
using Divine.Api.Recovery;
using Divine.Combat;
using Divine.Core;
using Divine.Fakes;
using Divine.Persistence;

namespace Divine.Api.Composition
{
    /// <summary>
    /// Wires the ports to their adapters. This is the only place that knows which adapter serves
    /// each port, so replacing the simulated wallet or ledger with a real one happens here.
    /// </summary>
    public static class ServiceRegistration
    {
        public static IServiceCollection AddDivine(this IServiceCollection services)
        {
            services.AddSingleton<IClock>(sp =>
                sp.GetRequiredService<IConfiguration>()["Clock"] == "manual" ? new ManualClock() : new SystemClock());

            services.AddSingleton(sp => new SqliteDatabase(
                sp.GetRequiredService<IConfiguration>()["Database"] ?? "Data Source=divine.db"));

            // The simulated money and wallet side.
            services.AddSingleton<SqliteCustody>();
            services.AddSingleton<ChainPaymentLog>();
            services.AddSingleton<ChainTransferLog>();
            services.AddSingleton<ProofStore>();
            services.AddSingleton<ChainJobs>();
            // Wallet=solana: real wallets pay on Devnet and the server confirms each payment on-chain.
            services.AddSingleton(sp => ChainSetup.Build(sp.GetRequiredService<IConfiguration>()));
            services.AddSingleton<IRollup,DevnetBridge>();
            services.AddSingleton<TicketService>();
            services.AddSingleton<JobPump>();
            services.AddSingleton<RefundReview>();
            services.AddSingleton<SeatFunding>();
            services.AddSingleton<ProofPolicy>();
            services.AddSingleton<ProofView>();
            services.AddSingleton<RollupRunner>();
            services.AddHostedService<PayoutWorker>();
            services.AddSingleton<ICustodyPort>(sp =>
            {
                var chain = sp.GetRequiredService<ChainGate>().Chain;
                var simulated = sp.GetRequiredService<SqliteCustody>();
                var modes = sp.GetRequiredService<MatchStore>();
                return new ChainCustody(simulated, sp.GetRequiredService<ChainPaymentLog>(),
                    sp.GetRequiredService<ChainTransferLog>(), chain, sp.GetRequiredService<SqliteSessionStore>().IsSolana,
                    id => modes.Mode(id) == "solana");
            });
            services.AddSingleton<IFaucet>(sp => sp.GetRequiredService<SqliteCustody>());
            // Both transports share the same host. The signed challenge fixes the session mode.

            // The real application side.
            services.AddSingleton<IProfileStore, SqliteProfileStore>();
            services.AddSingleton<IMatchHistory, SqliteMatchHistory>();
            services.AddSingleton<SqliteSessionStore>();
            services.AddSingleton<ISessionStore>(sp => sp.GetRequiredService<SqliteSessionStore>());
            services.AddSingleton(sp => new AuthService(sp.GetRequiredService<IClock>(),
                sp.GetRequiredService<ISessionStore>(), new DevSignatureVerifier(),
                sp.GetRequiredService<ChainGate>().Chain != null ? new Divine.Solana.SolanaSignatureVerifier() : null));
            services.AddSingleton<MatchStore>();
            services.AddSingleton<BotFunds>();
            services.AddSingleton<BotSeats>();
            services.AddSingleton<RoomRuntime>();
            services.AddSingleton<RoomRestore>();
            services.AddSingleton(sp =>
            {
                var db = sp.GetRequiredService<SqliteDatabase>();
                var director = new MatchDirector(
                    sp.GetRequiredService<IClock>(),
                    sp.GetRequiredService<ICustodyPort>(),
                    matchId => new SqliteLedger(db, matchId),
                    sp.GetRequiredService<IProfileStore>(),
                    sp.GetRequiredService<IFaucet>(),
                    sp.GetRequiredService<IConfiguration>().GetValue<long>("BotFillSeconds"),
                    sp.GetRequiredService<MatchStore>().NextAfter,
                    sp.GetRequiredService<IMatchHistory>());
                var pair = sp.GetRequiredService<IConfiguration>().GetSection("DevnetPair");
                director.PairWaitSeconds = Math.Max(1, sp.GetRequiredService<IConfiguration>().GetValue("PairWaitSeconds", MatchDirector.DefaultPairWait));
                director.SimulatedPair = sp.GetRequiredService<IConfiguration>().GetValue<bool>("SimulatedPair");
                director.RepeatDevPair = pair.GetValue<bool>("Repeat");
                director.ReservedHumans = pair.GetValue<int>("Humans", 2);
                director.PairWallet = pair["Wallet"];
                director.PairPartner = pair["Partner"];
                director.PairRoom = pair["Room"];
                director.PairUntil = pair.GetValue<long>("Until");
                director.UseStore(sp.GetRequiredService<RoomRuntime>());
                director.Seats = sp.GetRequiredService<BotSeats>();
                sp.GetRequiredService<RoomRestore>().Load(director);
                return director;
            });

            services.AddSingleton(sp => sp.GetRequiredService<IConfiguration>().GetSection("Netcode").Get<NetcodeOptions>() ?? new NetcodeOptions());
            services.AddSingleton(sp => new CombatHub(ArenaData.Load(), sp.GetRequiredService<NetcodeOptions>()));
            services.AddHostedService<CombatLoop>();

            services.AddHostedService<TickService>();
            services.AddSingleton<ILeaderboard, SqliteLeaderboard>();
            services.AddHostedService<DemoSeedService>();
            return services;
        }
    }
}
