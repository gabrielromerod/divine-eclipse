using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Builds the history record of a settled match from its final standings and payouts.</summary>
    public static class MatchRecorder
    {
        public static MatchRecord Build(MatchEntry entry, long endedAt)
        {
            Match match = entry.Match;
            Settlement result = match.Result!;
            IReadOnlyList<string> standings = match.FinalStandings;
            var seats = match.Roster.Select(wallet =>
            {
                Draw draw = entry.Draws[wallet];
                result.Payouts.TryGetValue(wallet, out long payout);
                int place = standings.Contains(wallet) ? match.PlaceOf(wallet) : 0;
                return new SeatRecord(wallet, draw.Champion, draw.Pantheon, match.StakeOf(wallet), place, payout);
            }).OrderBy(s => s.Place).ToList();

            long pot = seats.Sum(s => s.Payout) + result.PlatformReserve;
            entry.MarkEnded(endedAt);
            return new MatchRecord(entry.Id, match.State.ToString(), pot, result.PlatformReserve, entry.EndedAt, seats);
        }
    }
}
