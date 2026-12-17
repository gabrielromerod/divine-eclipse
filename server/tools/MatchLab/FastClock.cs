using Divine.Combat;
using Divine.Core;
using Divine.Fakes;

namespace Divine.MatchLab
{
    // 10x wall-time for isolated offline tests. Keep the same number of 30 Hz physics steps.
    public sealed class FastClock(IClock clock,MatchDirector director,CombatHub hub,IConfiguration config) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stop)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(20));
            int frame = 0;
            bool funded=config["Wallet"]=="solana";
            int previous=0;
            while (await timer.WaitForNextTickAsync(stop))
                director.Run(() =>
                {
                    var matches = director.Matches;
                    // Verify deposits on a real-time funding clock. At most double game speed on Devnet.
                    int rate=!funded?10:matches.Any(m=>m.Match.Live)?2:1;
                    if(previous!=rate){frame=0;previous=rate;}
                    int before=frame*30*rate/50;
                    int steps=(frame+1)*30*rate/50-before;
                    foreach (var room in matches)
                    {
                        if (room.Match.Result != null) { hub.Forget(room.Id); continue; }
                        if (!room.Match.Live && room.Match.State != MatchState.Ending) continue;
                        var engine = hub.Ensure(room);
                        for (int n=0;n<steps && !room.Match.CanFinish;n++) engine.AdvanceStep();
                    }
                    if (++frame == 50/rate)
                    {
                        ((ManualClock)clock).Advance(1);
                        director.Tick();
                        frame = 0;
                    }
                    return 0;
                });
        }
    }
}
