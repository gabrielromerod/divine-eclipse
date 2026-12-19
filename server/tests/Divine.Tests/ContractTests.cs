using System;
using System.Linq;
using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class ContractTests
    {
        private static MatchRig Prepared()
        {
            var rig = new MatchRig();
            rig.JoinAll();
            rig.PayAll();
            return rig;
        }

        private static string Code(Action action) => Assert.Throws<InvalidOperationException>(action).Message;

        [Fact]
        public void ContractsAppearEveryNinetySecondsAndKeepTheReserveExact()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            rig.Clock.Advance(180); // three issue slots: 90 s, 180 s and 270 s after the start
            rig.Match.Tick();
            Objectives objectives = rig.Match.Objectives;

            Assert.Equal(3, objectives.Contracts.Count);
            long unpaidActive = objectives.Contracts.Where(c => c.State == ContractState.Active).Sum(c => c.Unpaid);
            Assert.Equal(unpaidActive, rig.Ledger.Balance(Accounts.ContractReserve));
        }

        [Fact]
        public void TheFourthActiveContractIsRefused()
        {
            Objectives objectives = Prepared().Match.Objectives;
            objectives.Issue(ContractKind.AltarOfFaith);
            objectives.Issue(ContractKind.LostRelic);
            objectives.Issue(ContractKind.AltarOfFaith);
            Assert.Equal("LIMIT_REACHED", Code(() => objectives.Issue(ContractKind.LostRelic)));
        }

        [Fact]
        public void AltarPaysFiftyThousandPerTickUpToEightAndRetriesAreHarmless()
        {
            var rig = Prepared();
            Objectives objectives = rig.Match.Objectives;
            Contract altar = objectives.Issue(ContractKind.AltarOfFaith);
            Assert.Equal("NOT_ACCEPTED", Code(() => objectives.AltarTick(altar.Id, "zeus", 1)));

            objectives.Accept(altar.Id, "zeus");
            objectives.AltarTick(altar.Id, "zeus", 1);
            objectives.AltarTick(altar.Id, "zeus", 1);
            Assert.Equal(50_000, rig.Ledger.Balance(Accounts.Earnings("zeus")));
            Assert.Equal("WRONG_TICK", Code(() => objectives.AltarTick(altar.Id, "zeus", 3)));

            for (int tick = 2; tick <= 8; tick++) objectives.AltarTick(altar.Id, "zeus", tick);
            Assert.Equal(400_000, rig.Ledger.Balance(Accounts.Earnings("zeus")));
            Assert.Equal(ContractState.Completed, altar.State);
            Assert.Equal(0, rig.Ledger.Balance(Accounts.ContractReserve));
            Assert.Equal("WRONG_STATE", Code(() => objectives.AltarTick(altar.Id, "zeus", 9)));
        }

        [Fact]
        public void AnExpiredContractReturnsOnlyItsUnpaidReserve()
        {
            var rig = Prepared();
            Contract altar = rig.Match.Objectives.Issue(ContractKind.AltarOfFaith);
            rig.Match.Objectives.Accept(altar.Id, "zeus");
            rig.Match.Objectives.AltarTick(altar.Id, "zeus", 1);
            rig.Match.Objectives.AltarTick(altar.Id, "zeus", 2);

            rig.Clock.Advance(ContractRules.LifeSeconds);
            rig.Match.Tick();

            Assert.Equal(ContractState.Expired, altar.State);
            long reserved = rig.Match.Objectives.Contracts.Where(c => c.State == ContractState.Active).Sum(c => c.Unpaid);
            Assert.Equal(reserved, rig.Ledger.Balance(Accounts.ContractReserve));
            Assert.Equal(4_000_000 - 100_000 - reserved, rig.Ledger.Balance(Accounts.Contracts));
        }

        [Fact]
        public void LostRelicPaysOnceToAnAcceptedPlayer()
        {
            var rig = Prepared();
            Objectives objectives = rig.Match.Objectives;
            Contract relic = objectives.Issue(ContractKind.LostRelic);
            objectives.Accept(relic.Id, "rah");

            Assert.Equal("NOT_ACCEPTED", Code(() => objectives.Complete(relic.Id, "zeus")));
            objectives.Complete(relic.Id, "rah");
            Assert.Equal(600_000, rig.Ledger.Balance(Accounts.Earnings("rah")));
            Assert.Equal("ALREADY_PAID", Code(() => objectives.Complete(relic.Id, "rah")));
        }

        [Fact]
        public void APersonalContractCanOnlyBeTakenByItsRecipient()
        {
            Objectives objectives = Prepared().Match.Objectives;
            Contract personal = objectives.Issue(ContractKind.LostRelic, "inti");
            Assert.Equal("FORBIDDEN", Code(() => objectives.Accept(personal.Id, "rah")));
            Assert.Empty(objectives.ContractsFor("rah"));
            Assert.Single(objectives.ContractsFor("inti"));
        }

        [Fact]
        public void IssuanceClosesAtMinuteTwelve()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            rig.Clock.Advance(ContractRules.IssueUntilSeconds - MatchTiming.PreparationSeconds);
            rig.Match.Tick();
            Assert.Equal("ISSUANCE_CLOSED", Code(() => rig.Match.Objectives.Issue(ContractKind.LostRelic)));
        }

        [Fact]
        public void CheckpointsCommitTheLedgerEveryThirtySeconds()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            Assert.Single(rig.Match.Checkpoints.All);
            rig.Clock.Advance(MatchTiming.FundingSeconds);
            rig.Match.Tick();
            Assert.Equal(2, rig.Match.Checkpoints.All.Count);
            Assert.Equal(rig.Ledger.Events.Count, rig.Match.Checkpoints.All[1].Events);
        }
    }
}
