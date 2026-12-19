using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Composition
{
    /// <summary>Holds the real chain adapters, or nothing when the server runs on the simulated wallet.</summary>
    public sealed class ChainGate
    {
        private WalletLinks? _links;

        public ChainGate(IChainPayments? chain, IChainPayouts? payouts = null) { Chain = chain; Payouts = payouts; }
        public IChainPayments? Chain { get; }

        /// <summary>Sends winnings and refunds. Null when no custody key is configured: they are then only queued.</summary>
        public IChainPayouts? Payouts { get; }

        /// <summary>Where named accounts keep the wallet they linked. Set once at start-up.</summary>
        public ChainGate WithLinks(WalletLinks links) { _links = links; return this; }

        /// <summary>
        /// The Solana address this account pays from and is paid to: its own name when that is an address,
        /// otherwise the wallet it linked. Null means the account uses the simulated bank.
        /// </summary>
        public string? PayAddress(string account)
        {
            if (Chain == null) return null;
            if (Divine.Solana.SolanaSignatureVerifier.IsAddress(account)) return account;
            return _links?.AddressOf(account);
        }

        public bool Pays(string account) => PayAddress(account) != null;
    }
}
