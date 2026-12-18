using System.Net;
using System.Net.Http.Json;
using Divine.Core;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Divine.Tests.Api
{
    public class DepartureTests
    {
        private const string Path = "leave-reviewed";

        private static object Review(long loss = 0, long armor = 3_000_000, long ticket = 2_000_000, int pickups = 0) =>
            new { kind = "abandon", loss, protectedArmor = armor, ticket, pickups };

        private static async Task Reject(HttpResponseMessage reply)
        {
            Assert.Equal(HttpStatusCode.Conflict, reply.StatusCode);
            Assert.Equal("EXIT_CHANGED", (await ApiRig.Json(reply)).GetProperty("code").GetString());
        }

        private static MatchEntry Room(ApiTable t) =>
            t.Rig.Services.GetRequiredService<MatchDirector>().Get(t.MatchId);

        [Fact]
        public async Task TickInTransitRequiresNewReviewAndRetryPaysOnce()
        {
            using var t = await ApiTable.SeatFour();
            await t.PayAll();
            var cid = (await ApiRig.Json(await t.Drive("contracts/issue", new {kind = "AltarOfFaith"}))).GetProperty("id").GetString();
            (await t.Play("zeus", $"contracts/{cid}/accept")).EnsureSuccessStatusCode();
            var old = Review();
            (await t.Drive($"contracts/{cid}/altar-tick", new {wallet = "zeus", tick = 1})).EnsureSuccessStatusCode();
            var room = Room(t);
            int leaves = 0;
            var log = room.Journal;
            room.Journal = (who,kind,body) => { if (kind == "Leave") leaves++; log?.Invoke(who, kind, body); };
            await Reject(await t.Play("zeus", Path, old));
            Assert.Equal(0, leaves);
            Assert.Contains("zeus", room.Match.Alive);
            Assert.Equal(50_000, room.Ledger.Balance(Accounts.Earnings("zeus")));
            (await t.Play("zeus", Path, Review(50_000))).EnsureSuccessStatusCode();
            (await t.Play("zeus", Path, Review(50_000))).EnsureSuccessStatusCode();
            Assert.Equal(1, leaves);
            Assert.True(room.Match.HasAbandoned("zeus"));
            Assert.Equal(3_000_000, room.Ledger.Balance(Accounts.Returned("zeus")));
            Assert.Equal(50_000, ApiTable.Names.Skip(1).Sum(n => room.Ledger.Balance(Accounts.Earnings(n))));
        }

        [Fact]
        public async Task EveryFieldMustMatchAndAnUnrelatedSeatCannotExit()
        {
            using var t = await ApiTable.SeatFour();
            await t.PayAll();
            foreach (var review in new object[] { Review(1), Review(armor: 2_999_999), Review(ticket: 1),
                Review(pickups: 1), new {kind = "abandon"}, new {kind = "cancel"}, new { } })
                await Reject(await t.Play("zeus", Path, review));
            using var stranger = await t.Rig.Login("stranger");
            Assert.Equal(HttpStatusCode.Forbidden,
                (await stranger.PostAsJsonAsync($"/matches/{t.MatchId}/{Path}", Review())).StatusCode);
            Assert.Equal(4, Room(t).Match.Alive.Count);
            Assert.Equal(3_000_000, Room(t).Match.Economy.ArmorValue("zeus"));
        }

        [Fact]
        public async Task CarriedLootInvalidatesOldReviewAndDropsOnlyOnAcceptance()
        {
            using var t = await ApiTable.SeatFour();
            await t.PayAll();
            (await t.Drive("loot/l1/pickup", new { wallet = "zeus" })).EnsureSuccessStatusCode();
            await Reject(await t.Play("zeus", Path, Review()));
            var loot = Room(t).Match.Objectives.Loot.Single(x => x.Id == "l1");
            Assert.Equal(LootState.Carried, loot.State);
            (await t.Play("zeus", Path, Review(pickups: 1))).EnsureSuccessStatusCode();
            Assert.Equal(LootState.OnMap, loot.State);
            Assert.Equal(3_000_000, Room(t).Ledger.Balance(Accounts.Returned("zeus")));
        }

        [Fact]
        public async Task CombatEliminationBeforeConfirmationNeverForfeits()
        {
            using var t = await ApiTable.SeatFour();
            await t.ToCombat();
            (await t.Drive("eliminate", new {victim = "zeus", eliminator = "ra"})).EnsureSuccessStatusCode();
            await Reject(await t.Play("zeus", Path, Review()));
            Assert.False(Room(t).Match.HasAbandoned("zeus"));
            Assert.DoesNotContain(Room(t).Ledger.Events, e => e.Type == "forfeit");
        }

        [Fact]
        public async Task CancelCannotTurnIntoAbandonmentAfterPayment()
        {
            using var t = await ApiTable.SeatFour();
            await t.PayAll("zeus");
            var cancel = new {kind = "cancel"};
            await Reject(await t.Play("zeus", Path, cancel));
            await t.PayAll("ra", "inti", "pacha");
            await Reject(await t.Play("zeus", Path, cancel));
            Assert.Equal(4, Room(t).Match.Alive.Count);
            Assert.Equal("Preparation", await t.State());
        }

        [Fact]
        public async Task UnpaidCancellationPreservesExistingFullRefund()
        {
            using var t = await ApiTable.SeatFour();
            await t.PayAll("ra");
            await Reject(await t.Play("zeus", Path, Review()));
            (await t.Play("zeus", Path, new {kind = "cancel"})).EnsureSuccessStatusCode();
            Assert.Equal("Cancelled", await t.State());
            Assert.Equal(2_000_000, Room(t).Match.Result!.Payouts["ra"]);
        }
    }
}
