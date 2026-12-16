using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using DivineEclipse.Visuals;
using DivineEclipse.Arena;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        public const string Polished="art/evidence/Presentation/";
        public const string PolishedRenders="art/renders/Presentation/";
        // A second measurement path. The support solver only sees precomputed
        // patches. This observer CPU-skins and checks every low vertex of the
        // named part, including the raised edges of the sole and ferrule.
        internal sealed class PoseSample:IDisposable
        {
            public readonly GameObject obj;
            public readonly Animator actor;
            public readonly SkinnedMeshRenderer skin;
            public readonly PoseFooting fit;
            public readonly string id;
            public readonly Mesh baked=new Mesh();
            public readonly List<Vector3> verts=new List<Vector3>();
            readonly Matrix4x4[] bind;
            readonly Dictionary<string,int[]> indices;
            public readonly Dictionary<string,Transform> bones;

            public PoseSample(string name,string path)
            {
                id=name;
                obj=Object.Instantiate(Load<GameObject>(path));
                actor=obj.GetComponent<Animator>();
                actor.fireEvents=false;
                actor.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                actor.Rebind();
                skin=actor.GetComponentInChildren<SkinnedMeshRenderer>();
                fit=obj.GetComponent<PoseFooting>();
                Require(fit && fit.rootJoint,"fit support "+id);
                fit.tiles=Object.FindAnyObjectByType<PracticeView>()?.floorTiles;
                var ts=skin.bones;
                bones=ts.ToDictionary(t=>t.name);
                var weights=skin.sharedMesh.boneWeights;
                bind=skin.sharedMesh.bindposes;
                indices=Enumerable.Range(0,weights.Length).GroupBy(i=>ts[weights[i].boneIndex0].name).ToDictionary(g=>g.Key,g=>g.ToArray());
                Require(!actor.applyRootMotion && !obj.GetComponentInChildren<UnityEngine.AI.NavMeshAgent>(),id+" motion authority");
            }

            public void Sample(Vector3 p,Quaternion yaw,string clip,float phase,bool snap=true,float dt=1/30f,bool travelling=false)
            {
                fit.Restore();
                obj.transform.SetPositionAndRotation(p,yaw);
                string key=fit.Humanoid?"DE_"+id+"_Anim_"+clip:clip;
                actor.Play("Base Layer."+key,0,phase);
                actor.Update(0);
                Require(actor.GetCurrentAnimatorStateInfo(0).IsName(key),key+" current state");
                fit.Advance(travelling,clip!="Idle" && clip!="Run",clip=="Death",snap,dt);
                fit.Fit();
                Bake();
            }
            public void Bake()
            {
                skin.BakeMesh(baked);baked.GetVertices(verts);
                var space=skin.transform.localToWorldMatrix;
                for(int i=0;i<verts.Count;i++)verts[i]=space.MultiplyPoint3x4(verts[i]);
            }
            public float Gap(string bone,out string surface)
            {
                var selected=indices[bone];
                float low=float.MaxValue,gap=float.MaxValue;
                foreach(int i in selected)low=Mathf.Min(low,verts[i].y);
                surface="";
                foreach(int i in selected)
                {
                    var point=verts[i];
                    if(point.y>low+.32f)continue;
                    if(!Physics.Raycast(point+Vector3.up*1.5f,Vector3.down,out var hit,3,PoseFooting.Mask,QueryTriggerInteraction.Ignore))continue;
                    float d=point.y-hit.point.y;
                    if(d>=gap)continue;
                    gap=d;
                    var t=hit.collider.transform;
                    surface=hit.collider.gameObject.layer==PoseFooting.ReliefLayer?t.parent.name:t.name;
                }
                Require(gap!=float.MaxValue,id+" missing ground "+bone);
                return gap*1000;
            }
            public float Extreme(string bone,Vector3 axis,bool max)
            {
                float h=float.MinValue;
                foreach(int i in indices[bone])h=Mathf.Max(h,Vector3.Dot(verts[i],axis)*(max?1:-1));
                return max?h:-h;
            }
            public void Dispose()
            {
                Object.DestroyImmediate(baked);Object.DestroyImmediate(obj);
            }
        }
        static Vector3 SitePoint(float x,float z)
        {
            Require(ArenaFooting.At(new GroundPoint(x,z),out var floor),"ground sample");
            return floor;
        }
        public static string SupportReview()
        {
            Require(SceneManager.GetActiveScene().path==ArenaPath,"open Arena_MVP");
            Physics.SyncTransforms();
            int overlays=InScene<MeshCollider>(SceneManager.GetActiveScene()).Count(c=>c.gameObject.layer==PoseFooting.ReliefLayer);
            Require(overlays==10,"ten walkable relief meshes ("+overlays+")");
            var rows=new List<string>{"actor,location,x,z,frame,bone,surface,gapMm"};
            var walks=new List<string>{"actor,clip,frame,x,z,phase,leftGapMm,rightGapMm,stanceGapMm,staffGapMm,armErrorMm"};
            int issues=0,travelling=0;
            float maxRest=0,maxStep=0,maxPole=0;
            var tiers=new[]{"court","step","slope"};
            var sites=new[]{SitePoint(8,-11),SitePoint(9,-32.58f),SitePoint(6.15f,-32.45f)};
            void Check(string name,string path)
            {
                using var sample=new PoseSample(name,path);
                var fit=sample.fit;
                for(int k=0;k<sites.Length;k++)
                {
                    var p=sites[k];
                    int n=fit.Humanoid?72:60;
                    for(int j=0;j<n;j+=n/4)
                    {
                        sample.Sample(p,Quaternion.Euler(0,180,0),"Idle",j/(float)n);
                        foreach(var v in fit.pads.Concat(fit.staffs))
                        {
                            var gap=sample.Gap(v.bone.name,out var surface);
                            rows.Add($"{name},{tiers[k]},{p.x:F3},{p.z:F3},{j},{v.bone.name},{surface},{gap:F6}");
                            if(Mathf.Abs(gap)>.05f)issues++;
                            maxRest=Mathf.Max(maxRest,Mathf.Abs(gap));
                        }

                    }
                }
                if(!fit.Humanoid)return;
                foreach(var clip in new[]{"Run","BasicAttack"})
                {
                    var length=sample.actor.runtimeAnimatorController.animationClips.Single(v=>v.name.EndsWith("_"+clip)).length;
                    for(int i=0;i<=36;i++)
                    {
                        var p=SitePoint(9,-29.93f-fit.metresPerCycle*i/18f);
                        sample.Sample(p,Quaternion.Euler(0,180,0),clip,Mathf.Repeat(i/(30f*length),1),i==0,1/30f,true);
                        float left=sample.Gap("LeftFoot",out _),right=sample.Gap("RightFoot",out _);
                        int phase=i%18;
                        bool planted=phase%9<=4;
                        float stance=planted?(phase<9?left:right):0;
                        float pole=clip=="Run" && fit.staffs.Length>0?sample.Gap("Sign",out _):0;
                        maxStep=Mathf.Max(maxStep,Mathf.Abs(stance));
                        maxPole=Mathf.Max(maxPole,Mathf.Abs(pole));
                        if(Mathf.Abs(stance)>.5f || Mathf.Min(left,right)<-.5f || Mathf.Abs(pole)>.5f)travelling++;
                        walks.Add($"{name},{clip},{i},{p.x:F3},{p.z:F3},{fit.Phase:F6},{left:F5},{right:F5},{(planted?stance.ToString("F5"):"")},{(clip=="Run" && fit.staffs.Length>0?pole.ToString("F5"):"")},{fit.ArmResidual*1000:F4}");
                    }
                }
            }
            foreach(var a in Roster())Check(a.god,Prefab(a.god));
            foreach(var b in Wildlife())Check(b.id,b.PrefabFile);
            File.WriteAllLines(Output(Polished+"Rest.csv"),rows);
            File.WriteAllLines(Output(Polished+"Stairs.csv"),walks);
            return $"{rows.Count-1} rest probes, {issues} flags, peak {maxRest:F4} mm. {walks.Count-1} moving poses, {travelling} flags, planted {maxStep:F4} mm, pole {maxPole:F4} mm.";
        }
    }
}
