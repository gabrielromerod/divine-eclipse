using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Combat;
using Divine.Core;
using DivineEclipse.Arena;
using DivineEclipse.Net;

namespace DivineEclipse.Experience
{
    public sealed partial class MockBackend
    {
        int ActivityIndex, nextSave, lastAttack, lastFrame;
        GroundPoint lastMove;
        long lastEvent;
        readonly Dictionary<string,long> proposed=new Dictionary<string,long>();
        void ResetClocks()
        {
            lastEvent=ActivityIndex=nextSave=0;lastAttack=-100;lastFrame=-1;lastMove=default;
            proposed.Clear();Stage=null;
        }
        int TargetTick(RunJournal journal)
        {
            long elapsed=clock()-(journal.startedMs>0?journal.startedMs:journal.paidAt*1000);
            return (int)Math.Clamp(elapsed*MatchCombat.StepsPerSecond/1000,0,
                (long)(Rules.combatEndSeconds+Rules.suddenDeathSeconds+3)*MatchCombat.StepsPerSecond);
        }
        void Restore()
        {
            Current.Id=run.Entry.Id;
            foreach(var o in run.Journal.inputs)
            {
                if(o.kind=="Input")lastMove=o.point;
                if(o.kind=="Attack")lastAttack=o.tick;
                if(o.kind=="CoopPropose")proposed[o.id]=run.Journal.paidAt+o.tick/MatchCombat.StepsPerSecond;
            }
            run.AdvanceTo(Now,TargetTick(run.Journal));
            if(run.Finished)Finish();
            else {Sync();Checkpoint();}
        }
        public void Step(float seconds)
        {
            if(User==null)return;
            if(run==null){TryFill();return;}
            if(!run.Journal.paid&&Now<run.Game.PhaseEndsAt)return;
            var target=TargetTick(run.Journal);
            if(run.Journal.paid&&target<=run.Journal.tick)return;
            PrepareFrame(target);
            if(run.Finished){Finish();return;}
            if(Current.Disconnected)return;
            if(target>=lastFrame+3||run.Statement.Seq!=Current.Sequence)
            {
                var before=Current.Phase;
                var alive=!Current.Eliminated;
                Sync();
                if(before!=Current.Phase||alive==Current.Eliminated)Changed?.Invoke();
            }
            if(target>=nextSave){Checkpoint();nextSave=target+MatchCombat.StepsPerSecond*2;}
        }
        void Sync()
        {
            run.ReadLedger();
            var game=run.Game;
            var who=User.wallet;
            var model=Current;
            lastFrame=run.Journal.tick;
            model.Transition(EffectivePhase(Enum.Parse<Phase>(game.State.ToString())),true);
            model.EndsAt=game.PhaseEndsAt;
            model.StartedAt=run.Journal.paidAt;
            model.Roster=Players();
            if(model.Draft==null||model.Phase==Phase.Funding)model.Draft=Draft();
            model.Sequence=run.Statement.Seq;
            while(ActivityIndex<run.Statement.Rows.Count)
                User.Record(run.Statement.Rows[ActivityIndex++]);
            User.balance=run.Bank.WalletBalance(who);
            model.Earnings=run.Ledger.Balance(Accounts.Earnings(who));
            model.Armor=run.Ledger.Balance(Accounts.Armor(who));
            if(run.Fight==null)return;
            model.Simulation=run.Fight.Game;
            model.Abandoned=run.Journal.abandoned;
            if(model.Abandoned&&!run.Finished)model.Preserved=run.Ledger.Balance(Accounts.Returned(who));
            if(model.ExitPlace==0)model.ExitPlace=run.ExitPlace;
            model.Eliminated=!game.Alive.Contains(who)&&!model.Abandoned;
            model.Pieces=run.Fight.ArmorLeft(who);
            if(model.Simulation.Armor.Length!=model.Simulation.Units.Length)
                model.Simulation.Armor=new int[model.Simulation.Units.Length];
            for(int i=0;i<model.Roster.Length;i++)
                model.Simulation.Armor[i]=run.Fight.ArmorLeft(model.Roster[i].wallet).Count(n=>n>0);
            model.World=ProjectWorld(run);
            model.Contracts=game.Objectives.ContractsFor(who).Select(c=>new Objective {
                id=c.Id,kind=c.Kind.ToString(),reward=c.Reward,recipient=c.Recipient,state=c.State.ToString(),
                issuedAt=c.IssuedAt,expiresAt=c.ExpiresAt,accepted=c.Accepted.ToArray(),paid=c.Paid,ticksPaid=c.TicksPaid,
                agreed=c.Agreed.ToArray(),lockedSplit=c.LockedSplit,proposal=c.Proposal,
                proposalUntil=proposed.TryGetValue(c.Id,out var start)?start+Rules.negotiationSeconds:0
            }).ToList();
            ExtendWorld(model);
            foreach(var e in run.Fight.Since(lastEvent))
            {
                model.Notice(new EventRow{n=e.N,kind=e.Kind,slot=e.Slot,unit=e.Unit,other=e.Other,amount=e.Amount,x=e.X,z=e.Z});
                lastEvent=e.N;
            }
        }
        static WorldRow ProjectWorld(MatchRun run)
        {
            var f=run.Fight;
            var map=f.World.Map;
            var o=run.Game.Objectives;
            bool Open(ContractKind k)=>o.Contracts.Any(c=>c.Kind==k&&c.State==ContractState.Active);
            SpotRow Spot(WorldMap.Spot site)=>new SpotRow{x=site?.Point.x??0,z=site?.Point.z??0,r=site?.Radius??0};
            var lost=Spot(map.LostRelic);lost.active=Open(ContractKind.LostRelic);
            return new WorldRow{
                altars=map.Altars.Select(Spot).ToArray(),sanctuaries=map.Sanctuaries.Select(Spot).ToArray(),
                shops=map.Shops.Select(s=>{var v=Spot(s);v.r+=3;return v;}).ToArray(),
                atShop=f.Game.Player.Alive&&map.NearShop(f.Game.Player.position),
                lostRelic=lost,altarOpen=Open(ContractKind.AltarOfFaith),
                caches=o.Caches.Select((c,i)=>new CacheRow{id=c.Id,x=map.Caches[i].Point.x,z=map.Caches[i].Point.z,
                    value=c.Value,taken=c.TakenBy!=null,mine=c.TakenBy==run.Wallet}).ToArray(),
                relic=new RelicRow{x=map.Relic.Point.x,z=map.Relic.Point.z,r=map.Relic.Radius,
                    progress=o.RelicProgress,state=o.RelicState.ToString(),fund=o.RelicFund},
                loot=o.Loot.Where(d=>d.State==LootState.Carried||d.State==LootState.OnMap&&f.World.IsVisible(d)).Select(d=>{
                    bool carried=d.State==LootState.Carried;
                    GroundPoint p=carried?f.Game.Units[f.IndexOf(d.Carrier)].position:map.LootAt(d.Id)??default;
                    return new LootRow{id=d.Id,x=p.x,z=p.z,carried=carried,mine=d.Carrier==run.Wallet};
                }).ToArray(),
                carrying=o.Loot.Count(d=>d.Carrier==run.Wallet&&d.State==LootState.Carried)
            };
        }
        void Finish()
        {
            Require(run.Finished&&run.Ledger.Closed,"LEDGER_OPEN");
            Sync();
            var game=run.Game;
            var receipt=run.Statement.Receipt(game.FinalStandings.ToArray(),game.Result.Payouts,game.State.ToString(),run.Bank.NowSeconds);
            receipt.SetPlaces(User.wallet,receipt.standings.Select(game.PlaceOf).ToArray());
            receipt.heroes=receipt.standings.Select(w=>run.Entry.Draws[w].Champion).ToArray();
            receipt.champion=run.Entry.Draws[User.wallet].Champion;
            receipt.pantheon=run.Entry.Draws[User.wallet].Pantheon;
            receipt.reason=run.Journal.abandoned?"ABANDONED":run.Journal.reason;
            if(receipt.standings.Length>0) receipt.winnerPantheon=run.Entry.Draws[receipt.standings[0]].Pantheon;
            if(!User.history.Any(r=>r.id==receipt.id))
            {
                User.history.Insert(0,receipt);
                if(receipt.place==1)User.wins++;
            }
            Current.Disconnected=false;Current.Result=receipt;User.pendingResult=receipt.id;
            run=null;User.run=null;User.openMatchId=null;
            Save();
        }
        void Send(Order order)
        {
            if(run==null||!Current.Playing||Current.Disconnected||Current.Abandoned||Current.Eliminated)return;
            try
            {
                run.Post(order);
                if(order.kind=="CoopPropose") proposed[order.id]=Now;
                if(order.kind!="Input"&&order.kind!="Attack"&&order.kind!="Ability"){Sync();Save();}
            }
            catch(InvalidOperationException ex){Error?.Invoke(ex.Message);}
        }
        public void Input(GroundPoint movement)
        {
            if(Current.Disconnected||lastMove.Distance(movement)<0.001f)return;
            lastMove=movement;Send(new Order{kind="Input",point=movement});
        }
        public void Attack(GroundPoint aim)
        {
            if(run==null||run.Journal.tick-lastAttack<3)return;
            lastAttack=run.Journal.tick;Send(new Order{kind="Attack",point=aim});
        }
        public void Ability(int slot,GroundPoint aim,bool assist)=>Send(new Order{kind="Ability",slot=slot,point=aim,flag=assist});
        public void ForgeStart(string purchaseId,long amount)=>Send(new Order{kind="ForgeStart",id=purchaseId,amount=amount});
        public void ForgeCancel(){Error?.Invoke("UNSUPPORTED");}
        public void ContractAccept(string contractId)
        {
            if(Stage?.job!=null&&Stage.job.id==contractId){Stage.AcceptJob();Sync();return;}
            Send(new Order{kind="ContractAccept",id=contractId});
        }
        public void CoopPropose(string id,Dictionary<string,int> shares)=>Send(new Order{
            kind="CoopPropose",id=id,keys=shares.Keys.ToArray(),shares=shares.Values.ToArray()});
        public void CoopRespond(string id,bool agree)=>Send(new Order{kind="CoopRespond",id=id,flag=agree});

        public void Force(Scenario scenario)
        {
            Scenario=scenario;
            if(run!=null)
            {
                if(scenario==Scenario.Cancelled)
                {
                    run.Journal.reason="SERVER_FAILURE";run.Game.Cancel();Finish();return;
                }
                if(scenario==Scenario.Disconnect||scenario==Scenario.ResumeExpired)
                {
                    if(!Current.Disconnected&&Current.Playing&&!Current.Eliminated)Input(default);
                    Current.Disconnected=true;
                }
                if(scenario==Scenario.Reconnected||scenario==Scenario.Normal){Current.Disconnected=false;Sync();}
                if(scenario==Scenario.Abandonment)Send(new Order{kind="Leave"});
                if(scenario==Scenario.Duplicate&&run.Ledger.Events.Count>0)
                {
                    var item=run.Ledger.Events.Last();
                    Require(run.Ledger.Apply(item).Status==ApplyStatus.Duplicate,"DUPLICATE_UNSAFE");
                    run.Statement.Apply(run.Statement.Seq,item.EventId,item.Type,item.Entries,Now);
                }
            }
            Changed?.Invoke();
        }
    }
}
