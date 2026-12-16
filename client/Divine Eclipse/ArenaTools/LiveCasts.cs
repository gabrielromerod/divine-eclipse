using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using DivineEclipse.Visuals;
using UnityEngine;
using Object=UnityEngine.Object;

// Disposable Play Mode fixture. Use real scene bindings with frozen target movement, not a mock catalog.
public static class LiveCasts
{
    public static string Run()
    {
        var view=Object.FindAnyObjectByType<PracticeView>();
        if(!Application.isPlaying||!view||view.Running)throw new Exception("Enter Play Mode at selection");
        var rows=new List<string>{"rivals,champion,action,animation,releaseTick,particles,damage,healing,shield,accepted,locked,releaseCount,animationOK,status"};
        var problems=new List<string>();
        string[] keys={"BasicAttack","H1","H2","Ultimate"};
        bool Near(float a,float b)=>Math.Abs(a-b)<.01f;
        try
        {
            foreach(int n in new[]{3,11})
            foreach(var kit in view.hud.catalog.settings.combat.roster)
            {
                view.Begin(kit.id,n);
                var game=view.Session;
                var p=game.Player;
                var stage=view.transform.Cast<Transform>().Single(t=>t.gameObject.activeSelf);
                var actor=stage.Find("DE_"+p.Name+"_0").GetComponentInChildren<Animator>();
                var enemy=game.Units[1];
                foreach(var u in game.Units)
                {
                    if(u.Hero)u.Xp.Grant("isolated unlock case",450);
                    if(u==p)continue;
                    u.rootEnd=u.recovery=u.Brain.think=999;
                }
                int released=0;
                long lastRelease=-1;
                game.OnNotice+=notice=>{
                    if(notice.kind==Signal.Release && notice.subject==0)
                    {released++;lastRelease=game.Clock.Ticks;}
                };
                for(int i=0;i<4;i++)
                {
                    released=0;lastRelease=-1;
                    p.position=p.Home.point;
                    enemy.position=p.position-p.position.Unit*1.76f;
                    p.hp=280;p.shield=0;enemy.hp=enemy.MaxHp;
                    enemy.vulnerableEnd=0;
                    game.Sample(p,false);game.Sample(enemy,false);
                    var skill=kit.actions[i];
                    var target=skill.shape==Shape.Aid?p.position:enemy.position;
                    long before=game.Clock.Ticks;
                    actor.Update(.01f);
                    bool accepted=game.Cast(p,i,target);
                    bool locked=p.Remaining(i)>0&&!game.Cast(p,i,target);
                    actor.Update(.11f);
                    string state="DE_"+p.Name+"_Anim_"+keys[i];
                    bool animation=actor.isHuman && actor.avatar.isValid && !actor.fireEvents &&
                        actor.GetCurrentAnimatorStateInfo(0).IsName("Base Layer."+state);
                    for(int step=0;step<game.Climate.ticksPerSecond*4;step++)game.Tick(default);
                    var effect=view.hud.catalog.Champion(p.Name).effects[i];
                    var matches=stage.Cast<Transform>().Where(t=>t.name==effect.name+"(Clone)").ToArray();
                    int playing=matches.Length==1?matches[0].GetComponentsInChildren<ParticleSystem>().Count(ps=>ps.isPlaying):0;
                    float lost=enemy.MaxHp-enemy.hp;
                    long releaseTick=lastRelease-before;
                    bool ok=accepted&&locked&&released==1&&animation&&playing>0&&Near(lost,skill.damage*1.1f) &&
                        Near(p.hp-280,(skill.selfHeal+skill.heal+skill.damage*1.1f*skill.drain)*1.1f) &&
                        Near(p.shield,skill.shield) && releaseTick==Math.Round(skill.release*game.Climate.ticksPerSecond);
                    rows.Add($"{n},{kit.id},{skill.name},{state},{releaseTick},{playing},{lost:F2},{p.hp-280:F2},{p.shield:F2},{accepted},{locked},{released},{animation},{(ok?"pass":"FAIL")}");
                    if(!ok)problems.Add(rows.Last());
                }
            }
        }
        finally
        {
            view.Choose();
            File.WriteAllLines(ArtPipeline.Output(ArtPipeline.ProofFolder+"PlayCasts.csv"),rows);
        }
        return $"{rows.Count-1} casts, {problems.Count} failures. "+string.Join(" | ",problems.Take(4));
    }
}
