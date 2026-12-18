using System.Net;
using System.Net.Http.Json;
using Divine.Core;
using Divine.Fakes;
using Divine.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Divine.Tests.Api
{
    public sealed class ModeTests
    {
        [Fact]
        public async Task RealAddressesCannotBeImpersonatedByASimulatedAliasOrDowngraded()
        {
            using var rig = new ApiRig("solana");
            var c = rig.Anonymous();
            var key = new TestWallet();
            string wallet = key.Address;
            var bad = await c.PostAsJsonAsync("/auth/challenge", new { wallet, mode = "simulated" });
            Assert.Equal(HttpStatusCode.Conflict, bad.StatusCode);
            string challenge = await ApiRig.Challenge(c, wallet);
            var fake = await c.PostAsJsonAsync("/auth/verify",
                new { wallet, challenge, signature = DevSignatureVerifier.Sign(wallet, challenge) });
            Assert.Equal(HttpStatusCode.Unauthorized, fake.StatusCode);
            challenge = await ApiRig.Challenge(c, wallet);
            var downgrade = await c.PostAsJsonAsync("/auth/verify",
                new { wallet, challenge, signature = key.Sign(challenge), mode = "simulated" });
            Assert.Equal(HttpStatusCode.Unauthorized, downgrade.StatusCode);
            var player = await key.Login(rig);
            var swap = await player.PostAsJsonAsync("/queue", new { stake = 0, mode = "simulated" });
            Assert.Equal(HttpStatusCode.Conflict, swap.StatusCode);
            var noFunds = await player.PostAsJsonAsync("/queue", new { stake = 0, fillBots = true });
            Assert.Equal("BOTS_UNAVAILABLE", (await ApiRig.Json(noFunds)).GetProperty("code").GetString());
            var db = rig.Services.GetRequiredService<SqliteDatabase>();
            Assert.Null(db.Scalar("SELECT wallet FROM sessions WHERE token=$t", ("$t", ApiRig.TokenOf(player))));
        }

        [Fact]
        public async Task InterleavedSignaturesAndAliasesMakeTwoSeparateRooms()
        {
            using var rig = new ApiRig("solana");
            var players = new List<HttpClient>();
            var keys = new List<HttpClient>();
            for (int i = 0; i < 4; i++)
            {
                keys.Add(await new TestWallet().Login(rig));
                players.Add(await rig.Login("guest-" + i));
                foreach (var c in new[] { players[i], keys[i] })
                {
                    var response = await c.PostAsJsonAsync("/queue", new { stake = 0, difficulty = i % 2 == 0 ? "hard" : "easy" });
                    var body = await ApiRig.Json(response);
                    Assert.Equal(i == 3 ? "matched" : "queued", body.GetProperty("status").GetString());
                }
            }
            var rooms = rig.Services.GetRequiredService<MatchDirector>().Matches.OrderBy(r => r.Id).ToArray();
            Assert.Equal(2, rooms.Length);
            Assert.All(rooms[0].Match.Roster, a => Assert.StartsWith("guest-", a));
            Assert.Equal("simulated", rooms[0].Mode);
            Assert.Equal("solana", rooms[1].Mode);
            Assert.Equal("hard", rooms[0].Difficulty);
            Assert.Equal(HttpStatusCode.Forbidden, (await players[0].GetAsync("/matches/" + rooms[1].Id)).StatusCode);
            Assert.All(rooms[1].Match.Roster, a => Assert.True(Divine.Solana.SolanaSignatureVerifier.IsAddress(a)));
        }

        [Fact]
        public void StakesRespectHumanCapDifficultyAndBothReserves()
        {
            const long one = Usdc.PerUsdc;
            var set = new[] { 0, one, 3 * one };
            (long amount, string reason) Pick(string level, int draw, long cap = 3*one,
                long balance = 10*one, long treasury = 20*one, bool test = false) =>
                BotStake.Choose(set, level, cap, test, draw, balance, treasury, 8*one);
            Assert.Equal("test-zero", Pick("hard", 12, test:true).reason);
            Assert.Equal("humans-zero", Pick("hard", 12, cap:0).reason);
            Assert.Equal("wallet-reserve", Pick("hard", 12, balance:6*one).reason);
            Assert.Equal("treasury-reserve", Pick("hard", 12, treasury:10*one).reason);
            Assert.All(Enumerable.Range(0,100), n => Assert.InRange(Pick("hard", n, cap:one).amount, 0, one));
            Assert.Equal(9, Enumerable.Range(0,14).Count(i => Pick("easy",i).amount == 0));
            Assert.Equal(9, Enumerable.Range(0,14).Count(i => Pick("hard",i).amount == 3 * one));
            foreach (long tier in set)
            {
                var pieces = BotStake.Pieces(tier);
                ArmorTiers.Validate(pieces);
                Assert.Equal(tier, pieces.Sum());
            }
        }
    }
}
