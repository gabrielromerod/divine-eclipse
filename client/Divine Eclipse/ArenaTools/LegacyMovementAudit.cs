// Run on the original 120 m Arena_MVP scene using Pipeline script run before replacing it.
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using DivineEclipse.Art;
using static UnityEngine.Mathf;

public static class LegacyMovementAudit
{
    static string V(Vector3 p) => FormattableString.Invariant($"{p.x:F3},{p.y:F3},{p.z:F3}");
    static Vector3 Flat(Vector3 p)=>new Vector3(p.x,0,p.z);
    static bool Walk(Vector3 p,float tolerance=.13f) =>
        NavMesh.SamplePosition(p,out var h,1.85f,-1) && (Flat(h.position-p)).magnitude<tolerance && Abs(h.position.y-p.y)<.45f;
    static IEnumerable<Vector3> Clip(IEnumerable<Vector3> polygon,float level,int dir)
    {
        var list=polygon.ToList();
        for(int i=0;i<list.Count;i++){
            Vector3 a=list[i],b=list[(i+1)%list.Count];
            var ca=(a.y-level)*dir>=0;
            if(ca)yield return a;
            if(ca!=((b.y-level)*dir>=0))yield return Vector3.Lerp(a,b,(level-a.y)/(b.y-a.y));
        }
    }
    static float Cross(Vector3 a,Vector3 b) => a.x*b.z-a.z*b.x;
    static void Shapes(Transform t,List<string> rows)
    {
        var mf=t.GetComponentInChildren<MeshFilter>(true);
        var mesh=mf.sharedMesh;
        var vs=mesh.vertices.Select(v=>t.InverseTransformPoint(mf.transform.TransformPoint(v))).ToArray();
        var inds=mesh.triangles;
        // Compare visible low surfaces to the actual collision boxes. The low projection intentionally
        // includes overhangs and foliage, so these are conservative mismatch candidates.
        var cells=new HashSet<Vector2Int>();
        const float step=.10f;
        for(int j=0;j<inds.Length;j+=3){
            var a=Clip(Clip(new []{vs[inds[j]],vs[inds[j+1]],vs[inds[j+2]]},.40f,1),1.78f,-1).ToArray();
            if(a.Length==0)continue;
            for(int k=0;k<a.Length;k++){
                var u=a[k];var v=a[(k+1)%a.Length];int n=CeilToInt(Vector3.Distance(u,v)/.045f)+1;
                for(int i=0;i<=n;i++){
                    var p=Vector3.Lerp(u,v,i/(float)n);cells.Add(new Vector2Int(RoundToInt(p.x/step),RoundToInt(p.z/step)));
                }
            }
            for(int k=1;k+1<a.Length;k++){
                var p=a[0];var v=a[k]-p;var w=a[k+1]-p;float det=Cross(v,w);
                if(Abs(det)<.00001f)continue;
                for(int x=FloorToInt(Min(p.x,a[k].x,a[k+1].x)/step);x<=CeilToInt(Max(p.x,a[k].x,a[k+1].x)/step);x++)
                for(int z=FloorToInt(Min(p.z,a[k].z,a[k+1].z)/step);z<=CeilToInt(Max(p.z,a[k].z,a[k+1].z)/step);z++){
                    var q=new Vector3(x*step,0,z*step)-p;float b=Cross(q,w)/det,c=Cross(v,q)/det;
                    if(b>=0 && c>=0 && b+c<=1)cells.Add(new Vector2Int(x,z));
                }
            }
        }
        // Fill the interior of closed upright meshes, retaining real openings between columns.
        var rim=cells.ToArray();var outside=new HashSet<Vector2Int>();var queue=new Queue<Vector2Int>();
        int l=-75,r=75;var origin=new Vector2Int(l,l);queue.Enqueue(origin);outside.Add(origin);
        var dirs=new[]{Vector2Int.left,Vector2Int.right,Vector2Int.up,Vector2Int.down};
        while(queue.Count>0){
            var u=queue.Dequeue();
            foreach(var d in dirs){
                var p=u+d;if(p.x<l||p.x>r||p.y<l||p.y>r||cells.Contains(p)||!outside.Add(p))continue;
                queue.Enqueue(p);
            }
        }
        var boxes=t.GetComponentsInChildren<BoxCollider>(true).Where(b=>!b.isTrigger && b.center.y-b.size.y/2<1.78f).ToArray();
        float scale=t.lossyScale.x;
        Vector3 Pt(Vector2Int p)=>new Vector3(p.x*step,1,p.y*step);
        float gap=0,extra=0;Vector3 gpos=t.position,epos=t.position;int penetrable=0;
        foreach(var p in rim){
            var v=Pt(p);
            float dist=boxes.Length==0?99:boxes.Min(b=>{
                var h=b.size/2;var q=v-b.center;
                return new Vector2(Max(0,Abs(q.x)-h.x),Max(0,Abs(q.z)-h.z)).magnitude*scale;
            });
            if(dist>gap){gap=dist;gpos=t.TransformPoint(v);}
            if(dist>.4f && Walk(Flat(t.TransformPoint(v))))penetrable++;
        }
        foreach(var b in boxes){
            for(float x=-b.size.x/2;x<=b.size.x/2+.001f;x+=step)
            for(float z=-b.size.z/2;z<=b.size.z/2+.001f;z+=step){
                Vector3 v=b.center+new Vector3(x,0,z);
                var p=new Vector2Int(RoundToInt(v.x/step),RoundToInt(v.z/step));
                if(!outside.Contains(p))continue;
                float dist=rim.Length==0?99:Sqrt(rim.Min(c=>(p-c).sqrMagnitude))*step*scale;
                if(dist>extra){extra=dist;epos=t.TransformPoint(v);}
            }
        }
        rows.Add($"{t.name},{V(t.position)},{boxes.Length},{gap:F3},{V(gpos)},{penetrable},{extra:F3},{V(epos)}");
    }
    public static string Run()
    {
        var s=SceneManager.GetActiveScene();
        if(s.path!=ArtPipeline.ArenaPath || Application.isPlaying || s.isDirty)throw new Exception("Use original saved arena in edit mode");
        var all=s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true))
            .Where(t=>t.gameObject.activeInHierarchy&&t.name.StartsWith("DE_")&&PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject)).ToArray();
        if(all.Count(t=>t.name.EndsWith("_Way"))!=80)Debug.Log("Way count "+all.Count(t=>t.name.EndsWith("_Way")));
        var rows=new List<string>{"module,pivotX,pivotY,pivotZ,lowBoxes,exposedMaxM,exposedX,exposedY,exposedZ,navOverlapSamples,excessMaxM,excessX,excessY,excessZ"};
        var ways=new List<string>{"module,pivotX,pivotY,pivotZ,probeX,probeY,probeZ,result"};
        var paths=all.Where(t=>t.name.EndsWith("_Way")).ToArray();
        foreach(var t in all){
            string type=t.name.Split('_').Last();
            if(t.GetComponentInChildren<BoxCollider>() && type!="Ramp" && type!="Terrace")Shapes(t,rows);
            if(type=="Ramp" || type=="Terrace"){
                foreach(int sign in new[]{-1,1}){
                    float z=type=="Ramp"?4.45f:5.25f;
                    var pt=t.TransformPoint(0,type=="Terrace" || sign>0?1.5f:0,z*sign);
                    bool ok=Walk(pt,.22f);
                    var mid=t.TransformPoint(0,type=="Ramp"?.75f:1.5f,0);
                    ok=ok && !NavMesh.Raycast(mid,pt,out var _,NavMesh.AllAreas);
                    ways.Add($"{t.name},{V(t.position)},{V(pt)},{(ok?"through":"obstructed approach")}");
                }
            }
            if(type!="Way")continue;
            foreach(int sign in new[]{-1,1}){
                Vector3 p=t.TransformPoint(0,.11f,sign*5);
                bool join=paths.Any(o=>{
                    var a=o.InverseTransformPoint(p);
                    return t!=o && Abs(a.x)<3.05f && Abs(a.z)<5.1f;
                });
                bool target=all.Any(o=>o!=t && (o.name.EndsWith("_Gate")||o.name.EndsWith("_Sanctuary")||o.name.EndsWith("_Altar")||o.name.EndsWith("_Seat")) && Flat(p-o.position).magnitude<(o.name.EndsWith("_Sanctuary")?5.7f:3.6f));
                string result=!Walk(p,.22f)?"blocked":join?"connected":target?"structure":"unconnected centerline";
                ways.Add($"{t.name},{V(t.position)},{V(p)},{result}");
            }
        }
        string Save(string name,List<string> data){
            var fn=ArtPipeline.Output("art/evidence/Practice/"+name+".csv");
            if(File.Exists(fn))throw new IOException("Keep the original survey "+fn);
            File.WriteAllLines(fn,data);return name+" "+(data.Count-1);
        }
        return Save("LegacySolids",rows)+" / "+Save("LegacyRoutes",ways);
    }
}
