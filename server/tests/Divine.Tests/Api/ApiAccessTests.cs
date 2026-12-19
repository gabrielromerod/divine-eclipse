using System.Net;
using System.Net.Http.Json;
using Divine.Fakes;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiAccessTests
    {
        [Fact]
        public async Task LoginRejectsAWrongSignature()
        {
            using var rig = new ApiRig();
            HttpClient client = rig.Anonymous();
            string challenge = await ApiRig.Challenge(client, "zeus");

            var response = await client.PostAsJsonAsync("/auth/verify",
                new { wallet = "zeus", challenge, signature = "forged" });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            Assert.Equal("BAD_SIGNATURE", (await ApiRig.Json(response)).GetProperty("code").GetString());
        }

        [Fact]
        public async Task AChallengeWorksOnlyOnce()
        {
            using var rig = new ApiRig();
            HttpClient client = rig.Anonymous();
            string challenge = await ApiRig.Challenge(client, "zeus");
            var body = new { wallet = "zeus", challenge, signature = DevSignatureVerifier.Sign("zeus", challenge) };

            Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/auth/verify", body)).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/auth/verify", body)).StatusCode);
        }

        [Fact]
        public async Task AnotherWalletCannotUseMyChallenge()
        {
            using var rig = new ApiRig();
            HttpClient client = rig.Anonymous();
            string challenge = await ApiRig.Challenge(client, "zeus");

            var response = await client.PostAsJsonAsync("/auth/verify",
                new { wallet = "rah", challenge, signature = DevSignatureVerifier.Sign("rah", challenge) });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task PlayerRoutesNeedASession()
        {
            using var rig = new ApiRig();
            var response = await rig.Anonymous().GetAsync("/me");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task OperatorRoutesNeedTheOperatorKey()
        {
            using var rig = new ApiRig();
            var response = await rig.Anonymous().PostAsJsonAsync("/operator/grant", new { wallet = "zeus", amount = 1_000_000 });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GrantsAreCappedAndShowUpInTheWallet()
        {
            using var rig = new ApiRig();
            await rig.Grant("zeus", 5_000_000);
            HttpClient zeus = await rig.Login("zeus");
            Assert.Equal(5_000_000, (await ApiRig.Json(await zeus.GetAsync("/me"))).GetProperty("balance").GetInt64());

            var tooMuch = await rig.Operator.PostAsJsonAsync("/operator/grant", new { wallet = "zeus", amount = 1_000_000_000 });
            Assert.Equal(HttpStatusCode.BadRequest, tooMuch.StatusCode);
        }

        [Fact]
        public async Task QuoteAndConfigMatchTheApprovedRules()
        {
            using var rig = new ApiRig();
            var quote = await ApiRig.Json(await rig.Anonymous().GetAsync("/stake-quote?amount=3000000"));
            Assert.Equal(166, quote.GetProperty("durability").GetInt64());

            var config = await ApiRig.Json(await rig.Anonymous().GetAsync("/config"));
            Assert.Equal(2_000_000, config.GetProperty("ticket").GetInt64());
            Assert.Equal("simulated", config.GetProperty("walletMode").GetString());

            var outOfRange = await rig.Anonymous().GetAsync("/stake-quote?amount=16000000");
            Assert.Equal(HttpStatusCode.BadRequest, outOfRange.StatusCode);
        }

        [Fact]
        public async Task SignUpDetailsAreSavedAndValidated()
        {
            using var rig = new ApiRig();
            var player = await rig.Login("renzo");
            var bad = await player.PutAsJsonAsync("/me/profile", new { name = "R", country = "PE" });
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, bad.StatusCode);
            var badCountry = await player.PutAsJsonAsync("/me/profile", new { name = "Renzo", country = "XX" });
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, badCountry.StatusCode);

            (await player.PutAsJsonAsync("/me/profile", new { name = "Renzo", country = "PE" })).EnsureSuccessStatusCode();
            var me = await ApiRig.Json(await player.GetAsync("/me"));
            Assert.Equal("Renzo", me.GetProperty("name").GetString());
            Assert.Equal("PE", me.GetProperty("country").GetString());
            var countries = await ApiRig.Json(await rig.Anonymous().GetAsync("/countries"));
            Assert.True(countries.GetArrayLength() > 10);
        }
    }
}
