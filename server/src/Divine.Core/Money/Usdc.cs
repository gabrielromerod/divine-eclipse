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
}
