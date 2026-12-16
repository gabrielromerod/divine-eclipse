using Divine.Core;
using Divine.Persistence;

namespace Divine.Tests
{
    /// <summary>Builds the SQLite-backed ports on a private in-memory database.</summary>
    internal static class TestKit
    {
        public static SqliteDatabase Database() => new SqliteDatabase("Data Source=:memory:");

        public static ILedgerPort Ledger(string matchId) => new SqliteLedger(Database(), matchId);
    }
}
