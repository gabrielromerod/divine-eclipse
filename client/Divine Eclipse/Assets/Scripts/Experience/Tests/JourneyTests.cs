using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Arena;
using NUnit.Framework;

namespace DivineEclipse.Experience.Tests
{
    public class JourneyTests
    {
        long ms;
        string directory;
        JournalStore store;
        MockBackend host;
        const string Who="pilgrim";
        [SetUp] public void Open()
        {
            ms=1800000000000L;
            directory=Path.Combine(Path.GetTempPath(),"journey-"+Guid.NewGuid().ToString("N"));
            store=new JournalStore(directory);
            host=Login();
        }
        [TearDown] public void Close(){host?.Dispose();if(Directory.Exists(directory))Directory.Delete(directory,true);}
        static void Do(Task task)=>task.GetAwaiter().GetResult();
        static T Read<T>(Task<T> task)=>task.GetAwaiter().GetResult();
        static void Refused(Task task,string code)=>Assert.That(Assert.Throws<InvalidOperationException>(()=>Do(task)).Message,Is.EqualTo(code));
        MockBackend Login()
        {
            var h=new MockBackend(store,()=>ms,0);
            var c=Read(h.Challenge(Who));
            Do(h.Verify(Who,c.challenge,"dev:"+Who+":"+c.challenge));
            return h;
        }
        void Relaunch(){host.Dispose();host=Login();}
        string Room()
        {
            Do(host.SaveProfile("Pilot","PE","Zeus"));
            Do(host.CompleteTutorial());
            Do(host.Faucet());
            return Read(host.Queue(2000000,true)).matchId;
        }
        void Pay(string id)
        {
            Do(host.Pick(id,"Zeus"));Refused(host.Pick(id,"Ra"),"ALREADY_PICKED");
            var intent=Read(host.PaymentIntent(id));
            Do(host.PaymentConfirm(id,intent.reference));
            Do(host.PaymentConfirm(id,intent.reference));
            Assert.That(host.User.balance,Is.EqualTo(16000000L));
        }
        [TestCase(0L)]
        [TestCase(150000L)]
        public void AForfeitAppearsExactlyOnceInTheItemizedPayout(long previousShare)
        {
            var ledger=new LedgerView(Who,"m1","test");
            string earnings=Divine.Core.Accounts.Earnings(Who);
            string returned=Divine.Core.Accounts.Returned(Who);
            const long protectedArmor=3000000L, forfeited=550000L;
            void Entry(string id,string kind,params Divine.Core.LedgerEntry[] rows)=>
                ledger.Apply(ledger.Seq+1,id,kind,rows,0);
            Entry("m1:join:"+Who,"join",
                new Divine.Core.LedgerEntry("external","pot",2000000L),
                new Divine.Core.LedgerEntry("external",Divine.Core.Accounts.Armor(Who),protectedArmor));
            Entry("contract","credit_contract",new Divine.Core.LedgerEntry("contracts",earnings,forfeited-previousShare));
            if(previousShare!=0)Entry("earlier","forfeit",new Divine.Core.LedgerEntry("forfeit",earnings,previousShare));
            Entry("quit","forfeit",
                new Divine.Core.LedgerEntry(Divine.Core.Accounts.Armor(Who),returned,protectedArmor),
                new Divine.Core.LedgerEntry(earnings,"forfeit",forfeited));
            Entry("payout","settle_payout",new Divine.Core.LedgerEntry(returned,"external",protectedArmor));
            var r=ledger.Receipt(Array.Empty<string>(),
                new System.Collections.Generic.Dictionary<string,long>{{Who,protectedArmor}},"Settled",0);
            Assert.That(r.forfeit,Is.EqualTo(forfeited));
            Assert.That(r.share,Is.EqualTo(previousShare));
            Assert.That(r.OtherActivity,Is.EqualTo(forfeited-previousShare));
            Assert.That(r.prize+r.returned+r.share+r.OtherActivity-r.forfeit,Is.EqualTo(r.payout));
            Assert.That(r.Net,Is.EqualTo(-2000000L));
        }
        [Test]public void LatePaymentShowsOneRefundAndNoNetWin()
        {
            var ledger=new LedgerView(Who,"m1","test");
            var legs=new[]{
                new Divine.Core.LedgerEntry("external",Divine.Core.Accounts.Returned(Who),3000000),
                new Divine.Core.LedgerEntry(Divine.Core.Accounts.Returned(Who),"external",3000000)
            };
            ledger.Apply(1,"m1:refund:"+Who,"late_refund",legs,1797550927);
            Assert.IsFalse(ledger.Apply(1,"m1:refund:"+Who,"late_refund",legs,1797550988));
            Assert.AreEqual(3,ledger.Rows.Count);
            Assert.AreEqual(0L,ledger.Rows.Sum(r=>r.amount));
            var r=ledger.Receipt(Array.Empty<string>(),new System.Collections.Generic.Dictionary<string,long>{{Who,3000000}},
                "Cancelled",1797550927);
            Assert.AreEqual(0L,r.Net);
            Assert.AreEqual(3000000L,r.refund);
            Assert.AreEqual(1000000L,r.stake);
        }

