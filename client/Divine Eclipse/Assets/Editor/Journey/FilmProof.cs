using System;
using System.Collections;
using System.Collections.Generic;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        IEnumerator FilmPass()
        {
            bool check=kind.StartsWith("cinema",StringComparison.Ordinal);
            UI.Projection=!check;
            App.Boot(true).GetAwaiter().GetResult();
            ExpectPage(Page.Intro);
            var eof=new WaitForEndOfFrame();
            if(check)yield return Shot("Intro-loading",3);
            int limit=1500;
            while((!host.CutReady||string.IsNullOrEmpty(host.Prologue.Shot))&&--limit>0)yield return eof;
            Expect(limit>0,"No active Timeline shot. "+App.Flow.Here+" "+App.Flow.Message);
            if(check)
            {
                yield return IntroControls();yield break;
            }
            var replay=host.Prologue;
            var captions=new HashSet<string>();
            var names=new HashSet<string>();
            int previous=0;
            Log("actors "+replay.Actors);
            Expect(replay.Actors==16,"Missing cast");
            while(App.Flow.Here==Page.Intro&&frames<90*fps)
            {
                if(replay.Shots!=previous)
                {
                    previous=replay.Shots;names.Add(replay.Shot);
                    Log($"camera {frames} {replay.Shot} {UI.FilmTime:F3}");
                }
                if(!string.IsNullOrEmpty(UI.FilmCaption))
                {
                    var label=UI.Root.Q<Label>("film-subtitle");
                    Expect(label.text==Arena.Words.T("voice.intro."+UI.FilmCaption),"Subtitle mismatch");
                    captions.Add(UI.FilmCaption);
                }
                if(movie)WriteFrame();
                else
                {
                    if(frames%(fps/2)==3)Picture($"review-{frames:D4}");
                    frames++;
                }
                yield return eof;
            }
            ExpectPage(Page.Title);
            Log($"duration {frames} frames {fps} fps · {names.Count} unique shots · {captions.Count} subtitles");
            Expect(captions.Count==16&&names.Count==26,"Sequence incomplete");
            Expect(Math.Abs(frames-80*fps)<=1,"Unexpected duration");
        }
        IEnumerator IntroControls()
        {
            var skip=UI.Root.Q<Button>("intro.skip");
            Expect(!skip.enabledInHierarchy,"Early skip active");
            UI.Back();ExpectPage(Page.Intro);
            yield return Shot("Intro-locked",18);
            Expect(!skip.enabledInHierarchy,"Early skip at "+UI.FilmTime);
            yield return WaitFor(()=>UI.FilmTime>=3,"unlock intro",35);
            Expect(skip.enabledInHierarchy,"Skip failed to unlock");
            Log($"skip enabled {UI.FilmTime:F2}");
            yield return Shot("Intro-ready",22);
            Submit("intro.skip");yield return Shot("Title-ready",5);ExpectPage(Page.Title);
            Expect(!host.CutReady&&!host.Narrator.isPlaying,"Skipped prologue still active");
            Submit("go.settings");yield return Frames(4);
            Submit("go.replay");
            yield return WaitFor(()=>host.CutReady&&UI.FilmTime>12.8f,"settings replay");
            yield return Shot("Intro-council");
            yield return WaitFor(()=>UI.FilmTime>46.75f,"Inca champion",420);
            yield return Shot("Intro-replay");
            UI.Back();yield return Frames(4);ExpectPage(Page.Settings);
            Expect(!host.CutReady,"Second director leaked");
            Log("first launch / early skip blocked / skip / Settings replay / return");
        }
    }
}
