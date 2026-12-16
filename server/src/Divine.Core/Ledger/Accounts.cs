namespace Divine.Core
{
    /// <summary>Well-known ledger account names.</summary>
    public static class Accounts
    {
        public const string External = "external";
        public const string Pot = "pot";
        public const string Contracts = "contracts";
        public const string Loot = "loot";
        public const string Ascension = "ascension";
        public const string Reserve = "reserve";
        public const string Forfeit = "forfeit";

        public static string Earnings(string player) => "earnings:" + player;
        public static string Armor(string player) => "armor:" + player;
        public static string Returned(string player) => "returned:" + player;
    }
}
