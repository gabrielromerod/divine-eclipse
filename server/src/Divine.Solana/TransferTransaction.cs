using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Divine.Solana
{
    /// <summary>
    /// Builds and signs the one transaction the server sends: create the receiver's token account when it
    /// is missing, then transfer tokens from custody. Legacy message format, one signer (the custody key).
    /// </summary>
    public static class TransferTransaction
    {
        public sealed class Built { public byte[] Wire = Array.Empty<byte>(); public byte[] Signature = Array.Empty<byte>(); }

        public static Built Build(PayoutKey custody, byte[] receiver, byte[] mint, long amount, int decimals, byte[] blockhash)
        {
            byte[] token = Base58.Decode(TokenAddress.TokenProgram)!, system = Base58.Decode(TokenAddress.System)!;
            byte[] associated = Base58.Decode(TokenAddress.AssociatedProgram)!;
            byte[] source = TokenAddress.Associated(custody.PublicKey, mint), target = TokenAddress.Associated(receiver, mint);

            // Order: signer+writable, writable, read-only. Indexes below refer to this list.
            var keys = new List<byte[]> { custody.PublicKey, source, target, receiver, mint, system, token, associated };
            var message = new MemoryStream();
            message.Write(new byte[] { 1, 0, 5 }, 0, 3); // signatures, read-only signed, read-only unsigned
            Compact(message, keys.Count);
            foreach (byte[] key in keys) message.Write(key, 0, 32);
            message.Write(blockhash, 0, 32);
            Compact(message, 2);
            // Create the receiver's token account if it does not exist (idempotent).
            Instruction(message, 7, new byte[] { 0, 2, 3, 4, 5, 6 }, new byte[] { 1 });
            // Transfer with a decimals check, so a wrong mint or precision fails instead of moving the wrong amount.
            byte[] data = new byte[] { 12 }.Concat(BitConverter.GetBytes((ulong)amount)).Concat(new[] { (byte)decimals }).ToArray();
            Instruction(message, 6, new byte[] { 1, 4, 2, 0 }, data);

            byte[] body = message.ToArray();
            byte[] signature = custody.Sign(body);
            var wire = new MemoryStream();
            Compact(wire, 1);
            wire.Write(signature, 0, 64);
            wire.Write(body, 0, body.Length);
            return new Built { Wire = wire.ToArray(), Signature = signature };
        }

        private static void Instruction(Stream to, byte program, byte[] accounts, byte[] data)
        {
            to.WriteByte(program);
            Compact(to, accounts.Length);
            to.Write(accounts, 0, accounts.Length);
            Compact(to, data.Length);
            to.Write(data, 0, data.Length);
        }

        private static void Compact(Stream to, int value)
        {
            while (value >= 0x80) { to.WriteByte((byte)(value | 0x80)); value >>= 7; }
            to.WriteByte((byte)value);
        }
    }
}
