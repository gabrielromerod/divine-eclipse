using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Composition
{
    /// <summary>Runs the payout queue every few seconds while the server is up, when a custody key is configured.</summary>
    public sealed class PayoutWorker : BackgroundService
    {
        private readonly ChainGate _gate;
        private readonly ChainTransferLog _transfers;
        private readonly IClock _clock;
        private readonly ILogger<PayoutWorker> _log;

        public PayoutWorker(ChainGate gate, ChainTransferLog transfers, IClock clock, ILogger<PayoutWorker> log)
        {
            _gate = gate; _transfers = transfers; _clock = clock; _log = log;
        }

        protected override async Task ExecuteAsync(CancellationToken stop)
        {
            if (_gate.Payouts == null) return;
            _log.LogInformation("Paying winnings and refunds from {Address}", _gate.Payouts.Address);
            var runner = new PayoutRunner(_transfers, _gate.Payouts, () => _clock.NowSeconds);
            while (!stop.IsCancellationRequested)
            {
                try { await Task.Run(runner.Run, stop); }
                catch (Exception e) when (e is not OperationCanceledException) { _log.LogWarning("Payout pass failed: {Message}", e.Message); }
                try { await Task.Delay(TimeSpan.FromSeconds(5), stop); } catch (OperationCanceledException) { }
            }
        }
    }
}
