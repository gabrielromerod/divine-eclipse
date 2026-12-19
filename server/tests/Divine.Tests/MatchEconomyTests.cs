using System;
using System.Linq;
using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class MatchEconomyTests
    {
        [Fact]
        public void ZeusBreaksPachamamasTorsoAndIsPaidAtOnce()
        {
            var (economy, ledger) = EconomyKit.Started();
            economy.BreakPiece("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 100) });

            Assert.Equal(3_500_000, ledger.Balance(Accounts.Earnings("zeus")));
            Assert.Equal(0, economy.PieceValue("pacha", ArmorPiece.Torso));
            Assert.Equal(10_000_000, ledger.Balance(Accounts.Armor("pacha")));
        }

        [Fact]
        public void RepeatingABreakEventDoesNotPayTwice()
        {
            var (economy, ledger) = EconomyKit.Started();
            economy.BreakPiece("pacha", ArmorPiece.Head, new[] { new Attacker("zeus", 1) });
            long once = ledger.Balance(Accounts.Earnings("zeus"));

            Assert.Throws<InvalidOperationException>(() =>
                economy.BreakPiece("pacha", ArmorPiece.Head, new[] { new Attacker("zeus", 1) }));
            Assert.Equal(once, ledger.Balance(Accounts.Earnings("zeus")));
        }

        [Fact]
        public void EliminationBreaksEveryRemainingPieceToTheEliminator()
        {
            var (economy, ledger) = EconomyKit.Started();
            economy.BreakPiece("pacha", ArmorPiece.Head, new[] { new Attacker("rah", 1) });
            economy.Eliminate("pacha", "zeus");

            Assert.Equal(0, ledger.Balance(Accounts.Armor("pacha")));
            // Two remaining pieces of 5.00 milli-SOL each pay 3.50 to Zeus.
            Assert.Equal(7_000_000, ledger.Balance(Accounts.Earnings("zeus")));
        }

        [Fact]
        public void BuyingArmorMovesEarningsAndRespectsTheCap()
        {
            var (economy, ledger) = EconomyKit.Started();
            economy.BreakPiece("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 1) });
            economy.BuyArmor("b1", "zeus", 3_000_000);

            Assert.Equal(500_000, ledger.Balance(Accounts.Earnings("zeus")));
            Assert.Equal(6_000_000, economy.ArmorValue("zeus"));
            Assert.Throws<InvalidOperationException>(() => economy.BuyArmor("b2", "zeus", 20_000_000));
        }

        [Fact]
        public void FullMatchSettlesAndClosesAtExactlyZero()
        {
            var (economy, ledger) = EconomyKit.Started();
            economy.CreditEarning("c1", Accounts.Contracts, "zeus", 400_000);
            economy.CreditEarning("l1", Accounts.Loot, "rah", 100_000);
            economy.BreakPiece("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 80), new Attacker("rah", 20) });
            economy.Eliminate("pacha", "zeus");

            Settlement result = economy.Settle(new[] { "zeus", "rah", "inti" });

            economy.AssertClosed();
            long deposits = 4 * Lamports.Ticket + 3_000_000 + 15_000_000;
            Assert.Equal(deposits, result.Payouts.Values.Sum() + result.PlatformReserve);
            // Everything deposited was paid back out, so the outside balance returns to zero.
            Assert.Equal(0, ledger.Balance(Accounts.External));
        }
    }
}
