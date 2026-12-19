using System;

namespace Divine.Core
{
    /// <summary>Durability curve with diminishing returns, in integers.</summary>
    public static class ArmorCurve
    {
        public const long BaseDurability = 100;
        public const long MaxGain = 200;
        public const long Midpoint = 6 * Lamports.PerMilliSol;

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
}
