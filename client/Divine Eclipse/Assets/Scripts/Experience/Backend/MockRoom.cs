using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Divine.Core;
using DivineEclipse.Net;

namespace DivineEclipse.Experience
{
    public sealed partial class MockBackend
    {
        public async Task<QueueReply> Queue(long stake,bool fillBots,long[] pieces=null)
        {
            await Wait();
            Require(User!=null&&User.tutorial,"TUTORIAL_REQUIRED");
            Require(!User.queued&&run==null,"ALREADY_IN_MATCH");
            Require(stake>=0&&stake<=Rules.maxEntryStake,"STAKE_OUT_OF_RANGE");
            Require(User.balance>=stake+Rules.ticket,"BALANCE_SHORT");
            User.queued=true;User.queuedAt=Now;User.queueStake=stake;
            Current=new MatchModel();
            if(fillBots&&Scenario!=Scenario.QueueTimeout)Fill();
            Save();return new QueueReply{status=run==null?"queued":"matched",matchId=User.openMatchId};
        }
        void TryFill()
        {
            if(User==null||!User.queued)return;
            var waited=Now-User.queuedAt;
            if(Scenario==Scenario.QueueTimeout||Rules.botFillSeconds==0)
            {
                if(waited>=Rules.queueTimeout){User.queued=false;Save();Error?.Invoke("QUEUE_TIMEOUT");}
                return;
            }
            if(waited<Rules.botFillSeconds)return;
            Fill(User.queuedAt+Rules.botFillSeconds);
            Step(0);Save();
        }
        void Fill(long? scheduled=null)
        {
            User.serial++;
            User.run=new RunJournal{id="m"+User.serial,seed=User.serial,created=scheduled??Now,
                revision=data.revision,before=User.balance,stake=User.queueStake};
            run=MatchRun.Start(data,User.wallet,User.run,Rules);
            User.queued=false;User.openMatchId=run.Entry.Id;
            Current=new MatchModel{Id=run.Entry.Id};
            ResetClocks();
            if(Scenario==Scenario.ChampionTaken)
            {
                string bot=run.Game.Roster[1];
                run.Entry.Picks.Pick(bot,run.Entry.Draws[bot].Champion);
            }
            Sync();
        }
        public async Task LeaveQueue()
        {
            await Wait();Require(User.queued,"NOT_QUEUED");User.queued=false;Save();
        }
        void Check(string id)
        {
            Require(run!=null&&id==run.Entry.Id,"NOT_FOUND");
        }
        void Funding(string id){Check(id);Require(run.Game.State==MatchState.Funding,"WRONG_STATE");}
        public async Task<MatchReply> Match(string id)
        {
            await Wait();Check(id);return new MatchReply{id=id,state=run.Game.State.ToString(),players=Players(),phaseEndsAt=run.Game.PhaseEndsAt};
        }
        PlayerRow[] Players()=>run.Game.Roster.Select(w=>new PlayerRow{wallet=w,champion=run.Entry.Draws[w].Champion,
            pantheon=run.Entry.Draws[w].Pantheon,paid=run.Game.Paid.Contains(w),alive=run.Game.Alive.Contains(w),stake=run.Game.StakeOf(w)}).ToArray();
        ChampionsReply Draft()
        {
            var p=run.Entry.Picks;
            return new ChampionsReply{open=run.Game.State==MatchState.Funding,state=run.Game.State.ToString(),
                mine=new MyChampion{champion=run.Entry.Draws[User.wallet].Champion,locked=p.IsLocked(User.wallet)},
                champions=ChampionDraw.Roster.Select(x=>new ChampionRow{champion=x.Champion,pantheon=x.Pantheon,
                    takenBy=p.LockedBy(x.Pantheon) is string owner&&owner!=User.wallet?owner:null,
                    mine=p.HolderOf(x.Champion)==User.wallet,pantheonMine=run.Entry.Draws[User.wallet].Pantheon==x.Pantheon}).ToArray()};
        }
        public async Task<ChampionsReply> Champions(string id){await Wait();Check(id);return Current.Draft=Draft();}
        public async Task<ChampionsReply> Pick(string id,string champion)
        {
            await Wait();Funding(id);
            Require(Scenario!=Scenario.ChampionTaken,"CHAMPION_TAKEN");
            run.Pick(champion);Sync();Save();return Current.Draft;
        }
        public async Task<ArmorReply> Armor(string id)
        {
            await Wait();Funding(id);
            var draw=run.Entry.Draws[User.wallet];
            var worn=run.Game.PiecesOf(User.wallet);
            var tiers=ArmorTiers.Values.ToArray();
            return new ArmorReply{champion=draw.Champion,pantheon=draw.Pantheon,
                ticket=Rules.ticket,cap=Rules.maxEntryStake,stake=run.Game.StakeOf(User.wallet),
                paid=run.Game.Paid.Contains(User.wallet),
                slots=Enum.GetValues(typeof(ArmorPiece)).Cast<ArmorPiece>().Select(piece=>new SlotRow{
                    piece=piece.ToString(),chosen=Array.IndexOf(tiers,worn[(int)piece]),
                    options=tiers.Select((value,tier)=>new ItemOption{
                        id=draw.Pantheon.ToLowerInvariant()+"-"+piece.ToString().ToLowerInvariant()+"-t"+tier,
                        tier=tier,value=value,durability=ArmorCurve.Durability(value)}).ToArray()
                }).ToArray()};
        }
        public async Task<ArmorReply> SetLoadout(string id,long[] pieces)
        {
            await Wait();Funding(id);
            var choice=pieces?.ToArray();
            run.Game.SetLoadout(User.wallet,choice);
            run.Journal.pieces=choice;
            // The starting quote also seeds the bots on room creation. Keep it
            // for replay and let the server rules apply only our own new pieces.
            run.Journal.reference=null;
            Sync();Save();
            return await Armor(id);
        }
        public async Task<IntentReply> PaymentIntent(string id)
        {
            await Wait();Funding(id);
            if(string.IsNullOrEmpty(run.Journal.reference))run.Journal.reference=Guid.NewGuid().ToString("N");
            Checkpoint();
            long amount=run.Game.StakeOf(User.wallet);
            return new IntentReply{reference=run.Journal.reference,ticket=Rules.ticket,stake=amount,
                amount=Rules.ticket+amount,deadline=run.Game.PhaseEndsAt};
        }
        public async Task<PayReply> PaymentConfirm(string id,string reference)
        {
            await Wait(3);Check(id);
            Require(!string.IsNullOrEmpty(run.Journal.reference),"PAYMENT_NOT_FOUND");
            Require(reference==run.Journal.reference,"PAYMENT_MISMATCH");
            if(run.Journal.paid)return new PayReply{payment="AlreadyCollected",state=run.Game.State.ToString()};
            Require(Scenario!=Scenario.PaymentRejected,"PAYMENT_REJECTED");
            if(Scenario==Scenario.PaymentExpired||Now>=run.Game.PhaseEndsAt)
            {
                run.Journal.reason="PAYMENT_EXPIRED";run.Game.Cancel();Finish();
                throw new InvalidOperationException("PAYMENT_EXPIRED");
            }
            run.Journal.startedMs=clock();run.Pay(Now);BeginChapter();Sync();Save();
            return new PayReply{payment="Collected",state="Preparation"};
        }
        public async Task Leave(string id,DepartureReview review=null)
        {
            await Wait();Check(id);
            // Only local fixture replays and guided expiry call this overload without a human review.
            if(review!=null&& !run.Journal.paid)Require(review.kind=="cancel","EXIT_CHANGED");
            if(!run.Journal.paid){run.Journal.reason="CANCELLED";run.Game.Cancel();Finish();return;}
            // A disconnect can leave the client one snapshot behind the fight.
            // Resolve a combat loss before applying any explicit leave.
            if(!run.Game.Alive.Contains(User.wallet))
            {
                Current.Disconnected=false;
                Sync();
                return;
            }
            if(Current.Eliminated||Current.Abandoned)return;
            if(review!=null)
            {
                Sync();
                long intact=Math.Min(Current.Armor,run.Game.StakeOf(User.wallet));
                Require(review.kind=="abandon"&&review.protectedArmor==intact&&
                    review.loss==Current.Earnings+Current.Armor-intact&&review.ticket==Rules.ticket&&
                    review.pickups==Current.World.carrying,"EXIT_CHANGED");
            }
            run.Post(new Order{kind="Leave"});Sync();Save();
        }
        public async Task Resume(string id,int lastSeq)
        {
            await Wait();Check(id);
            Require(Scenario!=Scenario.ResumeExpired&&!Current.Abandoned,"RESUME_EXPIRED");
            Current.Disconnected=false;Sync();Changed?.Invoke();
        }
        public void Detach(){Checkpoint();}
        public async Task<List<Receipt>> History(){await Wait();return User.history;}
        public async Task<Receipt> Result(string id)
        {
            await Wait();return User.history.Find(r=>r.id==id)??throw new InvalidOperationException("NOT_ENDED");
        }
        public async Task<Receipt> Settlement(string id)
        {
            await Wait(2);
            Require(Scenario!=Scenario.SettlementDelayed,"NOT_SETTLED");
            if(Scenario==Scenario.SettlementFailed){Scenario=Scenario.Normal;throw new InvalidOperationException("SETTLEMENT_FAILED");}
            return await Result(id);
        }
        public async Task<List<Activity>> Ledger(string id,int after)
        {
            await Wait();return User.activity.Where(a=>(id==null||a.matchId==id)&&(after<1||a.seq>after)).ToList();
        }
        public async Task<PantheonRow[]> Rankings()
        {
            await Wait();
            return User.history.Where(h=>h.place==1).GroupBy(h=>h.winnerPantheon)
                .Select(g=>new PantheonRow{pantheon=g.Key,wins=g.Count()}).OrderByDescending(x=>x.wins).ToArray();
        }
    }
}
