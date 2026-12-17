using System.Text.Json;
using Divine.Api.Chain;
using Divine.Api.Composition;
using Divine.Api.Http;
using Divine.Core;
using Divine.Persistence;

namespace Divine.MatchLab
{
    internal sealed class LabEvidence(FundedLab lab,BotFunds funds,MatchDirector director,IClock clock,
        SqliteDatabase db,ICustodyPort custody,ProofStore proofs,ProofView views,ChainTransferLog transfers)
        : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stop)
        {
            using var tick=new PeriodicTimer(TimeSpan.FromSeconds(1));
            bool seeded=false;
            while(await tick.WaitForNextTickAsync(stop))
            {
                if(lab.Bots&&!seeded){
                    if(funds.Candidates(4).Count<4)continue;
                    FundedLab.Seed(director,clock,db,custody,proofs,funds,lab);
                    seeded=true;
                }
                var proof=proofs.Get("m1");
                if(proof==null||!proof.Terminal)continue;
                var report=director.Run(()=>
                {
                    var e=director.Get("m1");
                    var payouts=transfers.Room(e.Id);
                    return JsonSerializer.Serialize(new {
                        mode=e.Mode,difficulty=lab.Difficulty,bots=lab.Bots,
                        status=proof.Status,reason=proof.Reason,modeKey=proof.Key,
                        room=MatchViews.Describe(e),ledger=MatchViews.Ledger(e,0),
                        balances=e.Ledger.Snapshot(),receipt=e.Match.Result==null?null:MatchViews.Outcome(e),
                        proof=views.Describe(e.Id,e.Match.Roster[0],0),
                        linked=payouts.Select(t=>new {t.Wallet,t.Amount,t.Status,t.Signature,transferId=$"{t.MatchId}:payout:{t.Wallet}"})
                    },new JsonSerializerOptions(JsonSerializerDefaults.Web){ WriteIndented=true });
                });
                await File.WriteAllTextAsync(lab.Output+".tmp",report,stop);
                File.Move(lab.Output+".tmp",lab.Output);
                return;
            }
        }
    }
}
