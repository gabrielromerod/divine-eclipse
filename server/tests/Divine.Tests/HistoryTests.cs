using Divine.Core;
using Divine.Persistence;
using Xunit;

namespace Divine.Tests
{
    public class HistoryTests
    {
        static MatchRecord Match(string id, long endedAt = 100) => new(id, "Settled", 8_000_000, 800_000, endedAt, new[]
        {
            new SeatRecord("zeus", "Zeus", "Greek", 3_000_000, 1, 3_400_000),
            new SeatRecord("pacha", "Inti", "Inca", 15_000_000, 2, 2_000_000),
            new SeatRecord("rah", "Ra", "Egyptian", 0, 3, 1_000_000),
            new SeatRecord("inti", "Amaterasu", "Japanese", 0, 4, 800_000),
        });

        [Fact]
        public void AMatchRecordedTwiceCountsOnce()
        {
            using var db = new SqliteDatabase("Data Source=:memory:");
            var history = new SqliteMatchHistory(db);

            history.Record(Match("m1"));
            history.Record(Match("m1"));

            Assert.Equal(1, history.Stats("zeus").Matches);
        }

        [Fact]
        public void TotalsAddWinsPodiumsAndMoney()
        {
            using var db = new SqliteDatabase("Data Source=:memory:");
            var history = new SqliteMatchHistory(db);
            history.Record(Match("m1", 100));
            history.Record(Match("m2", 200));

            PlayerStats winner = history.Stats("zeus");
            PlayerStats last = history.Stats("inti");

            Assert.Equal((2, 2, 2, 6_800_000L, 6_000_000L, 1), (winner.Matches, winner.Wins, winner.Podiums, winner.TotalWon, winner.TotalStaked, winner.BestPlace));
            Assert.Equal((2, 0, 0, 4), (last.Matches, last.Wins, last.Podiums, last.BestPlace));
            Assert.Equal(PlayerStats.None.Matches, history.Stats("nobody").Matches);
        }

        [Fact]
        public void RecentListsTheNewestMatchFirstWithAllSeats()
        {
            using var db = new SqliteDatabase("Data Source=:memory:");
            var history = new SqliteMatchHistory(db);
            history.Record(Match("m1", 100));
            history.Record(Match("m2", 200));

            var recent = history.Recent("pacha", 10);

            Assert.Equal(new[] { "m2", "m1" }, recent.Select(m => m.Id));
            Assert.Equal(4, recent[0].Seats.Count);
            Assert.Equal("Inti", recent[0].Seats.Single(s => s.Wallet == "pacha").Champion);
        }

        [Fact]
        public void CatalogsAreInTheDatabaseFromTheFirstStart()
        {
            using var db = new SqliteDatabase("Data Source=:memory:");

            Assert.Equal(16L, db.Scalar("SELECT COUNT(*) FROM catalog_champions"));
            Assert.Equal(4L, db.Scalar("SELECT COUNT(*) FROM catalog_champions WHERE starter = 1"));
            Assert.Equal(12L, db.Scalar("SELECT COUNT(*) FROM catalog_armor"));
            Assert.Equal(16L, db.Scalar("SELECT COUNT(*) FROM catalog_plates"));
        }
    }
}
