using System;
using System.Linq;
using System.Text;
using NUnit.Framework;
using DivineEclipse.Net;
using DivineEclipse.Chain;

namespace DivineEclipse.Experience.Tests
{
    public sealed class OnlineWalletTests
    {
        // Public signatures from throwaway offline accounts. Blockhash zero, expiry 55, no usable transaction.
        internal const string Player="osJmsWjpr3meQnKnbW18SPQTucKVaJc769mMkdaBiwh";
        internal const string Wire="AgAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAADIvEaw4y9s/le5lYnvnxoU10TmSZTnvTZakkZ2d1Aj/nV3euxZorPkH12fxgPrU5OCjGHTde/lMurRf1aBMnYOAgEDCAwBmVEJXY/aWEVSXXFxhG3aqG6smhzHRgimlj8tezUILL6lhHjT4NdeKIjtbdSNGXnD6hO+RiwnOXfZrp8QB2lXaCzGZPySmmy2c/dYKv5K2SXzjiyOtYMTtUyXtHAHYlHk2vYQoHaajbegUVawxGoC+3D9fbyDNw2eHlZVuEKX2yXIRhFTmWzQ3sv5x3BF0AuursrPV7l7gVtOKMS43U47RCyzkSFX8TqTPQE0KC0DK1/+zQGi2/G3eQYI3wAup4ZW6c1rOpIKI+tBIy/KedE4plCXrBnYKEG0c+3wYD7mBt324ddloZPZy+FGzut5rBy0he1fWzeROoz1hX7/AKkAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAEGBwABAgUEAwcZ8iPGiVLh8rYCwMYtAAAAAAA3AAAAAAAAAA==";
        const string Signer="41fYkijsezibZtsdBnSihnGqezq2Ft5poGJZr1hSZYqW";
        const string Program="A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9";
        static ConfigReply Config()=>new ConfigReply{mint=ChainBalances.DevnetUsdc,cluster="devnet",ledger="magicblock",
            treasury=Signer,program=Program,maxEntryStake=15000000,ticket=2000000};
        static IntentReply Quote()=>new IntentReply
        {
            ticket=2000000,stake=1000000,amount=3000000,chain=new ChainInfo{state="offered",until=55,seat=2,
                mint=ChainBalances.DevnetUsdc,cluster="devnet",program=Program,treasury=Signer,
                room="6tCbwsGxy3X2hagqZtpfeSRWK7PLA9T5KufREUTQMVe1",matchKey="b1310e3ddf2dc7a0b463eb98a222375f6584d3c6ba43e103af3d55f9d2c7335f",wire=Wire}
        };
        [Test]public void BrowserGuidanceDistinguishesMissingExtensionFromDisabledServer()
        {
            const UnityEngine.RuntimePlatform web=UnityEngine.RuntimePlatform.WebGLPlayer;
            Assert.AreEqual("online.disabled",JourneySurface.WalletHint(web,false,false));
            Assert.AreEqual("online.browser",JourneySurface.WalletHint(web,true,false));
            Assert.AreEqual("online.unverified",JourneySurface.WalletHint(web,true,true));
            Assert.AreEqual("online.desktop",JourneySurface.WalletHint(UnityEngine.RuntimePlatform.OSXPlayer,true,false));
        }

        [Test]public void HistoryRestoresOlderHeroesAndDoesNotKeepAWithdrawnOutcome()
        {
            var a=new Account{wallet="sun"};
            var rows=new[]{
                new HistoryRow{id="m1",mode="simulated",champion="Inti",pantheon="Inca",place=3,
                    payout=910000,endedAt=1797548085,state="Settled"},
                new HistoryRow{id="m2",mode="simulated",champion="Ra",pantheon="Egyptian",place=1,
                    payout=3300000,endedAt=1797550927,state="Settled"}
            };
            a.MergeHistory(rows,"simulated");
            var first=a.history[0];
            first.breakdown=true;
            a.MergeHistory(rows.Reverse().ToArray(),"simulated");
            Assert.That(a.history.Count,Is.EqualTo(2));
            Assert.AreSame(first,a.history[0]);
            Assert.AreEqual("Inti",a.history[1].champion);
            Assert.AreEqual("Inca",a.history[1].pantheon);
            Assert.AreEqual(1797548085L,a.history[1].time);
            rows[1].state="Cancelled";rows[1].payout=2000000;rows[1].place=0;
            a.MergeHistory(rows,"simulated");
            Assert.AreEqual("Cancelled",a.history[0].state);
            Assert.IsFalse(a.history[0].breakdown);
            Assert.AreEqual(0,a.history[0].place);
            Assert.Throws<InvalidOperationException>(()=>a.MergeHistory(rows,"solana"));
        }

        [Test]public void TiedChampionsKeepTheirServerRank()
        {
            var result=new Receipt{standings=new[]{"one","two","three","four"}};
            result.SetPlaces("two",new[]{1,1,3,4});
            Assert.AreEqual(1,result.place);
            Assert.AreEqual(1,result.RankAt(1));
            Assert.AreEqual(3,result.RankAt(2));
            Assert.Throws<InvalidOperationException>(()=>result.SetPlaces("one",new[]{1,1,2,3}));
        }

