using System;
using System.Collections.Generic;
using System.Numerics;

namespace Divine.Core
{
    /// <summary>Splits an amount so the parts always sum exactly to the total.</summary>
    public static class LargestRemainder
    {
        /// <summary>
        /// Split <paramref name="total"/> in proportion to <paramref name="weights"/>.
        /// Leftover units go to the largest fractional remainders. Equal remainders
        /// favor the lower index, which is the stable match order.
        /// </summary>
        public static long[] Split(long total, IReadOnlyList<long> weights)
        {
            if (total < 0) throw new ArgumentOutOfRangeException(nameof(total));
            if (weights.Count == 0) throw new ArgumentException("No recipients.", nameof(weights));

            BigInteger sum = SumOf(weights);
            var parts = new long[weights.Count];
            var remainders = new BigInteger[weights.Count];
            long assigned = 0;
            for (int i = 0; i < weights.Count; i++)
            {
                BigInteger scaled = new BigInteger(total) * weights[i];
                parts[i] = (long)BigInteger.Divide(scaled, sum);
                remainders[i] = BigInteger.Remainder(scaled, sum);
                assigned += parts[i];
            }

            HandOutLeftover(parts, remainders, total - assigned);
            return parts;
        }

        /// <summary>Split equally among <paramref name="count"/> recipients.</summary>
        public static long[] SplitEqually(long total, int count)
        {
            var weights = new long[count];
            for (int i = 0; i < count; i++) weights[i] = 1;
            return Split(total, weights);
        }

        private static BigInteger SumOf(IReadOnlyList<long> weights)
        {
            BigInteger sum = BigInteger.Zero;
            foreach (long w in weights)
            {
                if (w < 0) throw new ArgumentException("Negative weight.", nameof(weights));
                sum += w;
            }
            if (sum.IsZero) throw new ArgumentException("Weights sum to zero.", nameof(weights));
            return sum;
        }

        private static void HandOutLeftover(long[] parts, BigInteger[] remainders, long leftover)
        {
            var order = new List<int>();
            for (int i = 0; i < parts.Length; i++) order.Add(i);
            order.Sort((a, b) =>
            {
                int byRemainder = remainders[b].CompareTo(remainders[a]);
                return byRemainder != 0 ? byRemainder : a.CompareTo(b);
            });
            for (int k = 0; k < leftover; k++) parts[order[k]] += 1;
        }
    }
}
