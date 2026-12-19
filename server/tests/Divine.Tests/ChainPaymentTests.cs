using System.Text.Json;
using Divine.Core;
using Divine.Solana;
using Xunit;

namespace Divine.Tests
{
    public class ChainPaymentTests
    {
        private const string Treasury = "Treasury1111111111111111111111111111111111";
        private const string Payer = "Payer11111111111111111111111111111111111111";
        private const long Fee = 5_000;

        private sealed class CannedRpc : ISolanaRpc
        {
            public string? Transaction;
            public string? Balance;
            public string? LastError => null;
            public JsonElement? Call(string method, params object[] args)
            {
                string? text = method == "getTransaction" ? Transaction : Balance;
                return text == null ? null : JsonDocument.Parse(text).RootElement.Clone();
            }
        }

        /// <summary>A parsed transaction: payer, treasury and a program account, with their lamports before and after.</summary>
        private static string Tx(long payerBefore, long payerAfter, long treasuryBefore, long treasuryAfter, string err = "null", long fee = Fee) =>
            "{\"transaction\":{\"message\":{\"accountKeys\":[{\"pubkey\":\"" + Payer + "\"},{\"pubkey\":\"" + Treasury + "\"},{\"pubkey\":\"11111111111111111111111111111111\"}]}}," +
            "\"meta\":{\"err\":" + err + ",\"fee\":" + fee + ",\"preBalances\":[" + payerBefore + "," + treasuryBefore + ",1]," +
            "\"postBalances\":[" + payerAfter + "," + treasuryAfter + ",1]}}";

        private static SolanaChainPayments With(CannedRpc rpc) => new SolanaChainPayments(rpc, Treasury, "devnet");

        [Fact]
        public void ATransferOfExactlyTheTicketFromThePayerToTheTreasuryIsConfirmedWithOrWithoutTheFee()
        {
            // The payer is the fee payer, so its balance falls by the ticket plus the network fee.
            var withFee = With(new CannedRpc { Transaction = Tx(50_000_000, 50_000_000 - 2_000_000 - Fee, 0, 2_000_000) });
            Assert.Equal(ChainCheck.Confirmed, withFee.Verify("sig", Payer, 2_000_000));
            var feePaidByAnother = With(new CannedRpc { Transaction = Tx(50_000_000, 48_000_000, 0, 2_000_000) });
            Assert.Equal(ChainCheck.Confirmed, feePaidByAnother.Verify("sig", Payer, 2_000_000));
        }

        [Fact]
        public void WrongAmountsOtherPayersFailedTransactionsAndUnknownSignaturesAreNotConfirmed()
        {
            var good = new CannedRpc { Transaction = Tx(50_000_000, 48_000_000, 0, 2_000_000) };
            Assert.Equal(ChainCheck.Mismatch, With(good).Verify("sig", Payer, 2_500_000));
            Assert.Equal(ChainCheck.Mismatch, With(good).Verify("sig", "SomeoneElse1111111111111111111111111111111", 2_000_000));
            Assert.Equal(ChainCheck.Mismatch, With(new CannedRpc { Transaction = Tx(50_000_000, 48_000_000, 0, 2_000_000, "{\"InstructionError\":[0,\"x\"]}") })
                .Verify("sig", Payer, 2_000_000));
            Assert.Equal(ChainCheck.Mismatch, With(new CannedRpc { Transaction = Tx(50_000_000, 50_000_000, 0, 0) }).Verify("sig", Payer, 2_000_000));
            // The treasury got less than the ticket, even though the payer lost more.
            Assert.Equal(ChainCheck.Mismatch, With(new CannedRpc { Transaction = Tx(50_000_000, 40_000_000, 0, 1_000_000) }).Verify("sig", Payer, 2_000_000));
            Assert.Equal(ChainCheck.NotFound, With(new CannedRpc()).Verify("sig", Payer, 2_000_000));
            Assert.Equal(ChainCheck.NotFound, With(good).Verify("", Payer, 2_000_000));
        }

        [Fact]
        public void TheBalanceIsTheWalletsLamports()
        {
            Assert.Equal(1_750_000_000, With(new CannedRpc { Balance = "{\"value\":1750000000}" }).Balance(Payer));
            Assert.Equal(0, With(new CannedRpc()).Balance(Payer));
        }
    }
}
