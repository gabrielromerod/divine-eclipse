using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;
using Org.BouncyCastle.Security;

namespace Divine.Solana
{
    /// <summary>
    /// The server's custody key for Devnet payouts, read from a Solana CLI keypair file (a JSON array of
    /// 64 bytes). The key is only ever read from that file, never logged or sent. Whoever holds the file
    /// controls the custody wallet, so it stays out of git and is for test coins only.
    /// </summary>
    public sealed class PayoutKey
    {
        private readonly byte[] _seed;
        public byte[] PublicKey { get; }
        public string Address => Base58.Encode(PublicKey);

        private PayoutKey(byte[] seed, byte[] publicKey) { _seed = seed; PublicKey = publicKey; }

        public static PayoutKey Load(string path)
        {
            byte[] bytes = (JsonSerializer.Deserialize<int[]>(File.ReadAllText(path)) ?? Array.Empty<int>()).Select(v => (byte)v).ToArray();
            if (bytes.Length != 64) throw new InvalidOperationException("The payout key file must hold 64 bytes.");
            var key = new PayoutKey(bytes.Take(32).ToArray(), bytes.Skip(32).ToArray());
            if (!key.PublicKey.SequenceEqual(new Ed25519PrivateKeyParameters(key._seed, 0).GeneratePublicKey().GetEncoded()))
                throw new InvalidOperationException("The payout key file is inconsistent: its public half does not match its secret half.");
            return key;
        }

        /// <summary>Creates a new key file and returns its address. Refuses to overwrite a file.</summary>
        public static string Create(string path)
        {
            if (File.Exists(path)) throw new InvalidOperationException("That file already exists. It was not changed.");
            var random = new SecureRandom();
            var secret = new Ed25519PrivateKeyParameters(random);
            byte[] seed = secret.GetEncoded();
            byte[] pub = secret.GeneratePublicKey().GetEncoded();
            File.WriteAllText(path, JsonSerializer.Serialize(seed.Concat(pub).Select(b => (int)b)));
            return Base58.Encode(pub);
        }

        public byte[] Sign(byte[] message)
        {
            var signer = new Ed25519Signer();
            signer.Init(true, new Ed25519PrivateKeyParameters(_seed, 0));
            signer.BlockUpdate(message, 0, message.Length);
            return signer.GenerateSignature();
        }
    }
}
