namespace Divine.Core
{
    /// <summary>
    /// Port that checks a wallet's signature over a login message. Simulated for now.
    /// The real adapter will verify an ed25519 signature made by a Solana wallet.
    /// </summary>
    public interface ISignatureVerifier
    {
        bool Verify(string wallet, string message, string signature);
    }
}
