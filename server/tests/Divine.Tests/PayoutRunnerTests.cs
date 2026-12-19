using Divine.Api.Composition;
using Divine.Core;
using Divine.Persistence;

namespace Divine.Tests
{
    public class PayoutRunnerTests
    {
        private const string Wallet = "DDv6Sm8BLi36eU6qqjcHxHcXuUtrbZC1XLxzxcbSpp6f";

        private sealed class FakeChain : IChainPayouts
        {
            public string Address => "custody";
            public int Prepared, Submitted;
            public bool Accept = true;
            public TransferState State = TransferState.Unknown;
            public PreparedTransfer Prepare(string wallet, long amount) => new PreparedTransfer("sig" + ++Prepared, "raw");
            public bool Submit(PreparedTransfer transfer, out string error)
            {
                Submitted++;
                error = Accept ? "" : "insufficient funds";
                return Accept;
            }
            public TransferState Status(string signature) => State;
        }

        private static (PayoutRunner runner, ChainTransferLog log, FakeChain chain, Func<long> now, Action<long> advance) Rig()
        {
            long clock = 1000;
            var log = new ChainTransferLog(TestKit.Database());
            var chain = new FakeChain();
            return (new PayoutRunner(log, chain, () => clock), log, chain, () => clock, s => clock += s);
        }

        [Fact]
        public void AWinningIsSentOnceThenMarkedPaidWhenTheChainConfirmsIt()
        {
            var (runner, log, chain, _, _) = Rig();
            log.Owe("m1", Wallet, 5_000_000);
            log.Owe("m1", Wallet, 5_000_000); // the same match and wallet queue only one transfer
            runner.Run();
            runner.Run(); // still unconfirmed: it must not be sent again
            Assert.Equal(1, chain.Submitted);
            Assert.Equal("sending", Assert.Single(log.All()).Status);

            chain.State = TransferState.Confirmed;
            runner.Run();
            runner.Run();
            Assert.Equal("paid", Assert.Single(log.All()).Status);
            Assert.Equal(1, chain.Submitted);
        }

        [Fact]
        public void ARefusedTransferWaitsBeforeTryingAgainAndKeepsTheReason()
        {
            var (runner, log, chain, _, advance) = Rig();
            chain.Accept = false;
            log.Owe("m1", Wallet, 1);
            runner.Run();
            var row = Assert.Single(log.All());
            Assert.Equal("pending", row.Status);
            Assert.Equal("insufficient funds", row.Error);
            Assert.Equal(1, row.Attempts);

            runner.Run(); // too soon
            Assert.Equal(1, chain.Submitted);
            advance(60);
            chain.Accept = true;
            runner.Run();
            Assert.Equal(2, chain.Submitted);
            Assert.Equal("sending", Assert.Single(log.All()).Status);
        }

        [Fact]
        public void AfterACrashASentTransferIsSettledByItsSignatureWithoutPayingTwice()
        {
            var (runner, log, chain, now, _) = Rig();
            log.Owe("m1", Wallet, 1);
            log.MarkSending(Assert.Single(log.All()), "sig-before-crash", now()); // the server died right after this
            chain.State = TransferState.Confirmed;
            runner.Run();
            Assert.Equal("paid", Assert.Single(log.All()).Status);
            Assert.Equal(0, chain.Prepared);
        }

        [Fact]
        public void ATransferThatNeverLandedIsRetriedOnlyAfterItsBlockhashExpired()
        {
            var (runner, log, chain, _, advance) = Rig();
            log.Owe("m1", Wallet, 1);
            runner.Run();
            advance(PayoutRunner.ExpirySeconds - 1);
            runner.Run();
            Assert.Equal("sending", Assert.Single(log.All()).Status); // could still land

            advance(2);
            runner.Run(); // expired: back to pending with a pause
            Assert.Equal("pending", Assert.Single(log.All()).Status);
            advance(60);
            runner.Run();
            Assert.Equal(2, chain.Submitted);
        }

        [Fact]
        public void ARealWalletWinningIsQueuedAndASimulatedOneIsNot()
        {
            var db = TestKit.Database();
            var transfers = new ChainTransferLog(db);
            var simulated = new SqliteCustody(db);
            var custody = new ChainCustody(simulated, new ChainPaymentLog(db), transfers, new NoChain(), Divine.Solana.SolanaSignatureVerifier.IsAddress);
            custody.Pay("m1", Wallet, 7_000_000);
            custody.Pay("m1", "bot-1", 1_000_000);
            var row = Assert.Single(transfers.All());
            Assert.Equal((Wallet, 7_000_000L), (row.Wallet, row.Amount));
        }

        private sealed class NoChain : IChainPayments
        {
            public string Treasury => "t"; public string Mint => "m"; public string Cluster => "devnet";
            public ChainCheck Verify(string signature, string payer, long amount) => ChainCheck.NotFound;
            public long Balance(string wallet) => 0;
        }
    }
}
