using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>
    /// Champion selection for one match. Everyone starts with a random pantheon's champion and may pick
    /// any of the 16 champions; picking locks the choice. There is always one player per pantheon: picking
    /// a champion of another player's pantheon swaps pantheons with that player, who is handed a champion
    /// of the pantheon the picker leaves. A pantheon whose player has locked cannot be taken.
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

        /// <summary>The player who locked this pantheon, or null while its player can still be swapped.</summary>
        public string? LockedBy(string pantheon)
        {
            string? holder = _draws.FirstOrDefault(d => Same(d.Value.Pantheon, pantheon)).Key;
            return holder != null && _locked.Contains(holder) ? holder : null;
        }

        internal void Substitute(string player,string bot)
        {
            _draws.Add(bot,_draws[player]);
            _draws.Remove(player);
            _locked.Remove(player);
        }

        public Draw Pick(string player, string champion)
        {
            if (!_draws.ContainsKey(player)) throw new InvalidOperationException("FORBIDDEN");
            Draw wanted = ChampionDraw.Roster.FirstOrDefault(d => Same(d.Champion, champion))
                          ?? throw new InvalidOperationException("CHAMPION_NOT_FOUND");
            if (_locked.Contains(player)) throw new InvalidOperationException("ALREADY_PICKED");

            Draw leaving = _draws[player];
            string? other = _draws.Where(d => d.Key != player && Same(d.Value.Pantheon, wanted.Pantheon))
                                  .Select(d => d.Key).FirstOrDefault();
            if (other != null)
            {
                if (_locked.Contains(other)) throw new InvalidOperationException("CHAMPION_TAKEN");
                _draws[other] = leaving;
            }
            _draws[player] = wanted;
            _locked.Add(player);
            return wanted;
        }

        private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }
}
