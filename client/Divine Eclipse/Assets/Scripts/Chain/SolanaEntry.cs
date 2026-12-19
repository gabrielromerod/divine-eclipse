using System;
using System.Threading.Tasks;
using DivineEclipse.Chain;
using DivineEclipse.Net;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace DivineEclipse.Experience
{
    // Keep the wallet adapter behind the same session and request generation
    // as development sign-in. No keys or signing challenges are saved here.
    public sealed partial class LiveBackend
    {
        IntentReply intent;
        string intentId,pendingKey,pendingSignature;
        static bool IsDevnet(string cluster)=>string.Equals(cluster,"devnet",StringComparison.OrdinalIgnoreCase);
        public static void ValidateDevnet(IntentReply reply)
        {
            var chain=reply?.chain;
            if(chain==null||!IsDevnet(chain.cluster)||
               string.IsNullOrWhiteSpace(chain.treasury)||reply.amount<=0||reply.stake<0||
               reply.ticket<=0||reply.amount-reply.ticket!=reply.stake)
                throw new InvalidOperationException("PAYMENT_MISMATCH");
        }
        /// <summary>
        /// Connects Phantom and, the first time, links its wallet to this named account. After that the account
        /// always pays from and is paid in that wallet. Phantom is asked here, at the first deposit, not at sign-in.
        /// </summary>
        async Task LinkWallet()
        {
            if(Rules?.devnetWallet!=true||disposed||User==null)throw new InvalidOperationException("WRONG_STATE");
            int handle=generation;
            // Silent when Phantom still trusts this app; the approval prompts belong to the sign and the payment.
            if(!SolanaWallet.Connected)await Gate(SolanaWallet.ConnectPhoneApp());
            if(!SolanaWallet.Connected||!SolanaWallet.External)throw new InvalidOperationException("WALLET_CONNECT");
            string address=SolanaWallet.Address;
            if(!string.IsNullOrEmpty(User.payWallet))
            {
                if(User.payWallet!=address)throw new InvalidOperationException("WALLET_MISMATCH");
                return;
            }
            var challenge=await Challenge(address);
            string signature=await Gate(SolanaWallet.Sign(challenge.challenge));
            if(address!=SolanaWallet.Address)throw new InvalidOperationException("BAD_SIGNATURE");
            var body=new JObject{["address"]=address,["challenge"]=challenge.challenge,["signature"]=signature};
            var linked=await Gate(Api.Post<LinkReply>("/me/wallet",body.ToString()));
            if(disposed||generation!=handle)throw new OperationCanceledException();
            User.payWallet=linked.payWallet;
            await Me();
        }
        async Task<PayReply> ConfirmDevnet(string id,IntentReply request)
        {
            ValidateDevnet(request);
            await LinkWallet();
            if(request.chain.payer!=SolanaWallet.Address)throw new InvalidOperationException("PAYMENT_MISMATCH");
            string key=id+"/"+request.reference+"/"+request.chain.treasury;
            if(pendingSignature!=null&&pendingKey!=key)
                throw new InvalidOperationException("PAYMENT_MISMATCH");
            if(pendingSignature==null)
            {
                pendingKey=key;
                pendingSignature=await Gate(TicketPayment.Send(request.chain.treasury,request.amount));
            }
            int handle=generation;
            for(int attempt=0; ;attempt++)
            {
                if(disposed||handle!=generation)throw new OperationCanceledException();
                try
                {
                    var payment=await Gate(Calls.ConfirmWith(id,pendingSignature));
                    pendingKey=pendingSignature=null;
                    return payment;
                }
                catch(ApiException e)when(e.Code=="PAYMENT_NOT_FOUND"&&attempt<8)
                {await Awaitable.WaitForSecondsAsync(2f);}
            }
        }
    }
}
