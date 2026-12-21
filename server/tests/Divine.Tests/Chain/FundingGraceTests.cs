using Divine.Api.Chain;
using Divine.Core;

namespace Divine.Tests.Chain;

public class FundingGraceTests
{
    private static void Advance(ProofRig r,int seconds)
    {
        r.Time.Advance(seconds);
        r.Now+=seconds;
        r.Rooms.Run(()=>{r.Rooms.Tick();return 0;});
    }

    private static async Task Sign(ProofRig r,int count)
    {
        r.Store.Quote("m1",0,"north",2_000_000);
        r.Store.Quote("m1",1,"east",5_000_000);
        for(int n=0;n<12 && r.Jobs.All("m1").Count(j=>j.State=="offered")<2;n++)await r.Step();
        var offers=r.Jobs.All("m1").Where(j=>j.State=="offered").ToList();
        Assert.Equal(2,offers.Count);
        foreach(var j in offers.Take(count))
            r.Jobs.Update(j,j with {State="signed",Signature="fixture-"+j.Id,Changed=r.Now});
    }

    [Fact]
    public async Task M6BothHumansPaidLastBotObservedAfterOriginalDeadline()
    {
        using var r=new ProofRig(waiting:true,pair:true);
        await Sign(r,2);
        var m=r.Rooms.Get("m1").Match;
        for(int i=0;i<32 && m.Paid.Count<3;i++)await r.Step();
        Assert.Equal(3,m.Paid.Count);
        Advance(r,61);
        Assert.Equal(MatchState.Funding,m.State);
        for(int i=0;i<12 && !m.Live;i++)await r.Step();
        Assert.Equal(MatchState.Preparation,m.State);
        Assert.Equal(4,m.Paid.Count);
        Assert.Equal(11_000_000,r.Er.Received.Sum());
        Assert.All(r.Er.Attempts.Values,n=>Assert.Equal(1,n));
    }

    [Theory]
    [InlineData(1,60)]
    [InlineData(2,75)]
    public async Task UnpaidOrUnverifiedEventuallyCancels(int count,int deadline)
    {
        using var r=new ProofRig(waiting:true,pair:true);
        await Sign(r,count);
        Advance(r,deadline-1);
        Assert.Equal(MatchState.Funding,r.Rooms.Get("m1").Match.State);
        Advance(r,1);
        Assert.Equal(MatchState.Cancelled,r.Rooms.Get("m1").Match.State);
        Assert.DoesNotContain(r.Jobs.All("m1"),j=>j.Kind=="deposit"&&JobPump.Decode(j).Bot);
    }

    [Fact]
    public async Task RepeatedRpcErrorsKeepFundingRetriesBounded()
    {
        using var r=new ProofRig(waiting:true,pair:true);
        r.Er.Unavailable=true;
        for(int i=0;i<7;i++){
            await r.Step();
            Assert.InRange(r.Status.RetryAt-r.Now,1L,3L);
        }
    }

    [Fact]
    public void PendingCheckpointsDoNotInheritMinuteLongBackoff()
    {
        using var r=new ProofRig();
        long start=r.Now;
        for(int i=0;i<8;i++){
            r.Policy.Fail(r.Status,r.Now,"CHAIN_UNAVAILABLE",false);
            if(i==7)Assert.Equal(r.Now+60,r.Status.RetryAt);
            r.Now=r.Status.RetryAt;
        }
        for(int i=0;i<7;i++){
            r.Policy.Fail(r.Status,r.Now,"BASE_COMMIT_PENDING",false);
            Assert.Equal(r.Now+3,r.Status.RetryAt);
            Assert.Equal(start,r.Status.FirstFailure);
            r.Now=r.Status.RetryAt;
        }
        r.Policy.Fail(r.Status,start+900,"BASE_COMMIT_PENDING",false);
        Assert.Equal("held",r.Status.Status);
    }
}
