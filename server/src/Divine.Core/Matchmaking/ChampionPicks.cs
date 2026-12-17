using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>
    /// Champion selection for one match. Everyone starts with a random champion; a player who picks
    /// one locks it. Taking a champion someone has not locked swaps the two, so the four champions
    /// stay one per player at every moment. A locked champion cannot be taken.
    /// </summary>
    public sealed class ChampionPicks
    {
        private readonly Dictionary<string, Draw> _draws;
        private readonly HashSet<string> _locked = new HashSet<string>();

        public ChampionPicks(IReadOnlyDictionary<string, Draw> initial)
        {
            _draws = new Dictionary<string, Draw>(initial);
        }

        public IReadOnlyDictionary<string, Draw> Current => _draws;

        public bool IsLocked(string player) => _locked.Contains(player);

        /// <summary>The player holding this champion, or null when nobody does.</summary>
        public string? HolderOf(string champion) =>
            _draws.FirstOrDefault(d => Same(d.Value.Champion, champion)).Key;

        /// <summary>The holder of a champion only when they locked it.</summary>
        public string? LockedBy(string champion)
        {
            string? holder = HolderOf(champion);
            return holder != null && _locked.Contains(holder) ? holder : null;
        }

        public Draw Pick(string player, string champion)
        {
            if (!_draws.ContainsKey(player)) throw new InvalidOperationException("FORBIDDEN");
            Draw wanted = ChampionDraw.Roster.FirstOrDefault(d => Same(d.Champion, champion))
                          ?? throw new InvalidOperationException("CHAMPION_NOT_FOUND");
            if (_locked.Contains(player)) throw new InvalidOperationException("ALREADY_PICKED");

            string holder = HolderOf(wanted.Champion)!;
            if (holder != player)
            {
                if (_locked.Contains(holder)) throw new InvalidOperationException("CHAMPION_TAKEN");
                _draws[holder] = _draws[player];
                _draws[player] = wanted;
            }
            _locked.Add(player);
            return wanted;
        }

        private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }
}
