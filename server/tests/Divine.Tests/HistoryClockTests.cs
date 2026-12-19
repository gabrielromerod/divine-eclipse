using Divine.Core;
using Divine.Persistence;
using Xunit;

namespace Divine.Tests
{
    public class HistoryClockTests
    {
        [Fact]
        public void RecordedAtSurvivesReplayAndNeverChangesTheProof()
        {
            using var db = new SqliteDatabase("Data Source=:memory:");
            var ledger = new SqliteLedger(db, "m41");
            var move = new LedgerEvent("m41:join:one", "join",
                new[] { new LedgerEntry("external", "pot", 2_000_000) });
            long before = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            Assert.Equal(ApplyStatus.Applied,ledger.Apply(move).Status);
            long stamp = Convert.ToInt64(db.Scalar("SELECT recorded_at FROM ledger_events"));
            Assert.InRange(stamp,before,DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            Assert.Equal(ApplyStatus.Duplicate,ledger.Apply(move).Status);
            Assert.Equal(stamp,Convert.ToInt64(db.Scalar("SELECT recorded_at FROM ledger_events")));
            Assert.Equal(EventProof.From(move),EventProof.From(ledger.Events.Single()));
        }

        [Fact]
        public void MigrationPreservesUnstampedRowsAndIdempotency()
        {
            var folder = Directory.CreateTempSubdirectory("divine-v5-");
            try
            {
                string connection = $"Data Source={folder.FullName}/local.db;Pooling=False";
                using (var old = new SqliteDatabase(connection))
                {
                    new SqliteLedger(old,"m40").Apply(new LedgerEvent("m40:test", "fixture",
                        new[] {new LedgerEntry("external","pot",17)}));
                    if (Convert.ToInt32(old.Scalar("SELECT MAX(version) FROM schema_versions")) == 6)
                    {
                        old.Execute("ALTER TABLE ledger_events DROP COLUMN recorded_at");
                        old.Execute("DELETE FROM schema_versions WHERE version=6");
                    }
                }
                for (int i=0;i<2;i++)
                {
                    using var upgraded = new SqliteDatabase(connection);
                    Assert.Equal(6L,upgraded.Scalar("SELECT MAX(version) FROM schema_versions"));
                    Assert.Equal(0L,upgraded.Scalar("SELECT recorded_at FROM ledger_events"));
                    var ledger = new SqliteLedger(upgraded,"m40");
                    Assert.Equal(17,ledger.Balance("pot"));
                    Assert.Equal(ApplyStatus.Duplicate,ledger.Apply(ledger.Events.Single()).Status);
                    Assert.Equal(EventProof.From(ledger.Events.Single()).Digest,
                        upgraded.Scalar("SELECT digest FROM ledger_witness"));
                }
            }
            finally { folder.Delete(true); }
        }
    }
}
