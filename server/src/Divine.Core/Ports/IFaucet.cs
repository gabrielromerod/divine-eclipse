namespace Divine.Core
{
    /// <summary>Port that gives a wallet test USDC. The operator console now, a Devnet faucet later.</summary>
    public interface IFaucet
    {
        /// <summary>Credit the wallet and return its new balance. Every grant is recorded.</summary>
        long Grant(string wallet, long amount, string note);
    }
}
