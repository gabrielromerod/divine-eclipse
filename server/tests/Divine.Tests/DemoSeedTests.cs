using Divine.Persistence;
using Xunit;

namespace Divine.Tests
{
    public class DemoSeedTests
    {
        [Fact]
        public void TheDemoCommunityFillsRankingsAndHistoryOnce()
        {
            using var db = TestKit.Database();
            var profiles = new SqliteProfileStore(db);
            var history = new SqliteMatchHistory(db);

            DemoSeed.Apply(db, profiles, history);
            DemoSeed.Apply(db, profiles, history);

            Assert.Equal(30L, db.Scalar("SELECT COUNT(*) FROM matches"));
            Assert.Equal(12L, db.Scalar("SELECT COUNT(*) FROM profile_info"));
            Assert.Equal(30, profiles.PantheonWins().Values.Sum());
            Assert.Equal(120L, db.Scalar("SELECT COUNT(*) FROM match_players"));
        }
    }
}
