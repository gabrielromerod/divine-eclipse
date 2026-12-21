using System.Buffers;
using System.Text.Json;
using Divine.Combat;
using DivineEclipse.Arena;

namespace Divine.Tests;

public partial class CombatTests
{
    // One protocol 2 frame for the first seat, parsed back the way a client would read it.
    private static JsonElement Second(MatchCombat fight, MatchRig rig, FrameWriter.Baseline viewer, long lastEvent = 0, int seat = 0)
    {
        fight.Rows(fresh: true);
        var bytes = new ArrayBufferWriter<byte>();
        using var writer = new Utf8JsonWriter(bytes);
        FrameWriter.Write(writer, fight, rig.Match, Wallets[seat], lastEvent, viewer);
        return JsonDocument.Parse(bytes.WrittenMemory.ToArray()).RootElement;
    }

    [Fact]
    public void ProtocolTwoSendsAWholeFrameThenOnlyWhatChanged()
    {
        var (rig, fight) = Fight();
        var viewer = new FrameWriter.Baseline();
        fight.Game.Units[1].position = fight.Game.Units[0].position + new GroundPoint(3, 0);
        var full = Second(fight, rig, viewer);
        Assert.StartsWith("{\"type\":\"Snapshot\"", full.GetRawText());
        Assert.False(full.GetProperty("delta").GetBoolean());
        Assert.Equal(fight.Game.Units.Length, full.GetProperty("units").GetArrayLength());
        var rival = full.GetProperty("units")[1];
        Assert.Equal(UnitState.Everything, rival.GetProperty("f").GetInt32());
        Assert.Equal(fight.Game.Units[1].Name, rival.GetProperty("name").GetString());
        Assert.False(full.GetProperty("reuseWorld").GetBoolean());
        Assert.Equal(4, full.GetProperty("you").GetProperty("cooldowns").GetArrayLength());

        var idle = Second(fight, rig, viewer);
        Assert.True(idle.GetProperty("delta").GetBoolean());
        Assert.Empty(idle.GetProperty("units").EnumerateArray());
        foreach (string absent in new[] { "zone", "armor", "world", "events", "shots" }) Assert.False(idle.TryGetProperty(absent, out _));
        Assert.False(idle.GetProperty("you").TryGetProperty("cooldowns", out _));
        Assert.False(idle.GetProperty("you").TryGetProperty("unlocked", out _));
        Assert.True(idle.GetRawText().Length < 200);

        // The fortieth frame is whole again, exactly as in the first protocol.
        JsonElement last = idle;
        for (int i = 2; i <= 40; i++) last = Second(fight, rig, viewer);
        Assert.False(last.GetProperty("delta").GetBoolean());
        Assert.True(Second(fight, rig, new FrameWriter.Baseline()).GetProperty("units").GetArrayLength() > 1);
    }

    [Fact]
    public void ProtocolTwoSendsMaximumHealthLevelAndDurabilityWhenTheyChange()
    {
        var (rig, fight) = Fight();
        var viewer = new FrameWriter.Baseline();
        var rival = fight.Game.Units[1];
        rival.position = fight.Game.Units[0].position + new GroundPoint(3, 0);
        Second(fight, rig, viewer);
        Assert.Empty(Second(fight, rig, viewer).GetProperty("units").EnumerateArray());

        float before = rival.MaxHp;
        Assert.True(rival.Xp.Grant("test-levels", 100_000));
        Assert.True(rival.Xp.Level > 1 && rival.MaxHp > before);
        var row = Assert.Single(Second(fight, rig, viewer).GetProperty("units").EnumerateArray());
        Assert.Equal(UnitState.Stats, row.GetProperty("f").GetInt32());
        Assert.Equal(rival.Xp.Level, row.GetProperty("level").GetInt32());
        Assert.Equal(Math.Round(rival.MaxHp, 2), row.GetProperty("max").GetDouble());
        Assert.False(row.TryGetProperty("x", out _));
        Assert.False(row.TryGetProperty("name", out _));

        // A real hit: the armor's durability drops and the row carries it in the frame after the damage.
        fight.Game.Units[0].position = default;
        rival.position = new GroundPoint(5, -2);
        long armor = fight.ArmorLeft(Wallets[1]).Sum();
        fight.AdvanceStep();
        Second(fight, rig, viewer);
        fight.Submit(Wallets[0], 0, rival.position, true, fight.Steps);
        bool sent = false;
        for (int i = 0; i < 24 && !sent; i++)
        {
            fight.AdvanceStep();
            foreach (var unit in Second(fight, rig, viewer).GetProperty("units").EnumerateArray())
                if (unit.GetProperty("id").GetInt32() == 1 && (unit.GetProperty("f").GetInt32() & UnitState.Stats) != 0)
                    sent = unit.GetProperty("durability").GetInt64() == fight.ArmorLeft(Wallets[1]).Sum();
        }
        Assert.True(sent && fight.ArmorLeft(Wallets[1]).Sum() < armor);

        Second(fight, rig, viewer);
        rival.hp -= 10;
        row = Assert.Single(Second(fight, rig, viewer).GetProperty("units").EnumerateArray());
        Assert.Equal(UnitState.Vitals, row.GetProperty("f").GetInt32());
        Assert.False(row.TryGetProperty("max", out _));
    }

    [Fact]
    public void ProtocolTwoConcealsAUnitOutOfSightAndSendsItWholeWhenItReturns()
    {
        var (rig, fight) = Fight();
        var viewer = new FrameWriter.Baseline();
        var rival = fight.Game.Units[1];
        var near = fight.Game.Units[0].position + new GroundPoint(3, 0);
        rival.position = near;
        Second(fight, rig, viewer);
        rival.position = new GroundPoint(79, 79);
        var masked = Assert.Single(Second(fight, rig, viewer).GetProperty("units").EnumerateArray());
        Assert.Equal(UnitState.Masked, masked.GetProperty("f").GetInt32());
        foreach (string hidden in new[] { "x", "z", "hp", "max", "level", "durability", "name", "slot" }) Assert.False(masked.TryGetProperty(hidden, out _));
        // Moving while concealed tells the viewer nothing.
        rival.position = new GroundPoint(70, 79);
        rival.hp -= 5;
        Assert.Empty(Second(fight, rig, viewer).GetProperty("units").EnumerateArray());
        rival.position = near;
        var back = Assert.Single(Second(fight, rig, viewer).GetProperty("units").EnumerateArray());
        Assert.Equal(UnitState.Everything, back.GetProperty("f").GetInt32());
        Assert.Equal(rival.Name, back.GetProperty("name").GetString());
    }
}
