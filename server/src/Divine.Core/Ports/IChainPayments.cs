namespace Divine.Core
{
    public enum ChainCheck { Confirmed, NotFound, Mismatch }

    /// <summary>
    /// Port to the real chain: confirms that a player's SOL transfer to custody happened and
    /// reads a wallet's SOL balance. Simulated runs have none and use the SQLite wallet instead.
    /// </summary>
    public interface IChainPayments
    {
        /// <summary>The address that receives the tickets, for the client to pay.</summary>
        string Treasury { get; }
        string Cluster { get; }

        /// <summary>Confirmed when the transaction succeeded and moved exactly this amount from the payer to custody.</summary>
        ChainCheck Verify(string signature, string payer, long amount);

        /// <summary>The wallet's balance in lamports (the game's base unit), or 0 when the account does not exist.</summary>
        long Balance(string wallet);
    }
}
