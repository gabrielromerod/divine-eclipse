using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    // Manual Editor regression only. Drive the existing training controls and wait for real updates.
    // Keep this out of player assemblies. Do not change positions, time scale or any player preferences.
    public sealed class TrialReview
    {
        [Serializable] public class Reading
        {
            public string check,stage;
            public bool carrying;
            public float remaining;
            public Vector3 position;
        }
        [Serializable] public class TrialResult
        {
            public string unity,scene;
            public List<Reading> readings=new List<Reading>();
            public bool bestUnchanged;
            public int pausedFrames;
        }

        const string Key="training.sun.bestSeconds";
        const string FileName=ArtPipeline.ProofFolder+"TrainingRegression.json";
        const string StatusKey="DivineEclipse.Art.TrialReview";
        readonly TrialResult result=new TrialResult();
        SunTrial trial;
        Vector3 origin,paused;
        int step,lastFrame=-1;
        float personalBest,remaining;
        double start;

        public static string Status()=>SessionState.GetString(StatusKey,"Idle");
        public static string Begin()
        {
            ArtPipeline.Require(Application.isPlaying && SceneManager.GetActiveScene().path==ArtPipeline.TrialPath,
                "enter SunTrial Play Mode and wait for the title");
            var run=new TrialReview();
            run.trial=Object.FindAnyObjectByType<SunTrial>();
            ArtPipeline.Require(run.trial && run.trial.State==SunTrial.Stage.Title,"start at the title");
            run.personalBest=PlayerPrefs.GetFloat(Key);
            run.origin=run.trial.inti.position;
            run.result.unity=Application.unityVersion;
            run.result.scene=SceneManager.GetActiveScene().path;
            run.start=EditorApplication.timeSinceStartup;
            run.Note("Title");
            run.trial.Advance();
            run.Note("Start");
            run.trial.MoveTo(run.trial.gem.position);
            EditorApplication.update+=run.Observe;
            return Status();
        }
        void Note(string check)
        {
            result.readings.Add(new Reading{check=check,stage=trial.State.ToString(),carrying=trial.Carrying,
                remaining=trial.Remaining,position=trial.inti.position});
            SessionState.SetString(StatusKey,check);
        }

        void Observe()
        {
            try
            {
                ArtPipeline.Require(Application.isPlaying && trial,"training session ended");
                ArtPipeline.Require(EditorApplication.timeSinceStartup-start<60,"timed out during "+Status());
                if(Time.frameCount==lastFrame)return;
                lastFrame=Time.frameCount;
                switch(step)
                {
                    case 0:
                        if(Vector3.Distance(trial.inti.position,origin)<.65f)return;
                        Note("Movement");
                        var pause=trial.GetComponent<UIDocument>().rootVisualElement.Q<Button>("pause");
                        using(var submit=NavigationSubmitEvent.GetPooled())
                        {
                            submit.target=pause;
                            pause.SendEvent(submit);
                        }
                        step++;break;
                    case 1:
                        if(trial.State!=SunTrial.Stage.Paused)return;
                        paused=trial.inti.position;remaining=trial.Remaining;
                        Note("Pause");step++;break;
                    case 2:
                        ArtPipeline.Require(trial.State==SunTrial.Stage.Paused && trial.inti.position==paused &&
                            trial.Remaining==remaining,"movement or countdown while paused");
                        if(++result.pausedFrames<18)return;
                        Note("Held");
                        trial.Advance();
                        trial.MoveTo(trial.gem.position);
                        Note("Resume");step++;break;
                    case 3:
                        ArtPipeline.Require(trial.State==SunTrial.Stage.Run,"missed pickup");
                        if(!trial.Carrying)return;
                        Note("Pickup");step++;break;
                    case 4:
                        // Do not race an existing training record during a visual regression.
                        if(SunTrial.Duration-trial.Remaining<Mathf.Max(8.25f,personalBest+.3f))return;
                        trial.MoveTo(trial.gate.position);
                        step++;break;
                    case 5:
                        ArtPipeline.Require(trial.State!=SunTrial.Stage.Lost,"missed delivery");
                        if(trial.State!=SunTrial.Stage.Won)return;
                        Note("Delivery");
                        trial.Advance();
                        CheckReset("Restart");step++;break;
                    case 6:
                        if(trial.State!=SunTrial.Stage.Lost)return;
                        ArtPipeline.Require(trial.Remaining==0 && !trial.Carrying,"incorrect timeout");
                        Note("Timeout");
                        trial.Advance();
                        CheckReset("Retry");
                        result.bestUnchanged=PlayerPrefs.GetFloat(Key)==personalBest;
                        File.WriteAllText(ArtPipeline.Output(FileName),JsonUtility.ToJson(result,true)+"\n");
                        ArtPipeline.Record("Integration · SunTrial","Exercised in Play Mode",FileName);
                        Finish("Passed · "+result.readings.Count+" readings");
                        break;
                }
            }
            catch(Exception e){Finish("Failed · "+e.Message);}
        }
        void CheckReset(string label)
        {
            ArtPipeline.Require(trial.State==SunTrial.Stage.Run && !trial.Carrying &&
                trial.Remaining==SunTrial.Duration && trial.inti.position==origin,label);
            Note(label);
        }
        void Finish(string message)
        {
            EditorApplication.update-=Observe;
            SessionState.SetString(StatusKey,message);
        }
    }
}
