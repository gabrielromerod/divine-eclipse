using System;
using System.Collections;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        IEnumerator InsetsPass()
        {
            int left=width==1560?108:width==960?18:32;
            int right=width==1560?72:16;
            int top=width==960?14:8;
            int bottom=width==1560?44:24;
            var rect=new Rect(left,bottom,width-left-right,height-top-bottom);
            yield return Frames(3);
            UI.Fit(rect,width,height);
            var safe=UI.Root.Q("safe");
            int checks=0;
            void Check(VisualElement button,bool testPick)
            {
                Expect(button!=null,"missing test button");
                Rect box=button.worldBound;
                Rect boundary=safe.worldBound;
                Expect(box.height>2&&box.width>2&&box.xMin>=boundary.xMin-1&&box.yMin>=boundary.yMin-1&&
                    box.xMax<=boundary.xMax+1&&box.yMax<=boundary.yMax+1,
                    "unsafe "+button.name+" at "+box+" in "+boundary);
                var hit=button.panel.Pick(box.center);
                if(testPick)Expect(hit!=null&&(button==hit||button.Contains(hit)),"blocked "+button.name+" by "+hit?.name);
                checks++;
            }
            void Available(params string[] ids)
            {
                foreach(var id in ids)Check((UI.Modal?UI.Root.Q("curtain"):UI.Root).Q(id),true);
            }
            App.Boot(false).GetAwaiter().GetResult();
            yield return Shot("Insets-title",6);
            var bounds=safe.worldBound;
            Expect(Mathf.Abs(bounds.xMin-left)<1&&Mathf.Abs(bounds.yMin-top)<1&&
                Mathf.Abs(bounds.width-rect.width)<1&&Mathf.Abs(bounds.height-rect.height)<1,"wrong safe bounds "+bounds);
            Log($"Safe area {bounds}. Left {left} right {right} top {top} bottom {bottom}.");
            Available("title.action","go.credits","go.settings");
            Submit("title.action");yield return Shot("Insets-notice");Available("notice.action");
            Submit("notice.action");yield return Frames(3);
            Available("signin.sdk");Submit("signin.sdk");yield return Shot("Insets-notConnected");
            Available("go.ok");Submit("go.ok");yield return Frames(3);
            App.SignIn("northstar").GetAwaiter().GetResult();
            App.Account.tutorial=true;
            yield return Shot("Insets-profile");Available("portrait-Zeus","portrait-Inti");
            App.Profile("Northstar","PE","Zeus").GetAwaiter().GetResult();
            yield return Shot("Insets-home",6);
            Available("go.play","go.rankings","go.wallet","go.settings","go.practice");
            Submit("go.wallet");yield return Frames(3);
            App.Grant().GetAwaiter().GetResult();yield return Shot("Insets-wallet");
            Available("wallet.begin");Submit("wallet.begin");yield return Shot("Insets-stake");
            Available("stake.instant");App.PreviewStake(3000000);
            App.Join(true).GetAwaiter().GetResult();
            App.OpenDraft().GetAwaiter().GetResult();
            yield return Shot("Insets-selection");Available("draft-skip");
            App.Choose("Zeus").GetAwaiter().GetResult();
            yield return Shot("Insets-payment");Available("pay-authorize");
            App.Pay().GetAwaiter().GetResult();App.EnterArena();
            yield return WaitFor(()=>App.Flow.Here==Page.Match&&View&&View.Running,"arena entry",3600);
            yield return Frames(6,100);
            var hud=View.hud;
            hud.Fit(rect,width,height);
            yield return Shot("Insets-hud",8,100);
            Check(hud.Root.Q("stick"),true);
            var bar=hud.Root.Q("hotbar");
            Expect(bar.childCount==4,"hotbar");
            foreach(var spell in bar.Children())Check(spell,true);
            Available("book","atlas","earnings","forge.shop","hud.options");
            foreach(string name in new[]{"atlas","book","forge.shop","hud.options"})
            {
                Submit(name);yield return Shot("Insets-"+name,5,100);
                Available("modal-close");
                Expect(View.Blocked(),"open overlay exposed controls");
                if(name=="hud.options")
                {
                    Submit("hud.abandon");yield return Shot("Insets-confirm",6,100);
                    Available("approve","decline");
                }
                UI.CloseModal();yield return Frames(3);
            }
            Log(checks+" controls inside the safe area. Hit testing reached each target. Menu and arena shared the same insets.");
        }
    }
}
