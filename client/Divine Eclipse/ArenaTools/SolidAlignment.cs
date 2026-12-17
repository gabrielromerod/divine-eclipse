// Compare each movement collider with its own rendered mesh in Edit Mode.
// Project actual triangles clipped to the local standing band. This is a sample
// of the visible shell around a solid, including elevated supports and slopes.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using UnityEngine;
using UnityEngine.AI;
using System.Globalization;
using Object=UnityEngine.Object;
using static UnityEngine.Mathf;

public static class SolidAlignment
{
    static string Id(Collider c)=>c.name=="Column"?c.transform.parent.name+".Column":c.name;
    static float Cross(Vector3 p,Vector3 q)=>p.x*q.z-p.z*q.x;

    static int Clip(Vector3[] from,int n,Vector3[] to,float y,int sign)
    {
        int count=0;
        for(int i=0;i<n;i++)
        {
            var a=from[i];var b=from[(i+1)%n];
            bool keep=(a.y-y)*sign>=0;
            if(keep)to[count++]=a;
            if(keep != ((b.y-y)*sign>=0))
                to[count++]=Vector3.LerpUnclamped(a,b,(y-a.y)/(b.y-a.y));
        }
        return count;
    }
    static float Gap(Vector3 sample,Vector3[] vertices,int[] triangles,float low,float high)
    {
        var a=new Vector3[8];var b=new Vector3[8];
        float best=10000;
        for(int i=0;i<triangles.Length;i+=3)
        {
            for(int j=0;j<3;j++)a[j]=vertices[triangles[i+j]];
            int len=Clip(a,3,b,low,1);
            len=Clip(b,len,a,high,-1);
            if(len==0)continue;
            bool pos=false,neg=false;
            for(int j=0;j<len;j++)
            {
                var p=a[j]-sample;var q=a[(j+1)%len]-sample;
                p.y=q.y=0;
                float cross=Cross(p,q);
                pos|=cross>1e-7f;neg|=cross< -1e-7f;
                var d=q-p;float t=Clamp01(-Vector3.Dot(p,d)/Max(1e-10f,d.sqrMagnitude));
                best=Min(best,(p+d*t).sqrMagnitude);
            }
            if(pos!=neg && Mathf.Abs(Cross(a[1]-a[0],a[2]-a[0]))>1e-7f)return 0;
        }
        return Sqrt(best);
    }
    static IEnumerable<Vector3> Perimeter(Collider c)
    {
        if(c is BoxCollider box)
        {
            int n=Max(6,CeilToInt(Max(box.size.x,box.size.z)/.4f));
            for(int i=0;i<n;i++)
            {
                float t=(i+.5f)/n-.5f;
                var a=box.center+Vector3.right*(t*box.size.x);
                var b=box.center+Vector3.forward*(t*box.size.z);
                foreach(int side in new[]{-1,1})
                {
                    yield return box.transform.TransformPoint(a+Vector3.forward*(box.size.z*.5f*side));
                    yield return box.transform.TransformPoint(b+Vector3.right*(box.size.x*.5f*side));
                }
            }
        }
        else
        {
            var center=c.bounds.center;
            for(int k=0;k<24;k++)
            {
                var v=Quaternion.Euler(0,15*k,0)*Vector3.forward;
                yield return c.ClosestPoint(center+v*20);
            }
        }
    }
    // The perimeter diagnostic includes buried convex-hull points. Also approach
    // the solids from open ground in motor-sized steps, then check where the
    // live capsule actually stops. Keep every skip reason in the inventory.
    public static string Contact()
    {
        if(Application.isPlaying)throw new Exception("Use the saved arena in Edit Mode");
        Physics.SyncTransforms();
        var world=Object.FindAnyObjectByType<ArenaWorld>();
        var props=world.GetComponentsInChildren<Collider>().Where(c=>c.enabled && !c.isTrigger && c.gameObject.layer==0)
            .OrderBy(Id).ThenBy(c=>c.bounds.center.x).ThenBy(c=>c.bounds.center.z).ThenBy(c=>c.bounds.center.y).ToArray();
        var rows=new List<string>{"solid,x,y,z,total,offNavOrNoFloor,initialOverlap,otherHit,noContact,contacts,maxGapM,hitX,hitY,hitZ"};
        int tested=0,solids=0;
        float worst=0;
        foreach(var c in props)
        {
            var mf=c.GetComponentInParent<MeshFilter>();
            if(!mf)mf=c.GetComponentInChildren<MeshFilter>();
            if(!mf || !mf.sharedMesh || !mf.GetComponent<MeshRenderer>().enabled)
                throw new Exception("No visible mesh for "+Id(c));
            var mesh=mf.sharedMesh;
            var vertices=mesh.vertices.Select(mf.transform.TransformPoint).ToArray();
            var tris=mesh.triangles;
            var center=c.bounds.center;
            int total=0,noFloor=0,overlap=0,neighbor=0,clear=0,hits=0;
            float gap=-1;
            Vector3 point=default;
            foreach(var p in Perimeter(c))
            {
                total++;
                var dir=center-p;
                dir.y=0;
                dir.Normalize();
                var start=p-dir*1.12f;
                if(dir.sqrMagnitude<.99f || !ArenaFooting.At(ArenaFooting.Flat(start),out var foot)
                    || !NavMesh.SamplePosition(foot,out var nav,.25f,NavMesh.AllAreas)
                    || ArenaFooting.Flat(nav.position-foot).Length>.09f){noFloor++;continue;}
                if(Physics.CheckCapsule(foot+Vector3.up*(ArenaFooting.Radius+.04f),
                    foot+Vector3.up*(ArenaFooting.Height-ArenaFooting.Radius),ArenaFooting.Radius,
                    ArenaFooting.SolidMask,QueryTriggerInteraction.Ignore)){overlap++;continue;}
                const float step=.10f;
                bool stopped=false;
                for(int i=0;i<16;i++)
                {
                    if(!ArenaFooting.At(ArenaFooting.Flat(foot+dir*step),out var next) || Abs(next.y-foot.y)>.62f)break;
                    if(!ArenaFooting.Sweep(foot,dir,step+.015f,out var hit)){foot=next;continue;}
                    stopped=true;
                    if(hit.collider!=c){neighbor++;break;}
                    float distance=Gap(hit.point,vertices,tris,foot.y+.04f,foot.y+ArenaFooting.Height);
                    hits++;
                    if(distance>gap){gap=distance;point=hit.point;}
                    break;
                }
                if(!stopped)clear++;
            }
            if(noFloor+overlap+neighbor+clear+hits!=total)throw new Exception(Id(c)+" count");
            if(hits>0){tested+=hits;solids++;worst=Max(worst,gap);}
            var info=FormattableString.Invariant($"{Id(c)},{center.x:F3},{center.y:F3},{center.z:F3},{total},{noFloor},{overlap},{neighbor},{clear},{hits},");
            rows.Add(info+(hits>0?FormattableString.Invariant($"{gap:F5},{point.x:F3},{point.y:F3},{point.z:F3}"):",,,"));
        }
        var file=ArtPipeline.Polished+"GroundedSweeps.csv";
        File.WriteAllLines(ArtPipeline.Output(file),rows);
        var result=FormattableString.Invariant($"{tested} grounded contacts on {solids} of {props.Length} solids, largest plan gap {worst:F5} m");
        ArtPipeline.Record("Presentation · Grounded sweeps",result,file);
        return result;
    }

