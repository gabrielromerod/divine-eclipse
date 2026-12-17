using Divine.Combat;
using Divine.Core;

namespace Divine.Api.Composition
{
    /// <summary>Steps every live fight about thirty times a second.</summary>
    public sealed class CombatLoop : BackgroundService
    {
        private readonly MatchDirector _director;
        private readonly CombatHub _hub;
        private readonly ILogger<CombatLoop> _log;

        public CombatLoop(MatchDirector director, CombatHub hub, ILogger<CombatLoop> log)
        {
            _director = director;
            _hub = hub;
            _log = log;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(33));
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try { _director.Run(() => { _hub.Update(_director.Matches); return 0; }); }
                catch (Exception error) { _log.LogError(error, "Combat step failed"); }
            }
        }
    }
}
