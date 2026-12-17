using System;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Timeline;

namespace DivineEclipse.Menu
{
    public sealed partial class MenuController
    {
        public PrologueStage Prologue {get;private set;}
        public bool CutReady=>Prologue&&Prologue.gameObject.activeInHierarchy;
        double cursor;
        bool wasStopped;
        partial void StartIntro()
        {
            cursor=0;wasStopped=false;
            ScreenUI.SkipPrologue=()=>{if(ScreenUI.CanSkip)CompleteFilm();};
        }
        partial void DisplayIntro()
        {
            ArenaView.enabled=false;
            ArenaView.hud.Root.style.display=UnityEngine.UIElements.DisplayStyle.None;
            ArenaView.boundary.Hide();
            var set=new GameObject("DE_TheFirstEclipse");
            set.transform.SetParent(ArenaView.transform,false);
            Prologue=set.AddComponent<PrologueStage>();
            var reel=Resources.Load<TimelineAsset>("Journey/TheFirstEclipse");
            if(!reel)throw new InvalidOperationException("SCENE_UNAVAILABLE");
            Prologue.Compose(ArenaView,ScreenUI,reel,Speak,Sound);
            ScreenUI.FilmLength=(float)reel.duration;
            ScreenUI.FilmTime=0;
            ScreenUI.FilmBlack=1;
            ScreenUI.Redraw();
#if UNITY_WEBGL && !UNITY_EDITOR
            foreach(var track in reel.GetOutputTracks())
            foreach(var slot in track.GetClips())
                if(slot.asset is PrologueClip cue && cue.kind==CueKind.Voice)WarmClip(cue.recording);
            if(music.clip.loadState!=AudioDataLoadState.Loaded)return;
#endif
            music.Stop();music.time=0;music.Play();
        }
        partial void StepIntro(float dt)
        {
            if(!Prologue)return;
#if UNITY_WEBGL && !UNITY_EDITOR
            if(waitingForLine)return;
#endif
            if(ScreenUI.Modal)
            {
                if(!wasStopped){wasStopped=true;music.Pause();fx.Pause();}
                return;
            }
            if(wasStopped){wasStopped=false;music.UnPause();fx.UnPause();}
            if(ScreenUI.CanSkip&&(Keyboard.current?.spaceKey.wasPressedThisFrame==true||
                Gamepad.current?.startButton.wasPressedThisFrame==true))
            {
                CompleteFilm();return;
            }
            if(cursor>=ScreenUI.FilmLength-.00001f){CompleteFilm();return;}
            var seconds=(float)cursor;
            ScreenUI.FilmTime=seconds;
            Prologue.Project(cursor);
            cursor+=Math.Max(0,dt);
        }
        void CompleteFilm()
        {
            if(!Sandbox)
            {
                Options.introSeen=true;
                Options.Save();
            }
            App.IntroDone();
        }
        partial void StopIntro()
        {
            if(Prologue)Prologue.Disarm();
            Prologue=null;
            ScreenUI.FilmLength=ScreenUI.FilmTime=0;
            ScreenUI.FilmRealm=ScreenUI.FilmCaption=null;
            ScreenUI.SkipPrologue=null;
            if(music&&wasStopped){music.UnPause();fx.UnPause();}
        }
    }
}
