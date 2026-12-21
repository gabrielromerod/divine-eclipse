using Divine.Combat;
using DivineEclipse.Arena;
using System.Text.Json;

namespace Divine.Tests;

public partial class CombatTests
{
    // The human stands at the origin with one rival in basic range. Bots here never act on their own.
    private static (MatchRig rig, MatchCombat fight, Fighter me, Fighter target) Duel()
    {
        var (rig, fight) = Fight();
        fight.Game.Units[0].position = default;
        fight.Game.Units[1].position = new GroundPoint(5, -2);
        fight.AdvanceStep();
        return (rig, fight, fight.Game.Units[0], fight.Game.Units[1]);
    }

    // One basic attack is spent, then time runs until its cooldown is at most 2.5 steps away.
    private static void AlmostReady(MatchCombat fight, Fighter me, Fighter target)
    {
        fight.Submit(Wallets[0], 0, target.position, true, fight.Steps, cast: 1);
        fight.AdvanceStep();
        Assert.Equal((1, CastState.Started), fight.Game.CastOf(0));
        while (me.Busy || me.ready[0] - fight.Game.Clock.Now > 2.5 / MatchCombat.StepsPerSecond) fight.AdvanceStep();
        Assert.False(me.Ready(0));
    }

    [Fact]
    public void AnEarlyCastWaitsForItsCooldownAndNeverFiresBeforeIt()
    {
        var (_, fight, me, target) = Duel();
        AlmostReady(fight, me, target);
        double opens = me.ready[0];
        fight.Submit(Wallets[0], 0, target.position, true, fight.Steps, cast: 2);
        fight.AdvanceStep();
        Assert.Equal((2, CastState.Buffered), fight.Game.CastOf(0));
        Assert.False(me.Busy);
        int waited = 1;
        while (fight.Game.CastOf(0).state == CastState.Buffered) { fight.AdvanceStep(); waited++; }
        Assert.Equal((2, CastState.Started), fight.Game.CastOf(0));
        Assert.True(me.Busy);
        Assert.InRange(waited, 2, 4);
        // The moment the cast began, taken from its own release time, is at or after the cooldown.
        Assert.True(me.release - me.Kit.actions[0].release + 1e-6 >= opens);
    }

    [Fact]
    public void WithoutTheBufferAnEarlyCastIsDroppedAsBefore()
    {
        var (_, fight, me, target) = Duel();
        fight.Net = new NetcodeOptions { CastBufferSteps = 0 };
        AlmostReady(fight, me, target);
        fight.Submit(Wallets[0], 0, target.position, true, fight.Steps, cast: 2);
        fight.AdvanceStep();
        Assert.Equal((2, CastState.Rejected), fight.Game.CastOf(0));
        for (int i = 0; i < 6; i++) { fight.AdvanceStep(); Assert.False(me.Busy); }
    }

    [Fact]
    public void ACastThatCannotFireInsideTheWindowIsRejectedAtOnce()
    {
        var (_, fight, me, target) = Duel();
        fight.Submit(Wallets[0], 0, target.position, true, fight.Steps, cast: 1);
        fight.AdvanceStep();
        while (me.Busy) fight.AdvanceStep();
        Assert.True(me.ready[0] - fight.Game.Clock.Now > 4.0 / MatchCombat.StepsPerSecond);
        fight.Submit(Wallets[0], 0, target.position, true, fight.Steps, cast: 2);
        fight.AdvanceStep();
        Assert.Equal((2, CastState.Rejected), fight.Game.CastOf(0));
    }

    [Fact]
    public void AMovementAckNeverSettlesABufferedCast()
    {
        var (rig, fight, me, target) = Duel();
        AlmostReady(fight, me, target);
        fight.Submit(Wallets[0], 0, target.position, true, fight.Steps, cast: 2);
        fight.Steer(Wallets[0], new GroundPoint(0, 1), 7);
        fight.AdvanceStep();
        Assert.Equal((7, 1L), fight.MoveAck(0));
        Assert.Equal((2, CastState.Buffered), fight.Game.CastOf(0));
        var you = JsonSerializer.SerializeToElement(CombatFrame.For(fight, rig.Match, Wallets[0], 0)).GetProperty("you");
        Assert.Equal(7, you.GetProperty("ack").GetInt32());
        Assert.Equal(1, you.GetProperty("held").GetInt32());
        Assert.Equal(2, you.GetProperty("castId").GetInt32());
        Assert.Equal((int)CastState.Buffered, you.GetProperty("castState").GetInt32());
        while (fight.Game.CastOf(0).state == CastState.Buffered) fight.AdvanceStep();
        Assert.Equal((2, CastState.Started), fight.Game.CastOf(0));

        fight.Net = new NetcodeOptions { InputAck = false, CastStatus = false };
        you = JsonSerializer.SerializeToElement(CombatFrame.For(fight, rig.Match, Wallets[0], 0)).GetProperty("you");
        Assert.Equal(-1, you.GetProperty("ack").GetInt32());
        Assert.Equal(0, you.GetProperty("castId").GetInt32());
    }
}
