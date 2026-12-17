using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public static class Guide
    {
        public const int Tips=6;
        public static string Tip(int index,RuleSet rules)
        {
            switch(index%Tips)
            {
                case 0:return T("tip.0",Show(rules.drop));
                case 1:return T("tip.1",Show(rules.contracts.Single(c=>c.kind=="AltarOfFaith").reward/rules.tickCap),
                    rules.altarSeconds);
                case 2:return T("tip.2",Timer(rules.preparationSeconds));
                case 3:return T("tip.3");
                case 4:return T("tip.4");
                default:return T("tip.5",rules.captureSeconds);
            }
        }
    }
    public sealed partial class JourneySurface
    {
        public int Placed,FieldTotal;
        void LoadingPage()
        {
            string player=App.Champion;
            int realm=Realm(player);
            var rules=App.Rules;
            Picture(sky,Art.Image("Guide_Horizon"),"fill cover");
            var shade=Box(sky,"fill");
            var sun=Picture(sky,Art.Image("Umbral"),"","loading-sun");
            var gold=new Seal(4,new Color32(255,210,149,170));
            sky.Add(gold);
            Picture(sky,Art.Image("Shade"),"fill").style.opacity=.88f;
            var chosen=Picture(page,Art.Image("Invocation_"+player)??Art.Portrait(player),"fit reveal");
            var column=Box(page,"loading-info");
            var sigils=Box(column,"row");
            for(int i=0;i<4;i++)
            {
                var mark=BrandSeal(sigils,i,53);
                mark.style.opacity=i==realm?1:.68f;mark.style.marginRight=9;
            }
            LabelAt(column,T("load.chosen"),"kicker space");
            LabelAt(column,HeroName(player),"display h1 gold");
            LabelAt(column,T("load.identity",Pantheon(App.Mine?.pantheon),Job(player)),"small strong");
            LabelAt(column,T("load.rivals"),"kicker space");
            foreach(var p in App.Match.Roster.Where(p=>p.wallet!=App.Account?.wallet))
            {
                var name=Box(column,"row");
                BrandSeal(name,Realm(p.pantheon),36);
                LabelAt(name,T("load.identity",Pantheon(p.pantheon),HeroName(p.champion)),"small gap");
            }
            var footer=Box(page,"load-edge");
            var line=Box(footer,"row between");
            var state=LabelAt(line,T("load.assets"),"kicker","stream-state");
            var amount=LabelAt(line,"","strong small money");
            var fill=Bar(footer,LoadPortion,"load-track");
            var tip=LabelAt(footer,Guide.Tip(realm,rules),"copy small space");
            LabelAt(footer,T("money.note"),"micro quiet");
            if(Flow.State==PanelState.Error)
            {
                var error=Box(footer,"row");
                LabelAt(error,Describe(Flow.Message),"small warning grow");
                Btn(error,"go.home",()=>App.Go(Page.Home),"compact");
            }
            int last=-1,previous=-1,units=-1;bool ready=false;
            RegisterTick(t=>{
                var bounds=Root.contentRect;
                if(float.IsNaN(bounds.width))return;
                float cx=.524f*bounds.width,cy=.178f*bounds.height;
                float diameter=bounds.height*.45f;
                Place(sun,cx,cy,diameter);
                Place(gold,cx,cy,diameter*1.19f);
                gold.style.rotate=new Rotate(Angle.Degrees(t*4.6f));
                float assembled=FieldTotal==0?0:(float)Placed/FieldTotal;
                float formed=Mathf.SmoothStep(0,1,Mathf.Max(assembled,Mathf.Clamp01(t/.92f)));
                sun.style.scale=new Scale(Vector3.one*(.55f+.45f*formed));
                shade.style.backgroundColor=new Color(.02f,.01f,.09f,.18f+.37f*formed);
                chosen.style.opacity=.38f+.62f*formed;
                chosen.style.translate=new Translate((1-formed)*55,3*Mathf.Cos(t*2));
                int index=(int)(t/6)+realm;
                if(index!=previous){tip.text=Guide.Tip(index,rules);previous=index;}
                int progress=Mathf.FloorToInt(100*LoadPortion);
                if(last!=progress||ready!=App.StreamReady||units!=Placed)
                {
                    ready=App.StreamReady;last=progress;
                    state.text=T(!ArenaReady?"load.assets":!ready?"load.wait":"load.attach");
                    amount.text=ArenaReady?T(ready?"load.ready":"load.waiting"):T("load.percent",progress);
                    units=Placed;
                    if(FieldTotal>0&&ArenaReady)
                    {
                        amount.text=T("load.actors",Placed,FieldTotal);
                        Meter(fill,(float)Placed/FieldTotal);
                    }
                    else Meter(fill,LoadPortion);
                }
            });
        }
    }
}
