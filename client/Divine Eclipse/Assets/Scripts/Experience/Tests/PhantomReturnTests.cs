using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Chaos.NaCl;
using DivineEclipse.Chain;
using Solana.Unity.Wallet.Utilities;
using UnityEngine;

namespace DivineEclipse.Experience.Tests
{
    // Short-lived session keys only. No signing wallet, browser, network or launch.
    public sealed class PhantomReturnTests
    {
        const string Player=OnlineWalletTests.Player;
        PhantomSession phone;
        byte[] remote,shared;
        Dictionary<string,string> query;
        string route,method;
        const string Session="testSession";

        static byte[] RandomBytes(int size)
        {
            using var rng=RandomNumberGenerator.Create();
            var bytes=new byte[size];rng.GetBytes(bytes);return bytes;
        }
        static string Encode(byte[] data)=>Encoders.Base58.EncodeData(data);
        static byte[] Decode(string value)=>Encoders.Base58.DecodeData(value);

        [SetUp]public void Start()
        {
            remote=RandomBytes(32);
            phone=new PhantomSession(link=>{
                var uri=new Uri(link);
                Assert.AreEqual("https://phantom.com",uri.GetLeftPart(UriPartial.Authority));
                method=uri.AbsolutePath;
                query=uri.Query.Substring(1).Split('&').Select(p=>p.Split('='))
                    .ToDictionary(p=>p[0],p=>Uri.UnescapeDataString(p[1]));
                Assert.AreEqual("devnet",query["cluster"]);
                route=query["redirect_link"];
                Assert.IsTrue(route.StartsWith("divineeclipse://",StringComparison.Ordinal));
                Assert.AreEqual(32,route.Split('/').Last().Length);
                shared=MontgomeryCurve25519.KeyExchange(Decode(query["dapp_encryption_public_key"]),remote);
            });
        }
        [TearDown]public void End(){phone.Logout();Array.Clear(remote,0,remote.Length);}
        string Answer(string payload)
        {
            var nonce=RandomBytes(24);
            var box=XSalsa20Poly1305.Encrypt(Encoding.UTF8.GetBytes(payload),shared,nonce);
            return route+"?phantom_encryption_public_key="+Encode(MontgomeryCurve25519.GetPublicKey(remote))+
                "&nonce="+Encode(nonce)+"&data="+Encode(box);
        }
        string Payload()=>Encoding.UTF8.GetString(XSalsa20Poly1305.TryDecrypt(Decode(query["payload"]),shared,Decode(query["nonce"])));
        async Task Connect()
        {
            var connect=phone.Login();
            Assert.AreEqual("/ul/v1/connect",method);
            Assert.AreEqual("divineeclipse://app",query["app_url"]);
            StringAssert.StartsWith("divineeclipse://onPhantomConnected/",route);
            var url=Answer("{\"public_key\":\""+Player+"\",\"session\":\""+Session+"\"}");
            phone.Receive(url.Replace("divineeclipse:", "different:"));
            phone.Receive(url.Replace("onPhantomConnected","messageSigned"));
            Assert.IsFalse(connect.IsCompleted);
            phone.Receive(url);phone.Receive(url);
            Assert.AreEqual(Player,await connect);
        }
        [Test]public async Task ExactChallengeAndTwoSignerDepositSurviveTheEncryptedRoundTrip()
        {
            await Connect();
            string first=route;
            byte[] message=Encoding.UTF8.GetBytes("offline validation only");
            byte[] sig=Convert.FromBase64String("pf3eO6pVz/JKo9NmQ5iW6QZ+V17GiWkFhTSM+UfLX/paFzzgAZ4ihVe+3hmuRKstWP8Vt8nazmgXS6fqXQawBw==");
            var sign=phone.SignMessage(message);
            Assert.AreEqual("/ul/v1/signMessage",method);
            StringAssert.Contains(Encode(message),Payload());
            StringAssert.Contains(Session,Payload());
            Assert.AreNotEqual(route,first);
            phone.Receive(Answer("{\"signature\":\""+Encode(sig)+"\"}"));
            Assert.AreEqual(Encode(sig),SolanaWallet.VerifyChallenge(Player,message,await sign));
            byte[] unsigned=Convert.FromBase64String(OnlineWalletTests.Wire);
            byte[] signed=(byte[])unsigned.Clone();
            Convert.FromBase64String("cFzdAgSRhyWT2a2U7h/l3Dlf4eSNADJYwzkZ/HjwO94huar8B3pJVeF/YrgEzPMdD46bEuC++8mJOAYBdigbAw==").CopyTo(signed,1);
            var pay=phone.SignTicket(unsigned);
            Assert.AreEqual("/ul/v1/signTransaction",method);
            StringAssert.Contains(Encode(unsigned),Payload());
            StringAssert.Contains(Session,Payload());
            phone.Receive(Answer("{\"transaction\":\""+Encode(signed)+"\"}"));
            Assert.IsNotEmpty(TicketPayment.VerifyResponse(unsigned,await pay,Player));
        }
        [TestCase("errorCode=4001&errorMessage=cancelled")]
        [TestCase("errorMessage=declined")]
        [TestCase("data=x&data=y")]
        [TestCase("nonce=invalid&data=garbled")]
        public async Task RejectBadOrDeclinedResponseWithoutWaitingForTimeout(string queryString)
        {
            var wait=phone.Login();
            phone.Receive(route+"?"+queryString);
            try{await wait;Assert.Fail();}
            catch(InvalidOperationException e){Assert.AreEqual("WALLET_RESPONSE",e.Message);}
            Assert.IsNull(phone.Address);
        }
        [Test]public async Task APreviousRequestCannotApproveTheNextOne()
        {
            await Connect();
            var msg=new byte[]{1,2,3};
            var a=phone.SignMessage(msg);
            var old=Answer("{\"signature\":\""+Encode(new byte[64])+"\"}");
            phone.Receive(route+"?errorCode=4001");
            try{await a;Assert.Fail();}
            catch(InvalidOperationException e){Assert.AreEqual("WALLET_RESPONSE",e.Message);}
            var b=phone.SignMessage(msg);
            phone.Receive(old);
            Assert.IsFalse(b.IsCompleted);
            phone.Logout();
            try{await b;Assert.Fail();}catch(OperationCanceledException){ }
            Assert.IsNull(phone.Address);
        }
        [Test]public async Task RefuseModifiedEncryptedResponse()
        {
            var a=phone.Login();
            var url=Answer("{}");
            phone.Receive(url.Substring(0,url.Length-1)+(url.Last()=='1'?'2':'1'));
            try{await a;Assert.Fail();}
            catch(InvalidOperationException e){Assert.AreEqual("WALLET_RESPONSE",e.Message);}
            Assert.IsNull(phone.Address);
        }
    }
}
