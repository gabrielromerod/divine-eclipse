using System;
using System.Collections.Generic;

namespace Divine.Core
{
    public enum ArmorPiece { Head = 0, Torso = 1, Legs = 2 }

    /// <summary>Durability curve with diminishing returns, in integers.</summary>
    public static class ArmorCurve
    {
        public const long BaseDurability = 100;
        public const long MaxGain = 200;
        public const long Midpoint = 6 * Usdc.PerUsdc;

        public static long Durability(long paidValue)
        {
            if (paidValue < 0) throw new ArgumentOutOfRangeException(nameof(paidValue));
            return BaseDurability + (MaxGain * paidValue) / (paidValue + Midpoint);
        }

        /// <summary>Split paid value across three pieces. The torso takes the remainder.</summary>
        public static long[] PieceValues(long paidValue)
        {
            long third = paidValue / 3;
            long remainder = paidValue - third * 3;
            return new[] { third, third + remainder, third };
        }
    }

    /// <summary>How a broken piece is divided: 70% attackers, 20% Ascension, 10% reserve.</summary>
    public sealed class BreakSplit
    {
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
            long[] buckets = LargestRemainder.Split(pieceValue, new long[] { 70, 20, 10 });
            long[] shares = LargestRemainder.Split(buckets[0], attackerDamage);
            return new BreakSplit(shares, buckets[1], buckets[2]);
        }
    }
}
