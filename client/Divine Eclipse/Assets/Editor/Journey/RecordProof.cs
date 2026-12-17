using System;
using System.Linq;
using System.Collections;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        IEnumerator RecordPass()
        {
            foreach(Page page in new[]{Page.Rankings,Page.Profile,Page.History,Page.Activity})
            {
                App.Go(page);ExpectPage(page);
                yield return Shot(page+"-empty");
                Expect(App.Flow.State==PanelState.Empty,"Nonempty "+page);
                App.Go(Page.Home);
            }
            App.Go(Page.Codex);
            for(int i=0;i<55;i++)
            {
                string name=i==0?"Codex-ready":"Codex-page"+i.ToString("D2");
                yield return Shot(name,4);
                var image=UI.Root.Q(className:"guide-photo");
                Expect(image!=null&&image.resolvedStyle.backgroundImage.texture&&image.contentRect.height>=160,"Missing illustration "+i);
                if(UI.Root.Q<Button>("guide.next")==null)
                {
                    Log("Codex illustrated pages "+(i+1));
                    Expect(i>=32,"Missing pages");Submit("go.home");break;
                }
                Submit("guide.next");
            }
            ExpectPage(Page.Home);yield return StartField();
            wall+=1100000;
            yield return Frames(8);
            Expect(App.Selected!=null,"No receipt");
            App.Results();yield return Frames(4);App.FinishView();
            yield return Frames(3);
            Submit("go.history");yield return Shot("History-ready");ExpectPage(Page.History);
            Submit("open-"+App.Selected.id);yield return Shot("Detail-ready");ExpectPage(Page.Detail);
            Submit("go.activity");yield return Shot("Activity-match");ExpectPage(Page.Activity);
            Submit("go.back");yield return Frames(3);ExpectPage(Page.Detail);
            Submit("go.back");yield return Frames(4);ExpectPage(Page.History);
            Submit("go.activity");yield return Shot("Activity-ready");
            foreach(int tab in new[]{1,2,3,4}){Submit("log.tab"+tab);yield return Shot("Activity-filter"+tab);}
            App.Go(Page.Home);yield return Frames(4);
            Submit("go.profile");yield return Shot("Profile-ready");
            Submit("go.edit");yield return Shot("Setup-edit");Submit("go.back");
            yield return Frames(4);ExpectPage(Page.Profile);Submit("go.back");
            yield return Frames(4);ExpectPage(Page.Home);
            Log($"Transactions {App.Account.activity.Count}, matches {App.Stats.matches}, money {App.Stats.earnings} net {App.Stats.net}");
        }
    }
}
