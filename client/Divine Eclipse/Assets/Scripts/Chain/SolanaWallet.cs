using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solana.Unity.SDK;
using Solana.Unity.Rpc.Models;
using Solana.Unity.Wallet;
using Solana.Unity.Wallet.Utilities;
using UnityEngine;

namespace DivineEclipse.Chain
{
    // One wallet prompt at a time. No wallet seed, private key or signed payload in logs.
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static partial class SolanaWallet
    {
#if UNITY_IOS && !UNITY_EDITOR
        static PhantomSession active;
#elif !UNITY_WEBGL || UNITY_EDITOR
        static SolanaWalletAdapter active;
#endif
        static bool busy;
        static volatile int generation;

        public static bool Connected=>!string.IsNullOrEmpty(Address);
        public static bool External=>Connected;
        public static bool PhoneAppsAvailable=>Application.platform==RuntimePlatform.Android||
            Application.platform==RuntimePlatform.IPhonePlayer;
#if UNITY_WEBGL && !UNITY_EDITOR
        public static bool Available=>DEPhantomAvailable()==1;
        public static string Address=>hasBrowserSession?DEPhantomRead(0):null;
#else
        public static bool Available=>PhoneAppsAvailable;
#if UNITY_IOS && !UNITY_EDITOR
        public static string Address=>active?.Address;
#else
        public static string Address=>active?.Account?.PublicKey.Key;
#endif

        static async Task<T> Prompt<T>(Func<Task<T>> request,string code)
        {
            if(busy)throw new InvalidOperationException("WALLET_BUSY");
            int handle=++generation;
            busy=true;
            try
            {
                var job=request();
                if(await Task.WhenAny(job,Task.Delay(90000))!=job)throw new TimeoutException();
                var result=await job;
                if(handle!=generation)throw new OperationCanceledException();
#if UNITY_ANDROID && !UNITY_EDITOR
                if(result is not null)ReturnToGame(handle);
#endif
                return result;
            }
            catch(TimeoutException)when(handle==generation){Disconnect();throw new InvalidOperationException("WALLET_TIMEOUT");}
            catch(Exception)when(handle==generation){throw new InvalidOperationException(code);}
            finally{busy=false;}
        }
#endif
        public static async Awaitable ConnectExternal()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if(External)return;
            if(!Available)throw new InvalidOperationException("WALLET_CONNECT");
            string who=await Browser(0,"",null,"WALLET_CONNECT");
            hasBrowserSession=true;
            if(who!=Address||new PublicKey(who).Key!=who)
            {Disconnect();throw new InvalidOperationException("WALLET_CONNECT");}
#elif UNITY_IOS && !UNITY_EDITOR
            if(External)return;
            if(busy)throw new InvalidOperationException("WALLET_BUSY");
            var session=active=WalletHost.Create();
            try{await Prompt(session.Login,"WALLET_CONNECT");}
            catch
            {
                if(active==session)Disconnect();
                throw;
            }
#else
            if(!PhoneAppsAvailable)throw new InvalidOperationException("PHONE_REQUIRED");
            if(External)return;
            var adapter=WalletHost.Create();
            var account=await Prompt(()=>adapter.Login(),"WALLET_CONNECT");
            if(account==null||adapter.RpcCluster!=RpcCluster.DevNet)throw new InvalidOperationException("WALLET_CONNECT");
            active=adapter;
#endif
        }
        public static void Disconnect()
        {
            generation++;
#if UNITY_WEBGL && !UNITY_EDITOR
            hasBrowserSession=false;
            DEPhantomClose();
#else
            var previous=active;active=null;
            if(previous!=null)previous.Logout();
#endif
        }
        public static async Awaitable<string> Sign(string message)
        {
            const string prefix="Sign in to Divine Eclipse: ",suffix=" (Solana Devnet only)";
            if(!External||message==null||!message.StartsWith(prefix,StringComparison.Ordinal)||
               !message.EndsWith(suffix,StringComparison.Ordinal)||message.Length!=prefix.Length+32+suffix.Length||
               !message.Skip(prefix.Length).Take(32).All(Uri.IsHexDigit))
                throw new InvalidOperationException("BAD_SIGNATURE");
            var content=Encoding.UTF8.GetBytes(message);
            string who=Address;
#if UNITY_WEBGL && !UNITY_EDITOR
            byte[] payload=Convert.FromBase64String(await Browser(1,who,content,"BAD_SIGNATURE"));
#else
            byte[] payload=await Prompt(()=>active.SignMessage(content),"BAD_SIGNATURE");
#endif
            // MWA can return message || signature, while deep links return the detached signature.
            return VerifyChallenge(who,content,payload);
        }
        public static string VerifyChallenge(string who,byte[] message,byte[] payload)
        {
            if(payload==null)throw new InvalidOperationException("BAD_SIGNATURE");
            if(payload.Length==message.Length+64&&message.SequenceEqual(payload.Take(message.Length)))
                payload=payload.Skip(message.Length).ToArray();
            if(payload.Length!=64||!Chaos.NaCl.Ed25519.Verify(payload,message,new PublicKey(who).KeyBytes))
                throw new InvalidOperationException("BAD_SIGNATURE");
            return Encoders.Base58.EncodeData(payload);
        }
        internal static async Awaitable<byte[]> SignTicket(byte[] wire)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return Convert.FromBase64String(await Browser(2,Address,wire,"PAYMENT_REJECTED"));
#elif UNITY_IOS && !UNITY_EDITOR
            return await Prompt(()=>active.SignTicket(wire),"PAYMENT_REJECTED");
#else
            var signed=await Prompt(()=>active.SignTransaction(Transaction.Deserialize(wire)),"PAYMENT_REJECTED");
            if(signed==null)throw new InvalidOperationException("PAYMENT_REJECTED");
            return signed.Serialize();
#endif
        }
    }
}
