using System.Text.Json;

namespace Divine.Tests.Chain
{
    public sealed class ReceiptConflictTests
    {
        [Fact]
        public async Task ReviewCannotClearAPersistentPaymentMismatch()
        {
            using var rig=new ProofRig();
            rig.Er.Project=_=>throw new InvalidOperationException("PAYMENT_MISMATCH");
            await rig.Drain();
            Assert.Equal("held",rig.Status.Status);
            Assert.Equal("PAYMENT_MISMATCH",rig.Status.Reason);
            int sent=rig.Er.Sent;
            rig.Policy.Review("m1",false,rig.Now);
            await rig.Step();
            Assert.Equal("held",rig.Status.Status);
            Assert.Equal(sent,rig.Er.Sent);
            Assert.Equal(0,rig.Er.Paid);
            Assert.Equal(3,rig.Store.Alerts().Length);
            rig.Er.Project=null;
            rig.Policy.Review("m1",false,rig.Now);
            await rig.Drain();
            Assert.Equal("confirmed",rig.Status.Status);
            Assert.Equal(1,rig.Er.Paid);
        }

        [Theory]
        [InlineData("m1","deposit:0")]
        [InlineData("m2","open")]
        public async Task WorkerHoldsIfAnotherOperationAlreadyUsesAPreparedSignature(string other,string op)
        {
            using var rig=new ProofRig();
            // The first RPC only resolves the program accounts. MemoryRollup will next offer sig-1.
            await rig.Step();
            Assert.Equal("table",rig.Status.Room);
            rig.Db.Execute("INSERT INTO chain_attempts VALUES('sig-1',$room,$op,200,'complete',900,900)",
                ("$room",other),("$op",op));
            await rig.Step();
            Assert.Equal("held",rig.Status.Status);
            Assert.Equal("SIGNATURE_REUSED",rig.Status.Reason);
            Assert.Equal("SIGNATURE_REUSED",JsonSerializer.SerializeToElement(Assert.Single(rig.Store.Alerts()))
                .GetProperty("detail").GetString());
            Assert.Equal(0,rig.Er.Sent);
            Assert.Equal("planned",Assert.Single(rig.Jobs.All("m1")).State);
            rig.Now+=900;
            await rig.Step();
            Assert.Equal(0,rig.Er.Sent);
            Assert.Single(rig.Store.Alerts());
            Assert.Equal(other,rig.Db.Scalar("SELECT match_id FROM chain_attempts WHERE signature='sig-1'"));
            Assert.Equal(op,rig.Db.Scalar("SELECT op_id FROM chain_attempts WHERE signature='sig-1'"));
            rig.Policy.Review("m1",false,rig.Now);
            await rig.Drain();
            Assert.Equal("confirmed",rig.Status.Status);
            Assert.Equal(1,rig.Er.Paid);
        }
    }
}
