using System;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Net;

namespace DivineEclipse.Experience
{
    // These commands never assume that sending a packet credits a wallet.
    // All money readouts follow a new ledger row or an authoritative snapshot.
    public sealed partial class PlayerJourney
    {
        public Objective Objective(string id)=>Match.Contracts.Find(c=>c.id==id);
        public bool CanAct=>Flow.Here==Page.Match&&Match.Playing&&!Match.Disconnected&&
            !Match.Eliminated&&!Match.Abandoned&&!processing;
        public bool Guided=>host is MockBackend mock&&mock.Guided;
        public long ForgeDue {get;private set;}
        public bool Forging=>ForgeDue!=0;
        public long OfferRemaining(Objective c)=>Math.Max(0,Math.Min(c.expiresAt,c.proposalUntil)-Now);
        public bool OfferOpen(Objective c)=>c!=null&&c.proposal?.Count>0&&c.lockedSplit?.Count==0&&
            (!Guided||OfferRemaining(c)>0);
        public bool OpenObjective(Objective c)=>c!=null&&c.state=="Active"&&Now<c.expiresAt;
        public string ForgeError(long price)
        {
            if(!CanAct||Forging)return "WRONG_STATE";
            if(Match.World?.atShop!=true)return "NOT_AT_SHOP";
            if(price<=0||!Rules.shop.Any(row=>row.price==price))return "BAD_REQUEST";
            if(price>Match.Earnings)return "BALANCE_SHORT";
            return Match.Armor>Rules.maxArmor-price?"CAP_REACHED":null;
        }
        public void Buy(long price)
        {
            string reason=ForgeError(price);
            if(reason!=null){Alert?.Invoke(reason);return;}
            if(Guided&&Rules.forgeSeconds>0)
            {
                ForgeDue=Now+Rules.forgeSeconds;forgePrice=price;
                forgeStart=Preview?.Tick??0;
                return;
            }
            Purchase(price);
        }
        int forgeStart;
        internal PreviewStage Preview=>(host as MockBackend)?.Stage;
        string request;
        long forgePrice,pendingPrice;
        int atSeq;
        void Purchase(long price)
        {
            if(request==null||pendingPrice!=price||atSeq!=Match.Sequence)
            {
                request=Guid.NewGuid().ToString("N");
                pendingPrice=price;atSeq=Match.Sequence;
            }
            host.ForgeStart(request,price);
        }
        public void Interrupt()
        {
            if(!Forging)return;
            ForgeDue=0;Alert?.Invoke("forge.interrupt");
        }
        void Channel()
        {
            if(!Forging)return;
            if(!CanAct||Match.World?.atShop!=true||Preview?.DamageStamp>forgeStart){Interrupt();return;}
            if(Preview!=null?Preview.Tick-forgeStart<Rules.forgeSeconds*Divine.Combat.MatchCombat.StepsPerSecond:Now<ForgeDue)return;
            ForgeDue=0;
            string reason=ForgeError(forgePrice);
            if(reason==null)Purchase(forgePrice);
            else Alert?.Invoke(reason);
        }
        public void AcceptObjective(string id)
        {
            var c=Objective(id);
            if(!CanAct||!OpenObjective(c)){Alert?.Invoke("WRONG_STATE");return;}
            if(c.accepted.Contains(Account.wallet))return;
            host.ContractAccept(id);
        }
        public bool ValidSplit(Objective c,Dictionary<string,int> shares)
            =>OpenObjective(c)&&c.kind=="DivineAlliance"&&c.lockedSplit.Count==0&&shares!=null&&
                shares.Count>1&&shares.ContainsKey(Account.wallet)&&
                shares.All(s=>s.Value>0&&s.Value<=90&&s.Value%10==0&&c.accepted.Contains(s.Key))&&
                shares.Values.Sum()==100;
        public void Propose(string id,Dictionary<string,int> shares)
        {
            var c=Objective(id);
            if(!CanAct||!ValidSplit(c,shares)){Alert?.Invoke("SPLIT_INVALID");return;}
            host.CoopPropose(id,new Dictionary<string,int>(shares));
        }
        public void Respond(string id,bool agree)
        {
            var c=Objective(id);
            if(!CanAct||!OpenObjective(c)||!OfferOpen(c)||!c.proposal.ContainsKey(Account.wallet))
            {Alert?.Invoke("WRONG_STATE");return;}
            host.CoopRespond(id,agree);
        }
        public string HeroFor(string wallet)=>Match.Roster.FirstOrDefault(p=>p.wallet==wallet)?.champion;
        public async System.Threading.Tasks.Task Abandon()
        {
            if(!CanAct)return;
            int visit=Flow.Visit;
            string id=Match.Id;
            var review=DepartureReview.Abandon(ExitEstimate);
            gear=review.protectedArmor;held=review.pickups;
            string failed=null;
            processing=true;
            try
            {
                host.Input(default);
                await host.Leave(id,review);
                if(!disposed&&Flow.Visit==visit&&Match.Abandoned)ExplainExit();
            }
            catch(Exception e){failed=Code(e);}
            finally{processing=false;}
            if(failed!=null&&!disposed&&Flow.Visit==visit&&Match.Id==id)Alert?.Invoke(failed);
        }
        public event Action<Activity> Posted;
        int lastActivity=-1;
        string monitoring;
        void Monitor()
        {
            if(Account==null||Match.Id==null)return;
            if(monitoring!=Match.Id)
            {
                monitoring=Match.Id;lastActivity=Account.activity.Count;request=null;ForgeDue=0;
            }
            while(lastActivity>=0&&lastActivity<Account.activity.Count)
            {
                var row=Account.activity[lastActivity++];
                if(row.matchId!=monitoring)continue;
                if(row.type=="armorBuy")request=null;
                if(Flow.Here==Page.Match)Posted?.Invoke(row);
            }
            Channel();
        }
    }
}
