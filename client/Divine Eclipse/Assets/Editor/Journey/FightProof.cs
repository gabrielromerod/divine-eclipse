using System;
using System.Collections;
using System.Linq;
using DivineEclipse.Experience;
using DivineEclipse.Arena;
using UnityEngine;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        // Exercise a genuine first-place result using only the normal test
        // wallet, movement and ability controls. Never edit HP or placements.
        IEnumerator FightPass()
        {
            Expect(!App.Live&&!App.Guided&&App.Scenario==Scenario.Normal,"offline QA only");
            App.OpenWallet().GetAwaiter().GetResult();
            App.Grant().GetAwaiter().GetResult();
            App.OpenStake();App.PreviewStake(App.Rules.maxEntryStake);
            App.Join(true).GetAwaiter().GetResult();
            App.OpenDraft().GetAwaiter().GetResult();
            bool endurance=kind.StartsWith("tie");
            App.Choose(endurance?"Ra":"Zeus").GetAwaiter().GetResult();
            App.Pay().GetAwaiter().GetResult();
            App.EnterArena();
            yield return WaitFor(()=>App.Flow.Here==Page.Match&&View&&View.Running,"arena ready",4000);
            var g=View.Session;
            var player=g.Player;
            long paidAt=App.Match.StartedAt;
            int moves=0;bool sudden=false;
            GroundPoint direction=default;
            View.GuidedDirection=()=>direction;
            int limit=(App.Rules.combatEndSeconds+App.Rules.suddenDeathSeconds+1)*5;
            for(int i=0;i<limit&&App.Flow.Here==Page.Match;i++)
            {
                if(endurance)
                {
                    // Follow a circular path inside the current boundary.
                    float radius=Mathf.Min(44f,g.Clock.Radius-1.1f);
                    float phase=Mathf.Atan2(player.position.z,player.position.x)+Mathf.Min(.2f,4.1f/radius);
                    var want=new GroundPoint(radius*Mathf.Cos(phase),radius*Mathf.Sin(phase));
                    direction=want.Distance(player.position)>.61f?(want-player.position).Unit:default;
                }
                else direction=player.position.Length>.6f?(default(GroundPoint)-player.position).Unit:default;
                App.Controls.Input(direction);
                for(int slot=3;!endurance&&slot>=0;slot--)
                {
                    if(!player.Ready(slot))continue;
                    var rival=g.Assisted(player,g.Reach(player,slot));
                    if(rival==null)continue;
                    if(slot==0)App.Controls.Attack(rival.position);
                    else App.Controls.Ability(slot,rival.position,true);
                    moves++;break;
                }
                // Time is accelerated between screenshots. The simulation
                // still applies every 30 Hz tick via the default mock adapter.
                wall+=200;App.Tick(.2f);
                if(App.Flow.Here==Page.SuddenDeath)
                {
                    sudden=true;
                    yield return Shot("SuddenDeath-ready",5);Submit("ending.continue");
                    yield return Shot("SuddenDeath-field");
                }
                if(i%30==0)yield return Frames(1);
            }
            if(endurance)
            {
                Expect(sudden,"no sudden death");
                var end=App.Rules.combatEndSeconds+App.Rules.suddenDeathSeconds;
                int alive=g.Units.Take(g.Population).Count(p=>p.Alive);
                long elapsed=wall/1000-paidAt;
                Expect(alive>=2,"survivors "+alive);
                Expect(App.Selected?.complete==true&&elapsed==end,"missing automatic finish at "+elapsed);
                Expect(App.Account.activity.Count(r=>r.type=="settlement")==1,"settlement count");
                Log($"Ordinary mock. {alive} survivors at {elapsed} s. Simulation clock {g.Clock.MatchSeconds:F2} s. Ordered by damage. One automatic settlement without an operator.");
                Submit("ending.places");yield return Shot("Results-tiebreak");
                yield break;
            }
            ExpectPage(Page.Victory);
            Expect(App.Selected.place==1&&App.Account.wins==1,"first place");
            Log($"Ordinary mock. {moves} attack inputs. Match clock {g.Clock.MatchSeconds:F2} s. First place, {App.Selected.payout} test USDC base units.");
            yield return Shot("Victory-ready",12);
            Submit("ending.places");yield return Shot("Results-first");
            Submit("ending.settle");yield return Shot("Settlement-first");
            Submit("go.home");yield return Frames(4);
            Submit("go.rankings");yield return Frames(4);
            ExpectPage(Page.Rankings);
            Expect(App.Leaders.Any(p=>p.pantheon=="Greek"&&p.wins==1),"win not ranked");
            yield return Shot("Rankings-ready");
            App.Go(Page.Home);Submit("go.profile");yield return Shot("Profile-victory");
            Expect(App.Stats.wins==1&&App.Stats.matches==1,"win not reflected in career");
        }
    }
}
