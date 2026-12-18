using Divine.Api.Chain;
using System.Text.Json;

namespace Divine.Tests.Chain
{
    // The real attest_simulation instruction always closes with four zero amounts and zero reserve.
    public sealed class AttestationTests
    {
        [Theory]
        [InlineData("deposit")]
        [InlineData("payout")]
        [InlineData("reserve")]
        [InlineData("truncated")]
        [InlineData("open")]
        public async Task SimulatedRoomCannotAttestTokenMovement(string change)
        {
            using var rig = new ProofRig("simulated");
            rig.Er.Project = receipt =>
            {
                if (change=="open") return receipt with { Reserve=1 };
                if (!receipt.Closed) return receipt;
                return change switch
                {
                    "deposit" => receipt with { Received=[1,0,0,0] },
                    "payout" => receipt with { Amounts=[0,0,1,0] },
                    "reserve" => receipt with { Reserve=1 },
                    _ => receipt with { Amounts=[0,0,0] }
                };
            };
            await rig.Drain();
            Assert.Equal("held",rig.Status.Status);
            Assert.Equal(0,rig.Er.Paid);
            Assert.Empty(rig.Transfers.All());
            if (change=="open") Assert.Null(rig.Er.Withdrawn);
            var proof = JsonSerializer.SerializeToElement(
                new ProofView(rig.Store,rig.Jobs,rig.Transfers).Describe("m1","north",0));
            Assert.False(proof.GetProperty("anchored").GetBoolean());
            Assert.Equal("",proof.GetProperty("ledgerUrl").GetString());
            Assert.Equal(0,proof.GetProperty("pendingAmount").GetInt64());
            rig.Er.Project = null;
            rig.Policy.Review("m1",false,rig.Now);
            await rig.Drain();
            Assert.Equal("confirmed",rig.Status.Status);
            Assert.Equal(0,rig.Er.Paid);
            Assert.Empty(rig.Transfers.All());
        }
    }
}
