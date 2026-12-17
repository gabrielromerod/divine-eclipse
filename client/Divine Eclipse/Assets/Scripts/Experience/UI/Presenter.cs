using System;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface
    {
        public DemoPlayback Presenter;
        public Action<Chapter> LaunchChapter;
        public Action ExitPreview;
        public bool ChoosingChapter=>Modal&&curtain.Q("chapter-menu")!=null;
        public void Chapters()
        {
            var box=ModalBox(T("demo.title"));
            box.name="chapter-menu";
            LabelAt(box,T("demo.scope"),"copy small quiet break");
            var scroll=Scroll(box);
            var grid=Box(scroll,"row wrap");
            foreach(Chapter entry in Enum.GetValues(typeof(Chapter)))
            {
                var target=entry;
                string style="compact demo-choice"+(Presenter?.Topic==entry?" picked":"");
                ButtonAt(grid,"chapter-"+entry,T("demo.heading",(int)entry+1,T("demo."+entry)),
                    ()=>LaunchChapter(target),style);
            }
            var row=Box(box,"row space");
            if(Presenter?.Guided==true)
            {
                var topic=Presenter.Topic.Value;
                Btn(row,"demo.restart",()=>LaunchChapter(topic),"half");
                if((int)topic+1<Enum.GetValues(typeof(Chapter)).Length)
                    Btn(row,"demo.next",()=>LaunchChapter(topic+1),"half");
                Btn(row,"debug.dismiss",()=>ExitPreview(),"half outline");
            }
            else Btn(row,"demo.begin",()=>LaunchChapter(Chapter.Wallet),"grow primary");
        }
        void GuideDock()
        {
            var guide=Presenter;
            bool field=Flow.Here==Page.Match;
            if(field)page.Q(className:"hud-relic")?.AddToClassList("guiding");
            var bar=Box(page,"demo-dock row"+(field?" field-dock":""),"dashboard");
            var copy=Box(bar,"half gap");
            if(!guide.Guided)
            {
                LabelAt(copy,T("debug."+guide.Case),"small gold strong");
                LabelAt(copy,T("debug.sessionNote"),"micro quiet");
                Btn(bar,"debug.return",()=>ExitPreview(),"compact outline");
                return;
            }
            var topic=guide.Topic.Value;
            var title=LabelAt(copy,"","small strong gold","guide-title");
            var hint=LabelAt(copy,"","micro copy","guide-cue");
            var take=ButtonAt(bar,"take","",()=>guide.HandOver(!guide.Auto),"compact picked");
            Btn(bar,"demo.jump",Chapters,"compact");
            var target=field?Box(page,"target-guide"):null;
            Label distance=null;
            if(field)
            {
                var seal=new Seal(4){pickingMode=PickingMode.Ignore};
                target.Add(seal);seal.style.width=32;seal.style.height=32;
                distance=LabelAt(target,"","guide-range small");
            }
            float next=0;
            void Annotate(float t)
            {
                if(t<next)return;
                next=t+.05f;
                take.text=T(guide.Auto?"demo.take":"demo.play");
                title.text=T("demo.status",T(guide.Auto?"demo.auto":"demo.manual"),(int)topic+1,T("demo."+topic));
                string caption=field?T("demo.tip."+guide.Tip):
                    T(Flow.Here==Page.Reconnecting&&App.ForcedExpiry&&guide.Auto?"demo.fast":"demo.note");
                if(field&&guide.Tip=="Holding")
                    caption=T("demo.hold",App.Rules.altarSeconds,guide.Ticks);
                hint.text=caption;
                if(!field)return;
                var mark=guide.Target;
                bool visible=!guide.Completed&&mark.HasValue&&FieldGame!=null&&
                    (topic==Chapter.Wallet||topic==Chapter.Altar||topic==Chapter.Delivery||
                     topic==Chapter.Alliance||topic==Chapter.Explorer||topic==Chapter.Loot||
                     topic==Chapter.Eclipse||topic==Chapter.Relic||topic==Chapter.Guardian||topic==Chapter.Forge);
                float gap=visible?FieldGame.Player.position.Distance(mark.Value):0;
                Visible(target,gap>2.5f);
                if(gap<=2.5f)return;
                Vector2 projected=TargetPoint?.Invoke()??Vector2.one*.5f;
                var bounds=page.contentRect;
                target.style.left=Mathf.Clamp(projected.x*bounds.width,60,bounds.width-200)-42;
                target.style.top=Mathf.Clamp((1-projected.y)*bounds.height-62,210,bounds.height-275);
                distance.text=T("train.meters",gap);
            }
            Annotate(0);RegisterTick(Annotate);
        }
    }
}
