using Divine.Core;

namespace Divine.Tests
{
    /// <summary>Builds a started four-player economy on a fresh SQLite ledger.</summary>
    internal static class EconomyKit
    {
        public static (MatchEconomy economy, ILedgerPort ledger) Started(long zeus = 3_000_000, long pacha = 15_000_000)
        {
            var ledger = TestKit.Ledger("t");
            var economy = new MatchEconomy("m1", ledger);
            economy.Join("zeus", zeus);
            economy.Join("pacha", pacha);
            economy.Join("rah", 0);
            economy.Join("inti", 0);
            economy.StartMatch();
            return (economy, ledger);
        }
    }
}
