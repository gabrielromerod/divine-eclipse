using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Art;
using DivineEclipse.Arena;
using UnityEngine;
using UnityEngine.AI;
using Object=UnityEngine.Object;

// Run in Play Mode after the NavMesh has had a frame to rebuild its carved tiles.
public static class Passages
{
    static GroundPoint At(Vector3 p) => ArenaFooting.Flat(p);
    static bool Floor(GroundPoint p,out Vector3 q)=>ArenaFooting.At(p,out q);
    static string Id(Collider c)=>c.name=="Column"?c.transform.parent.name+".Column":c.name;
    static bool Probe(Collider c,List<string> rows)
    {
        var center=c.bounds.center;
        bool onFloor=Floor(At(center),out var ground);
        // Also test elevated sections of a compound prop, e.g. the upper face of a pylon.
        var at=onFloor ? ground : center;
        float y=Mathf.Clamp(at.y+.9f,c.bounds.min.y+.01f,c.bounds.max.y-.01f);
        center.y=y;
        int count=0;
        foreach(var d in new[]{Vector3.right,Vector3.forward,Vector3.left,Vector3.back})
        {
            float reach=c.bounds.extents.magnitude+1f;
            var from=center-d*reach;
            var hits=Physics.CapsuleCastAll(from-Vector3.up*.44f,from+Vector3.up*.54f,
                ArenaFooting.Radius,d,reach*2,ArenaFooting.SolidMask,QueryTriggerInteraction.Ignore);
            if(hits.Any(h=>h.collider==c && h.distance<=reach+.01f)) count++;
        }
        rows.Add($"{Id(c)},{center.x:F3},{y:F3},{center.z:F3},{c.GetType().Name},{count},{(count==4?"pass":"fail")}");
        return count==4;
    }
    static bool Walk(GroundPoint a,GroundPoint b,out string reason)
    {
        if(!Floor(a,out var step)){reason="no floor";return false;}
        if(!NavMesh.SamplePosition(step,out var start,.52f,NavMesh.AllAreas)||
            At(start.position).Distance(a)>.12f)
        {reason="off mesh";return false;}
        int ticks=(int)Math.Ceiling(a.Distance(b)/.11f);
        for(int j=1;j<=ticks;j++)
        {
            step=ArenaFooting.Move(step,(b-a)*(1f/ticks));
            if(At(step).Distance(a+(b-a)*((float)j/ticks))>.18f)
            {reason=$"diverged at {step.x:F2} {step.z:F2}";return false;}
        }
        reason="pass";
        return true;
    }
    // A genuine opening has a continuous capsule-wide corridor on both sides. Exclude adjacent
    // parts of one solid and the seams in the perimeter. Report narrow pairs separately.
    static bool Free(GroundPoint a,GroundPoint b)
    {
        for(int j=0;j<=12;j++)
        {
            if(!Floor(a+(b-a)*(j/12f),out var p))return false;
            if(Physics.CheckCapsule(p+Vector3.up*.5f,p+Vector3.up*1.54f,.483f,1,QueryTriggerInteraction.Ignore))return false;
        }
        return true;
    }
    // Compound walls follow elevation in short pieces. Count every opening except when a
    // third piece of the same object fills the entire interval at capsule height.
    static bool Continuous(Collider a,Collider b,Vector3 pa,Vector3 pb)
    {
        if(a.transform!=b.transform)return false;
        var sections=a.GetComponents<Collider>();
        for(int j=1;j<16;j++)
        {
            var p=Vector3.Lerp(pa,pb,j/16f);
            if(!sections.Any(c=>c!=a && c!=b && c.enabled && !c.isTrigger &&
                (c.ClosestPoint(p)-p).sqrMagnitude<.000001f))return false;
        }
        return true;
    }

