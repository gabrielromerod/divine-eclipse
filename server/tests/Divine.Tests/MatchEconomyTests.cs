using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;
using Divine.Fakes;
using Xunit;

namespace Divine.Tests
{
    public class MatchEconomyTests
    {
        private static (MatchEconomy economy, InMemoryLedger ledger) Started(long zeus = 3_000_000, long pacha = 15_000_000)
        {
            var ledger = new InMemoryLedger();
            var economy = new MatchEconomy("m1", ledger);
            economy.Join("zeus", zeus);
            economy.Join("pacha", pacha);
            economy.Join("ra", 0);
            economy.Join("inti", 0);
            economy.StartMatch();
            return (economy, ledger);
        }

        [Fact]
        public void PotSplitsFiftyTenThirtyTen()
        {
            var (_, ledger) = Started();
            Assert.Equal(4_000_000, ledger.Balance(Accounts.Contracts));
            Assert.Equal(800_000, ledger.Balance(Accounts.Loot));
            Assert.Equal(2_400_000, ledger.Balance(Accounts.Ascension));
            Assert.Equal(800_000, ledger.Balance(Accounts.Reserve));
            Assert.Equal(0, ledger.Balance(Accounts.Pot));
        }

        [Fact]
        public void ZeusBreaksPachamamasTorsoAndIsPaidAtOnce()
        {
            var (economy, ledger) = Started();
            economy.BreakPiece("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 100) });

            Assert.Equal(3_500_000, ledger.Balance(Accounts.Earnings("zeus")));
            Assert.Equal(0, economy.PieceValue("pacha", ArmorPiece.Torso));
            Assert.Equal(10_000_000, ledger.Balance(Accounts.Armor("pacha")));
        }

        [Fact]
        public void RepeatingABreakEventDoesNotPayTwice()
        {
            var (economy, ledger) = Started();
            economy.BreakPiece("pacha", ArmorPiece.Head, new[] { new Attacker("zeus", 1) });
            long once = ledger.Balance(Accounts.Earnings("zeus"));

            Assert.Throws<InvalidOperationException>(() =>
                economy.BreakPiece("pacha", ArmorPiece.Head, new[] { new Attacker("zeus", 1) }));
            Assert.Equal(once, ledger.Balance(Accounts.Earnings("zeus")));
        }

        [Fact]
        public void LedgerIgnoresAReplayedEventId()
        {
            var ledger = new InMemoryLedger();
            var ev = new LedgerEvent("e1", "x", new[] { new LedgerEntry(Accounts.External, "a", 10) });
            Assert.Equal(ApplyStatus.Applied, ledger.Apply(ev).Status);
            Assert.Equal(ApplyStatus.Duplicate, ledger.Apply(ev).Status);
            Assert.Equal(10, ledger.Balance("a"));
        }

        [Fact]
        public void LedgerRejectsOverdraftsAndLeavesNothingHalfApplied()
        {
            var ledger = new InMemoryLedger();
            var ev = new LedgerEvent("e1", "x", new[]
            {
                new LedgerEntry(Accounts.External, "a", 10),
                new LedgerEntry("a", "b", 11),
            });
            Assert.Equal(ApplyStatus.Rejected, ledger.Apply(ev).Status);
            Assert.Equal(0, ledger.Balance("a"));
            Assert.Equal(0, ledger.Balance("b"));
        }

        [Fact]
        public void EliminationBreaksEveryRemainingPieceToTheEliminator()
        {
            var (economy, ledger) = Started();
            economy.BreakPiece("pacha", ArmorPiece.Head, new[] { new Attacker("ra", 1) });
            economy.Eliminate("pacha", "zeus");

            Assert.Equal(0, ledger.Balance(Accounts.Armor("pacha")));
            // Two remaining pieces of 5.00 USDC each pay 3.50 to Zeus.
            Assert.Equal(7_000_000, ledger.Balance(Accounts.Earnings("zeus")));
        }

        [Fact]
        public void BuyingArmorMovesEarningsAndRespectsTheCap()
        {
            var (economy, ledger) = Started();
            economy.BreakPiece("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 1) });
            economy.BuyArmor("b1", "zeus", 3_000_000);

            Assert.Equal(500_000, ledger.Balance(Accounts.Earnings("zeus")));
            Assert.Equal(6_000_000, economy.ArmorValue("zeus"));
            Assert.Throws<InvalidOperationException>(() => economy.BuyArmor("b2", "zeus", 20_000_000));
        }

        [Fact]
        public void ForfeitReturnsIntactArmorUpToTheStakeAndSharesTheRest()
        {
            var (economy, ledger) = Started();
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
            var (economy, ledger) = Started(zeus: 3_000_000);
            economy.BreakPiece("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 1) });
            economy.BuyArmor("b1", "zeus", 3_000_000); // armor 6.00, stake 3.00

            economy.Forfeit("zeus");

            Assert.Equal(3_000_000, ledger.Balance(Accounts.Returned("zeus")));
            Assert.Equal(0, ledger.Balance(Accounts.Armor("zeus")));
        }

        [Fact]
        public void ForfeitWithNoOneLeftIsRefusedUntilTheRuleIsDecided()
        {
            var ledger = new InMemoryLedger();
            var economy = new MatchEconomy("m2", ledger);
            economy.Join("a", 0);
            economy.Join("b", 0);
            economy.StartMatch();
            economy.Forfeit("a");
            Assert.Throws<InvalidOperationException>(() => economy.Forfeit("b"));
        }

        [Fact]
        public void FullMatchSettlesAndClosesAtExactlyZero()
        {
            var (economy, ledger) = Started();
            economy.CreditEarning("c1", Accounts.Contracts, "zeus", 400_000);
            economy.CreditEarning("l1", Accounts.Loot, "ra", 100_000);
            economy.BreakPiece("pacha", ArmorPiece.Torso, new[] { new Attacker("zeus", 80), new Attacker("ra", 20) });
            economy.Eliminate("pacha", "zeus");

            Settlement result = economy.Settle(new[] { "zeus", "ra", "inti" });

            economy.AssertClosed();
            long deposits = 4 * Usdc.Ticket + 3_000_000 + 15_000_000;
            Assert.Equal(deposits, result.Payouts.Values.Sum() + result.PlatformReserve);
            // Everything deposited was paid back out, so the outside balance returns to zero.
            Assert.Equal(0, ledger.Balance(Accounts.External));
        }

        [Fact]
        public void RandomMatchesAlwaysConserveMoneyAndClose()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                var rng = new Random(seed);
                var ledger = new InMemoryLedger();
                var economy = new MatchEconomy("r" + seed, ledger);
                string[] names = { "p0", "p1", "p2", "p3" };
                long deposits = 0;
                foreach (string n in names)
                {
                    long stake = rng.Next(0, 16) * 1_000_000L + rng.Next(0, 1000);
                    stake = Math.Min(stake, Usdc.MaxEntryStake);
                    economy.Join(n, stake);
                    deposits += Usdc.Ticket + stake;
                }
                economy.StartMatch();

                var alive = new List<string>(names);
                for (int step = 0; step < 12 && alive.Count > 1; step++)
                {
                    string victim = alive[rng.Next(alive.Count)];
                    string attacker = alive.First(a => a != victim);
                    int roll = rng.Next(4);
                    if (roll == 0 && economy.ArmorValue(victim) > 0)
                    {
                        int piece = rng.Next(3);
                        if (economy.PieceValue(victim, (ArmorPiece)piece) > 0)
                            economy.BreakPiece(victim, (ArmorPiece)piece, new[] { new Attacker(attacker, rng.Next(1, 100)) });
                    }
                    else if (roll == 1)
                    {
                        economy.Eliminate(victim, attacker);
                        alive.Remove(victim);
                    }
                    else if (roll == 2)
                    {
                        long bucketLeft = ledger.Balance(Accounts.Contracts);
                        if (bucketLeft > 0)
                            economy.CreditEarning("c" + step, Accounts.Contracts, attacker, Math.Min(bucketLeft, 100_000));
                    }
                }

                var order = alive.Concat(names.Except(alive)).Take(3).ToList();
                Settlement result = economy.Settle(order);
                economy.AssertClosed();
                Assert.Equal(deposits, result.Payouts.Values.Sum() + result.PlatformReserve);
            }
        }
    }
}
