using System.Text;
using Divine.Solana;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Security;
using Xunit;

namespace Divine.Tests
{
    public class SolanaVerifierTests
    {
        private static (string wallet, Ed25519PrivateKeyParameters secret) NewWallet()
        {
            var secret = new Ed25519PrivateKeyParameters(new SecureRandom());
            return (Base58.Encode(secret.GeneratePublicKey().GetEncoded()), secret);
        }

        private static string Sign(Ed25519PrivateKeyParameters secret, string message)
        {
            var signer = new Ed25519Signer();
            signer.Init(true, secret);
            byte[] text = Encoding.UTF8.GetBytes(message);
            signer.BlockUpdate(text, 0, text.Length);
            return Base58.Encode(signer.GenerateSignature());
        }

        [Fact]
        public void Base58RoundTripsIncludingLeadingZeros()
        {
            byte[] data = { 0, 0, 1, 2, 3, 250, 255 };
            Assert.Equal(data, Base58.Decode(Base58.Encode(data)));
            Assert.Equal("11111111111111111111111111111111", Base58.Encode(new byte[32]));
            Assert.Null(Base58.Decode("0OIl"));
        }

        [Fact]
        public void AValidSignatureIsAcceptedAndAnAlteredOneIsNot()
        {
            var (wallet, secret) = NewWallet();
            var verifier = new SolanaSignatureVerifier();
            string message = "Sign in to Divine Eclipse: abc123";
            string proof = Sign(secret, message);

            Assert.True(verifier.Verify(wallet, message, proof));
            Assert.False(verifier.Verify(wallet, message + "x", proof));
            Assert.False(verifier.Verify(NewWallet().wallet, message, proof));
            Assert.False(verifier.Verify(wallet, message, Sign(NewWallet().secret, message)));
        }

        [Fact]
        public void MalformedWalletsAndSignaturesAreRefusedWithoutThrowing()
        {
            var (wallet, secret) = NewWallet();
            var verifier = new SolanaSignatureVerifier();
            Assert.False(verifier.Verify("zeus", "m", Sign(secret, "m")));
            Assert.False(verifier.Verify(wallet, "m", "not-a-signature"));
            Assert.False(verifier.Verify(wallet, "m", ""));
            Assert.False(verifier.Verify("", "m", ""));
            Assert.True(SolanaSignatureVerifier.IsAddress(wallet));
            Assert.False(SolanaSignatureVerifier.IsAddress("zeus"));
        }

        [Fact]
        public async System.Threading.Tasks.Task LoginThroughTheApiWorksWithARealSignatureAndRefusesTheSimulatedOne()
        {
            using var rig = new Api.ApiRig("solana");
            var client = rig.Operator;
            var (wallet, secret) = NewWallet();

            var issued = await Api.ApiRig.Json(await System.Net.Http.Json.HttpClientJsonExtensions.PostAsJsonAsync(client, "/auth/challenge", new { wallet }));
            string challenge = issued.GetProperty("challenge").GetString()!;

            var fake = await System.Net.Http.Json.HttpClientJsonExtensions.PostAsJsonAsync(client, "/auth/verify",
                new { wallet, challenge, signature = Divine.Fakes.DevSignatureVerifier.Sign(wallet, challenge) });
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, fake.StatusCode);

            issued = await Api.ApiRig.Json(await System.Net.Http.Json.HttpClientJsonExtensions.PostAsJsonAsync(client, "/auth/challenge", new { wallet }));
            challenge = issued.GetProperty("challenge").GetString()!;
            var real = await System.Net.Http.Json.HttpClientJsonExtensions.PostAsJsonAsync(client, "/auth/verify",
                new { wallet, challenge, signature = Sign(secret, challenge) });
            Assert.Equal(System.Net.HttpStatusCode.OK, real.StatusCode);
        }
    }
}
