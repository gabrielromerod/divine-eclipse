using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>The final amounts of a match: one payout per player and the platform's share.</summary>
    public sealed class Settlement
    {
        public IReadOnlyDictionary<string, long> Payouts { get; }
        public long PlatformReserve { get; }

        public Settlement(IReadOnlyDictionary<string, long> payouts, long platformReserve)
        {
            Payouts = payouts;
            PlatformReserve = platformReserve;
        }
    }
}
