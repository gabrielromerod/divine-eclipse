using Divine.Core;

namespace Divine.Api.Composition
{
    /// <summary>Holds the real chain adapters, or nothing when the server runs on the simulated wallet.</summary>
    public sealed class ChainGate
    {
        public ChainGate(IChainPayments? chain, IChainPayouts? payouts = null) { Chain = chain; Payouts = payouts; }
        public IChainPayments? Chain { get; }

        /// <summary>Sends winnings and refunds. Null when no custody key is configured: they are then only queued.</summary>
        public IChainPayouts? Payouts { get; }

        public bool Pays(string wallet) => Chain != null && Divine.Solana.SolanaSignatureVerifier.IsAddress(wallet);
    }
}
