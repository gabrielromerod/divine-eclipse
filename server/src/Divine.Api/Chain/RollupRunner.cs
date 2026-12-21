using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Chain
{
    // Reads a consistent frame under SQLite, then performs RPCs outside the match lock.
    public sealed class RollupRunner(SqliteDatabase db,ProofStore proofs,ChainJobs jobs,IRollup chain,JobPump pump,
        SeatFunding funding,ProofPolicy recovery,RefundReview refunds,ChainTransferLog transfers,
        IMatchHistory history,IProfileStore profiles,MatchDirector director,Composition.BotFunds funds)
    {
        public async Task Step(ProofRecord record,long now,CancellationToken stop)
        {
            bool isFunding=false;
            if(record.Terminal||now<record.RetryAt)return;
            try
            {
                if(record.FirstFailure is long first && now-first>=ProofPolicy.MaxDelay){
                    recovery.Fail(record,now,record.Reason,true);return;
                }
                var frame=ProofFrame.Load(record,now,db,proofs,jobs);
                isFunding=frame.Funded && frame.Room.State==MatchState.Funding;
                await Advance(frame,stop);
            }
            catch(InvalidOperationException e) when(e.Message=="PROOF_CHANGED"){ }
            // A different receipt owner is a proof conflict, even if the write rolled back.
            catch(InvalidOperationException e) when(e.Message is "SIGNATURE_REUSED" or "PAYMENT_MISMATCH")
            {
                recovery.Fail(record,now,e.Message,true);
            }
            catch(Exception e) when(e is InvalidDataException or OverflowException or System.Text.Json.JsonException)
            {
                string detail=e is InvalidDataException?e.Message:"INVALID_STORED_DATA";
                recovery.Fail(record,now,detail,true);
            }
            catch(Exception e) when(!stop.IsCancellationRequested)
            {
                string code=e is IOException && e.Message.All(c=>char.IsAsciiLetterUpper(c)||c=='_')?e.Message:"CHAIN_UNAVAILABLE";
                recovery.Fail(record,now,code,false,isFunding);
            }
        }

        private async Task Advance(ProofFrame f,CancellationToken stop)
        {
            var p=f.Record;
            var pending=f.Jobs.FirstOrDefault(j=>j.InFlight);
            if(f.Ended&&f.Room.Paid.Length==0&&f.Job("open")==null)
            {proofs.Save(p with {Status="unfunded"});return;}
            if(f.Funded && !f.Ended && f.Room.Paid.Length==0 && f.Job("open")==null && !funds.CanStart(f.Id))
                throw new IOException("TREASURY_RESERVE");
            var net=await chain.Request(new("inspect",f.For("open")),stop);
            f.VerifyRoom(net.Room);
            if(p.Room=="" && net.Table!=""){
                proofs.Save(p with {Room=net.Table,Ledger=net.Ledger});
                return;
            }
            if(net.Table!=p.Room||net.Ledger!=p.Ledger)throw new InvalidDataException("PDA_MISMATCH");
            f.Verify(net.Committed); f.Verify(net.Active);
            if(pending!=null && pending.Kind!="settle"){
                await pump.Reconcile(f,pending,net,stop);
                return;
            }
            if(net.Room==null){
                if(pending!=null||f.Job("open")?.State=="complete")throw new IOException("ROOM_UNAVAILABLE");
                await pump.Prepare(f,"open",f.For("open"),stop);return;
            }
            if(pending!=null && net.Committed is not {Owned:true,Sealed:true})
                throw new InvalidDataException("UNVERIFIED_RETURN");
            if(f.Funded&&p.CancelRequested&&!net.Room.Closed&&f.Room.State!=MatchState.Cancelled)
            {refunds.Cancel(f);return;}
            if(f.Funded&&await funding.Step(f,net.Room,stop))return;
            if(!net.Room.Delegated){await pump.Prepare(f,"delegate",f.For("delegate"),stop);return;}
            if(net.Committed is {Owned:true,Sealed:true} final)
            {
                if(!f.Ended||f.Job("return") is not {State:"complete",BaseSignature.Length:>0})
                    throw new InvalidDataException("UNVERIFIED_RETURN");
                ProofPlan.RequireHistory(f,final.Index,final.Sequence);
                f.VerifyQueue(transfers);
                if(pending!=null){await pump.Reconcile(f,pending,net,stop);return;}
                if(!net.Room.Closed)
                {
                    await pump.Prepare(f,"settle",ProofPlan.Settlement(f),stop);return;
                }
                Confirm(f,net.Room,final);
                return;
            }
            if(net.Room.Closed)throw new InvalidDataException("CLOSED_BEFORE_RETURN");
            var view=net.Active??throw new IOException("WAITING_FOR_VALIDATOR");
            if(view.Sealed)throw new IOException("WAITING_FOR_UNDELEGATION");
            await Append(f,view,stop);
        }

        private async Task Append(ProofFrame f,JournalView j,CancellationToken stop)
        {
            if(j.Index>f.Points.Length)throw new InvalidDataException("CHECKPOINT_INDEX");
            ProofPlan.RequireHistory(f,j.Index,j.Sequence);
            bool due=j.Index<f.Points.Length;
            int limit=due?f.Points[j.Index]:f.Book.Rows.Length;
            if(limit<j.Sequence||limit>f.Book.Rows.Length)throw new InvalidDataException("CHECKPOINT_SEQUENCE");
            var q=f.For("write") with {Root=j.Root,Sequence=j.Sequence};
            if(j.Sequence<limit){
                var rows=f.Book.Rows.Skip(j.Sequence).Take(Math.Min(4,limit-j.Sequence)).ToArray();
                await pump.Prepare(f,"write:"+j.Sequence,q with {Rows=rows},stop);
            }
            else if(due||f.Ended){
                var next=q with {Op=due?"checkpoint":"return",Finish=!due,Index=j.Index+1};
                await pump.Prepare(f,due?"checkpoint:"+next.Index:"return",next,stop);
            }
            else proofs.Save(f.Record with {Status="recording",Sequence=j.Sequence,Root=j.Root,FirstFailure=null,
                Failures=0,Reason="",RetryAt=f.Time+1});
        }

        private void Confirm(ProofFrame f,Receipts r,JournalView journal)
        {
            var job=f.Job("settle");
            if(job is not {State:"complete",Signature.Length:>0}||r.Root!=journal.Root||r.Cancelled!=(f.Room.State==MatchState.Cancelled)
                ||(f.Funded&&(!r.Amounts.SequenceEqual(f.Book.Outgoing)||r.Reserve!=f.Book.Reserve)))
                throw new InvalidDataException("SETTLEMENT_MISMATCH");
            director.Run(()=>
            {
                f.VerifyQueue(transfers);
                proofs.Save(f.Record with {Status="confirmed",Sequence=journal.Sequence,Root=journal.Root,
                    Reason="",Failures=0,FirstFailure=null});
                if(f.Funded){
                    transfers.ConfirmRoom(f.Id,job.Signature,f.Time);
                    var e=director.Get(f.Id);
                    if(!r.Cancelled)foreach(var w in e.Match.FinalStandings.Where(w=>e.Match.PlaceOf(w)==1&&!e.Bots.Contains(w)))
                        profiles.RecordWin(w,e.Draws[w].Pantheon);
                    history.Record(MatchRecorder.Build(e,f.Time));
                }
                return 0;
            });
        }
    }
}
