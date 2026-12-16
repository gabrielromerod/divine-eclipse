using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using DivineEclipse.Arena;
using DivineEclipse.Art;

public static class Exits
{
    public static string Run()
    {
        if(!Application.isPlaying)throw new InvalidOperationException("Use Play Mode");
        var w=UnityEngine.Object.FindAnyObjectByType<ArenaWorld>();
        var map=w.Map;
        int dead=0,trapped=0,stairs=0;
        var lines=new List<string>{"type,location,x,z,connections"};
        for(int i=0;i<map.sites.Length;i++)
        {
            var s=map.sites[i];
            int degree=map.roads.Count(r=>r.start==i||r.end==i);
            if(degree==0)continue;
            if(degree<2&&s.kind=="Junction")dead++;
            lines.Add($"trail,{s.id},{s.point.x},{s.point.z},{degree}");
        }
        bool Reach(GroundPoint a,GroundPoint b)
        {
            if(!ArenaFooting.At(a,out var p))return false;
            int steps=Mathf.CeilToInt(a.Distance(b)/.15f);
            for(int k=0;k<steps;k++)
            {
                p=ArenaFooting.Move(p,(b-a)*(1f/steps));
                if(ArenaFooting.Flat(p).Distance(a+(b-a)*((k+1f)/steps))>.21f)return false;
            }
            return true;
        }
        foreach(var s in map.sites.Where(s=>s.kind=="Altar"||s.kind=="Sanctuary"))
        {
            int count=0;
            for(int j=0;j<16;j++)
            {
                var b=s.point+ArenaFooting.Flat(Quaternion.Euler(0,j*22.5f,0)*Vector3.forward)*(s.radius+1);
                if(Reach(s.point,b) && Reach(b,s.point))count++;
            }
            if(count==0)trapped++;
            lines.Add($"platform,{s.id},{s.point.x},{s.point.z},{count}");
        }
        foreach(var t in w.GetComponentsInChildren<Transform>().Where(t=>t.name=="DE_Inca_AndenesStair"))
        {
            var a=ArenaFooting.Flat(t.position-t.forward*.7f);
            var b=ArenaFooting.Flat(t.position+t.forward*6.7f);
            int passes=(Reach(a,b)?1:0)+(Reach(b,a)?1:0);
            if(passes!=2)stairs++;
            lines.Add($"stairs,{t.name},{a.x},{a.z},{passes}");
        }
        string file=ArtPipeline.ProofFolder+"Exits.csv";
        File.WriteAllLines(ArtPipeline.Output(file),lines);
        string result=$"{map.roads.Length} trails, {dead} dead ends, {trapped} exitless platforms, {stairs} broken stairs";
        ArtPipeline.Record("Practice · Exits",result,file);
        return result;
    }
}
