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
                int index = standings.ToList().IndexOf(wallet);
                Draw draw = entry.Draws[wallet];
                result.Payouts.TryGetValue(wallet, out long payout);
                return new SeatRecord(wallet, draw.Champion, draw.Pantheon, match.StakeOf(wallet), index < 0 ? standings.Count + 1 : index + 1, payout);
            }).OrderBy(s => s.Place).ToList();

            long pot = seats.Sum(s => s.Payout) + result.PlatformReserve;
            return new MatchRecord(entry.Id, match.State.ToString(), pot, result.PlatformReserve, endedAt, seats);
        }
    }
}
