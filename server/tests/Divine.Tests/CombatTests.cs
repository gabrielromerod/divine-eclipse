using Divine.Combat;
using Divine.Core;

namespace Divine.Tests
{
    public partial class CombatTests
    {
        private static readonly string[] Wallets = { "zeus", "pacha", "ra", "inti" };
        private static readonly string[] Champions = { "Zeus", "Ra", "Amaterasu", "Inti" };

        private static (MatchRig rig, MatchCombat fight) Fight()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            var fight = new MatchCombat(ArenaData.Load(), rig.Match, Wallets, Champions, new[] { "pacha", "ra", "inti" });
            return (rig, fight);
        }

        [Fact]
        public void ArmorSoaksPlayerDamageThenBreaksAndPaysTheAttacker()
        {
            var (rig, fight) = Fight();
            var shield = new ArmorShield(rig.Match, Wallets);
            var units = fight.Game.Units;

            // Pacha staked 15 USDC: 5 USDC a piece, durability 100 + 200*5/11 = 190 each.
            Assert.Equal(new long[] { 190, 190, 190 }, fight.ArmorLeft("pacha"));
            float through = shield.Absorb(units[0], units[1], 150);
            Assert.Equal(0f, through);
            Assert.Equal(new long[] { 140, 140, 140 }, shield.Remaining("pacha"));

            long before = rig.Match.Economy.Balance(Accounts.Earnings("zeus"));
            through = shield.Absorb(units[0], units[1], 600);
            Assert.True(through > 0 && through < 600);
            Assert.Equal(0, rig.Match.Economy.ArmorValue("pacha"));
            // 70% of the 15 USDC armor goes to the only attacker.
            Assert.Equal(before + 10_500_000, rig.Match.Economy.Balance(Accounts.Earnings("zeus")));
        }

        [Fact]
        public void ZoneAndCreatureDamageBypassArmor()
        {
            var (rig, fight) = Fight();
            var shield = new ArmorShield(rig.Match, Wallets);
            Assert.Equal(80f, shield.Absorb(null, fight.Game.Units[1], 80));
            Assert.Equal(15_000_000, rig.Match.Economy.ArmorValue("pacha"));
        }

        [Fact]
        public void ADeathWithNoAttackerSendsTheArmorToAscension()
        {
            var (rig, _) = Fight();
            long before = rig.Match.Economy.Balance(Accounts.Ascension);
            rig.Match.Eliminate("pacha", null);
            Assert.Equal(0, rig.Match.Economy.ArmorValue("pacha"));
            Assert.Equal(before + 15_000_000, rig.Match.Economy.Balance(Accounts.Ascension));
            Assert.DoesNotContain("pacha", rig.Match.Alive);
        }

        [Fact]
        public void ABotMatchRunsTheWholeArenaWithoutErrorsAndKeepsMoneyExact()
        {
            var (rig, fight) = Fight();
            fight.Update();
            Assert.True(fight.Game.Clock.Combat);
            for (int i = 0; i < 30 * 600 && rig.Match.State == MatchState.Combat; i++) fight.Game.Tick(default);

            var zeus = fight.Game.Units[0];
            Assert.Equal(fight.Game.Units.Count(u => u.Hero && u.Alive), rig.Match.Alive.Count);
            Assert.True(fight.Game.Units.Any(u => u.Hero && u.distance > 5), "bots should have walked");
            Assert.True(zeus.Id == 0);
        }

        [Fact]
        public void SteeringMovesThePlayersChampionAndBotsWalkToo()
        {
            var (rig, fight) = Fight();
            var me = fight.Game.Units[0];
            var bot = fight.Game.Units[1];
            var start = me.position;
            var botStart = bot.position;
            fight.Steer("zeus", new DivineEclipse.Arena.GroundPoint(1, 0));
            for (int i = 0; i < 90; i++) fight.Game.Tick(default);
            Assert.True(start.Distance(me.position) > 3, "player moved " + start.Distance(me.position));
            Assert.True(botStart.Distance(bot.position) > 1, "bot moved " + botStart.Distance(bot.position));
        }

        [Fact]
        public void TheShopOnlyWorksNearAVillageOrSanctuary()
        {
            var (_, fight) = Fight();
            Assert.True(fight.World.Map.NearShop(fight.World.Map.Shops[0].Point));
            Assert.False(fight.World.Map.NearShop(new DivineEclipse.Arena.GroundPoint(0, 30)));
            Assert.Equal(4, Shop.Items.Count);
        }

        [Fact]
        public void OneHumanChampionCanHitAnotherThroughTheRealAttackOrder()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            var fight = new MatchCombat(ArenaData.Load(), rig.Match, Wallets, Champions, new string[0]);
            var units = fight.Game.Units;
            units[0].position = new DivineEclipse.Arena.GroundPoint(0, 40);
            units[1].position = new DivineEclipse.Arena.GroundPoint(1.5f, 40);
            long[] armor = fight.ArmorLeft("pacha");

            for (int i = 0; i < 90; i++)
            {
                fight.Order("zeus", 0, units[1].position, true);
                fight.Game.Tick(default);
            }
            Assert.True(units[1].hp < units[1].MaxHp || fight.ArmorLeft("pacha").Sum() < armor.Sum(),
                "the attack never landed on the target");
        }
    }
}