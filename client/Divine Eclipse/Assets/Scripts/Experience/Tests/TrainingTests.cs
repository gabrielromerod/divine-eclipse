using System;
using System.Linq;
using Divine.Combat;
using DivineEclipse.Arena;
using NUnit.Framework;
using UnityEngine;

namespace DivineEclipse.Experience.Tests
{
    public class TrainingTests
    {
        ArenaData data;
        TrainingCourse Load(int step=0)
        {
            data??=JsonUtility.FromJson<ArenaData>(Resources.Load<TextAsset>("Journey/Simulation").text);
            return new TrainingCourse(RuleSet.Read(),data.Map,new FlatSurface(80),data.Tuning,data.Climate,data.Progression,step);
        }
        [Test]public void TrainingHasACaptionAndAudioForEveryAction()
        {
            var course=Load();
            float duration=0;
            foreach(var id in course.Steps)
            {
                string key="voice.training."+id;
                Assert.That(Words.Has(key)&&Words.Has("step."+id)&&Words.Has("do."+id),Is.True,key);
                var file=Resources.Load<AudioClip>("Journey/Audio/training/"+id);
                Assert.That(file,Is.Not.Null,key);duration+=file.length;
            }
            Debug.Log("Total tutorial narration seconds "+duration);
            Assert.That(duration,Is.InRange(320f,455f));
        }
        [Test] public void CannotAdvanceWithoutSolvingOrThreeFailures()
        {
            var course=Load(1);
            course.Next();Assert.That(course.Index,Is.EqualTo(1));
            for(int i=0;i<2;i++){course.Answer(false);course.Skip();Assert.That(course.Satisfied,Is.False);}
            course.Answer(false);Assert.That(course.MaySkip,Is.True);
            course.Skip();course.Next();Assert.That(course.Index,Is.EqualTo(2));
        }
        [Test] public void CompleteCourseAfterRestartAtEachLesson()
        {
            var trial=Load();
            int count=trial.Steps.Length;
            for(int index=0;index<count;index++)
            {
                trial=Load(index);
                if(!trial.Moving)trial.Answer();
                else
                {
                    trial.Answer();Assert.That(trial.Satisfied,Is.False,trial.Key);
                    for(int tick=0;tick<900&&!trial.Satisfied;tick++)
                    {
                        var target=trial.Target;
                        trial.Steer((target-trial.Game.Player.position).Unit);
                        if(trial.RequiredSlot>=0)trial.Cast(trial.RequiredSlot,target,true);
                        trial.Step(1/30f);
                    }
                }
                Assert.That(trial.Satisfied,Is.True,trial.Key+" "+trial.Distance);
                if(trial.Key=="floor")Assert.That(trial.Game.Player.hp,Is.EqualTo(1));
                if(trial.Key=="altar")Assert.That(trial.Ticks,Is.EqualTo(2));
                trial.Next();
            }
            Assert.That(trial.Done,Is.True);
            Assert.That(trial.Net,Is.EqualTo(-580000));
        }
    }
}
