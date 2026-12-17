using System.Net;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiChampionTests
    {
        private static async Task<System.Text.Json.JsonElement> Read(HttpResponseMessage r) => await ApiRig.Json(r);

        [Fact]
        public async Task EveryPlayerStartsWithOneChampionAndSeesTheFourOnOffer()
        {
            using ApiTable t = await ApiTable.SeatFour();
            var view = await Read(await t.Players["zeus"].GetAsync($"/matches/{t.MatchId}/champions"));
            Assert.True(view.GetProperty("open").GetBoolean());
            Assert.Equal(4, view.GetProperty("champions").GetArrayLength());
            Assert.False(view.GetProperty("mine").GetProperty("locked").GetBoolean());
        }

        [Fact]
        public async Task PickingLocksAChampionAndSwapsItWithAnUnlockedHolder()
        {
            using ApiTable t = await ApiTable.SeatFour();
            var picked = await Read(await t.Play("zeus", "pick", new { champion = "Ra" }));
            Assert.Equal("Ra", picked.GetProperty("mine").GetProperty("champion").GetString());
            Assert.True(picked.GetProperty("mine").GetProperty("locked").GetBoolean());

            var champions = new HashSet<string>();
            foreach (string who in ApiTable.Names)
            {
                var v = await Read(await t.Players[who].GetAsync($"/matches/{t.MatchId}/champions"));
                champions.Add(v.GetProperty("mine").GetProperty("champion").GetString()!);
            }
            Assert.Equal(4, champions.Count); // still one champion per player
        }

        [Fact]
        public async Task ALockedChampionCannotBeTakenAndALockedPlayerCannotChange()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.Play("zeus", "pick", new { champion = "Ra" });

            var taken = await t.Play("pacha", "pick", new { champion = "Ra" });
            Assert.Equal(HttpStatusCode.Conflict, taken.StatusCode);
            Assert.Equal("CHAMPION_TAKEN", (await Read(taken)).GetProperty("code").GetString());

            var again = await t.Play("zeus", "pick", new { champion = "Inti" });
            Assert.Equal("ALREADY_PICKED", (await Read(again)).GetProperty("code").GetString());

            var unknown = await t.Play("ra", "pick", new { champion = "Nobody" });
            Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        }

        [Fact]
        public async Task PickingIsClosedOnceTheMatchHasStarted()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll();
            var late = await t.Play("zeus", "pick", new { champion = "Ra" });
            Assert.Equal("WRONG_STATE", (await Read(late)).GetProperty("code").GetString());
        }

        [Fact]
        public async Task TheShopListsItemsAndExplainsWhyYouCannotBuy()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll();
            var shop = await Read(await t.Players["zeus"].GetAsync($"/matches/{t.MatchId}/shop"));
            Assert.Equal(4, shop.GetProperty("items").GetArrayLength());
            Assert.True(shop.GetProperty("locations").GetArrayLength() >= 4);
            Assert.False(shop.GetProperty("items")[0].GetProperty("canBuy").GetBoolean());
            Assert.NotEqual("", shop.GetProperty("items")[0].GetProperty("why").GetString());
        }
    }
}
