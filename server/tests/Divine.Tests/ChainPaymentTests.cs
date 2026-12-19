using System.Text.Json;
using Divine.Core;
using Divine.Solana;
using Xunit;

namespace Divine.Tests
{
    public class ChainPaymentTests
    {
        private const string Mint = "4zMMC9srt5Ri5X14GAgXhaHii3GnPAEERYPJgZJDncDU";
        private const string Treasury = "Treasury1111111111111111111111111111111111";
        private const string Payer = "Payer11111111111111111111111111111111111111";

        private sealed class CannedRpc : ISolanaRpc
        {
            public string? Transaction;
            public string? Accounts;
            public string? LastError => null;
            public JsonElement? Call(string method, params object[] args)
            {
                string? text = method == "getTransaction" ? Transaction : Accounts;
                return text == null ? null : JsonDocument.Parse(text).RootElement.Clone();
            }
        }

        private static string Row(string owner, long amount) =>
            "{\"owner\":\"" + owner + "\",\"mint\":\"" + Mint + "\",\"uiTokenAmount\":{\"amount\":\"" + amount + "\"}}";

        private static string Tx(long payerBefore, long payerAfter, long treasuryBefore, long treasuryAfter, string err = "null") =>
            "{\"meta\":{\"err\":" + err + ",\"preTokenBalances\":[" + Row(Payer, payerBefore) + "," + Row(Treasury, treasuryBefore) +
            "],\"postTokenBalances\":[" + Row(Payer, payerAfter) + "," + Row(Treasury, treasuryAfter) + "]}}";

        private static SolanaChainPayments With(CannedRpc rpc) => new SolanaChainPayments(rpc, Treasury, Mint, "devnet");

        [Fact]
        public void ATransferOfExactlyTheTicketFromThePayerToTheTreasuryIsConfirmed()
        {
            var chain = With(new CannedRpc { Transaction = Tx(5_000_000, 3_000_000, 0, 2_000_000) });
            Assert.Equal(ChainCheck.Confirmed, chain.Verify("sig", Payer, 2_000_000));
        }

        [Fact]
        public void WrongAmountsOtherPayersFailedTransactionsAndUnknownSignaturesAreNotConfirmed()
        {
            var good = new CannedRpc { Transaction = Tx(5_000_000, 3_000_000, 0, 2_000_000) };
            Assert.Equal(ChainCheck.Mismatch, With(good).Verify("sig", Payer, 2_500_000));
            Assert.Equal(ChainCheck.Mismatch, With(good).Verify("sig", "SomeoneElse1111111111111111111111111111111", 2_000_000));
            Assert.Equal(ChainCheck.Mismatch, With(new CannedRpc { Transaction = Tx(5_000_000, 3_000_000, 0, 2_000_000, "{\"InstructionError\":[0,\"x\"]}") })
                .Verify("sig", Payer, 2_000_000));
            Assert.Equal(ChainCheck.Mismatch, With(new CannedRpc { Transaction = Tx(5_000_000, 5_000_000, 0, 0) }).Verify("sig", Payer, 2_000_000));
            Assert.Equal(ChainCheck.NotFound, With(new CannedRpc()).Verify("sig", Payer, 2_000_000));
            Assert.Equal(ChainCheck.NotFound, With(good).Verify("", Payer, 2_000_000));
        }

        [Fact]
        public void TheBalanceAddsUpEveryTokenAccountOfTheWallet()
        {
            string account(string n) => "{\"account\":{\"data\":{\"parsed\":{\"info\":{\"tokenAmount\":{\"amount\":\"" + n + "\"}}}}}}";
            var chain = With(new CannedRpc { Accounts = "{\"value\":[" + account("1500000") + "," + account("250000") + "]}" });
            Assert.Equal(1_750_000, chain.Balance(Payer));
            Assert.Equal(0, With(new CannedRpc()).Balance(Payer));
        }
    }
}
