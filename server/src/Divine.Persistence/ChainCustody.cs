using System;
using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>
    /// Custody for players who pay from a real wallet. A ticket is collected only when a confirmed
    /// on-chain payment exists for that match and player, and winnings and refunds are queued as
    /// transfers that the payout runner sends. Simulated wallets, such as the bots, keep using the SQLite bank.
    /// </summary>
    public sealed class ChainCustody : ICustodyPort
    {
        private readonly ICustodyPort _simulated;
        private readonly ChainPaymentLog _log;
        private readonly ChainTransferLog _transfers;
        private readonly IChainPayments _chain;
        private readonly Func<string, string?> _addressOf;

        /// <param name="addressOf">The Solana address an account pays from and is paid to, or null for a simulated account.</param>
        public ChainCustody(ICustodyPort simulated, ChainPaymentLog log, ChainTransferLog transfers, IChainPayments chain, Func<string, string?> addressOf)
        {
            _simulated = simulated; _log = log; _transfers = transfers; _chain = chain; _addressOf = addressOf;
        }

        /// <summary>Accounts whose name is itself a wallet address.</summary>
        public ChainCustody(ICustodyPort simulated, ChainPaymentLog log, ChainTransferLog transfers, IChainPayments chain, Func<string, bool> isChainWallet)
            : this(simulated, log, transfers, chain, player => isChainWallet(player) ? player : null) { }

        public CollectStatus Collect(string matchId, string player, long amount)
        {
            if (_addressOf(player) == null) return _simulated.Collect(matchId, player, amount);
            return _log.Has(matchId, player, amount) ? CollectStatus.Collected : CollectStatus.InsufficientFunds;
        }

        public void Pay(string matchId, string player, long amount)
        {
            string? address = _addressOf(player);
            if (address == null) { _simulated.Pay(matchId, player, amount); return; }
            if (amount > 0) _transfers.Owe(matchId, address, amount);
        }

        public long WalletBalance(string player)
        {
            string? address = _addressOf(player);
            return address != null ? _chain.Balance(address) : _simulated.WalletBalance(player);
        }
    }
}
