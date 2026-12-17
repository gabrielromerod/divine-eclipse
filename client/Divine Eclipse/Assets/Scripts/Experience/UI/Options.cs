using System;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        public Preferences Prefs=new Preferences();
        public void LogOut()
        {
            Prefs.remembered=null;Prefs.Save();
            Wallet=Nickname="";Avatar="Zeus";Country="PE";
            App.SignOut();
        }
        void Settings()
        {
            var panel=Sheet(()=>App.Go(App.Account==null?Page.Title:Page.Home));
            var scroll=Scroll(panel);
            if(!App.Guided)
            {
                if(App.Live)LabelAt(scroll,T("server.current",Net.ServerAddress.Http),"small quiet copy");
                Btn(scroll,App.Live?"server.switch":"online.join",Servers,"outline compact").SetEnabled(App.CanSwitch);
            }
            var row=Box(scroll,"row");
            var audio=Box(row,"card half gap");
            var other=Box(row,"card half gap");
            LabelAt(audio,T("settings.sound"),"display h2 gold break");
            void Change(string key,bool redraw)
            {
                Prefs.Apply();Prefs.Save();Setting?.Invoke(key);
                if(redraw)Redraw();
            }
            void Volume(string key,float original,Action<float> update)
            {
                var line=Box(audio,"row between");
                LabelAt(line,T("settings."+key),"body");
                var number=LabelAt(line,T("common.percentage",Mathf.RoundToInt(100*original)),"gold strong");
                var slider=new Slider(0,1){name=key,value=original};
                slider.style.height=39;
                slider.RegisterValueChangedCallback(e=>{
                    update(e.newValue);number.text=T("common.percentage",Mathf.RoundToInt(e.newValue*100));
                    Setting?.Invoke(key);
                });
                slider.RegisterCallback<FocusOutEvent>(_=>Prefs.Save());
                slider.RegisterCallback<PointerCaptureOutEvent>(_=>Prefs.Save());
                audio.Add(slider);
            }
            Volume("music",Prefs.music,v=>Prefs.music=v);Volume("sfx",Prefs.sfx,v=>Prefs.sfx=v);
            Volume("voice",Prefs.voice,v=>Prefs.voice=v);
            var captions=Box(audio,"row between");
            LabelAt(captions,T("settings.subtitles"));
            ButtonAt(captions,"subtitles",T(Prefs.subtitles?"common.on":"common.off"),()=>{
                Prefs.subtitles=!Prefs.subtitles;Change("subtitles",true);
            },"compact picked");
            LabelAt(other,T("settings.quality"),"display h2 gold break");
            var qualities=Box(other,"row");
            foreach(string name in new[]{"Mobile","Web","Desktop"})
                Btn(qualities,"settings."+name,()=>{Prefs.quality=name;Change("quality",true);},"half compact"+(name==Prefs.quality?" picked":""));
            LabelAt(other,T("settings.fps"),"body space");
            var rates=Box(other,"row");
            foreach(int rate in new[]{30,60})
                ButtonAt(rates,"fps-"+rate,T("settings.frame",rate),()=>{Prefs.fps=rate;Change("fps",true);},"half compact"+(rate==Prefs.fps?" picked":""));
            Box(other,"line");
            Btn(other,"go.replay",()=>App.Go(Page.Intro),"outline");
            if(App.Account!=null)Btn(other,"go.retrain",App.Tutorial,"outline").SetEnabled(!App.InRoom&&!App.Account.queued);
            var buttons=Box(scroll,"row space");
            Btn(buttons,"go.credits",()=>App.Go(Page.Credits),"half");
            if(App.Account!=null)Btn(buttons,"go.signout",()=>Ask(T("settings.exit"),T("settings.safe"),T("go.signout"),LogOut),"half").SetEnabled(App.CanSwitch);
        }
        void Credits()
        {
            Page to=Flow.From==Page.Settings?Page.Settings:App.Account==null?Page.Title:Page.Home;
            var page=Sheet(()=>App.Go(to));
            var row=Box(Scroll(page),"row");
            var left=Box(row,"card half gap");
            LabelAt(left,T("credits.team"),"h2 gold display break");
            LabelAt(left,T("credits.people"),"body copy break");
            LabelAt(left,T("credits.tech"),"small quiet copy break");
            LabelAt(left,T("credits.ai"),"small quiet copy");
            var right=Box(row,"card half gap");
            LabelAt(right,T("credits.licenses"),"h2 display gold break");
            LabelAt(right,T("credits.voices"),"body copy break");
            LabelAt(right,T("credits.fonts"),"small quiet copy break");
            string[] keys={"credits.font1","credits.font2","credits.voice","credits.game"};
            for(int i=0;i<Art.licenses.Length;i++)
            {
                int slot=i;
                if(!Art.licenses[slot])continue;
                Btn(right,keys[slot],()=>{
                    var box=ModalBox(T(keys[slot]));
                    LabelAt(Scroll(box),Art.licenses[slot].text,"copy small");
                },"compact");
            }
        }
    }
}
