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
        [Test]public void AltarPaysOnlyAfterEachCompleteIntervalAndPausesOffSite()
        {
            var lesson=Load(Array.IndexOf(Load().Steps,"altar"));
            void Ticks(int count){for(int i=0;i<count;i++)lesson.Step(1/30f);}
            var outside=lesson.Game.Player.position;
            Assert.That(lesson.Distance,Is.GreaterThan(lesson.GoalRadius));
            lesson.Game.Player.position=lesson.Target;
            Ticks(449);Assert.That(lesson.Ticks,Is.Zero);
            lesson.Game.Player.position=outside;
            Ticks(31);Assert.That(lesson.Ticks,Is.Zero);
            lesson.Game.Player.position=lesson.Target;
            Ticks(1);Assert.That(lesson.Ticks,Is.EqualTo(1));
            Ticks(449);Assert.That(lesson.Satisfied,Is.False);
            Ticks(1);Assert.That(lesson.Ticks,Is.EqualTo(2));Assert.That(lesson.Satisfied,Is.True);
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
                    int limit=900+(trial.Key=="altar"?2*trial.Rules.altarSeconds*30:0);
                    for(int tick=0;tick<limit&&!trial.Satisfied;tick++)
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
