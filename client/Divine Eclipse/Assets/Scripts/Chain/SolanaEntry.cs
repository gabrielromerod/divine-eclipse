using System;
using System.Threading.Tasks;
using DivineEclipse.Chain;
using DivineEclipse.Net;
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
            if(chain==null||!IsDevnet(chain.cluster)||chain.mint!=ChainBalances.DevnetUsdc||
               string.IsNullOrWhiteSpace(chain.treasury)||reply.amount<=0||reply.stake<0||
               reply.ticket<=0||reply.amount-reply.ticket!=reply.stake)
                throw new InvalidOperationException("PAYMENT_MISMATCH");
        }
        void RequireAccount()
        {
            if(!Session.RealWallet||!SolanaWallet.Connected||!SolanaWallet.External||
               SolanaWallet.Address!=User?.wallet)throw new ApiException("UNAUTHORIZED",null);
        }
        public async Task ConnectWallet()
        {
            if(Rules?.devnetWallet!=true||disposed)throw new InvalidOperationException("WRONG_STATE");
            int handle=generation;
            await SolanaWallet.ConnectPhoneApp();
            if(disposed||generation!=handle)throw new OperationCanceledException();
            if(!SolanaWallet.Connected||!SolanaWallet.External)throw new InvalidOperationException("WALLET_CONNECT");
            string wallet=SolanaWallet.Address;
            var challenge=await Challenge(wallet);
            string signature=await Gate(SolanaWallet.Sign(challenge.challenge));
            if(wallet!=SolanaWallet.Address)throw new InvalidOperationException("BAD_SIGNATURE");
            await Verify(wallet,challenge.challenge,signature);
            await Me();
        }
        async Task<PayReply> ConfirmDevnet(string id,IntentReply request)
        {
            ValidateDevnet(request);
            RequireAccount();
            string key=id+"/"+request.reference+"/"+request.chain.treasury;
            if(pendingSignature!=null&&pendingKey!=key)
                throw new InvalidOperationException("PAYMENT_MISMATCH");
            if(pendingSignature==null)
            {
                pendingKey=key;
                pendingSignature=await Gate(TicketPayment.Send(request.chain.treasury,request.chain.mint,request.amount));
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
