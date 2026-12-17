using System.Collections.Generic;
using System.Linq;
using Divine.Core;

namespace Divine.Combat
{
    /// <summary>The live fights, one per match. A fight is created when a match enters preparation.</summary>
    public sealed class CombatHub
    {
        private readonly ArenaData _data;
        private readonly Dictionary<string, MatchCombat> _fights = new Dictionary<string, MatchCombat>();

        public CombatHub(ArenaData data) { _data = data; }

        public ArenaData Data => _data;

        private WorldMap _layout;

        /// <summary>Where everything stands in the arena. The layout never changes, so it exists before any fight does.</summary>
        public WorldMap Layout => _layout ??= new WorldMap(_data.Map);

        public MatchCombat Of(string matchId) => _fights.TryGetValue(matchId, out var fight) ? fight : null;

        /// <summary>Steps every active fight. Call it many times a second under the match lock.</summary>
        public void Update(IEnumerable<MatchEntry> matches)
        {
            foreach (MatchEntry entry in matches)
            {
                MatchState state = entry.Match.State;
                if (state == MatchState.Settled || state == MatchState.Cancelled) { _fights.Remove(entry.Id); continue; }
                if (state == MatchState.Open || state == MatchState.Funding) continue;
                if (!_fights.TryGetValue(entry.Id, out var fight)) _fights[entry.Id] = fight = Create(entry);
                fight.Update();
            }
        }

        private MatchCombat Create(MatchEntry entry)
        {
            IReadOnlyList<string> wallets = entry.Match.Roster;
            var champions = wallets.Select(w => entry.Draws[w].Champion).ToList();
            var bots = wallets.Where(BotRoster.IsBot).ToList();
            return new MatchCombat(_data, entry.Match, wallets, champions, bots);
        }
    }
}
