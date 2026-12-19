using System.Security.Cryptography;
using Divine.Core;
using Divine.Solana;

namespace Divine.Tests
{
    public class PayoutTransferTests
    {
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
        public void TheTransactionHasOneValidSignatureAndTheExpectedInstructions()
        {
            string path = TempKeyPath();
            PayoutKey.Create(path);
            try
            {
                var key = PayoutKey.Load(path);
                byte[] receiver = RandomNumberGenerator.GetBytes(32), hash = RandomNumberGenerator.GetBytes(32);
                var built = TransferTransaction.Build(key, receiver, 1_500_000, hash);

                Assert.Equal(1, built.Wire[0]);                     // one signature
                Assert.Equal(built.Signature, built.Wire[1..65]);
                byte[] message = built.Wire[65..];
                Assert.Equal(new byte[] { 1, 0, 1 }, message[..3]);  // header
                Assert.Equal(3, message[3]);                         // account keys: custody, receiver, System Program
                Assert.Equal(key.PublicKey, message[4..36]);         // the custody key pays and signs
                Assert.Equal(receiver, message[36..68]);
                Assert.Equal(Base58.Decode(TransferTransaction.SystemProgram), message[68..100]);
                Assert.Equal(hash, message[100..132]);

                // The signature verifies against the message with the custody public key.
                var verifier = new Org.BouncyCastle.Crypto.Signers.Ed25519Signer();
                verifier.Init(false, new Org.BouncyCastle.Crypto.Parameters.Ed25519PublicKeyParameters(key.PublicKey, 0));
                verifier.BlockUpdate(message, 0, message.Length);
                Assert.True(verifier.VerifySignature(built.Signature));

                // The one instruction is a System Program Transfer: index 2, then the amount in lamports.
                byte[] tail = message[^12..];
                Assert.Equal(2U, BitConverter.ToUInt32(tail, 0));
                Assert.Equal(1_500_000UL, BitConverter.ToUInt64(tail, 4));
            }
            finally { File.Delete(path); }
        }
    }
}
