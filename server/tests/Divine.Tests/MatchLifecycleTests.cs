using System;
using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class MatchLifecycleTests
    {
        [Fact]
        public void LobbyFillsThenFundingThenPreparation()
        {
            var rig = new MatchRig();
            Assert.Equal(MatchState.Open, rig.Match.State);
            rig.JoinAll();
            Assert.Equal(MatchState.Funding, rig.Match.State);
            rig.PayAll();
            Assert.Equal(MatchState.Preparation, rig.Match.State);
            Assert.Equal(4_000_000, rig.Ledger.Balance(Accounts.Contracts));
        }

        [Fact]
        public void PaymentIsRefusedWhenTheWalletIsTooPoor()
        {
            var rig = new MatchRig(wallet: 1_000_000);
            rig.JoinAll();
            Assert.Equal(CollectStatus.InsufficientFunds, rig.Match.Pay("zeus"));
            Assert.Equal(MatchState.Funding, rig.Match.State);
        }

        [Fact]
        public void PayingTwiceChargesOnce()
        {
            var rig = new MatchRig();
            rig.JoinAll();
            long before = rig.Custody.WalletBalance("zeus");
            rig.Match.Pay("zeus");
            rig.Match.Pay("zeus");
            Assert.Equal(before - Lamports.Ticket - 3_000_000, rig.Custody.WalletBalance("zeus"));
        }

        [Fact]
        public void LatePaymentCancelsAndRefundsEveryonePaid()
        {
            var rig = new MatchRig();
            rig.JoinAll();
            rig.Match.Pay("zeus");
            rig.Match.Pay("pacha");
            rig.Clock.Advance(MatchTiming.FundingSeconds);
            rig.Match.Tick();

            Assert.Equal(MatchState.Cancelled, rig.Match.State);
            Assert.Equal(rig.Funded, rig.Custody.TotalInWallets());
        }

        [Fact]
        public void PreparationBlocksArmorBreaks()
        {
            var rig = new MatchRig();
            rig.JoinAll();
            rig.PayAll();
            var ex = Assert.Throws<InvalidOperationException>(() =>
                rig.Match.BreakArmor("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 1) }));
            Assert.Equal("NOT_COMBAT", ex.Message);
        }

        [Fact]
        public void CombatStartsAtMinuteFiveAndArmorBreakPaysAtOnce()
        {
            var rig = new MatchRig();
            rig.ToCombat();
            Assert.Equal(MatchState.Combat, rig.Match.State);
            rig.Match.BreakArmor("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 1) });
            Assert.Equal(3_500_000, rig.Ledger.Balance(Accounts.Earnings("zeus")));
        }

        [Fact]
        public void NoOneCanJoinAfterTheRosterIsFull()
        {
            var rig = new MatchRig();
            rig.JoinAll();
            Assert.Throws<InvalidOperationException>(() => rig.Match.Join("late", 0));
        }
    }
}
