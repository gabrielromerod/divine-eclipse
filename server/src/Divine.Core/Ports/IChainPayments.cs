namespace Divine.Core
{
    public enum ChainCheck { Confirmed, NotFound, Mismatch }

    /// <summary>
    /// Port to the real chain: confirms that a player's token transfer to custody happened and
    /// reads a wallet's token balance. Simulated runs have none and use the SQLite wallet instead.
    /// </summary>
    public interface IChainPayments
    {
        /// <summary>The address that receives the tickets, and the token mint, for the client to pay.</summary>
        string Treasury { get; }
        string Mint { get; }
        string Cluster { get; }

        /// <summary>Confirmed when the transaction succeeded and moved exactly this amount from the payer to custody.</summary>
        ChainCheck Verify(string signature, string payer, long amount);

        /// <summary>The wallet's token balance in base units, or 0 when it has no token account.</summary>
        long Balance(string wallet);
    }
}
