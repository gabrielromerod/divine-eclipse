using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Divine.Core;
using Divine.Fakes;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiMatchTests
    {
        [Fact]
        public async Task FourPlayersQueueFundPlayAndSettleOverHttp()
        {
            using ApiTable t = await ApiTable.SeatFour();
            Assert.Equal("Funding", await t.State());

            await t.PayAll();
            Assert.Equal("Preparation", await t.State());

            await t.Rig.Advance(MatchTiming.PreparationSeconds);
            Assert.Equal("Combat", await t.State());

            (await t.Drive("break", new { victim = "pacha", piece = "Torso", attackers = new[] { new { wallet = "zeus", damage = 100 } } }))
                .EnsureSuccessStatusCode();
            foreach (string loser in new[] { "ra", "inti", "pacha" })
                (await t.Drive("eliminate", new { victim = loser, eliminator = "zeus" })).EnsureSuccessStatusCode();

            await t.Rig.Advance(1);
            Assert.Equal("Settled", await t.State());

            var result = await ApiRig.Json(await t.Players["zeus"].GetAsync($"/matches/{t.MatchId}/result"));
            Assert.Equal("zeus", result.GetProperty("standings")[0].GetString());
            long paid = result.GetProperty("payouts").EnumerateObject().Sum(p => p.Value.GetInt64());
            Assert.Equal(4 * Usdc.Ticket + 18_000_000, paid + result.GetProperty("platformReserve").GetInt64());

            // No chain is attached here, so no transfer has been paid: the map exists and is empty.
            var settled = await ApiRig.Json(await t.Players["zeus"].GetAsync($"/matches/{t.MatchId}/settlement"));
            Assert.Equal(JsonValueKind.Object, settled.GetProperty("transactions").ValueKind);
            Assert.Empty(settled.GetProperty("transactions").EnumerateObject());

            Assert.Equal(1, (await ApiRig.Json(await t.Rig.Anonymous().GetAsync("/rankings/pantheons"))).GetArrayLength());
            var me = await ApiRig.Json(await t.Players["zeus"].GetAsync("/me"));
            Assert.Equal(1, me.GetProperty("wins").GetInt32());
            Assert.Equal(JsonValueKind.Null, me.GetProperty("openMatchId").ValueKind);
            Assert.Equal(1, me.GetProperty("history")[0].GetProperty("place").GetInt32());
        }

        [Fact]
        public async Task SimulatedTimeoutReplacesOnlyUnpaidSeats()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll("zeus", "pacha");
            await t.Rig.Advance(MatchTiming.FundingSeconds);

            Assert.Equal("Preparation", await t.State());
            var me = await ApiRig.Json(await t.Players["ra"].GetAsync("/me"));
            Assert.Equal(JsonValueKind.Null,me.GetProperty("openMatchId").ValueKind);
            Assert.Equal(30_000_000,me.GetProperty("balance").GetInt64());
            var paid = await ApiRig.Json(await t.Players["pacha"].GetAsync("/me"));
            Assert.Equal(t.MatchId,paid.GetProperty("openMatchId").GetString());
            Assert.Equal(13_000_000,paid.GetProperty("balance").GetInt64());
        }

        [Fact]
        public async Task MeDistinguishesAnAbandonedSeatFromAResumableMatch()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll();
            async Task<JsonElement> Profile(string player) => await ApiRig.Json(await t.Players[player].GetAsync("/me"));
            Assert.False((await Profile("ra")).GetProperty("openMatchAbandoned").GetBoolean());
            (await t.Play("ra", "leave")).EnsureSuccessStatusCode();
            var pending = await Profile("ra");
            Assert.Equal(t.MatchId, pending.GetProperty("openMatchId").GetString());
            Assert.True(pending.GetProperty("openMatchAbandoned").GetBoolean());
            Assert.False((await Profile("zeus")).GetProperty("openMatchAbandoned").GetBoolean());

            await t.Rig.Advance(MatchTiming.PreparationSeconds);
            foreach (string loser in new[] { "inti", "pacha" })
                (await t.Drive("eliminate", new { victim = loser, eliminator = "zeus" })).EnsureSuccessStatusCode();
            await t.Rig.Advance(1);
            var done = await Profile("ra");
            Assert.Equal(JsonValueKind.Null, done.GetProperty("openMatchId").ValueKind);
            Assert.False(done.GetProperty("openMatchAbandoned").GetBoolean());
            var history = done.GetProperty("history")[0];
            Assert.True(history.GetProperty("abandoned").GetBoolean());
            Assert.Equal(0, history.GetProperty("place").GetInt32());
        }

        [Fact]
        public async Task LeavingDuringFundingCancelsTheMatch()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll("zeus");
            (await t.Play("ra", "leave")).EnsureSuccessStatusCode();
            Assert.Equal("Cancelled", await t.State());
        }

        [Fact]
        public async Task AWalletTooPoorToPayIsRefused()
        {
            using ApiTable t = await ApiTable.SeatFour(wallet: 1_000_000);
            var response = await ApiTable.PayOne(t.Players["zeus"], t.MatchId);
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Equal("BALANCE_SHORT", (await ApiRig.Json(response)).GetProperty("code").GetString());
        }

        [Fact]
        public async Task APaymentMustMatchTheIntent()
        {
            using ApiTable t = await ApiTable.SeatFour();
            var wrong = await t.Play("zeus", "payment-confirm", new { signature = SimulatedPayment.Sign("pay:other") });
            Assert.Equal("PAYMENT_MISMATCH", (await ApiRig.Json(wrong)).GetProperty("code").GetString());
            var blank = await t.Play("zeus", "payment-confirm", new { signature = "" });
            Assert.Equal("PAYMENT_NOT_FOUND", (await ApiRig.Json(blank)).GetProperty("code").GetString());
        }

        [Fact]
        public async Task OutsidersCannotSeeAMatchAndPlayersCannotQueueTwice()
        {
            using ApiTable t = await ApiTable.SeatFour();
            HttpClient outsider = await t.Rig.Login("stranger");
            Assert.Equal(HttpStatusCode.Forbidden, (await outsider.GetAsync($"/matches/{t.MatchId}")).StatusCode);

            var again = await t.Players["zeus"].PostAsJsonAsync("/queue", new { stake = 0 });
            Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        }

        [Fact]
        public async Task ResultAndSettlementAreHiddenUntilTheMatchEnds()
        {
            using ApiTable t = await ApiTable.SeatFour();
            var result = await t.Players["zeus"].GetAsync($"/matches/{t.MatchId}/result");
            Assert.Equal("NOT_ENDED", (await ApiRig.Json(result)).GetProperty("code").GetString());
            var settlement = await t.Players["zeus"].GetAsync($"/matches/{t.MatchId}/settlement");
            Assert.Equal("NOT_SETTLED", (await ApiRig.Json(settlement)).GetProperty("code").GetString());
        }

        [Fact]
        public async Task LeavingAQueueYouAreNotInIsRefused()
        {
            using var rig = new ApiRig();
            HttpClient lone = await rig.Login("lone");
            var response = await lone.DeleteAsync("/queue");
            Assert.Equal("NOT_QUEUED", (await ApiRig.Json(response)).GetProperty("code").GetString());
        }
    }
}
