using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiRealtimeTests
    {
        private sealed class Client
        {
            private readonly WebSocket _socket;
            public Client(WebSocket socket) { _socket = socket; }

            public async Task Send(object message) =>
                await _socket.SendAsync(JsonSerializer.SerializeToUtf8Bytes(message), WebSocketMessageType.Text, true, default);

            /// <summary>Reads messages until one of the wanted type arrives, or fails after five seconds.</summary>
            public async Task<JsonElement> Until(string type)
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                var buffer = new byte[64 * 1024];
                while (true)
                {
                    var read = await _socket.ReceiveAsync(buffer, timeout.Token);
                    var message = JsonDocument.Parse(Encoding.UTF8.GetString(buffer, 0, read.Count)).RootElement.Clone();
                    if (message.GetProperty("type").GetString() == type) return message;
                }
            }
        }

        private static async Task<Client> Connect(ApiTable t, string player)
        {
            var socket = await t.Rig.Sockets().ConnectAsync(new Uri($"ws://localhost/ws/matches/{t.MatchId}"), default);
            var client = new Client(socket);
            await client.Send(new { type = "Resume", token = ApiRig.TokenOf(t.Players[player]), lastSeq = 0 });
            return client;
        }

        [Fact]
        public async Task ResumeSendsWelcomeAndTheLedgerHistory()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll();
            Client zeus = await Connect(t, "zeus");

            var welcome = await zeus.Until("Welcome");
            Assert.Equal("zeus", welcome.GetProperty("you").GetString());
            Assert.Equal("Preparation", welcome.GetProperty("match").GetProperty("state").GetString());
            var first = await zeus.Until("LedgerEvent");
            Assert.Equal(1, first.GetProperty("seq").GetInt32());
            var rows = await ApiRig.Json(await t.Players["zeus"].GetAsync($"/matches/{t.MatchId}/ledger"));
            long at = first.GetProperty("recordedAt").GetInt64();
            Assert.True(at > 0);
            Assert.Equal(at, rows[0].GetProperty("recordedAt").GetInt64());
        }

        [Fact]
        public async Task ForgeStartBuysArmorAndPushesTheBalanceChange()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll();
            string cid = (await ApiRig.Json(await t.Drive("contracts/issue", new { kind = "AltarOfFaith" }))).GetProperty("id").GetString()!;
            await t.Play("zeus", $"contracts/{cid}/accept");
            await t.Drive($"contracts/{cid}/altar-tick", new { wallet = "zeus", tick = 1 });

            Client zeus = await Connect(t, "zeus");
            await zeus.Until("Welcome");
            // Armor is only sold at a village or sanctuary, so stand in one first.
            var hub = t.Rig.Services.GetService(typeof(Divine.Combat.CombatHub)) as Divine.Combat.CombatHub;
            Divine.Combat.MatchCombat? fight = null;
            for (int i = 0; i < 50 && (fight = hub!.Of(t.MatchId)) == null; i++) await Task.Delay(50);
            var shop = fight!.World.Map.Shops[0].Point;
            fight.Game.Units[fight.IndexOf("zeus")].position = shop;
            await zeus.Send(new { type = "ForgeStart", purchaseId = "f1", amount = 50_000 });

            Assert.Equal(3_050_000, (await zeus.Until("ForgeResult")).GetProperty("armor").GetInt64());
            var balance = await zeus.Until("BalanceChanged");
            Assert.True(balance.GetProperty("provisional").GetBoolean());
        }

        [Fact]
        public async Task SnapshotsStreamAndInteractIsStillRefused()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll();
            Client zeus = await Connect(t, "zeus");
            await zeus.Until("Welcome");
            await zeus.Send(new { type = "Input", mx = 1, mz = 0 });
            var frame = await zeus.Until("Snapshot");
            Assert.Equal(0, frame.GetProperty("you").GetProperty("unit").GetInt32());
            Assert.True(frame.GetProperty("units").GetArrayLength() >= 4);
            await zeus.Send(new { type = "Interact" });
            Assert.Equal("NOT_IMPLEMENTED", (await zeus.Until("Error")).GetProperty("code").GetString());
        }

        [Fact]
        public async Task ABadTokenIsRefusedAndAnOutsiderCannotJoin()
        {
            using ApiTable t = await ApiTable.SeatFour();
            var socket = await t.Rig.Sockets().ConnectAsync(new Uri($"ws://localhost/ws/matches/{t.MatchId}"), default);
            var client = new Client(socket);
            await client.Send(new { type = "Resume", token = "nope" });
            Assert.Equal("UNAUTHORIZED", (await client.Until("Error")).GetProperty("code").GetString());

            HttpClient stranger = await t.Rig.Login("stranger");
            await client.Send(new { type = "Resume", token = ApiRig.TokenOf(stranger) });
            Assert.Equal("FORBIDDEN", (await client.Until("Error")).GetProperty("code").GetString());
        }

        [Fact]
        public async Task MatchEndedIsPushedWhenTheMatchSettles()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.ToCombat();
            Client zeus = await Connect(t, "zeus");
            await zeus.Until("Welcome");

            foreach (string loser in new[] { "ra", "inti", "pacha" })
                await t.Drive("eliminate", new { victim = loser, eliminator = "zeus" });
            await t.Rig.Advance(1);

            var ended = await zeus.Until("MatchEnded");
            Assert.Equal("zeus", ended.GetProperty("result").GetProperty("standings")[0].GetString());
        }
    }
}
