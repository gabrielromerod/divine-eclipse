using System.Net;
using System.Net.Http.Json;
using Divine.Api.Composition;
using Divine.Core;
using Divine.Persistence;
using Divine.Tests.Api;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Divine.Tests.Chain
{
    public sealed class TreasuryTests
    {
        private sealed class WallTime : TimeProvider
        {
            public long Seconds;
            public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeSeconds(Seconds);
        }

        [Fact]
        public async Task FourHumanSeatsRequireTheSameTreasuryCoverageAsFundedBots()
        {
            using var rig=new ApiRig("solana");
            var players=new List<HttpClient>();
            for(int i=0;i<4;i++)
            {
                var c=await new TestWallet().Login(rig);
                (await c.PostAsJsonAsync("/queue",new { stake=0,mode="solana" })).EnsureSuccessStatusCode();
                players.Add(c);
            }
            var funds=rig.Services.GetRequiredService<BotFunds>();
            var proofs=rig.Services.GetRequiredService<ProofStore>();
            var id=rig.Services.GetRequiredService<MatchDirector>().Matches.Single().Id;
            Task<HttpResponseMessage> Quote()=>players[0].PostAsJsonAsync("/matches/"+id+"/payment-intent",new {});
            async Task CheckPaused()
            {
                var reply=await Quote();
                Assert.Equal(HttpStatusCode.Conflict,reply.StatusCode);
                Assert.Equal("TREASURY_RESERVE",(await ApiRig.Json(reply)).GetProperty("code").GetString());
                Assert.Empty(proofs.Quotes(id));
            }
            await CheckPaused();
            funds.Refresh(BotFunds.NextTickets-1,2*BotFunds.RoomFees,new Dictionary<string,long>());
            await CheckPaused();
            funds.Refresh(BotFunds.NextTickets,2*BotFunds.RoomFees-1,new Dictionary<string,long>());
            await CheckPaused();
            funds.Refresh(BotFunds.NextTickets,2*BotFunds.RoomFees,new Dictionary<string,long>());
            (await Quote()).EnsureSuccessStatusCode();
            Assert.Equal(Usdc.Ticket,Assert.Single(proofs.Quotes(id)).Amount);
        }

        [Fact]
        public void HeldEntriesAreNotFreeReservesAndObservationsExpire()
        {
            using var db=TestKit.Database();
            var store=new ProofStore(db);
            var time=new WallTime();
            var funds=new BotFunds(store,time);
            var balances=new Dictionary<string,long>{{"bot",Usdc.Ticket},{"short",Usdc.Ticket-1}};
            store.Track("m1","solana");
            store.Save(store.Get("m1")! with {Status="held"});
            Assert.True(new ChainPaymentLog(db).Record("receipt","m1","rival",Usdc.Ticket));
            funds.Refresh(BotFunds.NextTickets,3*BotFunds.RoomFees,balances);
            Assert.Empty(funds.Candidates(1));
            Assert.Equal(BotFunds.NextTickets-Usdc.Ticket,funds.Reserve);
            funds.Refresh(BotFunds.NextTickets+Usdc.Ticket,3*BotFunds.RoomFees-1,balances);
            Assert.Empty(funds.Candidates(1));
            funds.Refresh(BotFunds.NextTickets+Usdc.Ticket,3*BotFunds.RoomFees,balances);
            Assert.Equal("bot",Assert.Single(funds.Candidates(2)));
            store.Track("m2","solana");
            Assert.True(funds.CanStart("m2"));
            store.Track("m3","solana");
            Assert.False(funds.CanStart("m3"));
            time.Seconds=30;
            Assert.False(funds.CanStart("m2"));
            Assert.Equal(0,funds.Balance("bot"));
            store.Save(store.Get("m1")! with {Status="confirmed"});
            funds.Refresh(BotFunds.NextTickets,3*BotFunds.RoomFees,balances);
            Assert.True(funds.CanStart("m3"));
            funds.Invalidate();
            Assert.False(funds.CanStart("m2"));
            Assert.Empty(funds.Candidates(1));
        }
    }
}
