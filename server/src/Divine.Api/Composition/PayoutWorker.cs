using Divine.Api.Chain;
using Divine.Persistence;

namespace Divine.Api.Composition
{
    // Every job, including bot entry, checkpoints and payouts, shares this one sender.
    public sealed class PayoutWorker(IConfiguration config,ProofStore proofs,RollupRunner runner,
        IRollup bridge,BotFunds bots,ILogger<PayoutWorker> log) : BackgroundService
    {
        private long _next;
        protected override async Task ExecuteAsync(CancellationToken stop)
        {
            if(config["Ledger"]!="magicblock")return;
            using var timer=new PeriodicTimer(TimeSpan.FromMilliseconds(200));
            while(await timer.WaitForNextTickAsync(stop))
            {
                long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                if(now>=_next && config["Wallet"]=="solana")await Observe(now,stop);
                try
                {
                    foreach(var proof in proofs.Due(now))
                        await runner.Step(proof,DateTimeOffset.UtcNow.ToUnixTimeSeconds(),stop);
                }
                catch(Exception) when(!stop.IsCancellationRequested)
                {
                    bots.Invalidate();
                    log.LogError("Could not read or persist the proof queue. Rechecking before issuing new tickets.");
                    await Task.Delay(1000,stop);
                }
            }
        }

        private async Task Observe(long now,CancellationToken stop)
        {
            _next=now+18;
            try
            {
                var reply=await bridge.Request(new("funds",new("funds","","solana",[])),stop);
                var treasury=reply.Wallets.First();
                if(treasury.Wallet!=DevnetBridge.Authority)throw new InvalidDataException("TREASURY_MISMATCH");
                bots.Refresh(treasury.Amount,treasury.Lamports,reply.Wallets.Skip(1).Where(w=>w.Lamports>=40_000)
                    .ToDictionary(w=>w.Wallet,w=>w.Amount));
            }
            catch(Exception) when(!stop.IsCancellationRequested)
            {
                bots.Invalidate();
                log.LogWarning("Treasury observation failed. Existing rooms continue verification. New funded tickets are paused.");
            }
        }
    }
}
