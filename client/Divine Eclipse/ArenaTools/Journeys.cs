using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Art;
using DivineEclipse.Arena;
using UnityEngine;

// Run at 30 steps per simulated second with an idle player. Scene carving is checked
// separately in Play Mode. This workload exercises the actual ground and baked paths.
public sealed class Journeys
{
    readonly List<string> rows=new List<string>{
        "player,rivals,endSeconds,minimumPrepHP,atFloorBeforeCombat,visitedAllFour,creatureClears,bossKills,contestedBosses,championHits,hitsOnPlayer,eliminations,topXP,slowestAgent,maxIdleSeconds,stoppedAtX,stoppedAtZ,action,pass"};
    readonly List<string> detail=new List<string>{
        "player,rivals,champion,meters,regions,xp,clears,eliminations,alive,casts,stationarySeconds,x,z,intent,goalX,goalZ"};
    int failed;

    public static string Run()=>Test("Journeys");
    public static string Test(string label)
    {
        var test=new Journeys();
        foreach(var hero in new[]{"Zeus","Athena","Supay","Horus"})
            foreach(int count in new[]{3,11})
                test.Measure(hero,count);
        File.WriteAllLines(ArtPipeline.Output(ArtPipeline.ProofFolder+label+".csv"),test.rows);
        File.WriteAllLines(ArtPipeline.Output(ArtPipeline.ProofFolder+label+"Actors.csv"),test.detail);
        return (test.rows.Count-1)+" journeys, "+test.failed+" failures";
    }
    sealed class Track
    {
        public float worst;
        public int casts;
        public double lastAction;
        public GroundPoint restart,site,goal;
        public Intent intent;
    }
    void Measure(string hero,int count)
    {
        var arena=UnityEngine.Object.FindAnyObjectByType<ArenaWorld>();
        var cfg=ArtPipeline.Load<PracticeSettings>(ArtPipeline.PracticeConfig);
        var game=new PracticeSession(arena.Map,new UnitySurface(),cfg.climate,cfg.progression,cfg.combat,hero,count,arena.Passes());
        var champions=game.Units.Take(game.Population).ToArray();
        var rivals=champions.Skip(1).ToArray();
        var marks=champions.Select(u=>new Track{restart=u.position}).ToArray();
        var bosses=new Dictionary<int,HashSet<int>>();
        int pvp=0,onPlayer=0,dead=0,cleared=0,kills=0,atFloor=0;
        float bottom=float.MaxValue;
        bool early=false;
        game.OnNotice+=n=>{
            var unit=game.Units[n.subject];
            if(n.kind==Signal.Start && unit.Hero)
            {
                marks[unit.Id].casts++;
                marks[unit.Id].lastAction=game.Clock.Now;
            }
            if(n.kind==Signal.Damage && n.other>=0 && game.Units[n.other].Hero)
            {
                if(unit.Hero){pvp++;if(n.subject==0)onPlayer++;}
                if(unit.Kind==Camp.Boss)
                {
                    if(!bosses.ContainsKey(unit.Id))bosses.Add(unit.Id,new HashSet<int>());
                    bosses[unit.Id].Add(n.other);
                }
            }
            if(n.kind!=Signal.Defeat)return;
            if(unit.Hero){dead++;early|=!game.Clock.Combat;}
            else {cleared++;if(unit.Kind==Camp.Boss)kills++;}
        };
        while(!game.Finished)
        {
            game.Tick(default);
            if(!game.Clock.Combat)
            {
                foreach(var u in champions)bottom=Math.Min(bottom,u.hp);
                if(game.Clock.Ticks==cfg.climate.preparation*cfg.climate.ticksPerSecond-1)
                    atFloor=champions.Count(u=>u.hp<=1);
            }
            foreach(var u in rivals)
            {
                if(!u.Alive)continue;
                var t=marks[u.Id];
                if(u.position.Distance(t.restart)>1 || u.Busy || game.Clock.Now<u.rootEnd)
                {t.lastAction=game.Clock.Now;t.restart=u.position;}
                float stationary=(float)(game.Clock.Now-t.lastAction);
                if(stationary<=t.worst)continue;
                t.worst=stationary;t.site=u.position;t.goal=u.Brain.routeGoal;t.intent=u.Brain.intent;
            }
        }
        foreach(var u in rivals)
        {
            var t=marks[u.Id];
            detail.Add($"{hero},{count},{u.Name},{u.distance:F2},{u.explored.Count(a=>a)},{u.Xp.Experience},{u.clears},{u.defeats},{u.Alive},{t.casts},{t.worst:F2},{t.site.x:F2},{t.site.z:F2},{t.intent},{t.goal.x:F2},{t.goal.z:F2}");
        }
        var slow=rivals.OrderByDescending(u=>marks[u.Id].worst).First();
        var w=marks[slow.Id];
        bool ok=!early && bottom>=1 && game.Clock.Combat && rivals.All(u=>u.distance>20 && u.Xp.Experience>0 &&
            marks[u.Id].casts>0) && pvp>0 && cleared>0 && w.worst<8;
        if(!ok)failed++;
        rows.Add($"{hero},{count},{game.Clock.Now:F2},{bottom:F2},{atFloor},{rivals.Count(u=>u.explored.All(b=>b))},{cleared},{kills},{bosses.Count(p=>p.Value.Count>1)},{pvp},{onPlayer},{dead},{champions.Max(u=>u.Xp.Experience)},{slow.Name},{w.worst:F2},{w.site.x:F2},{w.site.z:F2},{w.intent},{ok}");
    }
}
