using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>
    /// Assigns one champion per pantheon at random; the draw is fixed by its seed. Players can then pick
    /// any of the 16 champions (see <see cref="ChampionPicks"/>).
    /// </summary>
    public static class ChampionDraw
    {
        /// <summary>Every champion, four per pantheon, with the names the combat data uses.</summary>
        public static readonly IReadOnlyList<Draw> Roster = new[]
        {
            new Draw("Zeus", "Greek"), new Draw("Poseidon", "Greek"), new Draw("Ares", "Greek"), new Draw("Athena", "Greek"),
            new Draw("Ra", "Egyptian"), new Draw("Horus", "Egyptian"), new Draw("Neith", "Egyptian"), new Draw("Anubis", "Egyptian"),
            new Draw("Amaterasu", "Japanese"), new Draw("Tsukuyomi", "Japanese"), new Draw("Raijin", "Japanese"), new Draw("Susanoo", "Japanese"),
            new Draw("Inti", "Inca"), new Draw("Viracocha", "Inca"), new Draw("Supay", "Inca"), new Draw("Pachamama", "Inca"),
        };

        /// <summary>The champion each pantheon starts with: one per player in the four-player room.</summary>
        public static readonly IReadOnlyList<Draw> Starters = new[] { Roster[0], Roster[4], Roster[8], Roster[12] };

        public static IReadOnlyDictionary<string, Draw> For(IReadOnlyList<string> players, int seed)
        {
            if (players.Count != Starters.Count) throw new ArgumentException("The MVP room holds four players.");

            var rng = new Random(seed);
            List<string> order = players.OrderBy(_ => rng.Next()).ToList();
            var draws = new Dictionary<string, Draw>();
            for (int i = 0; i < order.Count; i++) draws[order[i]] = Starters[i];
            return draws;
        }
    }
}
