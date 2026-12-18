using System;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Chain;
using DivineEclipse.Net;
using UnityEngine;

namespace DivineEclipse.Experience
{
    public sealed partial class LiveBackend
    {
        IntentReply intent;
        string intentId;
        ConfigReply config;
        public string WalletStage {get;private set;}
        string PaymentMode=>Rules.devnetWallet?"solana":"simulated";
        public static void ValidateDevnet(IntentReply reply)
        {
            var chain=reply?.chain;
            if(chain==null||chain.cluster!="devnet"||chain.mint!=ChainBalances.DevnetUsdc||
               string.IsNullOrWhiteSpace(chain.treasury)||reply.amount<=0||reply.stake<0||
               reply.ticket<=0||reply.amount-reply.ticket!=reply.stake)
                throw new InvalidOperationException("PAYMENT_MISMATCH");
        }
        void RequireAccount()
        {
            if(!Session.RealWallet||!SolanaWallet.External||SolanaWallet.Address!=User?.wallet)
                throw new ApiException("UNAUTHORIZED",null);
        }
        void CheckGeneration(int handle)
        {
            if(disposed||generation!=handle||address!=ServerAddress.Http)throw new OperationCanceledException();
        }
        public async Task ConnectWallet()
        {
            if(Rules?.devnetWallet!=true||!TicketPayment.Trusted(config)||disposed||!SolanaWallet.Available)
                throw new InvalidOperationException("WRONG_STATE");
            int handle=generation;
            try
            {
                WalletStage="connecting";
                await ChainBalances.CheckNetwork();CheckGeneration(handle);
                await SolanaWallet.ConnectExternal();CheckGeneration(handle);
                if(!SolanaWallet.External)throw new InvalidOperationException("WALLET_CONNECT");
                string wallet=SolanaWallet.Address;
                var challenge=await Challenge(wallet);
                WalletStage="signing";
                string signature=await Gate(SolanaWallet.Sign(challenge.challenge));
                if(wallet!=SolanaWallet.Address)throw new InvalidOperationException("BAD_SIGNATURE");
                WalletStage="verifying";
                await Verify(wallet,challenge.challenge,signature);
                await Me();
            }
            catch
            {
                if(handle==generation){if(User!=null)SignOut();else SolanaWallet.Disconnect();}
                throw;
            }
            finally{if(handle==generation)WalletStage=null;}
        }
        async Task<PayReply> ConfirmDevnet(string id,IntentReply request)
        {
            int seat=Array.FindIndex(Current.Roster,r=>r.wallet==User.wallet);
            int handle=generation;
            var q=request;
            string key=null;
            try
            {
                WalletStage="preparing";
                for(int attempt=0;attempt<72;attempt++)
                {
                    CheckGeneration(handle);RequireAccount();
                    TicketPayment.Bind(q,config,seat);
                    if(q.reference!=request.reference||q.amount!=request.amount||q.chain.matchKey!=request.chain.matchKey||
                       q.stake!=Current.Roster[seat].stake||id!=Current.Id)throw new InvalidOperationException("PAYMENT_MISMATCH");
                    var info=q.chain;
                    key=JournalStore.Hash(LocalKey+"/"+info.matchKey+"/"+seat+"/"+q.reference)+".receipt";
                    if(info.state is "expired" or "failed")throw new InvalidOperationException("PAYMENT_EXPIRED");
                    if(info.state is "offered" or "signed" or "submitted" or "complete" or "confirmed")
                    {
                        string saved=PlayerPrefs.GetString(key,"");
                        string signature=info.signature;
                        if(info.state=="offered")
                        {
                            if(string.IsNullOrEmpty(saved))
                            {
                                var wire=TicketPayment.Inspect(q,config,User.wallet,seat,DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                                WalletStage="signing";
                                saved=await Gate(TicketPayment.Authorize(wire,User.wallet));
                                PlayerPrefs.SetString(key,saved);PlayerPrefs.Save();
                            }
                            signature=saved;
                        }
                        if(string.IsNullOrEmpty(signature)||(!string.IsNullOrEmpty(saved)&&saved!=signature))
                            throw new InvalidOperationException("PAYMENT_MISMATCH");
                        RequireAccount();WalletStage="confirming";
                        Current.TicketSignature=signature;
                        for(int poll=0;poll<70;poll++)
                        {
                            CheckGeneration(handle);
                            var r=await Gate(Calls.ConfirmWith(id,signature));
                            if(r.signature!=signature)throw new InvalidOperationException("PAYMENT_MISMATCH");
                            if(r.payment=="Collected")
                            {
                                PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();return r;
                            }
                            if(r.payment!="Pending")throw new InvalidOperationException("BAD_RESPONSE");
                            await Awaitable.WaitForSecondsAsync(1);
                            CheckGeneration(handle);
                            await Match(id);
                            if(Current.Terminal||Current.Id!=id)throw new InvalidOperationException("PAYMENT_EXPIRED");
                        }
                        throw new InvalidOperationException("PAYMENT_PENDING");
                    }
                    if(info.state is not ("preparing" or "planned"))throw new InvalidOperationException("BAD_RESPONSE");
                    await Awaitable.WaitForSecondsAsync(.7f);CheckGeneration(handle);
                    q=await Gate(Calls.PaymentIntent(id));
                }
                throw new InvalidOperationException("PAYMENT_PENDING");
            }
            finally{if(handle==generation)WalletStage=null;}
        }
    }
}
