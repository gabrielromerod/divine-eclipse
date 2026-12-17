using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Composition
{
    /// <summary>Loads the demo community at startup when SeedDemo=true. Does nothing otherwise.</summary>
    public sealed class DemoSeedService : IHostedService
    {
        private readonly IConfiguration _config;
        private readonly SqliteDatabase _db;
        private readonly IProfileStore _profiles;
        private readonly IMatchHistory _history;
        private readonly ILogger<DemoSeedService> _log;

        public DemoSeedService(IConfiguration config, SqliteDatabase db, IProfileStore profiles, IMatchHistory history, ILogger<DemoSeedService> log)
        { _config = config; _db = db; _profiles = profiles; _history = history; _log = log; }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            if (!_config.GetValue<bool>("SeedDemo")) return Task.CompletedTask;
            DemoSeed.Apply(_db, _profiles, _history);
            _log.LogInformation("Demo community loaded (SeedDemo=true)");
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
