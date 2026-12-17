using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Arena;
using DivineEclipse.Experience;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        Action restorePreferences;
        IEnumerator Await(Task work,string operation)
        {
            yield return WaitFor(()=>work.IsCompleted,operation,4000);
            work.GetAwaiter().GetResult();
            Expect(App.Flow.State!=PanelState.Error,operation+" "+App.Flow.Here+" "+App.Flow.Message);
        }

        // External harness launches an isolated API, then advances its own
        // clock. This fixture has exactly the same permissions as a player.
        IEnumerator LivePass()
        {
            int port=int.Parse(File.ReadAllText(Folder+"/port"));
            string address="http://127.0.0.1:"+port;
            string id=File.ReadAllText(Folder+"/identity").Trim();
            Expect(id.StartsWith("unity")&&id.Length==15,"Use verify_live.py");
            string key=JournalStore.Hash(address+"/"+id);
            foreach(string entry in new[]{"divine.server","divine.wallet",key+".avatar",key+".tutorial",key+".lesson"})
            {
                string name=entry;
                if(!PlayerPrefs.HasKey(name))restorePreferences+=()=>PlayerPrefs.DeleteKey(name);
                else if(name.EndsWith(".lesson")||name.EndsWith(".tutorial"))
                {
                    int old=PlayerPrefs.GetInt(name);
                    restorePreferences+=()=>PlayerPrefs.SetInt(name,old);
                }
                else
                {
                    string old=PlayerPrefs.GetString(name);
                    restorePreferences+=()=>PlayerPrefs.SetString(name,old);
                }
            }
            restorePreferences+=PlayerPrefs.Save;
            host.Options.introSeen=true;
            host.SendMessage("Developer");
            yield return Frames(3);
            UI.Root.Q<TextField>("server").value=address;
            Submit("mode-Live");
            yield return WaitFor(()=>App.Live&&!App.Flow.Busy,"live backend",4000);
            ExpectPage(Page.Title);
            Log("Selected Live from debug menu. Config, countries, shop loaded.");
            Submit("title.action");Submit("notice.action");
            UI.Root.Q<TextField>("signin.wallet").value=id;
            Submit("signin.go");yield return WaitFor(()=>!App.Locked,"authorization");
            ExpectPage(Page.Setup);
            UI.Root.Q<TextField>("setup.name").value="Zenith";Submit("portrait-Inti");Submit("setup.start");
            yield return WaitFor(()=>!App.Locked,"save profile");
            ExpectPage(Page.Tutorial);
            Log("Challenge, dev verification, profile and tutorial gate confirmed.");
            var locked=App.Controls as IGameBackend;
            var queue=locked.Queue(0,true);
            yield return WaitFor(()=>queue.IsCompleted,"queue gate");
            Expect(queue.IsFaulted&&queue.Exception?.GetBaseException().Message=="TUTORIAL_REQUIRED","queue was allowed early");
            // Instrumentation records the gate here. The narrated run verifies all actual actions.
            yield return Await(App.CompleteTutorial(),"mark tutorial for test fixture");
            ExpectPage(Page.Home);
            yield return Await(App.OpenWallet(),"load wallet");
            Expect(App.Account.balance==0,"unexpected initial balance");
            yield return Await(App.Grant(),"faucet");
            Expect(App.Account.balance==App.Rules.faucet,"faucet amount");
            Log("Development faucet delivered "+App.Account.balance+" test USDC base units");
            appStake();
            yield return Await(App.Join(false),"search");
            Expect(App.Account.queued,"queue state");
            yield return Await(App.CancelSearch(),"cancel search");ExpectPage(Page.Home);
            appStake();yield return Await(App.Join(true),"bot fill");
            yield return WaitFor(()=>App.Flow.Here==Page.Draft&&!App.Locked,"draft");
            Expect(App.Match.Roster.Length==App.Rules.roomSize&&App.Match.Draft.champions.Length==16,"roster");
            Submit("choose-Inti");Submit("draft-confirm");yield return WaitFor(()=>!App.Locked,"pick");
            ExpectPage(Page.Payment);
            Expect(App.Champion=="Inti","pick result");
            Submit("gear.equip");yield return WaitFor(()=>!App.Locked&&App.Equipment!=null,"read loadout");
            Submit("Head-tier-2");Submit("Torso-tier-1");Submit("Legs-tier-0");Submit("gear.play");
            yield return WaitFor(()=>!App.Locked&&App.Equipment==null,"set loadout");
            Expect(App.Due==App.Rules.ticket+4000000,"loadout total");
            Submit("pay-authorize");
            yield return WaitFor(()=>!App.Locked,"charge",4000);
            Expect(App.Paid&&App.Account.balance==App.Rules.faucet-App.Rules.ticket-4000000,"charge "+App.Flow.Message);
            Log("Queue, cancel, bot fill, 16 champions, slot selection (3 + 1 + 0 test USDC) and payment confirmed. Match "+App.Match.Id);
            yield return WaitFor(()=>App.Flow.Here==Page.Match&&App.StreamReady&&View&&View.Running,"arena and socket",5000);
            yield return Frames(8);
            var start=View.Session.Player.position;
            View.GuidedDirection=()=>new GroundPoint(.7f,.2f);
            yield return WaitFor(()=>View.Session.Player.position.Distance(start)>2,"authoritative movement",2000);
            View.GuidedDirection=null;
            App.Controls.Input(default);
            App.Controls.Attack(start);App.Controls.Ability(1,start,true);
            yield return Frames(10);
            Log("Paid champion moved "+View.Session.Player.position.Distance(start).ToString("F2")+" m on authoritative snapshots. Seq "+App.Match.Sequence);
            Expect(App.Account.activity.Count(e=>e.type=="ticket")==1,"ticket");
            int cursor=App.Match.Sequence;
            App.Controls.Detach();App.Match.Disconnected=true;
            yield return WaitFor(()=>App.Flow.Here==Page.Reconnecting,"loss");
            yield return Await(App.RetryConnection(),"Resume");
            yield return WaitFor(()=>App.Flow.Here==Page.Match&&App.StreamReady,"fresh snapshot",4000);
            Expect(App.Match.Sequence>=cursor,"sequence regressed");
            Log("stream rejoined at "+App.Match.Sequence);
            yield return WaitFor(()=>App.Match.Phase==Phase.Combat,"combat");
            Log("received combat");
            yield return WaitFor(()=>App.Match.Phase==Phase.SuddenDeath,"sudden");
            Log("received sudden");
            yield return WaitFor(()=>App.WaitingOnHost,"ending");
            Expect(App.Match.Result==null,"early client result");
            bool ShowingWait()=>UI.Root.Query<Label>().ToList().Any(l=>l.text==Words.T("hud.operator"));
            yield return WaitFor(()=>App.Flow.Here==Page.Match&&ShowingWait(),"host result banner");
            yield return Frames(5);
            Expect(!App.CanAct,"still taking inputs after combat");
            Submit("hud.options");yield return Frames(3);
            Expect(UI.Root.Q<Button>("hud.abandon")==null,"offered abandonment after combat");
            Submit("go.home");yield return Frames(6);
            ExpectPage(Page.Home);
            string match=App.Match.Id;
            Submit("go.resume");
            yield return WaitFor(()=>App.Flow.Here==Page.Match&&ShowingWait(),"return to host result");
            Expect(App.Match.Id==match&&App.WaitingOnHost&&App.Match.Result==null,"changed room on return");
            Log("Reopened pending result after leaving the arena. No active controls, premature result or abandonment.");
            Log("waiting on operator");
            yield return WaitFor(()=>App.Flow.Here==Page.Victory||App.Flow.Here==Page.Defeat,"server result",8000);
            Submit("ending.places");ExpectPage(Page.Results);
            long amount=App.Selected.payout;
            yield return Await(App.Settle(),"settlement");
            ExpectPage(Page.Settlement);
            var wallet=App.Account;
            Expect(wallet.balance==App.Rules.faucet+App.Selected.Net,"settlement reconciliation");
            Expect(wallet.activity.Count(e=>e.type=="ticket")==1&&wallet.activity.Count(e=>e.type=="settlement")==1,"duplicate credit");
            Expect(wallet.history.Count==1&&wallet.history[0].payout==amount,"history");
            Log("Settlement "+amount+" credited once. Balance "+wallet.balance+" test USDC base units.");
            App.FinishView();yield return WaitFor(()=>App.Flow.Here==Page.Home&&!App.Locked,"return");
            yield return Await(App.RecordPage(Page.History),"history");
            yield return Await(App.RecordPage(Page.Detail,wallet.history[0].id),"detail");
            yield return Await(App.RecordPage(Page.Activity),"ledger");
            Expect(App.Transactions.Select(e=>e.eventId).Distinct().Count()==App.Transactions.Count(),"duplicate activity");
            App.Go(Page.Home);yield return Await(App.RecordPage(Page.Profile),"profile");
            Expect(App.Stats.matches==1&&App.Stats.champion=="Inti","stats");
            App.Go(Page.Home);yield return Await(App.RecordPage(Page.Rankings),"rankings");
            Expect(wallet.totals?.matches==1&&wallet.leaders!=null&&wallet.countries!=null,"server records");
            Expect(App.Rules.plates?.Length==16,"pantheon plate catalog");
            Submit("ranking.world");yield return Frames(3);
            Expect(UI.Modal,"rankings dialog");
            UI.CloseModal();
            Log("Receipt, activity de-duplication, lifetime stats, 16 plates, pantheon, player and country rankings returned.");
            App.Go(Page.Home);App.SignOut();
            Expect(!Session.SignedIn,"live credential retained");
            host.StartSession(new MockBackend(new TempWallet(),()=>wall,0),true,true);
            Expect(!App.Live&&App.Account==null,"adapter isolation");
            Log("Signed out and returned to an isolated mock with no session token.");
            void appStake(){App.OpenStake();App.PreviewStake(3000001);}
        }
    }
}
