using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Assigns one MVP champion per pantheon at random. The draw is fixed by its seed.</summary>
    public static class ChampionDraw
    {
        /// <summary>The four MVP champions, one per pantheon.</summary>
        public static readonly IReadOnlyList<Draw> Roster = new[]
        {
            new Draw("Zeus", "Greek"),
            new Draw("Ra", "Egyptian"),
            new Draw("Amaterasu", "Japanese"),
            new Draw("Inti", "Inca"),
        };

        public static IReadOnlyDictionary<string, Draw> For(IReadOnlyList<string> players, int seed)
        {
            if (players.Count != Roster.Count) throw new ArgumentException("The MVP room holds four players.");

            var rng = new Random(seed);
            List<string> order = players.OrderBy(_ => rng.Next()).ToList();
            var draws = new Dictionary<string, Draw>();
            for (int i = 0; i < order.Count; i++) draws[order[i]] = Roster[i];
            return draws;
        }
    }
}
