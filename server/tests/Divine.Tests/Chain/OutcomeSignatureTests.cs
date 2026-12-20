using System.Text.Json;
using Divine.Api.Http;

namespace Divine.Tests.Chain
{
    public sealed class OutcomeSignatureTests
    {
        private static JsonElement Signatures(ProofRig rig) =>
            JsonSerializer.SerializeToElement(MatchViews.Outcome(rig.Rooms.Get("m1"), rig.Transfers))
                .GetProperty("transactions");

        [Fact]
        public void PendingAndSendingTransfersHaveNoPublicPayout()
        {
            using var rig = new ProofRig();
            Assert.Empty(Signatures(rig).EnumerateObject());
            var transfer = rig.Transfers.Room("m1").First();
            rig.Transfers.MarkSending(transfer, "in-flight", rig.Now);
            Assert.Empty(Signatures(rig).EnumerateObject());
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task DepositsAndLateRefundsUseOnlyThisRoomsPaidSignatures(bool cancelled)
        {
            using var rig = new ProofRig(late: cancelled);
            // The default fake has four paid seats. In cancellation the fourth never deposited.
            if (cancelled) rig.Er.Received[3] = 0;
            rig.Transfers.Owe("other", "north", 2_000_000);
            rig.Transfers.ConfirmRoom("other", "foreign", rig.Now);
            Assert.Empty(Signatures(rig).EnumerateObject());
            await rig.Drain();
            Assert.Equal("confirmed", rig.Status.Status);
            var rows = Signatures(rig);
            var paid = rig.Transfers.Room("m1");
            Assert.NotEmpty(paid);
            Assert.Equal(paid.Count, rows.EnumerateObject().Count());
            foreach (var t in paid)
            {
                Assert.NotEqual("foreign", t.Signature);
                Assert.Equal(t.Signature, rows.GetProperty(t.Wallet).GetString());
            }
        }
    }
}
