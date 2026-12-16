using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using UnityEngine;

// Controlled geometry keeps target motion out of damage assertions. Rivals.cs covers scene paths.
public static class CombatCases
{
    sealed class Field : IArenaSurface
    {
        public float Height(GroundPoint p)=>0;
        public GroundPoint Move(GroundPoint from,GroundPoint delta)=>from;
        public bool Clear(GroundPoint a,GroundPoint b)=>true;
        public bool Path(GroundPoint a,GroundPoint b,List<GroundPoint> way){way.Add(b);return true;}
    }
    static PracticeSettings cfg;
    static ArenaMap map;
    static PracticeSession New(string id,int rivals)
        => new PracticeSession(map,new Field(),cfg.climate,cfg.progression,cfg.combat,id,rivals);

    static void Still(PracticeSession game,Fighter other,float distance)
    {
        game.Player.position=default;
        foreach(var u in game.Units.Skip(1))
        {
            if(u!=other)u.hp=0;
            u.recovery=double.PositiveInfinity;
            u.Brain.think=double.PositiveInfinity;
        }
        other.position=new GroundPoint(distance,0);
        game.Sample(game.Player,false);game.Sample(other,false);
    }
    static void Advance(PracticeSession g,float seconds)
    {
        for(int j=0;j<(int)MathF.Round(seconds*cfg.climate.ticksPerSecond);j++)g.Tick(default);
    }
    public static string Run()
    {
        cfg=ArtPipeline.Load<PracticeSettings>(ArtPipeline.PracticeConfig);
        map=UnityEngine.Object.FindAnyObjectByType<ArenaWorld>().Map;
        int failures=0;
        var errors=new List<string>();
        var rows=new List<string>{"rivals,champion,slot,action,accepted,releases,hpLost,hpGained,shield,lockedOnCooldown,result"};
        var checks=new List<string>();
        void Check(bool ok,string label)
        {
            checks.Add((ok?"pass":"FAIL")+" | "+label);
            if(!ok){failures++;errors.Add(label);}
        }
        bool Near(float a,float b)=>Math.Abs(a-b)<.01f;
        foreach(int rivals in new[]{3,11})
        foreach(var kit in cfg.combat.roster)
        {
            var baseline=New(kit.id,rivals);
            var spawn=baseline.Units.Take(baseline.Population).ToArray();
            Check(baseline.Player.Name==kit.id && spawn.Select(u=>u.position).Distinct().Count()==rivals+1&&
                spawn.Select(u=>u.Name).Distinct().Count()==rivals+1 &&
                spawn.GroupBy(u=>u.Team).All(g=>g.Count()==(rivals+1)/4) &&
                spawn.GroupBy(u=>u.Kit.role).Count()==4,kit.id+" balanced roster · "+rivals);
            Check(spawn.Count(u=>baseline.Ally(baseline.Player,u))==(rivals==11?3:1),kit.id+" preparation allies · "+rivals);
            baseline.Skip();
            Check(spawn.Count(u=>baseline.Rival(baseline.Player,u))==rivals,kit.id+" combat rivals · "+rivals);
            for(int slot=0;slot<4;slot++)
            {
                var g=New(kit.id,rivals);var p=g.Player;var enemy=g.Units[1];
                Still(g,enemy,1.75f);
                foreach(var unit in g.Units.Take(g.Population))unit.Xp.Grant("separate test fixture",450);
                p.hp=280;enemy.hp=enemy.MaxHp;
                int fires=0;
                g.OnNotice+=n=>{if(n.kind==Signal.Release && n.subject==0 && n.slot==slot)fires++;};
                var a=p.Kit.actions[slot];
                bool accepted=g.Cast(p,slot,a.shape==Shape.Aid?p.position:enemy.position);
                bool locked=p.Remaining(slot)>0&&!g.Cast(p,slot,enemy.position);
                Advance(g,3.2f);
                float lost=enemy.MaxHp-enemy.hp;
                bool ok=accepted&&locked&&fires==1&&Near(lost,a.damage*1.1f) &&
                    Near(p.shield,a.shield) && Near(p.hp-280,(a.selfHeal+a.heal+a.damage*1.1f*a.drain)*1.1f);
                rows.Add($"{rivals},{p.Name},{slot},{a.name},{accepted},{fires},{lost:F2},{p.hp-280:F2},{p.shield:F2},{locked},{(ok?"pass":"FAIL")}");
                if(!ok){failures++;errors.Add(rows.Last());}
            }
        }
        foreach(int rivals in new[]{3,11})
        {
            var g=New("Zeus",rivals);var p=g.Player;var v=g.Units[1];
            Still(g,v,4);v.hp=2;
            g.Cast(p,0,v.position);Advance(g,1.1f);
            Check(v.hp==1 && p.Xp.Experience==0,"Nonlethal preparation PvP · "+rivals);
            g.Cast(p,0,v.position);Advance(g,.45f);
            Check(g.Impacts.Count==1,"Projectile in flight before skip · "+rivals);
            var ready=p.Remaining(0);var prev=p.position;
            g.Skip();
            Check(Near(ready,p.Remaining(0)) && p.position.Distance(prev)==0 && v.hp==1,
                "Skip preserves positions HP and cooldowns · "+rivals);
            Advance(g,.3f);
            Check(!v.Alive && p.Xp.Experience==100 && p.defeats==1,"Lethal after skip · "+rivals);
            Advance(g,4);Check(!v.Alive && p.Xp.Experience==100,"No second elimination or respawn · "+rivals);
            g=New("Inti",rivals);p=g.Player;v=g.Units[1];Still(g,v,1.6f);
            p.Xp.Grant("fixture",100);v.hp=21;
            g.Cast(p,2,v.position);Advance(g,.86f);
            Check(v.hp==1 && v.Speed<v.Stats.speed,"Slow and floor during damage over time · "+rivals);
            g.Skip();Advance(g,2);
            Check(!v.Alive && p.Xp.Experience==200,"Delayed ticks use impact phase and award once · "+rivals);
            g=New("Amaterasu",rivals);p=g.Player;v=g.Units[1];Still(g,v,3);
            int support=rivals==11?4:0;
            var ally=g.Units[support];ally.hp=320;
            if(ally!=p)ally.position=new GroundPoint(-1.4f,0);
            p.Xp.Grant("fixture",100);g.Cast(p,1,ally.position);Advance(g,1);
            Check(Near(ally.hp,460),"Solar Blessing targets self or allied champion · "+rivals);
            g.Cast(p,2,ally.position);Advance(g,1);
            Check(Near(ally.shield,160),"Sacred Mirror targets self or ally · "+rivals);
        }
        {
            var g=New("Amaterasu",11);
            var p=g.Player;
            var friend=g.Units[4];
            Still(g,friend,1.1f);
            p.hp=friend.hp=250;
            g.Cast(p,1,p.position,true);Advance(g,1);
            Check(Near(p.hp,390) && Near(friend.hp,250),"Self-target a heal beside a hurt ally");
        }
        {
            var g=New("Athena",3);
            var p=g.Player;var enemy=g.Units[1];
            Still(g,enemy,6);
            p.Xp.Grant("fixture",100);p.hp=250;
            g.Cast(p,2,p.position,true);Advance(g,1);
            Check(Near(p.hp,345) && Near(enemy.hp,enemy.MaxHp),
                "Assisted group heal stays on caster with a rival in range");
        }
        foreach(var kind in new[]{Camp.Minor,Camp.Buff,Camp.Boss})
        for(int r=0;r<4;r++)
        {
            var g=New("Zeus",11);
            var p=g.Player;var rival=g.Units[1];var friend=g.Units[4];
            var v=g.Units.First(t=>t.Kind==kind && t.Home.region==r);
            foreach(var a in g.Units)
            {
                a.recovery=99999;
                if(a!=v&&a!=p&&a!=friend&&a!=rival)a.hp=0;
                for(int i=0;i<4;i++)a.explored[i]=true;
            }
            p.position=v.position+new GroundPoint(-3,0);p.recovery=0;
            rival.position=v.position+new GroundPoint(4,0);
            friend.position=v.position+new GroundPoint(0,4);
            v.hp=20;v.Brain.target=0;
            g.Sample(p);g.Sample(v);
            g.Cast(p,0,v.position);
            Advance(g,1);
            int xp=kind==Camp.Minor?20:kind==Camp.Buff?30:120;
            string id=kind+" "+r;
            Check(!v.Alive && v.lastHit==0 && p.clears==1 && p.defeats==0 && p.Xp.Experience==xp && friend.Xp.Experience==0 && rival.Xp.Experience==0,
                id+" · XP only for killer");
            if(kind==Camp.Boss)
            {
                Check(p.Blessed(r) && friend.Blessed(r) && !rival.Blessed(r) &&
                    Near(p.Damage,r==0?1.1f:1) && Near(p.Healing,r==1?1.1f:1) &&
                    Near(p.Resistance,r==3?.9f:1) && Near(p.MaxHp,r==2?1045:950),
                    id+" · strength, healing, vitality or resistance and sharing");
                Check(p.blessing[r]>90 && p.blessing[r]<91,id+" · 90 s from impact");
            }
            if(kind==Camp.Buff)
            {
                Check(Near(p.CooldownScale,.85f)&&p.buffEnd>60 && p.buffEnd<61,id+" · cooldown reduction");
                var remaining=p.buffEnd-g.Clock.Now;
                g.Skip();
                Check(p.buffEnd-g.Clock.Now==remaining && !v.Alive && p.Xp.Experience==30,id+" · preserved across skip");
                Advance(g,60);
                Check(!v.Alive && Near(p.CooldownScale,1),id+" · buff expires before camp returns");
                while(g.Clock.Now+g.Clock.Step+.00001<v.respawnAt && !g.Finished)g.Tick(default);
                Check(!v.Alive && Math.Abs(v.respawnAt-g.Clock.Now-1.0/30)<.0001,id+" · still absent before 90 s");
                g.Tick(default);
                Check(v.Alive && Near(v.hp,v.MaxHp),id+" · respawn exactly at 90 s");
                v.hp=10;v.Brain.target=0;
                g.Cast(p,0,v.position);Advance(g,.93f);
                Check(!v.Alive && p.Xp.Experience==30 && Near(p.CooldownScale,.85f),id+" · refresh without repeat XP");
            }
            else
            {
                Advance(g,91);
                Check(!v.Alive && !p.Blessed(r) && !friend.Blessed(r) && p.Xp.Experience==xp,id+" · never respawns, blessing expires");
            }
        }
        {
            var g=New("Zeus",11);var p=g.Player;var rival=g.Units[1];
            var v=g.Units.Single(a=>a.Kind==Camp.Boss&&a.Home.region==2);
            foreach(var a in g.Units)
            {
                if(a!=p && a!=rival && a!=v)a.hp=0;
                a.Brain.think=99999;
                a.explored[2]=true;
            }
            p.position=v.position+new GroundPoint(7,0);rival.position=v.position-new GroundPoint(1.6f,0);
            v.Brain.target=0;v.hp=21;v.recovery=999;
            g.Sample(p);g.Sample(rival);g.Sample(v);
            g.Cast(p,0,v.position);
            g.Cast(rival,0,v.position);
            Advance(g,1.1f);
            Check(!v.Alive && v.lastHit==rival.Id && p.Xp.Experience==0 && rival.Xp.Experience==120 &&
                rival.Blessed(2) && !p.Blessed(2),"Contested Amaru · nearer late projectile arrives first");
        }
        string file=ArtPipeline.ProofFolder+"Combat";
        File.WriteAllLines(ArtPipeline.Output(file+".csv"),rows);
        File.WriteAllLines(ArtPipeline.Output(file+".txt"),checks);
        string result=$"{rows.Count-1} actions, {checks.Count} checks, {failures} failures";
        ArtPipeline.Record("Practice · Combat",result,file+".txt");
        return result+" "+string.Join(" / ",errors.Take(12));
    }
}
