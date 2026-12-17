using System;
using System.Collections;
using System.Linq;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        void ExpectPage(Page next)=>Expect(App.Flow.Here==next,"Wanted "+next+" at "+App.Flow.Here+" · "+App.Flow.Message);
        IEnumerator EndPass()
        {
            yield return StartField();
            App.Force(Scenario.Disconnect);
            yield return Shot("Reconnecting-ready",6,100);
            ExpectPage(Page.Reconnecting);
            wall+=(App.Rules.reconnectSeconds-1)*1000L;
            yield return Shot("Reconnecting-expired",6,100);
            Submit("rejoin.try");yield return Shot("Reconnecting-restored",6,100);
            ExpectPage(Page.Match);
            var boss=View.Session.Units.First(u=>u.Kind==DivineEclipse.Arena.Camp.Boss);
            View.GuidedDirection=()=>{
                var delta=boss.Home.point-View.Session.Player.position;
                return delta.Length>2?delta.Unit:default;
            };
            yield return Frames(36,500);View.GuidedDirection=null;
            yield return Frames(2,100);
            Log($"Boss distance {View.Session.Player.position.Distance(boss.Home.point)}");
            wall+=(long)(App.Rules.preparationSeconds-View.Session.Clock.MatchSeconds-1)*1000L;
            yield return Frames(3);
            for(int i=0;i<190&&App.Flow.Here==Page.Match;i++)yield return Frames(1,500);
            ExpectPage(Page.Eliminated);
            yield return Shot("Eliminated-ready");
            Submit("go.watch");yield return Shot("Eliminated-watching",8,100);
            ExpectPage(Page.Match);Expect(!App.CanAct,"Spectator can act");
            Submit("hud.next");yield return Frames(5,100);
            wall+=(App.Rules.combatEndSeconds+App.Rules.suddenDeathSeconds)*1000L;
            yield return Shot("Defeat-ready",17);
            ExpectPage(Page.Defeat);Expect(App.Selected.forfeit==0,"Elimination forfeit");
            Submit("ending.places");yield return Shot("Results-ready");
            ExpectPage(Page.Results);
            long balance=App.Account.balance;
            App.Force(Scenario.SettlementDelayed);
            Submit("ending.settle");yield return Shot("Settlement-delayed");
            App.Force(Scenario.SettlementFailed);
            Submit("go.retry");yield return Shot("Settlement-failed");
            Submit("go.retry");yield return Shot("Settlement-ready");
            Expect(App.Flow.State==PanelState.Ready&&App.Account.balance==balance,"Repeated payout");
            Log($"One result after retry, place {App.Selected.place}, payout {App.Selected.payout}, ending balance {balance}");
            Submit("go.home");yield return Frames(3);ExpectPage(Page.Home);
            App.OpenStake();PlayEntry();App.EnterArena();
            for(int i=0;i<2000&&App.Flow.Here==Page.Loading;i++)yield return null;
            ExpectPage(Page.Match);
            yield return Frames(7,100);
            App.Force(Scenario.Cancelled);yield return Shot("Cancelled-ready",6);
            ExpectPage(Page.Cancelled);
            Expect(App.Selected.refund==App.Rules.ticket+3000000,"Wrong cancellation amount");
            App.FinishView();yield return Frames(5);
            App.OpenStake();PlayEntry();App.EnterArena();
            for(int i=0;i<2000&&App.Flow.Here==Page.Loading;i++)yield return null;
            ExpectPage(Page.Match);
            yield return Frames(7,100);
            Submit("hud.options");yield return Frames(3);
            Submit("hud.abandon");yield return Frames(2);
            Submit("approve");yield return Shot("Abandoned-ready",6);
            ExpectPage(Page.Abandoned);
            Expect(App.Match.Abandoned&&!App.CanAct,"Voluntary exit");
            Log($"Explicit exit, return {App.ArmorAtExit}, transferred {App.Forfeit}");
            Submit("go.home");yield return Shot("Home-resume");
            ExpectPage(Page.Home);
            wall+=(App.Rules.combatEndSeconds+App.Rules.suddenDeathSeconds)*1000L;
            yield return Shot("Home-receipt");
        }
    }
}
