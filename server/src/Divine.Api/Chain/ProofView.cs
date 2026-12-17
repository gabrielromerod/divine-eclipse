using Divine.Persistence;

namespace Divine.Api.Chain
{
    public sealed class ProofView(ProofStore proofs,ChainJobs jobs,ChainTransferLog transfers)
    {
        public const string Explorer="https://explorer.solana.com/";
        private static string Link(string sig,bool er=false) => sig.Length==0?"":Explorer+"tx/"+sig+
            (er?"?cluster=custom&customUrl="+Uri.EscapeDataString(DevnetBridge.Endpoint):"?cluster=devnet");
        public object Describe(string id,string wallet,long pending)
        {
            var proof=proofs.Get(id);
            var history=jobs.All(id);
            var tickets=proofs.Quotes(id).SingleOrDefault(q=>q.Wallet==wallet);
            var ticket=history.SingleOrDefault(j=>tickets!=null&&j.Id==SeatFunding.Ticket(tickets.Seat));
            var final=history.SingleOrDefault(j=>j.Id=="settle");
            var money=transfers.Room(id).SingleOrDefault(t=>t.Wallet==wallet);
            var terminal=history.SingleOrDefault(j=>j.Id=="return"&&j.State=="complete");
            bool anchored=proof?.Status=="confirmed"&&terminal!=null;
            return new {
                status=proof?.Status??"local",anchored,
                reason=proof?.Reason??"",pendingAmount=proof!=null&&!anchored?pending:0,
                ledgerAddress=proof?.Ledger??"",roomAddress=proof?.Room??"",
                ledgerUrl=anchored?Link(terminal!.Signature,true):"",
                ticket=ticket?.Signature??"",ticketUrl=Link(ticket?.Signature??""),
                settlement=final?.Signature??"",settlementUrl=Link(final?.Signature??""),
                transferId=money==null?"":id+":payout:"+wallet,
                payout=money?.Signature??"",payoutUrl=Link(money?.Signature??""),
                proofs=history.Where(j=>j.State=="complete"&&j.Kind!="write").Select(j=>new{
                    operation=j.Id,signature=j.Signature,url=Link(j.Signature,j.Kind is "checkpoint" or "return"),
                    baseSignature=j.BaseSignature,baseUrl=Link(j.BaseSignature)})
            };
        }
    }
}
