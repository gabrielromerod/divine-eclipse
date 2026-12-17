using System;
using System.Collections.Generic;
using DivineEclipse.Arena;
using DivineEclipse.Experience;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace DivineEclipse.Menu
{
    // Everything here belongs to the additive arena. Closing or skipping
    // releases the director, render resources and the scene in that order.
    public sealed partial class PrologueStage:MonoBehaviour
    {
        PlayableDirector director;
        JourneySurface ui;
        Camera lens;
        PracticeView view;
        Action<string> speak;
        Action<string,float> accent;
        readonly HashSet<PrologueClip> heard=new();
        Light sun;
        Material filmSky,originalSky;
        float time,previousTime,delta;
        public string Shot {get;private set;}
        public int Shots {get;private set;}
        public int Lines {get;private set;}
        public int Actors=>cast.Count;
        public void Compose(PracticeView arena,JourneySurface panel,TimelineAsset reel,
            Action<string> line,Action<string,float> strike)
        {
            view=arena;ui=panel;speak=line;accent=strike;
            lens=view.lens;
            lens.orthographic=false;lens.nearClipPlane=.065f;lens.farClipPlane=330;
            lens.clearFlags=CameraClearFlags.Skybox;
            sun=RenderSettings.sun;
            originalSky=RenderSettings.skybox;
            filmSky=new Material(Resources.Load<Shader>("Journey/PrologueSky"));
            RenderSettings.skybox=filmSky;
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;
            RenderSettings.fogDensity=.012f;
            lights=new Ribbons(transform,lens);
            MakeLens();PrepareCast();
            director=gameObject.AddComponent<PlayableDirector>();
            director.playOnAwake=false;
            director.timeUpdateMode=DirectorUpdateMode.Manual;
            director.extrapolationMode=DirectorWrapMode.Hold;
            director.playableAsset=reel;
            foreach(var track in reel.GetOutputTracks())director.SetGenericBinding(track,this);
            director.RebuildGraph();
        }
        public void Project(double at)
        {
            time=(float)at;
            delta=Mathf.Clamp(time-previousTime,0,.1f);
            previousTime=time;
            ui.FilmCaption=null;ui.FilmRealm=null;ui.RealmOpacity=0;
            director.time=at;
            director.Evaluate();
        }
        public void Paint(PrologueClip clip,float local,float duration)
        {
            switch(clip.kind)
            {
                case CueKind.Voice:
                    ui.FilmCaption=clip.key;
                    if(heard.Add(clip)){speak("intro/"+clip.key);Lines++;}
                    break;
                case CueKind.Accent:
                    if(heard.Add(clip))accent(clip.key,clip.gain);
                    break;
                case CueKind.Camera:
                    bool entry=Shot!=clip.key;
                    if(entry){Shots++;Shot=clip.key;}
                    lights.Begin();
                    Photograph(clip.key,local,Mathf.Clamp01(local/Mathf.Max(.01f,duration)),entry);
                    lights.End();
                    break;
            }
        }
        public void Disarm()
        {
            if(director){director.Stop();director.playableAsset=null;director=null;}
            RemoveLens();CloseCast();lights?.Dispose();lights=null;
            if(filmSky)
            {
                if(RenderSettings.skybox==filmSky)RenderSettings.skybox=originalSky;
                Destroy(filmSky);filmSky=null;
            }
            if(gameObject.activeSelf)gameObject.SetActive(false);
        }
        #if UNITY_EDITOR
        public void Rehearse(int id,Vector3 centre,float angle)
        {
            Vector3[] axes={Vector3.back,Vector3.right,Vector3.left,Vector3.forward};
            approach[id]=Quaternion.Euler(0,angle,0)*axes[id];courtyards[id]=centre;
        }
#endif
        void OnDestroy()
        {
            RemoveLens();CloseCast();lights?.Dispose();
            if(filmSky)Destroy(filmSky);
        }
    }
}
