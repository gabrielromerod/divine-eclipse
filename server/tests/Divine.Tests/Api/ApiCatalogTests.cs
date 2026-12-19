using System.Net.Http.Json;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiCatalogTests
    {
        [Fact]
        public async Task ArmorAndPlateCatalogsArePublic()
        {
            using var rig = new ApiRig();
            var armor = await rig.Anonymous().GetFromJsonAsync<System.Text.Json.JsonElement>("/catalog/armor");
            var plates = await rig.Anonymous().GetFromJsonAsync<System.Text.Json.JsonElement>("/catalog/plates");

            Assert.Equal(12, armor.GetArrayLength());
            Assert.Equal(16, plates.GetArrayLength());
        }

        [Fact]
        public async Task TheArmorScreenShowsMyPantheonSetWithTheStakeSpreadOverThreePieces()
        {
            using var table = await ApiTable.SeatFour();
            var me = await ApiRig.Json(await table.Players["pacha"].GetAsync($"/matches/{table.MatchId}/armor"));

            long total = me.GetProperty("pieces").EnumerateArray().Sum(p => p.GetProperty("value").GetInt64());

            Assert.Equal(3, me.GetProperty("pieces").GetArrayLength());
            Assert.Equal(15_000_000, me.GetProperty("stake").GetInt64());
            Assert.Equal(15_000_000, total);
            Assert.All(me.GetProperty("pieces").EnumerateArray(), p => Assert.True(p.GetProperty("durability").GetInt32() > 100));
        }

        [Fact]
        public async Task ANoStakeStillShowsTheSetWithBaseDurability()
        {
            using var table = await ApiTable.SeatFour();
            var me = await ApiRig.Json(await table.Players["rah"].GetAsync($"/matches/{table.MatchId}/armor"));

            Assert.All(me.GetProperty("pieces").EnumerateArray(), p => Assert.Equal(100, p.GetProperty("durability").GetInt32()));
        }

        [Fact]
        public async Task OutsidersCannotOpenAnotherMatchsArmor()
        {
            using var table = await ApiTable.SeatFour();
            var stranger = await table.Rig.Login("stranger");

            Assert.Equal(System.Net.HttpStatusCode.Forbidden, (await stranger.GetAsync($"/matches/{table.MatchId}/armor")).StatusCode);
        }
    }
}
