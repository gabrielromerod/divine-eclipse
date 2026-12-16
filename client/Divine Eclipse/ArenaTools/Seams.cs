using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using UnityEngine;

// Sample imported terrain triangles on both sides of each join, then cross open lanes
// in both directions with the actual movement adapter. Include the central square.
public static class Seams
{
    public static string Run()
    {
        Physics.SyncTransforms();
        var w=UnityEngine.Object.FindAnyObjectByType<ArenaWorld>();
        var regions=new[]{"Greek","Japanese","Inca","Egyptian","Eclipse"};
        var floors=regions.Select(id=>w.GetComponentsInChildren<MeshCollider>().Single(c=>c.name=="DE_"+id+"_Landscape")).ToArray();
        var lines=new List<string>{"first,second,x,z,firstY,secondY,absDifference,crossing"};
        int failed=0,total=0,walked=0;float largest=0;
        float Surface(int i,Vector3 p)
        {
            var ray=new Ray(p+Vector3.up*14,Vector3.down);
            if(!floors[i].Raycast(ray,out var hit,20))throw new InvalidOperationException($"No {regions[i]} floor at {p}");
            return hit.point.y;
        }
        bool Walk(Vector3 point,Vector3 direction)
        {
            var step=ArenaFooting.Flat(direction)*.1f;
            if(!ArenaFooting.At(ArenaFooting.Flat(point),out var p))return false;
            for(int i=0;i<14;i++)
            {
                var next=ArenaFooting.Move(p,step);
                if(Mathf.Abs(next.y-p.y)>.092f)return false;
                p=next;
            }
            return ArenaFooting.Flat(p-point-direction*1.4f).Length<.09f;
        }
        void Inspect(int a,int b,Vector3 p,Vector3 d,bool canWalk)
        {
            total++;
            // Bias each probe 5 mm off the shared edge to avoid the half-open triangle rule.
            float y=Surface(a,p-d*.005f),z=Surface(b,p+d*.005f);
            float gap=Mathf.Abs(y-z);
            largest=Mathf.Max(largest,gap);
            bool ok=gap<.007f;
            string state="perimeter";
            if(canWalk)
            {
                var from=p-d*.7f;
                from.y=Mathf.Max(y,z)+.92f;
                if(Physics.CheckCapsule(from,from+d*1.4f,.68f,1,QueryTriggerInteraction.Ignore))state="solid nearby";
                else
                {
                    bool crossed=Walk(p-d*.7f,d) && Walk(p+d*.7f,-d);
                    if(crossed)walked++;
                    ok&=crossed;
                    state=crossed?"pass":"blocked";
                }
            }
            if(!ok)failed++;
            lines.Add($"{regions[a]},{regions[b]},{p.x:F3},{p.z:F3},{y:F5},{z:F5},{gap:F5},{state}");
        }
        for(int i=0;i<4;i++)
        {
            var q=Quaternion.Euler(0,i*90,0);
            for(int z=18;z<=80;z++)
            {
                float k=Mathf.Clamp((float)z,18.02f,79.98f);
                Inspect(i,(i+1)%4,q*new Vector3(k,0,k),q*new Vector3(1,0,-1).normalized,z>18&&z<78);
            }
            for(int x=-17;x<=17;x++)Inspect(4,i,q*new Vector3(x,0,18),q*Vector3.forward,true);
        }
        var file=ArtPipeline.ProofFolder+"Seams.csv";
        File.WriteAllLines(ArtPipeline.Output(file),lines);
        string result=$"{total} joins, max {largest:F5} m separation 10 mm apart, {walked} two-way crossings, {failed} failures";
        ArtPipeline.Record("Practice · Floor joins",result,file);
        return result;
    }
}
