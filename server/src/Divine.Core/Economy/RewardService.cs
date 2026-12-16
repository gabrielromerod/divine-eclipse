namespace Divine.Core
{
    /// <summary>Credits contract, altar and loot rewards from their budgets to a player's earnings.</summary>
    internal sealed class RewardService
    {
        private readonly EconomyState _state;

        public RewardService(EconomyState state) { _state = state; }

        /// <param name="sourceId">A unique key for the objective, such as the contract or altar tick.</param>
        /// <param name="bucket">Accounts.Contracts or Accounts.Loot.</param>
        public void Credit(string sourceId, string bucket, string player, long amount)
        {
            _state.Post($"credit:{sourceId}", "credit",
                new[] { new LedgerEntry(bucket, Accounts.Earnings(player), amount) });
        }
    }
}
