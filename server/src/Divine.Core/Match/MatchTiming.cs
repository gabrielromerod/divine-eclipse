namespace Divine.Core
{
    /// <summary>How long each timed phase of a match lasts, in seconds.</summary>
    public static class MatchTiming
    {
        public const long FundingSeconds = 60;
        public const long ReceiptGraceSeconds = 15;
        public const long PreparationSeconds = 2 * 60;
        public const long CombatEndSeconds = 15 * 60;
        public const long SuddenDeathSeconds = 60;
    }
}
