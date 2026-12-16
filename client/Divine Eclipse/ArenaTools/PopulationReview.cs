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
            "Dynamic Batches Count","Instanced Batches Count"};
        static readonly List<string> history=new List<string>{
            "tier,pipeline,location,sample,seconds,activeModels,starts,damageEvents,triangles,draws,setPass,srpDraws,srpFlushes,staticBatches,dynamicBatches,instancedBatches"};
        static readonly List<ProfilerRecorder> probes=new List<ProfilerRecorder>();
        static int index=-1,frame,lastFrame=-1,casts,hits,settle;
        static PracticeView view;
        static RenderTexture target;
        static double end;

        public static void Measure()
        {
            if(!Application.isBatchMode || Application.isPlaying)throw new InvalidOperationException("Isolated batch Editor only");
            EditorSceneManager.OpenScene(ArtPipeline.ArenaPath);
            QualitySettings.SetQualityLevel(Array.IndexOf(QualitySettings.names,"Mobile"),true);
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
            int mobile=Array.IndexOf(QualitySettings.names,"Mobile");
            if(mobile>=0)QualitySettings.SetQualityLevel(mobile,true);
            // Standalone excludes the Mobile tier. Set only the pipeline for this
            // disposable Play Mode run, keeping the actual desktop tier in the CSV.
            if(GraphicsSettings.currentRenderPipeline.name!="Mobile_RPAsset")
                QualitySettings.renderPipeline=AssetDatabase.LoadAssetAtPath<RenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            Debug.Log("PRACTICE_PROFILE tier "+QualitySettings.names[QualitySettings.GetQualityLevel()]+
                " pipeline "+GraphicsSettings.currentRenderPipeline.name);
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
                File.WriteAllLines(ArtPipeline.Output(ArtPipeline.ProofFolder+"Populated.csv"),history);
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
                if(GraphicsSettings.currentRenderPipeline.name!="Mobile_RPAsset")
                    throw new Exception("Incorrect profile "+GraphicsSettings.currentRenderPipeline.name);
                long Counter(int k)=>probes[k].LastValue;
                long Count(int k)=>probes[k].Count==0?0:probes[k].GetSample(probes[k].Count-1).Count;
                if(Counter(0)<=0 || Counter(1)<=0 || Count(4)<=0)throw new Exception("Missing render counter");
                int active=view.GetComponentsInChildren<Animator>().Length;
                history.Add($"{QualitySettings.names[QualitySettings.GetQualityLevel()]},{GraphicsSettings.currentRenderPipeline.name},"+
                    $"{Places[index]},{sample},{view.Session.Clock.Now:F3},{active},{casts},{hits},"+
                    $"{Counter(0)},{Counter(1)},{Counter(2)},{Counter(3)},{Count(4)},{Counter(5)},{Counter(6)},{Counter(7)}");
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
