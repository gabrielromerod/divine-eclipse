using System;
using System.Linq;
using System.Collections.Generic;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        // Derive support polygons once from the imported, retargeted skin.
        // The player never reads an FBX or bakes a skinned mesh for contact.
        static void FitSupport(GameObject instance,string id,bool hero)
        {
            var source=instance.GetComponentInChildren<SkinnedMeshRenderer>();
            var a=instance.GetComponent<Animator>();
            var fit=instance.GetComponent<PoseFooting>()??instance.AddComponent<PoseFooting>();
            var indices=source.sharedMesh.boneWeights;
            var bones=source.bones;
            var basis=instance.transform;
            var bake=new Mesh();
            var wasCulled=a.cullingMode;
            var events=a.fireEvents;
            var transforms=instance.GetComponentsInChildren<Transform>(true);
            var rest=transforms.Select(t=>(t.localPosition,t.localRotation,t.localScale)).ToArray();
            try
            {
                a.fireEvents=false;
                a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                a.Rebind();
                string State(string clip)=>"Base Layer."+(hero?"DE_"+id+"_Anim_":"")+clip;
                void Sample(string state,float t)
                {
                    a.Play(State(state),0,t);
                    a.Update(0);
                }
                Sample("Idle",0);
                source.BakeMesh(bake);
                var points=bake.vertices.Select(v=>source.transform.TransformPoint(v)).ToArray();
                var low=new Dictionary<string,List<Vector3>>();
                for(int i=0;i<indices.Length;i++)
                {
                    var b=bones[indices[i].boneIndex0];
                    if(!low.TryGetValue(b.name,out var list))low[b.name]=list=new List<Vector3>();
                    list.Add(points[i]);
                }
                Transform Joint(string k)=>transforms.Single(t=>t.name==k);
                PoseFooting.Support Place(string k,string side=null,bool arm=false)
                {
                    var bone=Joint(k);
                    var samples=low[k];
                    float from=samples.Min(v=>v.y);
                    var rim=new List<Vector3>();
                    foreach(var q in samples.Where(v=>v.y<from+(arm?.043f:hero?.065f:.325f)).OrderBy(v=>v.y))
                    {
                        var local=bone.InverseTransformPoint(q);
                        if(!rim.Any(w=>(local-w).sqrMagnitude<.000001f))rim.Add(local);
                    }
                    var patch=new PoseFooting.Support{bone=bone,perimeter=rim.ToArray()};
                    var bottom=samples.Where(v=>v.y<from+.032f).Distinct().ToArray();
                    var ctr=bottom.Aggregate(Vector3.zero,(a,b)=>a+b)/bottom.Length;
                    patch.outline=Enumerable.Range(0,12).Select(j=>
                    {
                        float angle=j*Mathf.PI/6;
                        var axis=new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle));
                        var point=bottom.OrderByDescending(q=>Vector3.Dot(q-ctr,axis)).First();
                        return bone.InverseTransformPoint(point);
                    }).Distinct().ToArray();
                    if(side!=null)
                    {
                        string limb=arm?"Arm":"Leg";
                        patch.upper=Joint(side+"Upper"+limb);
                        patch.lower=Joint(side+"Lower"+limb);
                        patch.end=Joint(side+(arm?"Hand":"Foot"));
                    }
                    return patch;
                }
                fit.rootJoint=Joint(hero?"Hips":"Root");
                if(hero)
                {
                    fit.spine=Joint("Spine");
                    fit.pads=new[]{Place("LeftFoot","Left"),Place("RightFoot","Right")};
                    var poles=new List<PoseFooting.Support>();
                    foreach(var k in new[]{"Sign","LeftSign"})
                        if(low.TryGetValue(k,out var pts)&&pts.Min(p=>p.y)-basis.position.y<.018f)
                            poles.Add(Place(k,k=="Sign"?"Right":"Left",true));
                    fit.staffs=poles.ToArray();
                    var left=fit.pads[0].bone;
                    var right=fit.pads[1].bone;
                    var inv=Quaternion.Inverse(basis.rotation);
                    var clip=a.runtimeAnimatorController.animationClips.Single(x=>x.name.EndsWith("_Run"));
                    fit.metresPerCycle=Entry(id).velocity*clip.length;
                    int n=Mathf.RoundToInt(clip.frameRate*clip.length);
                    fit.cycle=new PoseFooting.Stride[n+1];
                    for(int j=0;j<n;j++)
                    {
                        Sample("Run",j/(float)n);
                        fit.cycle[j]=new PoseFooting.Stride
                        {
                            hips=basis.InverseTransformPoint(fit.rootJoint.position),
                            left=basis.InverseTransformPoint(left.position),
                            right=basis.InverseTransformPoint(right.position),
                            leftRotation=inv*left.rotation,rightRotation=inv*right.rotation
                        };
                    }
                    fit.cycle[n]=fit.cycle[0];
                }
                else
                {
                    fit.pads=low.Keys.Where(k=>id=="Amaru"?k=="Root":k.StartsWith("Foot"))
                        .OrderBy(k=>k).Select(k=>Place(k)).ToArray();
                    fit.staffs=Array.Empty<PoseFooting.Support>();
                    fit.cycle=Array.Empty<PoseFooting.Stride>();
                }
                Require(fit.pads.Length>0 && fit.pads.All(p=>p.perimeter.Length>0),id+" support patches");
                Require(id!="Anubis"||fit.staffs.Length==1,"staff tip");
            }
            finally
            {
                Object.DestroyImmediate(bake);
                a.cullingMode=wasCulled;
                a.fireEvents=events;
                for(int j=0;j<rest.Length;j++)
                {
                    var t=transforms[j];
                    t.SetLocalPositionAndRotation(rest[j].localPosition,rest[j].localRotation);
                    t.localScale=rest[j].localScale;
                }
            }
        }

        public static string SupportProfiles()
        {
            BatchReady();
            var rows=new List<string>{"actor,supports,probeCount,staffTips,samples,metresPerCycle"};
            void Configure(string path,string id,bool hero)
            {
                var obj=Object.Instantiate(Load<GameObject>(path));
                try
                {
                    obj.name=System.IO.Path.GetFileNameWithoutExtension(path);
                    FitSupport(obj,id,hero);
                    var profile=obj.GetComponent<PoseFooting>();
                    rows.Add($"{id},{profile.pads.Length},{profile.pads.Sum(p=>p.perimeter.Length)},{profile.staffs.Length},{profile.cycle.Length},{profile.metresPerCycle:0.000}");
                    Require(PrefabUtility.SaveAsPrefabAsset(obj,path),path);
                    Record(id+" · Support profile","Fitted",path);
                }
                finally{Object.DestroyImmediate(obj);}
            }
            foreach(var a in Roster())Configure(Prefab(a.god),a.god,true);
            foreach(var b in Wildlife())Configure(b.PrefabFile,b.id,false);
            System.IO.File.WriteAllLines(Output("art/evidence/Presentation/Supports.csv"),rows);
            AssetDatabase.SaveAssets();
            return (rows.Count-1)+" support profiles";
        }

        static PoseFooting.SurfaceTiles ContactTiles(DivineEclipse.Arena.ArenaWorld world)
        {
            const int n=160;
            var lo=Enumerable.Repeat(float.MaxValue,n*n).ToArray();
            var hi=Enumerable.Repeat(float.MinValue,n*n).ToArray();
            foreach(var mc in world.GetComponentsInChildren<MeshCollider>())
            {
                if(((1<<mc.gameObject.layer)&PoseFooting.Mask)==0)continue;
                var mesh=mc.sharedMesh;
                var pts=mesh.vertices.Select(v=>mc.transform.TransformPoint(v)).ToArray();
                var t=mesh.triangles;
                int Cell(float x)=>Mathf.Clamp(Mathf.FloorToInt(x)+n/2,0,n-1);
                for(int i=0;i<t.Length;i+=3)
                {
                    var p=pts[t[i]];var q=pts[t[i+1]];var r=pts[t[i+2]];
                    var a=Vector3.Min(p,Vector3.Min(q,r));
                    var b=Vector3.Max(p,Vector3.Max(q,r));
                    for(int z=Cell(a.z-.001f);z<=Cell(b.z+.001f);z++)
                    for(int x=Cell(a.x-.001f);x<=Cell(b.x+.001f);x++)
                    {
                        int k=z*n+x;
                        lo[k]=Mathf.Min(lo[k],a.y);hi[k]=Mathf.Max(hi[k],b.y);
                    }
                }
            }
            var tiles=new PoseFooting.SurfaceTiles{width=n,codes=new byte[n*n]};
            var levels=new List<float>();
            for(int i=0;i<lo.Length;i++)
            {
                if(hi[i]<lo[i])continue;
                if(hi[i]-lo[i]<.000001f && levels.Count<127)
                {
                    int j=levels.IndexOf(hi[i]);
                    if(j==-1){j=levels.Count;levels.Add(hi[i]);}
                    tiles.codes[i]=(byte)(j+1);
                }
                else if(hi[i]<12.69f)
                    tiles.codes[i]=(byte)(PoseFooting.SurfaceTiles.FirstCeiling+Mathf.CeilToInt(Mathf.Max(0,hi[i]+.0001f)*10));
            }
            tiles.heights=levels.ToArray();
            return tiles;
        }
        static void AddRelief(GameObject model)
        {
            if(!model.name.EndsWith("Ford") && !model.name.EndsWith("_AndenesStair")
                    && !model.name.EndsWith("_FarmTerrace"))return;
            var node=Group("Visible walk surface",model.transform);
            node.gameObject.layer=PoseFooting.ReliefLayer;
            node.gameObject.AddComponent<Unity.AI.Navigation.NavMeshModifier>().ignoreFromBuild=true;
            node.gameObject.AddComponent<MeshCollider>().sharedMesh=model.GetComponent<MeshFilter>().sharedMesh;
        }
    }
}
