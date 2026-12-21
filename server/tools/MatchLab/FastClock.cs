using Divine.Combat;
using Divine.Core;
using Divine.Fakes;

namespace Divine.MatchLab
{
    // 10x wall-time for isolated offline tests. Keep the same number of 30 Hz physics steps.
    public sealed class FastClock(IClock clock,MatchDirector director,CombatHub hub) : BackgroundService
    {
        internal static void Batch(GameEngine engine,Match match,int steps)
        {
            for(int n=0;n<steps && !match.CanFinish;n++) engine.AdvanceStep();
        }

        protected override async Task ExecuteAsync(CancellationToken stop)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(20));
            int frame = 0;
            const int steps = 6; // Five iterations per game second, 30 steps in total.
            while (await timer.WaitForNextTickAsync(stop))
                director.Run(() =>
                {
                    var matches = director.Matches;
                    foreach (var room in matches)
                    {
                        if (room.Match.Result != null) { hub.Forget(room.Id); continue; }
                        if (!room.Match.Live && room.Match.State != MatchState.Ending) continue;
                        var engine = hub.Ensure(room);
                        Batch(engine,room.Match,steps);
                    }
                    if (++frame == 5)
                    {
                        ((ManualClock)clock).Advance(1);
                        director.Tick();
                        frame = 0;
                    }
                    hub.Signal();
                    return 0;
                });
        }
    }
}
