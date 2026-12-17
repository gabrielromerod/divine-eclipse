using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>A match plus the lobby facts the API reports about it.</summary>
    public sealed class MatchEntry
    {
        public string Id { get; }
        public Match Match { get; }
        public ILedgerPort Ledger { get; }
        public ChampionPicks Picks { get; }
        public IReadOnlyDictionary<string, Draw> Draws => Picks.Current;

        public MatchEntry(string id, Match match, ILedgerPort ledger, IReadOnlyDictionary<string, Draw> draws)
        {
            Id = id;
            Match = match;
            Ledger = ledger;
            Picks = new ChampionPicks(draws);
        }
    }

    /// <summary>The champion and pantheon assigned to one player.</summary>
    public sealed class Draw
    {
        public string Champion { get; }
        public string Pantheon { get; }

        public Draw(string champion, string pantheon)
        {
            Champion = champion;
            Pantheon = pantheon;
        }
    }
}
