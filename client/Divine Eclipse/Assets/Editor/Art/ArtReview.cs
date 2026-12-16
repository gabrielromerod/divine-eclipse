using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Animations;
using UnityEngine.Playables;
using Object = UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        [Serializable] public class ClipResult
        {
            public string name;
            public int frames;
            public float seconds, maxBoneTravel, loopGapMM, contactDriftMM, maxStepMM, maxTurnDeg;
            public bool played, looping;
        }
        [Serializable] public class ChampionResult
        {
            public string champion,quality;
            public bool avatarValid,humanoid,rootMotion;
            public int triangles,materialCount,atlasSize,mappedBones;
            public float skinnedHeight, velocity;
            public ClipResult[] clips;
        }
        // Use a temporary additive scene and restore the user's active scene and quality tier.
        public sealed class Review : IDisposable
        {
            readonly int previousQuality=QualitySettings.GetQualityLevel();
            readonly Scene previous=SceneManager.GetActiveScene();
            readonly Scene scene;
            public readonly Camera camera;
            public const int Layer=30;
            public Review(bool light=true)
            {
                int mobile=Array.IndexOf(QualitySettings.names,"Mobile");
                Require(mobile>=0,"Mobile profile");
                QualitySettings.SetQualityLevel(mobile,true);
                scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
                SceneManager.SetActiveScene(scene);
                camera=new GameObject("Art check").AddComponent<Camera>();
                camera.enabled=false;camera.orthographic=true;
                camera.cullingMask=1<<Layer;
                camera.nearClipPlane=.05f;camera.farClipPlane=600;
                camera.backgroundColor=new Color(.105f,.13f,.21f);
                camera.clearFlags=CameraClearFlags.SolidColor;
                camera.allowMSAA=false;
                if(light)
                {
                    Sun(new Vector3(49,154,0),1.6f,new Color(1,.93f,.83f));
                    Sun(new Vector3(17,-41,0),.75f,new Color(.55f,.76f,1f));
                }
            }
            static void Sun(Vector3 angles,float strength,Color color)
            {
                var l=new GameObject("Studio").AddComponent<Light>();
                l.type=LightType.Directional;l.intensity=strength;l.color=color;
                l.cullingMask=1<<Layer;l.transform.eulerAngles=angles;
            }
            public void Frame(Vector3 center,Quaternion rot,float height,float distance=30)
            {
                camera.transform.SetPositionAndRotation(center-rot*Vector3.forward*distance,rot);
                camera.orthographicSize=height;
            }
            public void Dispose()
            {
                SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene,true);
                QualitySettings.SetQualityLevel(previousQuality,true);
            }
        }
        public static void Layer(GameObject obj,int layer=Review.Layer)
        {
            foreach(Transform t in obj.GetComponentsInChildren<Transform>(true)) t.gameObject.layer=layer;
        }
        public static Texture2D Read(Camera cam,int w,int h,bool linear=false)
        {
            var prior=RenderTexture.active;
            var target=cam.targetTexture;
            var rt=RenderTexture.GetTemporary(w,h,24,linear?RenderTextureFormat.ARGBHalf:RenderTextureFormat.ARGB32,
                linear?RenderTextureReadWrite.Linear:RenderTextureReadWrite.sRGB);
            try
            {
                cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
                var tex=new Texture2D(w,h,linear?TextureFormat.RGBAHalf:TextureFormat.RGB24,false,linear);
                tex.ReadPixels(new Rect(0,0,w,h),0,0);tex.Apply();
                return tex;
            }
            finally
            {
                cam.targetTexture=target; RenderTexture.active=prior;RenderTexture.ReleaseTemporary(rt);
            }
        }
        public static void Capture(Camera cam,int w,int h,string file)
        {
            var tex=Read(cam,w,h);
            File.WriteAllBytes(Output(file),tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
        // Multiple evaluations occur in one Editor tick. Explicit CPU skinning avoids a cached
        // GPU vertex buffer from the first camera render being reused in subsequent samples.
        static void CapturePose(SkinnedMeshRenderer skin,Camera camera,string path)
        {
            var copy=new GameObject("Evaluated pose",typeof(MeshFilter),typeof(MeshRenderer));
            var mesh=new Mesh();
            try
            {
                copy.transform.SetParent(skin.transform,false);
                copy.layer=skin.gameObject.layer;
                skin.BakeMesh(mesh);
                // Frame the actual baked pose, including raised attributes.
                var q=Quaternion.Inverse(camera.transform.rotation);
                Bounds bounds=new Bounds();
                bool first=true;
                foreach(var v in mesh.vertices)
                {
                    Vector3 local=q*skin.transform.TransformPoint(v);
                    if(first) { bounds=new Bounds(local,Vector3.zero);first=false; }
                    else bounds.Encapsulate(local);
                }
                camera.orthographicSize=Mathf.Max(camera.orthographicSize,.56f*Mathf.Max(bounds.size.x,bounds.size.y));
                camera.transform.position=camera.transform.rotation*(bounds.center-30*Vector3.forward);
                copy.GetComponent<MeshFilter>().sharedMesh=mesh;
                copy.GetComponent<MeshRenderer>().sharedMaterials=skin.sharedMaterials;
                skin.forceRenderingOff=true;
                Capture(camera,384,384,path);
            }
            finally {skin.forceRenderingOff=false;Object.DestroyImmediate(copy);Object.DestroyImmediate(mesh);}
        }
        public static string TestChampion(string god)
        {
            BatchReady();
            using(var review=new Review())
            {
                var entry=Entry(god);
                var result=new ChampionResult{champion=god,velocity=entry.velocity,quality=QualitySettings.names[QualitySettings.GetQualityLevel()]};
                var obj=(GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Prefab(god)));
                Layer(obj);
                var a=obj.GetComponent<Animator>();
                a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                result.avatarValid=a.avatar.isValid;result.humanoid=a.avatar.isHuman;
                result.rootMotion=a.applyRootMotion;
                result.mappedBones=a.avatar.humanDescription.human.Length;
                var skin=obj.GetComponentInChildren<SkinnedMeshRenderer>();
                skin.updateWhenOffscreen=true;
                var mesh=skin.sharedMesh;
                result.triangles=Enumerable.Range(0,mesh.subMeshCount).Sum(i=>(int)mesh.GetIndexCount(i)/3);
                result.materialCount=skin.sharedMaterials.Length;
                result.atlasSize=skin.sharedMaterials.First().GetTexture("_BaseMap").width;
                Require(result.avatarValid && result.humanoid && !result.rootMotion && result.mappedBones==22,god+" invalid avatar");
                Require(result.triangles>=8000 && result.triangles<=15000 && result.materialCount<=2 && result.atlasSize<=1024,god+" budget");
                Require(skin.sharedMaterials.All(m=>m.shader.isSupported && m.shader.name=="Universal Render Pipeline/Lit" && m.GetTexture("_BaseMap")!=null),"materials");
                var imp=new SerializedObject(AssetImporter.GetAtPath(Model(god)));
                foreach(var key in new[]{"m_AnimationImportWarnings","m_AnimationImportErrors"})
                {
                    var msg=imp.FindProperty(key);
                    if(msg!=null) Require(string.IsNullOrEmpty(msg.stringValue),msg.stringValue);
                }
                using var sampler=new SkinReview(god,skin);
                var graph=PlayableGraph.Create("Validate "+god);
                try
                {
                    var ctl=a.runtimeAnimatorController;
                    var output=AnimationPlayableOutput.Create(graph,"Body",a);
                    var player=AnimatorControllerPlayable.Create(graph,ctl);
                    output.SetSourcePlayable(player);
                    graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                    graph.Play();
                    graph.Evaluate(0);
                    var bones=a.avatar.humanDescription.human.Select(h=>a.GetBoneTransform((HumanBodyBones)Array.IndexOf(HumanTrait.BoneName,h.humanName))).ToArray();
                    var foot=new[]{a.GetBoneTransform(HumanBodyBones.LeftFoot),a.GetBoneTransform(HumanBodyBones.RightFoot)};
                    var records=new List<ClipResult>();
                    foreach(string motion in Moves)
                    {
                        var id=$"DE_{god}_Anim_{motion}";
                        var clip=ctl.animationClips.Single(c=>c.name==id);
                        if(entry.release.Length>0)
                        {
                            var curved=AnimationUtility.GetCurveBindings(clip).Count(b=>b.path.EndsWith("/Sign",StringComparison.Ordinal) && b.propertyName.StartsWith("m_LocalRotation",StringComparison.Ordinal));
                            Require(curved==4,id+" is missing its grip rotation");
                        }
                        var row=new ClipResult{name=motion,seconds=clip.length,frames=Mathf.RoundToInt(30*clip.length)+1,looping=clip.isLooping};
                        Require(clip.humanMotion && clip.isLooping==Loops.Contains(motion) && (motion!="BasicAttack"||clip.length<=entry.basicLimit),id+" settings");
                        var samples=new List<Vector3[]>();
                        var plants=new Vector3[2];
                        var sign=a.GetComponentsInChildren<Transform>().Single(z=>z.name=="Sign");
                    Quaternion previous=Quaternion.identity;
                    var hash=Animator.StringToHash("Base Layer."+id);
                        Require(player.HasState(0,hash),id+" missing state");
                        for(int i=0;i<row.frames;i++)
                        {
                            float t=Mathf.Min(.999999f,(float)i/(row.frames-1));
                            player.Play(hash,0,t);graph.Evaluate(0);
                            var info=player.GetCurrentAnimatorStateInfo(0);
                            Require(info.fullPathHash==hash && player.GetCurrentAnimatorClipInfo(0).Any(c=>c.clip==clip),id+" playback");
                            if(god=="Neith" && (motion=="BasicAttack" || motion=="H2"))
                            {
                                int key=entry.release[motion=="H2"?2:0];
                                int channel=mesh.GetBlendShapeIndex("Draw");
                                Require(channel>=0,"Draw shape");
                                if(i==key-1 || i==key+1)
                                {
                                    bool taut=i==key-1;
                                    Require(taut?skin.GetBlendShapeWeight(channel)>99:skin.GetBlendShapeWeight(channel)<1,"Neith thread "+i);
                                    review.Frame(Vector3.up*1.15f,Quaternion.Euler(12,235,0),1.39f);
                                    CapturePose(skin,review.camera,$"art/renders/{god}/Unity/{motion}{(taut?"Draw":"Released")}.png");
                                }
                            }
                            sampler.WritePose();
                            var frame=bones.Select(b=>b.position).ToArray();
                            if(i>0) row.maxBoneTravel=Mathf.Max(row.maxBoneTravel,frame.Zip(samples[0],Vector3.Distance).Max());
                            if(i>0)
                            {
                                row.maxStepMM=Mathf.Max(row.maxStepMM,1000*frame.Zip(samples.Last(),Vector3.Distance).Max());
                                row.maxTurnDeg=Mathf.Max(row.maxTurnDeg,Quaternion.Angle(sign.rotation,previous));
                            }
                            previous=sign.rotation;
                            samples.Add(frame);
                            if(motion=="Run")
                            {
                                for(int j=0;j<2;j++)
                                {
                                    int step=i-9*j;
                                    if(step<0||step>4)continue;
                                    var pos=foot[j].position+Vector3.forward*(step*entry.velocity/30);
                                    if(step==0)plants[j]=pos;
                                    row.contactDriftMM=Mathf.Max(row.contactDriftMM,1000*Vector3.Distance(pos,plants[j]));
                                }
                            }
                            if(motion=="Run" && i%3==0)
                            {
                                review.Frame(Vector3.up*1.15f,Quaternion.Euler(8,100,0),1.44f);
                                CapturePose(skin,review.camera,$"art/renders/{god}/Unity/Stride{i:00}.png");
                            }
                            int sample=motion=="Idle"?0:motion=="Death"?row.frames-1:motion=="Run"?4:motion=="Ultimate"?Mathf.RoundToInt(.66f*row.frames):row.frames/2;
                            if(i==sample)
                            {
                                review.Frame(Vector3.up*(motion=="Death"?.59f:1.15f),Quaternion.Euler(motion=="Death"?48:16,150,0),1.56f);
                                CapturePose(skin,review.camera,$"art/renders/{god}/Unity/{motion}.png");
                                if(motion=="Idle")
                                {
                                    var baked=new Mesh();skin.BakeMesh(baked);baked.RecalculateBounds();
                                    var heights=baked.vertices.Select(v=>skin.transform.TransformPoint(v).y).ToArray();
                                    result.skinnedHeight=heights.Max()-heights.Min();
                                    Require(result.skinnedHeight>1.9f && result.skinnedHeight<3.1f,"world scale "+result.skinnedHeight);
                                    Object.DestroyImmediate(baked);
                                }
                            }
                        }
                        if(row.looping)row.loopGapMM=1000*samples[0].Zip(samples.Last(),Vector3.Distance).Max();
                        row.played=row.maxBoneTravel>.001f;
                        Require(row.played,id+" static pose");
                        Require(row.contactDriftMM<1 && row.loopGapMM<1,id+" plant/loop gap above 1 mm");
                        records.Add(row);
                    }
                    result.clips=records.ToArray();
                }
                finally {graph.Destroy();}
                var file=$"art/evidence/{god}-Unity.json";
                File.WriteAllText(Output(file),JsonUtility.ToJson(result,true)+"\n");
                foreach(var row in result.clips) Record(god+" · "+row.name,"Played in Unity",$"art/renders/{god}/Motion/{row.name}.png");
                Record(god+" · Prefab","Instantiated",file);
                Record(god+" · Controller","Played 10 clips",file);
                return $"{god} · {result.triangles} triangles · {result.clips.Length} states · {result.clips[1].contactDriftMM:F2} mm stance drift";
            }
        }
    }
}
