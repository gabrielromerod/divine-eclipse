using System;
using System.Collections.Generic;
using System.Numerics;

namespace Divine.Core
{
    /// <summary>Integer USDC base units. 1 USDC = 1,000,000 units. Never floating point.</summary>
    public static class Usdc
    {
        public const long PerUsdc = 1_000_000;
        public const long Ticket = 2 * PerUsdc;
        public const long MaxEntryStake = 15 * PerUsdc;
        public const long MaxArmor = 20 * PerUsdc;
    }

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

            BigInteger sum = BigInteger.Zero;
            for (int i = 0; i < weights.Count; i++)
            {
                if (weights[i] < 0) throw new ArgumentException("Negative weight.", nameof(weights));
                sum += weights[i];
            }
            if (sum.IsZero) throw new ArgumentException("Weights sum to zero.", nameof(weights));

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

            long leftover = total - assigned;
            var order = new List<int>();
            for (int i = 0; i < weights.Count; i++) order.Add(i);
            order.Sort((a, b) =>
            {
                int c = remainders[b].CompareTo(remainders[a]);
                return c != 0 ? c : a.CompareTo(b);
            });
            for (int k = 0; k < leftover; k++) parts[order[k]] += 1;
            return parts;
        }

        /// <summary>Split equally among <paramref name="count"/> recipients.</summary>
        public static long[] SplitEqually(long total, int count)
        {
            var weights = new long[count];
            for (int i = 0; i < count; i++) weights[i] = 1;
            return Split(total, weights);
        }
    }
}
