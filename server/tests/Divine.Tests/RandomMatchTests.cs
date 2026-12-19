using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class RandomMatchTests
    {
        private static readonly string[] Names = { "p0", "p1", "p2", "p3" };

        [Fact]
        public void RandomMatchesAlwaysConserveMoneyAndClose()
        {
            for (int seed = 0; seed < 200; seed++) PlayRandomMatch(seed);
        }

        private static void PlayRandomMatch(int seed)
        {
            var rng = new Random(seed);
            var ledger = TestKit.Ledger("t");
            var economy = new MatchEconomy("r" + seed, ledger);
            long deposits = JoinWithRandomStakes(economy, rng);
            economy.StartMatch();

            var alive = new List<string>(Names);
            for (int step = 0; step < 12 && alive.Count > 1; step++) RandomStep(economy, ledger, rng, alive, step);

            Settlement result = economy.Settle(alive.Concat(Names.Except(alive)).Take(3).ToList());
            economy.AssertClosed();
            Assert.Equal(deposits, result.Payouts.Values.Sum() + result.PlatformReserve);
        }

        private static long JoinWithRandomStakes(MatchEconomy economy, Random rng)
        {
            long deposits = 0;
            foreach (string name in Names)
            {
                long stake = Math.Min(rng.Next(0, 16) * 1_000_000L + rng.Next(0, 1000), Lamports.MaxEntryStake);
                economy.Join(name, stake);
                deposits += Lamports.Ticket + stake;
            }
            return deposits;
        }

        private static void RandomStep(MatchEconomy economy, ILedgerPort ledger, Random rng, List<string> alive, int step)
        {
            string victim = alive[rng.Next(alive.Count)];
            string attacker = alive.First(a => a != victim);
            int roll = rng.Next(4);
            if (roll == 0 && economy.ArmorValue(victim) > 0)
            {
                var piece = (ArmorPiece)rng.Next(3);
                if (economy.PieceValue(victim, piece) > 0)
                    economy.BreakPiece(victim, piece, new[] { new Attacker(attacker, rng.Next(1, 100)) });
            }
            else if (roll == 1)
            {
                economy.Eliminate(victim, attacker);
                alive.Remove(victim);
            }
            else if (roll == 2 && ledger.Balance(Accounts.Contracts) > 0)
            {
                economy.CreditEarning("c" + step, Accounts.Contracts, attacker, Math.Min(ledger.Balance(Accounts.Contracts), 100_000));
            }
        }
    }
}
