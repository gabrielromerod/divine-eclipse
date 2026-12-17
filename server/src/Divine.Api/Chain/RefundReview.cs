using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Chain
{
    // A deposited ticket can be discovered after a funding timeout. Include it in the same atomic refund.
    public sealed class RefundReview(SqliteDatabase db,MatchStore rooms,ChainTransferLog transfers,MatchDirector director)
    {
        public void Late(MatchEntry e,string wallet,long amount,long time)
        {
            if(e.Match.Paid.Contains(wallet))return;
            if(amount!=Usdc.Ticket+e.Match.StakeOf(wallet))throw new InvalidDataException("LATE_DEPOSIT_MISMATCH");
            var ledger=e.Ledger;
            var moves=new[]{new LedgerEntry(Accounts.External,Accounts.Returned(wallet),amount),
                new LedgerEntry(Accounts.Returned(wallet),Accounts.External,amount)};
            if(ledger.Apply(new LedgerEvent(e.Id+":refund:"+wallet,"late_refund",moves)).Status==ApplyStatus.Rejected)
                throw new InvalidDataException("LATE_REFUND_REJECTED");
            e.Match.RefundUnsettled(wallet);
            transfers.Owe(e.Id,wallet,amount);
            Save(e,time);
        }

        public void Cancel(ProofFrame frame)
        {
            director.Run(()=>
            {
                var e=director.Get(frame.Id);
                if(e.Mode!="solana"||e.Match.State==MatchState.Cancelled)return 0;
                if(!frame.Ended){e.Match.Cancel();return 0;}
                if(transfers.Room(e.Id).Any(t=>t.Status!="pending"))throw new InvalidDataException("TRANSFER_IN_FLIGHT");
                e.Match.RefundUnsettled(null);
                db.Execute("DELETE FROM chain_transfers WHERE match_id=$m AND status='pending'",("$m",e.Id));
                foreach(var pair in e.Match.Result!.Payouts)transfers.Owe(e.Id,pair.Key,pair.Value);
                Save(e,frame.Time);
                return 0;
            });
        }

        private void Save(MatchEntry e,long time)
        {
            var prior=new ProofStore(db).Snapshot(e.Id);
            var state=RoomSnapshot.From(e,prior.Steps) with
                {CheckpointEvents=prior.CheckpointEvents,CheckpointTimes=prior.CheckpointTimes};
            rooms.Save(state,time,"VERIFIED_REFUND");
            db.Execute("UPDATE matches SET state='Cancelled',pot=$p,reserve=0 WHERE id=$i",
                ("$p",e.Match.Result!.Payouts.Values.Sum()),("$i",e.Id));
            foreach(var p in e.Match.Result.Payouts)
                db.Execute("UPDATE match_players SET payout=$a,place=0 WHERE match_id=$m AND wallet=$w",
                    ("$a",p.Value),("$m",e.Id),("$w",p.Key));
        }
    }
}
