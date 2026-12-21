using System;
using System.Collections.Generic;
using DivineEclipse.Arena;
using DivineEclipse.Experience;
using UnityEngine;

namespace DivineEclipse.Menu
{
    public sealed partial class MenuController
    {
        readonly Dictionary<string,AudioClip> cues=new Dictionary<string,AudioClip>();
        AudioSource music,fx;
        public event Action<string,float> Played;
        PracticeSession heard;
        partial void CreateScore()
        {
            fx=Speaker();music=Speaker();
            music.clip=Resources.Load<AudioClip>("Journey/Audio/Score");
            music.loop=true;
            foreach(string name in new[]{"Touch","Chime","Rise","Cast","Impact"})
                cues.Add(name,Resources.Load<AudioClip>("Journey/Audio/"+name));
            Volume();
#if UNITY_WEBGL && !UNITY_EDITOR
            StartCoroutine(StartWebMusic());
#else
            music.Play();
#endif
        }
        void Volume()
        {
            if(!music)return;
            music.volume=Options.music*(App?.Flow.Here switch{Page.Tutorial=>.22f,Page.Intro=>.31f,
                Page.Match or Page.Practice=>.22f,_=>.38f});
            Narrator.volume=Options.voice;fx.volume=Options.sfx;
            if(ArenaView&&ArenaView.Storm!=null)ArenaView.Storm.Gain=Options.sfx;
        }
        void Sound(string cue,float gain=1)
        {
            if(!fx||!cues.TryGetValue(cue,out var clip)||!clip)return;
            fx.PlayOneShot(clip,gain);
            Played?.Invoke(cue,Options.sfx*gain);
        }
        partial void WireSound()
        {
            ScreenUI.Sound+=()=>Sound("Touch",.6f);
            ScreenUI.Setting+=key=>Volume();
            ScreenUI.Opened+=p=>{
                Volume();
                if(p==Page.Victory||p==Page.Home)Sound("Rise",.8f);
                if(p==Page.Defeat||p==Page.Eliminated)Sound("Impact");
            };
            Volume();
        }
        void ListenToArena()
        {
            var current=ArenaView?ArenaView.Session:null;
            if(current==heard)return;
            if(heard!=null)heard.OnNotice-=Listen;
            heard=current;
            if(heard!=null)heard.OnNotice+=Listen;
            // A predicted release sounds when the local windup ends. The server's copy of it is not replayed.
            if(ArenaView){ArenaView.Predicted-=Listen;ArenaView.Predicted+=Listen;}
            Volume();
        }
        int damageFrame=-1;
        void Listen(Notice n)
        {
            if(n.subject!=0)return;
            if(n.kind==Signal.Release)Sound("Cast",n.slot>0?.75f:.42f);
            if(n.kind==Signal.Damage&&n.amount>4&&damageFrame!=Time.frameCount)
            {
                damageFrame=Time.frameCount;
                Sound("Impact",.4f);
            }
            if(n.kind==Signal.Level||n.kind==Signal.Buff||n.kind==Signal.Blessing)Sound("Chime",.58f);
        }
    }
}
