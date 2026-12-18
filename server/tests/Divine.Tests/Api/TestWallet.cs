using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Divine.Solana;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Security;

namespace Divine.Tests.Api
{
    // In-memory keys for signature verification only. No RPC or test funds.
    internal sealed class TestWallet
    {
        private readonly Ed25519PrivateKeyParameters key = new(new SecureRandom());
        public string Address => Base58.Encode(key.GeneratePublicKey().GetEncoded());
        public string Sign(string message) => SignBytes(Encoding.UTF8.GetBytes(message));
        public string SignBytes(byte[] data)
        {
            var signer = new Ed25519Signer();
            signer.Init(true, key);
            signer.BlockUpdate(data, 0, data.Length);
            return Base58.Encode(signer.GenerateSignature());
        }

        public async Task<HttpClient> Login(ApiRig rig)
        {
            var c = rig.Anonymous();
            var wallet = Address;
            string challenge = await ApiRig.Challenge(c, wallet);
            var response = await c.PostAsJsonAsync("/auth/verify",
                new { wallet, challenge, signature = Sign(challenge), mode = "solana" });
            response.EnsureSuccessStatusCode();
            string token = (await ApiRig.Json(response)).GetProperty("token").GetString()!;
            c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return c;
        }
    }
}
