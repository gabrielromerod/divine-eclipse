using Divine.Persistence;
using Xunit;

namespace Divine.Tests
{
    public class RankingTests
    {
        [Fact]
        public void PlayersAndCountriesAreRankedByWins()
        {
            using var db = TestKit.Database();
            DemoSeed.Apply(db, new SqliteProfileStore(db), new SqliteMatchHistory(db));
            var board = new SqliteLeaderboard(db);

            var top = board.Top(5);
            var countries = board.Countries(20);

            Assert.Equal(5, top.Count);
            Assert.True(top[0].Wins >= top[4].Wins);
            Assert.Equal(30, countries.Sum(c => c.Wins));
            Assert.Equal(12, countries.Sum(c => c.Players));
            Assert.True(countries[0].Wins >= countries[^1].Wins);
        }
    }
}
