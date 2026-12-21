using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    public sealed partial class Match
    {
        public MatchTime? Timeline => _clock as MatchTime;
        public long Now => _clock.NowSeconds;
        internal void Substitute(string player,string bot)
        {
            Guard.Require(State==MatchState.Funding,"WRONG_STATE");
            _roster.Substitute(player,bot);
        }
        public bool Live => IsPlaying;

        // A single clock edge can expire all remaining humans. Decide the winner after the batch.
        public void ExpireTogether(IReadOnlyCollection<string> expired)
        {
            if (!IsPlaying) return;
            foreach (var wallet in _roster.Players.Where(expired.Contains))
            {
                if (_standings.IsOut(wallet)) continue;
                Economy.Forfeit(wallet);
                _standings.MarkAbandoned(wallet);
                Objectives.PlayerOut(wallet);
                if (InCombat) _standings.MarkEliminated(wallet);
            }
            CheckForWinner();
        }

        public void RestoreClosed(MatchState state, Settlement result, IReadOnlyList<string> standings,
            IReadOnlyDictionary<string, int> places, IEnumerable<string> abandoned)
        {
            Guard.Require(state == MatchState.Settled || state == MatchState.Cancelled, "BAD_CHECKPOINT");
            foreach (var wallet in abandoned) _standings.MarkAbandoned(wallet);
            foreach (var wallet in standings)
                if (places.TryGetValue(wallet, out int rank) && rank > 0 && rank <= standings.Count)
                    _standings.Tie(standings[rank - 1], wallet);
            State = state;
            _closer.Restore(result, standings);
        }
    }
}
