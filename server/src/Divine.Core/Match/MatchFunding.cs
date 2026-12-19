namespace Divine.Core
{
    /// <summary>Collects each player's ticket and stake from their wallet into the match economy.</summary>
    internal sealed class MatchFunding
    {
        private readonly string _matchId;
        private readonly ICustodyPort _custody;
        private readonly MatchEconomy _economy;
        private readonly MatchRoster _roster;

        public MatchFunding(string matchId, ICustodyPort custody, MatchEconomy economy, MatchRoster roster)
        {
            _matchId = matchId;
            _custody = custody;
            _economy = economy;
            _roster = roster;
        }

        public CollectStatus Pay(string player)
        {
            if (_roster.HasPaid(player)) return CollectStatus.AlreadyCollected;

            CollectStatus status = _custody.Collect(_matchId, player, Lamports.Ticket + _roster.StakeOf(player));
            if (status != CollectStatus.Collected && status != CollectStatus.AlreadyCollected) return status;

            _economy.Join(player, _roster.StakeOf(player), _roster.PiecesOf(player));
            _roster.MarkPaid(player);
            return status;
        }
    }
}
