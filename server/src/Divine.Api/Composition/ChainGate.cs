using Divine.Core;

namespace Divine.Api.Composition
{
    /// <summary>Holds the real chain adapters, or nothing when the server runs on the simulated wallet.</summary>
    public sealed class ChainGate
    {
        public ChainGate(IChainPayments? chain, IChainPayouts? payouts = null, bool receipts=false) { Chain = chain; Payouts = payouts; Receipts=receipts; }
        public bool Receipts { get; }
        public IChainPayments? Chain { get; }

        /// <summary>Sends winnings and refunds. Null when no custody key is configured: they are then only queued.</summary>
        public IChainPayouts? Payouts { get; }
    }
}
