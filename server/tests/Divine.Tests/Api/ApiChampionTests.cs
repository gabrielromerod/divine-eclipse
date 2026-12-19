using System.Net;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiChampionTests
    {
        private static async Task<System.Text.Json.JsonElement> Read(HttpResponseMessage r) => await ApiRig.Json(r);

        [Fact]
        public async Task EveryPlayerStartsWithOneChampionAndSeesAllSixteenOnOffer()
        {
            using ApiTable t = await ApiTable.SeatFour();
            var view = await Read(await t.Players["zeus"].GetAsync($"/matches/{t.MatchId}/champions"));
            Assert.True(view.GetProperty("open").GetBoolean());
            Assert.Equal(16, view.GetProperty("champions").GetArrayLength());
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

            var taken = await t.Play("pacha", "pick", new { champion = "Horus" }); // same pantheon as Ra, whose player locked
            Assert.Equal(HttpStatusCode.Conflict, taken.StatusCode);
            Assert.Equal("CHAMPION_TAKEN", (await Read(taken)).GetProperty("code").GetString());

            var again = await t.Play("zeus", "pick", new { champion = "Inti" });
            Assert.Equal("ALREADY_PICKED", (await Read(again)).GetProperty("code").GetString());

            var unknown = await t.Play("rah", "pick", new { champion = "Nobody" });
            Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        }

        [Fact]
        public async Task AnyOfTheSixteenCanBePickedAndEveryPantheonKeepsOnePlayer()
        {
            using ApiTable t = await ApiTable.SeatFour();
            foreach (string pick in new[] { "Athena", "Pachamama", "Susanoo", "Anubis" })
            {
                string who = ApiTable.Names[Array.IndexOf(new[] { "Athena", "Pachamama", "Susanoo", "Anubis" }, pick)];
                var r = await t.Play(who, "pick", new { champion = pick });
                Assert.Equal(HttpStatusCode.OK, r.StatusCode);
            }
            var champions = new HashSet<string>();
            var pantheons = new HashSet<string>();
            foreach (string who in ApiTable.Names)
            {
                var v = await Read(await t.Players[who].GetAsync($"/matches/{t.MatchId}/champions"));
                string champion = v.GetProperty("mine").GetProperty("champion").GetString()!;
                champions.Add(champion);
                foreach (var c in v.GetProperty("champions").EnumerateArray())
                    if (c.GetProperty("champion").GetString() == champion) pantheons.Add(c.GetProperty("pantheon").GetString()!);
            }
            Assert.Equal(4, champions.Count);
            Assert.Equal(4, pantheons.Count);
            Assert.Equal(new[] { "Anubis", "Athena", "Pachamama", "Susanoo" }, champions.OrderBy(c => c).ToArray());
        }

        [Fact]
        public async Task ALockedPantheonShowsAsTakenToEveryoneElse()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.Play("zeus", "pick", new { champion = "Poseidon" });
            var other = await Read(await t.Players["rah"].GetAsync($"/matches/{t.MatchId}/champions"));
            foreach (var c in other.GetProperty("champions").EnumerateArray().Where(c => c.GetProperty("pantheon").GetString() == "Greek"))
                Assert.False(string.IsNullOrEmpty(c.GetProperty("takenBy").GetString()));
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
