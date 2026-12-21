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
                if(inArena&&attached)MatchFrame(dt);
            }
            GuideFrame(dt);
        }
        partial void ResetPresentation(){LeaveGuide();}
        partial void DisposePresentation(){StopGuide();}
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
            attached=placing=false;BlockMatch=null;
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
            SnapshotMessage received;
            WorldRow seen;
            float stamp;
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
            }
            public void Advance(float dt)
            {
                var model=app.Match;
                if(model.Snapshot!=null&&mirror!=null)
                {
                    var frame=model.Snapshot;
                    if(received!=frame)
                    {
                        received=frame;stamp=Time.unscaledTime;
                        if(frame.seconds>=Game.Climate.preparation&&!Game.Clock.Combat)Game.Skip();
                        SyncTime(frame.seconds);
                        mirror.Apply(frame);
                        WorldMirror.Armor(Game,mirror,frame.armor);
                    }
                    SyncTime(received.seconds+Math.Min(.3,Time.unscaledTime-stamp));
                    mirror.Smooth(dt);
                }
                if(model.World!=seen)
                {
                    seen=model.World;
                    WorldMirror.Apply(Game,seen);
                }
                while(model.Notices.Count>0)
                {
                    var item=model.Notices.Dequeue();
                    if(mirror!=null&&item.unit>=0)mirror.Replay(item);
                    host.MatchNotice(item);
                }
            }
            void SyncTime(double time)
            {
                var target=Math.Min(time,Game.Clock.DurationSeconds);
                while(!Game.Clock.Finished&&target-Game.Clock.MatchSeconds+.00001>=Game.Clock.Step)
                    Game.Clock.Advance();
            }
            public void Steer(GroundPoint axis)
            {
                if(host.steering)return;
                if(axis.Norm2>.01f&&app.Forging)app.Interrupt();
                app.Controls.Input(axis);
            }
            public void Attack(GroundPoint at){app.Interrupt();app.Controls.Attack(at);}
            public void Ability(int slot,GroundPoint at,bool assist){app.Interrupt();app.Controls.Ability(slot,at,assist);}
            public void Quit()=>host.ScreenUI.Back();
        }
    }
}
