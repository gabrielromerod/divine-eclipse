using Divine.Api.Chain;
using Divine.Persistence;
using System.Text.Json;

namespace Divine.Tests.Chain
{
    public sealed class ReconciliationTests
    {
        private static async Task<ChainJob> At(ProofRig rig,string id,string state="signed")
        {
            for(int n=0;n<160&&!rig.Status.Terminal;n++){
                var job=rig.Jobs.All("m1").SingleOrDefault(j=>j.Id==id);
                if(job?.State==state)return job;
                await rig.Step();
            }
            throw new Exception("Missing "+id+" "+state+" "+rig.Status.Reason);
        }

        private static async Task Held(ProofRig rig)
        {
            await rig.Drain();
            Assert.Equal("held",rig.Status.Status);
            Assert.Single(rig.Store.Alerts());
            Assert.Equal(0,rig.Er.Paid);
        }

        [Theory]
        [InlineData("UPDATE chain_checkpoints SET elapsed=10 WHERE number=1")]
        [InlineData("DELETE FROM chain_checkpoints WHERE number=2")]
        [InlineData("DELETE FROM chain_checkpoints WHERE number=4")]
        [InlineData("UPDATE chain_checkpoints SET events=events+1 WHERE number=1")]
        [InlineData("UPDATE chain_jobs SET base_signature='' WHERE op_id='checkpoint:2'")]
        [InlineData("DELETE FROM chain_jobs WHERE op_id='checkpoint:1'")]
        [InlineData("UPDATE chain_jobs SET base_signature='unrelated' WHERE op_id='return'")]
        [InlineData("UPDATE chain_transfers SET transfer_id='other:'||wallet")]
        [InlineData("UPDATE chain_transfers SET status='paid',signature='earlier'")]
        [InlineData("UPDATE chain_transfers SET status='sending',signature='different'")]
        [InlineData("UPDATE chain_jobs SET signature='changed' WHERE op_id='settle'")]
        public async Task ChangedProofHoldsBeforeBroadcast(string edit)
        {
            using var rig=new ProofRig();
            await At(rig,"settle");
            Assert.True(rig.Db.Execute(edit)>0);
            await Held(rig);
        }

        [Theory]
        [InlineData("write:0")]
        [InlineData("checkpoint:1")]
        [InlineData("return")]
        [InlineData("settle")]
        public async Task QueuedInstructionsMustMatchTheCurrentBook(string id)
        {
            using var rig=new ProofRig();
            var job=await At(rig,id);
            int sent=rig.Er.Sent;
            var old=JobPump.Decode(job);
            var invalid=old.Op=="settle"?old with {Reserve=old.Reserve+1}:old with {Sequence=old.Sequence+1};
            rig.Jobs.Update(job,job with {Body=JsonSerializer.Serialize(invalid)});
            await Held(rig);
            Assert.Equal(sent,rig.Er.Sent);
        }

        [Fact]
        public async Task WrongReturnedIndexCannotReleaseTokens()
        {
            using var rig=new ProofRig();
            await At(rig,"return","complete");
            rig.Er.ReturnedOffset=1;
            await Held(rig);
        }

        [Fact]
        public async Task StalledSubmittedProofReachesLimitEvenAfterRestart()
        {
            using var rig=new ProofRig();
            await At(rig,"settle");
            rig.Now+=900;
            await rig.Step();
            Assert.Equal("held",rig.Status.Status);
            Assert.Equal(0,rig.Er.Paid);
            rig.Policy.Review("m1",false,rig.Now);
            await rig.Drain();
            Assert.Equal("confirmed",rig.Status.Status);
            Assert.Equal(1,rig.Er.Paid);
        }

        [Theory]
        [InlineData("checkpoint:2")]
        [InlineData("return")]
        [InlineData("settle")]
        public async Task LandedWithoutStatusUsesChainEvidenceAndNeverResends(string id)
        {
            using var rig=new ProofRig();
            var job=await At(rig,id,"submitted");
            rig.Er.Lost=job.Signature;
            await rig.Drain();
            Assert.Equal("confirmed",rig.Status.Status);
            Assert.Equal(1,rig.Er.Paid);
            Assert.Equal(1,rig.Er.Attempts[job.Signature]);
            Assert.Contains(job.Signature,rig.Er.Readbacks);
        }

        [Fact]
        public async Task ClosedOnChainWithoutVerifiedTransactionCannotBeCreditedOrRepaid()
        {
            using var rig=new ProofRig();
            var job=await At(rig,"settle","submitted");
            rig.Er.Lost=job.Signature;rig.Er.NoEvidence=true;
            await rig.Step();rig.Now+=901;await rig.Step();
            Assert.Equal("held",rig.Status.Status);
            Assert.All(rig.Transfers.All(),t=>Assert.Equal("pending",t.Status));
            Assert.Equal(1,rig.Er.Attempts[job.Signature]);
            rig.Er.NoEvidence=false;rig.Policy.Review("m1",false,rig.Now);
            await rig.Drain();
            Assert.Equal(1,rig.Er.Paid);
            Assert.All(rig.Transfers.All(),t=>Assert.Equal(job.Signature,t.Signature));
        }
    }
}
