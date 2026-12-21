using static DivineEclipse.Arena.Words;
using System;
using System.Collections.Generic;
using DivineEclipse.Arena;
using DivineEclipse.Arena.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace DivineEclipse.Visuals
{
    [DisallowMultipleComponent]
    public sealed class PracticeView : MonoBehaviour
    {
        public ArenaWorld world;
        public PoseFooting.SurfaceTiles floorTiles;
        public PracticeHud hud;
        public Camera lens;
        public Renderer templeRoof;
        public EnvironmentalEventVisual[] weather;
        public EclipseRingVisual boundary;
        public CaptureAreaVisual[] objectives;
        public PracticeSession Session { get; private set; }
        public bool Running=>Session!=null;
        public bool Paused { get; private set; }
        // Set during a server match: the session is a mirror and every action goes to the server.
        public IMatchLink Link { get; set; }
        public int CameraUnit;
        public Func<bool> Blocked;
        public Action LeavePractice;
        bool? controllerHints;
        public Func<Vector2,bool> OverOverlay;
        public bool AssistKeyboard;
        public Func<GroundPoint> GuidedDirection;
        bool suppressUntilRelease;
        public void ClearHeld()
        {
            aimKey=selectedSlot=-1;mouseBasic=attackTap=false;
            suppressUntilRelease=true;
            if(hud.Root!=null){hud.CancelGestures();hud.Hint(-1);}
            Link?.Steer(default);
        }
        public void AttachSession(PracticeSession game,IMatchLink link)
        {
            ResetStage();
            Session=game;Link=link;
            CreateStage("Journey");
            Predict(link);
            props=new WorldProps(stage);
            hud.Select(game.Player.Name);hud.Population(game.Population-1);hud.Show(game);
            Present(0,true);
        }

        readonly Weather[] shown=new Weather[4];
        readonly List<Rect> tagPositions=new List<Rect>(40);
        PracticeActor[] actors;
        PracticeMarks marks;
        WorldProps props;
        ArenaStrokes strokes;
        public OlympusStorm Storm { get; private set; }
        Transform stage,focus;
        float accrued,nextHud,zoom;
        Vector3 cameraFocus,cameraVelocity;
        int followed=-1;
        bool mouseBasic,attackTap,ended;
        int aimKey=-1;
        double aimStarted;
        void BeginAim(int slot)
        {
            aimKey=slot;
            aimStarted=Time.unscaledTimeAsDouble;
        }
        GroundPoint aim;
        int selectedSlot=-1;
        const float Distance=29.56f;
        static readonly Quaternion View=Quaternion.Euler(40,-45,0);

        void Awake()
        {
            focus=lens.transform.Find("Ground focus");
            hud.Enter+=Begin;
            hud.Skip+=Skip;
            hud.Pause+=Pause;
            hud.Resume+=Resume;
            hud.Exit+=Choose;
            hud.ActionReleased+=ReleaseTouch;
        }
        void OnDestroy()
        {
            if(hud)
            {
                hud.Enter-=Begin;
                hud.Skip-=Skip;
                hud.Pause-=Pause;
                hud.Resume-=Resume;
                hud.Exit-=Choose;
                hud.ActionReleased-=ReleaseTouch;
            }
            if(Session!=null)Session.OnNotice-=Notice;
            Storm?.Dispose();
            strokes?.Dispose();
        }
        void ResetStage()
        {
            if(Session!=null)Session.OnNotice-=Notice;
            Link=null;
            if(hud)hud.Prediction=null;
            Storm?.Dispose();Storm=null;
            strokes?.Dispose();strokes=null;
            if(stage){stage.gameObject.SetActive(false);Destroy(stage.gameObject);}
            Session=null;actors=null;marks=null;props=null;
            aimKey=selectedSlot=-1;
            mouseBasic=attackTap=ended=Paused=false;
            accrued=nextHud=0;zoom=9.2f;
            if(templeRoof)templeRoof.forceRenderingOff=false;
            boundary.Hide();
            for(int i=0;i<weather.Length;i++){weather[i].Stop();shown[i]=Weather.Quiet;}
            foreach(var v in objectives){v.SetOwner(-1);v.ResetProgress();}
        }
        public System.Collections.IEnumerator AttachField(PracticeSession game,IMatchLink link,Action<int,int> progress)
        {
            ResetStage();
            var build=MakeStage(game,"Match");
            yield return null;
            while(build.MoveNext())
            {
                // Resolve each first pose with its own placement. Render the party
                // once behind the loading screen before adding the camp actors.
                actors[build.Current-1].Sync(game,0,true,CameraUnit);
                lens.enabled=build.Current==game.Population;
                if(lens.enabled)PositionCamera(actors[CameraUnit].Body.position+Vector3.up*.83f);
                progress(build.Current,game.Units.Length);
                yield return null;
            }
            Session=game;Link=link;
            Predict(link);
            props=new WorldProps(stage);
            hud.Select(game.Player.Name);hud.Population(game.Population-1);hud.Show(game);
            Present(0,true);
            yield return null;
        }
        void CreateStage(string stageName)
        {
            var build=MakeStage(Session,stageName);
            while(build.MoveNext()){}
        }
        IEnumerator<int> MakeStage(PracticeSession game,string stageName)
        {
            stage=new GameObject(stageName).transform;
            stage.SetParent(transform,false);
            actors=new PracticeActor[game.Units.Length];
            for(int i=0;i<actors.Length;i++)
            {
                actors[i]=new PracticeActor(game.Units[i],hud.catalog,stage,floorTiles);
                yield return i+1;
            }
            game.OnNotice+=Notice;
            marks=new PracticeMarks(hud.catalog,stage);
            strokes=new ArenaStrokes(stage,hud.catalog.arc);
            Storm=new OlympusStorm(stage,actors.Length);
            Storm.Observe(game);
        }
        public void Begin(string champion,int rivals)
        {
            ResetStage();
            var config=hud.catalog.settings;
            Session=new PracticeSession(world.Map,new UnitySurface(),config.climate,config.progression,
                config.combat,champion,rivals,world.Passes());
            CreateStage("Local practice");
            hud.Select(champion);hud.Population(rivals);hud.Show(Session);
            Present(0,true);
            hud.Toast(T("practice.begin"),3.25f);
        }
        // Builds a mirror of a server match. Every champion is listed, the local player first.
        public PracticeSession OpenMatch(IReadOnlyList<string> lineup)
        {
            ResetStage();
            var config=hud.catalog.settings;
            Session=PracticeSession.ForMatch(world.Map,new UnitySurface(),config.climate,config.progression,
                config.combat,lineup,world.Passes());
            CreateStage("Server match");
            props=new WorldProps(stage);
            hud.Select(lineup[0]);hud.Population(lineup.Count-1);hud.Show(Session);
            Present(0,true);
            return Session;
        }
        public void Choose()
        {
            if(Link!=null){Link.Quit();return;}
            ResetStage();hud.Show(null);
            lens.orthographicSize=11.2f;
            lens.transform.SetPositionAndRotation(View*Vector3.back*Distance,View);
            if(focus)focus.position=Vector3.zero;
        }
        public void Skip()
        {
            if(!Running||Link!=null||Session.Finished||Paused||Session.Clock.Combat)return;
            Session.Skip();
            hud.Toast(T("practice.fight"));
            WeatherDisplay();hud.Refresh();
        }
        void Pause()=>SetPause(true);
        void Resume()=>SetPause(false);
        public void SetPause(bool value)
        {
            if(!Running || Link!=null || Session.Finished || Paused==value)return;
            Paused=value;
            aimKey=selectedSlot=-1;mouseBasic=attackTap=false;
            foreach(var actor in actors)actor.Freeze(value);
            Storm.Freeze(value);
            marks.Freeze(value);hud.Show(Session,value);
        }
        void OnApplicationFocus(bool gained)
        {
            if(!gained && hud)
            {
                aimKey=selectedSlot=-1;mouseBasic=attackTap=false;
                hud.CancelGestures();
            }
        }
        /// <summary>A predicted windup or release for the local champion. Sound follows it. Never an outcome.</summary>
        public event Action<Notice> Predicted;
        // The local champion's pose, facing and cooldown display read the prediction. Nothing else does.
        void Predict(IMatchLink link)
        {
            var casts=link?.Casts;
            hud.Prediction=casts;
            if(casts==null||actors==null)return;
            actors[0].Prediction=casts;
            casts.OnCue+=n=>
            {
                if(actors==null)return;
                actors[0].Cue(n,Session.Clock.Now);
                if(n.kind==Signal.Release)marks.Cue(Session,n);
                Predicted?.Invoke(n);
            };
            casts.Cancelled+=()=>{if(actors!=null)actors[0].CancelCast();};
        }
        void Notice(Notice n)
        {
            actors[n.subject].Cue(n,Session.Clock.Now);
            marks.Cue(Session,n);
            if(n.subject==0)
            {
                if(n.kind==Signal.Level)hud.Toast(T(n.amount==2?"gain.second":n.amount==4?"gain.ultimate":"gain.level",(int)n.amount));
                if(n.kind==Signal.Experience)hud.Toast(T("gain.xp",(int)n.amount),1.5f);
                if(n.kind==Signal.Blessing)hud.Toast(T("gain.blessing",T("blessing."+n.slot),(int)n.amount));
                if(n.kind==Signal.Buff)hud.Toast(T("gain.buff",(int)n.amount));
            }
            if(n.kind==Signal.Warning && n.other==0)
                hud.Toast(T("gain.dodge",TitleFor(Session.Units[n.subject])),1.15f);
        }
        void WeatherDisplay()
        {
            var clock=Session.Clock;
            for(int i=0;i<4;i++)
            {
                var now=clock.Event(i);
                if(shown[i]==now)continue;
                if(now==Weather.Warning)weather[i].ShowWarning(Session.Climate.warning);
                else if(now==Weather.Active)weather[i].Play(clock.EventDuration(i));
                else weather[i].Stop();
                shown[i]=now;
            }
            if(!clock.Combat)return;
            boundary.SetRadius(clock.Radius);
            if(boundary.DamageTier!=clock.Tier)boundary.SetDamageTier(clock.Tier);
        }
        public static GroundPoint Direction(Vector2 input)
            =>new GroundPoint((input.x-input.y)*.70710678f,(input.x+input.y)*.70710678f);
        public bool GroundUnder(Vector2 pixel,out GroundPoint point)
        {
            var ray=lens.ScreenPointToRay(pixel);
            if(Physics.Raycast(ray,out var hit,lens.farClipPlane,ArenaFooting.FloorMask,QueryTriggerInteraction.Ignore))
            {
                point=ArenaFooting.Flat(hit.point);
                return true;
            }
            point=default;return false;
        }
        GroundPoint TouchTarget(int slot,Vector2 motion)
        {
            var p=Session.Player;
            float range=Session.Reach(p,slot);
            if(motion.sqrMagnitude>.01f)return p.position+Direction(motion)*range;
            if(p.Kit.actions[slot].shape==Arena.Shape.Aid)return p.position;
            return Session.Assisted(p,range)?.position??p.position+p.direction*range;
        }
        void ReleaseTouch(int slot,Vector2 motion)
        {
            if(!hud.Active||Blocked?.Invoke()==true)return;
            if(slot==0){attackTap=true;return;}
            Request(slot,TouchTarget(slot,motion),motion.sqrMagnitude<=.01f);
        }
        void Request(int slot,GroundPoint target,bool assist)
        {
            var p=Session.Player;
            var delta=target-p.position;
            float reach=Session.Reach(p,slot);
            if(delta.Length>reach)target=p.position+delta.Unit*reach;
            if(Link!=null){Link.Ability(slot,target,assist);return;}
            if(Session.Cast(p,slot,target,assist)){hud.Refresh();return;}
            if(!p.Xp.Unlocked(slot))hud.Toast(T("practice.need",Session.Awards.thresholds[slot==2?1:3]),1.1f);
            else if(p.Ready(slot))hud.Toast(T(Session.Clock.Now<p.rootEnd?"status.Rooted":"practice.ground"),1);
        }
        GroundPoint Controls(Keyboard keyboard)
        {
            Vector2 input=hud.Stick;
            if(keyboard!=null)
            {
                if(keyboard.aKey.isPressed||keyboard.leftArrowKey.isPressed)input.x-=1;
                if(keyboard.dKey.isPressed||keyboard.rightArrowKey.isPressed)input.x+=1;
                if(keyboard.wKey.isPressed||keyboard.upArrowKey.isPressed)input.y+=1;
                if(keyboard.sKey.isPressed||keyboard.downArrowKey.isPressed)input.y-=1;
                if(keyboard.spaceKey.wasPressedThisFrame)attackTap=true;
                if(keyboard.qKey.wasPressedThisFrame||keyboard.digit2Key.wasPressedThisFrame)BeginAim(1);
                if(keyboard.eKey.wasPressedThisFrame||keyboard.digit3Key.wasPressedThisFrame)BeginAim(2);
                if(keyboard.rKey.wasPressedThisFrame||keyboard.digit4Key.wasPressedThisFrame)BeginAim(3);
            }
            var pad=Gamepad.current;
            if(pad!=null)
            {
                input+=pad.leftStick.ReadValue();
                if(pad.buttonWest.wasPressedThisFrame)attackTap=true;
                int use=pad.leftShoulder.wasPressedThisFrame?1:pad.rightShoulder.wasPressedThisFrame?2:
                    pad.buttonNorth.wasPressedThisFrame?3:-1;
                if(use>0)
                {
                    Vector2 point=pad.rightStick.ReadValue();
                    Request(use,TouchTarget(use,point),point.sqrMagnitude<=.01f);
                }
            }
            var mouse=Mouse.current;
            Vector2 pixel=mouse==null?Vector2.zero:mouse.position.ReadValue();
            if(mouse!=null)
            {
                if(!mouse.leftButton.isPressed)mouseBasic=false;
                if(mouse.leftButton.wasPressedThisFrame && !hud.OverControl(pixel) && OverOverlay?.Invoke(pixel)!=true)mouseBasic=attackTap=true;
                if(mouse.rightButton.wasPressedThisFrame && aimKey>0){aimKey=-1;hud.Hint(-1);}
            }
            selectedSlot=hud.Aiming;
            if(selectedSlot>0)aim=TouchTarget(selectedSlot,hud.Drag);
            if(aimKey>0)
            {
                selectedSlot=aimKey;
                hud.Hint(aimKey);
                bool automatic=AssistKeyboard || mouse==null;
                var target=automatic?null:PracticeHud.QuickTarget(Session,aimKey,
                    Time.unscaledTimeAsDouble-aimStarted,InputSystem.settings.defaultTapTime);
                bool assist=automatic || target!=null;
                var caster=Session.Player;
                float reach=Session.Reach(caster,aimKey);
                if(target!=null)aim=target.position;
                else if(automatic)aim=TouchTarget(aimKey,default);
                else if(!GroundUnder(pixel,out aim))aim=caster.position+caster.direction*reach;
                else if(aim.Distance(caster.position)>reach)aim=caster.position+(aim-caster.position).Unit*reach;
                var key=keyboard==null?null:aimKey==1?keyboard.qKey:aimKey==2?keyboard.eKey:keyboard.rKey;
                var digit=keyboard==null?null:aimKey==1?keyboard.digit2Key:aimKey==2?keyboard.digit3Key:keyboard.digit4Key;
                if(key==null || (!key.isPressed && !digit.isPressed))
                {
                    Request(aimKey,aim,assist);aimKey=selectedSlot=-1;hud.Hint(-1);
                }
            }
            return Direction(Vector2.ClampMagnitude(input,1));
        }
        void Update()
        {
            var keys=Keyboard.current;
            var pad=Gamepad.current;
            bool blocked=Blocked?.Invoke()==true;
            if(Link==null&&hud.Root!=null&&(!Running||Paused||ended))
            {
                if(controllerHints!=(pad!=null))hud.ControllerHints(pad!=null);
                controllerHints=pad!=null;
            }
            else controllerHints=null;
            bool confirm=keys?.enterKey.wasPressedThisFrame==true||pad?.buttonSouth.wasPressedThisFrame==true;
            bool back=keys?.escapeKey.wasPressedThisFrame==true||pad?.buttonEast.wasPressedThisFrame==true;
            if(!Running)
            {
                if(blocked||hud.Root==null||hud.Root.resolvedStyle.display==DisplayStyle.None)return;
                if(back){LeavePractice?.Invoke();return;}
                if(keys?.tabKey.wasPressedThisFrame==true||pad?.leftShoulder.wasPressedThisFrame==true||
                   pad?.rightShoulder.wasPressedThisFrame==true)hud.Population(hud.Count==3?11:3);
                int dx=keys?.rightArrowKey.wasPressedThisFrame==true||pad?.dpad.right.wasPressedThisFrame==true?1:
                    keys?.leftArrowKey.wasPressedThisFrame==true||pad?.dpad.left.wasPressedThisFrame==true?-1:0;
                int dy=keys?.downArrowKey.wasPressedThisFrame==true||pad?.dpad.down.wasPressedThisFrame==true?1:
                    keys?.upArrowKey.wasPressedThisFrame==true||pad?.dpad.up.wasPressedThisFrame==true?-1:0;
                if(dx!=0||dy!=0)hud.StepChoice(dx,dy);
                if(confirm)hud.Confirm();
                return;
            }
            if(!blocked&&Link==null)
            {
                if(ended||Paused)
                {
                    if(confirm){if(ended)hud.Confirm();else Resume();return;}
                    if(pad?.buttonNorth.wasPressedThisFrame==true||keys?.cKey.wasPressedThisFrame==true){Choose();return;}
                    if(Paused&&(keys?.rKey.wasPressedThisFrame==true||pad?.buttonWest.wasPressedThisFrame==true)){hud.Confirm();return;}
                    if(back){if(ended)Choose();else Resume();return;}
                }
                if(!ended&&(back||pad?.startButton.wasPressedThisFrame==true)){SetPause(!Paused);return;}
                if(!ended&&!Paused)
                {
                    if(keys?.mKey.wasPressedThisFrame==true||pad?.dpad.up.wasPressedThisFrame==true)hud.ToggleMap();
                    if(keys?.fKey.wasPressedThisFrame==true||pad?.dpad.down.wasPressedThisFrame==true)Skip();
                }
            }
            if(Paused || ended)return;
            if(blocked && !suppressUntilRelease)ClearHeld();
            if(suppressUntilRelease&&!blocked&&!hud.Attacking&&hud.Stick.sqrMagnitude<.001f &&
                Mouse.current?.leftButton.isPressed!=true && keys?.spaceKey.isPressed!=true &&
                Gamepad.current?.buttonWest.isPressed!=true)suppressUntilRelease=false;
            var movement=blocked?default:GuidedDirection!=null?GuidedDirection():Controls(keys);
            bool held=!blocked&&!suppressUntilRelease&&(mouseBasic || hud.Attacking ||
                keys?.spaceKey.isPressed==true || Gamepad.current?.buttonWest.isPressed==true);
            if(blocked)attackTap=false;
            if(Link!=null)
            {
                Link.Steer(movement);
                if(held||attackTap)
                    {
                    // Send the clicked rival's location for the server's observed-tick hit check.
                    var me=Session.Player;
                    var target=Session.Assisted(me,Session.Reach(me,0));
                    if(mouseBasic&&Mouse.current!=null&&GroundUnder(Mouse.current.position.ReadValue(),out var cursor))
                    {
                        float best=Session.Combat.formation;
                        foreach(var unit in Session.Units)
                        {
                            if(!Session.Rival(me,unit)||!Session.Sees(me,unit))continue;
                            float distance=cursor.Distance(unit.position);
                            if(distance<best){best=distance;target=unit;}
                        }
                    }
                    Link.Attack(target?.position??me.position,target?.Id??-1);
                }
                attackTap=false;
                Link.Advance(Time.deltaTime);
                if(Session==null)return;
                Storm.Observe(Session);
                Present(Time.deltaTime,false,held);
                return;
            }
            accrued+=Time.deltaTime;
            float step=Session.Clock.Step;
            while(accrued>=step && !Session.Finished)
            {
                Session.Tick(movement,held||attackTap);
                Storm.Observe(Session);
                if(shown[2]!=Session.Clock.Event(2))WeatherDisplay();
                attackTap=false;
                accrued-=step;
            }
            Present(Time.deltaTime,false,held);
            if(Session.Finished)
            {
                ended=true;
                hud.Show(Session);
            }
        }
        bool pendingPose,showAttack;
        void LateUpdate()
        {
            if(!pendingPose || actors==null)return;
            pendingPose=false;
            strokes.Begin();
            strokes.View=lens.transform.forward;
            double time=Session.Clock.Now;
            Storm.Begin(time,actors[0].Body.position);
            bool full=MotionQuality.Detailed;
            for(int i=0;i<actors.Length;i++)
            {
                var actor=actors[i];
                actor.FitPose(strokes,(float)time);
                if(actor.Visible)Storm.Paint(i,actor.Body.position,time,strokes,full);
            }
            Storm.Finish(time);
            marks.Draw(Session,selectedSlot,aim,showAttack,strokes,actors);
            strokes.Finish();
        }
        void PositionCamera(Vector3 at)
        {
            lens.orthographicSize=zoom;
            lens.transform.SetPositionAndRotation(at-View*Vector3.forward*Distance,View);
            if(focus)focus.position=at;
        }
        void Present(float dt,bool snap,bool attacking=false)
        {
            WeatherDisplay();
            foreach(var actor in actors)actor.Sync(Session,dt,snap,CameraUnit);
            if(props!=null)props.Sync(Session,Time.time);
            pendingPose=true;
            var at=actors[CameraUnit].Body.position+Vector3.up*.83f;
            float size=Session.Player.ground.high?11.7f:9.2f;
            zoom=Mathf.Lerp(zoom,size,snap?1:1-Mathf.Exp(-5*dt));
            if(snap||followed!=CameraUnit||(cameraFocus-at).sqrMagnitude>9)
            {
                followed=CameraUnit;cameraFocus=at;cameraVelocity=Vector3.zero;
            }
            else if(dt>0)
                cameraFocus=Vector3.SmoothDamp(cameraFocus,at,ref cameraVelocity,.065f,Mathf.Infinity,dt);
            PositionCamera(cameraFocus);
            // The Greek peristyle is open. Show its interior during a walk underneath.
            if(templeRoof)
            {
                var b=templeRoof.bounds;
                var edge=templeRoof.forceRenderingOff?.42f:0f;
                templeRoof.forceRenderingOff=Mathf.Abs(at.x-b.center.x)<b.extents.x+edge
                    && Mathf.Abs(at.z-b.center.z)<b.extents.z+edge;
            }
            var tags=hud.Tags;
            if(tags?.parent!=null)
            {
                tagPositions.Clear();
                var widgets=tags.parent;
                for(int i=0;i<widgets.childCount;i++)
                {
                    var panel=widgets[i];
                    if(panel==tags || panel.resolvedStyle.display==DisplayStyle.None)continue;
                    var area=tags.WorldToLocal(panel.worldBound);
                    if(panel.name=="hotbar")area.yMin-=15;
                    tagPositions.Add(area);
                }
                foreach(var actor in actors)actor.DrawTag(Session,lens,tags,tagPositions);
            }
            showAttack=attacking;
            nextHud-=dt;
            if(nextHud<=0){hud.Refresh();nextHud=.08f;}
        }
    }
}
