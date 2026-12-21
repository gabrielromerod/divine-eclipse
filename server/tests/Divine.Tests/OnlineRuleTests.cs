using Divine.Combat;
using Divine.Core;

namespace Divine.Tests
{
    public class OnlineRuleTests
    {
        private readonly MatchRig _fixture = new();
        private readonly MatchCombat _fight;
        private Match Game => _fixture.Match;
        private Objectives Jobs => Game.Objectives;

        public OnlineRuleTests()
        {
            _fixture.JoinAll(0, 0);
            _fixture.PayAll();
            _fight = new MatchCombat(ArenaData.Load(), Game, Game.Roster,
                new[] { "Zeus", "Ra", "Amaterasu", "Inti" }, Array.Empty<string>());
        }

        [Fact]
        public void AltarNeeds450ActualStepsAndContestsAndLeavingPauseTheHolder()
        {
            var altar = Jobs.Issue(ContractKind.AltarOfFaith);
            var point = _fight.World.Map.Altars[0].Point;
            var player = _fight.Game.Units[0];
            player.position = point;
            for (int i = 0; i < 449; i++) _fight.AdvanceStep();
            Assert.Equal(0, altar.Paid);
            player.position = default;
            for (int i = 0; i < 22; i++) _fight.AdvanceStep();
            _fight.Game.Units[1].position = player.position = point;
            _fight.AdvanceStep();
            Assert.Equal(0, altar.Paid);
            _fight.Game.Units[1].position = default;
            player.hp=player.MaxHp/2;
            player.lastDamage=_fight.Game.Clock.Now;
            _fight.AdvanceStep();
            Assert.Equal(player.MaxHp*(.5f+_fight.Game.Combat.altarHeal),player.hp,2);
            Assert.Equal(50_000, altar.Paid);
            for (int i = 0; i < 150; i++) _fight.World.Step();
            Assert.Equal(400_000, altar.Paid);
            Assert.Equal(8, altar.TicksPaid);
            Assert.True(player.Xp.Experience >= 120);
        }

        [Fact]
        public void AllianceExpiresThenPaysOnlyWhenAllPartnersMeet()
        {
            var job = Jobs.Issue(ContractKind.DivineAlliance);
            Jobs.Accept(job.Id, "zeus");
            Jobs.Accept(job.Id, "ra");
            var split = new Dictionary<string, int> { ["zeus"] = 60, ["ra"] = 40 };
            Jobs.ProposeSplit(job.Id, "zeus", split);
            _fixture.Clock.Advance(30);
            Assert.Equal("SPLIT_EXPIRED", Assert.Throws<InvalidOperationException>(
                () => Jobs.RespondSplit(job.Id, "ra", true)).Message);
            Jobs.ProposeSplit(job.Id, "zeus", split);
            Jobs.RespondSplit(job.Id, "ra", true);
            _fight.Game.Units[0].position = _fight.World.Map.Altars[1].Point;
            _fight.World.Step();
            Assert.Equal(0, job.Paid);
            _fight.Game.Units[2].position = _fight.Game.Units[0].position;
            _fight.World.Step();
            _fight.World.Step();
            Assert.Equal(120,_fight.Game.Units[0].Xp.Experience);
            Assert.Equal(120,_fight.Game.Units[2].Xp.Experience);
            Assert.Equal(480_000, Game.Economy.Balance(Accounts.Earnings("zeus")));
            Assert.Equal(320_000, Game.Economy.Balance(Accounts.Earnings("ra")));
        }

        [Fact]
        public void RelicPaysAfterDelivery()
        {
            var contract = Jobs.Issue(ContractKind.LostRelic);
            _fight.Game.Units[0].position = _fight.World.Map.LostRelic.Point;
            _fight.World.Step();
            Assert.Equal("zeus", contract.Carrier);
            Assert.Equal(0, contract.Paid);
            _fight.Game.Units[0].position = _fight.World.Map.Sanctuaries[0].Point;
            _fight.World.Step();
            Assert.Equal(600_000, contract.Paid);
        }

        private void Combat()
        {
            _fixture.Clock.Advance(MatchTiming.PreparationSeconds);
            Game.Tick();
        }

        [Fact]
        public void SuddenDeathRanksByHealthPercentageAndPoolsTheTiedPrizesThroughFourth()
        {
            Combat();
            _fixture.Clock.Advance(780);
            Game.Tick();
            _fixture.Clock.Advance(60);
            Game.Tick();
            _fight.Game.Units[0].hp *= .5f;
            _fight.Game.Units[1].hp *= .5f;
            _fight.Game.Units[2].hp *= .5f;
            _fight.AdvanceStep();
            Assert.True(Game.CanFinish);
            var result = Game.Finish();
            Assert.Equal("inti", Game.FinalStandings[0]);
            Assert.Equal(2, Game.PlaceOf("zeus"));
            Assert.Equal(2, Game.PlaceOf("ra"));
            Assert.Equal(result.Payouts["zeus"], result.Payouts["ra"]);
            Assert.Equal(1_440_000, result.Payouts["zeus"]);
            Assert.Equal(2_880_000, result.Payouts["inti"]);
            Game.Economy.AssertClosed();
        }

        [Fact]
        public void SimultaneousDeathsRankByDamageAndAnEliminatedPlayerNeverForfeits()
        {
            Combat();
            var victims = Game.Alive.ToDictionary(w => w, w => (string?)null);
            Game.EliminateTogether(victims, name => name == "pacha" ? 50 : name == "ra" ? 30 : 10);
            Game.Finish();
            Assert.Equal(new[] { "pacha", "ra", "zeus", "inti" }, Game.FinalStandings);
            Assert.Equal(3, Game.PlaceOf("inti"));
            Game.Economy.AssertClosed();
        }
    }
}
