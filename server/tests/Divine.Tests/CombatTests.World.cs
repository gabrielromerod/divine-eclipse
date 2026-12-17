using Divine.Core;
namespace Divine.Tests
{
    public partial class CombatTests
    {
        [Fact]
        public void WalkingOverLootPicksItUpAndAChampionSecuresItInASanctuary()
        {
            var (rig, fight) = Fight();
            var me = fight.Game.Units[0];
            var pickup = fight.World.Map.LootAt("l1")!.Value;
            me.position = pickup;
            fight.World.Step();
            Assert.Equal(LootState.Carried, rig.Match.Objectives.Loot.First(d => d.Id == "l1").State);

            long before = rig.Match.Economy.Balance(Accounts.Earnings("zeus"));
            me.position = fight.World.Map.Sanctuaries[1].Point;
            fight.World.Step();
            Assert.Equal(LootState.Secured, rig.Match.Objectives.Loot.First(d => d.Id == "l1").State);
            Assert.Equal(before + 100_000, rig.Match.Economy.Balance(Accounts.Earnings("zeus")));
        }

        [Fact]
        public void AnAltarPaysTicksToAPlayerStandingOnItAndTheRelicNeedsOneCapturerAlone()
        {
            var (rig, fight) = Fight();
            rig.Clock.Advance(100);
            rig.Match.Tick();
            Assert.Contains(rig.Match.Objectives.Contracts, c => c.Kind == ContractKind.AltarOfFaith);

            fight.Game.Units[0].position = fight.World.Map.Altars[0].Point;
            long before = rig.Match.Economy.Balance(Accounts.Earnings("zeus"));
            for (int second = 0; second < 14; second++) fight.World.Step();
            Assert.Equal(before, rig.Match.Economy.Balance(Accounts.Earnings("zeus")));
            fight.World.Step();
            Assert.Equal(before + ContractRules.AltarTick, rig.Match.Economy.Balance(Accounts.Earnings("zeus")));

            rig.Clock.Advance(RelicRules.FundAtSeconds);
            rig.Match.Tick();
            Assert.Equal(RelicState.Funded, rig.Match.Objectives.RelicState);
            fight.Game.Units[0].position = fight.World.Map.Relic.Point;
            fight.Game.Units[1].position = fight.World.Map.Relic.Point;
            fight.World.Step();
            Assert.Equal(0, rig.Match.Objectives.RelicProgress);
            fight.Game.Units[1].position = fight.World.Map.Sanctuaries[2].Point;
            for (int i = 0; i < RelicRules.CaptureSeconds; i++) fight.World.Step();
            Assert.Equal(RelicState.Captured, rig.Match.Objectives.RelicState);
            Assert.Equal("zeus", rig.Match.Objectives.RelicWinner);
        }

        [Fact]
        public void TheFirstPlayerToReachACacheGetsItsArmorAndNobodyElseDoes()
        {
            var (rig, fight) = Fight();
            var spot = fight.World.Map.Caches[0].Point;
            long budget = rig.Match.Economy.Balance(Accounts.Contracts);
            fight.Game.Units[1].position = spot;
            fight.Game.Units[0].position = spot;
            fight.World.Step();
            var first = rig.Match.Objectives.Caches[0];
            Assert.NotNull(first.TakenBy);
            int taken = rig.Match.Objectives.Caches.Count(c => c.TakenBy != null);
            Assert.Equal(budget - 500_000 * taken, rig.Match.Economy.Balance(Accounts.Contracts));
            Assert.True(rig.Match.Economy.ArmorValue(first.TakenBy!) >= 500_000);
            fight.World.Step(); // a second pass changes nothing
            Assert.Equal(taken, rig.Match.Objectives.Caches.Count(c => c.TakenBy != null));
        }
    }
}