        [Test]public void TwoSignaturesBindThePdaAccountsPriceAndExpiration()
        {
            var c=Config();var q=Quote();
            Assert.That(TicketPayment.Trusted(c),Is.False);
            Assert.Throws<InvalidOperationException>(()=>TicketPayment.Inspect(q,c,Player,2,1));
            byte[] raw=TicketPayment.InspectOfflineFixture(q,c,Player,2,1);
            Assert.That(raw.Length,Is.EqualTo(457));
            var signed=(byte[])raw.Clone();
            Convert.FromBase64String("cFzdAgSRhyWT2a2U7h/l3Dlf4eSNADJYwzkZ/HjwO94huar8B3pJVeF/YrgEzPMdD46bEuC++8mJOAYBdigbAw==").CopyTo(signed,1);
            Assert.That(TicketPayment.VerifyResponse(raw,signed,Player),Is.Not.Empty);
            Assert.Throws<InvalidOperationException>(()=>TicketPayment.InspectOfflineFixture(q,c,Player,2,55));
            foreach(int i in new[]{0,1,65,129,132,133,166,211,372,389,421,422,425,429,432,440,441,449,456})
            {
                var bad=(byte[])raw.Clone();bad[i]^=1;q.chain.wire=Convert.ToBase64String(bad);
                Assert.Throws<InvalidOperationException>(()=>TicketPayment.InspectOfflineFixture(q,c,Player,2,1));
                bad=(byte[])signed.Clone();bad[i]^=1;
                Assert.Throws<InvalidOperationException>(()=>TicketPayment.VerifyResponse(raw,bad,Player));
            }
            q=Quote();q.amount++;
            Assert.Throws<InvalidOperationException>(()=>TicketPayment.InspectOfflineFixture(q,c,Player,2,1));
            q=Quote();q.chain.matchKey=new string('0',64);
            Assert.Throws<InvalidOperationException>(()=>TicketPayment.InspectOfflineFixture(q,c,Player,2,1));
            Assert.Throws<InvalidOperationException>(()=>TicketPayment.InspectOfflineFixture(Quote(),c,Player,1,1));
        }
        [Test]public void DetachedAndMwaPayloadsRequireTheSameChallenge()
        {
            byte[] message=Encoding.UTF8.GetBytes("offline validation only");
            byte[] sig=Convert.FromBase64String("pf3eO6pVz/JKo9NmQ5iW6QZ+V17GiWkFhTSM+UfLX/paFzzgAZ4ihVe+3hmuRKstWP8Vt8nazmgXS6fqXQawBw==");
            string expected=SolanaWallet.VerifyChallenge(Player,message,sig);
            Assert.That(SolanaWallet.VerifyChallenge(Player,message,message.Concat(sig).ToArray()),Is.EqualTo(expected));
            Assert.Throws<InvalidOperationException>(()=>SolanaWallet.VerifyChallenge(Signer,message,sig));
            sig[0]^=128;
            Assert.Throws<InvalidOperationException>(()=>SolanaWallet.VerifyChallenge(Player,message,sig));
        }
        [Test]public void ReviewNeverFinalizesFromLocalMoneyOrUnverifiedLinks()
        {
            var ticket=new Receipt{mode="solana",payout=450000};
            var proof=new ProofReply{status="held",pendingAmount=ticket.payout};
            ReceiptProof.Apply(ticket,proof);
            Assert.That(ticket.complete,Is.False);
            proof.status="delayed";ReceiptProof.Apply(ticket,proof);Assert.That(ticket.complete,Is.False);
            proof.status="confirmed";proof.anchored=true;proof.pendingAmount=0;
            proof.settlement=new string('A',86);proof.settlementUrl=ReceiptProof.Transaction(proof.settlement);
            proof.ledgerUrl=ReceiptProof.Transaction(new string('B',87),true);
            Assert.Throws<InvalidOperationException>(()=>ReceiptProof.Apply(ticket,proof));
            proof.payout=proof.settlement;proof.payoutUrl=proof.settlementUrl;
            ReceiptProof.Apply(ticket,proof);Assert.That(ticket.complete,Is.True);
            proof.payoutUrl="https://example.invalid/";
            Assert.Throws<InvalidOperationException>(()=>ReceiptProof.Apply(ticket,proof));
            Assert.That(ReceiptProof.LedgerSignature(proof.ledgerUrl+"&network=other"),Is.Null);
            Assert.That(ReceiptProof.Transaction("../settings"),Is.Null);
            var simulated=new Receipt{mode="simulated"};
            ReceiptProof.Apply(simulated,new ProofReply{status="local"});
            Assert.That(simulated.complete,Is.True);
            Assert.That(simulated.proof.anchored,Is.False);
        }
    }
}
