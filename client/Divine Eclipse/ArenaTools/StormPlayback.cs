using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Art;
using DivineEclipse.Arena;
using DivineEclipse.Visuals;
using UnityEngine;
using Object=UnityEngine.Object;

// Run from selection. Use the ordinary Update and LateUpdate loop and a real
// AudioSource. The editor-only fixture positions the subject on either side.
public sealed class StormPlayback
{
    const string LogPath="art/evidence/Presentation/StormPlayback.txt";
    readonly List<string> lines=new List<string>();
    int errors;
    PracticeView view;
    public static string Run()
    {
        var test=new StormPlayback{view=Object.FindAnyObjectByType<PracticeView>()};
        if(!Application.isPlaying || !test.view || test.view.Running)throw new Exception("Start at selection");
        test.view.StartCoroutine(test.Checks());
        return "Observing practice";
    }
    void Test(bool pass,string label)
    {
        if(!pass)errors++;
        lines.Add((pass?"PASS ":"FAIL ")+label);
        File.WriteAllLines(ArtPipeline.Output(LogPath),lines);
    }
    void Capture(string name)
    {
        string path=ArtPipeline.Output("art/renders/Presentation/Storm/Play"+name+".png");
        var pixels=ArtPipeline.Read(view.lens,1536,864);
        try{File.WriteAllBytes(path,pixels.EncodeToPNG());}
        finally{Object.Destroy(pixels);}
    }
    IEnumerator Checks()
    {
        float before=Time.captureDeltaTime;
        try
        {
            Time.captureDeltaTime=1f/60;
            view.Begin("Athena",3);
            var game=view.Session;
            foreach(var f in game.Units.Skip(1))f.Brain.think=f.rootEnd=f.recovery=555;
            void Set(GroundPoint q){game.Player.position=q;game.Sample(game.Player,false);}
            var shelter=new GroundPoint(13.8f,32.4f);
            var zone=new GroundPoint(12.86f,33.09f);
            Set(shelter);
            for(int j=0;j<95;j++)yield return null;
            Test(game.Player.ground.trail && game.Player.ground.charged && view.Storm.State(0)==OlympusStorm.Phase.Clear,
                "Standing on trail in charged area");
            Test(Object.FindObjectsByType<AudioListener>().Count(a=>a.isActiveAndEnabled)==1 && view.lens.GetComponent<AudioListener>(),
                "One active camera listener");
            Capture("Trail");
            float hp=game.Player.hp;
            Set(zone);
            var storm=view.Storm;
            bool flash=false,hit=false,sparks=false;
            int sounds=storm.ThunderCount;
            for(int j=0;j<57;j++)
            {
                yield return null;
                var phase=storm.State(0);
                if(!flash && phase==OlympusStorm.Phase.Telegraph){flash=true;Capture("Flash");}
                if(!hit && phase==OlympusStorm.Phase.Contact)
                {
                    hit=true;Capture("Contact");
                    ScreenCapture.CaptureScreenshot(ArtPipeline.Output("art/renders/Presentation/Storm/PlayHUD.png"));
                    yield return null;
                    var source=view.GetComponentsInChildren<AudioSource>().FirstOrDefault(s=>s.clip && s.clip.name=="Olympus thunder");
                    Test(source && source.clip.samples==24000 && source.clip.channels==1 && source.isPlaying,
                        "Thunder playback, 24 kHz mono, audio device rate "+AudioSettings.outputSampleRate);
                    var tick=game.Clock.Ticks;
                    view.SetPause(true);
                    for(int k=0;k<12;k++)yield return null;
                    Test(storm.ThunderCount==sounds+1 && game.Clock.Ticks==tick && source && !source.isPlaying,"Freeze clock and thunder at "+tick);
                    view.SetPause(false);
                }
                if(!sparks && phase==OlympusStorm.Phase.Sparks){sparks=true;Capture("Sparks");}
            }
            Test(flash && hit && sparks && storm.ThunderCount==sounds+1,"One warning, contact, sparks and thunder in the first second");
            float after=game.Player.hp;
            Test(after<hp && after>1,"HP fell while exposed from "+hp+" to "+after);
            Set(shelter);
            for(int k=0;k<78;k++)yield return null;
            Test(game.Player.hp==after && storm.State(0)==OlympusStorm.Phase.Clear && storm.ThunderCount==sounds+1,"Return to trail ends exposure");
            view.Choose();
            yield return null;yield return null;
            Test(!view.GetComponentsInChildren<AudioSource>().Any(x=>x.clip && x.clip.name=="Olympus thunder"),"No audio source after leaving practice");
            view.Begin("Horus",3);
            yield return null;yield return null;
            Test(view.Storm.ThunderCount==0 && view.Storm.State(0)==OlympusStorm.Phase.Clear,"Restart clear");
            lines.Add("Finished with "+errors+" failures");
            File.WriteAllLines(ArtPipeline.Output(LogPath),lines);
        }
        finally
        {
            Time.captureDeltaTime=before;
            if(view.Running)view.Choose();
        }
    }
}
