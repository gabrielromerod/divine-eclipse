using Divine.Combat;
using DivineEclipse.Arena;
namespace Divine.Tests;

public class PlaytestSweep
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WalkMap(bool closed)
    {
        var data=ArenaData.Load();
        var surface=new ServerSurface(data.Grid){Closed=closed};
        int cells=0,contacts=0;
        var failures=new List<string>();
        var axes=new GroundPoint[]{new(1,0),new(-1,0),new(0,1),new(0,-1)};
        float stride=data.Tuning.classes.Min(c=>c.speed)/MatchCombat.StepsPerSecond;
        for(int x=-320;x<=320;x++)
        for(int z=-320;z<=320;z++)
        {
            var start=new GroundPoint(x*.25f,z*.25f);
            if(!surface.Walkable(start))continue;
            cells++;
            foreach(var dir in axes)
            {
                var side=new GroundPoint(-dir.z,dir.x);
                bool open=surface.Walkable(start+dir*.25f);
                if(!open&&!surface.Walkable(start+side*.25f)&&!surface.Walkable(start-side*.25f))continue;
                if(!open)contacts++;
                var p=start;
                for(int tick=0;tick<=MatchCombat.StepsPerSecond && p.Distance(start)<.13f;tick++)
                    p=surface.Move(p,dir*stride);
                if(!surface.Walkable(p)||p.Distance(start)<.13f)failures.Add($"{start.x},{start.z} -> {dir.x},{dir.z}");
            }
        }
        var path=Environment.GetEnvironmentVariable("SWEEP_OUT");
        if(path!=null)File.WriteAllLines(path+closed+".txt",new[]{$"{cells} cells {contacts} contacts {failures.Count} stuck"}.Concat(failures));
        Assert.True(cells>300000 && failures.Count==0,string.Join(";",failures.Take(5)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FollowAllObjectiveRoutes(bool closed)
    {
        var data=ArenaData.Load();
        var surface=new ServerSurface(data.Grid){Closed=closed};
        var errors=new List<string>();
        var route=new List<GroundPoint>();
        float speed=data.Tuning.classes.Min(c=>c.speed)/MatchCombat.StepsPerSecond;
        int count=0;
        foreach(var spawn in data.Map.sites.Where(p=>p.kind=="Spawn" && p.id.EndsWith("_0")))
        foreach(var goal in data.Map.sites.Where(p=>p.kind is "Altar" or "Sanctuary" or "Boss" or "Buff" or "Minor"
            or "Relic" or "Guardian" or "LostRelic" or "Gold10G" or "Landmark" or "Village" or "StartingCache"))
        {
            var pos=spawn.point;
            Assert.True(surface.Path(pos,goal.point,route),spawn.id+" "+goal.id);
            count++;
            foreach(var target in route)
            {
                float best=pos.Distance(target);
                int idle=0;
                while(pos.Distance(target)>.005f)
                {
                    var delta=target-pos;
                    pos=surface.Move(pos,delta.Length<=speed?delta:delta.Unit*speed);
                    if(pos.Distance(target)<best-.001f){idle=0;best=pos.Distance(target);}
                    else if(++idle>MatchCombat.StepsPerSecond)break;
                }
                if(idle>MatchCombat.StepsPerSecond)
                {
                    errors.Add($"{spawn.id} to {goal.id} stalled at {pos.x:F3},{pos.z:F3}");
                    break;
                }
            }
        }
        var path=Environment.GetEnvironmentVariable("SWEEP_OUT");
        if(path!=null)File.WriteAllLines(path+"routes"+closed+".txt",new[]{$"{count} routes {errors.Count} stalls"}.Concat(errors));
        Assert.Empty(errors);
    }
}
