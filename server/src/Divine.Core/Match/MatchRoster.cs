using System;
using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>Who is in the match, what each player staked and who has paid.</summary>
    internal sealed class MatchRoster
    {
        private readonly int _size;
        private readonly List<string> _players = new List<string>();
        private readonly Dictionary<string, long> _stakes = new Dictionary<string, long>();
        private readonly Dictionary<string, long[]> _pieces = new Dictionary<string, long[]>();
        private readonly HashSet<string> _paid = new HashSet<string>();

        public MatchRoster(int size) { _size = size; }

        public IReadOnlyList<string> Players => _players;
        public IReadOnlyCollection<string> Paid => _paid;
        public bool IsFull => _players.Count == _size;
        public bool AllPaid => _paid.Count == _size;

        public bool Contains(string player) => _players.Contains(player);

        public bool HasPaid(string player) => _paid.Contains(player);

        public long StakeOf(string player) => _stakes[player];

        /// <summary>The value on each slot: the chosen loadout, or the stake spread evenly when none was chosen.</summary>
        public long[] PiecesOf(string player) =>
            _pieces.TryGetValue(player, out long[]? chosen) ? (long[])chosen.Clone() : ArmorCurve.PieceValues(_stakes[player]);

        public void SetLoadout(string player, long[] pieces)
        {
            _pieces[player] = (long[])pieces.Clone();
            _stakes[player] = pieces[0] + pieces[1] + pieces[2];
        }

        public void Add(string player, long stake)
        {
            if (stake < 0 || stake > Usdc.MaxEntryStake) throw new ArgumentOutOfRangeException(nameof(stake));
            _players.Add(player);
            _stakes[player] = stake;
        }

        public void Substitute(string player,string bot)
        {
            Guard.Require(Contains(player) && !HasPaid(player) && !Contains(bot), "BAD_ROSTER");
            _players[_players.IndexOf(player)]=bot;
            _pieces.Remove(player);
            _stakes.Remove(player);
            _stakes.Add(bot,0);
        }

        public void MarkPaid(string player) => _paid.Add(player);
    }
}
