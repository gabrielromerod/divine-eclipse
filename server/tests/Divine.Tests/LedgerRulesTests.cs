using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class LedgerRulesTests
    {
        [Fact]
        public void LedgerIgnoresAReplayedEventId()
        {
            var ledger = TestKit.Ledger("t");
            var ev = new LedgerEvent("e1", "x", new[] { new LedgerEntry(Accounts.External, "a", 10) });
            Assert.Equal(ApplyStatus.Applied, ledger.Apply(ev).Status);
            Assert.Equal(ApplyStatus.Duplicate, ledger.Apply(ev).Status);
            Assert.Equal(10, ledger.Balance("a"));
        }

        [Fact]
        public void LedgerRejectsOverdraftsAndLeavesNothingHalfApplied()
        {
            var ledger = TestKit.Ledger("t");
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
        public void PotSplitsFiftyTenThirtyTen()
        {
            var (_, ledger) = EconomyKit.Started();
            Assert.Equal(4_000_000, ledger.Balance(Accounts.Contracts));
            Assert.Equal(800_000, ledger.Balance(Accounts.Loot));
            Assert.Equal(2_400_000, ledger.Balance(Accounts.Ascension));
            Assert.Equal(800_000, ledger.Balance(Accounts.Reserve));
            Assert.Equal(0, ledger.Balance(Accounts.Pot));
        }
    }
}
