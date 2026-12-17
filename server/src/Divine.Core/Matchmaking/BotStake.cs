using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Choose a tier using a reproducible draw. A reserve check may only lower the stake.</summary>
    public static class BotStake
    {
        public static (long amount, string reason) Choose(IReadOnlyList<long> prices, string difficulty, long humanMax,
            bool automated, int roll, long wallet, long reserve, long nextMatch)
        {
            if (automated) return (0, "test-zero");
            if (humanMax == 0) return (0, "humans-zero");
            var allowed = prices.Where(p => p >= 0 && p <= humanMax && p <= Usdc.MaxEntryStake)
                .Append(0L).Distinct().OrderBy(v => v).ToArray();
            if (allowed.Length == 1) return (0, "human-cap");
            int n = allowed.Length;
            var weights = Enumerable.Range(0, n).Select(i =>
                difficulty == "easy" ? (n - i) * (n - i) : difficulty == "hard" ? (i + 1) * (i + 1) : 1).ToArray();
            int draw = (roll & int.MaxValue) % weights.Sum();
            int k = 0;
            while (draw >= weights[k]) draw -= weights[k++];
            long picked = allowed[k];
            if (picked > 0 && wallet < picked + 2 * Usdc.Ticket) return (0, "wallet-reserve");
            if (picked > 0 && reserve < nextMatch + picked) return (0, "treasury-reserve");
            return (picked, "weighted-" + difficulty);
        }

        // All choices are made of three actual per-slot prices.
        public static long[] Pieces(long amount)
        {
            var tiers = ArmorTiers.Values;
            foreach (var body in tiers.Reverse())
                foreach (var head in tiers)
                    if (tiers.Contains(amount - body - head)) return new[] { head, body, amount - body - head };
            throw new InvalidOperationException("BAD_BOT_STAKE");
        }
    }
}
