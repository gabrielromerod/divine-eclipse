using System;
using System.Linq;
using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class LootAndRelicTests
    {
        private static string Code(Action action) => Assert.Throws<InvalidOperationException>(action).Message;

        [Fact]
        public void EightDropsOfTenCentsTwoPerRegion()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            Assert.Equal(8, rig.Match.Objectives.Loot.Count);
            Assert.Equal(800_000, rig.Match.Objectives.Loot.Sum(d => d.Value));
            Assert.All(Enumerable.Range(0, 4), r => Assert.Equal(2, rig.Match.Objectives.Loot.Count(d => d.Region == r)));
        }

        [Fact]
        public void LootPaysOnlyWhenTheCarrierSecuresIt()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            Objectives objectives = rig.Match.Objectives;
            objectives.Pickup("l1", "zeus");
            Assert.Equal(0, rig.Ledger.Balance(Accounts.Earnings("zeus")));
            Assert.Equal("WRONG_STATE", Code(() => objectives.Pickup("l1", "rah")));
            Assert.Equal("NOT_CARRIED", Code(() => objectives.Secure("l1", "rah")));

            objectives.Secure("l1", "zeus");
            objectives.Secure("l1", "zeus");
            Assert.Equal(100_000, rig.Ledger.Balance(Accounts.Earnings("zeus")));
        }

        [Fact]
        public void AnEliminatedCarrierDropsTheLootBackOnTheMap()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            rig.Match.Objectives.Pickup("l2", "rah");
            rig.Match.Eliminate("rah", "zeus");

            LootDrop drop = rig.Match.Objectives.Loot.Single(d => d.Id == "l2");
            Assert.Equal(LootState.OnMap, drop.State);
            Assert.Null(drop.Carrier);
            Assert.Equal(0, rig.Ledger.Balance(Accounts.Earnings("rah")));
        }

        [Fact]
        public void TheRelicIsFundedAtMinuteTwelveAndPaysTheWholeFundAfterTwentySeconds()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            Assert.Equal("WRONG_STATE", Code(() => rig.Match.Objectives.FundRelic()));

            rig.Clock.Advance(RelicRules.FundAtSeconds - MatchTiming.PreparationSeconds);
            rig.Match.Tick();
            Objectives objectives = rig.Match.Objectives;
            Assert.Equal(RelicState.Funded, objectives.RelicState);
            Assert.True(objectives.RelicFund > 0);
            Assert.Equal(objectives.RelicFund, rig.Ledger.Balance(Accounts.Relic));

            objectives.CaptureRelic("zeus", 15);
            objectives.InterruptRelic();
            objectives.CaptureRelic("zeus", 15);
            Assert.Equal(RelicState.Funded, objectives.RelicState);
            objectives.CaptureRelic("zeus", 5);

            Assert.Equal(RelicState.Captured, objectives.RelicState);
            Assert.Equal(objectives.RelicFund, rig.Ledger.Balance(Accounts.Earnings("zeus")));
            Assert.Equal(0, rig.Ledger.Balance(Accounts.Relic));
        }

        [Fact]
        public void AnUncapturedRelicReturnsToTheBudgetAndTheMatchStillClosesAtZero()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            rig.Clock.Advance(RelicRules.FundAtSeconds - MatchTiming.PreparationSeconds);
            rig.Match.Tick();
            foreach (string loser in new[] { "rah", "inti", "pacha" }) rig.Match.Eliminate(loser, "zeus");

            Settlement result = rig.Match.Finish();

            rig.Match.Economy.AssertClosed();
            Assert.Equal(rig.Funded, rig.WalletsPlusReserve(result));
        }

        [Fact]
        public void BuyingArmorNeedsEarningsAndRespectsTheCap()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            Assert.Equal("BALANCE_SHORT", Code(() => rig.Match.BuyArmor("b1", "zeus", 100_000)));

            rig.Match.Objectives.Pickup("l1", "zeus");
            rig.Match.Objectives.Secure("l1", "zeus");
            rig.Match.BuyArmor("b1", "zeus", 100_000);
            rig.Match.BuyArmor("b1", "zeus", 100_000);
            Assert.Equal(3_100_000, rig.Match.Economy.ArmorValue("zeus"));
            Assert.Equal(0, rig.Ledger.Balance(Accounts.Earnings("zeus")));
        }
    }
}
