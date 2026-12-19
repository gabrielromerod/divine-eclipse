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
        /// <summary>The Solana wallet this account pays from and is paid in, once linked at the first deposit.</summary>
        public string payWallet;
        [NonSerialized] public StatsReply totals;
        [NonSerialized] public LeaderRow[] leaders;
        [NonSerialized] public CountryTop[] countries;
        public int wins,lesson,serial;
        public bool queued,tutorial;
        public List<Receipt> history=new List<Receipt>();
        public List<Activity> activity=new List<Activity>();
        public RunJournal run;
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
        public string[] standings=Array.Empty<string>(),heroes=Array.Empty<string>();
        public long[] prizes=Array.Empty<long>(),payouts=Array.Empty<long>();
        public int place;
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
        public string Id;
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
