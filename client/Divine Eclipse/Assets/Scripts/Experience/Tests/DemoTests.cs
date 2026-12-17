using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using DivineEclipse.Arena;

namespace DivineEclipse.Experience.Tests
{
    public sealed class DemoTests
    {
        DemoPlayback show;
        PlayerJourney app;
        readonly HashSet<Phase> observed=new HashSet<Phase>();
        readonly List<string> alerts=new List<string>();
        void Start(Chapter? topic,Scenario scenario=Scenario.Normal)
        {
            app?.Dispose();
            alerts.Clear();observed.Clear();
            show=new DemoPlayback(topic,scenario);
            app=new PlayerJourney(show.Adapter);app.Alert+=alerts.Add;
            show.Start(app);
            Frame();
        }
        [TearDown]public void After()=>app?.Dispose();
        void Frame(float dt=.1f)
        {
            show.Advance(dt);
            app.Tick(dt);
            if(app.Flow.Here==Page.Loading)app.ShowArena();
            observed.Add(app.Match.Phase);
        }
        void Advance(int frames)
        {for(int i=0;i<frames;i++)Frame();}
        string Trace()=>show.Topic+" "+app.Flow.Here+" "+app.Match.Phase+" "+show.Tip+" "+
            show.Clock+" "+app.Flow.Message+" "+string.Join(",",alerts.Take(3))+
            " events "+string.Join(",",app.Account?.activity?.Select(a=>a.type)??new string[0]);
        [Test] public void EachChapterHasAReachableEnding([Values]Chapter topic)
        {
            Start(topic);
            for(int i=0;i<850&&!show.Completed;i++)Frame();
            Assert.That(show.Completed,Is.True,Trace());
            Assert.That(app.Account.activity.GroupBy(r=>r.eventId).All(g=>g.Count()==1));
            Assert.That(app.Account.balance,Is.GreaterThanOrEqualTo(0));
            if(topic==Chapter.Wallet)Assert.That(observed.Contains(Phase.Delegating));
            if(topic==Chapter.Eclipse||topic==Chapter.Warning)
            {
                var clock=app.Match.Simulation.Clock;
                var end=clock.Combat?app.Rules.combatEndSeconds:app.Rules.preparationSeconds;
                Assert.That(Math.Abs(end-clock.MatchSeconds-app.SecondsLeft),Is.LessThan(1.1));
            }
            if(topic==Chapter.Wallet||topic==Chapter.Altar)
                Assert.That(app.Match.Earnings,Is.EqualTo(50000L),Trace());
            if(topic==Chapter.Delivery)Assert.That(app.Match.Earnings,Is.EqualTo(600000L));
            if(topic==Chapter.Alliance)
            {
                Assert.That(app.Match.Earnings,Is.EqualTo(480000L));
                var c=app.Match.Contracts.First(x=>x.kind=="DivineAlliance");
                Assert.That(c.paid,Is.EqualTo(800000L));
                Assert.That(c.lockedSplit.Values.Sum(),Is.EqualTo(100));
            }
            if(topic==Chapter.Explorer||topic==Chapter.Guardian||topic==Chapter.ChampionHunt)
                {
                long reward=app.Rules.contracts.Single(c=>c.kind==topic.ToString()).reward;
                Assert.That(app.Account.activity.Single(a=>a.type=="contract").amount,Is.EqualTo(reward));
                Assert.That(app.Match.Earnings,Is.EqualTo(reward+app.Account.activity.Where(e=>e.type=="armorBreak").Sum(e=>e.amount)));
            }
            if(topic==Chapter.Loot)Assert.That(app.Match.Earnings,Is.EqualTo(app.Rules.drop));
            if(topic==Chapter.Break)Assert.That(app.Account.activity.Any(r=>r.type=="armorBreak"));
            if(topic==Chapter.Forge)
            {
                Assert.That(show.Interrupted);CollectionAssert.Contains(alerts,"forge.interrupt");
                Assert.That(app.Account.activity.Count(r=>r.type=="armorBuy"),Is.EqualTo(1));
                Assert.That(app.Match.Earnings,Is.EqualTo(350000L));
            }
            if(topic==Chapter.Relic)
            {
                Assert.That(show.Interrupted,Is.True,Trace());Assert.That(app.Match.Earnings,Is.GreaterThan(0));
                Assert.That(app.Match.World.relic.state,Is.EqualTo("Captured"));
            }
            if(topic==Chapter.Expiry||topic==Chapter.Forfeit)
            {
                Assert.That(app.Flow.Here,Is.EqualTo(Page.Abandoned));
                Assert.That(app.Forfeit,Is.EqualTo(550000L));
            }
            if(topic==Chapter.SuddenDeath)
            {
                Assert.That(observed.Contains(Phase.SuddenDeath));Assert.That(app.Account.history.Count,Is.EqualTo(1));
            }
            if(topic==Chapter.Drop)Assert.That(app.Dropped);
            if(topic==Chapter.Victory||topic==Chapter.Settlement||topic==Chapter.Rankings)
            {
                Assert.That(app.Account.wins,Is.EqualTo(1));Assert.That(app.Selected.place,Is.EqualTo(1));
                Assert.That(app.Account.history.Count,Is.EqualTo(1));
                Assert.That(app.Account.activity.Count(a=>a.type=="settlement"),Is.EqualTo(1));
                Assert.That(observed.Contains(Phase.Ending)&&observed.Contains(Phase.Settling)&&observed.Contains(Phase.Settled));
                Assert.That(app.Selected.share,Is.GreaterThan(0));
                if(topic==Chapter.Rankings)Assert.That(app.Leaders.Single().wins,Is.EqualTo(1));
            }
        }
        [Test] public void HandoverDoesNotRewindOrReplayAnAltarCredit()
        {
            Start(Chapter.Altar);Advance(145);Assert.That(app.Match.Earnings,Is.EqualTo(0));
            for(int i=0;i<60&&app.Match.Earnings==0;i++)Frame();
            Assert.That(app.Match.Earnings,Is.EqualTo(50000L));
            var model=app.Match;var actor=model.Simulation.Player;
            app.Controls.Ability(1,actor.position,true);Advance(2);
            var pos=actor.position;float health=actor.hp,cooldown=actor.Remaining(1);
            show.HandOver(false);
            Assert.That(model,Is.SameAs(app.Match));
            Assert.That(actor.hp==health&&actor.Remaining(1)==cooldown);Assert.That(actor.position.Distance(pos),Is.Zero);
            app.Controls.Input(new GroundPoint(0,-1));Advance(20);app.Controls.Input(default);
            Assert.That(actor.position.Distance(pos),Is.GreaterThan(4));
            long credit=app.Match.Earnings;
            show.HandOver(true);Advance(23);
            Assert.That(actor.position.Distance(pos),Is.LessThan(2),"Autoplay should walk back to the altar");
            Assert.That(app.Match.Earnings,Is.EqualTo(credit));
            app.Force(Scenario.Duplicate);Assert.That(app.Account.activity.Count(e=>e.type=="altar"),Is.EqualTo(1));
            Start(Chapter.Loot);Assert.That(!app.Account.activity.Any(e=>e.type=="altar"));
        }
        [TestCase(59)][TestCase(60)][TestCase(61)]
        public void GuidedExpiryRespectsTheBoundary(int seconds)
        {
            Start(Chapter.Expiry);
            while(app.Flow.Here==Page.Match&&show.Clock<5)Frame();
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Reconnecting));
            show.HandOver(false);Frame(seconds);
            if(seconds<app.Rules.reconnectSeconds)
            {
                Assert.That(app.ResumeLeft,Is.EqualTo(1));Assert.That(!app.Match.Abandoned);
                app.Force(Scenario.Reconnected);Frame();
                Assert.That(app.Flow.Here,Is.EqualTo(Page.Match));Assert.That(app.Forfeit,Is.Zero);
            }
            else
            {
                Assert.That(app.TimeoutExit&&app.Match.Abandoned);
                Assert.That(app.Forfeit,Is.EqualTo(550000L));
                Assert.That(app.Account.activity.Count(e=>e.type=="forfeit"),Is.EqualTo(1));
            }
        }
        [Test] public void GuidedEliminationBeforeExpiryKeepsTheCombatResult()
        {
            Start(Chapter.Drop);show.HandOver(false);
            Advance(5);app.Force(Scenario.ResumeExpired);Frame();
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Reconnecting));
            Frame(59);Assert.That(!app.Match.Simulation.Player.Alive);
            Frame(1);Assert.That(app.Flow.Here,Is.EqualTo(Page.Eliminated),Trace());
            Assert.That(!app.Match.Abandoned&&!app.TimeoutExit);
            Assert.That(app.Forfeit,Is.Zero);Assert.That(app.Dropped);
            Assert.That(app.Account.activity.All(a=>a.type!="forfeit"));
        }
        [Test] public void EveryForcedConditionIsIsolated([Values]Scenario scenario)
        {
            if(scenario==Scenario.Normal)
            {
                Start(null,scenario);Advance(5);Assert.That(app.CanAct&&!app.Guided&&!show.Auto);return;
            }
            if(scenario==Scenario.ResumeExpired)
            {
                Start(Chapter.Expiry);Advance(155);
                Assert.That(app.Flow.Here,Is.EqualTo(Page.Abandoned));
                Assert.That(app.TimeoutExit);return;
            }
            Start(null,scenario);Advance(45);
            switch(scenario)
            {
                case Scenario.UpdateRequired:Assert.That(app.Flow.Here,Is.EqualTo(Page.Update));break;
                case Scenario.Unreachable:Assert.That(app.Flow.Here,Is.EqualTo(Page.Offline));break;
                case Scenario.Maintenance:Assert.That(app.Flow.Here,Is.EqualTo(Page.Maintenance));break;
                case Scenario.BadSignature:Assert.That(app.Flow.Message,Is.EqualTo("BAD_SIGNATURE"));break;
                case Scenario.ExpiredChallenge:Assert.That(app.Flow.Message,Is.EqualTo("CHALLENGE_EXPIRED"));break;
                case Scenario.FaucetFailure:Assert.That(app.Flow.Message,Is.EqualTo("FAUCET_FAILED"));break;
                case Scenario.NeedsSol:Assert.That(app.Flow.Here,Is.EqualTo(Page.Wallet));break;
                case Scenario.QueueTimeout:Assert.That(app.Flow.Message,Is.EqualTo("QUEUE_TIMEOUT"));break;
                case Scenario.ChampionTaken:Assert.That(app.Flow.Message,Is.EqualTo("CHAMPION_TAKEN"));break;
                case Scenario.PaymentRejected:Assert.That(app.Flow.Message,Is.EqualTo("PAYMENT_REJECTED"));break;
                case Scenario.PaymentExpired:Assert.That(app.Selected.reason,Is.EqualTo("PAYMENT_EXPIRED"));break;
                case Scenario.Disconnect:Assert.That(app.Flow.Here,Is.EqualTo(Page.Reconnecting));break;
                case Scenario.Reconnected:Assert.That(app.Flow.Here,Is.EqualTo(Page.Match));break;
                case Scenario.Abandonment:Assert.That(app.Flow.Here,Is.EqualTo(Page.Abandoned));break;
                case Scenario.Cancelled:Assert.That(app.Selected.refund,Is.EqualTo(5000000L));break;
                case Scenario.Duplicate:Assert.That(app.Account.activity.Count(e=>e.type=="ticket"),Is.EqualTo(1));break;
                case Scenario.SettlementFailed:Assert.That(app.Flow.Message,Is.EqualTo("SETTLEMENT_FAILED"));break;
                case Scenario.SettlementDelayed:Assert.That(app.Flow.Message,Is.EqualTo("NOT_SETTLED"));break;
                default:Assert.Fail("No assertion for "+scenario);break;
            }
        }
    }
}
