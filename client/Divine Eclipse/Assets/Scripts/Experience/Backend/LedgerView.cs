using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;

namespace DivineEclipse.Experience
{
    // Turn transfers into a personal statement. Activity rows label the account
    // they concern. Only entry, faucet, refund and settlement affect the wallet.
    public sealed class LedgerView
    {
        readonly string wallet,id,earned,armor,returned,version;
        readonly Dictionary<string,long> prizes=new Dictionary<string,long>();
        readonly HashSet<string> seen=new HashSet<string>();
        public readonly List<Activity> Rows=new List<Activity>();
        public long ProtectedAtExit {get; private set;}
        public long Returned, Share, Forfeit, Price, Stake;
        readonly long ticket;
        long sharedRefund;
        bool distributed;
        public int Seq {get; private set;}
        public LedgerView(string wallet,string id,string version,long ticket=Usdc.Ticket)
        {
            this.wallet=wallet;this.id=id;this.version=version;this.ticket=ticket;
            earned=Accounts.Earnings(wallet);armor=Accounts.Armor(wallet);
            returned=Accounts.Returned(wallet);
        }
        public bool Apply(int seq,string key,string kind,IReadOnlyList<LedgerEntry> entries,long seconds,int tick=0)
        {
            if(seen.Contains(key)) return false;
            if(seq!=Seq+1) throw new InvalidOperationException("SEQUENCE_GAP");
            seen.Add(key);Seq=seq;
            var amounts=new Dictionary<string,long>();
            void Add(string type,long amount)
            {
                if(amount!=0) amounts[type]=(amounts.TryGetValue(type,out long n)?n:0)+amount;
            }
            foreach(var e in entries)
            {
                var n=e.Amount;
                switch(kind)
                {
                    case "join":
                        if(key!=id+":join:"+wallet) break;
                        if(e.To==Accounts.Pot){Price+=n;Add("ticket",-n);}
                        if(e.To==armor){Stake+=n;Add("stake",-n);}
                        break;
                    case "grant_armor": if(e.To==armor) Add("cache",n); break;
                    case "buy_armor": if(e.From==earned) Add("armorBuy",-n); break;
                    case "break_armor":
                        if(e.To==earned) Add("armorBreak",n);
                        if(e.From==armor) Add("armorLost",-n);
                        break;
                    case "forfeit":
                        if(e.From==armor&&e.To==returned)ProtectedAtExit+=n;
                        if(e.To==earned){Share+=n;Add("forfeitShare",n);}
                        if(e.To==Accounts.Forfeit&&(e.From==earned||e.From==armor))
                        {Forfeit+=n;Add("forfeit",-n);}
                        break;
                    case "late_refund":
                        // A confirmed transfer can surface after the funding deadline without a join.
                        if(e.From==Accounts.External&&e.To==returned)
                        {
                            if(n<ticket||Price!=0)throw new InvalidOperationException("BAD_RESPONSE");
                            Price=ticket;Stake=n-ticket;
                            Add("ticket",-ticket);Add("stake",-Stake);Add("refund",n);
                        }
                        break;
                    case "refund_all_abandoned":
                        if(e.From==Accounts.Pot&&e.To==returned)sharedRefund+=n;
                        break;
                    case "settle_distribute":
                        if(e.From==Accounts.Ascension)prizes[e.To]=n;
                        if(e.To==earned)Add(e.From==Accounts.Ascension?"prize":"unclaimed",n);
                        break;
                    case "settle_payout":
                        distributed=true;
                        if(e.From==returned||e.From==armor)Returned+=n;
                        if(e.From==returned||e.From==armor||e.From==earned)Add("settlement",n);
                        break;
                    default:
                        if(e.To==earned) Add(kind switch {
                            "credit_altar_tick"=>"altar","secure_loot"=>"loot","credit_relic"=>"relic",_=>"contract"},n);
                        break;
                }
            }
            if(kind=="cancel"&&Price>0) Add("refund",Price+Stake);
            foreach(var row in amounts)
                Rows.Add(new Activity{type=row.Key,amount=row.Value,time=seconds,seq=seq,
                    eventId=key+(amounts.Count>1?"/"+row.Key:""),matchId=id,actor=wallet,tick=tick,rules_version=version});
            return true;
        }
        public Receipt Receipt(string[] standings,IReadOnlyDictionary<string,long> payouts,string state,long now)
        {
            long Prize(string w)=>prizes.TryGetValue(Accounts.Earnings(w),out var n)?n:0;
            long Paid(string w)=>payouts.TryGetValue(w,out var n)?n:0;
            bool cancelled=state=="Cancelled";
            long payout=Paid(wallet), refund=cancelled?payout:sharedRefund;
            return new Receipt{id=id,state=state,time=now,complete=true,breakdown=Seq>0,
                reason=cancelled&&distributed?"SERVER_FAILURE":null,
                place=cancelled?0:Array.IndexOf(standings,wallet)+1,standings=standings,price=Price,stake=Stake,
                prize=cancelled?0:Prize(wallet),prizes=cancelled?new long[standings.Length]:standings.Select(Prize).ToArray(),payouts=standings.Select(Paid).ToArray(),
                payout=payout,refund=refund,returned=cancelled?0:Returned-sharedRefund,
                share=cancelled?0:Share,forfeit=cancelled?0:Forfeit};
        }
    }
}
