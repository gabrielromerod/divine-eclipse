using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        // A single offline account. The actual course has to complete before
        // the first queue. No chapter shortcuts or scenario overrides.
        IEnumerator PlayerPass()
        {
            string place=Path.Combine(Folder,Guid.NewGuid().ToString("N"));
            var journal=new JournalStore(place);
            const string who="evening-star";
            host.StartSession(new MockBackend(journal,()=>wall,43),true,true);
            var route=new List<Page>();
            UI.Opened+=page=>{route.Add(page);Log("visit "+page);};
            yield return Await(App.Boot(true),"startup");
            ExpectPage(Page.Intro);
            yield return WaitFor(()=>host.CutReady&&UI.CanSkip,"start film",2600);
            Submit("intro.skip");yield return Frames(4);ExpectPage(Page.Title);
            Submit("title.action");yield return Frames(2);
            Submit("notice.action");yield return Frames(2);
            UI.Root.Q<TextField>("signin.wallet").value=who;
            Submit("signin.go");yield return WaitFor(()=>App.Flow.Here==Page.Setup,"profile");
            yield return Frames(3);
            UI.Root.Q<TextField>("setup.name").value="Evening Star";
            var countries=UI.Root.Q<DropdownField>("country");
            Expect(countries.choices.Count>1,"country choices");
            countries.index=1;
            Submit("portrait-Inti");Submit("setup.start");
            yield return WaitFor(()=>host.Course!=null,"first lesson",4000);
            Expect(App.Account.avatar=="Inti"&&App.Account.country==App.Rules.countries[1],"lost profile");
            Expect(App.NeedsTutorial&&!App.Replay,"account bypass");
            var block=((IGameBackend)App.Controls).Queue(0,true);
            yield return WaitFor(()=>block.IsCompleted,"direct queue before training");
            Expect(block.IsFaulted&&block.Exception.GetBaseException().Message=="TUTORIAL_REQUIRED","missing tutorial guard");
            Log("Direct queue refused before the course.");
            yield return Train(true);
            ExpectPage(Page.Home);yield return Frames(4);
            var saved=journal.Read(who);
            Expect(saved.tutorial&&saved.balance==0&&saved.history.Count==0&&saved.activity.Count==0,"course changed test funds");
            Log("All 37 steps completed without skips. Completion saved on this wallet with no charges.");
            yield return Shot("Run-trained");
            Submit("go.wallet");yield return WaitFor(()=>!App.Locked,"wallet");
            Submit("wallet-grant");yield return WaitFor(()=>!App.Locked,"faucet");
            yield return Frames(3);Submit("wallet.begin");yield return Frames(2);
            UI.Root.Q<TextField>("stake.amount").value="3.000001";
            Submit("stake.instant");
            yield return WaitFor(()=>App.Flow.Here==Page.Draft&&!App.Locked,"champions",3000);
            string assigned=App.Champion;
            Submit("draft-skip");
            yield return WaitFor(()=>App.Flow.Here==Page.Payment&&!App.Locked,"retain draw");
            Expect(App.Champion==assigned,"skip changed the draw");
            yield return Frames(2);Submit("pay-authorize");
            yield return WaitFor(()=>App.Flow.Here==Page.Match&&View&&View.Running,"paid arena",4800);
            Expect(journal.Read(who).balance==App.Rules.faucet-App.Rules.ticket-3000001,"payment not persisted");
            string match=App.Match.Id;
            var start=View.Session.Player.position;
            View.GuidedDirection=()=>new GroundPoint(.3f,.8f);
            yield return Frames(17,100);
            View.GuidedDirection=null;
            float movement=start.Distance(View.Session.Player.position);
            Expect(movement>2,"no input in match");
            Log($"First paid match {match} retained {assigned}, moved {movement:F2} m. Advancing simulation clock to combat.");
            yield return Shot("Run-fighting",4,100);
            wall+=App.Rules.preparationSeconds*1000L;
            yield return WaitFor(()=>App.Match.Phase==Phase.Combat,"combat");
            wall+=(App.Rules.combatEndSeconds+App.Rules.suddenDeathSeconds)*1000L;
            yield return WaitFor(()=>App.Flow.Here==Page.Victory||App.Flow.Here==Page.Defeat,"outcome",4000);
            yield return Frames(4);Submit("ending.places");yield return Frames(5);
            ExpectPage(Page.Results);
            var outcome=App.Selected;
            Expect(outcome.id==match&&outcome.complete&&outcome.standings.Length==App.Rules.roomSize,"result");
            Submit("ending.settle");
            yield return WaitFor(()=>!App.Locked,"receipt");
            ExpectPage(Page.Settlement);
            yield return Shot("Run-settled");Submit("go.home");
            yield return WaitFor(()=>App.Flow.Here==Page.Home&&!App.Locked,"Home after result");
            Submit("go.history");yield return WaitFor(()=>!App.Locked,"history");
            Submit("open-"+match);yield return WaitFor(()=>!App.Locked,"details");
            Submit("go.activity");yield return WaitFor(()=>!App.Locked,"activity");
            Expect(App.Transactions.Any(r=>r.type=="ticket")&&App.Transactions.Any(r=>r.type=="settlement"),"missing journal lines");
            yield return Shot("Run-ledger");
            for(int i=0;i<3;i++)
            {
                Submit("go.back");yield return WaitFor(()=>!App.Locked,"back navigation");yield return Frames(2);
            }
            ExpectPage(Page.Home);Submit("go.profile");
            yield return WaitFor(()=>!App.Locked,"career");
            Expect(App.Stats.matches==1&&App.Stats.champion==assigned,"career");
            Submit("go.back");yield return Frames(2);Submit("go.rankings");
            yield return WaitFor(()=>!App.Locked,"pantheons");
            ExpectPage(Page.Rankings);
            saved=journal.Read(who);
            Expect(saved.history.Count==1&&saved.history.Single().id==match&&saved.balance==App.Rules.faucet+outcome.Net,
                "history or net balance");
            Expect(saved.activity.Select(e=>e.eventId).Distinct().Count()==saved.activity.Count,"duplicate event IDs");
            Log($"One receipt for {match}. Place {outcome.place}. {saved.activity.Count} unique entries. Net {outcome.Net}. Wallet {saved.balance} test USDC base units.");
            Log("Restoring the signed-in mock account from disk.");
            host.StartSession(new MockBackend(new JournalStore(place),()=>wall,20),true,true);
            yield return Await(App.Boot(false,who),"return");
            ExpectPage(Page.Home);
            Expect(App.Account.history.Count==1&&App.Account.balance==saved.balance,"account recovery");
            Submit("go.play");yield return Frames(5);ExpectPage(Page.Stake);
            Log("Restarted account can queue again.");
        }
    }
}
