using System;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Net;

namespace DivineEclipse.Experience
{
    // Only open explorer URLs reconstructed from public signatures on the two approved networks.
    public static class ReceiptProof
    {
        const string Explorer="https://explorer.solana.com/tx/";
        const string Rollup="?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app";
        const string Base="?cluster=devnet";
        const string Alphabet="123456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz";
        static bool Signature(string value)=>value?.Length is >=64 and <=88&&value.All(c=>Alphabet.IndexOf(c)>=0);
        public static string Transaction(string signature,bool rollup=false)=>
            Signature(signature)?Explorer+signature+(rollup?Rollup:Base):null;
        public static string LedgerSignature(string url)
        {
            if(url==null||!url.StartsWith(Explorer,StringComparison.Ordinal)||!url.EndsWith(Rollup,StringComparison.Ordinal))
                return null;
            string sig=url.Substring(Explorer.Length,url.Length-Explorer.Length-Rollup.Length);
            return Transaction(sig,true)==url?sig:null;
        }
        // A held result may become a refund, even if the amount happens to be unchanged.
        public static bool NeedsRefresh(Receipt r,ProofReply p)=>r.mode=="solana"&&p!=null&&
            (p.anchored||p.pendingAmount!=r.payout||p.status!=r.proof?.status||
             p.reason!=r.proof?.reason||p.ticket!=r.proof?.ticket);
        public static void Protect(Receipt prior,Receipt next)
        {
            if(prior==null)return;
            if(prior.id!=next.id||prior.mode!=next.mode||
               prior.state=="Cancelled"&&next.state!="Cancelled"||
               prior.proof?.anchored==true&&
               (next.proof?.anchored!=true||prior.transaction!=next.transaction||
                prior.state!=next.state||prior.payout!=next.payout))
                throw new InvalidOperationException("BAD_RESPONSE");
        }
        // An outcome may arrive before the proof refresh or omit this wallet entirely.
        // Only the verified proof can mark a funded receipt complete or enable its links.
        public static void ApplyOutcome(Receipt r,ProofReply proof,string wallet,string paid)
        {
            if(!string.IsNullOrEmpty(paid)&&
               (r.mode!="solana"||r.payout<=0||!Signature(paid)||
                proof?.anchored==true&&paid!=proof.settlement))
                throw new InvalidOperationException("BAD_RESPONSE");
            if(proof!=null)Apply(r,proof,wallet);
            if(string.IsNullOrEmpty(r.transaction)&&!string.IsNullOrEmpty(paid))r.transaction=paid;
        }

        public static void Apply(Receipt r,ProofReply proof,string wallet=null)
        {
            bool funded=r.mode=="solana";
            bool Link(string s,string url)=>string.IsNullOrEmpty(s)?string.IsNullOrEmpty(url):Transaction(s)!=null&&Transaction(s)==url;
            if(proof==null||string.IsNullOrEmpty(proof.status)||proof.pendingAmount<0||
                !Link(proof.ticket,proof.ticketUrl)||!Link(proof.payout,proof.payoutUrl)||
                !Link(proof.settlement,proof.settlementUrl)||
                proof.anchored!=(proof.status=="confirmed")||
                proof.anchored&&(LedgerSignature(proof.ledgerUrl)==null||string.IsNullOrEmpty(proof.settlement))||
                proof.anchored&&proof.pendingAmount!=0||
                !string.IsNullOrEmpty(proof.payout)&&(!proof.anchored||r.payout==0)||
                funded&&proof.anchored&&r.payout>0&&proof.payout!=proof.settlement||
                funded&&r.state=="Cancelled"&&(r.refund!=r.payout||r.refund!=r.price+r.stake)||
                funded&&wallet!=null&&(proof.anchored&&r.payout>0||!string.IsNullOrEmpty(proof.transferId))&&
                    proof.transferId!=r.id+":payout:"+wallet||
                funded&&!proof.anchored&&proof.pendingAmount!=r.payout||
                !funded&&(!string.IsNullOrEmpty(proof.ticket)||!string.IsNullOrEmpty(proof.payout)))
                throw new InvalidOperationException("BAD_RESPONSE");
            r.proof=proof;
            r.complete=!funded||proof.anchored||proof.status=="unfunded"&&r.payout==0&&r.price==0;
            r.transaction=proof.anchored?proof.settlement:null;
        }
    }
    public sealed partial class LiveBackend
    {
        public async Task<Receipt> Proof(Receipt receipt)
        {
            if(receipt.mode!=PaymentMode)throw new InvalidOperationException("MODE_MISMATCH");
            var proof=await Gate(Calls.Proof(receipt.id));
            if(ReceiptProof.NeedsRefresh(receipt,proof))return await Outcome(receipt.id,"settlement",proof);
            ReceiptProof.Apply(receipt,proof,User.wallet);
            return receipt;
        }
    }
    public sealed partial class MockBackend
    {
        public Task<Receipt> Proof(Receipt receipt)=>Task.FromResult(receipt);
    }
}
