using System;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Net;

namespace DivineEclipse.Experience
{
    [Serializable] public sealed class Account
    {
        public string wallet,name,country,avatar,openMatchId,pendingResult;
        public long balance,queuedAt,queueStake;
        [NonSerialized] public double testSol;
        [NonSerialized] public StatsReply totals;
        [NonSerialized] public LeaderRow[] leaders;
        [NonSerialized] public CountryTop[] countries;
        public int wins,lesson,serial;
        public bool queued,tutorial,openMatchAbandoned;
        public List<Receipt> history=new List<Receipt>();
        public List<Activity> activity=new List<Activity>();
        public RunJournal run;
        // An exited seat still occupies the room until the other players finish.
        // Preserve its receipt when a refresh changes the room from open to history.
        public void RefreshLobby(MeReply row,string mode,long now)
        {
            string previous=openMatchId;
            MergeHistory(row.history,mode);
            queued=row.queued;
            openMatchId=row.openMatchId;
            openMatchAbandoned=!string.IsNullOrEmpty(openMatchId)&&row.openMatchAbandoned;
            if(!queued)queuedAt=0;else if(queuedAt==0)queuedAt=now;
            if(!string.IsNullOrEmpty(previous)&&string.IsNullOrEmpty(openMatchId)&&
                history.Any(r=>r.id==previous&&r.reason=="ABANDONED"))
                pendingResult=previous;
        }
        // Keep detailed proofs during a refresh. Invalidate an outcome superseded by a refund.
        public void MergeHistory(HistoryRow[] summaries,string mode)
        {
            if(summaries==null)return;
            var previous=history.ToDictionary(r=>r.id);
            foreach(var item in summaries)
            {
                if(item.mode!=mode)throw new InvalidOperationException("MODE_MISMATCH");
                if(!previous.TryGetValue(item.id,out var r)||r.state!=item.state||r.payout!=item.payout)
                {
                    if(r?.proof?.anchored==true||r?.state=="Cancelled"&&item.state!="Cancelled")continue;
                    if(r!=null)history.Remove(r);
                    previous[item.id]=r=new Receipt{id=item.id,state=item.state,payout=item.payout,mode=mode,
                        complete=mode=="simulated"};
                    history.Insert(0,r);
                }
                r.place=item.place;
                if(item.endedAt>0)r.time=item.endedAt;
                if(!string.IsNullOrEmpty(item.champion))r.champion=item.champion;
                if(!string.IsNullOrEmpty(item.pantheon))r.pantheon=item.pantheon;
                if(item.abandoned&&r.state!="Cancelled")r.reason="ABANDONED";
            }
            history=history.OrderByDescending(r=>r.time).ToList();
        }
        public void RecordReviewedRefund(Receipt r,string version)
        {
            // A post-close cancellation preserves the original ledger. Only the transfer
            // queue has a new ID. A normal cancellation already has its own refund row.
            if(r.mode!="solana"||r.state!="Cancelled"||r.reason!="SERVER_FAILURE"||r.refund<=0||
               r.proof?.anchored!=true||r.proof.transferId!=r.id+":payout:"+wallet||
               activity.Any(a=>a.matchId==r.id&&a.type=="refund"))return;
            Record(new Activity{eventId=r.proof.transferId,matchId=r.id,type="refund",amount=r.refund,
                actor=wallet,time=r.time,rules_version=version});
        }
        public string DisplayType(Activity row)
        {
            if(row.type is not ("settlement" or "refund"))return row.type;
            var r=history.FirstOrDefault(x=>x.id==row.matchId);
            if(r?.mode!="solana")return row.type;
            if(row.type=="settlement"&&r.state=="Cancelled")return "voided";
            if(r.complete)return row.type;
            return row.type=="settlement"?"provisional":"pendingRefund";
        }
        public void Record(Activity e)
        {
            if(!activity.Any(row=>row.eventId==e.eventId && row.matchId==e.matchId)) activity.Add(e);
        }
    }
    [Serializable] public sealed class Activity
    {
        public string eventId,matchId,type,actor,target,rules_version;
        public int seq,tick;
        public long time,amount;
    }
    [Serializable] public sealed class Receipt
    {
        public string id,state,champion,pantheon,winnerPantheon,reason,transaction;
        [NonSerialized] public ProofReply proof;
        public string mode;
        public string[] standings=Array.Empty<string>(),heroes=Array.Empty<string>();
        public long[] prizes=Array.Empty<long>(),payouts=Array.Empty<long>();
        public int place;
        public int[] places=Array.Empty<int>();
        public int RankAt(int index)=>places!=null&&index<places.Length&&places[index]>0?places[index]:index+1;
        public void SetPlaces(string wallet,int[] ranks)
        {
            if(ranks==null||ranks.Length!=standings.Length)throw new InvalidOperationException("BAD_RESPONSE");
            for(int i=0;i<ranks.Length;i++)
                if(ranks[i]!=i+1&&(i==0||ranks[i]!=ranks[i-1]))
                    throw new InvalidOperationException("BAD_RESPONSE");
            places=ranks;
            int index=Array.IndexOf(standings,wallet);
            place=index<0?0:RankAt(index);
        }
        public long time,price,stake,payout,returned,share,prize,refund,forfeit;
        // Payout is already net of any forfeit. When presenting the deduction
        // on its own line, restore the pre-forfeit credits in the subtotal.
        public long OtherActivity=>payout-refund-returned-prize-share+forfeit;
        public bool complete,breakdown;
        public long Net=>payout-price-stake;
    }
    [Serializable] public sealed class Objective
    {
        public string id,kind,state,recipient;
        public long reward,paid,issuedAt,expiresAt,proposalUntil;
        public int ticksPaid;
        public string[] accepted=Array.Empty<string>(),agreed=Array.Empty<string>();
        [NonSerialized] public Dictionary<string,int> proposal=new Dictionary<string,int>(),lockedSplit=new Dictionary<string,int>();
    }
    public enum Phase { Open, Funding, Delegating, Preparation, Combat, SuddenDeath, Ending, Settling, Settled, Cancelled }
    public sealed class MatchModel
    {
        public string Id,TicketSignature;
        public Phase Phase { get; private set; }
        public long EndsAt, Earnings, Armor, StartedAt;
        public int Sequence, ExitPlace;
        public long? Preserved;
        public long[] Pieces=new long[3];
        public bool Disconnected,Eliminated,Abandoned;
        public PlayerRow[] Roster=Array.Empty<PlayerRow>();
        public ChampionsReply Draft;
        public WorldRow World;
        public SnapshotMessage Snapshot;
        public PracticeSession Simulation;
        public List<Objective> Contracts=new List<Objective>();
        public Receipt Result;
        public readonly Queue<EventRow> Notices=new Queue<EventRow>();
        // Every snapshot in arrival order, so a burst after a stall still fills the interpolation buffer.
        public readonly Queue<SnapshotMessage> Frames=new Queue<SnapshotMessage>();
        public bool Playing=>Phase==Phase.Preparation||Phase==Phase.Combat||Phase==Phase.SuddenDeath;
        public bool Terminal=>Phase==Phase.Settled||Phase==Phase.Cancelled;
        public static bool Allows(Phase a,Phase b)
        {
            if(a==b) return true;
            if(a==Phase.Settled||a==Phase.Cancelled) return false;
            if(b==Phase.Cancelled) return true;
            switch(a)
            {
                case Phase.Open:return b==Phase.Funding;
                case Phase.Funding:return b==Phase.Delegating||b==Phase.Preparation;
                case Phase.Delegating:return b==Phase.Preparation;
                case Phase.Preparation:return b==Phase.Combat;
                case Phase.Combat:return b==Phase.SuddenDeath||b==Phase.Ending;
                case Phase.SuddenDeath:return b==Phase.Ending;
                case Phase.Ending:return b==Phase.Settling||b==Phase.Settled;
                case Phase.Settling:return b==Phase.Settled;
                default:return false;
            }
        }
        public void Transition(Phase value,bool authoritativeSnapshot=false)
        {
            if(!Allows(Phase,value)&&!(authoritativeSnapshot&&!Terminal&&value>Phase))
                throw new InvalidOperationException("WRONG_STATE");
            Phase=value;
        }
        public void InstallResult(Receipt r)
        {
            if(r==null||r.id!=Id||r.state is not ("Settled" or "Cancelled"))
                throw new InvalidOperationException("BAD_RESPONSE");
            ReceiptProof.Protect(Result,r);
            if(Phase==Phase.Settled&&r.state=="Cancelled")
            {
                if(Result?.mode!="solana"||Result.complete||r.proof==null||
                   Result.price>0&&(r.price!=Result.price||r.stake!=Result.stake)||
                   r.refund!=r.price+r.stake||r.payout!=r.refund)
                    throw new InvalidOperationException("WRONG_STATE");
                r.reason="SERVER_FAILURE";
                Phase=Phase.Cancelled;
            }
            else Transition(Enum.Parse<Phase>(r.state),true);
            Result=r;
        }
        public void Notice(EventRow row)
        {
            if(Notices.Count>=32) Notices.Dequeue();
            Notices.Enqueue(row);
        }
    }
    [Serializable] public sealed class RunJournal
    {
        public string id,revision,pick,reference,digest,reason;
        public long created,startedMs,paidAt,before,stake;
        public long[] pieces;
        public int tick,seed;
        public bool paid,abandoned;
        public List<Order> inputs=new List<Order>();
    }
    [Serializable] public sealed class Order
    {
        public string kind,id,other;
        public long amount;
        public int tick,slot;
        public bool flag;
        public GroundPoint point;
        public string[] keys;
        public int[] shares;
    }
}
