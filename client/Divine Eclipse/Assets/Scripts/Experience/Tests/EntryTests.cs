using System;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Net;
using NUnit.Framework;

namespace DivineEclipse.Experience.Tests
{
    public class EntryTests
    {
        sealed class Memory:IJournalStore
        {
            public Account player;
            public Account Read(string name)=>player??new Account{wallet=name};
            public void Save(Account account)=>player=account;
        }
        long ms;
        MockBackend backend;
        PlayerJourney app;
        Memory disk;
        [SetUp]public void Begin(){ms=1800000000000L;disk=new Memory();Restart();}
        [TearDown]public void End()=>app.Dispose();
        void Restart()
        {
            app?.Dispose();
            backend=new MockBackend(disk,()=>ms,0);
            app=new PlayerJourney(backend);
            Run(app.Boot(false,disk.player?.wallet));
        }
        static void Run(Task t)=>t.GetAwaiter().GetResult();
        void Visit(Page p){Assert.That(app.Flow.Here,Is.EqualTo(p),app.Flow.Message);}
        void Advance(int seconds)
        {
            ms+=seconds*1000L;app.Tick(seconds);
        }
        void Seen()
        {
            app.Play();app.Accept();Run(app.SignIn("sundial"));
            Run(app.Profile("Nova","PE","Zeus"));Visit(Page.Tutorial);
            Run(app.CompleteTutorial());Visit(Page.Home);
            Run(app.OpenWallet());Visit(Page.Wallet);
            Run(app.Grant());Visit(Page.Wallet);
            app.OpenStake();Visit(Page.Stake);
        }
        [Test]public void ConfigPreviewAgreesWithPrototypeInBaseUnits()
        {
            var r=app.Rules;
            foreach(long n in new long[]{0,1,2,3,99999,123456,1000000,3000000,r.midpoint,r.maxEntryStake})
            {
                var a=ArmorPreview.Preview(r,n);
                var b=backend.Quote(n).GetAwaiter().GetResult();
                Assert.That(ArmorPreview.Matches(a,b),Is.True);
                Assert.That(a.pieceValues.Sum(),Is.EqualTo(n));
                Assert.That(Usdc.Parse(Usdc.Digits(n),out var again)&&again==n);
            }
            Assert.That(Usdc.Parse("1.1234567",out _),Is.False);
            Assert.That(Usdc.Parse("-1",out _),Is.False);
        }
        [Test] public void FollowAssignmentAfterRestartAndRejectDuplicatePayment()
        {
            Seen();app.PreviewStake(3000001);
            Run(app.Join(false));Visit(Page.Queue);
            Advance(app.Rules.botFillSeconds-1);
            Assert.That(app.Found,Is.False);
            Restart();Run(app.ResumeRoom());Visit(Page.Queue);
            Advance(1);Run(app.OpenDraft());Visit(Page.Draft);
            string hero=app.Champion;
            long end=app.Match.EndsAt;
            Advance(9);Run(app.Choose(null));Visit(Page.Payment);
            Assert.That(app.Champion,Is.EqualTo(hero));
            Assert.That(app.SecondsLeft,Is.EqualTo(end-app.Now));
            app.Force(Scenario.PaymentRejected);Run(app.Pay());
            Assert.That(app.Flow.Message,Is.EqualTo("PAYMENT_REJECTED"));
            Assert.That(app.Account.balance,Is.EqualTo(20000000));
            app.Force(Scenario.Normal);Run(app.Pay());Run(app.Pay());
            Assert.That(app.Account.balance,Is.EqualTo(14999999));
            Assert.That(app.Account.activity.Count(a=>a.type=="ticket"),Is.EqualTo(1));
            Advance(2);Visit(Page.Loading);
            Restart();Run(app.ResumeRoom());Visit(Page.Loading);
            Assert.That(app.Champion,Is.EqualTo(hero));
        }
        [Test]public void WalletLimitsAndQueueTimeout()
        {
            Seen();
            Assert.That(app.CheckStake(15000001),Is.EqualTo("STAKE_OUT_OF_RANGE"));
            app.Go(Page.Wallet);Run(app.Grant());
            Assert.That(app.Flow.Message,Is.EqualTo("FAUCET_NOT_NEEDED"));
            app.OpenStake();Run(app.Join(false));Run(app.CancelSearch());Visit(Page.Home);
            app.OpenStake();app.Force(Scenario.QueueTimeout);Run(app.Join(false));
            Advance(app.Rules.queueTimeout);
            Assert.That(app.Flow.Message,Is.EqualTo("QUEUE_TIMEOUT"));
            Assert.That(app.Account.queued,Is.False);
        }
        [Test] public void DraftTimeoutCannotSpend()
        {
            Seen();Run(app.Join(true));Run(app.OpenDraft());
            Advance(app.Rules.fundingSeconds);Visit(Page.Cancelled);
            Assert.That(app.Account.balance,Is.EqualTo(app.Rules.faucet));
            Assert.That(app.Selected.refund,Is.Zero);
        }
        [Test]public void LockedAndExpired()
        {
            Seen();app.Force(Scenario.ChampionTaken);Run(app.Join(true));Run(app.OpenDraft());
            var locked=app.Match.Draft.champions.First(c=>!string.IsNullOrEmpty(c.takenBy));
            Run(app.Choose(locked.champion));
            Assert.That(app.Flow.Message,Is.EqualTo("CHAMPION_TAKEN"));
            app.Force(Scenario.Normal);
            Run(app.Choose(app.Champion));Visit(Page.Payment);
            app.Flow.Go(Page.Draft);Run(app.Choose(app.Champion));
            Assert.That(app.Flow.Message,Is.EqualTo("ALREADY_PICKED"));
            Run(app.Choose(null));Visit(Page.Payment);
            app.Force(Scenario.PaymentExpired);Run(app.Pay());Advance(1);
            Visit(Page.Cancelled);
            Assert.That(app.Account.balance,Is.EqualTo(app.Rules.faucet));
        }
    }
}
