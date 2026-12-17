using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Tracks who is alive, who abandoned and the final order of finish.</summary>
    internal sealed class MatchStandings
    {
        private readonly MatchRoster _roster;
        private readonly List<string> _eliminated = new List<string>();
        private readonly HashSet<string> _abandoned = new HashSet<string>();
        private IReadOnlyList<string>? _tiebreak;

        private readonly Dictionary<string, string> _tiedWith = new Dictionary<string, string>();
        public bool Ranked => _tiebreak != null;

        public void Tie(string first, string next) => _tiedWith[next] = first;

        public int Place(string wallet, IReadOnlyList<string> order)
        {
            if (_tiedWith.TryGetValue(wallet, out string? first)) wallet = first;
            for (int i = 0; i < order.Count; i++) if (order[i] == wallet) return i + 1;
            return order.Count + 1;
        }

        public MatchStandings(MatchRoster roster) { _roster = roster; }

        public IReadOnlyList<string> Alive =>
            _roster.Players.Where(p => !_eliminated.Contains(p) && !_abandoned.Contains(p)).ToList();

        public bool IsOut(string player) => _eliminated.Contains(player) || _abandoned.Contains(player);

        public bool HasAbandoned(string player) => _abandoned.Contains(player);

        public void MarkEliminated(string player)
        {
            if (!_eliminated.Contains(player)) _eliminated.Add(player);
        }

        public void MarkAbandoned(string player) => _abandoned.Add(player);

        /// <summary>A player who abandoned during preparation is eliminated as combat begins.</summary>
        public void EliminateAbandoned()
        {
            foreach (string player in _roster.Players)
                if (_abandoned.Contains(player)) MarkEliminated(player);
        }

        /// <summary>Required when several players survive to the end. Order is best first.</summary>
        public void SetTiebreak(IReadOnlyList<string> survivorsBestFirst)
        {
            var live = Alive;
            Guard.Require(live.Count == survivorsBestFirst.Count && live.All(survivorsBestFirst.Contains), "BAD_STANDINGS");
            _tiebreak = survivorsBestFirst.ToList();
        }

        /// <summary>Survivors first, then the eliminated from last out to first out. Abandoned players are unplaced.</summary>
        public List<string> Build()
        {
            List<string> survivors = Alive.ToList();
            if (survivors.Count > 1)
            {
                if (_tiebreak == null) throw new InvalidOperationException("NEEDS_TIEBREAK");
                survivors = _tiebreak.Where(survivors.Contains).ToList();
            }

            var standings = new List<string>(survivors);
            for (int i = _eliminated.Count - 1; i >= 0; i--)
                if (!_abandoned.Contains(_eliminated[i])) standings.Add(_eliminated[i]);
            return standings;
        }
    }
}
