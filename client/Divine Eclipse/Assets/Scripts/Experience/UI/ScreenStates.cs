using System;
using System.Linq;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        // Content screens never invent a balance, match result or choice when the
        // backing data is absent. Forms with usable input keep their own status.
        bool ShowAvailability(Page key)
        {
            var state=Flow.State;
            if(state==PanelState.Ready)
            {
                bool unavailable=key switch
                {
                    Page.Setup=>App.Rules?.countries?.Length is null or 0,
                    Page.Home or Page.Stake or Page.Wallet=>App.Account==null,
                    Page.Payment or Page.Loading=>App.Mine==null,
                    Page.Victory or Page.Defeat or Page.Cancelled=>App.Selected==null,
                    Page.Title=>!Art.Image("Firmament"),
                    Page.Credits=>Art.licenses==null||!Art.licenses.Any(a=>a),
                    Page.Settings=>Prefs==null,
                    _=>false
                };
                if(!unavailable)return false;
                state=PanelState.Empty;
            }
            bool empty=state==PanelState.Empty;
            bool busy=state==PanelState.Loading;
            bool inline=key switch
            {
                Page.Boot=>busy,
                Page.SignIn or Page.Setup or Page.Draft or Page.Queue or Page.Payment or
                Page.Stake or Page.Home or Page.Reconnecting=>!empty,
                Page.Tutorial=>Lesson?.Done==true&&!empty,
                Page.Loading=>state==PanelState.Error,
                Page.Settlement or Page.Results or Page.Wallet or Page.Codex or
                Page.Detail or Page.Activity or Page.Profile or Page.History or Page.Rankings=>Flow.State==state,
                _=>false
            };
            if(inline)return false;

            // A status card always covers play. The background scene may still
            // be warming up or receiving authoritative updates.
            var root=Sheet(null);
            root.AddToClassList("middle");
            var card=Box(root,"card tray","screen-state");
            var head=Box(card,"row break");
            var mark=BrandSeal(head,4,57);
            var group=Box(head,"gap grow");
            string topicKey="status."+key;
            LabelAt(group,T(busy?"status.checking":empty?"status.unavailable":
                Has(topicKey)?topicKey:"state.error"),"kicker");
            string topic="missing."+key;
            string message=busy?T(Has(Flow.Message??"")?Flow.Message:"state.loading"):
                empty?T(Has(topic)?topic:"state.empty"):Describe(Flow.Message);
            LabelAt(card,message,(busy?"gold":empty?"quiet":"warning")+" body copy break",busy?"pending":empty?"empty":"error");
            if(busy)
            {
                Pulse(card);
                RegisterTick(t=>mark.style.rotate=new Rotate(Angle.Degrees(t*24)));
                return true;
            }
            // A failed read can be retried. Authorizing a charge, joining a
            // room and leaving a match must each remain an explicit action.
            void ActionButton(string label,Action action)
            {
                back=action;
                Btn(card,label,action,"primary space");
            }
            switch(key)
            {
                case Page.Intro: ActionButton("intro.continue",App.IntroDone);break;
                case Page.Title: case Page.Boot: case Page.Maintenance: case Page.Update:
                case Page.Offline: case Page.Error: case Page.Home: case Page.Setup:
                    ActionButton("go.retry",()=>_=App.RetryBoot());
                    if(key==Page.Error&&App.Rules!=null&&!App.InRoom&&App.Account?.queued!=true)
                        Btn(card,"go.end",LogOut,"outline");
                    break;
                case Page.Tutorial: ActionButton("go.back",QuitTraining);break;
                case Page.SignIn: case Page.Notice: ActionButton("go.end",()=>App.Go(Page.Title));break;
                case Page.Settings: case Page.Credits:
                    ActionButton("go.back",()=>App.Go(App.Account==null?Page.Title:Page.Home));
                    break;
                case Page.Victory: case Page.Defeat: ActionButton("ending.places",App.Results);break;
                case Page.SuddenDeath: ActionButton("ending.continue",()=>App.Go(Page.Match));break;
                case Page.Reconnecting: ActionButton("rejoin.try",()=>_=App.RetryConnection());break;
                case Page.Draft: ActionButton("go.retry",()=>_=App.OpenDraft());break;
                default:
                    if(Flow.Allows(Page.Home)&&App.Account!=null)ActionButton("go.home",()=>App.Go(Page.Home));
                    else ActionButton("go.retry",()=>_=App.RetryBoot());
                    break;
            }
            return true;
        }
    }
}
