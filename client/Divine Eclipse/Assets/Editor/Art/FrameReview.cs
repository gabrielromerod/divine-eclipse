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
            public List<Sample> frames=new List<Sample>();
        }
        [Serializable] public class Cost
        {
            public string engine,gpu,api,quality,pipeline,scene;
            public bool srpBatcher;
            public float configuredRenderScale;
            public int width=1920,height=1080,warmups=8,samples=16;
            public List<View> views=new List<View>();
        }

        const string Evidence="art/evidence/EditorFrames.json";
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
            QualitySettings.SetQualityLevel(Array.IndexOf(QualitySettings.names,"Mobile"),true);
            scene=EditorSceneManager.OpenScene(ArtPipeline.ArenaPath);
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
            report.srpBatcher=GraphicsSettings.useScriptableRenderPipelineBatching;
            report.configuredRenderScale=((UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)
                GraphicsSettings.currentRenderPipeline).renderScale;
            ArtPipeline.Require(report.quality=="Mobile" && report.pipeline=="Mobile_RPAsset","Mobile profile");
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
                    at=Quaternion.Euler(0,k*90,0)*Vector3.forward*31;
                    name+=" altar";
                }
                else
                {
                    at=fx.transform.Find("Warning").GetChild(0).position;
                    fx.Play(ArenaPreview.Duration[k]);
                    name+=" event and boundary";
                    ring.SetDamageTier(2);
                    ring.SetRadius(40);
                }
            }
            if(location==9)
            {
                name="Final relic and boundary";
                ring.SetDamageTier(5);
                ring.SetRadius(3);
                var claim=ArtPipeline.InScene<CaptureAreaVisual>(scene).Single(v=>v.name.Contains("Relic"));
                claim.SetOwner(1);claim.SetProgress(.5f);
            }
            if(location==10)
            {
                name="Whole map";
                size=61;distance=126;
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

        void Tick()
        {
            try
            {
                if(priorFrame==Time.frameCount){EditorApplication.QueuePlayerLoopUpdate();return;}
                priorFrame=Time.frameCount;
                if(++frame>report.warmups)
                {
                    var sample=PreviousFrame();
                    ArtPipeline.Require(sample.drawCalls>0 && sample.triangles>0 && sample.srpDraws>0 &&
                        sample.srpFlushes>0,"no render samples at "+state+" · "+JsonUtility.ToJson(sample));
                    report.views.Last().frames.Add(sample);
                    if(frame==report.warmups+report.samples)
                    {
                        if(++location==11)
                        {
                            File.WriteAllText(ArtPipeline.Output(Evidence),JsonUtility.ToJson(report,true)+"\n");
                            ArtPipeline.Record("Arena · Editor rendering","11 views and 176 frames",Evidence);
                            End(null);return;
                        }
                        SetView();
                    }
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
