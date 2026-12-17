namespace DivineEclipse.Net
{
    /// <summary>Money is whole base units, 1 USDC = 1,000,000. Never a float.</summary>
    public static class Usdc
    {
        public const long PerUsdc = 1_000_000;

        /// <summary>Shows base units as USDC with two decimals, rounded down.</summary>
        public static string Show(long units)
        {
            long cents = units / 10_000;
            return (cents / 100) + "." + (cents % 100).ToString("D2") + " USDC";
        }
    }
}
