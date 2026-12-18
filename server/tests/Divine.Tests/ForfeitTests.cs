using System;
using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class ForfeitTests
    {
        [Fact]
        public void ForfeitReturnsIntactArmorUpToTheStakeAndSharesTheRest()
        {
            var (economy, ledger) = EconomyKit.Started();
            economy.BreakPiece("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 1) });
            economy.CreditEarning("altar1", Accounts.Contracts, "pacha", 300_000);

            economy.Forfeit("pacha");

            // Intact armor 10.00 USDC is below the 15.00 stake, so all of it returns.
            Assert.Equal(10_000_000, ledger.Balance(Accounts.Returned("pacha")));
            Assert.Equal(0, ledger.Balance(Accounts.Earnings("pacha")));
            // 0.30 USDC of earnings splits among Zeus, Ra and Inti.
            Assert.Equal(100_000, ledger.Balance(Accounts.Earnings("ra")));
            Assert.Equal(100_000, ledger.Balance(Accounts.Earnings("inti")));
        }

        [Fact]
        public void ArmorBoughtAboveTheStakeIsForfeited()
        {
            var (economy, ledger) = EconomyKit.Started(zeus: 3_000_000);
            economy.BreakPiece("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 1) });
            economy.BuyArmor("b1", "zeus", 3_000_000); // armor 6.00, stake 3.00

            economy.Forfeit("zeus");

            Assert.Equal(3_000_000, ledger.Balance(Accounts.Returned("zeus")));
            Assert.Equal(0, ledger.Balance(Accounts.Armor("zeus")));
        }

        [Fact]
        public void ForfeitWithNoOneLeftReturnsIntactStakeThenDividesEveryRemainingUnit()
        {
            var ledger = TestKit.Ledger("t");
            var economy = new MatchEconomy("m2", ledger);
            economy.Join("a", 0);
            economy.Join("b", 2_000_000);
            economy.StartMatch();
            economy.Forfeit("a");
            economy.Forfeit("b");
            economy.Forfeit("b");
            var result = economy.Settle(Array.Empty<string>());
            Assert.Equal(1_333_333, result.Payouts["a"]);
            Assert.Equal(4_666_667, result.Payouts["b"]);
            Assert.Equal(0, result.PlatformReserve);
            economy.AssertClosed();
        }
    }
}
