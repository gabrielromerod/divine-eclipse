using Divine.Core;
using Divine.Fakes;
using Divine.Persistence;

namespace Divine.Tests;

public class DevnetPairTests
{
    private class Seats : IBotSeats
    {
        public List<string> Available(int count) => ["bot1","bot2"];
        public void OnHumanPayments(MatchEntry room) { }
    }

    [Theory]
    [InlineData("guest","one","two",true)]
    [InlineData("one","two","guest",true)]
    [InlineData("one","guest","other",false)]
    public void TrioWaitsForBothDevelopersAndThirdPlayer(string first,string second,string third,bool ready)
    {
        using var db = TestKit.Database();
        var bank = new SqliteCustody(db);
        var time = new ManualClock(1000);
        var d = new MatchDirector(time,bank,id=>new SqliteLedger(db,id),new SqliteProfileStore(db),
            bank,0,0,new SqliteMatchHistory(db))
            { Seats = new Seats(), PairWallet = "one", PairPartner = "two", PairRoom = "m1", PairUntil = 2000, ReservedHumans = 3 };
        d.Enqueue(first,0,false,"solana");
        d.Enqueue(second,0,false,"solana");
        time.Advance(8);
        d.Tick();
        Assert.True(d.IsQueued(first));
        d.Enqueue(third,0,false,"solana");
        d.Tick();
        Assert.Equal(!ready,d.IsQueued(first));
        if (ready) Assert.Single(d.Get("m1").Bots);
    }

    [Theory]
    [InlineData("solana","one","m1",2000,true)]
    [InlineData("solana","other","m1",2000,false)]
    [InlineData("solana","one","m2",2000,false)]
    [InlineData("solana","one","m1",1000,false)]
    [InlineData("simulated","one","m1",2000,false)]
    public void OnlyReservedPair(string mode,string wallet,string room,long until,bool expected)
    {
        using var db = TestKit.Database();
        var bank = new SqliteCustody(db);
        var time = new ManualClock(1000);
        var d = new MatchDirector(time,bank,id=>new SqliteLedger(db,id),new SqliteProfileStore(db),
            bank,0,0,new SqliteMatchHistory(db))
            { Seats = new Seats(), PairWallet = wallet, PairRoom = room, PairUntil = until };
        d.Enqueue("one",0,false,mode);
        time.Advance(5);
        d.Tick();
        Assert.True(d.IsQueued("one"));
        d.Enqueue("two",0,false,mode);
        d.Tick();
        Assert.Equal(!expected,d.IsQueued("one"));
        if(expected) Assert.Equal(2,d.Get("m1").Bots.Count);
    }

    [Theory]
    [InlineData("one","two","simulated",true,true)]
    [InlineData("one","other","solana",false,true)]
    [InlineData("one","two","solana",true,true)]
    [InlineData("one","two","solana",true)]
    [InlineData("two","one","solana",true)]
    [InlineData("one","other","solana",false)]
    [InlineData("other","two","solana",false)]
    [InlineData("one","two","simulated",false)]
    public void RepeatOnlyDesignatedWallets(string first,string second,string mode,bool allowed,bool simulatedPair=false)
    {
        using var db = TestKit.Database();
        var bank = new SqliteCustody(db);
        var time = new ManualClock(1000);
        var d = new MatchDirector(time,bank,id=>new SqliteLedger(db,id),new SqliteProfileStore(db),
            bank,0,10,new SqliteMatchHistory(db))
            { Seats=new Seats(),PairWallet="one",PairPartner="two",RepeatDevPair=true,SimulatedPair=simulatedPair };
        for(int room=11;room<=12;room++){
            d.Enqueue(first,0,false,mode);
            time.Advance(4);
            d.Tick();
            Assert.True(d.IsQueued(first));
            d.Enqueue(second,0,false,mode);
            d.Tick();
            if(!allowed){Assert.True(d.IsQueued(second));return;}
            var e=d.Get("m"+room);
            Assert.Equal(2,e.Bots.Count);
            Assert.Equal(4,e.Match.Roster.Count);
            e.Match.Cancel();
            time.Advance(3600);
        }
    }
}
