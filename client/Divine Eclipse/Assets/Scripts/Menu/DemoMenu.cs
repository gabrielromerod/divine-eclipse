using System;
using DivineEclipse.Experience;
using DivineEclipse.Arena;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Menu
{
    public sealed partial class MenuController
    {
        public DemoPlayback Presenter {get;private set;}
        Preferences savedOptions;
        partial void DemoTools(VisualElement target)
        {
            if(!App.CanSwitch&&!Sandbox)return;
            if(Presenter!=null)ScreenUI.ButtonAt(target,"close-guide",T("debug.return"),LeavePresentation,"compact outline");
            ScreenUI.ButtonAt(target,"guide-list",T("debug.demo"),ScreenUI.Chapters,"primary");
        }
        partial void BindGuidance()
        {
            ScreenUI.LaunchChapter=c=>OpenGuide(c);
            ScreenUI.ExitPreview=LeavePresentation;
        }
        public void OpenGuide(Chapter topic)=>StartPresentation(new DemoPlayback(topic));
        partial void DebugSession(Scenario value)
        {
            if(value==Scenario.Normal){LeavePresentation();return;}
            if(value==Scenario.ResumeExpired){OpenGuide(Chapter.Expiry);return;}
            StartPresentation(new DemoPlayback(null,value));
        }
        void StartPresentation(DemoPlayback guide)
        {
            if(App.Live||(!Sandbox&&!App.CanSwitch))return;
            var original=savedOptions??Options;
            StartSession(guide.Adapter,true,true);
            savedOptions=original;
            Options=JsonUtility.FromJson<Preferences>(JsonUtility.ToJson(original));
            Options.temporary=true;
            ScreenUI.Prefs=Options;
            Presenter=guide;
            ScreenUI.Presenter=guide;
            ScreenUI.TargetPoint=()=>{
                if(!ArenaView||!guide.Target.HasValue)return Vector2.one*.5f;
                ArenaFooting.At(guide.Target.Value,out var point);
                return ArenaView.lens.WorldToViewportPoint(point+Vector3.up*.65f);
            };
            Presenter.ControlChanged+=Relinquish;
            guide.Start(App);
            Relinquish();
        }
        void Relinquish()
        {
            steering=Presenter?.Steering??false;
            if(ArenaView)ArenaView.ClearHeld();
        }
        void LeavePresentation()
        {
            if(Presenter==null){ScreenUI.CloseModal();return;}
            StartSession(Create(Settings.backend),false);
        }
        partial void MovePresenter(float dt)
        {
            if(Presenter==null)return;
            Presenter.Frozen=ScreenUI.ChoosingChapter;
            if(Presenter.Auto&&ScreenUI.Modal&&!ScreenUI.ChoosingChapter)Presenter.HandOver(false);
            Presenter.Advance(dt);steering=Presenter.Steering;
        }
        partial void GuideFrame(float dt)
        {
            if(Presenter==null||!Presenter.ReadyForNext||ScreenUI.Modal)return;
            int next=(int)Presenter.Topic.Value+1;
            if(next<Enum.GetValues(typeof(Chapter)).Length)OpenGuide((Chapter)next);
            else
            {
                Presenter.HandOver(false);
                ScreenUI.Chapters();
            }
        }
        partial void LeaveGuide()
        {
            if(Presenter==null)return;
            Presenter.ControlChanged-=Relinquish;
            Presenter=null;
            if(savedOptions!=null)
            {
                Options=savedOptions;savedOptions=null;
                Options.Apply();
            }
            if(fx)fx.Stop();
            if(Narrator)Narrator.Stop();
        }
        partial void StopGuide()=>LeaveGuide();
    }
}
