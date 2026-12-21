using System;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Experience;
using DivineEclipse.Match;
using DivineEclipse.Net;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    public sealed partial class MenuController
    {
        bool attached;
        float sampleTime;
        int sampleFrames;
        readonly FrameBudget budget=new FrameBudget();
#if UNITY_WEBGL && !UNITY_EDITOR
        UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset webAsset;
        float initialScale,initialShadow;
#endif
        void RestoreBudget()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if(webAsset)
            {
                webAsset.renderScale=initialScale;
                webAsset.shadowDistance=initialShadow;
            }
            webAsset=null;
#endif
            budget.Reset();
        }
        void AdaptBudget()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var current=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
            if(current!=webAsset)
            {
                RestoreBudget();webAsset=current;
                if(current){initialScale=current.renderScale;initialShadow=current.shadowDistance;}
            }
            if(!current||!Application.isFocused||!budget.Sample(Time.unscaledDeltaTime,Options.fps==30?30:60))return;
            current.renderScale=Mathf.Min(initialScale,Mathf.Max(.55f,initialScale-.1f*budget.Tier));
            current.shadowDistance=initialShadow*(1-.15f*budget.Tier);
            Debug.Log($"Web quality {budget.Tier} scale {current.renderScale:F2} shadows {current.shadowDistance:F1}");
