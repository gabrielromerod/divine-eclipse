namespace Divine.Core
{
    public enum CollectStatus { Collected, AlreadyCollected, InsufficientFunds, UnknownWallet }

    /// <summary>
    /// Port to custody: collects entry payments from player wallets and pays out at the end.
    /// Simulated with SQLite now, Anchor program on Devnet later.
    /// Both calls must be idempotent for the same match and player.
    /// </summary>
    public interface ICustodyPort
    {
        CollectStatus Collect(string matchId, string player, long amount);

        /// <summary>Pay a wallet. Repeating the same match and player pays once.</summary>
        void Pay(string matchId, string player, long amount);

        long WalletBalance(string player);
    }
}
