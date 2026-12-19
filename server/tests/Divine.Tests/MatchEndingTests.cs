using System;
using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class MatchEndingTests
    {
        [Fact]
        public void LastSurvivorWinsAndEverythingSettlesOnce()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            rig.Match.Eliminate("rah", "zeus");
            rig.Match.Eliminate("inti", "zeus");
            rig.Match.Eliminate("pacha", "zeus");
            Assert.Equal(MatchState.Ending, rig.Match.State);

            Settlement result = rig.Match.Finish();
            Assert.Equal(MatchState.Settled, rig.Match.State);
            Assert.Same(result, rig.Match.Finish());
            rig.Match.Economy.AssertClosed();
            Assert.Equal(rig.Funded, rig.WalletsPlusReserve(result));
            Assert.True(rig.Custody.WalletBalance("zeus") > rig.Custody.WalletBalance("rah"));
        }

        [Fact]
        public void SeveralSurvivorsGoToSuddenDeathAndNeedATiebreak()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            rig.Clock.Advance(MatchTiming.CombatEndSeconds - MatchTiming.PreparationSeconds);
            rig.Match.Tick();
            Assert.Equal(MatchState.SuddenDeath, rig.Match.State);

            rig.Clock.Advance(MatchTiming.SuddenDeathSeconds);
            rig.Match.Tick();
            Assert.Equal(MatchState.Ending, rig.Match.State);

            Assert.Equal("NEEDS_TIEBREAK", Assert.Throws<InvalidOperationException>(() => rig.Match.Finish()).Message);
            rig.Match.SetTiebreak(new[] { "rah", "zeus", "pacha", "inti" });
            Settlement result = rig.Match.Finish();
            rig.Match.Economy.AssertClosed();
            Assert.Equal(rig.Funded, rig.WalletsPlusReserve(result));
        }

        [Fact]
        public void AbandoningInPreparationForfeitsAndIsEliminatedWhenCombatBegins()
        {
            var rig = new MatchRig();
            rig.JoinAll();
            rig.PayAll();
            Contract altar = rig.Match.Objectives.Issue(ContractKind.AltarOfFaith);
            rig.Match.Objectives.Accept(altar.Id, "inti");
            for (int tick = 1; tick <= 6; tick++) rig.Match.Objectives.AltarTick(altar.Id, "inti", tick);
            Assert.Equal(300_000, rig.Ledger.Balance(Accounts.Earnings("inti")));
            rig.Match.Abandon("inti");
            Assert.Equal(0, rig.Ledger.Balance(Accounts.Earnings("inti")));

            rig.Clock.Advance(MatchTiming.PreparationSeconds);
            rig.Match.Tick();
            Assert.DoesNotContain("inti", rig.Match.Alive);
            Assert.Equal(MatchState.Combat, rig.Match.State);
        }

        [Fact]
        public void AbandoningInCombatKeepsIntactArmorUpToTheStake()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            rig.Match.Abandon("pacha");
            Assert.Equal(15_000_000, rig.Ledger.Balance(Accounts.Returned("pacha")));
            Assert.DoesNotContain("pacha", rig.Match.Alive);

            rig.Match.Eliminate("rah", "zeus");
            rig.Match.Eliminate("inti", "zeus");
            Settlement result = rig.Match.Finish();
            rig.Match.Economy.AssertClosed();
            Assert.Equal(rig.Funded, rig.WalletsPlusReserve(result));
        }

        [Fact]
        public void ServerFailureInCombatRefundsTicketsAndStakesInFull()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            rig.Match.BreakArmor("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 1) });

            rig.Match.Cancel();

            Assert.Equal(MatchState.Cancelled, rig.Match.State);
            Assert.Equal(rig.Funded, rig.Custody.TotalInWallets());
            Assert.Equal(30_000_000, rig.Custody.WalletBalance("pacha"));
            rig.Match.Economy.AssertClosed();
        }

        [Fact]
        public void CancelAndFinishCannotPayTwice()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            rig.Match.Cancel();
            rig.Match.Cancel();
            Assert.Equal(rig.Funded, rig.Custody.TotalInWallets());
        }
    }
}
