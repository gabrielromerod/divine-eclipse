using System.Net.Http.Json;
using Xunit;
namespace Divine.Tests.Api
{
    public sealed class OnlineLobbyTests
    {
        [Theory]
        [InlineData("simulated")]
        [InlineData("solana")]
        public async Task RejectInvalidAutomaticSplitBeforeCreatingASeat(string mode)
        {
            using var rig = new ApiRig("solana");
            using var player = mode=="solana" ? await new TestWallet().Login(rig) : await rig.Login("guest-tiers");
            var invalid = await player.PostAsJsonAsync("/queue", new {mode, stake=1_000_000});
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, invalid.StatusCode);
            Assert.Equal("BAD_LOADOUT", (await ApiRig.Json(invalid)).GetProperty("code").GetString());
            var valid = await player.PostAsJsonAsync("/queue", new {mode, stake=1_000_000, pieces=new[] {0,1_000_000,0}});
            valid.EnsureSuccessStatusCode();
            (await player.DeleteAsync("/queue")).EnsureSuccessStatusCode();
            (await player.PostAsJsonAsync("/queue", new {mode, stake=3_000_000})).EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task QueuePreservesChosenSlotsAndRejectsAnInconsistentQuote()
        {
            using var rig=new ApiRig();
            var p=await rig.Login("waiting");
            var pieces=new long[]{1_000_000,0,3_000_000};
            var bad=await p.PostAsJsonAsync("/queue",new {stake=0,pieces});
            Assert.Equal("BAD_LOADOUT",(await ApiRig.Json(bad)).GetProperty("code").GetString());
            var first=await p.PostAsJsonAsync("/queue",new {stake=4_000_000,pieces,difficulty="hard"});
            Assert.True(first.IsSuccessStatusCode);
            string? match=null;
            for(int i=0;i<3;i++){
                var c=await rig.Login("guest"+i);
                var r=await ApiRig.Json(await c.PostAsJsonAsync("/queue",new {stake=0}));
                if(i==2)match=r.GetProperty("matchId").GetString();
            }
            var room=await ApiRig.Json(await p.GetAsync($"/matches/{match}"));
            Assert.Equal("hard",room.GetProperty("difficulty").GetString());
            Assert.False(room.GetProperty("players")[0].GetProperty("abandoned").GetBoolean());
            var gear=await ApiRig.Json(await p.GetAsync($"/matches/{match}/armor"));
            Assert.Equal(pieces,gear.GetProperty("pieces").EnumerateArray().Select(x=>x.GetProperty("value").GetInt64()));
            var quote=await ApiRig.Json(await p.PostAsync($"/matches/{match}/payment-intent",null));
            Assert.Equal(6_000_000,quote.GetProperty("amount").GetInt64());
        }

        [Fact]
        public async Task ALocalRoomDoesNotClaimACommittedJournal()
        {
            using var rig=new ApiRig();
            var p=await rig.Login("local");
            var r=await ApiRig.Json(await p.PostAsJsonAsync("/queue",new {stake=0,fillBots=true,mode="simulated"}));
            var match=r.GetProperty("matchId").GetString();
            var proof=await ApiRig.Json(await p.GetAsync($"/matches/{match}/proof"));
            Assert.False(proof.GetProperty("anchored").GetBoolean());
            Assert.Equal("local",proof.GetProperty("status").GetString());
            Assert.Equal("",proof.GetProperty("ledgerUrl").GetString());
            Assert.Equal("",proof.GetProperty("payoutUrl").GetString());
        }
    }
}
