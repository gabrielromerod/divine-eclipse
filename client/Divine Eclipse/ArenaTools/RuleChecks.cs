using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Art;
using DivineEclipse.Arena;
using UnityEngine;

public static class RuleChecks
{
    public static string Run()
    {
        var map=UnityEngine.Object.FindAnyObjectByType<ArenaWorld>().Map;
        var cfg=UnityEditor.AssetDatabase.LoadAssetAtPath<PracticeSettings>("Assets/Art/Environment/Arena/DE_Practice.asset");
        var c=cfg?cfg.climate:new Climate();
        var xp=cfg?cfg.progression:new ProgressionRules();
        var clock=new PracticeClock(c);
        var terrain=new TerrainRules(map,c);
        var log=new List<string>();
        int failures=0;
        void Check(bool ok,string label){log.Add((ok?"pass":"FAIL")+" | "+label);if(!ok)failures++;}
        bool Near(float a,float b)=>Math.Abs(a-b)<.0001f;
        Footing At(GroundPoint p)
        {
            if(!ArenaFooting.At(p,out var hit))throw new Exception("no floor");
            return terrain.Sample(p,hit.y,clock);
        }
        void Until(double t){while(!clock.Finished && clock.Now<t)clock.Advance();}
        var sand=At(new GroundPoint(-72,54));
        var way=At(map.sites.First(s=>s.kind=="Village"&&s.region==3).point);
        Check(!sand.trail && Near(sand.speed,.8f) && Near(5.5f*sand.speed,4.4f),"Off-trail sand at (−72, 54) · "+sand.speed+" ×");
        Check(way.trail && Near(way.speed,1),"Road speed · "+way.speed+" ×");
        var region=map.sites.First(s=>s.kind=="Lightning"&&!map.OnTrail(s.point));
        var storm=At(region.point);
        Check(storm.charged && Near(terrain.Fraction(region.point,storm,clock)*c.ticksPerSecond,.02f),"Off-trail storm · 2% max health each second");
        storm.trail=true;
        Check(terrain.Fraction(region.point,storm,clock)==0,"Trail cancels continuous storm");
        var high=At(new GroundPoint(9,-54));var low=At(new GroundPoint(9,-25));
        Check(high.high&&!low.high&&high.sight>low.sight&&Near(low.speed,high.speed),"Terrace vision · "+high.sight+" vs "+low.sight+" m");
        int count=0;
        foreach(var s in map.sites.Where(t=>t.kind=="Cover"))
        {
            var patch=At(s.point);
            Check(patch.cover>0 && !TerrainRules.Visible(low,patch,1,0,0) && !TerrainRules.Visible(high,patch,1,0,0) &&
                TerrainRules.Visible(patch,low,1,0,0)&&TerrainRules.Visible(patch,patch,1,0,0) &&
                TerrainRules.Visible(low,patch,1,c.coverReveal,1.9999) && !TerrainRules.Visible(low,patch,1,c.coverReveal,2),
                s.id+" · entry, shared cover, exit, attack reveal at 1.9999 and 2 s");
            count++;
        }
        Check(count==10,"Six Japanese and four Egyptian patches");
        Check(TerrainRules.HealthAfter(2,12,true,false)==1&&TerrainRules.HealthAfter(1,999,true,false)==1&&
              TerrainRules.HealthAfter(1,15,false,false)==0&&TerrainRules.HealthAfter(2,12,true,true)==0,"Nonlethal floor only for preparing champions");
        var pro=new Progression(xp);
        Check(pro.Unlocked(0)&&pro.Unlocked(1)&&!pro.Unlocked(2)&&!pro.Unlocked(3),"Initial actions");
        foreach(int x in new[]{99,100,249,250,449,450,699,700})
        {
            Check(pro.Grant("test:"+x,x-pro.Experience)&&!pro.Grant("test:"+x,20)&&pro.Experience==x&&
                Near(pro.Scale,x>=700?1.2f:x>=250?1.1f:1)&&pro.Unlocked(2)==(x>=100)&&pro.Unlocked(3)==(x>=450),
                x+" XP · unlocks, additive stats and duplicate protection");
        }
        Until(84.99);
        Check(clock.Event(2)==Weather.Warning&&Near(c.warning,5),"Warning starts at 85 s");
        Until(90);
        Check(clock.Strike && Near(terrain.Fraction(region.point,storm,clock),.08f),"8% strike independent of standing damage");
        Check(At(new GroundPoint(56,0)).sight==c.fogVision&&At(new GroundPoint(-56,0)).sight==c.sandstormVision,"Weather visibility reduction");
        Until(97);
        clock.Skip();
        Check(clock.Now==97 && clock.MatchSeconds==300 && clock.Event(2)==Weather.Active && !clock.Strike,"Phase jump at 97 s keeps the active collapse");
        Until(105);
        Check(clock.Event(2)==Weather.Quiet&&clock.Event(1)==Weather.Active,"Collapse ends after 15 s");
        Until(110);
        Check(clock.Event(1)==Weather.Quiet&&clock.Event(3)==Weather.Quiet,"Fog and sandstorm end after 20 s");
        clock=new PracticeClock(c);
        Until(299.95);
        Check(!clock.Combat && Near(clock.EclipseRate,0),"No ring damage in preparation");
        float[] radii={113,73,53,33,16,4},rates={.01f,.015f,.02f,.03f,.04f,.06f};
        for(int i=0;i<6;i++)
        {
            Until(300+i*120);
            Check(clock.Combat&&clock.Tier==i&&Near(clock.Radius,radii[i])&&Near(clock.EclipseRate,rates[i]),
                "Minute "+clock.MatchSeconds/60+" · "+clock.Radius+" m · "+clock.EclipseRate*100+"% per second");
            if(i==5)break;
            Until(360+i*120);
            Check(Near(clock.Radius,(radii[i]+radii[i+1])*.5f)&&Near(clock.EclipseRate,(rates[i]+rates[i+1])*.5f),
                "Minute "+clock.MatchSeconds/60+" · linear interpolation");
        }
        Check(clock.Finished,"Finish at 900 s");
        string file=ArtPipeline.ProofFolder+"Rules.txt";
        File.WriteAllLines(ArtPipeline.Output(file),log);
        string report=$"{log.Count} cases, {failures} failures";
        ArtPipeline.Record("Practice · Terrain and clock",report,file);
        return report+" "+string.Join(" ",log.Where(l=>l.StartsWith("FAIL")));
    }
}
