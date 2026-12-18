using System;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Arena.UI;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        public TrainingCourse Lesson;
        public Action RepeatLine;
        public Func<float> Spoken;
        public Func<Vector2> TargetPoint;
        public bool ArenaReady;
        public float LoadPortion;
        public bool OverUI(Vector2 pixels)
        {
            if(Modal)return true;
            if(Root.panel==null)return false;
            var hit=Root.panel.Pick(RuntimePanelUtils.ScreenToPanel(Root.panel,new Vector2(pixels.x,Screen.height-pixels.y)));
            return hit!=null&&Root.Contains(hit);
        }
        void EnteringArena(string copy)
        {
            Sky(false,true);
            var panel=Box(page,"fill middle");
            var loading=Box(panel,"card tray");
            LabelAt(loading,T(copy),"display h2 break");
            var bar=Bar(loading,LoadPortion);
            RegisterTick(t=>Meter(bar,LoadPortion));
            Status(loading);
            if(Flow.State==PanelState.Error)Btn(loading,"go.back",App.NeedsTutorial?QuitTraining:()=>App.Go(Page.Home),"outline");
        }
        void PracticePage()
        {
            if(!ArenaReady){EnteringArena("practice.ready");return;}
            // PracticeHud owns selection and pause controls, including return
            // to Home. The live thumbstick must have an unobstructed hit area.
        }
        void QuitTraining()
        {
            if(App.Replay)App.Go(Flow.From==Page.Settings?Page.Settings:Page.Home);
            else {Prefs.remembered=null;Prefs.Save();App.SignOut();}
        }
        void TrainingPage()
        {
            var step=Lesson;
            if(step==null){EnteringArena("train.ready");return;}
            if(step.Done)
            {
                var saving=Card("train.lesson",null);
                if(Flow.Busy)Pulse(saving);
                else Btn(saving,"train.retry",()=>_=App.CompleteTutorial(),"primary");
                return;
            }
            string key=step.Key;
            back=()=>Ask(T(App.Replay?"train.exit":"train.stop"),T(App.Replay?"train.home":"train.restore"),T("train.end"),QuitTraining);
            var rail=Box(page,step.Moving?"instruction field":"instruction");
            var title=Box(rail,"row between");
            LabelAt(title,T("train.label",step.Index+1,step.Steps.Length),"kicker");
            Btn(title,"train.replay",()=>RepeatLine?.Invoke(),"compact flat");
            var spoken=Bar(rail,0);
            RegisterTick(t=>Meter(spoken,Spoken?.Invoke()??0));
            LabelAt(rail,T("step."+key),"display h3 copy space break");
            string voice=T("voice.training."+key);
            if(Prefs.subtitles||Prefs.voice<.01f)
                LabelAt(step.Moving?page:rail,voice,step.Moving?"training-caption copy small":"copy body break","subtitle");
            var actions=Box(rail,"row");
            if(step.Satisfied)
            {
                // The last mistake may have occurred just before the successful action.
                toast.Clear();
                LabelAt(actions,T("train.ok"),"strong money");
                if(key=="secure")LabelAt(actions,T("train.secured",Show(step.Rules.drop)),"gap money small");
            }
            else if(!step.Moving)
            {
                bool choice=Has("wrong."+key);
                void Reply(bool correct)
                {
                    var pick=ButtonAt(actions,correct?"answer":"alternative",T((correct?"do.":"wrong.")+key),
                        ()=>step.Answer(correct),choice?"half":"grow primary");
                    if(key=="lost")pick.style.color=correct?MapPalette.Orange:MapPalette.Red;
                }
                if(choice&&step.Index%3!=0)Reply(false);
                Reply(true);
                if(choice&&step.Index%3==0)Reply(false);
            }
            else
            {
                TargetGuide(step);
                var note=LabelAt(actions,"","small gold strong grow","cue");
                var progress=key=="altar"?Bar(rail,0):null;
                RegisterTick(t=>{
                    note.text=step.RequiredSlot>=0?T("train.action",T("do."+key),T("train.slot"+step.RequiredSlot)):
                        key=="altar"&&step.Holding>0?T("train.hold",step.Ticks,Math.Max(0,step.Rules.altarSeconds-step.Holding)):
                        T("train.goal",T("do."+key),step.Distance);
                    if(progress!=null)Meter(progress,step.Holding/step.Rules.altarSeconds);
                });
                Btn(actions,"train.reset",step.Retry,"compact outline");
            }
            if(step.MaySkip)Btn(rail,"train.skip",step.Skip,"compact");
            if(key=="map"||key=="olympus"||key=="desert"||key=="shrines"||key=="andes")TrainingMap(step,rail);
            else if(!step.Moving)TrainingLedger(step);
            if(step.Moving)
            {
                var readout=Box(page,"field-readout");
                LabelAt(readout,T("train.free"),"micro gold");
                if(step.Carrying)LabelAt(readout,T("train.unsecured",Show(step.Rules.drop)),"small warning");
                else if(key=="exit"||key=="return")
                {
                    var info=LabelAt(readout,"","small strong");
                    RegisterTick(t=>{
                        bool outside=step.Game.Player.position.Length>step.Game.Clock.Radius;
                        info.text=outside?T("train.outside"):T("train.zone",step.Game.Clock.Radius);
                        info.EnableInClassList("warning",outside);
                    });
                }
                else if(step.Ticks>0)LabelAt(readout,T("train.hud",T("train.balance"),Show(step.Provisional)),"small money");
            }
            else LabelAt(rail,T("train.free"),"small gold space");
            var leave=Box(page,"training-exit");
            Btn(leave,"go.leave",back,"compact outline");
        }
        void TargetGuide(TrainingCourse step)
        {
            var guide=Box(page,"target-guide");

            var guideTint=step.Key switch {
                "altar"=>MapPalette.Purple,"secure" or "return"=>MapPalette.Green,
                "exit"=>MapPalette.Red,_=>MapPalette.Gold
            };
            var symbol=new Seal(4,guideTint);guide.Add(symbol);symbol.style.width=34;symbol.style.height=34;
            var range=LabelAt(guide,"","guide-range small");
            RegisterTick(t=>{
                Vector2 pos=TargetPoint?.Invoke()??Vector2.one*.5f;
                var size=page.contentRect.size;
                var x=Mathf.Clamp(pos.x*size.x,54,size.x-54);
                var y=Mathf.Clamp((1-pos.y)*size.y,246,size.y-132);
                guide.style.left=x-42+(pos.x>.88f?-62:62);guide.style.top=y-52+5*Mathf.Sin(t*4);
                range.text=T("train.meters",step.Distance);
            });
        }
        void TrainingMap(TrainingCourse lesson,VisualElement rail)
        {
            // The reduced lesson removes roads, camps and most objectives.
            // Project the actual Arena_MVP landmarks over its baked overhead.
            var world=UnityEngine.Object.FindFirstObjectByType<ArenaWorld>();
            var map=world?world.Map:lesson.Game.Map;
            var surface=Box(page,"training-map");
            var picture=Picture(surface,Resources.Load<Texture2D>("Journey/TrainingAtlas"),"fill","field-atlas");
            picture.generateVisualContent+=ctx=>DrawAtlas(ctx,map,lesson.Game.Player.position);
            int answer=lesson.Key switch{"olympus"=>0,"desert"=>3,"shrines"=>1,"andes"=>2,_=>-1};
            void Select(int realm)
            {
                if(lesson.Satisfied)return;
                if(answer<0||realm!=4)lesson.Answer(answer<0||realm==answer);
            }
            picture.pickingMode=PickingMode.Position;
            picture.RegisterCallback<ClickEvent>(evt=>{
                Vector2 point=((Vector2)evt.localPosition-picture.contentRect.center)*(2*map.halfSize/picture.contentRect.width);
                Select(map.Region(new GroundPoint(point.x,-point.y)));
            });
            for(int land=0;land<4;land++)
            {
                var realm=land;
                var label=ButtonAt(surface,"map-"+realm,T("train.map."+land),()=>Select(realm),"map-realm compact");
                label.style.left=Length.Percent(land==1?85:land==3?15:50);
                label.style.top=Length.Percent(land==0?-5:land==2?105:land==3?61:49);
                label.EnableInClassList("picked",lesson.Satisfied&&answer==land);
            }
            var key=Box(rail,"row between space");
            void Key(string id,Color tint)
            {
                var pair=Box(key,"row");
                Box(pair,"map-dot").style.backgroundColor=tint;
                LabelAt(pair,T(id),"small");
            }
            Key("legend.0",Color.white);
            Key("atlas.altar",MapPalette.Purple);
            Key("atlas.shrine",MapPalette.Green);
            Key("atlas.road",MapPalette.Gold);
        }
        static void DrawAtlas(MeshGenerationContext ctx,ArenaMap map,GroundPoint spawn)
        {
            var pen=ctx.painter2D;
            var area=ctx.visualElement.contentRect;
            Vector2 Point(GroundPoint p)=>area.center+new Vector2(p.x,-p.z)*(area.width/(2*map.halfSize));
            Color ink=new Color32(11,9,32,235);
            void Disc(Vector2 at,float radius,Color color)
            {
                pen.BeginPath();pen.Arc(at,radius,0,360);
                pen.fillColor=color;pen.Fill();
            }
            void Pin(GroundPoint p,float size,Color tint)
            {
                Vector2 at=Point(p);
                Disc(at,size+1.9f,ink);Disc(at,size,tint);
            }
            foreach(var road in map.roads)
            {
                pen.BeginPath();
                pen.MoveTo(Point(map.sites[road.start].point));
                pen.LineTo(Point(map.sites[road.end].point));
                pen.lineWidth=1.3f;pen.strokeColor=new Color(1,.83f,.4f,.84f);pen.Stroke();
            }
            foreach(var site in map.sites)
            {
                if(site.kind=="Sanctuary")Pin(site.point,site.region==4?10:5,MapPalette.Green);
                if(site.kind=="Altar")Pin(site.point,5,MapPalette.Purple);
            }
            Pin(default,5,MapPalette.Red);
            Pin(spawn,5.6f,Color.white);
        }
        void TrainingLedger(TrainingCourse step)
        {
            if(step.Index<2||step.Key=="map"||step.Index>=5&&step.Index<19||step.Key=="finish")return;
            var ticket=Box(page,"training-log card");
            LabelAt(ticket,T(step.Index<5?"train.budget":"train.ledger"),"kicker break");
            void Line(string label,long n,bool emph=false,bool delta=false)
            {
                var row=Box(ticket,"row between");
                LabelAt(row,label,"small");
                LabelAt(row,delta?Delta(n):Show(n),"small strong gap"+(emph?(n<0?" warning":" money"):""));
            }
            var rules=step.Rules;
            if(step.Key=="pot")
            {
                long total=rules.ticket*rules.roomSize;
                Line(T("train.pot"),total,true);
                string[] labels={"train.contracts","train.loot","train.final","train.reserve"};
                for(int i=0;i<4;i++)Line(T(labels[i]),total*rules.potWeights[i]/100);
            }
            else if(step.Key=="prizes")
            {
                for(int i=0;i<3;i++)Line(T("train.prizes",i+1),rules.prizes[i],i==2);
            }
            else if(step.Key=="settle")
            {
                Line(T("train.cost"),-rules.ticket);
                Line(T("train.stake"),-step.ExampleStake);
                Line(T("train.earned"),step.Provisional);
                Line(T("train.armor"),step.Armor);
                Line(T("train.prize"),rules.prizes[2]);
                Line(T("train.settled"),step.Payout);
                Box(ticket,"line");
                Line(T("train.net"),step.Net,true,true);
            }
            else if(step.Index<5)
            {
                Line(T("train.cost"),rules.ticket);
                Line(T("train.stake"),step.ExampleStake);
            }
            else
            {
                if(step.Key=="ledger")
                    for(int i=1;i<=step.Ticks;i++)Line(T("train.ticks",i),step.TickValue,true,true);
                if(step.Key=="trade"||step.Key=="forge")Line(T("train.plate"),step.Plate);
                Line(T("train.armor"),step.Armor);
                Line(T("train.balance"),step.Provisional,true);
            }
        }
    }
}
