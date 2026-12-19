using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiPlayTests
    {
        private static async Task<string> Code(HttpResponseMessage response) =>
            (await ApiRig.Json(response)).GetProperty("code").GetString()!;

        private static async Task<long> Earnings(ApiTable t, string player)
        {
            var events = await ApiRig.Json(await t.Players[player].GetAsync($"/matches/{t.MatchId}/ledger"));
            long total = 0;
            foreach (var e in events.EnumerateArray())
                foreach (var x in e.GetProperty("entries").EnumerateArray())
                {
                    if (x.GetProperty("to").GetString() == "earnings:" + player) total += x.GetProperty("amount").GetInt64();
                    if (x.GetProperty("from").GetString() == "earnings:" + player) total -= x.GetProperty("amount").GetInt64();
                }
            return total;
        }

        [Fact]
        public async Task AltarContractFlowsFromIssueToPaidTicksAndArmorPurchase()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll();

            var issued = await ApiRig.Json(await t.Drive("contracts/issue", new { kind = "AltarOfFaith" }));
            string cid = issued.GetProperty("id").GetString()!;
            var visible = await ApiRig.Json(await t.Players["zeus"].GetAsync($"/matches/{t.MatchId}/contracts"));
            Assert.True(visible.GetArrayLength() >= 1);

            (await t.Play("zeus", $"contracts/{cid}/accept")).EnsureSuccessStatusCode();
            for (int tick = 1; tick <= 4; tick++)
                (await t.Drive($"contracts/{cid}/altar-tick", new { wallet = "zeus", tick })).EnsureSuccessStatusCode();
            Assert.Equal(200_000, await Earnings(t, "zeus"));

            await t.Place("zeus", new DivineEclipse.Arena.GroundPoint(0, 30));
            var away = await t.Play("zeus", "armor/buy", new { purchaseId = "b0", amount = 50_000 });
            Assert.Equal("NOT_AT_SHOP", await Code(away));
            await t.StandAtShop("zeus");
            var bought = await ApiRig.Json(await t.Play("zeus", "armor/buy", new { purchaseId = "b1", amount = 150_000 }));
            Assert.Equal(3_150_000, bought.GetProperty("armor").GetInt64());
            Assert.Equal(50_000, bought.GetProperty("earnings").GetInt64());

            var tooMuch = await t.Play("zeus", "armor/buy", new { purchaseId = "b2", amount = 150_000 });
            Assert.Equal(HttpStatusCode.Conflict, tooMuch.StatusCode);
            Assert.Equal("BALANCE_SHORT", await Code(tooMuch));
        }

        [Fact]
        public async Task CooperativeSplitIsNegotiatedOverHttpAndPaidAsAgreed()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll();
            string cid = (await ApiRig.Json(await t.Drive("contracts/issue", new { kind = "DivineAlliance" }))).GetProperty("id").GetString()!;
            await t.Play("zeus", $"contracts/{cid}/accept");
            await t.Play("rah", $"contracts/{cid}/accept");

            var bad = await t.Play("zeus", $"contracts/{cid}/coop/propose", new { shares = new Dictionary<string, int> { { "zeus", 55 }, { "rah", 45 } } });
            Assert.Equal("SPLIT_INVALID", await Code(bad));

            (await t.Play("zeus", $"contracts/{cid}/coop/propose", new { shares = new Dictionary<string, int> { { "zeus", 60 }, { "rah", 40 } } }))
                .EnsureSuccessStatusCode();
            var locked = await ApiRig.Json(await t.Play("rah", $"contracts/{cid}/coop/respond", new { agree = true }));
            Assert.Equal("Locked", locked.GetProperty("status").GetString());

            (await t.Drive($"contracts/{cid}/complete", new { wallet = "zeus" })).EnsureSuccessStatusCode();
            Assert.Equal(480_000, await Earnings(t, "zeus"));
            Assert.Equal(320_000, await Earnings(t, "rah"));
        }

        [Fact]
        public async Task LootRelicAndCheckpointsAreVisibleAndDriveable()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.ToCombat();

            (await t.Drive("loot/l1/pickup", new { wallet = "zeus" })).EnsureSuccessStatusCode();
            (await t.Drive("loot/l1/secure", new { wallet = "zeus" })).EnsureSuccessStatusCode();
            var loot = await ApiRig.Json(await t.Players["rah"].GetAsync($"/matches/{t.MatchId}/loot"));
            Assert.Equal(8, loot.GetArrayLength());

            var early = await t.Drive("relic/fund");
            Assert.Equal("WRONG_STATE", await Code(early));

            await t.Rig.Advance(600);
            var relic = await ApiRig.Json(await t.Players["rah"].GetAsync($"/matches/{t.MatchId}/relic"));
            Assert.Equal("Funded", relic.GetProperty("state").GetString());

            (await t.Drive("relic/capture", new { wallet = "rah", seconds = 20 })).EnsureSuccessStatusCode();
            var done = await ApiRig.Json(await t.Players["rah"].GetAsync($"/matches/{t.MatchId}/relic"));
            Assert.Equal("Captured", done.GetProperty("state").GetString());

            var checkpoints = await ApiRig.Json(await t.Players["rah"].GetAsync($"/matches/{t.MatchId}/checkpoints"));
            Assert.True(checkpoints.GetArrayLength() >= 1);
        }

        [Fact]
        public async Task OperatorObjectiveRoutesNeedTheKey()
        {
            using ApiTable t = await ApiTable.SeatFour();
            var response = await t.Rig.Anonymous().PostAsJsonAsync(
                $"/operator/matches/{t.MatchId}/contracts/issue", new { kind = "LostRelic" });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task ChallengesAreRateLimitedPerWallet()
        {
            using var rig = new ApiRig();
            HttpClient client = rig.Anonymous();
            HttpResponseMessage last = null!;
            for (int i = 0; i < 11; i++) last = await client.PostAsJsonAsync("/auth/challenge", new { wallet = "spam" });
            Assert.Equal(HttpStatusCode.TooManyRequests, last.StatusCode);
            Assert.Equal("RATE_LIMITED", await Code(last));
        }

        [Fact]
        public async Task AnExpiredChallengeIsRefusedAsExpired()
        {
            using var rig = new ApiRig();
            HttpClient client = rig.Anonymous();
            string challenge = await ApiRig.Challenge(client, "zeus");
            await rig.Advance(Divine.Core.AuthService.ChallengeSeconds + 1);

            var response = await client.PostAsJsonAsync("/auth/verify",
                new { wallet = "zeus", challenge, signature = Divine.Fakes.DevSignatureVerifier.Sign("zeus", challenge) });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Equal("CHALLENGE_EXPIRED", await Code(response));
        }
    }
}
