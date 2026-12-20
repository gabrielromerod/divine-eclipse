using Divine.Api.Chain;
using Divine.Api.Composition;
using Divine.Persistence;
using Microsoft.Extensions.Configuration;

namespace Divine.Tests.Chain
{
    public sealed class ProofTests
    {
        [Fact]
        public async Task FundingPollsOnlyOncePerSecondWhenWaitingForThePlayer()
        {
            using var rig=new ProofRig(waiting:true);
            for(int n=0;n<5;n++)await rig.Step();
            Assert.Equal("complete",rig.Jobs.All("m1").Single(j=>j.Id=="open").State);
            Assert.Empty(rig.Store.Due(rig.Now));
            Assert.Single(rig.Store.Due(rig.Now+1));
            rig.Store.Quote("m1",0,"north",2_000_000);
            await rig.Step();
            var offer=rig.Jobs.All("m1").Single(j=>j.Id=="deposit:0");
            Assert.Equal("offered",offer.State);
            await rig.Step();
            Assert.Empty(rig.Store.Due(rig.Now));
            Assert.Single(rig.Store.Due(rig.Now+1));
            Assert.Equal(1,rig.Er.Sent);
            Assert.Equal(0,rig.Er.Paid);
        }

        [Fact]
        public async Task ShortOutageThenAutomaticPayment()
        {
            using var rig=new ProofRig();
            rig.Er.Unavailable=true;
            await rig.Step();
            Assert.Equal("delayed",rig.Status.Status);
            var delay = new ProofView(rig.Store, rig.Jobs, rig.Transfers).Describe("m1", "north", 350_001);
            var response = System.Text.Json.JsonSerializer.SerializeToElement(delay);
            Assert.Equal(350_001, response.GetProperty("pendingAmount").GetInt64());
            Assert.False(response.GetProperty("anchored").GetBoolean());
            Assert.True(rig.Status.RetryAt>rig.Now);
            Assert.Equal(0,rig.Er.Paid);
            rig.Er.Unavailable=false;await rig.Drain();
            Assert.Equal("confirmed",rig.Status.Status);
            Assert.Equal(1,rig.Er.Paid);
            Assert.Equal(5,rig.Er.Commits);
            Assert.All(rig.Transfers.All(),t=>Assert.Equal("paid",t.Status));
            var view=new ProofView(rig.Store,rig.Jobs,rig.Transfers);
            string json=System.Text.Json.JsonSerializer.Serialize(view.Describe("m1","north",0));
            Assert.Contains("cluster=custom",json);Assert.Contains("cluster=devnet",json);
        }

        [Fact]
        public async Task AtFifteenMinutesStopUntilOperatorReleases()
        {
            using var rig=new ProofRig();
            rig.Er.Unavailable=true;await rig.Step();
            rig.Now+=899;await rig.Step();
            Assert.Equal("delayed",rig.Status.Status);
            rig.Now++;await rig.Step();
            Assert.Equal("held",rig.Status.Status);
            Assert.Single(rig.Store.Alerts());
            rig.Er.Unavailable=false;await rig.Step();
            Assert.Equal(0,rig.Er.Paid);
            rig.Policy.Review("m1",false,rig.Now);
            await rig.Drain();
            Assert.Equal(1,rig.Er.Paid);
        }

        [Fact]
        public async Task MismatchHoldsAndReleaseDoesNotBypassReverification()
        {
            using var rig=new ProofRig();
            rig.Er.Corrupt=true;await rig.Drain();
            Assert.Equal("held",rig.Status.Status);
            Assert.Contains("ANCHOR_MISMATCH",rig.Status.Reason);
            rig.Policy.Review("m1",false,rig.Now);await rig.Drain();
            Assert.Equal("held",rig.Status.Status);Assert.Equal(0,rig.Er.Paid);
        }

        [Fact]
        public async Task DamagedDurableEventsHoldBeforeSending()
        {
            using var rig=new ProofRig();
            rig.Db.Execute("UPDATE ledger_events SET type='changed' WHERE seq=2");
            await rig.Drain();
            Assert.Equal("EVENT_MISMATCH_2",rig.Status.Reason);
            Assert.Equal(0,rig.Er.Sent);
        }

        [Fact]
        public async Task LostResponseReconcilesTheFirstSignature()
        {
            using var rig=new ProofRig();
            rig.Er.DropAfterLanding=true;await rig.Drain();
            Assert.Equal(1,rig.Er.Paid);
            Assert.Equal("confirmed",rig.Status.Status);
            Assert.Equal(1L,rig.Db.Scalar("SELECT count(*) FROM chain_attempts WHERE op_id='settle'"));
            Assert.Single(rig.Transfers.All().Select(t=>t.Signature).Distinct());
        }

        [Fact]
        public async Task SimulationAttestsWithoutPayout()
        {
            using var rig=new ProofRig("simulated");
            await rig.Drain();
            Assert.Equal("confirmed",rig.Status.Status);Assert.Equal(0,rig.Er.Paid);
            Assert.Empty(rig.Transfers.All());Assert.NotNull(rig.Er.Withdrawn);
        }

        [Fact]
        public async Task OperatorCancellationReturnsEntriesWithoutReserve()
        {
            using var rig=new ProofRig();
            rig.Er.Unavailable=true;await rig.Step();rig.Now+=901;await rig.Step();
            rig.Er.Unavailable=false;rig.Policy.Review("m1",true,rig.Now);
            await rig.Drain();
            Assert.Equal("confirmed",rig.Status.Status);
            Assert.Equal(new long[]{2_000_000,2_000_000,2_000_000,2_000_000},rig.Er.Net);
        }

        [Fact]
        public async Task ExternalSignatureSurvivesCancellation()
        {
            using var rig=new ProofRig(late:true);
            rig.Store.Quote("m1",3,"west",2_000_000);
            var q=new RollupJob("deposit",rig.Status.Key,"solana",rig.Seat.Roster){Seat=3,Amount=2_000_000};
            var job=rig.Jobs.Plan("m1","deposit:3","deposit",System.Text.Json.JsonSerializer.Serialize(q),rig.Now);
            rig.Jobs.Update(job,job with {State="offered"});
            await rig.Drain();
            Assert.Equal("confirmed",rig.Status.Status);
            Assert.Equal(8_000_000,rig.Er.Net!.Sum());
            Assert.Equal(4,rig.Transfers.All().Count);
        }

        [Fact]
        public void RealTokenConfigurationCannotUseLocalLedger()
        {
            var c=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{
                {"Wallet","solana"},{"Ledger","local"}}).Build();
            Assert.Equal("VERIFIED_LEDGER_REQUIRED",Assert.Throws<InvalidOperationException>(()=>ChainSetup.Build(c)).Message);
        }
    }
}
