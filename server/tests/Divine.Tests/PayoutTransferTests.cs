using System.Security.Cryptography;
using Divine.Core;
using Divine.Solana;

namespace Divine.Tests
{
    public class PayoutTransferTests
    {
        private const string Mint = "4zMMC9srt5Ri5X14GAgXhaHii3GnPAEERYPJgZJDncDU";

        private static string TempKeyPath() => Path.Combine(Path.GetTempPath(), "payout-" + Guid.NewGuid().ToString("N") + ".key.json");

        [Fact]
        public void TheKeyToolWritesAFileOnceAndTheKeyLoadsAndSigns()
        {
            string path = TempKeyPath();
            string address = PayoutKey.Create(path);
            try
            {
                Assert.True(SolanaSignatureVerifier.IsAddress(address));
                Assert.Throws<InvalidOperationException>(() => PayoutKey.Create(path)); // never overwrites
                var key = PayoutKey.Load(path);
                Assert.Equal(address, key.Address);
                string signature = Base58.Encode(key.Sign(System.Text.Encoding.UTF8.GetBytes("hello")));
                Assert.True(new SolanaSignatureVerifier().Verify(address, "hello", signature));
            }
            finally { File.Delete(path); }
        }

        [Fact]
        public void ATokenAccountAddressIsDeterministicAndNotOnTheCurve()
        {
            byte[] owner = RandomNumberGenerator.GetBytes(32), mint = Base58.Decode(Mint)!;
            byte[] a = TokenAddress.Associated(owner, mint), b = TokenAddress.Associated(owner, mint);
            Assert.Equal(a, b);
            Assert.Equal(32, a.Length);
            Assert.False(Org.BouncyCastle.Math.EC.Rfc8032.Ed25519.ValidatePublicKeyFull(a, 0));
            Assert.NotEqual(a, TokenAddress.Associated(RandomNumberGenerator.GetBytes(32), mint));
        }

        [Fact]
        public void TheDerivedTokenAccountMatchesARealDevnetAccount()
        {
            // Read from a Devnet transaction: this wallet's USDC account for this mint.
            string derived = Base58.Encode(TokenAddress.Associated(
                Base58.Decode("2KWoii3PXhudvtkwjv3G6BaRMWA8PyiV2sKr8dwgUgZU")!, Base58.Decode(Mint)!));
            Assert.Equal("6CpJ53jqZ8MsAWxZD41gyA8THba1cDnThUWt7CqcTYbm", derived);
        }

        [Fact]
        public void TheTransactionHasOneValidSignatureAndTheExpectedInstructions()
        {
            string path = TempKeyPath();
            PayoutKey.Create(path);
            try
            {
                var key = PayoutKey.Load(path);
                byte[] receiver = RandomNumberGenerator.GetBytes(32), hash = RandomNumberGenerator.GetBytes(32);
                var built = TransferTransaction.Build(key, receiver, Base58.Decode(Mint)!, 1_500_000, 6, hash);

                Assert.Equal(1, built.Wire[0]);                     // one signature
                Assert.Equal(built.Signature, built.Wire[1..65]);
                byte[] message = built.Wire[65..];
                Assert.Equal(new byte[] { 1, 0, 5 }, message[..3]);  // header
                Assert.Equal(8, message[3]);                         // account keys
                Assert.Equal(key.PublicKey, message[4..36]);         // the custody key pays and signs
                Assert.Equal(hash, message[(4 + 8 * 32)..(4 + 8 * 32 + 32)]);

                // The signature verifies against the message with the custody public key.
                var verifier = new Org.BouncyCastle.Crypto.Signers.Ed25519Signer();
                verifier.Init(false, new Org.BouncyCastle.Crypto.Parameters.Ed25519PublicKeyParameters(key.PublicKey, 0));
                verifier.BlockUpdate(message, 0, message.Length);
                Assert.True(verifier.VerifySignature(built.Signature));

                // The transfer instruction carries TransferChecked, the amount and the decimals.
                byte[] tail = message[^10..];
                Assert.Equal(new byte[] { 12 }, tail[..1]);
                Assert.Equal(1_500_000UL, BitConverter.ToUInt64(tail, 1));
                Assert.Equal(6, tail[9]);
            }
            finally { File.Delete(path); }
        }
    }
}
