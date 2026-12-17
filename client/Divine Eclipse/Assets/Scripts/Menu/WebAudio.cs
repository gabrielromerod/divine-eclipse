#if UNITY_WEBGL && !UNITY_EDITOR
using System.Collections;
using DivineEclipse.Experience;
using UnityEngine;

namespace DivineEclipse.Menu
{
    public sealed partial class MenuController
    {
        // Web Audio decodes asynchronously, even for local clips. Reading
        // length or metadata in the frame that requested it can return zero.
        int speechGeneration;
        bool waitingForLine;
        AudioClip nextLine;

        static void WarmClip(AudioClip clip)
        {
            if(clip && clip.loadState==AudioDataLoadState.Unloaded) clip.LoadAudioData();
        }
        static IEnumerator AwaitClip(AudioClip clip)
        {
            WarmClip(clip);
            while(clip && clip.loadState==AudioDataLoadState.Loading) yield return null;
        }
        IEnumerator StartWebMusic()
        {
            foreach(var cue in cues.Values) WarmClip(cue);
            yield return AwaitClip(music.clip);
            if(music && music.clip.loadState==AudioDataLoadState.Loaded && !music.isPlaying) music.Play();
        }
        IEnumerator StartWebVoice(string path,AudioClip clip,int generation)
        {
            waitingForLine=true;
            if(clip.loadState!=AudioDataLoadState.Loaded) yield return AwaitClip(clip);
            if(generation!=speechGeneration || !inArena || !Narrator) yield break;
            waitingForLine=false;
            if(!clip || clip.loadState!=AudioDataLoadState.Loaded)
            {
                App.Flow.Show(PanelState.Error,"NO_FILE");
                yield break;
            }
            PlayLine(path,clip);
            if(suspended)Narrator.Pause();
            // Hold only the next tutorial line, so we don't decode the full
            // six-minute course on a phone when arriving at the first step.
            int next=(Course?.Index??-1)+1;
            nextLine=Course!=null && next<Course.Steps.Length
                ? Resources.Load<AudioClip>("Journey/Audio/training/"+Course.Steps[next]) : null;
            WarmClip(nextLine);
        }
        void CancelWebVoice()
        {
            speechGeneration++;
            waitingForLine=false;
            nextLine=null;
        }
    }
}
#endif
