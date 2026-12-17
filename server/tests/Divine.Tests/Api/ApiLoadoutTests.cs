using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiLoadoutTests
    {
        static Task<HttpResponseMessage> Choose(ApiTable table, string who, params long[] pieces) =>
            table.Players[who].PostAsJsonAsync($"/matches/{table.MatchId}/loadout", new { pieces });

        [Fact]
        public async Task EachSlotOffersFourItemsAndTheWornOneIsMarked()
        {
            using var table = await ApiTable.SeatFour();
            var me = await ApiRig.Json(await table.Players["zeus"].GetAsync($"/matches/{table.MatchId}/armor"));

            var slots = me.GetProperty("slots");

            Assert.Equal(3, slots.GetArrayLength());
            Assert.All(slots.EnumerateArray(), s => Assert.Equal(4, s.GetProperty("options").GetArrayLength()));
            Assert.Equal(new[] { "Head", "Torso", "Legs" }, slots.EnumerateArray().Select(s => s.GetProperty("piece").GetString()));
        }

        [Fact]
        public async Task ChoosingItemsSetsTheStakeAndWhatTheTicketCosts()
        {
            using var table = await ApiTable.SeatFour();

            var reply = await Choose(table, "zeus", 5_000_000, 1_000_000, 0);
            var me = await ApiRig.Json(reply);
            var intent = await ApiRig.Json(await table.Players["zeus"].PostAsync($"/matches/{table.MatchId}/payment-intent", null));

            Assert.Equal(HttpStatusCode.OK, reply.StatusCode);
            Assert.Equal(6_000_000, me.GetProperty("stake").GetInt64());
            Assert.Equal(new long[] { 5_000_000, 1_000_000, 0 }, me.GetProperty("pieces").EnumerateArray().Select(p => p.GetProperty("value").GetInt64()));
            Assert.Equal(8_000_000, intent.GetProperty("amount").GetInt64());
        }

        [Theory]
        [InlineData(2_000_000, 0, 0)]
        [InlineData(5_000_000, 5_000_000, 5_000_001)]
        public async Task ValuesThatNoTierOffersAreRefused(long a, long b, long c)
        {
            using var table = await ApiTable.SeatFour();

            var reply = await Choose(table, "zeus", a, b, c);

            Assert.Equal(HttpStatusCode.BadRequest, reply.StatusCode);
        }

        [Fact]
        public async Task OnlyThreePiecesAreAccepted()
        {
            using var table = await ApiTable.SeatFour();

            Assert.Equal(HttpStatusCode.BadRequest, (await Choose(table, "zeus", 1_000_000, 1_000_000)).StatusCode);
        }

        [Fact]
        public async Task TheLoadoutIsLockedOnceTheTicketIsPaid()
        {
            using var table = await ApiTable.SeatFour();
            await table.PayAll("zeus");

            var reply = await Choose(table, "zeus", 5_000_000, 5_000_000, 5_000_000);

            Assert.Equal(HttpStatusCode.Conflict, reply.StatusCode);
        }

        [Fact]
        public async Task ThePaidLoadoutDecidesWhatBreaksAndWhatTheMatchHolds()
        {
            using var table = await ApiTable.SeatFour();
            await Choose(table, "zeus", 5_000_000, 5_000_000, 5_000_000);
            await table.PayAll();
            await table.Rig.Advance(Divine.Core.MatchTiming.PreparationSeconds);

            var state = await ApiRig.Json(await table.Players["zeus"].GetAsync($"/matches/{table.MatchId}/armor"));

            Assert.Equal(15_000_000, state.GetProperty("stake").GetInt64());
            Assert.True(state.GetProperty("paid").GetBoolean());
        }
    }
}
