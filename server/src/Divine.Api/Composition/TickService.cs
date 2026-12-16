using Divine.Core;

namespace Divine.Api.Composition
{
    /// <summary>Advances every match on the clock once a second.</summary>
    public sealed class TickService : BackgroundService
    {
        private readonly MatchDirector _director;
        private readonly ILogger<TickService> _log;

        public TickService(MatchDirector director, ILogger<TickService> log)
        {
            _director = director;
            _log = log;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try { _director.Run(() => { _director.Tick(); return 0; }); }
                catch (Exception error) { _log.LogError(error, "Tick failed"); }
            }
        }
    }
}
