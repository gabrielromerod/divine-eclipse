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
                try
                {
                    foreach(var proof in proofs.Due(now))await runner.Step(proof,DateTimeOffset.UtcNow.ToUnixTimeSeconds(),stop);
                    if(now>=_next && config["Wallet"]=="solana"){
                        _next=now+18;
                        var reply=await bridge.Request(new("funds",new("funds","","solana",[])),stop);
                        var treasury=reply.Wallets.First();
                        if(treasury.Wallet!=DevnetBridge.Authority||treasury.Lamports<40_000_000)
                            throw new InvalidDataException("LOW_FEE_RESERVE");
                        bots.Refresh(treasury.Amount,reply.Wallets.Skip(1).Where(w=>w.Lamports>=40_000)
                            .ToDictionary(w=>w.Wallet,w=>w.Amount));
                    }
                }
                catch(Exception) when(!stop.IsCancellationRequested)
                {
                    log.LogWarning("Devnet observation unavailable. New bot seats require current reserve evidence.");
                }
            }
        }
    }
}
