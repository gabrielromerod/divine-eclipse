using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        // Mount the shipping UXML, USS, app flow and presenters on the real
        // panel. Hold long enough to inspect even a one-frame status. No
        // scene transition is allowed to resolve it until the capture ends.
        IEnumerator MatrixPass()
        {
            UI.Root.style.display=DisplayStyle.None;
            var container=host.GetComponent<UIDocument>().rootVisualElement;
            var slot=JourneySurface.Box(container);
            slot.style.position=Position.Absolute;
            slot.style.top=slot.style.bottom=slot.style.left=slot.style.right=0;
            using var app=new PlayerJourney(new MockBackend(new TempWallet(),()=>wall,0));
            using var surface=new JourneySurface(slot,app,UI.Art){Prefs=host.Options};
            var flow=app.Flow;
            var seen=new HashSet<Page>();
            Log("Isolated panel fixture. Loading, empty and error are injected through AppFlow.Show. Ready views use interactive proof passes.");
            IEnumerator Capture(string name)
            {
                for(int i=0;i<5;i++){surface.Tick(.1f);yield return Frames(1);}
                Expect(surface.Root.resolvedStyle.width>=width-1,"Wrong panel scale");
                Picture(name);
                Layout(surface.Root,name);
            }
            IEnumerator States(Page key,string failure="BAD_RESPONSE",string pending=null,bool success=false)
            {
                Expect(flow.Here==key,"Unexpected page "+flow.Here+" for "+key);
                Expect(seen.Add(key),"Duplicate "+key);
                var before=flow.State;var message=flow.Message;
                foreach(PanelState state in new[]{PanelState.Loading,PanelState.Empty,PanelState.Error})
                {
                    flow.Show(state,state==PanelState.Error?failure:state==PanelState.Loading?pending:null);
                    var name=key+"-"+state.ToString().ToLowerInvariant();
                    yield return Capture(name);
                    var buttons=surface.Root.Query<Button>().Where(b=>b.enabledInHierarchy).ToList();
                    if(state==PanelState.Loading)Expect(buttons.Count==0,name+" active controls");
                    if(state!=PanelState.Loading)Expect(buttons.Any(),name+" no recovery");
                    if(state==PanelState.Error)
                    {
                        var labels=surface.Root.Query<Label>().ToList();
                        Expect(labels.Any(x=>x.text.Contains(Describe(failure))),name+" missing feedback "+failure);
                    }
                }
                flow.Show(before,message);
                if(success)yield return Capture(key+"-ready");
            }
            yield return States(Page.Boot,"RULES_MISMATCH");
            foreach(var p in new[]{Page.Error,Page.Offline,Page.Update,Page.Maintenance})
            {
                flow.Go(Page.Boot,PanelState.Loading);
                string code=p switch { Page.Error=>"BAD_RESPONSE",Page.Offline=>"NO_CONNECTION",
                    Page.Update=>"UPDATE_REQUIRED",_=>"MAINTENANCE" };
                app.Error(code);
                yield return States(p,code);
                app.RetryBoot().GetAwaiter().GetResult();
                Expect(flow.Here==Page.Title,"No recovery");
                yield return Capture(p+"-recovered");
            }
            flow.Go(Page.Boot,PanelState.Loading);
            app.RetryBoot().GetAwaiter().GetResult();
            yield return Capture("Boot-recovered");
            flow.Go(Page.Settings);
            flow.Go(Page.Intro);
            yield return States(Page.Intro,"NO_FILE");
            app.IntroDone();flow.Go(Page.Title);
            yield return States(Page.Title,"NO_FILE");
            app.Play();yield return States(Page.Notice,"NO_FILE");
            app.Accept();
            surface.Wallet="northstar";
            yield return States(Page.SignIn,"BAD_SIGNATURE");
            app.SignIn("northstar").GetAwaiter().GetResult();
            surface.Nickname="N";
            yield return States(Page.Setup,"BAD_NICKNAME");
            app.Profile("Northstar","PE","Zeus").GetAwaiter().GetResult();
            app.Tutorial();yield return States(Page.Tutorial,"SCENE_UNAVAILABLE");
            // Only the isolated test account has a synthetic completion.
            app.CompleteTutorial().GetAwaiter().GetResult();
            yield return States(Page.Home);
            foreach(var p in new[]{Page.Settings,Page.Credits,Page.Codex,Page.Practice})
            {
                app.Go(p);
                yield return States(p,p==Page.Practice?"SCENE_UNAVAILABLE":"NO_FILE",null,p==Page.Credits);
                app.Go(Page.Home);
            }
            foreach(var p in new[]{Page.Profile,Page.History,Page.Activity,Page.Rankings})
            {
                app.Go(p);yield return States(p);
                if(p==Page.History)
                {
                    flow.Go(Page.Detail,PanelState.Empty);
                    yield return States(Page.Detail,"NOT_FOUND");
                }
                app.Go(Page.Home);
            }
            app.OpenWallet().GetAwaiter().GetResult();
            yield return States(Page.Wallet,"FAUCET_FAILED","wallet.checking");
            app.Grant().GetAwaiter().GetResult();
            app.OpenStake();
            app.PreviewStake(1000000);
            yield return States(Page.Stake,"RULES_MISMATCH","stake.checking");
            app.Join(false).GetAwaiter().GetResult();
            yield return States(Page.Queue,"QUEUE_TIMEOUT");
            app.CancelSearch().GetAwaiter().GetResult();
            app.OpenStake();app.PreviewStake(3000000);
            app.Join(true).GetAwaiter().GetResult();
            app.OpenDraft().GetAwaiter().GetResult();
            yield return States(Page.Draft,"CHAMPION_TAKEN","draft.locking");
            app.Choose("Ra").GetAwaiter().GetResult();
            yield return States(Page.Payment,"PAYMENT_REJECTED","pay.pending");
            app.Pay().GetAwaiter().GetResult();
            app.EnterArena();
            yield return States(Page.Loading,"SCENE_UNAVAILABLE");
            flow.Go(Page.Match,PanelState.Loading);
            yield return States(Page.Match,"SEQUENCE_GAP");
            foreach(var target in new[]{Page.Reconnecting,Page.Eliminated,Page.SuddenDeath})
            {
                flow.Go(target,PanelState.Loading);
                yield return States(target,target==Page.Reconnecting?"NO_CONNECTION":"BAD_RESPONSE");
                flow.Go(Page.Match,PanelState.Loading);
            }
            foreach(var target in new[]{Page.Abandoned,Page.Cancelled,Page.Victory,Page.Defeat})
            {
                flow.Go(target,PanelState.Loading);
                yield return States(target,"NOT_ENDED");
                if(target==Page.Defeat)break;
                if(target==Page.Victory)flow.Go(Page.Results,PanelState.Loading);
                flow.Go(Page.Home);
                flow.Go(Page.Loading,PanelState.Loading);
                flow.Go(Page.Match,PanelState.Loading);
            }
            flow.Go(Page.Results,PanelState.Loading);
            yield return States(Page.Results,"NOT_ENDED");
            flow.Go(Page.Settlement,PanelState.Loading);
            yield return States(Page.Settlement,"SETTLEMENT_FAILED");
            Expect(seen.Count==Enum.GetNames(typeof(Page)).Length,"Incomplete state matrix");
            Log("Verified recovery actions, disabled loading controls and localized error text across "+seen.Count+" pages.");
        }
    }
}