#endif
        }
        UnityEngine.UIElements.Label stats;
        PredictedLink felt;
        // One retained label, rewritten twice a second. "Network" is the round trip the connection gives.
        // "Felt" is press to first response on screen and "Confirmed" is press to the server's own Start.
        void ShowStats()
        {
            bool shown=attached&&App!=null&&App.Flow.Here==Page.Match&&App.Controls is LiveBackend&&ArenaView?.hud?.Root!=null;
            if(!shown){if(stats!=null)stats.style.display=UnityEngine.UIElements.DisplayStyle.None;return;}
            var live=(LiveBackend)App.Controls;
            if(stats==null)
            {
                stats=new UnityEngine.UIElements.Label{pickingMode=UnityEngine.UIElements.PickingMode.Ignore};
                var look=stats.style;
                look.position=UnityEngine.UIElements.Position.Absolute;look.right=8;look.bottom=4;look.fontSize=12;
                look.color=new Color(1,1,1,.85f);look.unityTextAlign=TextAnchor.LowerRight;
                look.textShadow=new UnityEngine.UIElements.TextShadow{offset=new Vector2(1,1),blurRadius=1,color=new Color(0,0,0,.8f)};
            }
            if(stats.parent!=ArenaView.hud.Root)ArenaView.hud.Root.Add(stats);
            stats.style.display=UnityEngine.UIElements.DisplayStyle.Flex;
            sampleTime+=Time.unscaledDeltaTime;sampleFrames++;
            if(sampleTime<.5f)return;
            var socket=live.BrowserMs>0?$"   Socket {live.BrowserMs:0} ms":"";
            var response=felt!=null&&felt.FeltMs>0?$"   Felt {felt.FeltMs:0} ms":"";
            var confirmed=felt!=null&&felt.ConfirmMs>0?$"   Confirmed {felt.ConfirmMs:0} ms":"";
            stats.text=$"{sampleFrames/sampleTime:0} FPS   Network {live.PingMs:0} ms{socket}{response}{confirmed}   Jitter {live.JitterMs:0} ms";
            sampleTime=0;sampleFrames=0;
        }
        float connectingTime;
        public event Action OnFieldOpened;
        partial void BindJourney();
        partial void StartIntro();
        partial void DisplayIntro();
        partial void StopIntro();
        partial void StepIntro(float dt);
        partial void BindGuidance();
        partial void GuideFrame(float dt);
        partial void LeaveGuide();
        partial void StopGuide();
        partial void MatchFrame(float dt);
        partial void MatchNotice(EventRow signal);
        partial void OnRoute(Page page);
        partial void ClearBattle();
        partial void BindExperience()
        {
            BindJourney();BindGuidance();
        }
        partial void OnTransition(Page page)
        {
            if(page==Page.Loading)
            {
                connectingTime=0;
                _=App.Connect();
            }
            if(page==Page.Intro)StartIntro();
            OnRoute(page);
        }
        partial void OnArenaReady(Page page)
        {
            if(page==Page.Intro){DisplayIntro();return;}
            if(page!=Page.Loading)return;
            ArenaView.hud.Root.style.display=DisplayStyle.None;
            ArenaView.lens.enabled=false;
            CheckRoom();
        }
        partial void PlayScene(float dt)
        {
            if(App.Flow.Here==Page.Intro)StepIntro(dt);
            if(App.Flow.Here==Page.Loading)
            {
                connectingTime+=dt;
                if(connectingTime>20&&!App.StreamReady&&!App.Match.Terminal&&!App.Match.Abandoned)
                    App.Match.Disconnected=true;
            }
            if(inArena&&stagePage==Page.Loading)
            {
                CheckRoom();
                if(inArena&&attached)
                {
                    if(App.Flow.Here==Page.Match)AdaptBudget();
                    MatchFrame(dt);
                }
            }
            GuideFrame(dt);
            ShowStats();
        }
        partial void ResetPresentation(){LeaveGuide();}
        partial void DisposePresentation(){RestoreBudget();StopGuide();}
        partial void ResetScene()
        {
            if(stagePage==Page.Intro)StopIntro();
            if(stagePage==Page.Loading)
            {
                if(!quitting&&!shuttingDown)
                {
                    App.Controls.Input(default);
                    App.Controls.Detach();App.FieldReady=false;
                }
                ClearBattle();
            }
            RestoreBudget();attached=placing=false;BlockMatch=null;
        }
        void CheckRoom()
        {
            if(App.Flow.Here==Page.Loading&&(App.Match.Terminal||App.Match.Abandoned||App.Match.Disconnected))
            {
                App.ShowArena();return;
            }
            if(!attached&&!placing&&App.StreamReady)StartCoroutine(BuildRoom(ArenaView,revision));
            if(FlowIsLoading&&attached)App.ShowArena();
        }
        bool placing;
        System.Collections.IEnumerator BuildRoom(PracticeView view,int ticket)
        {
            placing=true;
            // Give the portrait and the real asset status one frame before
            // preparing the first actor. Each successive step constructs a unit.
            yield return null;
            if(ticket!=revision||view!=ArenaView)yield break;
            var link=new RoomLink(this);
            felt=link.Net;
            var build=view.AttachField(link.Game,link,(index,count)=>{
                ScreenUI.Placed=index;ScreenUI.FieldTotal=count;
            });
            while(ticket==revision&&view==ArenaView)
            {
                try{if(!build.MoveNext())break;}
                catch(Exception ex){Debug.LogException(ex);FailScene();yield break;}
                yield return null;
            }
            if(ticket!=revision||view!=ArenaView)yield break;
            view.lens.enabled=true;view.hud.Root.style.display=DisplayStyle.Flex;
            foreach(var prop in view.gameObject.scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)))
                if(prop.name=="DE_Eclipse_StartingCache")prop.gameObject.SetActive(false);
            view.hud.Root.Q("pause").style.display=DisplayStyle.None;
            // The practice clock is replaced by the server timer. Keep its
            // weather, safe-zone and status updates in the left-hand stack.
            var alerts=view.hud.Root.Q("labels");
            foreach(string name in new[]{"warning","toast"})
            {
                var item=view.hud.Root.Q(name);
                alerts.Add(item);
                item.style.whiteSpace=WhiteSpace.Normal;
                item.style.maxWidth=275;
            }
            if(Presenter?.Guided==true)Presenter.RouteThrough(new UnitySurface());
            foreach(string key in new[]{"phasebox","map","skip"})view.hud.Root.Q(key).style.display=DisplayStyle.None;
            void Reflow()
            {
                var hud=view.hud.Root;
                hud.Q("labels").style.top=hud.resolvedStyle.width<1050?157:170;
            }
            Reflow();
            view.hud.Root.RegisterCallback<GeometryChangedEvent>(_=>Reflow());
            // Let the arena HUD lay itself out before revealing the match overlay.
            yield return null;
            if(ticket!=revision||view!=ArenaView)yield break;
            attached=true;placing=false;App.FieldReady=true;
            ScreenUI.FieldGame=link.Game;ScreenUI.FieldCamera=view.lens;
            BlockMatch=()=>steering||!App.CanAct;
            OnFieldOpened?.Invoke();
            if(FlowIsLoading&&!App.Match.Disconnected)App.ShowArena();
        }
        bool FlowIsLoading=>App.Flow.Here==Page.Loading;

        // The same view follows the mock's exact in-memory server simulation
        // or renders the last server snapshot with local interpolation.
        sealed class RoomLink:IMatchLink
        {
            public readonly PracticeSession Game;
            readonly MenuController host;
            PlayerJourney app=>host.App;
            readonly SnapshotMirror mirror;
            WorldRow seen;
            readonly PredictedLink net;
            public PredictedLink Net=>net;
            public CastPrediction Casts=>net?.Casts;
            static double Clock=>Time.realtimeSinceStartupAsDouble;
            public RoomLink(MenuController owner)
            {
                host=owner;
                if(!app.Live)
                {
                    Game=app.Match.Simulation;
                    if(Game.Player.Name!=app.Mine.champion)throw new InvalidOperationException("BAD_RESPONSE");
                    WorldMirror.Apply(Game,app.Match.World);
                    return;
                }
                var roster=app.Match.Roster;
                int mine=Array.FindIndex(roster,p=>p.wallet==app.Account.wallet);
                if(mine<0)throw new InvalidOperationException("FORBIDDEN");
                var ids=Enumerable.Range(0,roster.Length).OrderBy(i=>i==mine?0:1).ToArray();
                var view=host.ArenaView;
                var data=view.hud.catalog.settings;
                var climate=JsonUtility.FromJson<Climate>(JsonUtility.ToJson(data.climate));
                climate.preparation=app.Rules.preparationSeconds;climate.duration=app.Rules.combatEndSeconds;
                Game=PracticeSession.ForMatch(view.world.Map,new UnitySurface(),climate,data.progression,data.combat,
                    ids.Select(i=>roster[i].champion).ToArray());
                mirror=new SnapshotMirror(Game,Enumerable.Range(0,roster.Length).Select(i=>Array.IndexOf(ids,i)).ToArray());
                if(app.Controls is INetFeed feed)net=new PredictedLink(Game,mirror,feed);
            }
            void Take(SnapshotMessage frame,double now)
            {
                net.Take(frame,now);
                WorldMirror.Armor(Game,mirror,frame.armor);
            }
            public void Advance(float dt)
            {
                var model=app.Match;
                double now=Clock;
                if(model.Snapshot!=null&&net!=null)
                {
                    // A burst after a stall keeps every sample for interpolation. Only its newest frame sets the state.
                    while(model.Frames.Count>1)net.Sample(model.Frames.Dequeue(),now);
                    if(model.Frames.Count>0)model.Frames.Clear();
                    if(net.Received!=model.Snapshot)Take(model.Snapshot,now);
                    net.Smooth(dt,now);
                }
                if(model.World!=seen)
                {
                    seen=model.World;
                    WorldMirror.Apply(Game,seen);
                }
                while(model.Notices.Count>0)
                {
                    var item=model.Notices.Dequeue();
                    // A Start or Release the prediction already showed for the local champion is not played twice.
                    if(net!=null&&item.unit>=0&&!net.Shown(item,now))mirror.Replay(item);
                    host.MatchNotice(item);
                }
                net?.Settle(now);
            }
            public void Steer(GroundPoint axis)
            {
                if(host.steering)return;
                if(axis.Norm2>.01f&&app.Forging)app.Interrupt();
                if(net!=null)net.Steer(axis);else app.Controls.Input(axis);
            }
            public void Attack(GroundPoint at)=>Attack(at,-1);
            public void Attack(GroundPoint at,int target)
            {
                app.Interrupt();
                if(net!=null)net.Attack(at,target,Clock);else app.Controls.Attack(at);
            }
            public void Ability(int slot,GroundPoint at,bool assist)
            {
                app.Interrupt();
                if(net!=null)net.Ability(slot,at,assist,Clock);else app.Controls.Ability(slot,at,assist);
            }
            public void Quit()=>host.ScreenUI.Back();
        }
    }
}
