using System.Linq;
using Divine.Combat;
using DivineEclipse.Arena;
using DivineEclipse.Arena.UI;
using NUnit.Framework;
using UnityEngine;

namespace DivineEclipse.Experience.Tests
{
    public sealed class CastPredictionTests
    {
        static ArenaData data;
        static (PracticeSession game,CastPrediction casts) Duel()
        {
            data??=JsonUtility.FromJson<ArenaData>(Resources.Load<TextAsset>("Journey/Simulation").text);
            var sim=new LinkSimulator(data,new LinkSimulator.Options());
            var casts=new CastPrediction(sim.Client){Enabled=true,Lead=.17f,Jitter=.01f,BufferSteps=3};
            casts.Advance(10,default);
            return (sim.Client,casts);
        }
        static string Mirrored(Fighter u)=>string.Join("|",u.ready.Select(r=>r.ToString("R")))+"|"+u.slot+"|"+u.locked+"|"+u.aim.x+","+u.aim.z+
            "|"+u.direction.x+","+u.direction.z+"|"+u.release.ToString("R")+"|"+u.recovery.ToString("R")+"|"+u.revealed.ToString("R")+
            "|"+u.hp+"|"+u.position.x+","+u.position.z;

        [Test] public void APredictedCastNeverWritesToTheMirroredFighter()
        {
            var (game,casts)=Duel();
            string before=Mirrored(game.Player);
            int starts=0,releases=0;
            casts.OnCue+=n=>{if(n.kind==Signal.Start)starts++;else releases++;};
            var aim=game.Units[1].position;
            int id=casts.Begin(0,ref aim,true,1,10,out int target);
            Assert.That(id,Is.GreaterThan(0));
            Assert.That(target,Is.EqualTo(1));
            Assert.That(casts.Posing,Is.True);
            Assert.That(casts.Remaining(0),Is.GreaterThan(.9f));
            for(double t=10;t<11.2;t+=1/60.0)casts.Advance(t,default);
            Assert.That(Mirrored(game.Player),Is.EqualTo(before));
            Assert.That((starts,releases),Is.EqualTo((1,1)));
            Assert.That(game.Player.Busy,Is.False);
        }

        static LinkSimulator Aiming(GroundPoint rival)
        {
            data??=JsonUtility.FromJson<ArenaData>(Resources.Load<TextAsset>("Journey/Simulation").text);
            var sim=new LinkSimulator(data,new LinkSimulator.Options());
            foreach(var game in new[]{sim.Server,sim.Client}){game.Units[0].position=new GroundPoint(0,0);game.Units[1].position=rival;}
            sim.Link.Take(sim.Frame(),10);sim.Link.Settle(10);
            return sim;
        }

        // A quick press picks the nearest rival, as PracticeView does with the key released inside the tap window.
        [Test] public void AQuickKeyIsShownAtOnceAndNamesTheRivalItPicked()
        {
            var sim=Aiming(new GroundPoint(4,0));
            string before=Mirrored(sim.Client.Player);
            var picked=PracticeHud.QuickTarget(sim.Client,1,.1,.2f);
            Assert.That(picked,Is.SameAs(sim.Client.Units[1]));
            sim.Link.Ability(1,picked.position,true,10);
            Assert.That(sim.Link.Casts.Posing,Is.True);
            Assert.That(sim.Link.Casts.Heading.x,Is.EqualTo(1f).Within(.01f));
            Assert.That((sim.Sent.slot,sim.Sent.assist,sim.Sent.target),Is.EqualTo((1,true,1)));
            Assert.That(sim.Sent.id,Is.EqualTo(sim.Link.Casts.LastId));
            Assert.That(Mirrored(sim.Client.Player),Is.EqualTo(before));
        }

        [Test] public void AHeldKeyIsShownTowardTheCursorAndNamesNobody()
        {
            var sim=Aiming(new GroundPoint(4,0));
            Assert.That(PracticeHud.QuickTarget(sim.Client,1,.3,.2f),Is.Null);
            var cursor=new GroundPoint(0,3);
            sim.Link.Ability(1,cursor,false,10);
            Assert.That(sim.Link.Casts.Posing,Is.True);
            Assert.That(sim.Link.Casts.Heading.z,Is.EqualTo(1f).Within(.01f));
            Assert.That((sim.Sent.assist,sim.Sent.target),Is.EqualTo((false,-1)));
            Assert.That(sim.Sent.aim.Distance(cursor),Is.LessThan(.001f));
        }

        [Test] public void ARefusedPressIsNotTimedAgainstTheNextCast()
        {
            data??=JsonUtility.FromJson<ArenaData>(Resources.Load<TextAsset>("Journey/Simulation").text);
            var sim=new LinkSimulator(data,new LinkSimulator.Options());
            var link=sim.Link;
            link.Take(sim.Frame(),10);link.Settle(10);
            var aim=sim.Client.Units[1].position;
            link.Ability(1,aim,true,10);
            var refused=sim.Frame();
            refused.you.castId=link.Casts.LastId;refused.you.castState=(int)CastState.Rejected;
            link.Take(refused,10.2);link.Settle(10.2);
            link.Ability(1,aim,true,10.9);
            link.Shown(new Net.EventRow{kind="Start",unit=0,slot=1},11.1);
            Assert.That(link.ConfirmMs,Is.EqualTo(200f).Within(1f));
        }

