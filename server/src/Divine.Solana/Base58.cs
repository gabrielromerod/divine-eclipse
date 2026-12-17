using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Solana
{
    /// <summary>The base58 text Solana uses for addresses and signatures (Bitcoin alphabet).</summary>
    public static class Base58
    {
        private const string Alphabet = "123456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz";

        public static string Encode(byte[] data)
        {
            int zeros = data.TakeWhile(b => b == 0).Count();
            var digits = new List<int>();
            foreach (byte b in data)
            {
                int carry = b;
                for (int i = 0; i < digits.Count; i++)
                {
                    carry += digits[i] << 8;
                    digits[i] = carry % 58;
                    carry /= 58;
                }
                while (carry > 0) { digits.Add(carry % 58); carry /= 58; }
            }
            var text = new char[zeros + digits.Count];
            for (int i = 0; i < zeros; i++) text[i] = Alphabet[0];
            for (int i = 0; i < digits.Count; i++) text[zeros + i] = Alphabet[digits[digits.Count - 1 - i]];
            return new string(text);
        }

        /// <summary>Returns the bytes, or null when the text has a character outside the alphabet.</summary>
        public static byte[]? Decode(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            int zeros = text.TakeWhile(c => c == Alphabet[0]).Count();
            var bytes = new List<byte>();
            foreach (char c in text)
            {
                int carry = Alphabet.IndexOf(c);
                if (carry < 0) return null;
                for (int i = 0; i < bytes.Count; i++)
                {
                    carry += bytes[i] * 58;
                    bytes[i] = (byte)(carry & 0xff);
                    carry >>= 8;
                }
                while (carry > 0) { bytes.Add((byte)(carry & 0xff)); carry >>= 8; }
            }
            var result = new byte[zeros + bytes.Count];
            for (int i = 0; i < bytes.Count; i++) result[zeros + i] = bytes[bytes.Count - 1 - i];
            return result;
        }
    }
}