        [Test]public void EveryoneLeavingShowsTheRefundApartFromProtectedArmor()
        {
            var ledger=new LedgerView(Who,"m1","test");
            string returned=Divine.Core.Accounts.Returned(Who);
            ledger.Apply(1,"m1:join:"+Who,"join",new[]{
                new Divine.Core.LedgerEntry("external","pot",2000000),
                new Divine.Core.LedgerEntry("external",Divine.Core.Accounts.Armor(Who),1000000)},0);
            ledger.Apply(2,"m1:refund","refund_all_abandoned",new[]{new Divine.Core.LedgerEntry("pot",returned,2000000)},0);
            ledger.Apply(3,"m1:pay","settle_payout",new[]{new Divine.Core.LedgerEntry(returned,"external",3000000)},0);
            var r=ledger.Receipt(Array.Empty<string>(),new System.Collections.Generic.Dictionary<string,long>{{Who,3000000}},
                "Settled",1797550927);
            Assert.AreEqual(1000000L,r.returned);
            Assert.AreEqual(2000000L,r.refund);
            Assert.AreEqual(0L,r.OtherActivity);
        }

        [Test] public void FullJourneyAndSettlementAreIdempotent()
        {
            IGameBackend backend=host;
            Assert.That(Read(backend.Config()).roomSize,Is.EqualTo(4));
            Refused(host.Queue(0,true),"TUTORIAL_REQUIRED");
            var id=Room();
            Assert.That(host.Current.Roster.Length,Is.EqualTo(4));
            Pay(id);
            Assert.That(host.Current.Phase,Is.EqualTo(Phase.Preparation));
            Assert.That(host.Current.Simulation.Player.Alive,Is.True);
            host.Input(new GroundPoint(.125f,.25f));
            ms+=1100;host.Step(1.1f);host.Attack(default);
            ms+=5000;host.Step(5);
            host.Input(default);host.Ability(1,default,true);
            host.Checkpoint();
            var hash=host.User.run.digest;
            var pos=host.Current.Simulation.Player.position;
            Relaunch();
            Assert.That(host.User.run.digest,Is.EqualTo(hash));
            Assert.That(host.Current.Simulation.Player.position.Distance(pos),Is.LessThan(.00001f));
            Assert.That(host.User.name,Is.EqualTo("Pilot"));
            Assert.That(host.User.tutorial,Is.True);
            host.Force(Scenario.Duplicate);
            ms+=host.Rules.preparationSeconds*1000;
            host.Step(1);Assert.That(host.Current.Phase,Is.EqualTo(Phase.Combat));
            host.Checkpoint();
            ms+=1000000;
            var afterCrash=Login();
            host.Step(1);
            var a=Read(host.Settlement(id));
            var b=Read(afterCrash.Settlement(id));
            Assert.That(a.state,Is.EqualTo("Settled"));
            Assert.That(b.payout,Is.EqualTo(a.payout));
            CollectionAssert.AreEqual(a.standings,b.standings);
            CollectionAssert.AreEqual(host.User.activity.Select(e=>e.eventId),afterCrash.User.activity.Select(e=>e.eventId));
            afterCrash.Dispose();Relaunch();
            Assert.That(host.User.history.Count,Is.EqualTo(1));
            Assert.That(host.User.balance,Is.EqualTo(20000000L+a.Net));
            Assert.That(host.User.wins,Is.EqualTo(a.place==1?1:0));
            Assert.That(a.price,Is.EqualTo(2000000));
            Assert.That(a.stake,Is.EqualTo(2000000));
            Assert.That(host.User.activity.GroupBy(e=>e.eventId).Max(g=>g.Count()),Is.EqualTo(1));
            Assert.That(Read(host.Queue(0,true)).matchId,Is.Not.EqualTo(id));
        }
        [Test] public void InterruptedFundingNeverCharges()
        {
            var id=Room();
            var intent=Read(host.PaymentIntent(id));
            Relaunch();
            Assert.That(Read(host.PaymentIntent(id)).reference,Is.EqualTo(intent.reference));
            ms+=host.Rules.fundingSeconds*1000;
            Relaunch();
            Assert.That(host.User.openMatchId,Is.Null);
            Assert.That(host.User.balance,Is.EqualTo(20000000));
            Assert.That(Read(host.Result(id)).refund,Is.Zero);
        }
        [Test] public void RefundOnce()
        {
            var id=Room();Pay(id);
            host.Force(Scenario.Cancelled);Relaunch();
            Assert.That(host.User.balance,Is.EqualTo(20000000));
            Assert.That(Read(host.Settlement(id)).refund,Is.EqualTo(4000000));
            Assert.That(host.User.activity.Count(e=>e.type=="refund"),Is.EqualTo(1));
        }
        [Test] public void AbandonmentReturnsIntactStakeWithoutTicket()
        {
            var id=Room();Pay(id);Do(host.Leave(id));Relaunch();
            Assert.That(host.Current.Abandoned,Is.True);
            Refused(host.Resume(id,0),"RESUME_EXPIRED");
            ms+=1000000;host.Step(1);
            var r=Read(host.Settlement(id));
            Assert.That(r.place,Is.Zero);Assert.That(r.payout,Is.EqualTo(r.stake));
            Assert.That(host.User.balance,Is.EqualTo(18000000));
        }
    }
}
