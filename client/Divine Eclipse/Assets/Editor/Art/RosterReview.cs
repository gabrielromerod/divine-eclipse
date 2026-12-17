using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Animations;
using Object = UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        [Serializable] public sealed class ArtistEntry
        {
            public string god, realm, role;
            public float velocity, basicLimit;
            public int[] release;
        }

        [Serializable] sealed class RosterList { public ArtistEntry[] items; }
        public static ArtistEntry[] Roster() =>
            JsonUtility.FromJson<RosterList>(File.ReadAllText("Assets/Editor/Art/Roster.json")).items;
        public static ArtistEntry Entry(string god) => Roster().Single(e=>e.god==god);
        static readonly string[] Casts = {"BasicAttack","H1","H2","Ultimate"};

        static void SetRelease(AnimationClip clip, ArtistEntry entry, string move)
        {
            int i = Array.IndexOf(Casts, move);
            if(i<0 || entry.release.Length==0) return;
            if (entry.god=="Neith" && (i==0 || i==2))
            {
                // Match the sun-thread blend shape on the Blender rig at every 30 Hz sample.
                int f=entry.release[i];
                float Ramp(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));
                var keys=Enumerable.Range(0,Mathf.RoundToInt(clip.length*30)+1)
                    .Select(n=>new Keyframe(n/30f,100*Ramp(.49f*f,.789f*f,n)*(1-Ramp(f-1,f+.364f,n)))).ToArray();
                var binding=EditorCurveBinding.FloatCurve("DE_Neith_Regalia",typeof(SkinnedMeshRenderer),"blendShape.Draw");
                AnimationUtility.SetEditorCurve(clip,binding,new AnimationCurve(keys));
                var nock=Enumerable.Range(0,keys.Length)
                    .Select(n=>new Keyframe(n/30f,100*Ramp(.176f*f,.393f*f,n)*(1-Ramp(f-1,f,n)))).ToArray();
                AnimationUtility.SetEditorCurve(clip,
                    EditorCurveBinding.FloatCurve("DE_Neith_Regalia",typeof(SkinnedMeshRenderer),"blendShape.Nock"),
                    new AnimationCurve(nock));
            }
            AnimationUtility.SetAnimationEvents(clip, new [] { new AnimationEvent {
                time=entry.release[i]/30f,
                functionName=nameof(ChampionReleaseVisual.Release),
                intParameter=i, messageOptions=SendMessageOptions.RequireReceiver
            }});
        }

        static void BindReleases(GameObject instance, ArtistEntry entry)
        {
            if(entry.release.Length==0) return;
            var fx = Abilities(entry.god).OrderBy(e=>e.Index).ToArray();
            Require(fx.Length==4,entry.god+" VFX count");
            var data = new SerializedObject(instance.AddComponent<ChampionReleaseVisual>());
            var array = data.FindProperty("effects");
            array.arraySize = fx.Length;
            for(int i=0;i<fx.Length;i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = Load<GameObject>(fx[i].Asset);
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        [Serializable] public sealed class ReleaseReport
        {
            public string champion;
            public bool playMode;
            public int consoleErrors;
            public List<CastResult> items = new List<CastResult>();
        }

        [Serializable] public sealed class CastResult
        {
            public string move, effect;
            public int releaseFrame, fired, systems;
            public float time;
        }

        public static string TestReleases(string god)
        {
            using(var studio=Application.isPlaying ? null : new Review(false))
            {
                var obj=Object.Instantiate(Load<GameObject>(Prefab(god)));
                var graph=PlayableGraph.Create("Release check "+god);
                var report=new ReleaseReport {champion=god,playMode=Application.isPlaying};
                string firstError=null;
                void Observe(string message,string stack,LogType kind)
                {
                    if(kind!=LogType.Error && kind!=LogType.Exception && kind!=LogType.Assert)return;
                    report.consoleErrors++;
                    firstError ??= message;
                }
                Application.logMessageReceived+=Observe;
                try
                {
                    var actor=obj.GetComponent<ChampionReleaseVisual>();
                    var animator=obj.GetComponent<Animator>();
                    animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                    animator.fireEvents=true;
                    var ctl=animator.runtimeAnimatorController;
                    var entry=Entry(god);
                    var fx=Abilities(god).OrderBy(e=>e.Index).ToArray();
                    Require(actor && entry.release.Length==4, god+" bindings");
                    var output=AnimationPlayableOutput.Create(graph,"Body",animator);
                    var player=AnimatorControllerPlayable.Create(graph,ctl);
                    output.SetSourcePlayable(player);
                    graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                    graph.Play();
                    graph.Evaluate(0);
                    for(int i=0;i<Casts.Length;i++)
                    {
                        string id="DE_"+god+"_Anim_"+Casts[i];
                        var clip=ctl.animationClips.Single(c=>c.name==id);
                        var evt=AnimationUtility.GetAnimationEvents(clip).Single();
                        int frame=entry.release[i];
                        Require(Mathf.Abs(evt.time*30-frame)<.001f && evt.intParameter==i &&
                            evt.functionName==nameof(ChampionReleaseVisual.Release), id+" event key");
                        Require(actor.Effect(i)==Load<GameObject>(fx[i].Asset),id+" prefab reference");
                        int before=actor.ReleaseCount;
                        player.Play(Animator.StringToHash("Base Layer."+id),0,0);
                        graph.Evaluate(0);
                        for(int f=0;f<frame-1;f++) graph.Evaluate(1/30f);
                        graph.Evaluate(.5f/30f);
                        Require(actor.ReleaseCount==before,id+" early release");
                        graph.Evaluate(1/30f);
                        Require(actor.ReleaseCount==before+1 && actor.LastSlot==i && actor.Instance(i),id+" missing release at frame "+frame);
                        var systems=actor.Instance(i).GetComponentsInChildren<ParticleSystem>();
                        Require(systems.Length>0 && systems.All(s=>s.isPlaying),id+" emitters");
                        graph.Evaluate(clip.length-(frame+.5f)/30f-.001f);
                        Require(actor.ReleaseCount==before+1,id+" duplicate release");
                        report.items.Add(new CastResult{move=Casts[i],effect=fx[i].ID,releaseFrame=frame,
                            time=evt.time,systems=systems.Length,fired=actor.ReleaseCount-before});
                    }
                    Require(report.consoleErrors==0,god+" preview callback failed: "+firstError);
                    string path=$"art/evidence/{god}-releases.json";
                    File.WriteAllText(Output(path),JsonUtility.ToJson(report,true)+"\n");
                    Record(god+" · Release events","Fired all four",path);
                    return god+" · "+report.items.Count+" verified releases";
                }
                finally
                {
                    Application.logMessageReceived-=Observe;
                    graph.Destroy();
                    if(Application.isPlaying) Object.Destroy(obj); else Object.DestroyImmediate(obj);
                }
            }
        }
    }
}
