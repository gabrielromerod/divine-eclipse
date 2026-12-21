using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Divine.Combat;
using DivineEclipse.Arena;

namespace Divine.Tests;

public partial class CombatTests
{
    private static long H(JsonElement value) => (long)Math.Round(value.GetDouble() * 100);
    private static int B(JsonElement row, string name) => row.GetProperty(name).GetBoolean() ? 1 : 0;

    // One line that names everything a viewer knows from a whole frame of the first protocol.
    // The Unity test StreamFixtureTests builds the same line from what its merge produced.
    private static string Picture(JsonElement frame)
    {
        var text = new StringBuilder();
        foreach (var u in frame.GetProperty("units").EnumerateArray())
        {
            text.Append(u.GetProperty("id").GetInt32()).Append(':');
            if (u.TryGetProperty("masked", out _)) { text.Append("m,").Append(B(u, "hero")).Append(',').Append(B(u, "alive")).Append(';'); continue; }
            text.Append(u.GetProperty("name").GetString()).Append(',').Append(B(u, "hero")).Append(',').Append(u.GetProperty("team").GetInt32())
                .Append(',').Append(B(u, "alive")).Append(',').Append(B(u, "hidden")).Append(',').Append(B(u, "moving"));
            foreach (string field in new[] { "x", "z", "dx", "dz", "hp", "max", "shield" }) text.Append(',').Append(H(u.GetProperty(field)));
            foreach (string field in new[] { "slot", "level", "durability" }) text.Append(',').Append(u.GetProperty(field).GetInt64());
            text.Append(';');
        }
        var zone = frame.GetProperty("zone");
        text.Append("zone:").Append(H(zone.GetProperty("radius"))).Append(',').Append(zone.GetProperty("tier").GetInt32()).Append(',').Append(H(zone.GetProperty("rate")));
        text.Append(";armor:").Append(string.Join(",", frame.GetProperty("armor").EnumerateArray().Select(a => a.GetInt32())));
        text.Append(";left:").Append(string.Join(",", frame.GetProperty("you").GetProperty("armorLeft").EnumerateArray().Select(a => a.GetInt64())));
        return text.ToString();
    }

    // A minute of a duel in three seconds: movement, a hit, a level, concealment and a return to view.
    private static IEnumerable<string> Stream()
    {
        var (rig, fight) = Fight();
        var viewer = new FrameWriter.Baseline();
        var rival = fight.Game.Units[1];
        fight.Game.Units[0].position = default;
        rival.position = new GroundPoint(5, -2);
        for (int step = 0; step < 90; step++)
        {
            if (step == 5) fight.Steer(Wallets[0], new GroundPoint(0, 1), 1);
            if (step == 12) fight.Submit(Wallets[0], 0, rival.position, true, fight.Steps);
            if (step == 30) rival.Xp.Grant("fixture-levels", 100_000);
            if (step == 40) fight.Steer(Wallets[0], default, 2);
            if (step == 50) rival.position = new GroundPoint(79, 79);
            if (step == 70) rival.position = fight.Game.Units[0].position + new GroundPoint(4, 0);
            fight.AdvanceStep();
            yield return Second(fight, rig, viewer, long.MaxValue).GetRawText();
            yield return Picture(JsonSerializer.SerializeToElement(CombatFrame.For(fight, rig.Match, Wallets[0], long.MaxValue)));
        }
    }

    private static string FixturePath([CallerFilePath] string here = "") => Path.Combine(Path.GetDirectoryName(here)!, "Fixtures", "net2-stream.txt");

    [Fact]
    public void TheProtocolTwoFixtureTheClientIsTestedAgainstIsCurrent()
    {
        string path = FixturePath();
        string now = string.Join("\n", Stream()) + "\n";
        if (Environment.GetEnvironmentVariable("WRITE_FIXTURES") == "1") File.WriteAllText(path, now);
        // If this fails after a deliberate protocol change, run the test once with WRITE_FIXTURES=1
        // and then the Unity Edit Mode tests, which merge these frames with the client's own code.
        Assert.Equal(File.ReadAllText(path), now);
        string[] lines = now.Split('\n');
        Assert.Contains(lines, line => line.Contains("\"f\":64"));
        Assert.Contains(lines, line => line.Contains("\"f\":16,"));
        Assert.Contains(lines, line => line.Contains("\"delta\":false") && !line.StartsWith(lines[0]));
        Assert.True(lines.Where((_, i) => i % 2 == 1).Distinct().Count() > 40);
    }
}
