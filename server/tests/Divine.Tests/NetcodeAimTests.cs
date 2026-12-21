using Divine.Api.Realtime;
using Divine.Combat;
using DivineEclipse.Arena;
using System.Reflection;
using System.Text.Json;

namespace Divine.Tests;

public partial class CombatTests
{
    // Two rivals stand within the cursor radius of each other. A third is far from the cursor.
    private static (MatchCombat fight, Fighter me) Crowd()
    {
        var (_, fight, me, _) = Duel();
        fight.Game.Units[2].position = new GroundPoint(5.5f, -2);
        fight.Game.Units[3].position = new GroundPoint(5, 3);
        fight.AdvanceStep();
        return (fight, me);
    }

    private static int Locked(MatchCombat fight, Fighter me, int hint, long observed = -2)
    {
        fight.Submit(Wallets[0], 0, new GroundPoint(5, -2), true, observed == -2 ? fight.Steps : observed, hint, 1);
        fight.AdvanceStep();
        Assert.True(me.Busy);
        return me.locked;
    }

    [Fact]
    public void ATargetHintOnlyChoosesAmongTargetsTheCursorAlreadyAccepts()
    {
        var (fight, me) = Crowd();
        Assert.Equal(1, Locked(fight, me, -1));

        (fight, me) = Crowd();
        Assert.Equal(2, Locked(fight, me, 2));

        (fight, me) = Crowd();
        Assert.Equal(1, Locked(fight, me, 3)); // five metres from the cursor: ignored

        (fight, me) = Crowd();
        Assert.Equal(1, Locked(fight, me, 0)); // the caster itself
        (fight, me) = Crowd();
        Assert.Equal(1, Locked(fight, me, 99));

        (fight, me) = Crowd();
        fight.Net = new NetcodeOptions { TargetHint = false };
        Assert.Equal(1, Locked(fight, me, 2));
    }

    [Fact]
    public void ATargetHintMustHaveBeenVisibleThenAndBeVisibleNow()
    {
        // Out of sight at the observed step, then brought next to the cursor: the history says it was not seen.
        var (fight, me) = Crowd();
        fight.Game.Units[2].position = new GroundPoint(79, 79);
        fight.AdvanceStep();
        long observed = fight.Steps;
        fight.Game.Units[2].position = new GroundPoint(5.5f, -2);
        Assert.Equal(1, Locked(fight, me, 2, observed));

        // Seen at the observed step, out of sight now.
        (fight, me) = Crowd();
        observed = fight.Steps;
        fight.Game.Units[2].position = new GroundPoint(79, 79);
        Assert.Equal(1, Locked(fight, me, 2, observed));
    }

    [Fact]
    public void AnObservedStepOlderThanTheWindowIsClampedAndCounted()
    {
        var (fight, me) = Crowd();
        for (int i = 0; i < 12; i++) fight.AdvanceStep();
        Assert.Equal(0, fight.ClampedRewinds);
        Assert.Equal(2, Locked(fight, me, 2, fight.Steps - 10));
        Assert.Equal(1, fight.ClampedRewinds);
    }

    [Fact]
    public void TheJournalKeepsTheFieldsRecoveryNeedsAndNothingElse()
    {
        var filter = typeof(RoomCommand).GetMethod("Filter", BindingFlags.NonPublic | BindingFlags.Static)!;
        JsonElement Kept(string kind, string json) =>
            (JsonElement)filter.Invoke(null, new object[] { kind, JsonDocument.Parse(json).RootElement })!;
        var attack = Kept("Attack", "{\"x\":1,\"z\":2,\"tick\":9,\"tf\":500,\"target\":2,\"c\":4,\"token\":\"secret\"}");
        Assert.Equal(2, attack.GetProperty("target").GetInt32());
        Assert.Equal(4, attack.GetProperty("c").GetInt32());
        Assert.Equal(500, attack.GetProperty("tf").GetInt32());
        Assert.False(attack.TryGetProperty("token", out _));
        var input = Kept("Input", "{\"mx\":1,\"mz\":0,\"seq\":12,\"extra\":true}");
        Assert.Equal(12, input.GetProperty("seq").GetInt32());
        Assert.False(input.TryGetProperty("extra", out _));
    }
}
