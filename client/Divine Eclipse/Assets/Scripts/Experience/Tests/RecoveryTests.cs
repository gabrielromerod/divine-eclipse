using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using DivineEclipse.Arena;

namespace DivineEclipse.Experience.Tests
{
    public sealed class RecoveryTests
    {
        sealed class Memory:IJournalStore
        {
            public Account Read(string who)=>new Account{wallet=who};
            public void Save(Account value){}
        }
        long ms;
        MockBackend service;
        PlayerJourney app;
        static void Done(Task task)=>task.GetAwaiter().GetResult();
        [SetUp]public void Before()
        {
            ms=1800000000000L;
            service=new MockBackend(new Memory(),()=>ms,0);
            app=new PlayerJourney(service);
            Done(app.Boot(false));app.Play();app.Accept();Done(app.SignIn("voyager"));
            Done(app.Profile("Voyager","PE","Zeus"));Done(app.CompleteTutorial());
            Done(app.OpenWallet());Done(app.Grant());app.OpenStake();app.PreviewStake(3000000);
            Done(app.Join(true));Done(app.OpenDraft());Done(app.Choose("Zeus"));
            Done(app.Pay());app.EnterArena();app.ShowArena();Advance(1);PageIs(Page.Match);
        }
        [TearDown]public void After()=>app.Dispose();
        void Advance(int seconds=0){ms+=seconds*1000;app.Tick(seconds);}
        void PageIs(Page p)=>Assert.That(app.Flow.Here,Is.EqualTo(p),app.Flow.Message);
        [TestCase(59)][TestCase(60)][TestCase(61)][TestCase(65)]
        public void OrdinaryDisconnectNeverImpliesForfeit(int gap)
        {
            string id=app.Match.Id;int seq=app.Match.Sequence;
            app.Force(Scenario.Disconnect);Advance();PageIs(Page.Reconnecting);
            Assert.That(app.ResumeLeft,Is.EqualTo(app.Rules.reconnectSeconds));
            Advance(gap);PageIs(Page.Reconnecting);
            Assert.That(app.Match.Abandoned,Is.False);
            Assert.That(app.ResumeLeft,Is.EqualTo(Math.Max(0,app.Rules.reconnectSeconds-gap)));
            Assert.That(app.Flow.Message=="RESUME_EXPIRED",Is.EqualTo(gap>=app.Rules.reconnectSeconds));
            Done(app.RetryConnection());Advance();PageIs(Page.Match);
            Assert.That(app.Match.Id,Is.EqualTo(id));
            Assert.That(app.Match.Sequence,Is.GreaterThanOrEqualTo(seq));
            app.Force(Scenario.Disconnect);Advance();app.Force(Scenario.Reconnected);Advance();
            PageIs(Page.Match);
        }
        [Test] public void LeavingEstimateTracksArmorBreaksAndATickWhileTheMenuIsOpen()
        {
            // Keep initial stake, ledger and combat untouched. Drive the displayed snapshot.
            app.Match.Armor=app.Mine.stake+500_000;
            app.Match.Earnings=0;
            var start=app.ExitEstimate;
            Assert.That(start.loss,Is.EqualTo(500_000));
            Assert.That(start.protectedArmor,Is.EqualTo(app.Mine.stake));
            app.Match.Armor=0;
            app.Match.Earnings=50_000;
            var updated=app.ExitEstimate;
            Assert.That(updated.loss,Is.EqualTo(50_000));
            Assert.That(updated.protectedArmor,Is.Zero);
            Assert.That(updated.ticket,Is.EqualTo(start.ticket));
            Assert.That(app.CanAct,Is.True);
        }
        [Test] public void DepartureWireValuesAreSnapshotIntegers()
        {
            var review=Net.DepartureReview.Abandon((183_334,1_000_000,2_000_000,2));
            var json=UnityEngine.JsonUtility.ToJson(review);
            Assert.That(json,Does.Contain("\"kind\":\"abandon\""));
            Assert.That(json,Does.Contain("\"loss\":183334"));
            Assert.That(json,Does.Contain("\"protectedArmor\":1000000"));
            Assert.That(json,Does.Contain("\"ticket\":2000000"));
            Assert.That(json,Does.Contain("\"pickups\":2"));
            Assert.That(Net.DepartureReview.Cancel().kind,Is.EqualTo("cancel"));
        }
        [Test] public void DelayedReviewKeepsPlayingUntilASecondConfirmation()
        {
            string reason=null;
            app.Alert+=key=>reason=key;
            var original=app.ExitEstimate;
            app.Match.Earnings+=50_000;
            Done(app.Abandon());
            Assert.That(reason,Is.EqualTo("EXIT_CHANGED"));
            Assert.That(app.CanAct,Is.True);
            Assert.That(app.ExitEstimate,Is.EqualTo(original));
            Assert.That(app.Match.Abandoned,Is.False);
            Done(app.Abandon());PageIs(Page.Abandoned);
        }
        [Test] public void FundingReviewCannotAbandonAPaidSeat()
        {
            var error=Assert.Throws<InvalidOperationException>(()=>Done(service.Leave(app.Match.Id,Net.DepartureReview.Cancel())));
            Assert.That(error.Message,Is.EqualTo("EXIT_CHANGED"));
            Assert.That(app.Match.Abandoned,Is.False);
        }
        [Test] public void HomeChecksTheReturnWithoutOfferingAnotherLife()
        {
            Assert.That(app.CheckingExit,Is.False);
            Done(app.Abandon());PageIs(Page.Abandoned);
            app.Go(Page.Home);
            Assert.That(app.CheckingExit,Is.True);
            Done(app.ResumeRoom());PageIs(Page.Abandoned);
            app.Go(Page.Home);Advance(1000);
            Assert.That(app.CheckingExit,Is.False);
            Done(app.ResumeRoom());PageIs(Page.Results);
            Assert.That(app.Selected.place,Is.Zero);
        }
        [Test] public void ProfileRestoresExitAndOffersTheFinalReceiptOnlyOnce()
        {
            var user=new Account();
            user.RefreshLobby(new Net.MeReply{openMatchId="m6",openMatchAbandoned=true},"simulated",12);
            Assert.That(user.openMatchAbandoned,Is.True);
            Assert.That(user.pendingResult,Is.Null);
            var done=new Net.MeReply{history=new[]{new Net.HistoryRow{
                id="m6",mode="simulated",state="Settled",payout=1_000_000,abandoned=true}}};
            user.RefreshLobby(done,"simulated",13);
            Assert.That(user.openMatchAbandoned,Is.False);
            Assert.That(user.pendingResult,Is.EqualTo("m6"));
            Assert.That(user.history.Single().place,Is.Zero);
            user.pendingResult=null;
            user.RefreshLobby(done,"simulated",14);
            Assert.That(user.pendingResult,Is.Null);
        }
        [Test] public void LedgerRestoresProtectedArmorBeforePaymentWithoutDoubleCountingIt()
        {
            var view=new LedgerView("ra","m6","test");
            var leave=new[]{new Divine.Core.LedgerEntry("armor:ra","returned:ra",1_000_000),
                new Divine.Core.LedgerEntry("armor:ra","forfeit",500_000),
                new Divine.Core.LedgerEntry("earnings:ra","forfeit",50_000)};
            Assert.That(view.Apply(1,"m6:forfeit:ra","forfeit",leave,12),Is.True);
            Assert.That(view.Apply(1,"m6:forfeit:ra","forfeit",leave,12),Is.False);
            Assert.That(view.ProtectedAtExit,Is.EqualTo(1_000_000));
            Assert.That(view.Returned,Is.Zero);
            Assert.That(view.Forfeit,Is.EqualTo(550_000));
            view.Apply(2,"m6:settle:payout","settle_payout",
                new[]{new Divine.Core.LedgerEntry("returned:ra","external",1_000_000)},24);
            Assert.That(view.Returned,Is.EqualTo(1_000_000));
        }
        [Test] public void LeavePreservesOnlyIntactEntryArmor()
        {
            long balance=app.Account.balance;
            long returnable=app.ProtectedStake;
            long loss=app.Match.Earnings+app.Match.Armor-returnable;
            Done(app.Abandon());PageIs(Page.Abandoned);
            Assert.That(app.Forfeit,Is.EqualTo(loss));
            Assert.That(app.ArmorAtExit,Is.EqualTo(returnable));
            Advance(1000);
            Assert.That(app.Account.balance,Is.EqualTo(balance+returnable));
            Done(app.Abandon());Assert.That(app.Account.history.Count,Is.EqualTo(1));
        }
        [Test] public void CancelAndRetryStatusCannotDuplicateRefundOrPayout()
        {
            app.Force(Scenario.Cancelled);Advance();PageIs(Page.Cancelled);
            Assert.That(app.Selected.refund,Is.EqualTo(5000000));
            long balance=app.Account.balance;
            var count=app.Account.activity.Count;
            app.Force(Scenario.SettlementDelayed);Done(app.Settle());PageIs(Page.Settlement);
            Assert.That(app.Flow.Message,Is.EqualTo("NOT_SETTLED"));
            app.Force(Scenario.SettlementFailed);Done(app.Settle());
            Assert.That(app.Flow.Message,Is.EqualTo("SETTLEMENT_FAILED"));
            Done(app.Settle());Done(app.Settle());Assert.That(app.Flow.State,Is.EqualTo(PanelState.Ready));
            Assert.That(app.Account.balance,Is.EqualTo(balance));Assert.That(app.Account.activity.Count,Is.EqualTo(count));
            Assert.That(app.Account.pendingResult,Is.Null);
            app.FinishView();PageIs(Page.Home);
            app.OpenStake();PageIs(Page.Stake);
        }
        [Test] public void LastDuelReachesDefeatAndPreservesEarnings()
        {
            Advance(1000);PageIs(Page.Defeat);
            Assert.That(app.Selected.place,Is.InRange(2,4));
            Assert.That(app.Selected.forfeit,Is.Zero);
            app.Results();PageIs(Page.Results);
        }
        [TestCase(false)][TestCase(true)]
        public void SpectatorExitDoesNotBecomeAnAbandonment(bool disconnected)
        {
            var g=app.Match.Simulation;
            var boss=g.Units.First(u=>u.Kind==Camp.Boss);
            for(int i=0;i<18;i++)
            {
                var delta=boss.Home.point-g.Player.position;
                app.Controls.Input(delta.Length>3?delta.Unit:default);
                Advance(1);
            }
            app.Controls.Input(default);
            Advance(app.Rules.preparationSeconds-20);
            if(disconnected)
            {
                app.Force(Scenario.Disconnect);Advance();
                for(int i=0;i<59&&g.Player.Alive;i++)Advance(1);
                Assert.That(!g.Player.Alive);
                Done(app.RetryConnection());Advance();Advance();
            }
            else for(int i=0;i<90&&app.Flow.Here==Page.Match;i++)Advance(1);
            PageIs(Page.Eliminated);Assert.That(app.FallPlace,Is.InRange(2,4));
            app.Watch();PageIs(Page.Match);Assert.That(app.CanAct,Is.False);
            Done(app.Abandon());app.Go(Page.Home);Advance(1000);
            Done(app.ResumeRoom());PageIs(Page.Results);
            Assert.That(app.Selected.place,Is.GreaterThan(1));
            Assert.That(app.Selected.forfeit,Is.Zero);
            Assert.That(app.Selected.payout,Is.GreaterThanOrEqualTo(app.AtFall));
            Done(app.Settle());PageIs(Page.Settlement);
        }
        [Test] public void ServerIssuedContractAndAgreementChecks()
        {
            Advance(app.Rules.issueSeconds);
            var issued=app.Match.Contracts.First();
            app.AcceptObjective(issued.id);app.AcceptObjective(issued.id);
            Assert.That(app.Objective(issued.id).accepted.Count(x=>x==app.Account.wallet),Is.EqualTo(1));
            string other=app.Match.Roster[1].wallet;
            var c=new Objective{kind="DivineAlliance",state="Active",expiresAt=app.Now+30,
                accepted=new[]{other,app.Account.wallet}};
            var split=new Dictionary<string,int>{{other,40},{app.Account.wallet,60}};
            Assert.That(app.ValidSplit(c,split));
            split[other]=33;split[app.Account.wallet]=67;
            Assert.That(!app.ValidSplit(c,split));
            split[other]=100;split[app.Account.wallet]=0;
            Assert.That(!app.ValidSplit(c,split));
            Assert.That(app.ForgeError(app.Rules.shop[0].price),Is.EqualTo("NOT_AT_SHOP"));
        }
    }
}
