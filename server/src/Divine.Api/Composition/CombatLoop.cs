using System.Diagnostics;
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

        // A 33 ms timer drifts against the 33.33 ms step, so each step ran up to 33 ms late and that delay
        // swept back and forth every few seconds. Waking on the fight's own clock runs a step when it is due.
        private async ValueTask<bool> Next(PeriodicTimer timer, CancellationToken stop)
        {
            double? until = _hub.Net.StepAlignedPump ? _director.Read(_hub.UntilNextStep) : null;
            if (until == null) return await timer.WaitForNextTickAsync(stop);
            // One millisecond past the boundary: the timer is only that precise and the step must be owed.
            try { await Task.Delay(TimeSpan.FromMilliseconds(Math.Ceiling(until.Value * 1000) + 1), stop); }
            catch (OperationCanceledException) { return false; }
            return true;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(33));
            int passes = 0;
            while (await Next(timer, stoppingToken))
            {
                try
                {
                    long asked = Stopwatch.GetTimestamp(), entered = 0;
                    _director.Run(() =>
                    {
                        entered = Stopwatch.GetTimestamp();
                        _hub.Update(_director.Running);
                        // A previous operation persisted the terminal result. Release its combat state first.
                        _director.ForgetFinishedSteps();
                        return 0;
                    });
                    // The pass time includes the store transaction that follows the step.
                    _hub.Stats.Step(entered - asked, Stopwatch.GetTimestamp() - entered);
                    if (++passes % 300 == 0 && _hub.Stats.Take() is string line) _log.LogInformation("Realtime {Counters}", line);
                }
                catch (Exception error) { _log.LogError(error, "Combat step failed"); }
            }
        }
    }
}