        [Test] public void ABufferedCastIsKeptAndARejectedOneIsRolledBack()
        {
            var (game,casts)=Duel();
            int cancelled=0;
            casts.Cancelled+=()=>cancelled++;
            var aim=game.Units[1].position;
            int id=casts.Begin(0,ref aim,true,1,10,out _);
            casts.Advance(10.1,default);
            // Frames that only acknowledge movement carry the older cast id and change nothing.
            casts.Status(id-1,CastState.Started,10.1);
            casts.Status(0,CastState.None,10.1);
            casts.Status(id,CastState.Buffered,10.15);
            Assert.That(casts.Posing,Is.True);
            Assert.That(cancelled,Is.Zero);
            Assert.That(casts.Unanswered,Is.True);
            casts.Status(id,CastState.Rejected,10.2);
            Assert.That(cancelled,Is.EqualTo(1));
            Assert.That(casts.Posing,Is.False);
            Assert.That(casts.Rejected,Is.EqualTo(1));
            // The predicted cooldown is returned: the button shows the server's value again.
            Assert.That(casts.Remaining(0),Is.EqualTo(game.Player.Remaining(0)));
            Assert.That(casts.Timely(0,10.21),Is.True);
        }

        [Test] public void TheServersStartAndReleaseAreAbsorbedOnce()
        {
            var (game,casts)=Duel();
            var aim=game.Units[1].position;
            casts.Begin(0,ref aim,true,1,10,out _);
            for(double t=10;t<10.5;t+=1/60.0)casts.Advance(t,default);
            Assert.That(casts.Absorb(Signal.Start,0,10.2),Is.True);
            Assert.That(casts.Unanswered,Is.False);
            Assert.That(casts.Absorb(Signal.Release,0,10.6),Is.True);
            // A second Start is a different cast and plays normally.
            Assert.That(casts.Absorb(Signal.Start,0,10.7),Is.False);
            Assert.That(casts.Absorb(Signal.Damage,0,10.7),Is.False);
        }

        [Test] public void WithoutAnAnswerOnlyThePredictedCooldownIsReturned()
        {
            var (game,casts)=Duel();
            var aim=game.Units[1].position;
            casts.Begin(1,ref aim,true,-1,10,out _);
            for(double t=10;t<11;t+=1/60.0)casts.Advance(t,default);
            Assert.That(casts.Expired,Is.EqualTo(1));
            Assert.That(casts.Remaining(1),Is.EqualTo(game.Player.Remaining(1)));
            // A Start that arrives after the wait still belongs to the cast already shown.
            Assert.That(casts.Absorb(Signal.Start,1,11.1),Is.True);
        }

        [Test] public void ADisabledPredictionShowsOnlyServerValues()
        {
            var (game,casts)=Duel();
            casts.Enabled=false;
            var aim=game.Units[1].position;
            Assert.That(casts.Begin(0,ref aim,true,1,10,out _),Is.Zero);
            Assert.That(casts.Timely(0,10),Is.True);
            Assert.That(casts.Busy(game.Player),Is.EqualTo(game.Player.Busy));
        }

        [Test] public void InterpolationPlaysEvenMotionFromUnevenSamples()
        {
            var track=new InterpolationBuffer();
            var surface=new FlatSurface(80);
            // A 30 Hz walk sampled at 20 Hz: one step, then two, then one.
            foreach(long step in new long[]{0,1,3,4,6,7,9})track.Add(step,new GroundPoint(step*.2f,0));
            float prior=track.At(.1,surface,true).x;
            for(double time=.11;time<.3;time+=.01)
            {
                float x=track.At(time,surface,true).x;
                Assert.That(x-prior,Is.EqualTo(.06f).Within(.001f));
                prior=x;
            }
            // Past the newest sample it continues for at most 100 ms, then holds.
            Assert.That(track.At(.35,surface,true).x,Is.EqualTo(2.1f).Within(.001f));
            Assert.That(track.At(.9,surface,true).x,Is.EqualTo(2.4f).Within(.001f));
            Assert.That(track.At(.9,surface,false).x,Is.EqualTo(1.8f).Within(.001f));
            track.Add(10,new GroundPoint(30,0));
            Assert.That(track.At(.2,surface,true).x,Is.EqualTo(30f));
        }

        [Test] public void TheDelayFollowsJitterBetweenItsFloorAndCeiling()
        {
            var clock=new NetClock();
            // Frames leave behind two of every three steps: gaps of 33 and 67 ms, each on time.
            double At(int i)=>i*3/2/30.0;
            for(int i=0;i<80;i++)clock.Observe(i*3/2,At(i));
            Assert.That(clock.Delay,Is.InRange(.067f,.075f));
            for(int i=80;i<160;i++)clock.Observe(i*3/2,At(i)+(i%3==0?.02:0));
            Assert.That(clock.Delay,Is.InRange(.085f,.1f));
            for(int i=160;i<240;i++)clock.Observe(i*3/2,At(i)+(i%2==0?.2:0));
            Assert.That(clock.Delay,Is.EqualTo(.1f));
        }
    }
}
