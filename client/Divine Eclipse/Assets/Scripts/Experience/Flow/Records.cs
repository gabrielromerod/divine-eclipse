using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using DivineEclipse.Net;

namespace DivineEclipse.Experience
{
    public sealed class Career
    {
        public readonly int matches,wins;
        public readonly int[] places;
        public readonly string champion,pantheon;
        public readonly long payouts;
        public readonly long? earnings,net;
        public Career(Account user,int size)
        {
            var ranked=user.history.Where(m=>m.state=="Settled"&&
                (m.mode!="solana"||m.complete&&m.proof?.anchored==true)).ToArray();
            matches=ranked.Length;wins=user.wins;
            places=Enumerable.Range(1,size).Select(place=>ranked.Count(m=>m.place==place)).ToArray();
            payouts=ranked.Sum(m=>m.payout);
            // A summary response alone cannot distinguish rewards from returned armor.
            if(ranked.All(m=>m.breakdown))
            {
                net=ranked.Sum(m=>m.Net);
                earnings=ranked.Sum(m=>m.payout-m.returned);
            }
            champion=Favorite(ranked.Select(r=>r.champion));
            pantheon=Favorite(ranked.Select(r=>r.pantheon));
        }
        static string Favorite(IEnumerable<string> rows)=>rows.Where(v=>!string.IsNullOrEmpty(v))
            .GroupBy(v=>v).OrderByDescending(g=>g.Count()).Select(g=>g.Key).FirstOrDefault();
    }
    public sealed partial class PlayerJourney
    {
        public Career Stats {get;private set;}
        public PantheonRow[] Leaders {get;private set;}=Array.Empty<PantheonRow>();
        public string LogMatch {get;private set;}
        public string DetailId {get;private set;}
        public Page ReturnAfterLog {get;private set;}=Page.Home;
        public IEnumerable<Activity> Transactions=>Account.activity.Where(r=>LogMatch==null||r.matchId==LogMatch)
            .Reverse().OrderByDescending(row=>row.time);
        public Task RecordPage(Page target,string id=null)
        {
            if(processing||Account==null)return Task.CompletedTask;
            if(target==Page.Detail)DetailId=id??DetailId;
            if(target==Page.Activity&&Flow.Here!=Page.Activity)
            {
                ReturnAfterLog=Flow.Here;
                LogMatch=Flow.Here==Page.Detail||Flow.Here==Page.Results||Flow.Here==Page.Settlement||
                    Flow.Here==Page.Cancelled?Selected?.id:null;
            }
            Flow.Go(target,PanelState.Loading);
            bool empty=false;
            string match=DetailId;
            return Run(async h=>{
                switch(target)
                {
                    case Page.History:
                        empty=(await h.History()).Count==0;
                        break;
                    case Page.Detail:
                        Selected=await h.Result(match);
                        empty=Selected==null;break;
                    case Page.Activity:
                        if(LogMatch==null)await h.History();
                        await h.Ledger(LogMatch,0);
                        if(DevnetWallet)
                        {
                            foreach(var stub in h.User.history.Where(r=>!r.complete&&
                                (LogMatch==null||r.id==LogMatch)).ToArray())
                            {
                                var detail=await h.Result(stub.id);
                                if(Selected?.id==stub.id)Selected=detail;
                            }
                        }
                        empty=!Transactions.Any();break;
                    case Page.Profile:
                        var history=await h.History();
                        // GET /me omits armor and entry debits. Resolve each missing
                        // receipt once before deriving statistics from the ledger.
                        foreach(var stub in history.ToArray())
                        {
                            if(!stub.breakdown)await h.Result(stub.id);
                            else if(DevnetWallet&&!stub.complete)await h.Proof(stub);
                        }
                        Stats=new Career(h.User,h.Rules.roomSize);
                        empty=Stats.matches==0;break;
                    case Page.Rankings:
                        Leaders=(await h.Rankings()??Array.Empty<PantheonRow>()).OrderByDescending(r=>r.wins)
                            .ThenBy(r=>r.pantheon,StringComparer.Ordinal).ToArray();
                        empty=Leaders.Length==0;break;
                    default:throw new InvalidOperationException("WRONG_STATE");
                }
            },()=>Flow.Show(empty?PanelState.Empty:PanelState.Ready));
        }
        public void LeaveLog()
        {
            var next=ReturnAfterLog;
            if(Selected?.state=="Cancelled"&&next is Page.Results or Page.Settlement)next=Page.Cancelled;
            if(!Flow.Allows(next))next=Page.Home;
            if(next==Page.Detail||next==Page.Wallet||next==Page.History)Go(next);
            else Flow.Go(next);
        }
        public void EditProfile()
        {
            if(Flow.Here==Page.Profile&&!processing)Flow.Go(Page.Setup);
        }
        void ResetRecords()
        {
            Stats=null;Leaders=Array.Empty<PantheonRow>();LogMatch=DetailId=null;
            ReturnAfterLog=Page.Home;monitoring=homeStatus=null;homeQueue=false;ResetEnd();
        }
    }
}
