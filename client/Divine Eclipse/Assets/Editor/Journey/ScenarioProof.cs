using System;
using System.Collections;
using DivineEclipse.Experience;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        IEnumerator ScenarioPass()
        {
            var previous=App.Account;
            foreach(Scenario value in Enum.GetValues(typeof(Scenario)))
            {
                if(value==Scenario.Normal)continue;
                host.SendMessage("Developer");
                yield return Frames(4);
                Expect(UI.Modal,"Developer tray did not open");
                if(value==Scenario.Unreachable)Picture("Developer-controls");
                Submit("scenario-"+value);
                yield return WaitFor(()=>host.Presenter!=null&&App.Flow.Here!=Page.Loading,"scenario "+value);
                if(value==Scenario.ResumeExpired)
                    yield return WaitFor(()=>App.Flow.Here==Page.Abandoned,"expiry");
                if(value==Scenario.Reconnected)
                {
                    yield return WaitFor(()=>App.Flow.Here==Page.Reconnecting,"reconnect begins");
                    yield return WaitFor(()=>App.Flow.Here==Page.Match,"return");
                }
                yield return Shot("Scenario-"+value,6);
                Expect(Demo.Case==value||value==Scenario.ResumeExpired&&Demo.Topic==Chapter.Expiry,"Scenario not isolated");
                Expect(UI.Root.Q("dashboard")!=null,"Unmarked scenario");
                Log($"{value} {App.Flow.Here} {App.Flow.State} {App.Flow.Message}");
            }
            Expect(previous.balance==0&&previous.activity.Count==0,"Scenarios changed the player's account");
        }
    }
}
