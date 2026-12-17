using System;
using System.Collections;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Experience;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        DemoPlayback Demo=>host.Presenter;
        IEnumerator WaitFor(Func<bool> condition,string description,int count=1200)
        {
            // Live requests and the funding countdown use wall time. An uncapped
            // editor can render the entire frame allowance before a poll is due.
            if(kind=="live-check")
            {
                double deadline=UnityEngine.Time.realtimeSinceStartupAsDouble+count/60.0;
                while(!condition()&&UnityEngine.Time.realtimeSinceStartupAsDouble<deadline)yield return Frames(1);
            }
            else
            {
                int i=0;
                while(!condition()&&i++<count)yield return Frames(1);
            }
            Expect(condition(),$"Timed out on {description} at {App.Flow.Here} {App.Flow.Message} {Demo?.Topic} {Demo?.Tip} {Demo?.Clock}");
        }
        IEnumerator PickChapter(Chapter topic)
        {
            if(UI.Modal)UI.CloseModal();
            if(Demo==null)UI.Chapters();else Submit("demo.jump");
            yield return Frames(3);
            Expect(UI.ChoosingChapter,"Chapter selector did not open");
            float initial=Demo?.Clock??0;
            if(topic==Chapter.Altar||topic==Chapter.Alliance)
            {
                yield return Shot(topic==Chapter.Altar?"Demo-chapters":"Demo-navigation",5);
                Expect(initial==(Demo?.Clock??0),"Chapter selector did not pause demo");
            }
            Submit("chapter-"+topic);
            yield return WaitFor(()=>Demo?.Topic==topic&&App.Flow.Here!=Page.Loading,"chapter start");
            Log($"open {topic} {App.Flow.Here} {App.Match.Phase}");
            if(topic!=Chapter.Wallet){ExpectPage(Page.Match);Expect(View&&View.Running,"Demo view missing");}
        }
        IEnumerator DemoPass()
        {
            var original=App.Account;
            yield return PickChapter(Chapter.Altar);
            yield return Shot("Demo-approach",9);
            yield return WaitFor(()=>Demo.Ticks>0,"altar");
            var game=App.Match.Simulation;
            var actor=game.Player;
            var pos=actor.position;long credit=App.Match.Earnings;
            yield return Shot("Demo-altarTick",5);
            Submit("take");yield return Frames(3);
            Expect(!Demo.Auto&&!View.Blocked()&&App.CanAct,"Handover blocked");
            View.GuidedDirection=()=>new GroundPoint(1,0);
            yield return Shot("Demo-manual",12);
            View.GuidedDirection=null;
            var gap=actor.position.Distance(pos);
            Expect(gap>3,"Manual input lost");
            Submit("take");yield return Frames(20);
            Expect(Demo.Auto&&View.Blocked()&&App.Match.Simulation==game&&actor.position.Distance(pos)<1,"Failed to steer back");
            Expect(credit==50000&&App.Match.Earnings==credit,"Duplicate credit");
            Log($"handover {gap:F2} m back {actor.position.Distance(pos):F2} m. Credit {credit} once.");
            Submit("book");yield return Shot("Demo-contractTicks");
            yield return PickChapter(Chapter.Alliance);
            yield return Frames(9);
            Expect(!App.Account.activity.Any(a=>a.type=="altar"),"Ledger carried across");
            Submit("book");yield return Shot("Demo-joint",3);
            Submit("book.divide");yield return Shot("Demo-proposal",5);
            yield return WaitFor(()=>UI.Root.Q<Button>("split.send")!=null,"offer expiry",325);
            yield return Shot("Demo-expired");
            Submit("split.less");yield return Shot("Demo-divide");
            Submit("split.send");
            yield return WaitFor(()=>App.Match.Contracts.Any(c=>c.lockedSplit.Count==2),"agreement",50);
            yield return Shot("Demo-locked");
            UI.CloseModal();yield return Frames(2);
            Expect(!Demo.Auto,"Modal did not offer manual control");
            Submit("take");
            yield return WaitFor(()=>Demo.Completed,"shared reward");
            Expect(App.Match.Earnings==480000,"Wrong 60% share");
            yield return Shot("Demo-share");
            Log($"split expires then agreed in 10% steps, credit {App.Match.Earnings}");
            if(kind.StartsWith("pilot"))yield break;
            yield return DemoTour();
            Expect(original.balance==0&&original.tutorial&&original.history.Count==0&&original.activity.Count==0,
                "A preview changed the player's records");
        }
        IEnumerator DemoTour()
        {
            // Start from the first shortcut once, then let the presenter drive
            // the same view through each chapter without selecting a result.
            yield return PickChapter(Chapter.Wallet);
            var topics=(Chapter[])Enum.GetValues(typeof(Chapter));
            var shown=new System.Collections.Generic.HashSet<string>();
            string prev="";
            foreach(var topic in topics)
            {
                yield return WaitFor(()=>Demo.Topic==topic,"advance to "+topic,360);
                int count=0;
                while(Demo.Topic==topic)
                {
                    if(++count>1800)throw new InvalidOperationException($"Stalled at {topic} {App.Flow.Here} {Demo.Tip}");
                    string name=null;
                    var screen=App.Flow.Here;
                    if(screen==Page.Loading){yield return Frames(1);continue;}
                    if(screen!=Page.Match&&Demo.Clock>.5f)
                    {
                        if(topic==Chapter.Wallet)
                            name=screen==Page.Payment&&App.Paid?"Demo-delegating":"Demo-"+screen;
                        else if(topic==Chapter.Settlement&&screen==Page.Settlement)
                            name=App.Flow.State==PanelState.Error?"Demo-delayed":"Demo-retry";
                        else if(screen==Page.Abandoned||screen==Page.Eliminated||screen==Page.Reconnecting||
                            screen==Page.SuddenDeath||screen==Page.Victory||screen==Page.Results||screen==Page.Rankings)
                            name=screen==Page.Abandoned&&App.TimeoutExit?"Demo-timeout":"Demo-"+screen;
                    }
                    else if(screen==Page.Match)
                    {
                        if(Demo.Clock>.38f)name="Demo-act-"+topic;
                        if(Demo.Completed)name="Demo-done-"+topic;
                        else if(topic==Chapter.Relic&&App.Match.World?.relic?.progress>=10)name="Demo-capture";
                        else if(topic==Chapter.Relic&&Demo.Interrupted)name="Demo-reset";
                        else if(topic==Chapter.Forge&&Demo.Interrupted)name=App.Forging?"Demo-forging":"Demo-interrupt";
                        else if(topic==Chapter.Warning&&Demo.Clock>2)name="Demo-warning";
                        else if(topic==Chapter.Loot&&App.Match.World?.carrying>0)name="Demo-carry";
                        else if(topic==Chapter.Delivery&&Demo.Tip=="Return")name="Demo-bringBack";
                        else if(topic==Chapter.Altar&&Demo.Clock>=9)name="Demo-holding";
                        else if(App.Match.Phase==Phase.Ending||App.Match.Phase==Phase.Settling)
                            name="Demo-"+App.Match.Phase;
                    }
                    if(name!=null&&prev==name&&shown.Add(name))
                    {
                        if(name=="Demo-warning"||name=="Demo-act-Eclipse")
                        {
                            var warning=View.hud.Root.Q<Label>("warning");
                            Expect(warning.worldBound.height>1&&warning.resolvedStyle.display==DisplayStyle.Flex&&
                                !string.IsNullOrEmpty(warning.text),"Warning not visible");
                            long expected=(long)(App.Match.Phase==Phase.Combat?App.Rules.combatEndSeconds:App.Rules.preparationSeconds);
                            Expect(Math.Abs(expected-View.Session.Clock.MatchSeconds-App.SecondsLeft)<1.1,"Phase clock drift");
                            Log($"displayed {warning.text} remaining {App.SecondsLeft} elapsed {View.Session.Clock.MatchSeconds:F2}");
                        }
                        Picture(name);
                    }
                    prev=name;
                    if(Demo.Completed&&topic==Chapter.Rankings)break;
                    yield return Frames(1);
                }
                Log($"chapter {topic} duration {count} frames");
            }
            foreach(string required in new[]{"warning","reset","capture","bringBack","carry","forging","interrupt",
                "timeout","Eliminated","Victory","delayed","retry","Rankings"})
                Expect(shown.Contains("Demo-"+required),"Missing "+required);
            yield return WaitFor(()=>UI.ChoosingChapter,"end of tour");
            Expect(!Demo.Auto,"Did not stop at the end of the tour");
            yield return Shot("Demo-complete");
        }
    }
}
