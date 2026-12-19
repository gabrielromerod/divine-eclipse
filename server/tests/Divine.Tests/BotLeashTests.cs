using Divine.Combat;
using Divine.Core;
using DivineEclipse.Arena;

namespace Divine.Tests;

public sealed class BotLeashTests
{
    private static (MatchRig rig, MatchCombat fight) Inca(string champion, string level, int x, int z)
    {
        var rig = new MatchRig();
        rig.JoinAll(0, 0);
        rig.PayAll();
        var ids = new[] { "Zeus", "Amaterasu", "Ra", champion };
        var match = rig.Match;
        var draws = match.Roster.Select((w, i) => (w, draw: ChampionDraw.Roster.Single(c => c.Champion == ids[i])))
            .ToDictionary(p => p.w, p => p.draw);
        var entry = new MatchEntry("m1", match, rig.Ledger, draws, "simulated", new[] { match.Roster[3] }, level);
        var engine = new GameEngine(ArenaData.Load());
        engine.Start(new MatchStart(entry));
        engine.Fight.Game.Units[3].position = new GroundPoint(x, z);
        return (rig, engine.Fight);
    }

    public static IEnumerable<object[]> Cases()
    {
        foreach (var level in new[] { "easy", "normal", "hard" })
        foreach (var champion in new[] { "Pachamama", "Inti" })
        foreach (var origin in new[] { (41, -47), (30, -58), (29, -65), (37, -56) })
            yield return new object[] { champion, level, origin.Item1, origin.Item2 };
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void RangedBotClearsCampsWithoutRepeatedHealthResets(string champion, string level, int x, int z)
    {
        var (rig, fight) = Inca(champion, level, x, z);
        var unit = fight.Game.Units[3];
        var camps = fight.Game.Units.Where(u => u.Kind == Camp.Minor && u.Home.id.StartsWith("Inca.")).ToArray();
        Assert.Equal(2, camps.Length);
        int resets = 0, longest = 0, seconds = 0;
        const int rate = MatchCombat.StepsPerSecond;
        for (int s = 0; s < 75; s++)
        {
            for (int j = 0; j < rate; j++)
            {
                float a = camps[0].hp, b = camps[1].hp;
                fight.AdvanceStep();
                if (a < camps[0].hp) resets++;
                if (b < camps[1].hp) resets++;
            }
            var target = fight.Decisions.LastOrDefault()?.Target;
            seconds = camps.Any(u => u.Id == target) ? seconds + 1 : 0;
            longest = Math.Max(longest, seconds);
            rig.Clock.Advance(1);
            rig.Match.Tick();
        }
        var evidence = Environment.GetEnvironmentVariable("DIVINE_BOT_EVIDENCE");
        if (!string.IsNullOrEmpty(evidence))
            File.WriteAllText(Path.Combine(evidence, $"leash-{champion}-{level}-{x}-{z}.json"),
                System.Text.Json.JsonSerializer.Serialize(new { champion, level, x, z, longest, resets, unit.clears }));
        Assert.Equal(0, resets);
        Assert.True(unit.clears >= 2, $"Only {unit.clears} camps cleared in 75 seconds");
        Assert.True(longest < 40, $"Longest uninterrupted chase {longest}s, {resets} health resets, {unit.clears} clears");
    }
}
