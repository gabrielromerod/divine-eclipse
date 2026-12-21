using System;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Net;
using NUnit.Framework;

namespace DivineEclipse.Experience.Tests
{
    public class EntryTests
    {
        [Test]
        public void ForgeAndEntryExplainTheBalanceThatCanActuallyBeSpent()
        {
            const string code="BALANCE_SHORT";
            Assert.That(Arena.Words.Has("forge.earn"),Is.True);
            Assert.That(JourneySurface.NoticeFor(Page.Match,code),Is.EqualTo(Arena.Words.T("forge.earn")));
            Assert.That(JourneySurface.NoticeFor(Page.Payment,code),Is.EqualTo(Arena.Words.Describe(code)));
            Assert.That(JourneySurface.NoticeFor(Page.Match,"NOT_AT_SHOP"),Is.EqualTo(Arena.Words.Describe("NOT_AT_SHOP")));
            Assert.That(JourneySurface.NoticeFor(Page.Match,"forge.interrupt"),Is.EqualTo(Arena.Words.T("forge.interrupt")));
        }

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
            Run(app.Profile("Nova","PE","Zeus"));Visit(Page.Home);app.Tutorial();Visit(Page.Tutorial);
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
        [Test] public void ExpandedRosterAndCustomArmorReplay()
        {
            Seen();Run(app.Join(true));Run(app.OpenDraft());
            Assert.That(app.Match.Draft.champions.Length,Is.EqualTo(16));
            Assert.That(app.Match.Draft.champions.Count(c=>c.pantheonMine),Is.EqualTo(4));
            Run(app.Choose("Horus"));Visit(Page.Payment);
            Assert.That(app.Match.Roster.Select(p=>p.pantheon).Distinct().Count(),Is.EqualTo(4));
            Run(app.OpenEquipment());
            Assert.That(app.Equipment.slots.Length,Is.EqualTo(3));
            Assert.That(app.Equipment.slots.All(s=>s.options.Length==4),Is.True);
            Run(app.SetEquipment(new long[]{1,0,0}));
            Assert.That(app.Flow.Message,Is.EqualTo("BAD_LOADOUT"));
            Run(app.SetEquipment(new long[]{3000000,1000000,0}));
            Assert.That(app.Due,Is.EqualTo(app.Rules.ticket+4000000));
            Restart();Visit(Page.Home);Run(app.ResumeRoom());Visit(Page.Draft);
            Assert.That(app.Match.Roster.Where(p=>p.wallet!=app.Account.wallet).All(p=>p.stake==0),Is.True);
            Run(app.Choose(null));Run(app.OpenEquipment());
            Assert.That(app.Equipment.slots.Select(s=>s.chosen),Is.EqualTo(new[]{2,1,0}));
            app.CloseEquipment();Run(app.Pay());
            Assert.That(app.Paid,Is.True);
            long balance=app.Rules.faucet-app.Rules.ticket-4000000;
            Assert.That(app.Account.balance,Is.EqualTo(balance));
            Restart();Run(app.ResumeRoom());Visit(Page.Loading);
            Assert.That(app.Champion,Is.EqualTo("Horus"));
            Assert.That(app.Account.balance,Is.EqualTo(balance));
        }
        [Test] public void SimulatedIntentRetainsNullChain()
        {
            Assert.That(Calls.ParseIntent("{\"chain\":null}").chain,Is.Null);
            Assert.That(Calls.ParseIntent("{}").chain,Is.Null);
            Assert.That(Calls.ParseIntent("{\"chain\":{\"cluster\":\"devnet\"}}").chain.cluster,Is.EqualTo("devnet"));
        }
        [Test] public void DevnetIntentsRejectUnexpectedNetworkMintAndTotal()
        {
            var intent=new IntentReply{ticket=2000000,amount=2000000,chain=new ChainInfo{
                treasury="fixture",cluster="devnet",mint=Chain.ChainBalances.DevnetUsdc}};
            Assert.DoesNotThrow(()=>LiveBackend.ValidateDevnet(intent));
            intent.chain.cluster="mainnet-beta";
            Assert.Throws<InvalidOperationException>(()=>LiveBackend.ValidateDevnet(intent));
            intent.chain.cluster="devnet";intent.chain.mint="other";
            Assert.Throws<InvalidOperationException>(()=>LiveBackend.ValidateDevnet(intent));
            intent.chain.mint=Chain.ChainBalances.DevnetUsdc;intent.amount++;
            Assert.Throws<InvalidOperationException>(()=>LiveBackend.ValidateDevnet(intent));
            intent.chain=null;
            Assert.Throws<InvalidOperationException>(()=>LiveBackend.ValidateDevnet(intent));
        }
        [Test]public void LockedAndExpired()
        {
            Seen();app.Force(Scenario.ChampionTaken);Run(app.Join(true));Run(app.OpenDraft());
            Assert.That(app.Match.Draft.champions.Count(c=>!string.IsNullOrEmpty(c.takenBy)),Is.EqualTo(4));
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
