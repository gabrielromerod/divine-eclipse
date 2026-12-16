using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using UnityEngine;

// Walk every complete path with the actual player capsule and the AI's corner follower,
// excluding other actors. A valid NavMesh route alone does not prove the motor can follow it.
public static class WalkRoutes
{
    public static string Run()=>Sweep("WalkOpen",false);
    public static string Closed()=>Sweep("WalkClosed",true);
    public static string Restored()=>Sweep("WalkRestored",false);
    // At the four-tile join, cardinal directions hit the vertex exactly. Across
    // the plaza and on the terrace bevel, try all three documented run speeds.
    public static string Corners()
    {
        var rows=new List<string>{"startX,startZ,endX,endZ,speed,steps,remaining,result"};
        var cfg=ArtPipeline.Load<PracticeSettings>(ArtPipeline.PracticeConfig);
        var surface=new UnitySurface();
        int failures=0;
        foreach(float speed in cfg.combat.classes.Select(s=>s.speed).Distinct())
        {
            void Check(GroundPoint from,GroundPoint dest)
            {
                float step=speed/cfg.climate.ticksPerSecond;
                var p=from;
                int frames=0;
                for(;frames<120;frames++)
                {
                    float distance=p.Distance(dest);
                    if(distance<.02f)break;
                    p=surface.Move(p,(dest-p).Unit*Math.Min(distance,step));
                }
                float remaining=p.Distance(dest);
                if(remaining>=.02f)failures++;
                rows.Add($"{from.x:F5},{from.z:F5},{dest.x:F5},{dest.z:F5},{speed:F1},{frames},{remaining:F5},{(remaining<.02f?"pass":"FAIL")}");
            }
            foreach(var d in new[]{new GroundPoint(1,0),new GroundPoint(0,1),
                new GroundPoint(1,1).Unit,new GroundPoint(-1,1).Unit})
            {
                Check(d*-4,d*4);
                Check(d*4,d*-4);
            }
            Check(new GroundPoint(27.376f,-45.136f),new GroundPoint(22,-44));
            Check(new GroundPoint(27.282f,-45.046f),new GroundPoint(22,-44));
        }
        File.WriteAllLines(ArtPipeline.Output(ArtPipeline.ProofFolder+"CornerWalks.csv"),rows);
        return $"{rows.Count-1} crossings, {failures} failures";
    }
    public static string Sweep(string label,bool closed)
    {
        var cfg=ArtPipeline.Load<PracticeSettings>(ArtPipeline.PracticeConfig);
        var surface=new UnitySurface();
        var map=UnityEngine.Object.FindAnyObjectByType<ArenaWorld>().Map;
        var mind=new Mind();
        var data=new List<string>{"start,end,lastX,lastZ,distanceToGoal,steps,result"};
        int failed=0,total=0;
        foreach(var origin in map.sites.Where(s=>s.kind=="Spawn"))
        foreach(var goal in map.sites)
        {
            if(goal==origin || closed && goal.kind=="Pass")continue;
            var p=origin.point;
            int tick=0,stuck=0;
            float stride=cfg.combat.Stats(Role.Mage).speed/cfg.climate.ticksPerSecond;
            int period=2*(int)Math.Ceiling(cfg.climate.ticksPerSecond*cfg.combat.thinkSeconds);
            while(tick<1800 && p.Distance(goal.point)>cfg.combat.arrival)
            {
                if(tick%period==0)
                {
                    mind.Clear();mind.corner=0;
                    if(!surface.Path(p,goal.point,mind.route))break;
                }
                var next=mind.Next(p,goal.point,stride);
                var after=surface.Move(p,(next-p).Unit*stride);
                stuck=after.Distance(p)<.0002f?stuck+1:0;
                p=after;tick++;
                if(stuck>period)break;
            }
            float remaining=p.Distance(goal.point);
            bool ok=remaining<=cfg.combat.arrival;
            if(!ok)failed++;
            total+=tick;
            data.Add($"{origin.id},{goal.id},{p.x:F4},{p.z:F4},{remaining:F4},{tick},{(ok?"pass":"FAIL")}");
        }
        var path=ArtPipeline.ProofFolder+label;
        File.WriteAllLines(ArtPipeline.Output(path+".csv"),data);
        var summary=$"{data.Count-1} walks, {total} steps, {failed} failures";
        File.WriteAllText(ArtPipeline.Output(path+".txt"),summary+"\n");
        return summary;
    }
}
