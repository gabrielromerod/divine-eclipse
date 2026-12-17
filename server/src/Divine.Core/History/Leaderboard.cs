namespace Divine.Core
{
    /// <summary>One player's line in the rankings.</summary>
    public sealed class Leader
    {
        public string Wallet { get; }
        public string Name { get; }
        public string Country { get; }
        public int Wins { get; }
        public int Matches { get; }
        public long TotalWon { get; }

        public Leader(string wallet, string name, string country, int wins, int matches, long totalWon)
        { Wallet = wallet; Name = name; Country = country; Wins = wins; Matches = matches; TotalWon = totalWon; }
    }

    /// <summary>Wins of every player from one country.</summary>
    public sealed class CountryWins
    {
        public string Country { get; }
        public int Wins { get; }
        public int Players { get; }

        public CountryWins(string country, int wins, int players) { Country = country; Wins = wins; Players = players; }
    }
}
