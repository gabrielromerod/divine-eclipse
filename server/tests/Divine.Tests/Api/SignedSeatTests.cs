using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Divine.Api.Chain;
using Divine.Api.Composition;
using Divine.Core;
using Divine.Persistence;
using Divine.Solana;
using Divine.Tests.Chain;
using Microsoft.Extensions.DependencyInjection;

namespace Divine.Tests.Api
{
    // Exercise the funded API, not the legacy transfer endpoint. No real cluster, custody key or wallet files.
    public sealed class SignedSeatTests
    {
        private static string Fixture(RollupJob job)
        {
            // Deliberately non-broadcastable envelope for the Ed25519 slot checks in TicketWire.
            var wire = new byte[457];
            wire[0] = wire[129] = 2;
            Base58.Decode(job.Players[job.Seat])!.CopyTo(wire, 133);
            var authority = new TestWallet();
            Base58.Decode(authority.Address)!.CopyTo(wire,165);
            Convert.FromHexString(job.Id).CopyTo(wire,205);
            BitConverter.GetBytes(job.Amount).CopyTo(wire, 197);
            Base58.Decode(authority.SignBytes(wire[129..]))!.CopyTo(wire,65);
            return Convert.ToBase64String(wire);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task SignedSeatsReconcileThroughThePublicApi(bool timeout)
        {
            using var api = new ApiRig("solana");
            T Get<T>() where T: notnull => api.Services.GetRequiredService<T>();
            var bridge = Assert.IsType<MemoryRollup>(Get<IRollup>());
            bridge.Offer = Fixture;
            bridge.Received = new long[4];
            Get<BotFunds>().Refresh(20_000_000, 100_000_000, new Dictionary<string,long>());
            var identities = Enumerable.Range(0, 4).Select(_ => new TestWallet()).ToArray();
            var clients = new List<HttpClient>();
            for (int i = 0; i < identities.Length; i++)
            {
                var player = await identities[i].Login(api);
                clients.Add(player);
                var pieces = new long[] { 0, i==0 ? 1_000_000 : 0, 0 };
                (await player.PostAsJsonAsync("/queue", new { mode="solana", stake=pieces.Sum(), pieces })).EnsureSuccessStatusCode();
            }
            var room = Get<MatchDirector>().Matches.Single();
            var prefix = $"/matches/{room.Id}/";
            var jobs = Get<ChainJobs>();
            var runner = Get<RollupRunner>();
            var store = Get<ProofStore>();
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            ProofRecord Status() => store.Get(room.Id)!;
            async Task Until(Func<bool> done)
            {
                for (int n = 0; n < 250 && !done() && !Status().Terminal; n++)
                {
                    now = Math.Max(now, Status().RetryAt);
                    await runner.Step(Status(), now, CancellationToken.None);
                }
                Assert.True(done(), Status().Status + " " + Status().Reason);
            }
            async Task<JsonElement> Intent(HttpClient client)
            {
                var result = await client.PostAsJsonAsync(prefix + "payment-intent", new {});
                return (await ApiRig.Json(result.EnsureSuccessStatusCode())).GetProperty("chain");
            }
            foreach (var c in clients) await Intent(c);
            await Until(() => jobs.All(room.Id).Count(x => x.State == "offered") == 4);

            // Confirm a mixture of raw signatures and complete signed envelopes before pumping any receipt.
            int count = timeout ? 2 : 4;
            var signed = new List<byte[]>();
            for (int i = 0; i < count; i++)
            {
                var quote = await Intent(clients[i]);
                var bytes = Convert.FromBase64String(quote.GetProperty("wire").GetString()!);
                string signature = identities[i].SignBytes(bytes[129..]);
                Base58.Decode(signature)!.CopyTo(bytes, 1);
                signed.Add(bytes);
                Task<HttpResponseMessage> Confirm(object body) => clients[i].PostAsJsonAsync(prefix + "payment-confirm", body);
                string wrong = identities[(i+1)%4].SignBytes(bytes[129..]);
                Assert.Equal(HttpStatusCode.Conflict, (await Confirm(new {signature=wrong})).StatusCode);
                object request = i%2 == 0 ? new {signature} : new {signedTransaction=Convert.ToBase64String(bytes)};
                Assert.Equal(HttpStatusCode.Accepted, (await Confirm(request)).StatusCode);
                Assert.Equal(HttpStatusCode.Accepted, (await Confirm(request)).StatusCode);
                if (!timeout)
                {
                    Assert.Equal(HttpStatusCode.Conflict, (await Confirm(new { signedTransaction = "malformed" })).StatusCode);
                    Assert.Equal(HttpStatusCode.Conflict, (await Confirm(new {})).StatusCode);
                    Assert.Equal(HttpStatusCode.Accepted, (await Confirm(new { signedTransaction=Convert.ToBase64String(bytes) })).StatusCode);
                }
            }
            await Until(() => room.Match.Paid.Count == count);
            async Task<HttpStatusCode> Recheck(byte[] wire) =>
                (await clients[0].PostAsJsonAsync(prefix+"payment-confirm",new { signedTransaction=Convert.ToBase64String(wire) })).StatusCode;
            Assert.Equal(HttpStatusCode.OK, await Recheck(signed[0]));
            string known = Base58.Encode(signed[0][1..65]);
            var receiptUrl = prefix + "payment-confirm";
            Assert.Equal(HttpStatusCode.OK, (await clients[0].PostAsJsonAsync(receiptUrl,new { signature=known })).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, (await clients[1].PostAsJsonAsync(receiptUrl,new { signature=known })).StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, await Recheck(signed[1]));
            foreach (int offset in new[] { 1, 65, 132, 440 })
            {
                byte[] changed = (byte[])signed[0].Clone();
                changed[offset] ^= 1;
                Assert.Equal(HttpStatusCode.Conflict, await Recheck(changed));
            }
            Assert.Equal(count, jobs.All(room.Id).Count(j => j.Kind=="deposit" && j.State=="complete"));
            if (timeout) await api.Advance(MatchTiming.FundingSeconds);
            else
            {
                await api.Advance(MatchTiming.PreparationSeconds);
                foreach (var c in clients.Skip(1))
                    (await c.PostAsJsonAsync(prefix + "leave-reviewed",
                        new {kind="abandon",loss=0,protectedArmor=0,ticket=Usdc.Ticket,pickups=0})).EnsureSuccessStatusCode();
                await api.Advance(1);
            }
            Assert.Equal(timeout ? MatchState.Cancelled : MatchState.Settled, room.Match.State);
            var first = clients[0];
            async Task<JsonElement> Proof() => await ApiRig.Json(await first.GetAsync(prefix + "proof"));
            var pending = await Proof();
            Assert.False(pending.GetProperty("anchored").GetBoolean());
            var receipts = Get<ChainTransferLog>();
            long expected = room.Match.Result!.Payouts[identities[0].Address];
            Assert.Equal(expected, pending.GetProperty("pendingAmount").GetInt64());
            Assert.All(receipts.Room(room.Id), t => Assert.Equal("pending",t.Status));
            await ReceiptChecks.Compare(first, prefix, receipts.Room(room.Id));
            bridge.DropAfterLanding = true;
            await Until(() => Status().Status == "confirmed");
            var final = await Proof();
            Assert.True(final.GetProperty("anchored").GetBoolean());
            Assert.Equal(0, final.GetProperty("pendingAmount").GetInt64());
            Assert.Equal(final.GetProperty("settlement").GetString(), final.GetProperty("payout").GetString());
            Assert.Equal(1, bridge.Paid);
            Assert.All(bridge.Attempts.Values, n => Assert.Equal(1,n));
            var paid = receipts.Room(room.Id);
            await ReceiptChecks.Compare(first, prefix, paid);
            Assert.Equal(expected, paid.Single(t => t.Wallet == identities[0].Address).Amount);
            Assert.All(paid, t => Assert.Equal("paid", t.Status));
            Assert.Equal(count*Usdc.Ticket+1_000_000, paid.Sum(t=>t.Amount)+room.Match.Result.PlatformReserve);
            if (timeout) Assert.Equal(3_000_000,expected);
        }
    }
}
