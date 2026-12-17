using System;
using System.Text;
using Divine.Core;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace Divine.Solana
{
    /// <summary>
    /// Checks a real Solana wallet signature. The wallet is its public key in base58 (32 bytes), the
    /// message is signed as its UTF-8 bytes, and the signature is 64 bytes in base58. This is the
    /// replacement for the simulated verifier; the server never sees a private key.
    /// </summary>
    public sealed class SolanaSignatureVerifier : ISignatureVerifier
    {
        public const int KeyBytes = 32;
        public const int SignatureBytes = 64;

        public static bool IsAddress(string wallet) => Base58.Decode(wallet)?.Length == KeyBytes;

        public bool Verify(string wallet, string message, string signature)
        {
            byte[]? key = Base58.Decode(wallet ?? "");
            byte[]? proof = Base58.Decode(signature ?? "");
            if (key == null || key.Length != KeyBytes || proof == null || proof.Length != SignatureBytes) return false;
            try
            {
                var verifier = new Ed25519Signer();
                verifier.Init(false, new Ed25519PublicKeyParameters(key, 0));
                byte[] text = Encoding.UTF8.GetBytes(message ?? "");
                verifier.BlockUpdate(text, 0, text.Length);
                return verifier.VerifySignature(proof);
            }
            catch (Exception) { return false; }
        }
    }
}
