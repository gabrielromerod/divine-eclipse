using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Art;
using DivineEclipse.Arena;
using UnityEngine;
using UnityEngine.AI;

public static class RouteTrace
{
    public static string Run()=>Trace("Zeus","Inti",27.38f,-45.14f,"art/.scratch/Trace.csv");
    public static string Trace(string player,string name,float x,float z,string output)
    {
        var arena=UnityEngine.Object.FindAnyObjectByType<ArenaWorld>();
        var cfg=ArtPipeline.Load<PracticeSettings>(ArtPipeline.PracticeConfig);
        var game=new PracticeSession(arena.Map,new UnitySurface(),cfg.climate,cfg.progression,cfg.combat,player,11,arena.Passes());
        var spot=new GroundPoint(x,z);
        var u=game.Units.First(f=>f.Name==name);
        var m=u.Brain;
        var rows=new List<string>{"second,x,z,intent,tx,tz,corner,nextX,nextZ,navDistance,navNormalX,navNormalZ,collider,clearance,aloneX,aloneZ,neighbor,distance"};
        while(!game.Finished)
        {
            game.Tick(default);
            if(u.position.Distance(spot)>2.4f||game.Clock.Ticks%3!=0 || !u.Alive)continue;
            var next=m.corner<m.route.Count?m.route[m.corner]:m.routeGoal;
            var d=(next-u.position).Unit;
            var move=u.position+d*(u.Speed*game.Clock.Step);
            var predicted=game.Surface.Move(u.position,move-u.position);
            ArenaFooting.At(u.position,out var floor);
            NavMesh.Raycast(floor,ArenaFooting.World(next,floor.y),out var edge,NavMesh.AllAreas);
            ArenaFooting.Sweep(floor,ArenaFooting.World(d),1.2f,out var block);
            var nearest=game.Units.Where(f=>f!=u&&f.Alive).OrderBy(v=>u.position.Distance(v.position)).First();
            rows.Add($"{game.Clock.Now:F2},{u.position.x:F3},{u.position.z:F3},{m.intent},{m.routeGoal.x:F2},{m.routeGoal.z:F2},{m.corner},{next.x:F2},{next.z:F2},{edge.distance:F3},{edge.normal.x:F2},{edge.normal.z:F2},{block.collider?.name},{block.distance:F2},{predicted.x:F3},{predicted.z:F3},{nearest.Name},{u.position.Distance(nearest.position):F2}");
        }
        File.WriteAllLines(ArtPipeline.Output(output),rows);
        return rows.Count+" samples";
    }
}
