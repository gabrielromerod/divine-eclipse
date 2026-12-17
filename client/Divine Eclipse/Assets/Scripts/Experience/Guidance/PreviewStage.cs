using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Combat;
using Divine.Core;
using DivineEclipse.Arena;
using DivineEclipse.Net;

namespace DivineEclipse.Experience
{
    public enum Chapter
    {
        Wallet, Altar, Delivery, Alliance, Explorer, Guardian, ChampionHunt, Loot,
        Forge, Break, Warning, Eclipse, Relic, Forfeit, Expiry, Drop, SuddenDeath,
        Victory, Settlement, Rankings
    }
    // This store deliberately has no path and no saved player. A chapter jump
    // discards its match, commands, account and callback generation together.
    internal sealed class ScratchAccount:IJournalStore
    {
        public Account Read(string wallet)=>new Account{wallet=wallet,name=Words.T("guide.traveler"),avatar="Zeus",country="PE",tutorial=true};
        public void Save(Account account){}
    }
    public sealed partial class MatchRun
    {
        internal void FinishLesson()=>director.Complete(Entry);
    }
    internal sealed class PreviewStage
    {
        const int Hz=MatchCombat.StepsPerSecond;
        readonly RuleSet rules;
        readonly MatchRun run;
        readonly Chapter chapter;
        public Chapter Chapter=>chapter;
        public int Tick=>run.Journal.tick;
        public int StartTick {get;private set;}
        public float Seconds=>(Tick-StartTick)/(float)Hz;
        public float Hold {get;private set;}
        public bool PickedUp {get;private set;}
        public bool Interrupted {get;private set;}
        public bool Complete {get;private set;}
        public bool Personal=>job!=null;
        public int Impacts {get;private set;}
        public long DamageStamp {get;private set;}
        public int FinalAt {get;private set;}=-1;
        public GroundPoint Target {get;private set;}
        public Objective job;
        public Contract offer;
        public string Partner=>run.Game.Roster[1];
        public string Hero=>run.Wallet;
        PracticeSession arena=>run.Fight.Game;
        WorldMap sites=>run.Fight.World.Map;
        Divine.Core.Match room=>run.Game;
        Objectives objectives=>room.Objectives;
        Fighter player=>arena.Player;
        Fighter rival=>arena.Units[1];
        bool sent,injured,credited;
        int consecutive;
        public bool Near(float meters)=>player.position.Distance(Target)<=meters;
        public PreviewStage(MatchRun run,Chapter chapter,RuleSet rules)
        {
            this.run=run;this.rules=rules;this.chapter=chapter;
            // Every actor in a staged scene has explicit commands. A regular
            // paid match always uses the original MatchCombat loop and bot brains.
            for(int i=0;i<arena.Population;i++)arena.Humans.Add(i);
            int at=chapter switch{
                Chapter.Warning=>(int)(rules.terrain.eventInterval-rules.warningSeconds-1),
                Chapter.Eclipse=>(int)(rules.terrain.minutes[3]*60),
                Chapter.Loot=>rules.waveSeconds,
                Chapter.Drop or Chapter.Break or Chapter.ChampionHunt or Chapter.Victory or Chapter.Settlement
                    or Chapter.Rankings=>rules.preparationSeconds+1,
                Chapter.Relic=>rules.relicAt,
                Chapter.SuddenDeath=>rules.combatEndSeconds-4,
                _=>0
            };
            if(at>0)
            {
                StartTick=run.Journal.tick=at*Hz;
                run.Bank.NowSeconds=run.Journal.paidAt+at;
                room.Tick();
                for(int i=0;i<StartTick;i++)arena.Clock.Advance();
                run.Journal.startedMs-=at*1000L;
            }
            for(int i=1;i<arena.Population;i++)Put(i,new GroundPoint(27+2*i,-16-2*i));
            var altar=sites.Altars[0].Point;
            var home=sites.Sanctuaries.First(s=>s.Region==0).Point;
            switch(chapter)
            {
                case Chapter.Wallet:
                case Chapter.Altar:
                    offer=objectives.Issue(ContractKind.AltarOfFaith);
                    Put(0,altar-new GroundPoint(0,13));Target=altar;
                    Put(1,altar+new GroundPoint(5,4));break;
                case Chapter.Delivery:
                    offer=objectives.Issue(ContractKind.LostRelic);
                    Target=sites.LostRelic.Point;Put(0,Target-new GroundPoint(9,0));break;
                case Chapter.Alliance:
                    offer=objectives.Issue(ContractKind.DivineAlliance);
                    objectives.Accept(offer.Id,Partner);
                    Target=altar;Put(0,altar-new GroundPoint(0,8));Put(1,altar+new GroundPoint(1,0));break;
                case Chapter.Explorer:
                case Chapter.Guardian:
                case Chapter.ChampionHunt:
                    var rule=rules.contracts.Single(c=>c.kind==chapter.ToString());
                    job=new Objective{id="preview-"+rule.kind,kind=rule.kind,state="Active",recipient=Hero,
                        issuedAt=run.Bank.NowSeconds,expiresAt=run.Bank.NowSeconds+rules.lifetimeSeconds,reward=rule.reward};
                    room.Economy.Record(job.id+":reserve","reserve_contract",
                        new[]{new LedgerEntry(Accounts.Contracts,Accounts.ContractReserve,rule.reward)});
                    Target=chapter==Chapter.Explorer?altar:chapter==Chapter.Guardian?home:new GroundPoint(0,7);
                    Put(0,Target-new GroundPoint(0,chapter==Chapter.Explorer?13:5));
                    if(chapter!=Chapter.Explorer)
                    {
                        Put(1,Target+new GroundPoint(0,1));
                        rival.hp=Math.Min(200,rival.MaxHp);
                    }
                    break;
                case Chapter.Loot:
                    Target=sites.LootAt("l1").Value;
                    Put(0,Target-new GroundPoint(0,7));break;
                case Chapter.Forge:
                    RewardLost();Target=home;Put(0,Target);
                    Put(1,home+new GroundPoint(4,0));break;
                case Chapter.Break:
                    Target=new GroundPoint(1,4);Put(0,new GroundPoint(0,-1));Put(1,Target);
                    objectives.TakeCache(objectives.Caches.First().Id,Partner);break;
                case Chapter.Warning:
                    Target=altar;Put(0,altar-new GroundPoint(0,5));break;
                case Chapter.Eclipse:
                    Target=new GroundPoint(0,21);Put(0,new GroundPoint(0,arena.Clock.Radius+4));break;
                case Chapter.Relic:
                    Target=sites.Relic.Point;Put(0,new GroundPoint(0,-6));Put(1,new GroundPoint(5,0));break;
                case Chapter.Forfeit:
                case Chapter.Expiry:
                    Put(0,altar);SeedExit(Hero);break;
                case Chapter.Drop:
                    objectives.Pickup("l1",Hero);Put(0,new GroundPoint(0,8));player.hp=1;
                    Put(1,new GroundPoint(5,8));break;
                case Chapter.SuddenDeath:
                    Put(0,new GroundPoint(0,2));Put(1,new GroundPoint(1,-2));
                    Put(2,new GroundPoint(-2,0));Put(3,new GroundPoint(2,0));break;
                case Chapter.Victory:
                case Chapter.Settlement:
                case Chapter.Rankings:
                    RewardLost();
                    SeedExit(Partner);room.Abandon(Partner);run.Fight.Remove(Partner);
                    Put(0,new GroundPoint(-4,0));Target=new GroundPoint(2,0);
                    Put(2,Target);arena.Units[2].hp=1;
                    room.Eliminate(room.Roster[3],Hero);run.Fight.Remove(room.Roster[3]);
                    break;
            }
            arena.OnNotice+=Hear;
        }
        void Put(int i,GroundPoint at)
        {
            var u=arena.Units[i];u.position=at;u.direction=(new GroundPoint(0,0)-at).Unit;
            arena.Sample(u,false);
        }
        void SeedExit(string wallet)
        {
            var altar=objectives.Issue(ContractKind.AltarOfFaith);
            objectives.Accept(altar.Id,wallet);
            objectives.AltarTick(altar.Id,wallet,1);
            objectives.TakeCache(objectives.Caches.First().Id,wallet);
        }
        void RewardLost()
        {
            var c=objectives.Issue(ContractKind.LostRelic);
            objectives.Accept(c.Id,Hero);objectives.Complete(c.Id,Hero);
        }
        void Hear(Notice n)
        {
            if(n.kind==Signal.Damage&&n.subject==0&&n.amount>0)
            {
                injured=true;Impacts++;DamageStamp=Tick;
            }
            if(n.kind==Signal.Damage&&n.subject==1&&n.other==0&&n.amount>0)credited=true;
        }
        public void AcceptJob()
        {
            if(job?.state!="Active")return;
            job.accepted=new[]{Hero};
        }
        public void ExpireProposal()
        {
            if(offer?.Proposal.Count>0&&offer.LockedSplit.Count==0)
                objectives.RespondSplit(offer.Id,Partner,false);
        }
        public bool Settling=>FinalAt>=0&&Tick-FinalAt>=Hz;
        public void Advance(int target)
        {
            while(!run.Finished&&Tick<target)
            {
                run.Journal.tick++;
                run.Bank.NowSeconds=run.Journal.paidAt+Tick/Hz;
                if(room.State==MatchState.Ending)
                {
                    if(FinalAt<0)
                    {
                        FinalAt=Tick-1;
                        if(job?.state=="Active")ReleasePersonal();
                    }
                    if(Tick-FinalAt>=Hz*3)run.FinishLesson();
                    continue;
                }
                if(Tick%Hz==0)room.Tick();
                run.Fight.AdvancePreview();
                if(room.State==MatchState.Ending||run.Journal.abandoned||!player.Alive)continue;
                Lesson();
                injured=false;
            }
            run.ReadLedger();
        }
        void ReleasePersonal()
        {
            room.Economy.Record(job.id+":expired","release_reserve",new[]{
                new LedgerEntry(Accounts.ContractReserve,Accounts.Contracts,job.reward)});
            job.state="Expired";
        }
        void Lesson()
        {
            if(Complete)return;
            if(job!=null&&job.state=="Active")
            {
                if(run.Bank.NowSeconds>=job.expiresAt||room.Elapsed>=rules.relicAt)
                {
                    ReleasePersonal();return;
                }
                if(job.accepted.Length==0)return;
                bool earned=chapter==Chapter.Explorer?Near(2):chapter==Chapter.Guardian?Near(4)&&credited:
                    !rival.Alive&&credited;
                if(!earned)return;
                room.Economy.Record(job.id+":earned","credit_contract",new[]{
                    new LedgerEntry(Accounts.ContractReserve,Accounts.Earnings(Hero),job.reward)});
                job.paid=job.reward;job.state="Completed";Complete=true;
                return;
            }
            if(offer!=null&&(offer.State!=ContractState.Active||!offer.Accepted.Contains(Hero)))return;
            switch(chapter)
            {
                case Chapter.Altar:
                case Chapter.Wallet:
                    if(!Near(sites.Altars[0].Radius)){consecutive=0;Hold=0;break;}
                    consecutive++;Hold=(float)consecutive/(Hz*rules.altarSeconds);
                    if(consecutive>=Hz*rules.altarSeconds)
                    {
                        objectives.AltarTick(offer.Id,Hero,offer.TicksPaid+1);
                        consecutive=0;Hold=0;Complete=offer.TicksPaid>=rules.tickCap;
                    }
                    break;
                case Chapter.Delivery:
                    if(!PickedUp&&Near(1.9f))
                    {
                        PickedUp=true;Target=sites.Relic.Point;
                    }
                    else if(PickedUp&&Near(sites.Sanctuaries.First(s=>s.Region==4).Radius))
                    {
                        objectives.Complete(offer.Id,Hero);
                        Complete=true;
                    }
                    break;
                case Chapter.Alliance:
                    if(offer.LockedSplit.Count>0&&Near(sites.Altars[0].Radius)&&
                        rival.position.Distance(Target)<=sites.Altars[0].Radius)
                    {
                        objectives.Complete(offer.Id,Hero);Complete=true;
                    }
                    break;
                case Chapter.Loot:
                    if(!PickedUp&&Near(WorldRules.PickupReach))
                    {
                        objectives.Pickup("l1",Hero);PickedUp=true;
                        Target=sites.Sanctuaries.First(s=>s.Region==0).Point;
                    }
                    else if(PickedUp&&Near(sites.Sanctuaries.First(s=>s.Region==0).Radius))
                    {
                        objectives.Secure("l1",Hero);Complete=true;
                    }
                    break;
                case Chapter.Forge:
                    if(!sent&&Seconds>1.25f){sent=true;run.Fight.Order(Partner,0,player.position,true);}
                    Interrupted=Impacts>0;
                    Complete=run.Ledger.Events.Any(e=>e.Type=="buy_armor");break;
                case Chapter.Break:
                    Complete=run.Ledger.Events.Any(e=>e.Type=="break_armor");break;
                case Chapter.Drop:
                    if(!sent&&Seconds>2){sent=true;run.Fight.Order(Partner,0,player.position,true);}
                    break;
                case Chapter.Warning: Complete=Seconds>rules.warningSeconds+2;break;
                case Chapter.Eclipse: Complete=player.position.Length<arena.Clock.Radius;break;
                case Chapter.Relic:
                    if(objectives.RelicState!=RelicState.Funded)return;
                    if(!sent&&objectives.RelicProgress>=3){sent=true;run.Fight.Order(Partner,0,player.position,true);}
                    if(injured||!Near(sites.Relic.Radius)||
                       arena.Units.Take(arena.Population).Skip(1).Any(u=>u.Alive&&u.position.Distance(Target)<=sites.Relic.Radius))
                    {
                        if(injured&&objectives.RelicProgress>0)Interrupted=true;
                        objectives.InterruptRelic();consecutive=0;break;
                    }
                    if(++consecutive>=Hz)
                    {
                        objectives.CaptureRelic(Hero,1);consecutive=0;
                        Complete=objectives.RelicState==RelicState.Captured;
                    }
                    break;
            }
        }
    }
}

namespace Divine.Combat
{
    public sealed partial class MatchCombat
    {
        // The demo owns the documented previews for the objective and expiry rules.
        // Every cast, hit, shield break and tiebreak still uses the combat implementation.
        internal void AdvancePreview()
        {
            if(_match.State!=Divine.Core.MatchState.Ending)Game.Tick(default);
            if(_match.State==Divine.Core.MatchState.Ending&&_match.Alive.Count>1)SettleTie();
        }
    }
}
