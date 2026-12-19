using System;
using System.IO;

namespace Divine.Solana
{
    /// <summary>
    /// Builds and signs the one transaction the server sends: a System Program transfer of lamports from
    /// custody to the receiver. Legacy message format, one signer (the custody key).
    /// </summary>
    public static class TransferTransaction
    {
        public const string SystemProgram = "11111111111111111111111111111111";

        public sealed class Built { public byte[] Wire = Array.Empty<byte>(); public byte[] Signature = Array.Empty<byte>(); }

        public static Built Build(PayoutKey custody, byte[] receiver, long lamports, byte[] blockhash)
        {
            byte[] system = Base58.Decode(SystemProgram)!;
            var message = new MemoryStream();
            message.Write(new byte[] { 1, 0, 1 }, 0, 3); // signatures, read-only signed, read-only unsigned (the program)
            Compact(message, 3);
            message.Write(custody.PublicKey, 0, 32);      // 0: pays and signs, writable
            message.Write(receiver, 0, 32);               // 1: writable
            message.Write(system, 0, 32);                 // 2: the System Program, read-only
            message.Write(blockhash, 0, 32);
            Compact(message, 1);
            // Instruction 2 of the System Program is Transfer: a 32-bit index then the amount in lamports.
            byte[] data = new byte[12];
            BitConverter.GetBytes(2U).CopyTo(data, 0);
            BitConverter.GetBytes((ulong)lamports).CopyTo(data, 4);
            message.WriteByte(2);
            Compact(message, 2);
            message.Write(new byte[] { 0, 1 }, 0, 2);
            Compact(message, data.Length);
            message.Write(data, 0, data.Length);

            byte[] body = message.ToArray();
            byte[] signature = custody.Sign(body);
            var wire = new MemoryStream();
            Compact(wire, 1);
            wire.Write(signature, 0, 64);
            wire.Write(body, 0, body.Length);
            return new Built { Wire = wire.ToArray(), Signature = signature };
        }

        private static void Compact(Stream to, int value)
        {
            while (value >= 0x80) { to.WriteByte((byte)(value | 0x80)); value >>= 7; }
            to.WriteByte((byte)value);
        }
    }
}
