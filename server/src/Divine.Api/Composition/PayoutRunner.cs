using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Composition
{
    /// <summary>
    /// One pass over the transfer queue. It first settles transfers already sent (paid, failed, or never
    /// landed once their blockhash expired), then prepares and sends the pending ones. A transfer is never
    /// sent again while the chain might still accept an earlier attempt.
    /// </summary>
    public sealed class PayoutRunner
    {
        /// <summary>A blockhash stays valid for about 90 seconds, so after this long an unseen transfer can never land.</summary>
        public const int ExpirySeconds = 150;
        private readonly ChainTransferLog _log;
        private readonly IChainPayouts _chain;
        private readonly Func<long> _now;

        public PayoutRunner(ChainTransferLog log, IChainPayouts chain, Func<long> now)
        {
            _log = log; _chain = chain; _now = now;
        }

        public void Run()
        {
            foreach (Transfer t in _log.Sending()) Settle(t);
            foreach (Transfer t in _log.Due(_now())) Send(t);
        }

        private void Settle(Transfer t)
        {
            switch (_chain.Status(t.Signature))
            {
                case TransferState.Confirmed: _log.MarkPaid(t); break;
                case TransferState.Failed: _log.Retry(t, "The transfer failed on the chain.", _now()); break;
                default:
                    if (_now() - t.SentAt > ExpirySeconds) _log.Retry(t, "The transfer never landed before it expired.", _now());
                    break;
            }
        }

        private void Send(Transfer t)
        {
            try
            {
                PreparedTransfer prepared = _chain.Prepare(t.Wallet, t.Amount);
                _log.MarkSending(t, prepared.Signature, _now()); // recorded first: a crash now is settled by its signature
                if (!_chain.Submit(prepared, out string error)) _log.Retry(t, error, _now());
            }
            catch (Exception e) { _log.Retry(t, e.Message, _now()); }
        }
    }
}
