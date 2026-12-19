using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Divine.Core;
using DivineEclipse.Net;
using Newtonsoft.Json.Linq;

namespace DivineEclipse.Experience
{
    public sealed partial class LiveBackend
    {
        readonly Dictionary<string,LedgerView> statements=new Dictionary<string,LedgerView>();
        LedgerView View(string id)
        {
            if(!statements.TryGetValue(id,out var view))
                statements[id]=view=new LedgerView(User.wallet,id,Rules.rulesVersion,Rules.ticket);
            return view;
        }
        // ASP.NET serializes HTTP DTOs in camel case. The socket uses
        // JsonSerializer directly, so nested transfers keep CLR member names.
        static LedgerEntry Transfer(JToken token)
        {
            if(token is not JObject row)throw new InvalidOperationException("BAD_RESPONSE");
            string from=(string)(row["from"]??row["From"]),to=(string)(row["to"]??row["To"]);
            var amount=row["amount"]??row["Amount"];
            if(string.IsNullOrEmpty(from)||string.IsNullOrEmpty(to)||amount?.Type!=JTokenType.Integer)
                throw new InvalidOperationException("BAD_RESPONSE");
            return new LedgerEntry(from,to,(long)amount);
        }
        void AddEntry(string id,JToken row,bool realtime)
        {
            var v=View(id);
            var entries=row["entries"].Select(Transfer).ToArray();
            long at=(long?)row["recordedAt"]??0;
            if(!v.Apply((int)row["seq"],(string)row["eventId"],(string)row[realtime?"kind":"type"],entries,at))return;
            if(id==Current.Id)Current.Sequence=v.Seq;
            for(int i=v.Rows.Count-1;i>=0&&v.Rows[i].seq==v.Seq;i--)User.Record(v.Rows[i]);
        }
        static string Route(string id,string path)=>"/matches/"+Uri.EscapeDataString(id)+"/"+path;
        public async Task<List<Activity>> Ledger(string id,int after)
        {
            if(string.IsNullOrEmpty(id))
            {
                var ids=User.history.Select(h=>h.id).ToList();
                ids.Reverse();
                if(!string.IsNullOrEmpty(User.openMatchId))ids.Add(User.openMatchId);
                foreach(var key in ids.Distinct())await Ledger(key,after);
                return User.activity;
            }
            var v=View(id);
            var raw=await Gate(Api.Get<string>(Route(id,"ledger?after="+v.Seq)));
            foreach(var row in JArray.Parse(raw))AddEntry(id,row,false);
            if(Current.Id==id&&Current.Abandoned)Current.Preserved=v.ProtectedAtExit;
            return v.Rows.Where(r=>r.seq>after).ToList();
        }
        public async Task<List<Receipt>> History()
        {
            var user=await Me();
            if(Rules.plates!=null)user.totals=await Gate(Calls.Stats());
            return user.history;
        }
        public Task<Receipt> Result(string id)=>Outcome(id,"result");
        public Task<Receipt> Settlement(string id)=>Outcome(id,"settlement");
        async Task<Receipt> Outcome(string id,string path,ProofReply observed=null)
        {
            // Fetch the outcome after proof. A later operator decision may invalidate earlier WS amounts.
            var proof=observed??await Gate(Calls.Proof(id))??throw new InvalidOperationException("BAD_RESPONSE");
            var obj=JObject.Parse(await Gate(Api.Get<string>(Route(id,path))));
            var room=await Gate(Calls.Match(id));
            await Ledger(id,0);
            var result=RecordResult(id,obj,room.players,proof);
            if(path=="settlement"&&observed==null&&result.complete)await Me();
            return result;
        }
        Receipt RecordResult(string id,JToken obj,PlayerRow[] roster,ProofReply proof=null)
        {
            string[] standings=obj["standings"].Values<string>().ToArray();
            var amounts=((JObject)obj["payouts"]).Properties().ToDictionary(p=>p.Name,p=>(long)p.Value);
            if((string)obj["id"]!=id||(string)obj["mode"]!=PaymentMode)
                throw new InvalidOperationException("BAD_RESPONSE");
            var r=View(id).Receipt(standings,amounts,(string)obj["state"],(long?)obj["endedAt"]??0);
            if(obj["rows"] is JArray rows)
            {
                if(!standings.SequenceEqual(rows.Select(row=>(string)row["wallet"])))
                    throw new InvalidOperationException("BAD_RESPONSE");
                r.SetPlaces(User.wallet,rows.Select(row=>(int)row["place"]).ToArray());
            }
            r.mode=PaymentMode;
            r.complete=!Rules.devnetWallet;
            if(proof!=null)ReceiptProof.Apply(r,proof,User.wallet);
            var me=roster.FirstOrDefault(w=>w.wallet==User.wallet);
            if(r.state!="Cancelled"&&(me?.abandoned==true||Current.Id==id&&Current.Abandoned))r.reason="ABANDONED";
            r.heroes=standings.Select(w=>roster.FirstOrDefault(x=>x.wallet==w)?.champion).ToArray();
            r.pantheon=me?.pantheon;r.champion=me?.champion;
            // Present only once the server's payout runner has seen the chain pay this wallet.
            r.transaction=(string)obj["transactions"]?[User.wallet];
            r.winnerPantheon=roster.FirstOrDefault(w=>w.wallet==standings.FirstOrDefault())?.pantheon;
            var i=User.history.FindIndex(h=>h.id==id);
            if(i>=0)ReceiptProof.Protect(User.history[i],r);
            if(Current.Id==id)
            {
                Current.InstallResult(r);
                if(User.openMatchId==id)User.openMatchId=null;
            }
            User.RecordReviewedRefund(r,Rules.rulesVersion);
            if(i<0)User.history.Insert(0,r);else User.history[i]=r;
            return r;
        }
    }
}
