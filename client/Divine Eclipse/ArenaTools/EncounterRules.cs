using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using UnityEngine;
using UnityEngine.AI;
using Object=UnityEngine.Object;

// Direct the actual rules on the saved surface. No game settings or saved scene objects are changed.
public sealed class EncounterRules
{
    readonly List<string> rows=new List<string>();
    readonly List<string> failures=new List<string>();
    ArenaWorld world;
    PracticeSettings settings;

    public static string Run()
    {
        var cases=new EncounterRules{world=Object.FindAnyObjectByType<ArenaWorld>(),settings=ArtPipeline.PracticeAsset()};
        foreach(var site in cases.world.Map.sites)
        {
            if(site.kind=="Cover")cases.Cover(site);
            if(site.kind=="Boss" || site.kind=="Minor" || site.kind=="Buff")cases.Encounter(site);
        }
        foreach(int count in new[]{3,11})cases.Transition(count);
        cases.Barriers();
        File.WriteAllLines(ArtPipeline.Output(ArtPipeline.ProofFolder+"Encounters.txt"),cases.rows);
        return $"{cases.rows.Count} checks, {cases.failures.Count} failures. "+string.Join(" | ",cases.failures.Take(5));
    }
    PracticeSession New(string id,int n=3)
    {
        var g=new PracticeSession(world.Map,new UnitySurface(),settings.climate,settings.progression,
            settings.combat,id,n,world.Passes());
        foreach(var u in g.Units)
        {
            for(int i=0;i<4;i++)u.explored[i]=true;
            if(u.Id>1)u.hp=0;
        }
        return g;
    }
    void Check(bool ok,string label)
    {
        if(!ok)failures.Add(label);
        rows.Add((ok?"pass":"FAIL")+" | "+label);
    }
    static void Steps(PracticeSession g,int count)
    {
        for(int i=0;i<count;i++)g.Tick(default);
    }
    static void Put(PracticeSession g,Fighter unit,GroundPoint p)
    {
        unit.position=p;g.Sample(unit,false);
    }
    static bool ClearFloor(PracticeSession g,GroundPoint p)
    {
        if(!ArenaFooting.At(p,out var floor))return false;
        return NavMesh.SamplePosition(floor,out var h,.27f,NavMesh.AllAreas) &&
            ArenaFooting.Flat(h.position).Distance(p)<.09f &&
            !Physics.CheckCapsule(floor+Vector3.up*.5f,floor+Vector3.up*1.5f,ArenaFooting.Radius,
                ArenaFooting.SolidMask,QueryTriggerInteraction.Ignore);
    }
    static GroundPoint FindApproach(PracticeSession g,Site site,float range)
    {
        for(int i=0;i<40;i++)
        {
            float a=i*Mathf.PI/20;
            var p=site.point+new GroundPoint(Mathf.Cos(a),Mathf.Sin(a))*range;
            if(ClearFloor(g,p) && g.Surface.Clear(site.point,p) &&
               g.Terrain.Sample(p,g.Surface.Height(p),g.Clock).cover==0)return p;
        }
        throw new Exception("No clear approach "+site.id);
    }
    void Cover(Site site)
    {
        var g=New("Zeus");
        var p=g.Player;var e=g.Units[1];
        var at=site.point;
        var observer=FindApproach(g,site,site.radius+2.5f);
        var axis=(observer-at).Unit;
        var open=at+axis*(site.radius+.25f);
        var inside=at+axis*(site.radius-1);
        Put(g,e,observer);Put(g,p,open);
        e.rootEnd=e.recovery=100;
        g.Tick(default);
        bool acquired=e.Brain.target==p.Id;
        Put(g,p,inside);
        g.Tick(default);
        bool lost=e.Brain.target==-1 && e.Brain.intent==Intent.Search &&
            e.Brain.lastSeen.Distance(open)<.02f && e.Brain.destination.Distance(open)<.02f;
        Put(g,p,at);Steps(g,8);
        bool secret=e.Brain.target==-1 && e.Brain.lastSeen.Distance(open)<.02f &&
            e.Brain.destination.Distance(open)<.02f && !g.Sees(e,p) && g.Sees(p,e);
        Check(acquired && lost && secret,site.id+" AI acquires, breaks lock and keeps only last sighting");
        double began=g.Clock.Now;
        bool fired=g.Cast(p,1,e.position);
        Steps(g,59);
        bool before=g.Sees(e,p);
        Steps(g,1);
        bool hidden=!g.Sees(e,p);
        Check(fired && before && hidden && Math.Abs(g.Clock.Now-began-2)<.00001,
            $"{site.id} revealed through tick 59, hidden at 60 (reveal end {p.revealed-began:F4} s)");
        Put(g,e,at+axis*.7f);
        Check(g.Sees(e,p) && g.Sees(p,e),site.id+" mutual visibility inside patch");

        g=New("Zeus");p=g.Player;e=g.Units[1];
        e.rootEnd=e.recovery=999;
        Put(g,p,observer);Put(g,e,open);
        bool start=g.Cast(p,0,e.position);
        Put(g,e,at);Steps(g,40);
        Check(start && !g.Sees(p,e) && e.hp==e.MaxHp && g.Assisted(p,8)==null,
            site.id+" lock lost before assisted basic release");
        Put(g,e,open);
        g.Cast(p,1,at);
        Steps(g,17);
        bool launched=g.Impacts.Any(impact=>impact.kind==ImpactType.Flight);
        Put(g,e,at);Steps(g,23);
        Check(launched && !g.Sees(p,e) && e.MaxHp-e.hp==120,
            site.id+" fixed projectile still connects after entry");
        g=New("Zeus");p=g.Player;e=g.Units[1];
        e.rootEnd=e.recovery=999;
        Put(g,p,observer);Put(g,e,open);
        g.Cast(p,1,at);Steps(g,17);
        Put(g,e,at+new GroundPoint(-axis.z,axis.x)*1.2f);Steps(g,24);
        Check(!g.Sees(p,e) && e.hp==e.MaxHp,site.id+" no homing after lateral movement in cover");
        g=New("Inti");p=g.Player;e=g.Units[1];e.rootEnd=e.recovery=999;
        Put(g,p,observer);Put(g,e,at);
        g.Cast(p,1,at);Steps(g,35);
        Check(!g.Sees(p,e) && e.MaxHp-e.hp==130,site.id+" ground effect hits in cover");
    }
    Fighter Activate(PracticeSession g,Site site)
    {
        var v=g.Units.Single(t=>t.Home==site);
        g.Units[1].hp=0;v.hp=v.MaxHp;
        return v;
    }
    void Encounter(Site site)
    {
        var g=New("Ra");
        var p=g.Player;var mob=Activate(g,site);
        var spec=mob.Creature;
        var point=FindApproach(g,site,1.65f);
        Put(g,p,point);
        p.hp=2;
        double warned=-1,hit=-1;
        GroundPoint mark=default;
        g.OnNotice+=n=>{
            if(n.kind==Signal.Warning && n.subject==mob.Id && warned<0){warned=g.Clock.Now;mark=n.point;}
            if(n.kind==Signal.Damage && n.subject==0 && n.other==mob.Id && hit<0)hit=g.Clock.Now;
        };
        Steps(g,2);
        bool aggro=mob.Brain.target==0;
        Steps(g,60);
        Check(aggro && hit>0 && p.hp==1 && p.Alive && p.Xp.Experience==0,
            site.id+" approach, attack and preparation protection");
        if(mob.Kind==Camp.Boss)
        {
            Check(warned>0 && hit-warned>=spec.warning && hit-warned<spec.warning+g.Clock.Step &&
                mark.Distance(point)<.001f,$"{site.id} locked warning before impact {hit-warned:F4} s");
            g=New("Ra");p=g.Player;mob=Activate(g,site);Put(g,p,point);Steps(g,2);
            var initial=mob.aim;
            Put(g,p,FindApproach(g,site,6.4f));Steps(g,37);
            Check(initial.Distance(mob.aim)<.01f && p.hp==p.MaxHp,site.id+" dodge signaled special");
        }

        g=New("Ra");mob=Activate(g,site);p=g.Player;
        var poke=FindApproach(g,site,spec.aggro+.75f);
        Put(g,p,poke);
        g.Cast(p,1,site.point);Steps(g,37);
        Check(mob.hp<mob.MaxHp && mob.Brain.target==p.Id,site.id+" damage draws aggro beyond approach radius");
        Put(g,p,FindApproach(g,site,spec.leash+1.25f));
        Steps(g,165);
        Check(mob.position.Distance(site.point)<=g.Combat.homeTolerance && mob.hp==mob.MaxHp &&
            mob.Brain.target==-1&&!mob.returning,site.id+" leash, return, full reset");
    }
    void Transition(int rivals)
    {
        var game=New("Inti",rivals);
        var p=game.Player;
        var victim=game.Units[1];
        p.Xp.Grant("test",100);
        victim.rootEnd=victim.recovery=999;
        Put(game,p,new GroundPoint(0,12));
        Put(game,victim,new GroundPoint(1.4f,12));
        victim.hp=3;
        while(game.Clock.Now<298.45)game.Clock.Advance();
        game.Cast(p,2,victim.position);
        while(game.Clock.MatchSeconds<299.95)game.Tick(default);
        Check(victim.hp==1 && p.Xp.Experience==100 && game.Impacts.Any(a=>a.kind==ImpactType.Tick),
            $"{rivals} AI · overlapping damage over time at 4:59 is nonlethal");
        Steps(game,44);
        Check(!victim.Alive && p.defeats==1 && p.Xp.Experience==200,
            $"{rivals} AI · delayed hit after 5:00 awards one elimination");
        game=New("Zeus",rivals);
        p=game.Player;victim=game.Units[1];
        var other=game.Units[2];other.hp=other.MaxHp;
        victim.rootEnd=victim.recovery=other.rootEnd=999;
        Put(game,p,new GroundPoint(-1,12));Put(game,victim,new GroundPoint(2.7f,12));
        Put(game,other,new GroundPoint(2.7f,15.7f));
        victim.hp=1;
        while(game.Clock.Now<299.50)game.Clock.Advance();
        game.Cast(p,0,victim.position);
        other.Brain.think=999;other.recovery=999;
        while(game.Clock.Now<299.95)game.Tick(default);
        Check(victim.Alive && game.Impacts.Count==1 && p.defeats==0,
            $"{rivals} AI · projectile airborne on last preparation tick");
        Steps(game,21);
        Check(!victim.Alive && victim.lastHit==0 && p.Xp.Experience==100,
            $"{rivals} AI · projectile lands after automatic phase transition");

        game=New("Zeus",rivals);
        p=game.Player;victim=game.Units[1];other=game.Units[2];
        other.hp=other.MaxHp;other.rootEnd=999;
        victim.rootEnd=victim.recovery=999;
        Put(game,p,new GroundPoint(-1,12));Put(game,victim,new GroundPoint(2,12));
        Put(game,other,new GroundPoint(2,15));
        victim.hp=1;
        game.Skip();
        // Two ground impacts land on exactly the same tick. Give both contestants H2.
        p.Xp.Grant("skills",100);other.Xp.Grant("skills",100);
        int release1=(int)Math.Round(p.Kit.actions[2].release*game.Climate.ticksPerSecond);
        int release2=(int)Math.Round(other.Kit.actions[2].release*game.Climate.ticksPerSecond);
        var ticks=new List<long>();
        game.OnNotice+=e=>{if(e.kind==Signal.Release)ticks.Add(game.Clock.Ticks);};
        bool first=false,second=false;
        for(int t=0;t<45;t++)
        {
            if(t==Math.Max(release2-release1,0))first=game.Cast(p,2,victim.position);
            if(t==Math.Max(release1-release2,0))second=game.Cast(other,2,victim.position);
            other.Brain.think=other.recovery=999;
            game.Tick(default);
        }
        Check(first&&second&&ticks.Count==2 && ticks[0]==ticks[1] && !victim.Alive && p.defeats+other.defeats==1 &&
            p.Xp.Experience+other.Xp.Experience==300,$"{rivals} AI · two area impacts at tick {ticks.FirstOrDefault()}, one elimination and 100 XP");
        if(rivals==11)
        {
            game=New("Inti",rivals);
            p=game.Player;victim=game.Units[4];victim.hp=victim.MaxHp;
            game.Units[1].hp=0;victim.recovery=victim.rootEnd=999;
            Put(game,p,new GroundPoint(0,12));Put(game,victim,new GroundPoint(1.6f,12));
            game.Cast(p,1,victim.position);Steps(game,32);
            Check(game.Ally(p,victim)&&victim.hp==victim.MaxHp&&game.Assisted(p,12)==null,
                "Former allies immune to area and assisted attacks until combat");
            game.Skip();game.Cast(p,0,victim.position);Steps(game,32);
            Check(!game.Ally(p,victim)&&victim.hp<victim.MaxHp,"Pantheon alliance ends at 5:00");
        }
    }
    void Barriers()
    {
        var g=New("Ares");
        g.Units[1].hp=0;
        int probes=0,bad=0;
        foreach(var box in world.GetComponentsInChildren<BoxCollider>())
        {
            if(box.gameObject.layer!=0 || box.isTrigger || box.bounds.size.y<1.35f || box.bounds.size.x>2.5f)continue;
            var p=g.Player;
            var center=ArenaFooting.Flat(box.bounds.center);
            var start=center+new GroundPoint(-3,0);
            if(!ClearFloor(g,start)||!ClearFloor(g,center+new GroundPoint(3,0)) ||
                g.Surface.Clear(start,center+new GroundPoint(3,0)))continue;
            g=New("Ares");g.Units[1].hp=0;p=g.Player;
            Put(g,p,start);
            bool cast=g.Cast(p,1,center+new GroundPoint(3,0));
            Steps(g,26);
            if(!cast || p.position.x>=center.x || !ClearFloor(g,p.position))bad++;
            if(++probes==48)break;
        }
        Check(probes>=8 && bad==0,$"Dash against real obstacles · {probes} probes, {bad} penetrations");
    }
}
