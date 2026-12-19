using Divine.Combat;
using DivineEclipse.Arena;

namespace Divine.Tests
{
    /// <summary>Every one of the 16 champions can be picked, so each must cast all four actions in a server match.</summary>
    public class ChampionKitTests
    {
        private static readonly string[] Wallets = { "zeus", "pacha", "rah", "inti" };
        private static readonly string[] Rivals = { "Zeus", "Ra", "Amaterasu", "Inti" };

        public static IEnumerable<object[]> AllChampions() =>
            ArenaData.Load().Tuning.roster.Select(c => new object[] { c.id });

        [Fact]
        public void TheServerKnowsExactlyTheChampionsTheMenuOffers()
        {
            var combat = ArenaData.Load().Tuning.roster.Select(c => c.id).OrderBy(x => x).ToArray();
            var offered = Divine.Core.ChampionDraw.Roster.Select(d => d.Champion).OrderBy(x => x).ToArray();
            Assert.Equal(combat, offered);
        }

        [Theory]
        [MemberData(nameof(AllChampions))]
        public void ChampionCastsItsFourActionsAndEachOneReleases(string champion)
        {
            var rig = new MatchRig();
            rig.ToCombat();
            var lineup = new[] { champion }.Concat(Rivals.Where(r => r != champion)).Take(4).ToArray();
            var fight = new MatchCombat(ArenaData.Load(), rig.Match, Wallets, lineup, new[] { "pacha", "rah", "inti" });
            var game = fight.Game;
            game.Skip(); // alliances end and the combat phase starts
            var started = new HashSet<int>();
            var released = new HashSet<int>();
            game.OnNotice += n =>
            {
                if (n.subject != game.Units[0].Id) return;
                if (n.kind == Signal.Start) started.Add(n.slot);
                if (n.kind == Signal.Release) released.Add(n.slot);
            };

            game.Units[0].Xp.Grant("test", 10_000);
            for (int slot = 0; slot < 4; slot++)
            {
                // Bots fight back, so both fighters are healed to keep the test about the actions, not survival.
                foreach (int unit in new[] { 0, 1 }) game.Units[unit].hp = game.Units[unit].Stats.hp;
                game.Units[1].position = game.Units[0].position + new GroundPoint(1f, 0);
                fight.Order("zeus", slot, game.Units[1].position, true);
                for (int step = 0; step < 90; step++) game.Tick(default);
            }

            Assert.Equal(new[] { 0, 1, 2, 3 }, started.OrderBy(x => x).ToArray());
            Assert.Equal(new[] { 0, 1, 2, 3 }, released.OrderBy(x => x).ToArray());
        }
    }
}