    static bool IsPair(Collider a,Collider b)
    {
        if(a.name.EndsWith("_Wall") || b.name.EndsWith("_Wall"))return false;
        // The plinth and upper shaft of a column share a footprint. Other
        // columns on the same building can still form a genuine opening.
        return a.transform!=b.transform || At(a.bounds.center-b.bounds.center).Length>1.75f;
    }
    public static string Run()=>Review("Traversal");
    public static string Before()=>Review("DressingAudit");
    public static string ProbeBake()=>Review("LandingProbe");
    public static string Review(string label)
    {
        if(!Application.isPlaying && label!="LandingProbe")throw new Exception("Enter Play Mode");
        Physics.SyncTransforms();
        var world=Object.FindAnyObjectByType<ArenaWorld>();
        var props=world.GetComponentsInChildren<Collider>().Where(c=>c.enabled && !c.isTrigger && c.gameObject.layer==0)
            .OrderBy(Id).ThenBy(c=>c.bounds.center.x).ThenBy(c=>c.bounds.center.z).ThenBy(c=>c.bounds.center.y).ToArray();
        var solids=new List<string>{"solid,x,y,z,shape,blockedApproachesOf4,result"};
        var gaps=new List<string>{"left,right,midX,midZ,widthM,fromX,fromZ,toX,toZ,result"};
        var narrow=new List<string>{"left,right,midX,midZ,widthM"};
        var faults=new List<string>();
        foreach(var c in props)if(!Probe(c,solids))faults.Add(solids.Last());
        for(int i=0;i<props.Length;i++)
        for(int j=i+1;j<props.Length;j++)
        {
            var a=props[i];var b=props[j];
            if((a.bounds.center-b.bounds.center).sqrMagnitude>144 || !IsPair(a,b))continue;
            var pa=a.bounds.center;var pb=b.bounds.center;
            if(!Floor(At(pa),out var ga)||!Floor(At(pb),out var gb))continue;
            float level=(ga.y+gb.y)*.5f+.68f;
            if(Math.Max(a.bounds.min.y,b.bounds.min.y)>level+1||Math.Min(a.bounds.max.y,b.bounds.max.y)<level-1)continue;
            pa.y=level;pb.y=level;
            for(int k=0;k<6;k++)
            {
                pa=a.ClosestPoint(pb);pa.y=level;
                pb=b.ClosestPoint(pa);pb.y=level;
            }
            GroundPoint mid=At((pa+pb)/2);
            float w=At(pa).Distance(At(pb));
            if(w>5.1f || w<.16f)continue;
            var delta=At(pa-pb).Unit;
            var across=new GroundPoint(-delta.z,delta.x);
            var p=mid-across*1.34f;var q=mid+across*1.34f;
            string pair=$"{Id(a)},{Id(b)},{mid.x:F2},{mid.z:F2},{w:F3}";
            if(w<1.499f){if(!Continuous(a,b,pa,pb))narrow.Add(pair);continue;}
            if(!Free(p,q))continue;
            if(!Walk(p,q,out var state) || !Walk(q,p,out state))faults.Add(pair+" "+state);
            gaps.Add($"{pair},{p.x:F2},{p.z:F2},{q.x:F2},{q.z:F2},{state}");
        }
        var kit=ArtPipeline.Countryside("Japanese");
        foreach(var gap in kit.gaps)
        {
            var a=new GroundPoint(gap.x1,gap.z1);var b=new GroundPoint(gap.x2,gap.z2);
            var left=kit.spots[gap.left];var right=kit.spots[gap.right];
            var l=props.Single(c=>c.name==left.id && At(c.transform.position).Distance(new GroundPoint(left.x,left.z))<.05f);
            var r=props.Single(c=>c.name==right.id && At(c.transform.position).Distance(new GroundPoint(right.x,right.z))<.05f);
            float width=Vector3.Distance(l.ClosestPoint(r.bounds.center),r.ClosestPoint(l.bounds.center));
            if(!Walk(a,b,out var state)||!Walk(b,a,out state)||width<1.5f)faults.Add(gap.name+" "+state);
            gaps.Add($"{gap.name},both directions,{(a.x+b.x)/2},{(a.z+b.z)/2},{width:F3},{a.x},{a.z},{b.x},{b.z},{state}");
        }
        var file=ArtPipeline.ProofFolder+label;
        string result=$"{props.Length} solids, {(gaps.Count-1)} passages, {narrow.Count-1} narrow pairs for inspection, {faults.Count} failures";
        File.WriteAllLines(ArtPipeline.Output(file+"Solids.csv"),solids);
        File.WriteAllLines(ArtPipeline.Output(file+"Gaps.csv"),gaps);
        File.WriteAllLines(ArtPipeline.Output(file+"Narrow.csv"),narrow);
        File.WriteAllLines(ArtPipeline.Output(file+".txt"),new[]{result}.Concat(faults));
        ArtPipeline.Record("Practice · "+label,result,file+".txt");
        return result+" "+string.Join(" / ",faults.Take(4));
    }
}
