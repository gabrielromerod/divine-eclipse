using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Experience;
using DivineEclipse.Arena;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        int startQuality;
        UnityEngine.Rendering.RenderPipelineAsset beforePipeline;
        void PlayEntry()
        {
            App.PreviewStake(3000000);App.Join(true).GetAwaiter().GetResult();
            App.OpenDraft().GetAwaiter().GetResult();App.Choose("Zeus").GetAwaiter().GetResult();
            App.Pay().GetAwaiter().GetResult();Expect(App.Paid,"No payment");
        }
        IEnumerator Loading()
        {
            bool benchmark=kind=="loading";
            if(benchmark)
            {
                beforePipeline=QualitySettings.renderPipeline;
                host.Options.quality="Mobile";host.Options.Apply();
                QualitySettings.vSyncCount=0;
                Application.targetFrameRate=-1;
            }
            var eof=new WaitForEndOfFrame();
            App.OpenWallet().GetAwaiter().GetResult();App.Grant().GetAwaiter().GetResult();
            double before=Time.realtimeSinceStartupAsDouble;
            App.OpenStake();
            var warm=new List<string>{"frame,elapsedMs,frameMs,assetProgress"};
            double prior=before;
            for(int i=0;i<4000&&!host.Staged;i++)
            {
                yield return eof;
                double t=Time.realtimeSinceStartupAsDouble;
                warm.Add(FormattableString.Invariant($"{i},{(t-before)*1000:F3},{(t-prior)*1000:F3},{UI.LoadPortion:F4}"));
                prior=t;
            }
            Expect(host.Staged,"Arena did not preload");
            File.WriteAllLines(Folder+"/preload.csv",warm);
            PlayEntry();
            for(int i=0;i<5;i++)yield return eof;
            double previous=Time.realtimeSinceStartupAsDouble;
            double start=previous;
            var times=new List<double>();
            var pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
            if(benchmark)Expect(pipeline.name=="Mobile_RPAsset","Wrong pipeline "+pipeline.name);
            Log($"quality {pipeline.name}  Editor {Application.unityVersion}  {SystemInfo.graphicsDeviceName}");
            App.EnterArena();
            float last=-1;
            var rows=new List<string>{"frame,elapsedMs,frameMs,assetProgress,streamReady,arenaReady,actorsReady,actorsTotal"};
            for(int i=0;i<4000&&App.Flow.Here==Page.Loading;i++)
            {
                yield return eof;
                double now=Time.realtimeSinceStartupAsDouble;
                double dt=(now-previous)*1000;previous=now;
                times.Add(dt);
                var fraction=UI.LoadPortion;
                rows.Add(FormattableString.Invariant($"{i},{(now-start)*1000:F3},{dt:F3},{fraction:F4},{App.StreamReady},{UI.ArenaReady},{UI.Placed},{UI.FieldTotal}"));
                if(!benchmark&&((i==2)||(UI.Placed>0&&UI.Placed==UI.FieldTotal/2)))Picture(i==2?"start":"assets");
                Expect(fraction>=last,"Asset load reversed");last=fraction;
            }
            File.WriteAllLines(Folder+"/frames.csv",rows);
            times.Sort();
            Log($"frames {times.Count} mean {times.Average():F2} p50 {times[times.Count/2]:F2} p95 {times[(int)(times.Count*.95)]:F2} max {times.Last():F2} ms");
            Expect(App.Flow.Here==Page.Match&&View&&View.Running,"Failed to enter field");
            for(int i=0;i<6;i++){wall+=34;yield return eof;}
            Picture("field");
        }
    }
}
