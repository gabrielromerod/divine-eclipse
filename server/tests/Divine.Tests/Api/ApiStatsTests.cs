using Xunit;

namespace Divine.Tests.Api
{
    public class ApiStatsTests
    {
        [Fact]
        public async Task AFinishedMatchLeavesTotalsAndAHistoryLine()
        {
            using var table = await ApiTable.SeatFour();
            await table.ToCombat();
            foreach (string victim in new[] { "pacha", "rah", "inti" })
                (await table.Drive("eliminate", new { victim, eliminator = "zeus" })).EnsureSuccessStatusCode();
            (await table.Drive("finish")).EnsureSuccessStatusCode();

            var stats = await ApiRig.Json(await table.Players["zeus"].GetAsync("/me/stats"));

            Assert.Equal(1, stats.GetProperty("matches").GetInt32());
            Assert.Equal(1, stats.GetProperty("recent").GetArrayLength());
            Assert.Equal(table.MatchId, stats.GetProperty("recent")[0].GetProperty("id").GetString());
            Assert.Equal(4, stats.GetProperty("recent")[0].GetProperty("seats").GetArrayLength());
        }

        [Fact]
        public async Task TheResultListsEveryPlaceWithItsChampionAndPayout()
        {
            using var table = await ApiTable.SeatFour();
            await table.ToCombat();
            foreach (string victim in new[] { "pacha", "rah", "inti" })
                (await table.Drive("eliminate", new { victim, eliminator = "zeus" })).EnsureSuccessStatusCode();
            (await table.Drive("finish")).EnsureSuccessStatusCode();

            var result = await ApiRig.Json(await table.Players["zeus"].GetAsync($"/matches/{table.MatchId}/result"));
            var rows = result.GetProperty("rows");

            Assert.Equal(4, rows.GetArrayLength());
            Assert.Equal("zeus", rows[0].GetProperty("wallet").GetString());
            Assert.Equal(1, rows[0].GetProperty("place").GetInt32());
            Assert.True(rows[0].GetProperty("payout").GetInt64() > 0);
            Assert.False(string.IsNullOrEmpty(rows[0].GetProperty("champion").GetString()));
        }

        [Fact]
        public async Task StatsStartEmpty()
        {
            using var rig = new ApiRig();
            var client = await rig.Login("newcomer");

            var stats = await ApiRig.Json(await client.GetAsync("/me/stats"));

            Assert.Equal(0, stats.GetProperty("matches").GetInt32());
        }
    }
}
