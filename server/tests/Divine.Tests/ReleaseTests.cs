using Divine.Core;
using Divine.Fakes;
using Divine.Persistence;

namespace Divine.Tests;

public class ReleaseTests
{
    [Fact]
    public void ConfiguredPairWaitAndRetainedArchive()
    {
        using var db = TestKit.Database();
        var bank = new SqliteCustody(db);
        var time = new ManualClock(1000);
        var d = new MatchDirector(time, bank, id => new SqliteLedger(db,id),
            new SqliteProfileStore(db), bank) { SimulatedPair=true, PairWaitSeconds=7 };
        for (int n=1; n<=100; n++)
        {
            d.Enqueue("one",0);
            d.Enqueue("two",0);
            time.Advance(6);
            d.Tick();
            Assert.Empty(d.Running);
            time.Advance(1);
            d.Tick();
            var room = Assert.Single(d.Running);
            Assert.Equal(2,room.Bots.Count);
            d.ForgetFinishedSteps();
            Assert.Single(d.Running);
            room.Match.Cancel();
            d.ForgetFinishedSteps();
            Assert.Empty(d.Running);
            Assert.Same(room,d.Get("m"+n));
        }
        Assert.Equal(100,d.Matches.Count);
    }
}
