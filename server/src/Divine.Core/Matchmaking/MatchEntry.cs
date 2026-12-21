using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>A match plus the lobby facts the API reports about it.</summary>
    public sealed class MatchEntry
    {
        public string Id { get; }
        public string Mode { get; }
        public string Difficulty { get; }
        public long EndedAt { get; private set; }

        public void MarkEnded(long seconds)
        {
            if (Match.Result != null && EndedAt == 0) EndedAt = seconds;
        }
        public Dictionary<string, string> StakeReasons { get; } = new Dictionary<string, string>();
        public IReadOnlyList<string> Bots { get; private set; }
        public void FillUnpaid()
        {
            Guard.Require(Mode=="simulated" && Match.State==MatchState.Funding && Match.Now>=Match.PhaseEndsAt,"WRONG_STATE");
            var bots=new List<string>(Bots);
            foreach(string player in new List<string>(Match.Roster))
            {
                if(System.Linq.Enumerable.Contains(Match.Paid,player)||bots.Contains(player))continue;
                string bot=BotRoster.Prefix+Id+"-fill-"+bots.Count;
                Match.Substitute(player,bot);
                Picks.Substitute(player,bot);
                bots.Add(bot);
            }
            Bots=bots;
        }
        public SeatConnections Connections { get; } = new SeatConnections();
        public System.Action<string,string,string>? Journal { get; set; }
        public void Record(string wallet, string action, string args) => Journal?.Invoke(wallet, action, args);
        public Match Match { get; }
        public ILedgerPort Ledger { get; }
        public ChampionPicks Picks { get; }
        public IReadOnlyDictionary<string, Draw> Draws => Picks.Current;

        public MatchEntry(string id, Match match, ILedgerPort ledger, IReadOnlyDictionary<string, Draw> draws,
            string mode = "simulated", IReadOnlyList<string>? bots = null, string difficulty = "normal")
        {
            Mode = mode;
            Difficulty = difficulty;
            Bots = bots ?? System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Where(match.Roster, BotRoster.IsBot));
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