    public static string Run()
    {
        if(Application.isPlaying)throw new Exception("Use the saved arena in Edit Mode");
        Physics.SyncTransforms();
        var world=Object.FindAnyObjectByType<ArenaWorld>();
        var props=world.GetComponentsInChildren<Collider>().Where(c=>c.enabled && !c.isTrigger && c.gameObject.layer==0)
            .OrderBy(Id).ThenBy(c=>c.bounds.center.x).ThenBy(c=>c.bounds.center.z).ThenBy(c=>c.bounds.center.y).ToArray();
        var rows=new List<string>{"solid,x,y,z,shape,renderer,samples,maxShellDistanceM,atX,atZ,groundY,clearanceM,insideBase,maxExposedDistanceM"};
        int marks=0,over=0,count=0,behind=0;
        foreach(var c in props)
        {
            var mf=c.GetComponentInParent<MeshFilter>();
            if(!mf)mf=c.GetComponentInChildren<MeshFilter>();
            if(!mf || !mf.sharedMesh || !mf.GetComponent<MeshRenderer>().enabled)
                throw new Exception("No visible mesh for "+Id(c)+" "+c.bounds.center);
            var mesh=mf.sharedMesh;
            var vertices=mesh.vertices.Select(mf.transform.TransformPoint).ToArray();
            var tris=mesh.triangles;
            var center=c.bounds.center;
            Vector3 worst=center;
            float maxGap=-1,low=0,minAbove=100;
            int n=0,occluded=0;
            float exposed=-1;
            var sameProp=c.GetComponents<Collider>().Where(x=>x!=c && x.enabled && !x.isTrigger).ToArray();
            foreach(var p in Perimeter(c))
            {
                // Raycast to the ground, never to a roof or collider under test.
                if(!ArenaFooting.At(ArenaFooting.Flat(p),out var ground))continue;
                float above=c.bounds.min.y-ground.y;
                minAbove=Min(above,minAbove);
                if(above>=ArenaFooting.Height || c.bounds.max.y<ground.y+.04f)continue;
                var gap=Gap(p,vertices,tris,ground.y+.04f,ground.y+ArenaFooting.Height);
                // An upper tier projecting onto its own impenetrable base cannot
                // block a different route. Keep the raw measurement in the CSV.
                var waist=ground+Vector3.up*.9f;
                if(sameProp.Any(x=>(x.ClosestPoint(waist)-waist).sqrMagnitude<.000001f)
                    && !NavMesh.SamplePosition(ground,out _,ArenaFooting.Radius,NavMesh.AllAreas))
                    occluded++;
                else exposed=Max(exposed,gap);
                if(gap>maxGap){maxGap=gap;worst=p;low=ground.y;}
                n++;
            }
            if(n==0)over++;
            if(exposed>.20f)marks++;
            count+=n;
            behind+=occluded;
            string measure=n>0?maxGap.ToString("F4",CultureInfo.InvariantCulture):"";
            string outside=exposed>=0?exposed.ToString("F4",CultureInfo.InvariantCulture):"";
            rows.Add(FormattableString.Invariant($"{Id(c)},{center.x:F3},{center.y:F3},{center.z:F3},{c.GetType().Name},{mf.name},{n},{measure},{worst.x:F3},{worst.z:F3},{low:F3},{minAbove:F3},{occluded},{outside}"));
        }
        var file=ArtPipeline.ProofFolder+"SolidAlignment.csv";
        File.WriteAllLines(ArtPipeline.Output(file),rows);
        var result=$"{props.Length} visible meshes, {count} samples, {over} outside standing band, {behind} inside supports, {marks} exposed over 20 cm";
        ArtPipeline.Record("Practice · Collider alignment",result,file);
        return result;
    }
}
