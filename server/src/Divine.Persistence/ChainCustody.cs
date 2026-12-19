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
        private readonly Func<string, bool> _isChainWallet;

        public ChainCustody(ICustodyPort simulated, ChainPaymentLog log, ChainTransferLog transfers, IChainPayments chain, Func<string, bool> isChainWallet)
        {
            _simulated = simulated; _log = log; _transfers = transfers; _chain = chain; _isChainWallet = isChainWallet;
        }

        public CollectStatus Collect(string matchId, string player, long amount)
        {
            if (!_isChainWallet(player)) return _simulated.Collect(matchId, player, amount);
            return _log.Has(matchId, player, amount) ? CollectStatus.Collected : CollectStatus.InsufficientFunds;
        }

        public void Pay(string matchId, string player, long amount)
        {
            if (!_isChainWallet(player)) { _simulated.Pay(matchId, player, amount); return; }
            if (amount > 0) _transfers.Owe(matchId, player, amount);
        }

        public long WalletBalance(string player) =>
            _isChainWallet(player) ? _chain.Balance(player) : _simulated.WalletBalance(player);
    }
}
