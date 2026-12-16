using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using UnityEngine;

public static class Rivals
{
    public static string Run()=>Exercise(11,180,"Roam");
    public static string Four()=>Exercise(3,180,"Roam");
    public static string Exercise(int rivals,int seconds,string label)
    {
        var cfg=ArtPipeline.Load<PracticeSettings>(ArtPipeline.PracticeConfig);
        var map=UnityEngine.Object.FindAnyObjectByType<ArenaWorld>().Map;
        var game=new PracticeSession(map,new UnitySurface(),cfg.climate,cfg.progression,cfg.combat,"Zeus",rivals);
        var rows=new List<string>{"second,id,champion,x,z,hp,level,xp,clears,regions,meters,intent,target"};
        var targets=new HashSet<int>();
        int fights=0,human=0,bosses=0,major=0;
        var touched=new Dictionary<int,HashSet<int>>();
        game.OnNotice+=n=>{
            if(n.kind==Signal.Damage && n.other>=0 && game.Units[n.other].Hero)
            {
                if(game.Units[n.subject].Hero){fights++;if(n.subject==0)human++;}
                else if(game.Units[n.subject].Kind==Camp.Boss)
                {
                    if(!touched.ContainsKey(n.subject))touched[n.subject]=new HashSet<int>();
                    touched[n.subject].Add(n.other);major++;
                }
            }
            if(n.kind==Signal.Defeat && game.Units[n.subject].Kind==Camp.Boss)bosses++;
        };
        var watch=System.Diagnostics.Stopwatch.StartNew();
        for(int t=1;t<=seconds;t++)
        {
            for(int j=0;j<cfg.climate.ticksPerSecond;j++)game.Tick(default);
            if(t%5==0)foreach(var u in game.Units.Take(game.Population))
                rows.Add($"{t},{u.Id},{u.Name},{u.position.x:F2},{u.position.z:F2},{u.hp:F1},{u.Xp.Level},{u.Xp.Experience},{u.clears},{u.explored.Count(a=>a)},{u.distance:F2},{u.Brain.intent},{u.Brain.target}");
        }
        var ai=game.Units.Skip(1).Take(rivals).ToArray();
        string file=ArtPipeline.ProofFolder+label+rivals+".csv";
        File.WriteAllLines(ArtPipeline.Output(file),rows);
        string result=$"{ai.Count(u=>u.distance>20)} of {rivals} roamed, {ai.Sum(u=>u.clears)} clears, {major} boss hits, {bosses} boss kills, {touched.Count(p=>p.Value.Count>1)} contested, {fights} PvP hits including {human} on player. {watch.Elapsed.TotalSeconds:F2} s CPU";
        ArtPipeline.Record("Practice · "+label+rivals,result,file);
        return result;
    }
}
