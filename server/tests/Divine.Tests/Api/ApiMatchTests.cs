using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Divine.Core;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiMatchTests
    {
        private static readonly string[] Names = { "zeus", "pacha", "ra", "inti" };
        private static readonly long[] Stakes = { 3_000_000, 15_000_000, 0, 0 };

        private sealed class Table
        {
            public ApiRig Rig = new ApiRig();
            public Dictionary<string, HttpClient> Players = new Dictionary<string, HttpClient>();
            public string MatchId = "";
        }

        private static async Task<Table> SeatFour(long wallet = 30_000_000)
        {
            var table = new Table();
            for (int i = 0; i < 4; i++)
            {
                await table.Rig.Grant(Names[i], wallet);
                table.Players[Names[i]] = await table.Rig.Login(Names[i]);
                var queued = await table.Players[Names[i]].PostAsJsonAsync("/queue", new { stake = Stakes[i] });
                var body = await ApiRig.Json(queued);
                if (i == 3) table.MatchId = body.GetProperty("matchId").GetString()!;
            }
            return table;
        }

        private static async Task PayAll(Table table, params string[] who)
        {
            foreach (string name in who)
            {
                var response = await table.Players[name].PostAsJsonAsync(
                    $"/matches/{table.MatchId}/payment-confirm", new { signature = "sig" });
                response.EnsureSuccessStatusCode();
            }
        }

        private static async Task<string> State(Table table) =>
            (await ApiRig.Json(await table.Players["zeus"].GetAsync($"/matches/{table.MatchId}"))).GetProperty("state").GetString()!;

        private static Task<HttpResponseMessage> Drive(Table t, string action, object body) =>
            t.Rig.Operator.PostAsJsonAsync($"/operator/matches/{t.MatchId}/{action}", body);

        [Fact]
        public async Task FourPlayersQueueFundPlayAndSettleOverHttp()
        {
            using var table = new DisposableTable(await SeatFour());
            Table t = table.Value;
            Assert.Equal("Funding", await State(t));

            await PayAll(t, Names);
            Assert.Equal("Preparation", await State(t));

            await t.Rig.Advance(MatchTiming.PreparationSeconds);
            Assert.Equal("Combat", await State(t));

            (await Drive(t, "break", new { victim = "pacha", piece = "Torso", attackers = new[] { new { wallet = "zeus", damage = 100 } } }))
                .EnsureSuccessStatusCode();
            foreach (string loser in new[] { "ra", "inti", "pacha" })
                (await Drive(t, "eliminate", new { victim = loser, eliminator = "zeus" })).EnsureSuccessStatusCode();

            await t.Rig.Advance(1);
            Assert.Equal("Settled", await State(t));

            var result = await ApiRig.Json(await t.Players["zeus"].GetAsync($"/matches/{t.MatchId}/result"));
            Assert.Equal("zeus", result.GetProperty("standings")[0].GetString());
            long paid = result.GetProperty("payouts").EnumerateObject().Sum(p => p.Value.GetInt64());
            Assert.Equal(4 * Usdc.Ticket + 18_000_000, paid + result.GetProperty("platformReserve").GetInt64());

            var rankings = await ApiRig.Json(await t.Rig.Anonymous().GetAsync("/rankings/pantheons"));
            Assert.Equal(1, rankings.GetArrayLength());
            var me = await ApiRig.Json(await t.Players["zeus"].GetAsync("/me"));
            Assert.Equal(1, me.GetProperty("wins").GetInt32());
            Assert.Equal(JsonValueKind.Null, me.GetProperty("openMatchId").ValueKind);
        }

        [Fact]
        public async Task LatePaymentCancelsAndRefundsThoseWhoPaid()
        {
            using var table = new DisposableTable(await SeatFour());
            Table t = table.Value;
            await PayAll(t, "zeus", "pacha");
            await t.Rig.Advance(MatchTiming.FundingSeconds);

            Assert.Equal("Cancelled", await State(t));
            var me = await ApiRig.Json(await t.Players["pacha"].GetAsync("/me"));
            Assert.Equal(30_000_000, me.GetProperty("balance").GetInt64());
        }

        [Fact]
        public async Task LeavingDuringFundingCancelsTheMatch()
        {
            using var table = new DisposableTable(await SeatFour());
            Table t = table.Value;
            await PayAll(t, "zeus");
            (await t.Players["ra"].PostAsync($"/matches/{t.MatchId}/leave", null)).EnsureSuccessStatusCode();
            Assert.Equal("Cancelled", await State(t));
        }

        [Fact]
        public async Task AWalletTooPoorToPayIsRefused()
        {
            using var table = new DisposableTable(await SeatFour(wallet: 1_000_000));
            var response = await table.Value.Players["zeus"].PostAsJsonAsync(
                $"/matches/{table.Value.MatchId}/payment-confirm", new { signature = "sig" });
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Equal("BALANCE_SHORT", (await ApiRig.Json(response)).GetProperty("code").GetString());
        }

        [Fact]
        public async Task OutsidersCannotSeeAMatchAndPlayersCannotQueueTwice()
        {
            using var table = new DisposableTable(await SeatFour());
            Table t = table.Value;
            HttpClient outsider = await t.Rig.Login("stranger");
            Assert.Equal(HttpStatusCode.Forbidden, (await outsider.GetAsync($"/matches/{t.MatchId}")).StatusCode);

            var again = await t.Players["zeus"].PostAsJsonAsync("/queue", new { stake = 0 });
            Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        }

        [Fact]
        public async Task ResultIsHiddenUntilTheMatchEnds()
        {
            using var table = new DisposableTable(await SeatFour());
            var response = await table.Value.Players["zeus"].GetAsync($"/matches/{table.Value.MatchId}/result");
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        private sealed class DisposableTable : IDisposable
        {
            public Table Value { get; }
            public DisposableTable(Table value) { Value = value; }
            public void Dispose() => Value.Rig.Dispose();
        }
    }
}
