using System;
using System.Linq;
using DivineEclipse.Arena;
using Compass=DivineEclipse.Arena.UI.Compass;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;
using static DivineEclipse.Net.Usdc;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        public PracticeSession FieldGame;
        public Camera FieldCamera;
        public Action LeaveBattle;
        public Action NextView;
        public Func<string> Watching;
        public string InfoMessage;
        static void Visible(VisualElement item,bool state)=>item.style.display=state?DisplayStyle.Flex:DisplayStyle.None;
        void FieldPage()
        {
            var match=App.Match;
            if(FieldGame==null||Flow.State!=PanelState.Ready)
            {
                var card=Card("screen.Match",()=>App.Go(Page.Home));
                if(Flow.Busy)Pulse(card);
                else if(App.WaitingOnHost)
                {
                    LabelAt(card,T("hud.operator"),"h2 gold copy break");
                    LabelAt(card,T("hud.waitResult"),"body copy break");
                }
                else if(Flow.State!=PanelState.Error)LabelAt(card,T("hud.wait"),"body copy");
                Btn(card,"go.home",()=>App.Go(Page.Home));return;
            }
            back=MatchMenu;
            var arrows=new FieldArrows(page);
            var armor=Box(page,"hud-armor row","pieces");
            void SizeArmor()=>armor.EnableInClassList("trimmed",safe.resolvedStyle.width<1050);
            SizeArmor();
            var values=new Label[3];
            for(int i=0;i<3;i++)
            {
                var row=Box(armor,"hud-plate half middle");
                LabelAt(row,T("piece."+i),"micro quiet");
                values[i]=LabelAt(row,"","small strong gold","plate-"+i);
            }
            var clock=Box(page,"hud-clock middle","match-clock");
            var phase=LabelAt(clock,"","hud-cell small strong");
            var balance=ButtonAt(clock,"earnings","",Earnings,"compact hud-pay");
            var hint=LabelAt(clock,"","hud-cell small copy gold center");
            var tray=Box(page,"hud-tools");
            var map=ButtonAt(tray,"atlas","",Atlas,"small world-map");
            var radar=Box(map,"fill");
            radar.generateVisualContent+=context=>Compass.Draw(context,FieldGame);
            var book=ButtonAt(tray,"book","",Book,"compact");
            var forge=Btn(tray,"forge.shop",Shop,"compact");
            Btn(tray,"hud.options",MatchMenu,"compact outline");
            var capture=Box(page,"hud-relic row");
            var disk=Box(capture,"progress-disk");
            float ratio=0;
            disk.generateVisualContent+=context=>DrawRing(context,ratio);
            var counter=LabelAt(capture,"","small strong gold");
            var observer=Box(page,"hud-observer row");
            var tracking=LabelAt(observer,"","small gap");
            Btn(observer,"hud.next",()=>NextView?.Invoke(),"compact");
            Btn(observer,"go.home",()=>App.Go(Page.Home),"compact");
            Visible(observer,match.Eliminated);
            Visible(armor,!match.Eliminated);
            Visible(forge,!match.Eliminated);
            float next=0;
            void Render(float age)
            {
                if(age<next)return;
                next=age+.09f;SizeArmor();
                if(FieldGame==null)return;
                var world=match.World;
                arrows.Draw(FieldCamera,FieldGame,App);
                for(int i=0;i<values.Length;i++)
                {
                    long remaining=match.Pieces.ElementAtOrDefault(i);
                    values[i].text=remaining>0?T("hud.durability",remaining):T("hud.exposed");
                    values[i].EnableInClassList("quiet",remaining==0);
                }
                int count=match.Contracts.Count(c=>App.OpenObjective(c));
                book.text=T("hud.contracts",count);
                bool near=world?.atShop==true;
                forge.EnableInClassList("picked",near);
                forge.text=App.Forging?T("forge.timing",Math.Max(0,App.ForgeDue-App.Now)):
                    T(near?"forge.near":"forge.shop");
                var gameClock=FieldGame.Clock;
                var remainingTime=match.EndsAt>0?Timer(App.SecondsLeft):T("hud.wait");
                var radius=match.Snapshot?.zone?.radius??(float)gameClock.Radius;
                bool finishing=match.Phase==Phase.Ending||match.Phase==Phase.Settling;
                phase.text=finishing?T("phase."+match.Phase):T(match.Phase==Phase.Combat?"hud.clockZone":"hud.clock",
                    T("phase."+match.Phase),remainingTime,Mathf.CeilToInt(radius));
                forge.SetEnabled(!finishing);
                book.SetEnabled(!finishing);
                balance.text=T("hud.earnings",Show(match.Earnings));
                string tip=App.WaitingOnHost?T("hud.operator"):!finishing&&world?.carrying>0?T("hud.carry",world.carrying,Show(world.carrying*App.Rules.drop)):
                    App.Forging?T("forge.still"):App.Guided?T("mode.guided"):"";
                hint.text=tip;Visible(hint,tip.Length>0);
                if(match.Eliminated)tracking.text=T("hud.spectate",Watching?.Invoke()??T("hud.wait"));
                var relic=world?.relic;
                Visible(capture,!finishing&&relic?.state=="Funded");
                if(relic?.state=="Funded")
                {
                    ratio=Mathf.Clamp01(relic.progress/Math.Max(1,App.Rules.captureSeconds));
                    disk.MarkDirtyRepaint();
                    counter.text=T("hud.relic",Mathf.FloorToInt(relic.progress),App.Rules.captureSeconds,Show(relic.fund));
                }
                radar.MarkDirtyRepaint();
            }
            Render(0);RegisterTick(Render);
        }
        static void DrawRing(MeshGenerationContext c,float ratio)
        {
            var painter=c.painter2D;var box=c.visualElement.contentRect;
            float r=box.width*.4f;
            if(r<=0)return;
            void Stroke(Color color,float progress)
            {
                painter.lineWidth=4;painter.strokeColor=color;painter.BeginPath();
                painter.Arc(box.center,r,-90,-90+360*progress);
                painter.Stroke();
            }
            Stroke(new Color32(97,65,86,255),1);
            if(ratio>0)Stroke(MapPalette.Gold,ratio);
        }
        void MatchMenu()
        {
            var box=ModalBox(T("hud.options"));box.style.maxWidth=640;
            if(!App.Match.Playing)
            {
                LabelAt(box,T(App.WaitingOnHost?"hud.operator":"phase."+App.Match.Phase),"gold copy break");
                LabelAt(box,T("hud.waitResult"),"body copy break");
                Btn(box,"go.resume",()=>CloseModal(),"primary");
                Btn(box,"go.home",()=>App.Go(Page.Home));
                return;
            }
            LabelAt(box,T("hud.unpaused"),"small warning break copy");
            LabelAt(box,T("hud.inputs"),"copy small break");
            if(App.Match.Phase==Phase.SuddenDeath)LabelAt(box,T("ending.tie"),"small copy gold break");
            Btn(box,"go.resume",()=>CloseModal(),"primary");
            if(App.Match.Eliminated)Btn(box,"go.home",()=>App.Go(Page.Home));
            else Btn(box,"hud.abandon",ConfirmDeparture,"outline");
        }
        void ConfirmDeparture()=>ReviewDeparture(false);
        void ReviewDeparture(bool changed)
        {
            var seen=App.ExitEstimate;
            string Message()
            {
                var drop=seen.pickups==0?"":" "+(seen.pickups==1?T("hud.riskOne"):T("hud.riskMany",seen.pickups));
                return T("hud.risk",Show(seen.loss),Show(seen.protectedArmor),Show(seen.ticket),drop);
            }
            void Confirm()
            {
                if(!App.CanAct)return;
                // An event can land between the last rendered frame and a tap.
                if(!seen.Equals(App.ExitEstimate)){ReviewDeparture(true);return;}
                LeaveBattle?.Invoke();
            }
            var warning=Ask(T(changed?"hud.reviewAgain":"hud.abandonQuestion"),Message(),T("hud.abandon"),Confirm);
            modalTick=_=>
            {
                if(!App.CanAct){CloseModal();return;}
                var current=App.ExitEstimate;
                if(current.Equals(seen))return;
                seen=current;
                warning.text=Message();
            };
        }
        void Earnings()
        {
            var box=ModalBox(T("hud.purse"));
            var purse=Pair(box,"hud.unsettled",Show(App.Match.Earnings),"money");
            var gear=Pair(box,"hud.gear",Show(App.Match.Armor));
            LabelAt(box,T("hud.settle"),"small copy break");
            var log=Scroll(box);
            int last=-1;
            void Refresh(float _)
            {
                if(last==App.Account.activity.Count)return;
                last=App.Account.activity.Count;
                purse.text=Show(App.Match.Earnings);gear.text=Show(App.Match.Armor);
                log.Clear();
                foreach(var e in App.Account.activity.Where(e=>e.matchId==App.Match.Id).Reverse())
                    Pair(log,"event."+e.type,Delta(e.amount),e.amount>=0?"small money":"small warning");
                if(log.childCount==0)LabelAt(log,T("wallet.none"),"copy small");
            }
            Refresh(0);modalTick=Refresh;
        }
        void Atlas()
        {
            var panel=ModalBox(T("hud.map"));
            var body=Box(panel,"row");
            var map=Box(body,"atlas");
            map.generateVisualContent+=c=>Compass.Draw(c,FieldGame);
            var legend=Box(body,"half gap");
            var colors=new[]{Color.white,MapPalette.Gold,MapPalette.Green,MapPalette.Pink,MapPalette.Purple,
                MapPalette.Orange,MapPalette.Red,MapPalette.Creature,MapPalette.Ally};
            for(int i=0;i<colors.Length;i++)
            {
                var row=Box(legend,"row");
                Box(row,"key-dot").style.backgroundColor=colors[i];
                LabelAt(row,T("legend."+i),"small copy grow");
            }
            LabelAt(legend,T("hud.unpaused"),"small copy space gold");
            float next=0;
            modalTick=t=>{if(t>=next){next=t+.1f;map.MarkDirtyRepaint();}};
        }
    }
}
