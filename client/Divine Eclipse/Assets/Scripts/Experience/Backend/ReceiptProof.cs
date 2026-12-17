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
        public static void Apply(Receipt r,ProofReply proof)
        {
            bool funded=r.mode=="solana";
            bool Link(string s,string url)=>string.IsNullOrEmpty(s)?string.IsNullOrEmpty(url):Transaction(s)!=null&&Transaction(s)==url;
            if(proof==null||string.IsNullOrEmpty(proof.status)||proof.pendingAmount<0||
                !Link(proof.ticket,proof.ticketUrl)||!Link(proof.payout,proof.payoutUrl)||
                !Link(proof.settlement,proof.settlementUrl)||
                proof.anchored!=(proof.status=="confirmed")||
                proof.anchored&&(LedgerSignature(proof.ledgerUrl)==null||string.IsNullOrEmpty(proof.settlement))||
                funded&&proof.anchored&&r.payout>0&&proof.payout!=proof.settlement||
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
        public async Task Proof(Receipt receipt)
        {
            if(receipt.mode!=PaymentMode)throw new InvalidOperationException("MODE_MISMATCH");
            ReceiptProof.Apply(receipt,await Gate(Calls.Proof(receipt.id)));
        }
    }
    public sealed partial class MockBackend
    {
        public Task Proof(Receipt receipt)=>Task.CompletedTask;
    }
}
