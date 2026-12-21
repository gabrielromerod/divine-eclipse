using Divine.Combat;
using DivineEclipse.Arena;
using System.Text.Json;

namespace Divine.Tests;

public partial class CombatTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void HumanBasicHitsRivalBotAndDamagesArmor(float lateral)
    {
        var (_, fight) = Fight();
        var game = fight.Game;
        var target = game.Units[1];
        Assert.Contains(Wallets[1], fight.Bots);
        game.Humans.Add(1); // MatchBot uses the command channel to steer this seat.
        game.Units[0].position = default;
        target.position = new GroundPoint(5, -2);
        game.Steer(1, new GroundPoint(0, lateral));
        var before = fight.ArmorLeft(Wallets[1]).Sum();
        fight.AdvanceStep();
        fight.Submit(Wallets[0], 0, target.position, true, fight.Steps);
        for (int i=0;i<24;i++) fight.AdvanceStep();
        Assert.True(fight.ArmorLeft(Wallets[1]).Sum() < before);
    }

    [Fact]
    public void CompactStreamReplacesMaskedRowsAndStartsFreshOnResume()
    {
        var (rig,fight)=Fight();
        var stream=new CombatFrame.Stream();
        JsonElement Read(CombatFrame.Stream? viewer) =>
            JsonSerializer.SerializeToElement(CombatFrame.For(fight,rig.Match,Wallets[0],0,viewer));
        var target=fight.Game.Units[1];
        target.position=fight.Game.Units[0].position;
        var full=Read(stream);
        Assert.False(full.GetProperty("delta").GetBoolean());
        var idle=Read(stream);
        Assert.Empty(idle.GetProperty("units").EnumerateArray());
        Assert.True(idle.GetRawText().Length<full.GetRawText().Length/2);
        target.position=new GroundPoint(79,79);
        var masked=Assert.Single(Read(stream).GetProperty("units").EnumerateArray());
        Assert.True(masked.GetProperty("masked").GetBoolean());
        Assert.False(masked.TryGetProperty("x",out _));
        Assert.False(masked.TryGetProperty("durability",out _));
        Assert.Equal(Read(null).GetRawText(),Read(new CombatFrame.Stream()).GetRawText());
    }

    [Theory]
    [InlineData(100, false)]
    [InlineData(1, false)]
    [InlineData(1, true)]
    public void BotTakesHealthDamageWithPreparationFloor(float hp, bool combat)
    {
        var rig=new MatchRig();
        rig.JoinAll(0,0);
        rig.PayAll();
        if(combat)
        {
            rig.Clock.Advance(Divine.Core.MatchTiming.PreparationSeconds);
            rig.Match.Tick();
        }
        var fight=new MatchCombat(ArenaData.Load(),rig.Match,Wallets,Champions,new[]{Wallets[1]});
        var game=fight.Game;
        game.Humans.Add(1);
        var target=game.Units[1];
        game.Units[0].position=default;
        target.position=new GroundPoint(3,0);
        target.hp=hp;
        fight.AdvanceStep();
        fight.Submit(Wallets[0],0,target.position,true,fight.Steps);
        for(int i=0;i<23;i++)fight.AdvanceStep();
        Assert.True(target.hp<hp || hp==1);
        Assert.Equal(!combat,target.Alive);
        if(!combat && hp==1)Assert.Equal(1,target.hp);
    }
}
