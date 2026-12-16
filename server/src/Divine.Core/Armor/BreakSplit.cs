using System;
using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>How a broken piece is divided: 70% attackers, 20% Ascension, 10% reserve.</summary>
    public sealed class BreakSplit
    {
        private static readonly long[] Weights = { 70, 20, 10 };

        public long[] AttackerShares { get; }
        public long Ascension { get; }
        public long Reserve { get; }

        private BreakSplit(long[] attackers, long ascension, long reserve)
        {
            AttackerShares = attackers;
            Ascension = ascension;
            Reserve = reserve;
        }

        /// <param name="pieceValue">Paid value of the piece, in base units.</param>
        /// <param name="attackerDamage">Damage each attacker dealt to the piece, in stable order.</param>
        public static BreakSplit Compute(long pieceValue, IReadOnlyList<long> attackerDamage)
        {
            if (attackerDamage.Count == 0) throw new ArgumentException("A break needs an attacker.");
            long[] buckets = LargestRemainder.Split(pieceValue, Weights);
            long[] shares = LargestRemainder.Split(buckets[0], attackerDamage);
            return new BreakSplit(shares, buckets[1], buckets[2]);
        }
    }
}
