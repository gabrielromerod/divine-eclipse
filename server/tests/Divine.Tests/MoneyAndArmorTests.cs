using System.Linq;
using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class MoneyAndArmorTests
    {
        [Fact]
        public void ForfeitExampleFromDocsSplitsWithLargestRemainders()
        {
            long[] shares = LargestRemainder.SplitEqually(550_000, 3);
            Assert.Equal(new long[] { 183_334, 183_333, 183_333 }, shares);
        }

        [Theory]
        [InlineData(0L)]
        [InlineData(1L)]
        [InlineData(999_999L)]
        [InlineData(8_000_000L)]
        public void SplitAlwaysSumsToTheTotal(long total)
        {
            long[] shares = LargestRemainder.Split(total, new long[] { 7, 13, 29, 51 });
            Assert.Equal(total, shares.Sum());
        }

        [Fact]
        public void EqualRemaindersFavorTheEarlierPlayer()
        {
            long[] shares = LargestRemainder.SplitEqually(2, 3);
            Assert.Equal(new long[] { 1, 1, 0 }, shares);
        }

        [Theory]
        [InlineData(0L, 100L)]
        [InlineData(3_000_000L, 166L)]
        [InlineData(5_000_000L, 190L)]
        [InlineData(10_000_000L, 225L)]
        [InlineData(15_000_000L, 242L)]
        [InlineData(20_000_000L, 253L)]
        public void DurabilityFollowsTheApprovedCurve(long stake, long expected)
        {
            Assert.Equal(expected, ArmorCurve.Durability(stake));
        }

        [Fact]
        public void MoreMoneyAlwaysHelpsButLessEachTime()
        {
            long previousGain = 1_000;
            long previous = ArmorCurve.Durability(0);
            for (long s = 1_000_000; s <= Lamports.MaxArmor; s += 1_000_000)
            {
                long now = ArmorCurve.Durability(s);
                Assert.True(now >= previous);
                long gain = now - previous;
                Assert.True(gain <= previousGain + 1); // integer floor can wobble by one
                previousGain = gain;
                previous = now;
            }
        }

        [Fact]
        public void PieceValuesSumToTheStakeAndTorsoTakesTheRemainder()
        {
            long[] pieces = ArmorCurve.PieceValues(1_000_000);
            Assert.Equal(1_000_000, pieces.Sum());
            Assert.Equal(333_333, pieces[0]);
            Assert.Equal(333_334, pieces[1]);
            Assert.Equal(333_333, pieces[2]);
        }

        [Fact]
        public void BrokenFiveUsdcPieceSplitsSeventyTwentyTen()
        {
            BreakSplit split = BreakSplit.Compute(5_000_000, new long[] { 1 });
            Assert.Equal(3_500_000, split.AttackerShares[0]);
            Assert.Equal(1_000_000, split.Ascension);
            Assert.Equal(500_000, split.Reserve);
        }

        [Fact]
        public void TwoAttackersShareByDamageAndNothingIsLost()
        {
            BreakSplit split = BreakSplit.Compute(5_000_001, new long[] { 30, 70 });
            Assert.Equal(5_000_001, split.AttackerShares.Sum() + split.Ascension + split.Reserve);
            Assert.True(split.AttackerShares[1] > split.AttackerShares[0]);
        }
    }
}
