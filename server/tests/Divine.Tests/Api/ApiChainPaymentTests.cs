using System.Net;
using System.Net.Http.Json;
using Divine.Core;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiChainPaymentTests
    {
        private const string Treasury = "Treasury1111111111111111111111111111111111";
        private static readonly string[] Wallets =
        {
            "Aaaa1111111111111111111111111111111111111111", "Bbbb1111111111111111111111111111111111111111",
            "Cccc1111111111111111111111111111111111111111", "Dddd1111111111111111111111111111111111111111",
        };

        private sealed class FakeChain : IChainPayments
        {
            public readonly Dictionary<string, (string payer, long amount)> Known = new Dictionary<string, (string, long)>();
            public string Treasury { get; set; } = ApiChainPaymentTests.Treasury;
            public string Mint => "mint";
            public string Cluster => "devnet";
            public long Balance(string wallet) => 7_000_000;
            public ChainCheck Verify(string signature, string payer, long amount) =>
                !Known.TryGetValue(signature, out var tx) ? ChainCheck.NotFound
                : tx.payer == payer && tx.amount == amount ? ChainCheck.Confirmed : ChainCheck.Mismatch;
        }

        private static async Task<(ApiRig rig, Dictionary<string, HttpClient> players, string match)> Seat(FakeChain chain)
        {
            var rig = new ApiRig(null, s => s.AddSingleton(new Divine.Api.Composition.ChainGate(chain)));
            var players = new Dictionary<string, HttpClient>();
            string match = "";
            foreach (string wallet in Wallets)
            {
                players[wallet] = await rig.Login(wallet);
                var body = await ApiRig.Json(await players[wallet].PostAsJsonAsync("/queue", new { stake = 0 }));
                if (body.TryGetProperty("matchId", out var id) && id.ValueKind == System.Text.Json.JsonValueKind.String) match = id.GetString()!;
            }
            return (rig, players, match);
        }

        private static Task<HttpResponseMessage> Confirm(HttpClient player, string match, string signature) =>
            player.PostAsJsonAsync($"/matches/{match}/payment-confirm", new { signature });

        [Fact]
        public async Task ARealWalletPaysOnlyWithAConfirmedTransactionAndItCannotBeReused()
        {
            var chain = new FakeChain();
            var (rig, players, match) = await Seat(chain);
            using var _ = rig;
            chain.Known["good"] = (Wallets[0], Usdc.Ticket);
            chain.Known["short"] = (Wallets[1], Usdc.Ticket - 1);

            var intent = await ApiRig.Json(await players[Wallets[0]].PostAsync($"/matches/{match}/payment-intent", null));
            Assert.Equal(Treasury, intent.GetProperty("chain").GetProperty("treasury").GetString());

            Assert.Equal(HttpStatusCode.NotFound, (await Confirm(players[Wallets[0]], match, "unknown")).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await Confirm(players[Wallets[1]], match, "short")).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await Confirm(players[Wallets[1]], match, "good")).StatusCode);

            var paid = await Confirm(players[Wallets[0]], match, "good");
            Assert.Equal(HttpStatusCode.OK, paid.StatusCode);
            Assert.Equal("Collected", (await ApiRig.Json(paid)).GetProperty("payment").GetString());
            Assert.Equal(HttpStatusCode.Conflict, (await Confirm(players[Wallets[2]], match, "good")).StatusCode);
        }

        [Fact]
        public async Task WithoutATreasuryRealWalletsCanSignInButNotPay()
        {
            var (rig, players, match) = await Seat(new FakeChain { Treasury = "" });
            using var _ = rig;
            var intent = await players[Wallets[0]].PostAsync($"/matches/{match}/payment-intent", null);
            Assert.Equal(HttpStatusCode.Conflict, intent.StatusCode);
            Assert.Equal("TREASURY_NOT_SET", (await ApiRig.Json(intent)).GetProperty("code").GetString());
        }

        [Fact]
        public async Task TheSimulatedFaucetIsRefusedForRealWalletsAndTheBalanceComesFromTheChain()
        {
            var (rig, players, _) = await Seat(new FakeChain());
            using var _ = rig;
            var faucet = await players[Wallets[0]].PostAsync("/me/faucet", null);
            Assert.Equal("USE_DEVNET_FAUCET", (await ApiRig.Json(faucet)).GetProperty("code").GetString());
            var me = await ApiRig.Json(await players[Wallets[0]].GetAsync("/me"));
            Assert.Equal(7_000_000, me.GetProperty("balance").GetInt64());
        }
    }
}
