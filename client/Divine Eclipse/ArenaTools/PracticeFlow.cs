using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;
using Object=UnityEngine.Object;

// Run after a fresh Play Mode startup. A temporary keyboard drives the real Input System.
// Disposable positions isolate terrain, blocked routes and UI outcomes without changing defaults.
public sealed class PracticeFlow
{
    PracticeView view;
    Keyboard keyboard;
    readonly List<string> readings=new List<string>();
    int failures;
    string file;
    string folder;
    public static string Run()
    {
        var test=new PracticeFlow{view=Object.FindAnyObjectByType<PracticeView>()};
        if(!Application.isPlaying || !test.view || test.view.Running)throw new Exception("Start at selection");
        // The fixture simulates the first session. A previous selection changes
        // the default portrait, and injected input devices can outlive a preview.
        if(test.view.hud.Selection!="Zeus" || test.view.hud.Count!=11)
            throw new Exception("Run PracticeFlow first after entering Play Mode");
        test.file=ArtPipeline.Output(ArtPipeline.ProofFolder+"Session.txt");
        test.folder=ArtPipeline.Output("art/renders/Practice/Session/.folder");
        test.folder=Path.GetDirectoryName(test.folder);
        test.view.StartCoroutine(test.Verify());
        return "Started";
    }
    void Check(bool ok,string name)
    {
        if(!ok)failures++;
        readings.Add((ok?"pass":"FAIL")+" | "+name);
        File.WriteAllLines(file,readings);
    }
    void Press(string name)
    {
        var b=view.hud.Root.Q<Button>(name);
        using(var e=NavigationSubmitEvent.GetPooled())
        {
            e.target=b;
            b.SendEvent(e);
        }
    }
    void Shot(string name)=>ScreenCapture.CaptureScreenshot(Path.Combine(folder,name+".png"));
    void KeyState(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    void Jump(double now)
    {
        var clock=view.Session.Clock;
        while(clock.Now<now && !clock.Finished)clock.Advance();
    }
    void Place(GroundPoint p)
    {
        var session=view.Session;session.Player.position=p;session.Sample(session.Player,false);
    }
    IEnumerator Verify()
    {
        keyboard=InputSystem.AddDevice<Keyboard>();
        try
        {
            Check(!view.Running && view.hud.Count==11 && view.hud.Selection=="Zeus" &&
                view.hud.Root.Q("selection").resolvedStyle.display==DisplayStyle.Flex,"Fresh roster screen, Zeus and 11 AI");
            foreach(int n in new[]{11,3})
            {
                Press(n==3?"few":"many");Press(n==3?"pick-Pachamama":"pick-Zeus");
                yield return null;
                Press("enter");
                yield return null;
                var session=view.Session;
                Check(session!=null && session.Population==n+1,$"Enter {n} AI session");
                if(session==null)yield break;
                var p=session.Player;
                Check(p.Xp.Level==1 && p.hp==p.MaxHp && !p.Xp.Unlocked(2) && !p.Xp.Unlocked(3) &&
                    session.Units.Count(u=>u.Kind==Camp.Minor)==8 &&
                    session.Units.Count(u=>u.Kind==Camp.Boss)==4 && session.Units.Count(u=>u.Kind==Camp.Buff)==4,
                    $"{p.Name} starts with level 1 and 16 camps");
                var here=p.position;
                var now=session.Clock.Now;
                KeyState(Key.W);
                yield return new WaitForSecondsRealtime(.42f);
                KeyState();
                yield return null;
                float traveled=here.Distance(p.position);
                Check(traveled>.8f && (p.position-here).Dot(PracticeView.Direction(Vector2.up))>.7f,
                    $"W, {traveled:F3} m in {session.Clock.Now-now:F3} s");
                here=p.position;KeyState(Key.RightArrow);
                yield return new WaitForSecondsRealtime(.37f);
                KeyState();
                yield return null;
                traveled=here.Distance(p.position);
                Check(traveled>.76f && (p.position-here).Dot(PracticeView.Direction(Vector2.right))>.7f,
                    $"Right arrow, {traveled:F3} m");
                Press("pause");yield return null;
                here=p.position;now=session.Clock.Now;
                yield return new WaitForSecondsRealtime(.13f);
                Check(view.Paused && session.Clock.Now==now && p.position.Distance(here)==0,"Pause freezes clock and motion");
                Press("resume");yield return null;
                Check(!view.Paused,"Resume");
                // Keep others stationary but preserve the real player, capsule, terrain, camera and controllers.
                foreach(var u in session.Units.Skip(1))u.rootEnd=u.recovery=u.Brain.think=999;
                var target=session.Units[1];target.position=p.position+p.direction*1.8f;
                int fires=0,bolts=0;
                session.OnNotice+=msg=>{
                    if(msg.kind==Signal.Release && msg.subject==0 && msg.slot==0)fires++;
                    if(msg.kind==Signal.Release && msg.subject==0 && msg.slot==1)bolts++;
                };
                KeyState(Key.Space);
                yield return new WaitForSecondsRealtime(.85f);
                KeyState();yield return null;
                Check(fires==1 && target.hp<target.MaxHp,$"Space fires one assisted basic, target HP {target.hp:F2} of {target.MaxHp:F2}");
                KeyState(Key.Q);yield return new WaitForSecondsRealtime(.18f);KeyState();
                yield return new WaitForSecondsRealtime(.76f);
                Check(bolts==1 && p.Remaining(1)>0,$"Aimed Q released once, {p.Remaining(1):F2} s left");
                Place(new GroundPoint(9,-54));
                yield return new WaitForSecondsRealtime(.37f);
                var raised=new GroundPoint(9,-54);
                ArenaFooting.At(raised,out var floor);
                var pixel=view.lens.WorldToScreenPoint(floor);
                bool hit=view.GroundUnder(pixel,out var q);
                Check(hit && raised.Distance(q)<.07f && p.ground.high && view.lens.orthographicSize>11,
                    $"Terrace aim at elevation {floor.y:F2} m, error {raised.Distance(q):F4} m, sight {p.ground.sight:F0} m");
                if(n==11)Shot("Terrace");
                yield return null;
                var patch=session.Map.sites.First(s=>s.kind=="Cover");
                target.position=patch.point;
                Place(patch.point+new GroundPoint(-6,0));
                yield return new WaitForSecondsRealtime(.12f);
                var body=view.transform.Cast<Transform>().Single(t=>t.gameObject.activeSelf).Find("DE_"+target.Name+"_1");
                Check(!body.gameObject.activeSelf && !session.Sees(p,target),"Hidden target has neither a lock nor a visible model");
                Place(patch.point+new GroundPoint(-1.35f,0));
                yield return new WaitForSecondsRealtime(.12f);
                p.revealed=0;
                yield return new WaitForSecondsRealtime(.17f);
                Check(body.gameObject.activeSelf && session.Sees(p,target),"Inside the same patch the model returns");
                if(n==11)Shot("Bamboo");
                yield return null;
                Place(new GroundPoint(0,-50));
                Jump(85.06);
                yield return new WaitForSecondsRealtime(.09f);
                Check(view.weather.All(w=>w.WarningVisible&&!w.EffectVisible),"All four regions telegraph before second 90");
                if(n==11)Shot("LandslideWarning");
                yield return null;
                var tile=session.Map.sites.Where(s=>s.kind=="Pass").ElementAt(n==11?0:1);
                Place(tile.point);
                Jump(89.90);
                yield return new WaitForSecondsRealtime(.27f);
                int exits=0;
                for(int axis=0;axis<8;axis++)
                {
                    float angle=axis*Mathf.PI/4;
                    var step=new GroundPoint(Mathf.Cos(angle),Mathf.Sin(angle))*.15f;
                    var next=p.position;
                    for(int k=0;k<6;k++)next=session.Surface.Move(next,step);
                    if(next.Distance(p.position)>.65f)exits++;
                }
                Check(exits>=3 && p.position.Distance(tile.point)>1.45f &&
                    !Physics.CheckCapsule(ArenaFooting.World(p.position,tile.y+.5f),
                        ArenaFooting.World(p.position,tile.y+1.5f),ArenaFooting.Radius,ArenaFooting.SolidMask,QueryTriggerInteraction.Ignore),
                    $"{tile.id} occupied at collapse, moved {tile.point.Distance(p.position):F3} m clear with {exits} escape directions");
                Place(new GroundPoint(0,-50));
                yield return new WaitForSecondsRealtime(.09f);
                int Closed()=>Object.FindObjectsByType<NavMeshObstacle>().Count(o=>o.carving&&o.isActiveAndEnabled);
                Check(view.weather.All(w=>w.EffectVisible) && Closed()==2,"Two blocked paths while the regional events play");
                if(n==11)Shot("Landslide");
                yield return null;
                p.buffEnd=session.Clock.Now+20;
                p.blessing[1]=session.Clock.Now+48;
                var prior=p.position;
                var xp=p.Xp.Experience;
                p.ready[1]=session.Clock.Now+2.25;
                double buff=p.buffEnd-session.Clock.Now,cd=p.Remaining(1);
                Press("skip");
                Check(session.Clock.MatchSeconds==300 && Closed()==2 && p.position.Distance(prior)==0 &&
                    xp==p.Xp.Experience && p.buffEnd-session.Clock.Now==buff && p.Remaining(1)==cd &&
                    view.boundary.Visible && view.boundary.Radius==113,"Skip keeps time, XP, position, cooldown and active closure");
                Jump(105.1);
                yield return new WaitForSecondsRealtime(.16f);
                Check(!view.weather[2].EffectVisible && Closed()==0 && view.weather[1].EffectVisible && p.CooldownScale<1,
                    "Closure reopens on the old clock while fog and cooldown reduction remain active");
                p.hp=0;
                yield return new WaitForSecondsRealtime(.1f);
                Check(!view.hud.Active&&view.hud.Root.Q<Label>("outcome").text=="Defeated","Defeat offers restart");
                Press("restart");yield return null;
                var fresh=view.Session;
                Check(fresh!=session && fresh.Player.Name==p.Name && fresh.Population==n+1 && fresh.Player.Xp.Level==1 &&
                    fresh.Player.CooldownScale==1 && fresh.Player.blessing.All(x=>x==0) && fresh.Clock.Now<1 &&
                    fresh.Units.All(t=>t.Alive) && !view.boundary.Visible && Closed()==0,"Restart clears effects and defeats");
                Jump(299.9);
                yield return new WaitForSecondsRealtime(.32f);
                Check(fresh.Clock.Combat && fresh.Clock.MatchSeconds>=300 && view.boundary.Visible &&
                    fresh.Units.Take(fresh.Population).Count(t=>fresh.Rival(fresh.Player,t))==n,"Clock crosses minute five without skipping");
                Jump(899.93);
                yield return new WaitForSecondsRealtime(.23f);
                Check(fresh.Clock.Finished && fresh.Clock.MatchSeconds==900 && view.boundary.Radius==4 &&
                    view.hud.Root.Q<Label>("outcome").text=="Practice complete","15-minute limit and 4 m final radius");
                Press("restart");yield return null;
                Jump(93);
                yield return new WaitForSecondsRealtime(.15f);
                Press("pause");yield return null;
                Press("choose");yield return new WaitForSecondsRealtime(.1f);
                Check(!view.Running && Closed()==0 && view.weather.All(w=>!w.WarningVisible&&!w.EffectVisible) &&
                    !view.boundary.Visible && view.transform.childCount==0,"Exit during closure restores champion selection and all routes");
            }
        }
        finally
        {
            if(keyboard!=null)InputSystem.RemoveDevice(keyboard);
            if(view.Running)view.Choose();
            File.AppendAllText(file,readings.Count+" checks, "+failures+" failures\n");
        }
    }
}
