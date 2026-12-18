using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    public sealed class MatchResult
    {
        public IReadOnlyList<string> Standings { get; }
        public IReadOnlyList<LedgerEvent> Events { get; }
        public IReadOnlyList<string> Abandoned { get; }

        public MatchResult(MatchEntry room)
        {
            var game = room.Match;
            Guard.Require(game.Result != null, "NOT_ENDED");
            Standings = game.FinalStandings;
            Events = room.Ledger.Events;
            Abandoned = game.Roster.Where(game.HasAbandoned).ToArray();
        }
    }
}
