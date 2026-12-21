using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Divine.Combat;
using Divine.Core;
using Xunit;

namespace Divine.Tests.Api
{
    public class ApiNetcodeTests
    {
        private static async Task<WebSocket> Connect(ApiTable t, object resume)
        {
            var socket = await t.Rig.Sockets().ConnectAsync(new Uri($"ws://localhost/ws/matches/{t.MatchId}"), default);
            await socket.SendAsync(JsonSerializer.SerializeToUtf8Bytes(resume), WebSocketMessageType.Text, true, default);
            return socket;
        }

        private static async Task<JsonElement> Until(WebSocket socket, string type, Func<JsonElement, bool>? wanted = null)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var buffer = new byte[64 * 1024];
            while (true)
            {
                var read = await socket.ReceiveAsync(buffer, timeout.Token);
                var message = JsonDocument.Parse(Encoding.UTF8.GetString(buffer, 0, read.Count)).RootElement.Clone();
                if (message.GetProperty("type").GetString() == type && (wanted == null || wanted(message))) return message;
            }
        }

        private static CombatHub Hub(ApiTable t) => (CombatHub)t.Rig.Services.GetService(typeof(CombatHub))!;

        [Fact]
        public async Task AClientThatAsksForProtocolTwoGetsItAndAnOlderClientKeepsItsStream()
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll();
            string zeus = ApiRig.TokenOf(t.Players["zeus"]), ra = ApiRig.TokenOf(t.Players["ra"]), inti = ApiRig.TokenOf(t.Players["inti"]);
            var modern = await Connect(t, new { type = "Resume", token = zeus, lastSeq = 0, compact = true, net = 2 });
            var welcome = await Until(modern, "Welcome");
            Assert.True(welcome.GetProperty("net").GetProperty("v2").GetBoolean());
            Assert.Equal(3, welcome.GetProperty("net").GetProperty("buffer").GetInt32());
            await modern.SendAsync(JsonSerializer.SerializeToUtf8Bytes(new { type = "Input", mx = 1, mz = 0, seq = 7 }), WebSocketMessageType.Text, true, default);
            var first = await Until(modern, "Snapshot");
            Assert.Equal(2, first.GetProperty("v").GetInt32());
            Assert.False(first.GetProperty("delta").GetBoolean());
            Assert.Equal(UnitState.Everything, first.GetProperty("units")[0].GetProperty("f").GetInt32());
            // The movement is acknowledged by its sequence number and shows up as a position-only row.
            var moved = await Until(modern, "Snapshot", f => f.GetProperty("you").GetProperty("ack").GetInt32() == 7 && f.GetProperty("units").GetArrayLength() > 0);
            Assert.True(moved.GetProperty("delta").GetBoolean());
            Assert.True((moved.GetProperty("units")[0].GetProperty("f").GetInt32() & UnitState.Position) != 0);
            Assert.False(moved.GetProperty("units")[0].TryGetProperty("name", out _));

            var compact = await Connect(t, new { type = "Resume", token = ra, lastSeq = 0, compact = true });
            var older = await Until(compact, "Snapshot");
            Assert.False(older.TryGetProperty("v", out _));
            Assert.True(older.TryGetProperty("shots", out _));

            Hub(t).Net.Protocol2 = false;
            var refused = await Connect(t, new { type = "Resume", token = inti, lastSeq = 0, compact = true, net = 2 });
            Assert.False((await Until(refused, "Welcome")).GetProperty("net").GetProperty("v2").GetBoolean());
            Assert.False((await Until(refused, "Snapshot")).TryGetProperty("v", out _));
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task FramesArriveTwentyTimesASecondWithEitherPump(bool aligned)
        {
            using ApiTable t = await ApiTable.SeatFour();
            await t.PayAll();
            Hub(t).Net.StepAlignedPump = aligned;
            Hub(t).Net.ReadPath = aligned;
            var socket = await Connect(t, new { type = "Resume", token = ApiRig.TokenOf(t.Players["zeus"]), lastSeq = 0, compact = true, net = 2 });
            await socket.SendAsync(JsonSerializer.SerializeToUtf8Bytes(new { type = "Ack", seq = 41 }), WebSocketMessageType.Text, true, default);
            Assert.Equal(41, (await Until(socket, "Acked")).GetProperty("seq").GetInt32());
            long start = (await Until(socket, "Snapshot")).GetProperty("step").GetInt64(), last = start;
            int frames = 0;
            while (last - start < 60)
            {
                long step = (await Until(socket, "Snapshot")).GetProperty("step").GetInt64();
                // Behind a step every frame shows a new one. The timer pump may repeat a step, as it always could.
                Assert.True(aligned ? step > last : step >= last);
                last = step;
                frames++;
            }
            // Sixty steps are two seconds: about forty frames, never one per step. A busy test machine
            // runs several steps in one pass, which can only lower the count.
            Assert.InRange(frames, 15, 46);
        }

        private sealed class CountingStore : IMatchStore
        {
            public int Transactions;
            public T Execute<T>(Func<T> action, IEnumerable<MatchEntry> rooms) { Transactions++; return action(); }
            public void Attach(MatchEntry entry) { }
            public void Advance(MatchEntry entry, long actual) { }
        }

        [Fact]
        public async Task ReadingAFrameOpensNoStoreTransaction()
        {
            using ApiTable t = await ApiTable.SeatFour();
            var director = (MatchDirector)t.Rig.Services.GetService(typeof(MatchDirector))!;
            var store = new CountingStore();
            director.UseStore(store);
            Assert.Equal(5, director.Read(() => 5));
            Assert.Equal(0, store.Transactions);
            Assert.Equal(6, director.Run(() => 6));
            Assert.True(store.Transactions >= 1);
        }
    }
}
