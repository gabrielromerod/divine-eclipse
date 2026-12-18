#if UNITY_IOS || UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Chaos.NaCl;
using Solana.Unity.SDK;
using Solana.Unity.Rpc.Models;
using Solana.Unity.Wallet.Utilities;
using UnityEngine;
using LinkBuilder=Solana.Unity.SDK.Utils;

#if UNITY_EDITOR
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("DivineEclipse.Experience.Tests")]
#endif

namespace DivineEclipse.Chain
{
    // Only the return path is game-specific. Keep the SDK wire format and Devnet cluster.
    internal sealed class PhantomSession
    {
        const string Origin="https://phantom.com",Scheme="divineeclipse",Version="v1";
        const RpcCluster Devnet=RpcCluster.DevNet;
        readonly Action<string> launch;
        readonly byte[] key=new byte[32];
        readonly string appKey;
        byte[] peer;
        string session,expected;
        bool closed;
        TaskCompletionSource<string> pending;
        public string Address {get;private set;}

        public PhantomSession(Action<string> open)
        {
            launch=open;
            using var random=RandomNumberGenerator.Create();
            random.GetBytes(key);
            appKey=Encoders.Base58.EncodeData(MontgomeryCurve25519.GetPublicKey(key));
        }
        static void Require(bool ok)
        {
            if(!ok)throw new InvalidOperationException("WALLET_RESPONSE");
        }
        public async Task<string> Login()
        {
            Require(!closed&&session==null);
            string link=LinkBuilder.CreateLoginDeepLink(Origin,Scheme,Uri.EscapeDataString(Scheme+"://app"),
                Version,appKey,Devnet);
            string json=await Request(link,"connect","onPhantomConnected");
            var reply=JsonUtility.FromJson<PhantomWalletConnectSuccess>(json);
            Require(!closed&&reply!=null&&!string.IsNullOrEmpty(reply.session)&&reply.session.Length<=4096);
            Decode(reply.public_key,32);
            Address=reply.public_key;
            session=reply.session;
            return Address;
        }
        public async Task<byte[]> SignMessage(byte[] message)
        {
            Require(!closed&&session!=null);
            string link=LinkBuilder.CreateSignMessageDeepLink(message,peer,key,session,Origin,Scheme,Version,appKey,Devnet);
            string json=await Request(link,"signMessage","messageSigned");
            return Decode(JsonUtility.FromJson<PhantomWalletMessageSignedSuccessfully>(json)?.signature,64);
        }
        public async Task<byte[]> SignTicket(byte[] bytes)
        {
            Require(!closed&&session!=null);
            string link=LinkBuilder.CreateSignTransactionDeepLink(Transaction.Deserialize(bytes),peer,key,session,
                Origin,Scheme,Version,appKey,Devnet);
            string json=await Request(link,"signTransaction","transactionSigned");
            return Decode(JsonUtility.FromJson<PhantomWalletTransactionSignedSuccessfully>(json)?.transaction,bytes.Length);
        }

        async Task<string> Request(string link,string action,string callback)
        {
            if(pending!=null)throw new InvalidOperationException("WALLET_BUSY");
            string prefix=Origin+"/ul/"+Version+"/"+action+"?";
            Require(link.StartsWith(prefix,StringComparison.Ordinal));
            var fields=Parse(link.Substring(prefix.Length));
            string route=Scheme+"://"+callback;
            Require(fields["redirect_link"]==route&&fields["cluster"]=="devnet"&&fields["dapp_encryption_public_key"]==appKey);
            expected=route+"/"+Guid.NewGuid().ToString("N");
            fields["redirect_link"]=expected;
            var task=pending=new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            Application.deepLinkActivated+=Receive;
            try
            {
                launch(prefix+string.Join("&",fields.Select(p=>p.Key+"="+Uri.EscapeDataString(p.Value))));
                return await task.Task;
            }
            finally
            {
                Application.deepLinkActivated-=Receive;
                pending=null;expected=null;
            }
        }
        static Dictionary<string,string> Parse(string query)
        {
            Require(query.Length<=12288);
            var result=new Dictionary<string,string>(StringComparer.Ordinal);
            foreach(string part in query.Split('&'))
            {
                int eq=part.IndexOf('=');
                Require(eq>0&&result.Count<12);
                result.Add(Uri.UnescapeDataString(part.Substring(0,eq)),Uri.UnescapeDataString(part.Substring(eq+1)));
            }
            return result;
        }
        static byte[] Decode(string value,int length)
        {
            Require(!string.IsNullOrEmpty(value)&&value.Length<=(length==0?8192:length*2));
            byte[] bytes=Encoders.Base58.DecodeData(value);
            Require((length==0?bytes.Length>=16:bytes.Length==length)&&Encoders.Base58.EncodeData(bytes)==value);
            return bytes;
        }

        internal void Receive(string url)
        {
            if(closed||pending==null||pending.Task.IsCompleted||url==null||
               !url.StartsWith(expected+"?",StringComparison.OrdinalIgnoreCase))return;
            byte[] shared=null,plain=null;
            try
            {
                var fields=Parse(url.Substring(expected.Length+1));
                Require(!fields.ContainsKey("errorCode")&&!fields.ContainsKey("errorMessage"));
                var remote=peer??Decode(fields["phantom_encryption_public_key"],32);
                Require(remote.Any(x=>x!=0));
                var nonce=Decode(fields["nonce"],24);
                var data=Decode(fields["data"],0);
                shared=MontgomeryCurve25519.KeyExchange(remote,key);
                plain=XSalsa20Poly1305.TryDecrypt(data,shared,nonce);
                Require(plain!=null&&plain.Length>0);
                peer=remote;
                pending.TrySetResult(new UTF8Encoding(false,true).GetString(plain));
            }
            catch(Exception){pending.TrySetException(new InvalidOperationException("WALLET_RESPONSE"));}
            finally
            {
                if(shared!=null)Array.Clear(shared,0,shared.Length);
                if(plain!=null)Array.Clear(plain,0,plain.Length);
            }
        }
        public void Logout()
        {
            closed=true;
            Application.deepLinkActivated-=Receive;
            pending?.TrySetCanceled();
            Array.Clear(key,0,key.Length);
            session=expected=Address=null;
            peer=null;
        }
    }
}
#endif
