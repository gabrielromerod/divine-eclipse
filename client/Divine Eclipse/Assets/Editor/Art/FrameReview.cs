using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using DivineEclipse.Visuals;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    // One automatic render into a fixed-size target per Editor frame. The recorder returns the
    // previous frame, so sample only after the new view has been stable for multiple frames.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class FrameReview
    {
        [Serializable] public class Sample
        {
            public long drawCalls,triangles,vertices,passes,srpDraws,srpInstances,srpFlushes,
                staticBatches,dynamicBatches,instancedBatches,shadowCasters;
        }
        [Serializable] public class View
        {
            public string name;
            public Vector3 focus;
            public float orthoSize;
            public int debuggerFrames,srpBatches,staticBatches,dynamicBatches,instancedMeshes,hybridBatches;
            public string[] renderEvents;
            public List<Sample> frames=new List<Sample>();
        }
        [Serializable] public class Cost
        {
            public string engine,gpu,api,quality,pipeline,scene,threading;
            public bool srpBatcher,practice;
            public int activeTriangles;
            public float configuredRenderScale;
            public int width=1920,height=1080,warmups=8,samples=16;
            public List<View> views=new List<View>();
        }

        // Select a named rendering profile for repeatable batch measurements.
        // Old snapshots have only Mobile (also WebGL) and PC.
        public static string Profile => Environment.GetEnvironmentVariable("DE_PROFILE") ?? "Mobile";
        public static string PipelineName => Profile+"_RPAsset";
        public static void SelectProfile()
        {
            int index=Array.IndexOf(QualitySettings.names,Profile);
            if(index>=0) QualitySettings.SetQualityLevel(index,true);
            if(GraphicsSettings.currentRenderPipeline.name!=PipelineName)
            {
                var asset=AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/"+PipelineName+".asset");
                ArtPipeline.Require(asset!=null,"Missing profile "+PipelineName);
                QualitySettings.renderPipeline=asset;
            }
        }
        const string Evidence="art/evidence/Practice/EditorFrames.json";
        bool practice;
        static string state="Idle";
        static FrameReview current;
        readonly Dictionary<string,ProfilerRecorder> probes=new Dictionary<string,ProfilerRecorder>();
        readonly Cost report=new Cost();
        RenderTexture target;
        Scene scene;
        Camera cam;
        int previousTier;
        int frame;
        int location;
        int priorFrame;
        readonly string[] counters={
            "Draw Calls Count","Triangles Count","Vertices Count","SetPass Calls Count",
            "SRP Batcher Draw Calls Count","SRP Batcher Instances Count","SRPBatcher.Flush",
            "Static Batches Count","Dynamic Batches Count","Instanced Batches Count","Shadow Casters Count"};

        public static string Status()=>state;
        // This entry point can also run against the previous arena snapshot. Keep the
        // renderer profile, counter list and sampling cadence identical in both runs.
        public static void MeasureBatch()
        {
            ArtPipeline.Require(Application.isBatchMode,"batch Editor only");
            EditorSceneManager.OpenScene(ArtPipeline.ArenaPath);
            Start();
            EditorApplication.update+=FinishBatch;
        }
        static void FinishBatch()
        {
            if(current!=null)return;
            EditorApplication.update-=FinishBatch;
            Debug.Log("FRAME_REVIEW "+Status());
            EditorApplication.Exit(Status().StartsWith("Recorded ")?0:1);
        }

        public static string Start()
        {
            if(current!=null)return Status();
            var s=SceneManager.GetActiveScene();
            ArtPipeline.Require(Application.isBatchMode && !Application.isPlaying && s.path==ArtPipeline.ArenaPath &&
                !s.isDirty && SceneManager.sceneCount==1 && !Lightmapping.isRunning,
                "run the frame review in a clean, graphics-enabled batch Editor with only Arena_MVP open");
            current=new FrameReview();
            try{current.Begin();}
            catch(Exception e){current.End(e);throw;}
            return Status();
        }

        void Begin()
        {
            previousTier=QualitySettings.GetQualityLevel();
            SelectProfile();
            scene=EditorSceneManager.OpenScene(ArtPipeline.ArenaPath);
            practice=scene.GetRootGameObjects().Any(root=>root.name=="DE_Eclipse_Practice");
            cam=Camera.main;
            ArtPipeline.Require(cam && ArtPipeline.InScene<Camera>(scene).Length==1 && !cam.targetTexture,"single game camera");
            target=new RenderTexture(report.width,report.height,24,RenderTextureFormat.ARGB32);
            cam.targetTexture=target;
            report.scene=scene.path;
            report.engine=Application.unityVersion;
            report.gpu=SystemInfo.graphicsDeviceName;
            report.api=SystemInfo.graphicsDeviceType.ToString();
            report.quality=QualitySettings.names[QualitySettings.GetQualityLevel()];
            report.pipeline=GraphicsSettings.currentRenderPipeline.name;
            report.threading=SystemInfo.renderingThreadingMode.ToString();
            report.practice=practice;
            report.activeTriangles=ArtPipeline.Inventory(scene).activeTriangles;
            ArtPipeline.Require(DebuggerType!=null && (bool)DebuggerType.GetProperty("locallySupported",Access).GetValue(null),
                "Start the graphics-enabled batch Editor with -force-gfx-mt for local Frame Debugger access");
            report.configuredRenderScale=((UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)
                GraphicsSettings.currentRenderPipeline).renderScale;
            ArtPipeline.Require(report.pipeline==PipelineName,"Expected "+PipelineName);
            foreach(var key in counters)
            {
                var rec=ProfilerRecorder.StartNew(ProfilerCategory.Render,key,64);
                ArtPipeline.Require(rec.Valid,"unsupported frame counter "+key);
                probes.Add(key,rec);
            }
            priorFrame=-1;
            SetView();
            AssemblyReloadEvents.beforeAssemblyReload+=StopOnReload;
            EditorApplication.update+=Tick;
            EditorApplication.QueuePlayerLoopUpdate();
        }
        void SetView()
        {
            var events=ArtPipeline.InScene<EnvironmentalEventVisual>(scene);
            var ring=ArtPipeline.InScene<EclipseRingVisual>(scene).Single();
            foreach(var fx in events)fx.Stop();
            ring.Hide();
            Vector3 at=Vector3.zero;
            string name="Center";
            float distance=29.56f,size=11.2f;
            if(location>=1 && location<=8)
            {
                int k=(location-1)%4;
                name=ArtPipeline.Compass[k];
                var fx=events.Single(t=>t.name.StartsWith("DE_"+name+"_"));
                if(location<=4)
                {
                    at=practice?ArtPipeline.InScene<CaptureAreaVisual>(scene)
                        .Single(dial=>dial.name.StartsWith("DE_"+name+"_")).transform.position:
                        Quaternion.Euler(0,k*90,0)*Vector3.forward*31;
                    name+=" altar";
                }
                else
                {
                    at=fx.transform.Find("Warning").GetChild(0).position;
                    fx.Play(ArenaPreview.Duration[k]);
                    name+=" event and boundary";
                    ring.SetDamageTier(2);
                    ring.SetRadius(practice?53:40);
                }
            }
            if(location==9)
            {
                name="Final relic and boundary";
                ring.SetDamageTier(5);
                ring.SetRadius(practice?4:3);
                var claim=ArtPipeline.InScene<CaptureAreaVisual>(scene).Single(v=>v.name.Contains("Relic"));
                claim.SetOwner(1);claim.SetProgress(.5f);
            }
            if(location==10)
            {
                name="Whole map";
                size=practice?84:61;distance=practice?169:126;
                if(practice)cam.farClipPlane=440;
                var claim=ArtPipeline.InScene<CaptureAreaVisual>(scene).Single(v=>v.name.Contains("Relic"));
                claim.SetOwner(-1);claim.ResetProgress();
            }
            cam.orthographicSize=size;
            cam.transform.SetPositionAndRotation(at-ArtPipeline.Iso*Vector3.forward*distance,ArtPipeline.Iso);
            ArtPipeline.Focus(cam,at);
            frame=0;
            state="Sampling "+name;
            report.views.Add(new View{name=name,focus=at,orthoSize=size});
        }
        long Value(int i)=>probes[counters[i]].LastValue;
        static long Calls(ProfilerRecorder rec)=>rec.Count>0?rec.GetSample(rec.Count-1).Count:0;
        Sample PreviousFrame()=>new Sample{drawCalls=Value(0),triangles=Value(1),vertices=Value(2),passes=Value(3),
            srpDraws=Value(4),srpInstances=Value(5),srpFlushes=Calls(probes[counters[6]]),
            staticBatches=Value(7),dynamicBatches=Value(8),instancedBatches=Value(9),shadowCasters=Value(10)};

        // The Editor's Frame Debugger distinguishes SRPBatch events from the draws
        // inside each batch. Isolate this version-specific bridge to the batch Editor.
        // A diagnostic frame is captured *after* recording the 16 undisturbed frames.
        static readonly Type DebuggerType=typeof(Editor).Assembly.GetType(
            "UnityEditorInternal.FrameDebuggerInternal.FrameDebuggerUtility");
        const System.Reflection.BindingFlags Access=System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
        int debugUpdates;
        void Debugger(bool enable)
        {
            ArtPipeline.Require(Application.isBatchMode && DebuggerType!=null,"6.7 batch Frame Debugger");
            DebuggerType.GetMethod("SetEnabled",Access).Invoke(null,new object[]{enable,UnityEditorInternal.ProfilerDriver.connectedProfiler});
            debugUpdates=enable?1:0;
            if(enable)
            {
                // Off-screen renders in a headless Editor have no Game View capture
                // scope. Restrict the debugger to this single camera render.
                DebuggerType.GetMethod("EnterCapturingScope",Access).Invoke(null,null);
                try{cam.Render();}
                finally{DebuggerType.GetMethod("LeaveCapturingScope",Access).Invoke(null,null);}
            }
        }
        void ReadDebugFrame()
        {
            var events=(Array)DebuggerType.GetMethod("GetFrameEvents",Access).Invoke(null,null);
            if(events==null || events.Length==0)
            {
                if(debugUpdates++>=32)throw new InvalidOperationException("No Frame Debugger events at "+state);
                EditorApplication.QueuePlayerLoopUpdate();
                return;
            }
            var field=events.GetType().GetElementType().GetField("m_Type",
                System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic);
            var counts=events.Cast<object>().GroupBy(e=>field.GetValue(e).ToString()).ToDictionary(g=>g.Key,g=>g.Count());
            int Count(string key)=>counts.TryGetValue(key,out int n)?n:0;
            var view=report.views.Last();
            view.debuggerFrames=1;
            view.srpBatches=Count("SRPBatch");
            view.staticBatches=Count("StaticBatch");
            view.dynamicBatches=Count("DynamicBatch");
            view.instancedMeshes=Count("InstancedMesh");
            view.hybridBatches=Count("HybridBatch");
            view.renderEvents=counts.OrderBy(p=>p.Key).Select(p=>p.Key+"="+p.Value).ToArray();
            Debug.Log("RENDER_EVENTS "+view.name+" "+string.Join(" ",view.renderEvents));
            Debugger(false);
            ArtPipeline.Require(view.srpBatches>0 && view.frames.All(f=>f.srpFlushes==view.srpBatches),
                "SRPBatch event and flush counts disagree at "+state);
            if(++location==11)
            {
                File.WriteAllText(ArtPipeline.Output(Evidence),JsonUtility.ToJson(report,true)+"\n");
                ArtPipeline.Record("Arena · Editor rendering","11 views, 176 profile frames and 11 event captures",Evidence);
                End(null);
                return;
            }
            SetView();
            EditorApplication.QueuePlayerLoopUpdate();
        }
        void Tick()
        {
            try
            {
                if(debugUpdates!=0){ReadDebugFrame();return;}
                if(priorFrame==Time.frameCount){EditorApplication.QueuePlayerLoopUpdate();return;}
                priorFrame=Time.frameCount;
                if(++frame>report.warmups)
                {
                    // Pipeline selection takes effect on first render, after Begin.
                    report.srpBatcher=GraphicsSettings.useScriptableRenderPipelineBatching;
                    var sample=PreviousFrame();
                    ArtPipeline.Require(sample.drawCalls>0 && sample.triangles>0 && sample.srpDraws>0 &&
                        sample.srpFlushes>0,"no render samples at "+state+" · "+JsonUtility.ToJson(sample));
                    report.views.Last().frames.Add(sample);
                    if(frame==report.warmups+report.samples)Debugger(true);
                }
                EditorApplication.QueuePlayerLoopUpdate();
            }
            catch(Exception e){End(e);}
        }
        void StopOnReload()=>End(new InvalidOperationException("scripts reloaded during the measurement"));
        void End(Exception error)
        {
            AssemblyReloadEvents.beforeAssemblyReload-=StopOnReload;
            EditorApplication.update-=Tick;
            if(debugUpdates!=0)Debugger(false);
            foreach(var rec in probes.Values)rec.Dispose();
            if(cam)cam.targetTexture=null;
            if(target){target.Release();Object.DestroyImmediate(target);}
            QualitySettings.SetQualityLevel(previousTier,true);
            if(scene.IsValid() && SceneManager.GetActiveScene()==scene)EditorSceneManager.OpenScene(ArtPipeline.ArenaPath);
            current=null;
            state=error==null?"Recorded "+Evidence:"Failed · "+error.Message;
        }
    }
}
