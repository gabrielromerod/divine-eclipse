// Copy this file into Assets/Editor/Art in the disposable profiling snapshot only.
// Run -batchmode -force-gfx-mt -executeMethod DivineEclipse.Art.PopulationReview.Measure.
// No -quit. Entering Play Mode can reload assemblies, so the entry flag lives in SessionState.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Visuals;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class PopulationReview
    {
        const string Key="DE.Crowd.Running";
        const int Width=1920,Height=1080,Preroll=10,Frames=120;
        static readonly string[] Places={"Spawn","Greek","Japanese","Inca","Egyptian"};
        static readonly string[] Counters={"Triangles Count","Draw Calls Count","SetPass Calls Count",
            "SRP Batcher Draw Calls Count","SRPBatcher.Flush","Static Batches Count",
            "Dynamic Batches Count","Instanced Batches Count","Shadow Casters Count"};
        static readonly List<string> history=new List<string>{
            "tier,pipeline,location,sample,seconds,activeModels,starts,damageEvents,triangles,draws,setPass,srpDraws,srpFlushes,staticBatches,dynamicBatches,instancedBatches,shadowCasters"};
        static readonly List<ProfilerRecorder> probes=new List<ProfilerRecorder>();
        static int index=-1,frame,lastFrame=-1,casts,hits,settle;
        static PracticeView view;
        static RenderTexture target;
        static double end;

        // Never run the debugger during a timed sample set. This optional, isolated
        // pass replays the same encounters and inspects the camera events directly.
        static int captureAt,captureUpdates,pauseFrames;
        static readonly Type DebuggerType=typeof(Editor).Assembly.GetType(
            "UnityEditorInternal.FrameDebuggerInternal.FrameDebuggerUtility");
        const System.Reflection.BindingFlags Access=System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static;
        static readonly List<string> batches=new List<string>{
            "pipeline,location,sample,seconds,actors,starts,damageEvents,profilerSRP,debuggerSRP,profilerDynamic,debuggerDynamic,staticBatches,instanced,hybrid,otherEvents"};

        static void Debugger(bool enable)
        {
            if(!Application.isBatchMode || DebuggerType==null)throw new InvalidOperationException("Use a 6.7 batch Editor");
            DebuggerType.GetMethod("SetEnabled",Access).Invoke(null,new object[]{enable,UnityEditorInternal.ProfilerDriver.connectedProfiler});
            captureUpdates=enable?1:0;
            if(!enable)return;
            DebuggerType.GetMethod("EnterCapturingScope",Access).Invoke(null,null);
            try{view.lens.Render();}
            finally{DebuggerType.GetMethod("LeaveCapturingScope",Access).Invoke(null,null);}
        }
        static void ReadBatches()
        {
            var events=(Array)DebuggerType.GetMethod("GetFrameEvents",Access).Invoke(null,null);
            if(events==null || events.Length==0)
            {
                if(++captureUpdates>120)throw new TimeoutException("Frame Debugger readback "+Places[index]);
                if(captureUpdates==8)Debug.Log("Capture status: paused="+EditorApplication.isPaused+
                    " local="+DebuggerType.GetProperty("locallySupported",Access).GetValue(null));
                if(captureUpdates==10 || captureUpdates==30)view.lens.Render();
                EditorApplication.QueuePlayerLoopUpdate();
                return;
            }
            var field=events.GetType().GetElementType().GetField("m_Type",
                System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic);
            var counts=events.Cast<object>().GroupBy(e=>field.GetValue(e).ToString()).ToDictionary(g=>g.Key,g=>g.Count());
            int Count(string key)=>counts.TryGetValue(key,out int n)?n:0;
            var previous=history.Last().Split(',');
            string list=string.Join(" ",counts.OrderBy(c=>c.Key).Select(c=>c.Key+"="+c.Value));
            string line=string.Join(",",previous.Skip(1).Take(7))+
                $",{previous[12]},{Count("SRPBatch")},{previous[14]},{Count("DynamicBatch")},{Count("StaticBatch")},"+
                $"{Count("InstancedMesh")},{Count("HybridBatch")},{list}";
            Debug.Log("PRACTICE_EVENTS "+line);
            if(Count("SRPBatch")<=0)throw new InvalidOperationException("No SRP groups in camera");
            batches.Add(line);
            Debugger(false);
            if(EditorApplication.isPaused)EditorApplication.isPaused=false;
            Advance();
        }

        public static void Measure()
        {
            if(!Application.isBatchMode || Application.isPlaying)throw new InvalidOperationException("Isolated batch Editor only");
            EditorSceneManager.OpenScene(ArtPipeline.ArenaPath);
            FrameReview.SelectProfile();
            SessionState.SetBool(Key,true);
            Monitor();
            EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void Monitor()
        {
            if(!Application.isBatchMode || !SessionState.GetBool(Key,false))return;
            end=EditorApplication.timeSinceStartup+150;
            EditorApplication.update-=Tick;
            EditorApplication.update+=Tick;
        }
        static void Init()
        {
            // The Editor restores the play configuration on entry. Select the tier
            // there too and verify it again only after the first warmup renders.
            FrameReview.SelectProfile();
            Debug.Log("PRACTICE_PROFILE tier "+QualitySettings.names[QualitySettings.GetQualityLevel()]+
                " pipeline "+GraphicsSettings.currentRenderPipeline.name);
            string frameKey=Environment.GetEnvironmentVariable("DE_BATCH_PROBE");
            if(!string.IsNullOrEmpty(frameKey) && (!int.TryParse(frameKey,out captureAt) || captureAt<1 || captureAt>Frames))
                throw new InvalidOperationException("Choose a frame in the measurement window");
            Time.captureDeltaTime=1f/60f;
            target=new RenderTexture(Width,Height,24,RenderTextureFormat.ARGB32);
            view.lens.targetTexture=target;
            foreach(string key in Counters)
            {
                var probe=ProfilerRecorder.StartNew(ProfilerCategory.Render,key,16);
                if(!probe.Valid)throw new Exception(key);
                probes.Add(probe);
            }
            Advance();
        }
        static void Advance()
        {
            if(++index==Places.Length)
            {
                string file=captureAt>0?"CameraBatches"+captureAt+".csv":"Populated.csv";
                File.WriteAllLines(ArtPipeline.Output(ArtPipeline.ProofFolder+file),captureAt>0?batches:history);
                Exit(true);return;
            }
            frame=casts=hits=0;
            view.Begin("Zeus",11);
            var game=view.Session;
            if(game.Population!=12 || game.Units.Length!=28)throw new Exception("Roster or camp count");
            game.OnNotice+=n=>{if(n.kind==Signal.Start)casts++;if(n.kind==Signal.Damage)hits++;};
            if(index==0)return;
            // A repeatable stress setup, with everyone inside the boss arena at
            // level one. Release the normal AI and combat rules immediately.
            var boss=game.Units.Single(u=>u.Kind==Camp.Boss && u.Home.region==index-1);
            for(int i=0;i<game.Population;i++)
            {
                var delta=Quaternion.Euler(0,i*30f,0)*Vector3.left*4.35f;
                var u=game.Units[i];
                ArenaFooting.At(boss.position+ArenaFooting.Flat(delta),out var point);
                if(!NavMesh.SamplePosition(point,out var n,.9f,NavMesh.AllAreas))
                    throw new Exception("No floor "+Places[index]+" "+i);
                u.position=ArenaFooting.Flat(n.position);
                game.Sample(u,false);
            }
            game.Cast(game.Player,1,boss.position);
        }

        static void Tick()
        {
            try
            {
                if(EditorApplication.timeSinceStartup>end)throw new TimeoutException("Population sample timed out");
                if(pauseFrames>0)
                {
                    if(--pauseFrames==0)Debugger(true);
                    return;
                }
                if(captureUpdates>0){ReadBatches();return;}
                if(!EditorApplication.isPlaying || !Application.isPlaying || lastFrame==Time.frameCount)return;
                lastFrame=Time.frameCount;
                if(++settle<8)return;
                if(!view)
                {
                    view=Object.FindAnyObjectByType<PracticeView>();
                    if(view)Init();
                    return;
                }
                if(!view.Running || view.Session.Finished)throw new Exception("Session ended early");
                if(++frame<=Preroll)return;
                int sample=frame-Preroll;
                if(GraphicsSettings.currentRenderPipeline.name!=FrameReview.PipelineName)
                    throw new Exception("Incorrect profile "+GraphicsSettings.currentRenderPipeline.name);
                long Counter(int k)=>probes[k].LastValue;
                long Count(int k)=>probes[k].Count==0?0:probes[k].GetSample(probes[k].Count-1).Count;
                if(Counter(0)<=0 || Counter(1)<=0 || Count(4)<=0)throw new Exception("Missing render counter");
                int active=view.GetComponentsInChildren<Animator>().Length;
                history.Add($"{QualitySettings.names[QualitySettings.GetQualityLevel()]},{GraphicsSettings.currentRenderPipeline.name},"+
                    $"{Places[index]},{sample},{view.Session.Clock.Now:F3},{active},{casts},{hits},"+
                    $"{Counter(0)},{Counter(1)},{Counter(2)},{Counter(3)},{Count(4)},{Counter(5)},{Counter(6)},{Counter(7)},{Counter(8)}");
                if(captureAt>0)
                {
                    if(sample==captureAt)
                    {
                        EditorApplication.isPaused=true;
                        pauseFrames=3;
                    }
                    return;
                }
                if(sample==28 || sample==78)
                {
                    var old=RenderTexture.active;
                    var tex=new Texture2D(Width,Height,TextureFormat.RGB24,false);
                    try
                    {
                        RenderTexture.active=target;
                        tex.ReadPixels(new Rect(0,0,Width,Height),0,0);
                        tex.Apply();
                        File.WriteAllBytes(ArtPipeline.Output($"art/renders/Practice/Populated/{Places[index]}{sample}.png"),tex.EncodeToPNG());
                    }
                    finally{RenderTexture.active=old;Object.DestroyImmediate(tex);}
                }
                if(sample==Frames)
                {
                    Debug.Log($"PRACTICE_PROFILE {Places[index]} {casts} actions, {hits} damage events");
                    Advance();
                }
            }
            catch(Exception e){Debug.LogException(e);Exit(false);}
        }
        static void Exit(bool success)
        {
            if(captureUpdates>0)Debugger(false);
            SessionState.EraseBool(Key);
            EditorApplication.update-=Tick;
            foreach(var probe in probes)probe.Dispose();
            if(view && view.lens)view.lens.targetTexture=null;
            if(target)target.Release();
            Time.captureDeltaTime=0;
            EditorApplication.Exit(success?0:1);
        }
    }
}
