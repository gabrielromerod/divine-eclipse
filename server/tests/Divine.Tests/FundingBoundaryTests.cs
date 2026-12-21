using Divine.Api.Composition;
using Divine.Core;
using Divine.Tests.Api;
using Microsoft.Extensions.Configuration;
namespace Divine.Tests;

public sealed class FundingBoundaryTests
{
    [Fact]
    public void WindowsUseTheSameDefaultsAsThePublicRules()
    {
        var config=new ConfigurationBuilder().AddInMemoryCollection().Build();
        Assert.Equal(60,config.Sign());
        Assert.Equal(15,config.Grace());
        config["FundingSeconds"]="45";
        config["ReceiptGraceSeconds"]="9";
        Assert.Equal(45,config.Sign());
        Assert.Equal(9,config.Grace());
    }

    [Fact]
    public async Task NoSimulatedHumansPaidDoesNotLaunchAnUnattendedRoom()
    {
        using var table=await ApiTable.SeatFour();
        await table.Rig.Advance(MatchTiming.FundingSeconds);
        Assert.Equal("Cancelled",await table.State());
    }

    [Fact]
    public void PaidSeatsKeepTheirChampionWhenUnpaidSeatsAreReplaced()
    {
        var rig=new MatchRig();
        rig.JoinAll(0,0);
        var match=rig.Match;
        var e=new MatchEntry("m1",match,rig.Ledger,ChampionDraw.For(match.Roster,11));
        match.Pay("zeus");
        var hero=e.Draws["zeus"];
        Assert.Throws<InvalidOperationException>(()=>e.FillUnpaid());
        rig.Clock.Advance(MatchTiming.FundingSeconds);
        e.FillUnpaid();
        e.FillUnpaid();
        Assert.Equal(3,e.Bots.Count);
        Assert.Same(hero,e.Draws["zeus"]);
        Assert.DoesNotContain("ra",match.Roster);
        Assert.All(e.Bots,w=>Assert.True(BotRoster.IsBot(w)));
        Assert.Single(match.Paid);
    }
}
