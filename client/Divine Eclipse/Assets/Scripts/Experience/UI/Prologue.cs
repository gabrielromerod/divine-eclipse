using System;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        public Action SkipPrologue;
        public bool Projection;
        public float FilmTime,FilmLength;
        public string FilmCaption,FilmRealm;
        public float RealmOpacity,FilmBlack;
        public bool FilmPlaying=>FilmLength>0;
        public bool CanSkip=>FilmPlaying&&FilmTime>=3;
        void Prologue()
        {
            if(!FilmPlaying||Flow.State==PanelState.Error)
            {
                if(Flow.State!=PanelState.Error){EnteringArena("screen.Intro");return;}
                if(Flow.State==PanelState.Error)
                {
                    var leave=Card("screen.Intro",App.IntroDone);
                    Btn(leave,"intro.continue",()=>App.IntroDone(),"outline");
                }
                return;
            }
            var darkness=Box(sky,"fill","fade");
            darkness.style.backgroundColor=Color.black;
            var realm=Box(page,"realm-name");
            var name=LabelAt(realm,"","display h2");
            Box(realm,"realm-rule");
            var crest=Box(page,"end-mark middle");
            LabelAt(crest,T("game"),"display title-logo center");
            LabelAt(crest,T("subtitle"),"banner center");
            var bottom=Box(page,"cinema-caption middle");
            var speech=LabelAt(bottom,"","film-subtitle copy","film-subtitle");
            var corner=Box(page,"intro-leave");
            void Skip(){if(CanSkip)SkipPrologue?.Invoke();}
            back=Skip;
            var jump=ButtonAt(corner,"intro.skip","",Skip,"compact outline");
            Visible(corner,!Projection);
            bool focusable=false;
            string line=null,lastRealm=null;
            void Paint(float t)
            {
                darkness.style.opacity=FilmBlack;
                crest.style.opacity=Mathf.SmoothStep(0,1,Mathf.InverseLerp(FilmLength-5,FilmLength-3.6f,FilmTime));
                if(lastRealm!=FilmRealm)
                {
                    lastRealm=FilmRealm;
                    name.text=FilmRealm==null?"":T("film."+FilmRealm);
                }
                realm.style.opacity=RealmOpacity;
                if(line!=FilmCaption)
                {
                    line=FilmCaption;
                    speech.text=line==null?"":T("voice.intro."+line);
                }
                Visible(bottom,(Prefs.subtitles||Prefs.voice<.01f)&&line!=null);
                jump.text=CanSkip?T("intro.skip"):T("intro.wait",Mathf.CeilToInt(3-FilmTime));
                jump.SetEnabled(CanSkip);
                if(CanSkip&&!focusable&&!Projection){focusable=true;jump.Focus();}
            }
            Paint(0);RegisterTick(Paint);
        }
    }
}
