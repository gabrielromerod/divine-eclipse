using Divine.Api.Infrastructure;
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
            // Wallet=solana: real wallets pay on Devnet and the server confirms each payment on-chain.
            services.AddSingleton(sp => ChainSetup.Build(sp.GetRequiredService<IConfiguration>()));
            services.AddHostedService<PayoutWorker>();
            services.AddSingleton<ICustodyPort>(sp =>
            {
                var chain = sp.GetRequiredService<ChainGate>().Chain;
                var simulated = sp.GetRequiredService<SqliteCustody>();
                return chain == null ? simulated
                    : new ChainCustody(simulated, sp.GetRequiredService<ChainPaymentLog>(), sp.GetRequiredService<ChainTransferLog>(), chain, Divine.Solana.SolanaSignatureVerifier.IsAddress);
            });
            services.AddSingleton<IFaucet>(sp => sp.GetRequiredService<SqliteCustody>());
            // Wallet=solana checks real ed25519 signatures from Solana wallets; anything else keeps the simulated one.
            services.AddSingleton<ISignatureVerifier>(sp =>
                sp.GetRequiredService<IConfiguration>()["Wallet"] == "solana"
                    ? new Divine.Solana.SolanaSignatureVerifier()
                    : new DevSignatureVerifier());

            // The real application side.
            services.AddSingleton<IProfileStore, SqliteProfileStore>();
            services.AddSingleton<IMatchHistory, SqliteMatchHistory>();
            services.AddSingleton<ISessionStore, SqliteSessionStore>();
            services.AddSingleton<AuthService>();
            services.AddSingleton(sp =>
            {
                var db = sp.GetRequiredService<SqliteDatabase>();
                return new MatchDirector(
                    sp.GetRequiredService<IClock>(),
                    sp.GetRequiredService<ICustodyPort>(),
                    matchId => new SqliteLedger(db, matchId),
                    sp.GetRequiredService<IProfileStore>(),
                    sp.GetRequiredService<IFaucet>(),
                    sp.GetRequiredService<IConfiguration>().GetValue<long>("BotFillSeconds"),
                    Convert.ToInt32(db.Scalar("SELECT COALESCE(MAX(CAST(SUBSTR(match_id, 2) AS INTEGER)), 0) FROM ledger_events")),
                    sp.GetRequiredService<IMatchHistory>());
            });

            services.AddSingleton(_ => new CombatHub(ArenaData.Load()));
            services.AddHostedService<CombatLoop>();

            services.AddHostedService<TickService>();
            services.AddSingleton<ILeaderboard, SqliteLeaderboard>();
            services.AddHostedService<DemoSeedService>();
            return services;
        }
    }
}
