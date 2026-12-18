using System;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Arena;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    public sealed partial class JourneySurface : IDisposable
    {
        public readonly VisualElement Root;
        public readonly PlayerJourney App;
        public readonly JourneyAssets Art;
        public AppFlow Flow=>App.Flow;
        public bool Modal=>curtain.childCount>0;
        public event Action Sound;
        public event Action DebugRequested;
        public event Action<Page> Opened;
        public event Action<string> Setting;
        public event Action Returned;
        readonly VisualElement sky,safe,page,toast,curtain;
        readonly Dictionary<Page,Action> painters=new Dictionary<Page,Action>();
        readonly List<Action<float>> ticks=new List<Action<float>>();
        float toastUntil,age;
        int shown=-1,taps;
        float tapped;
        string focused;
        Action back,close;
        Action<float> modalTick;
        public string Wallet,Nickname,Country="PE",Avatar="Zeus";
        Rect margins;
        public bool Wide=>safe.resolvedStyle.width>1270;
        public float Age=>age;
        public JourneySurface(VisualElement parent,PlayerJourney app,JourneyAssets art)
        {
            App=app;Art=art;
            parent.Clear();parent.pickingMode=PickingMode.Ignore;
            art.shell.CloneTree(parent);
            Root=parent.Q("journey");Root.style.unityTextGenerator=TextGeneratorType.Standard;Root.styleSheets.Add(art.styles);
            sky=Root.Q("sky");safe=Root.Q("safe");page=Root.Q("page");
            toast=Root.Q("toast");curtain=Root.Q("curtain");
            Root.RegisterCallback<GeometryChangedEvent>(_=>Fit());
            Root.RegisterCallback<NavigationCancelEvent>(Cancel,TrickleDown.TrickleDown);
            Flow.Changed+=Draw;
            App.Alert+=Alert;
            RegisterPages();
            Fit();Draw();
        }
        public void Dispose()
        {
            Flow.Changed-=Draw;App.Alert-=Alert;
            Root.UnregisterCallback<NavigationCancelEvent>(Cancel,TrickleDown.TrickleDown);
            ticks.Clear();Root.RemoveFromHierarchy();
        }
        public void Register(Page key,Action render)=>painters[key]=render;
        public void RegisterTick(Action<float> f)=>ticks.Add(f);
        public void Fit()=>Fit(Screen.safeArea,Screen.width,Screen.height);
        public void Fit(Rect r,int width,int height)
        {
            var w=Root.resolvedStyle.width;var h=Root.resolvedStyle.height;
            if(!(w>0&&h>0&&width>0&&height>0&&r.width>0&&r.height>0))return;
            float x=w/width,y=h/height;
            margins=new Rect(r.xMin*x,h-r.yMax*y,r.width*x,r.height*y);
            ApplyInsets(safe);
            ApplyInsets(toast.parent);
            if(Modal)ApplyInsets(curtain.Q("dialog-safe"));
            Root.EnableInClassList("compact-screen",margins.width/margins.height<1.62f||margins.width<1050);
        }
        void ApplyInsets(VisualElement target)
        {
            if(target==null||margins.width<=0)return;
            target.style.left=margins.xMin;
            target.style.right=Math.Max(0,Root.resolvedStyle.width-margins.xMax);
            target.style.top=margins.yMin;
            target.style.bottom=Math.Max(0,Root.resolvedStyle.height-margins.yMax);
        }
        public void Tick(float dt)
        {
            age+=dt;
            for(int i=0;i<ticks.Count;i++)ticks[i](age);
            modalTick?.Invoke(age);
            if(toast.childCount>0&&Time.unscaledTime>=toastUntil)toast.Clear();
        }
        public void Draw()
        {
            var key=Flow.Here;
            toast.EnableInClassList("field-toast",key==Page.Match);
            bool entering=shown!=Flow.Visit;
            if(entering){shown=Flow.Visit;age=0;focused=null;toast.Clear();}
            ticks.Clear();back=null;page.Clear();sky.Clear();CloseModal(false);
            page.style.backgroundColor=Color.clear;
            sky.style.backgroundColor=Color.clear;
            page.pickingMode=PickingMode.Ignore;
            if(!ShowAvailability(key))
            {
                if(painters.TryGetValue(key,out var draw))draw();
                else Basic();
            }
            if(Flow.Busy)
            {
                if(key==Page.SignIn||key==Page.Wallet||key==Page.Payment)WalletEclipse(key);
                // Pointer, gamepad and keyboard submit share the same lock.
                foreach(var field in page.Query<TextField>().ToList())field.SetEnabled(false);
                foreach(var button in page.Query<Button>().ToList())button.SetEnabled(false);
            }
            if(Presenter!=null)GuideDock();
            if(entering)Opened?.Invoke(key);
            if(!Modal)Focus(page,focused);
        }
        public void Redraw()=>Draw();
        void Cancel(NavigationCancelEvent e)
        {
            if(e.target is VisualElement target&&(target is TextField||target.GetFirstAncestorOfType<TextField>()!=null))return;
            e.StopPropagation();Back();
        }
        public void Back()
        {
            if(Modal){if(close!=null)close();return;}
            if(!Flow.Busy)back?.Invoke();
        }
        void Focus(VisualElement root,string id=null)
        {
            root.schedule.Execute(()=>{
                if(root.panel==null||root!=curtain&&Modal)return;
                Button pick=id==null?null:root.Q<Button>(id);
                if(pick==null||!pick.focusable||!pick.enabledInHierarchy)
                    pick=root.Query<Button>(className:"primary").Where(b=>b.focusable&&b.enabledInHierarchy).First()
                        ??root.Query<Button>().Where(b=>b.focusable&&b.enabledInHierarchy).First();
                pick?.Focus();
            });
        }
        // Entry uses the wallet. In a running match the same server error concerns the Forge.
        public static string NoticeFor(Page here,string key)
        {
            if(here==Page.Match&&key=="BALANCE_SHORT")return T("forge.earn");
            return !string.IsNullOrEmpty(key)&&Has(key)?T(key):Describe(key);
        }
        public void Alert(string key)
        {
            if(key=="EXIT_CHANGED"&&App.CanAct){ReviewDeparture(true);return;}
            Toast(NoticeFor(Flow.Here,key));
        }
        public void Toast(string value)
        {
            toast.BringToFront();toast.Clear();LabelAt(toast,value,"toast-label small strong copy");
            toastUntil=Time.unscaledTime+4;
        }
        public void CloseModal(bool restore=true)
        {
            modalTick=null;close=null;curtain.Clear();curtain.pickingMode=PickingMode.Ignore;
            page.SetEnabled(true);
            toast.EnableInClassList("field-toast",Flow.Here==Page.Match);
            if(restore){Focus(page,focused);Returned?.Invoke();}
        }
        public VisualElement ModalBox(string title,Action dismiss=null,bool lockOpen=false)
        {
            modalTick=null;curtain.Clear();toast.RemoveFromClassList("field-toast");toast.Clear();curtain.pickingMode=PickingMode.Position;
            page.SetEnabled(false);close=lockOpen?null:dismiss??(()=>CloseModal());
            var mask=Box(Box(curtain,"fill veil"),"fill middle","dialog-safe");
            ApplyInsets(mask);
            var box=Box(mask,"card popup");
            var top=Box(box,"row between break steady");
            LabelAt(top,title,"display h2 gold grow");
            if(!lockOpen)ButtonAt(top,"modal-close",T("go.close"),close,"compact flat");
            Focus(curtain);
            return box;
        }
        public Label Ask(string title,string body,string yes,Action act)
        {
            var box=ModalBox(title);box.style.maxWidth=640;
            var message=LabelAt(box,body,"body copy break");
            var row=Box(box,"row");
            ButtonAt(row,"decline",T("go.cancel"),()=>CloseModal(),"half");
            ButtonAt(row,"approve",yes,()=>{CloseModal();act();},"primary half");
            Focus(curtain,"decline");
            return message;
        }
        public static void Classes(VisualElement element,string css)
        {
            if(!string.IsNullOrEmpty(css))foreach(var c in css.Split(' '))if(c.Length>0)element.AddToClassList(c);
        }
        public static VisualElement Box(VisualElement parent,string css="",string id="")
        {
            var el=new VisualElement{name=id,pickingMode=PickingMode.Ignore};
            Classes(el,css);parent.Add(el);return el;
        }
        public static Label LabelAt(VisualElement parent,string value,string css="",string id="")
        {
            var el=new Label(value??""){name=id,enableRichText=false,pickingMode=PickingMode.Ignore};
            Classes(el,css);parent.Add(el);return el;
        }
        public static VisualElement Picture(VisualElement p,Texture2D image,string css="",string id="")
        {
            var view=Box(p,css,id);
            if(image)view.style.backgroundImage=image;
            return view;
        }
        public Button ButtonAt(VisualElement p,string id,string text,Action action,string css="")
        {
            var b=new Button{name=id,text=text,enableRichText=false};
            Classes(b,"button "+css);p.Add(b);
            b.clicked+=()=>{
                if(b.panel==null||!b.enabledInHierarchy)return;
                if(!Modal)focused=id;
                Sound?.Invoke();action();
            };
            return b;
        }
        Button Btn(VisualElement p,string key,Action action,string css="")=>ButtonAt(p,key,T(key),action,css);
        static ScrollView Scroll(VisualElement p,string css="grow")
        {
            var s=new ScrollView(ScrollViewMode.Vertical){horizontalScrollerVisibility=ScrollerVisibility.Hidden};
            s.style.minHeight=0;s.style.flexShrink=1;Classes(s,css);
            s.touchScrollBehavior=ScrollView.TouchScrollBehavior.Clamped;
            p.Add(s);return s;
        }
        TextField Field(VisualElement p,string id,string value,int cap,Action<string> setter)
        {
            LabelAt(p,T(id),"small gold strong");
            var f=new TextField{value=value??"",maxLength=cap,name=id};
            f.RegisterValueChangedCallback(e=>setter(e.newValue));
            f.AddToClassList("field");p.Add(f);return f;
        }
        public static VisualElement Bar(VisualElement p,float portion,string id="")
        {
            var bg=Box(p,"track",id);
            var fg=Box(bg,"fillbar");Meter(fg,portion);return fg;
        }
        public static void Meter(VisualElement fill,float amount)=>fill.style.width=Length.Percent(Mathf.Clamp01(amount)*100);
        void DebugTap()
        {
            if(Time.unscaledTime-tapped>1)taps=0;
            tapped=Time.unscaledTime;
            if(++taps>=5){taps=0;DebugRequested?.Invoke();}
        }
        void ModeTag(VisualElement el)
        {
            var label=LabelAt(el,T(App.Guided?"mode.demo":App.Live?(App.DevnetWallet?"online.solana":"mode.live"):"mode.mock"),"kicker pill","mode");
            label.pickingMode=PickingMode.Position;
            label.RegisterCallback<PointerDownEvent>(_=>DebugTap());
        }
        void Footer(VisualElement parent)
        {
            var foot=Box(parent,"footer");
            if(Presenter!=null){foot.style.height=62;return;}
            ModeTag(foot);
            LabelAt(foot,T("money.note"),"small quiet");
        }
        VisualElement Sheet(Action previous,string title=null,bool hero=false)
        {
            Sky(false,hero);
            page.pickingMode=PickingMode.Position;
            var top=Box(page,"topbar");
            if(previous!=null){back=previous;Btn(top,"go.back",previous,"compact outline").SetEnabled(!Flow.Busy);}
            LabelAt(top,title??T("screen."+Flow.Here),"display h1 gap grow");
            Brand(top);
            var content=Box(page,"main");
            Footer(page);
            return Box(content,"group grow");
        }
        VisualElement Card(string caption,Action previous)
        {
            var c=Sheet(previous);
            c.AddToClassList("middle");
            var box=Box(c,"card tray");
            box.style.maxHeight=Length.Percent(100);
            LabelAt(box,T(caption),"kicker break");
            var body=Scroll(box);
            Status(body);
            return body;
        }
        void Status(VisualElement p)
        {
            if(Flow.State==PanelState.Error)
                LabelAt(p,Describe(Flow.Message),"warning copy bad small","error");
            else if(Flow.Busy)
                LabelAt(p,T(Has(Flow.Message??"")?Flow.Message:"state.loading"),"gold copy break","pending");
        }
        void Basic()
        {
            var body=Card("game",null);
            if(Flow.Busy){Pulse(body);return;}
            if(Flow.State==PanelState.Empty)LabelAt(body,T("state.empty"),"copy");
            if(Flow.Here==Page.Update||Flow.Here==Page.Maintenance||Flow.Here==Page.Error||Flow.Here==Page.Offline)
            {
                Btn(body,"go.retry",()=>_ = App.RetryBoot(),"primary");
                if(App.Live)Btn(body,"server.switch",Servers,"outline");
                if(Flow.Here==Page.Error&&App.Rules!=null&&!App.InRoom&&App.Account?.queued!=true)
                    Btn(body,"go.end",LogOut,"outline");
            }
            else if(Flow.Allows(Page.Home))Btn(body,"go.home",()=>App.Go(Page.Home));
        }
        void Pulse(VisualElement p)
        {
            var track=Box(p,"track space");var light=Box(track,"fillbar");
            light.style.width=Length.Percent(28);
            RegisterTick(t=>light.style.left=Length.Percent(36+36*Mathf.Sin(t*3.7f)));
        }
        void Brand(VisualElement p)
        {
            var group=Box(p,"row");
            LabelAt(group,T("game.brand"),"kicker");
            var seal=new Seal(4){pickingMode=PickingMode.Ignore};
            seal.style.width=48;seal.style.height=48;group.Add(seal);
        }
        void RegisterPages()
        {
            Register(Page.Tutorial,TrainingPage);Register(Page.Practice,PracticePage);
            Register(Page.Intro,Prologue);Register(Page.Title,Title);Register(Page.Boot,Boot);Register(Page.Notice,Notice);
            Register(Page.SignIn,SignIn);Register(Page.Setup,Setup);Register(Page.Home,Home);
            Register(Page.Wallet,WalletPage);Register(Page.Stake,StakePage);
            Register(Page.Loading,LoadingPage);Register(Page.Match,FieldPage);
            Register(Page.Queue,QueuePage);Register(Page.Draft,DraftPage);Register(Page.Payment,PaymentPage);
            RegisterEndings();RegisterRecords();Register(Page.Codex,Codex);
            Register(Page.Settings,Settings);Register(Page.Credits,Credits);
        }
    }
}
