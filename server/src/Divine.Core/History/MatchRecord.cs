using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>One player's seat in a finished match.</summary>
    public sealed class SeatRecord
    {
        public string Wallet { get; }
        public string Champion { get; }
        public string Pantheon { get; }
        public long Stake { get; }
        public int Place { get; }
        public long Payout { get; }

        public SeatRecord(string wallet, string champion, string pantheon, long stake, int place, long payout)
        { Wallet = wallet; Champion = champion; Pantheon = pantheon; Stake = stake; Place = place; Payout = payout; }
    }

    /// <summary>A finished match as it is kept for history, rankings and support.</summary>
    public sealed class MatchRecord
    {
        public string Id { get; }
        public string State { get; }
        public long Pot { get; }
        public long Reserve { get; }
        public long EndedAt { get; }
        public IReadOnlyList<SeatRecord> Seats { get; }

        public MatchRecord(string id, string state, long pot, long reserve, long endedAt, IReadOnlyList<SeatRecord> seats)
        { Id = id; State = state; Pot = pot; Reserve = reserve; EndedAt = endedAt; Seats = seats; }
    }

    /// <summary>What a player has done across matches.</summary>
    public sealed class PlayerStats
    {
        public int Matches { get; }
        public int Wins { get; }
        public int Podiums { get; }
        public long TotalWon { get; }
        public long TotalStaked { get; }
        public int BestPlace { get; }

        public PlayerStats(int matches, int wins, int podiums, long totalWon, long totalStaked, int bestPlace)
        { Matches = matches; Wins = wins; Podiums = podiums; TotalWon = totalWon; TotalStaked = totalStaked; BestPlace = bestPlace; }

        public static readonly PlayerStats None = new PlayerStats(0, 0, 0, 0, 0, 0);
    }
}
