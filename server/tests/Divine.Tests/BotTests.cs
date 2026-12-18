using Divine.Combat;
using Divine.Core;
using DivineEclipse.Arena;
using System.Text.Json;

namespace Divine.Tests
{
    public sealed class BotTests
    {
        [Theory]
        [InlineData("easy")]
        [InlineData("normal")]
        [InlineData("hard")]
        public void AllFourRolesUseLegalCommandsAndCloseTheMatch(string level)
        {
            var rig = new MatchRig();
            rig.JoinAll(0,0); rig.PayAll();
            var match = rig.Match;
            var ids = new[] { "Poseidon","Neith","Amaterasu","Inti" };
            var draws = match.Roster.Select((w,i) => (w, draw:ChampionDraw.Roster.Single(c => c.Champion == ids[i])))
                .ToDictionary(p => p.w,p => p.draw);
            var entry = new MatchEntry("m1",match,rig.Ledger,draws,"simulated",match.Roster,level);
            var engine = new GameEngine(ArenaData.Load());
            engine.Start(new MatchStart(entry));
            var fight = engine.Fight;
            var snapshots = new List<object>();
            int max = (int)(MatchTiming.CombatEndSeconds+MatchTiming.SuddenDeathSeconds+1);
            for (int sec=0;sec<max && !match.CanFinish;sec++)
            {
                for (int step=0;step<30 && !match.CanFinish;step++) engine.AdvanceStep();
                if (sec < 119) Assert.Equal(4,match.Alive.Count);
                if (sec % 2 == 0)
                    snapshots.Add(fight.Game.Units.Take(4).Select(u => new[] {u.position.x,u.position.z,u.hp,u.MaxHp}).ToArray());
                rig.Clock.Advance(1);
                match.Tick();
                if (match.State == MatchState.Ending && !match.CanFinish) engine.AdvanceStep();
            }
            Assert.True(match.CanFinish);
            var result = match.Finish();
            match.Economy.AssertClosed();
            var file = Environment.GetEnvironmentVariable("DIVINE_BOT_EVIDENCE");
            if (!string.IsNullOrEmpty(file))
            {
                var trace = new { level, ids, steps = fight.Steps, snapshots, decisions = fight.Decisions,
                    events = rig.Ledger.Events.Select(e => e.Type), placements = match.FinalStandings,
                    pot = rig.Ledger.Snapshot().Values.Sum(), reserve = result.PlatformReserve };
                File.WriteAllText(Path.Combine(file,level+".json"),JsonSerializer.Serialize(trace,JsonSerializerOptions.Web));
            }
            Assert.Equal(4,match.FinalStandings.Count);
            Assert.Equal(8_000_000,result.PlatformReserve+result.Payouts.Values.Sum());
            Assert.Equal(4,fight.Decisions.Select(d => d.Role).Distinct().Count());
            Assert.Contains(fight.Decisions,d => d.Intent == "cache");
            Assert.Contains(fight.Decisions,d => d.Intent == "camp");
            Assert.Contains(fight.Decisions,d => d.Slot > 0);
            Assert.Contains(fight.Decisions,d => d.Intent == "retreat");
            Assert.Contains(rig.Ledger.Events,e => e.Type == "secure_loot");
            Assert.All(new[] { "engage","flank","protect","kite" }, intent =>
                Assert.Contains(fight.Decisions,d => d.Intent == intent));
            Assert.All(fight.Game.Units.Take(4),u => Assert.True(u.distance > 4, u.Name+" failed to move"));
        }
    }
}
