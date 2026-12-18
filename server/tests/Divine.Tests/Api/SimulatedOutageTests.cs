using System.Net;
using System.Text.Json;
using Divine.Api.Chain;
using Divine.Persistence;
using Divine.Tests.Chain;
using Microsoft.Extensions.DependencyInjection;

namespace Divine.Tests.Api
{
    // Run the real HTTP endpoints and SQLite against a deliberately unavailable receipt adapter.
    // The test host has no network worker. Only an explicit Step can advance receipts.
    public sealed class SimulatedOutageTests
    {
        [Fact]
        public async Task JumpMatchesEverySecondWithAnInterveningExpiry()
        {
            static async Task<(long[] times, int[] counts, string[] events, long expired)> Run(bool jump)
            {
                using var t = await ApiTable.SeatFour(mixedHost: true);
                await t.PayAll();
                var director = t.Rig.Services.GetRequiredService<Divine.Core.MatchDirector>();
                var room = director.Get(t.MatchId);
                long start = room.Match.Now;
                director.Run(() =>
                {
                    var seats = room.Connections;
                    foreach (var player in ApiTable.Names) seats.Attach(player, start);
                    seats.Detach("zeus", seats.Attach("zeus", start), start);
                    return 0;
                });
                if (jump) await t.Rig.Advance(121);
                else for (int second = 0; second < 121; second++) await t.Rig.Advance(1);
                Assert.True(room.Match.HasAbandoned("zeus"));
                var store = t.Rig.Services.GetRequiredService<ProofStore>();
                var db = t.Rig.Services.GetRequiredService<SqliteDatabase>();
                var m = store.Snapshot(t.MatchId);
                var events = room.Ledger.Events.Select(x => x.EventId).ToArray();
                long expired = (long)db.Scalar("SELECT time FROM room_actions WHERE kind='Expired'")! - start;
                return (m.CheckpointTimes!, store.Checkpoints(m, events.Length), events, expired);
            }
            var expected = await Run(false);
            var jumped = await Run(true);
            Assert.Equal(60, jumped.expired);
            Assert.Equal(expected.expired, jumped.expired);
            Assert.Equal(expected.times, jumped.times);
            Assert.Equal(expected.counts, jumped.counts);
            Assert.Equal(expected.events, jumped.events);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task LocalSettlementSurvivesOutageAndDoesNotPayAgainAfterRecovery(bool longOutage)
        {
            using var table = await ApiTable.SeatFour(mixedHost: true);
            var services = table.Rig.Services;
            var bridge = Assert.IsType<MemoryRollup>(services.GetRequiredService<IRollup>());
            var worker = services.GetRequiredService<RollupRunner>();
            var store = services.GetRequiredService<ProofStore>();
            var payments = services.GetRequiredService<ChainTransferLog>();
            var id = table.MatchId;
            var user = table.Players["zeus"];
            long now = 1000;
            ProofRecord Record() => store.Get(id)!;
            async Task Step()
            {
                var current = Record();
                now = Math.Max(now, current.RetryAt);
                await worker.Step(current, now, CancellationToken.None);
            }
            async Task<JsonElement> Read(string path) => await ApiRig.Json(await user.GetAsync(path));
            async Task<JsonElement> Evidence() => await Read($"/matches/{id}/proof");

            bridge.Unavailable = true;
            await Step();
            Assert.Equal("delayed", Record().Status);
            await table.ToCombat();
            var snapshot = store.Snapshot(id);
            Assert.Equal(new long[] { 30, 60, 90, 120 }, snapshot.CheckpointTimes);
            Assert.Equal(4, snapshot.CheckpointEvents!.Length);
            foreach (string victim in ApiTable.Names.Skip(1))
                (await table.Drive("eliminate", new {victim, eliminator = "zeus"})).EnsureSuccessStatusCode();
            await table.Rig.Advance(1);

            Assert.Equal("Settled", await table.State());
            var result = await Read($"/matches/{id}/settlement");
            long payouts = result.GetProperty("payouts").EnumerateObject().Sum(p => p.Value.GetInt64());
            Assert.Equal(26_000_000, payouts + result.GetProperty("platformReserve").GetInt64());
            var before = await Read("/me");
            long final = before.GetProperty("balance").GetInt64();
            Assert.Equal(25_000_000 + result.GetProperty("payouts").GetProperty("zeus").GetInt64(), final);
            var offline = await Evidence();
            Assert.False(offline.GetProperty("anchored").GetBoolean());
            Assert.Empty(offline.GetProperty("ledgerUrl").GetString()!);
            Assert.Empty(offline.GetProperty("payout").GetString()!);
            Assert.Equal(0, offline.GetProperty("pendingAmount").GetInt64());
            Assert.Empty(payments.Room(id));
            if (longOutage)
            {
                now += ProofPolicy.MaxDelay;
                await Step();
                Assert.Equal("held", Record().Status);
                Assert.Single(store.Alerts());
                var endpoint = $"/operator/settlements/{id}/release";
                Assert.Equal(HttpStatusCode.Unauthorized, (await user.PostAsync(endpoint, null)).StatusCode);
                Assert.Equal("held", Record().Status);
                Assert.Equal(HttpStatusCode.Accepted, (await table.Rig.Operator.PostAsync(endpoint, null)).StatusCode);
            }

            bridge.Unavailable = false;
            for (int n = 0; n < 250 && !Record().Terminal; n++) await Step();
            Assert.True(Record().Status == "confirmed", Record().Status + " " + Record().Reason);
            await Step();
            var recovered = await Evidence();
            Assert.True(recovered.GetProperty("anchored").GetBoolean());
            Assert.Contains("cluster=custom", recovered.GetProperty("ledgerUrl").GetString());
            Assert.Empty(recovered.GetProperty("payout").GetString()!);
            Assert.Equal(0, bridge.Paid);
            Assert.Empty(payments.Room(id));
            var after = await Read("/me");
            Assert.Equal(final, after.GetProperty("balance").GetInt64());
            Assert.Equal(1, after.GetProperty("wins").GetInt32());
            Assert.Equal(1, after.GetProperty("history").GetArrayLength());
        }
    }
}
