using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Inspect the actual practice camera at its two play distances. The character,
// contact tint, surrounding lightmaps and camera remain present in both frames.
// Disable just the visible character's shadow in the control render.
public sealed class PracticeShadows
{
    readonly PracticeView view = Object.FindAnyObjectByType<PracticeView>();
    readonly List<string> result = new List<string>{
        "actor,location,x,z,pipeline,zoom,casters,changedPx,peakRGBSum,meanRGBSum,restoredDeltaPx"};
    const int Width=1280, Height=720;
    const string Root="art/renders/Presentation/Distance/";
    const string Table="art/evidence/Presentation/GameplayShadows.csv";
    public static string Run()
    {
        var test = new PracticeShadows();
        if(!Application.isPlaying || !test.view || test.view.Running)throw new Exception("Start at selection");
        test.view.StartCoroutine(test.Review());
        return "Testing live shadow contrast";
    }
    Color32[] Capture(string image)
    {
        var pixels=ArtPipeline.Read(view.lens,Width,Height);
        try
        {
            if(image!=null)File.WriteAllBytes(ArtPipeline.Output(Root+image+".png"),pixels.EncodeToPNG());
            return pixels.GetPixels32();
        }
        finally{Object.Destroy(pixels);}
    }

    void Compare(string god,string site,GroundPoint q)
    {
        var actor=view.GetComponentsInChildren<Animator>().Single(a=>
            a.GetComponentInParent<PoseFooting>()?.name=="DE_"+god+"_0");
        var skins=actor.GetComponentsInChildren<SkinnedMeshRenderer>();
        var skin=skins.Single(s=>s.enabled && s.shadowCastingMode==ShadowCastingMode.On);
        var key=god+"_"+site;
        Capture(null);
        Color32[] on=Capture(key);
        Color32[] off;
        try
        {
            skin.shadowCastingMode=ShadowCastingMode.Off;
            off=Capture(key+"_Control");
        }
        finally{skin.shadowCastingMode=ShadowCastingMode.On;}
        Color32[] repeat=Capture(null);
        int changed=0,peak=0,restored=0;
        long sum=0;
        int Difference(Color32 a, Color32 b)=>a.r+a.g+a.b-b.r-b.g-b.b;
        for(int i=0;i<on.Length;i++)
        {
            int delta=Difference(off[i],on[i]);
            if(delta>36){changed++;sum+=delta;peak=Math.Max(delta,peak);}
            if(Math.Abs(Difference(repeat[i],on[i]))>36)restored++;
        }
        result.Add($"{god},{site},{q.x:F2},{q.z:F2},{GraphicsSettings.currentRenderPipeline.name},"+
            $"{view.lens.orthographicSize:F2},1,{changed},{peak},{(float)sum/Math.Max(changed,1):F1},{restored}");
        File.WriteAllLines(ArtPipeline.Output(Table),result);
    }
    IEnumerator Review()
    {
        var step=Time.captureDeltaTime;
        try
        {
            Time.captureDeltaTime=1f/60;
            foreach(var god in new[]{"Athena","Raijin"})
            {
                view.Begin(god,3);
                var session=view.Session;
                foreach(var other in session.Units.Skip(1))other.Brain.think=other.recovery=other.rootEnd=999;
                foreach(var site in new[]{("Court",8f,-11f),("Road",9f,-35.8f),("Meadow",13.8f,32.4f)})
                {
                    var q=new GroundPoint(site.Item2,site.Item3);
                    session.Player.position=q;
                    session.Sample(session.Player,false);
                    for(int j=0;j<92;j++)yield return null;
                    Compare(god,site.Item1,q);
                }
                view.Choose();
                yield return null;
            }
        }
        finally
        {
            if(view.Running)view.Choose();
            Time.captureDeltaTime=step;
        }
    }
}
