using Divine.Persistence;
using Divine.Solana;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace Divine.Tests.Chain
{
    public sealed class WireTests
    {
        [Theory]
        [InlineData("solana","4f442c9fa68b74e2f13ce3882a7085f775d149ed06f2cddb7fa445657dc3cbd5")]
        [InlineData("simulated","55cbe98787e3651de3f2c814d470c781aab013f3299b8c165e46097a28c007e6")]
        public void MatchTheRustSbfAndJsVectors(string mode,string expected)
        {
            static string Digest(string s)=>Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
            var row=new EventProof("m:ticket:1",Digest("join"));
            Assert.Equal(expected,EventProof.Roots(Digest("local-test-"+mode),mode,[row])[^1]);
        }

        [Fact]
        public void OnlyTheBoundPlayerMayFillSignatureSlotZero()
        {
            var key=new Ed25519PrivateKeyParameters(new Org.BouncyCastle.Security.SecureRandom());
            var pub=key.GeneratePublicKey().GetEncoded();
            var wallet=Base58.Encode(pub);
            byte[] bytes=new byte[457];
            bytes[0]=bytes[129]=2;
            pub.CopyTo(bytes,133);
            string quote=Convert.ToBase64String(bytes);
            var signer=new Ed25519Signer();signer.Init(true,key);
            signer.BlockUpdate(bytes,129,bytes.Length-129);
            var signature=signer.GenerateSignature();
            signature.CopyTo(bytes,1);
            string result=Convert.ToBase64String(bytes);
            Assert.Equal((Base58.Encode(signature),result),TicketWire.Complete(quote,wallet,result,null));
            Assert.Equal(result,TicketWire.Complete(quote,wallet,null,Base58.Encode(signature)).Wire);
            foreach(int offset in new[]{1,65,129,133,bytes.Length-1}){
                bytes[offset]^=1;
                Assert.Throws<InvalidOperationException>(()=>TicketWire.Complete(quote,wallet,Convert.ToBase64String(bytes),null));
                bytes[offset]^=1;
            }
        }

        [Fact]
        public void ConflictingDetachedAndEmbeddedSignaturesAreRejected()
        {
            var key = new Api.TestWallet();
            var bytes = new byte[457];
            bytes[0] = bytes[129] = 2;
            Base58.Decode(key.Address)!.CopyTo(bytes,133);
            string quote = Convert.ToBase64String(bytes);
            string valid = key.SignBytes(bytes[129..]);
            Base58.Decode(valid)!.CopyTo(bytes,1);
            var signed = Convert.ToBase64String(bytes);
            Assert.Equal(valid, TicketWire.Complete(quote,key.Address,signed,valid).Signature);
            string conflicting = new Api.TestWallet().SignBytes(bytes[129..]);
            Assert.Throws<InvalidOperationException>(()=>TicketWire.Complete(quote,key.Address,signed,conflicting));
        }

        [Fact]
        public void AReceiptMustMatchTheExactMatchPlayerAndAmount()
        {
            using var db=TestKit.Database();
            var log=new ChainPaymentLog(db);
            Assert.True(log.Record("a","m1","p",3_000_000));
            Assert.True(log.Record("a","m1","p",3_000_000));
            Assert.False(log.Has("m1","p",2_000_000));
            Assert.False(log.Record("a","m1","p",2_000_000));
            Assert.False(log.Record("b","m1","p",3_000_000));
            Assert.False(log.Record("a","m2","p",3_000_000));
        }
    }
}
