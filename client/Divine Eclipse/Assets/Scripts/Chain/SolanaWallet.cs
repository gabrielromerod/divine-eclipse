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
        static SolanaWalletAdapter active;
        static bool busy;
        static int generation;
        public static string Address=>active?.Account?.PublicKey.Key;
        public static bool Connected=>!string.IsNullOrEmpty(Address);
        public static bool External=>active!=null&&Connected;
        public static bool PhoneAppsAvailable=>Application.platform==RuntimePlatform.Android||
            Application.platform==RuntimePlatform.IPhonePlayer;
        public static bool Available=>PhoneAppsAvailable;

        static async Task<T> Prompt<T>(Func<Task<T>> request,string code)
        {
            if(busy)throw new InvalidOperationException("WALLET_BUSY");
            int handle=generation;
            busy=true;
            try
            {
                var job=request();
                if(await Task.WhenAny(job,Task.Delay(90000))!=job)throw new TimeoutException();
                var result=await job;
                if(handle!=generation)throw new OperationCanceledException();
                return result;
            }
            catch(TimeoutException){Disconnect();throw new InvalidOperationException("WALLET_TIMEOUT");}
            catch(Exception)when(handle==generation){throw new InvalidOperationException(code);}
            finally{busy=false;}
        }
        public static async Awaitable ConnectPhoneApp()
        {
            if(!PhoneAppsAvailable)throw new InvalidOperationException("PHONE_REQUIRED");
            if(External)return;
            var adapter=WalletHost.Create();
            var account=await Prompt(()=>adapter.Login(),"WALLET_CONNECT");
            if(account==null||adapter.RpcCluster!=RpcCluster.DevNet)throw new InvalidOperationException("WALLET_CONNECT");
            active=adapter;
        }
        public static void Disconnect()
        {
            generation++;
            var previous=active;active=null;
            if(previous!=null)previous.Logout();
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
            byte[] payload=await Prompt(()=>active.SignMessage(content),"BAD_SIGNATURE");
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
            var signed=await Prompt(()=>active.SignTransaction(Transaction.Deserialize(wire)),"PAYMENT_REJECTED");
            if(signed==null)throw new InvalidOperationException("PAYMENT_REJECTED");
            return signed.Serialize();
        }
    }
}
