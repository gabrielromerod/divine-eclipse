using Divine.Core;

namespace Divine.Persistence
{
    // Compare the independent append-time witness, the posted entries and the materialized balances.
    public sealed record ProofLedger(EventProof[] Rows,string[] Roots,long[] Incoming,long[] Outgoing,long Reserve)
    {
        public static ProofLedger Load(SqliteDatabase db,ProofRecord record,RoomSnapshot snapshot)
        {
            var ledger=new SqliteLedger(db,record.Match);
            var witnesses=db.Query(@"SELECT w.seq,w.event_id,w.digest,e.seq FROM ledger_witness w
                LEFT JOIN ledger_events e ON e.match_id=w.match_id AND e.event_id=w.event_id
                WHERE w.match_id=$m ORDER BY w.seq",("$m",record.Match));
            var events=ledger.Events;
            if(events.Count!=witnesses.Count)throw new InvalidDataException("WITNESS_COUNT");
            var rows=events.Select(EventProof.From).ToArray();
            var balance=new Dictionary<string,long>();
            var paid=new long[4];var due=new long[4]; long reserve=0;
            for(int i=0;i<rows.Length;i++)
            {
                var w=witnesses[i];var row=rows[i];
                if((long)w[0]! != i+1 || !Equals(w[3],w[0]) || row.Id!=(string)w[1]! || row.Digest!=(string)w[2]!)
                    throw new InvalidDataException("EVENT_MISMATCH_"+(i+1));
                foreach(var item in events[i].Entries)
                {
                    if(item.Amount<=0||item.From==item.To)throw new InvalidDataException("BAD_ENTRY_"+(i+1));
                    balance[item.From]=checked(balance.GetValueOrDefault(item.From)-item.Amount);
                    balance[item.To]=checked(balance.GetValueOrDefault(item.To)+item.Amount);
                    if(item.To!=Accounts.External)continue;
                    if(item.From==Accounts.Reserve)reserve=checked(reserve+item.Amount);
                    for(int s=0;s<4;s++)
                    {
                        string p=snapshot.Roster[s];
                        if(item.From==Accounts.Earnings(p)||item.From==Accounts.Returned(p)||item.From==Accounts.Armor(p))
                            due[s]=checked(due[s]+item.Amount);
                    }
                }
                if(balance.Any(p=>p.Key!=Accounts.External&&p.Value<0))throw new InvalidDataException("NEGATIVE_"+(i+1));
            }
            var saved=ledger.Snapshot();
            if(saved.Count!=balance.Count||saved.Any(b=>!balance.TryGetValue(b.Key,out var n)||b.Value!=n))
                throw new InvalidDataException("BALANCE_MISMATCH");
            if(snapshot.Payouts!=null && saved.Values.Any(b=>b!=0))throw new InvalidDataException("POT_OPEN");
            for(int i=0;i<4;i++)if(snapshot.Paid.Contains(snapshot.Roster[i]))
                paid[i]=Usdc.Ticket+snapshot.Pieces[i].Sum();
            for(int i=0;i<4;i++)
            {
                var p=snapshot.Roster[i];
                var original=events.SingleOrDefault(e=>e.EventId==record.Match+":join:"+p);
                var late=events.SingleOrDefault(e=>e.EventId==record.Match+":refund:"+p);
                if((original??late)?.Entries.Where(e=>e.From==Accounts.External).Sum(e=>e.Amount) is long receipt
                    ? receipt!=paid[i] : paid[i]!=0)throw new InvalidDataException("ENTRY_PRICE_"+i);
            }
            if(snapshot.State==MatchState.Cancelled) {due=paid.ToArray();reserve=0;}
            if(snapshot.Payouts!=null && (snapshot.Reserve!=reserve||due.Sum()+reserve!=paid.Sum()||
                snapshot.Roster.Where((p,i)=>snapshot.Payouts.GetValueOrDefault(p)!=due[i]).Any()))
                throw new InvalidDataException("PAYOUT_MISMATCH");
            return new(rows,EventProof.Roots(record.Key,record.Mode,rows),paid,due,reserve);
        }
    }
}
