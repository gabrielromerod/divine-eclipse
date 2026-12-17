using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Math.EC.Rfc8032;

namespace Divine.Solana
{
    /// <summary>Program addresses and the associated token account, derived the way Solana programs do.</summary>
    public static class TokenAddress
    {
        public const string System = "11111111111111111111111111111111";
        public const string TokenProgram = "TokenkegQfeZyiNwAJbNbGKPFXCWuBvf9Ss623VQ5DA";
        public const string AssociatedProgram = "ATokenGPvbdGVxr1b2hvZbsiqW5xWH25efTNsLJA8knL";

        /// <summary>The address of the token account a wallet normally holds for a mint.</summary>
        public static byte[] Associated(byte[] owner, byte[] mint) =>
            Derive(new[] { owner, Base58.Decode(TokenProgram)!, mint }, Base58.Decode(AssociatedProgram)!);

        private static byte[] Derive(byte[][] seeds, byte[] program)
        {
            for (int bump = 255; bump >= 0; bump--)
            {
                using var sha = SHA256.Create();
                byte[] input = seeds.SelectMany(s => s).Concat(new[] { (byte)bump }).Concat(program)
                    .Concat(Encoding.ASCII.GetBytes("ProgramDerivedAddress")).ToArray();
                byte[] address = sha.ComputeHash(input);
                // A program address must not be a point on the ed25519 curve, so nobody holds a key for it.
                if (!Ed25519.ValidatePublicKeyFull(address, 0)) return address;
            }
            throw new InvalidOperationException("No program address found.");
        }
    }
}
