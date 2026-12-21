using static DivineEclipse.Arena.Words;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Arena.UI
{
    // UI Toolkit only reports intent. The session, including the clock, lives outside this panel.
    [RequireComponent(typeof(PanelRenderer))]
    public sealed class PracticeHud : MonoBehaviour
    {
        // Use the same visibility, obstruction and range checks as a touch tap.
        public static Fighter QuickTarget(PracticeSession game,int slot,double elapsed,float tapWindow)
        {
            if(elapsed>tapWindow)return null;
            var caster=game.Player;
            var spec=caster.Kit.actions[slot];
            if(spec.self || spec.shape==Shape.Aid || !spec.Offensive)return null;
            return game.Assisted(caster,game.Reach(caster,slot));
        }

        public PracticeCatalog catalog;
        public event Action<string,int> Enter;
        public event Action Skip,Pause,Resume,Exit;
        public event Action<int,Vector2> ActionReleased;
        public string Selection { get; private set; }="Zeus";
        public int Count { get; private set; }
        public Vector2 Stick { get; private set; }
        public Vector2 Drag { get; private set; }
        public int Aiming { get; private set; }=-1;
        public bool Attacking { get; private set; }
        public VisualElement Root { get; private set; }
        public VisualElement Tags { get; private set; }
        public bool Active=>session!=null && !paused && !session.Finished;
        readonly string[] regions={"Greek","Japanese","Inca","Egyptian"};
        readonly Dictionary<string,Button> cards=new Dictionary<string,Button>();
        readonly Dictionary<string,Label> labels=new Dictionary<string,Label>();
        readonly VisualElement[] icons=new VisualElement[4],casts=new VisualElement[4];
        readonly Label[] names=new Label[4],notes=new Label[4],times=new Label[4];
        readonly StringBuilder sentence=new StringBuilder(160);
        PracticeSession session;
        PanelRenderer panel;
        int lastVersion=-1,moveId=-1,aimId=-1,attackId=-1;
        bool paused;
        VisualElement safe,menu,game,stick,nub,modal,radar,hp,xp;
        Button map,skip;
        double hideAt;

        void Awake()
        {
            Count=catalog.settings.combat.defaultRivals==3?3:11;
            panel=GetComponent<PanelRenderer>();
            panel.RegisterUIReloadCallback(Bind);
        }
        void OnDestroy()
        {
            if(panel)panel.UnregisterUIReloadCallback(Bind);
        }
        static void Toggle(VisualElement v,bool show)=>v.EnableInClassList("hidden",!show);
        static VisualElement Add(VisualElement parent,VisualElement child,params string[] classes)
        {
            foreach(string c in classes)child.AddToClassList(c);
            parent.Add(child);
            return child;
        }
        static Label Text(VisualElement group,string value,params string[] classes)
            =>(Label)Add(group,new Label(value){pickingMode=PickingMode.Ignore},classes);
        void ButtonAction(string id,Action action)
        {
            var b=Root.Q<Button>(id);
            b.focusable=false;
            b.clicked+=action;
        }
        void Bind(PanelRenderer sender,VisualElement root,int version)
        {
            if(lastVersion==version)return;
            lastVersion=version;
            Root=root.Q("practice");
            // On Metal in this Editor the advanced renderer stretched the glyphs in the scene.
            // Scope the standard generator to practice. The shared theme stays untouched.
            Root.style.unityTextGenerator=TextGeneratorType.Standard;
            // Static labels and controls have stable names in the UXML.
            Root.Query<TextElement>().ForEach(node=>{
                if(string.IsNullOrEmpty(node.name))return;
                string key="practice."+(node.name.StartsWith("practice-",StringComparison.Ordinal)?node.name.Substring(9):node.name);
                if(Has(key))node.text=T(key);
            });
            labels.Clear();
            Root.Query<Label>().ForEach(l=>{if(!string.IsNullOrEmpty(l.name))labels[l.name]=l;});
            safe=Root.Q("safe");menu=Root.Q("selection");game=Root.Q("game");
            stick=Root.Q("stick");nub=Root.Q("nub");modal=Root.Q("modal");
            radar=Root.Q("radar");map=Root.Q<Button>("map");
            hp=Root.Q("hp");xp=Root.Q("xp");skip=Root.Q<Button>("skip");
            Tags=Root.Q("tags");
            Root.RegisterCallback<GeometryChangedEvent>(_=>Layout());
            safe.RegisterCallback<GeometryChangedEvent>(e=>{
                float k=Mathf.Min(e.newRect.width/1280,e.newRect.height/720);
                menu.style.scale=new Scale(Vector3.one*k);
                safe.EnableInClassList("compact",e.newRect.width<1050 || e.newRect.height<560);
            });
            ButtonAction("few",()=>Population(3));
            ButtonAction("many",()=>Population(11));
            ButtonAction("enter",Confirm);
            ButtonAction("skip",()=>Skip?.Invoke());
            ButtonAction("pause",()=>Pause?.Invoke());
            ButtonAction("resume",()=>Resume?.Invoke());
            ButtonAction("choose",()=>Exit?.Invoke());
            ButtonAction("restart",Confirm);
            ButtonAction("map",ToggleMap);
            radar.generateVisualContent+=c=>Compass.Draw(c,session);
            Root.Q("seal").generateVisualContent+=Compass.Emblem;
            stick.generateVisualContent+=Compass.Arrows;
            BindStick();
            MakeRoster();
            for(int i=0;i<4;i++){MakeRow(i);MakeAction((i+1)%4);}
            Population(Count);
            Select(Selection);
            Show(session,paused);
            Toggle(Root,true);
        }
        public void OfferHome(Action leave)
        {
            // The standalone arena has no Menu to return to.
            if(Root.Q("exit-selection")!=null)return;
            var selection=new Button(leave){name="exit-selection",text=T("practice.back"),focusable=false};
            selection.style.width=152;selection.style.height=44;selection.style.marginLeft=24;
            menu.Q(className:"heading").Add(selection);
            modal.Q(className:"dialog").Add(new Button(leave){name="exit-practice",text=T("practice.back"),focusable=false});
        }
        Rect lastSafeArea;
        void LateUpdate()
        {
            if(safe!=null&&Screen.safeArea!=lastSafeArea)Layout();
        }
        void Layout()
        {
            lastSafeArea=Screen.safeArea;
            Fit(lastSafeArea,Screen.width,Screen.height);
        }
        public void Fit(Rect r,int width,int height)
        {
            var size=Root.contentRect.size;
            if(width<=0||height<=0||r.width<=0||r.height<=0)return;
            safe.style.left=size.x*r.xMin/width;
            safe.style.right=size.x*(1-r.xMax/width);
            safe.style.top=size.y*(1-r.yMax/height);
            safe.style.bottom=size.y*r.yMin/height;
        }
        void MakeRoster()
        {
            cards.Clear();
            for(int i=0;i<regions.Length;i++)
            {
                var col=Add(Root.Q("grid"),new VisualElement(),"column");
                Text(col,T("realm."+regions[i]).ToUpperInvariant(),"realm","realm-"+i);
                foreach(var kit in catalog.settings.combat.roster.Where(c=>c.region==i).OrderBy(c=>c.role))
                {
                    var id=kit.id;
                    var card=new Button(()=>Select(id)){name="pick-"+id,focusable=false};
                    cards.Add(id,card);
                    Add(col,card,"card");
                    var face=Add(card,new VisualElement{pickingMode=PickingMode.Ignore},"face");
                    face.style.backgroundImage=catalog.Champion(id).portrait;
                    Text(card,T("hero."+id),"card-name");
                }
            }
        }
        void MakeRow(int slot)
        {
            var row=Add(Root.Q("kit"),new VisualElement(),"row","action");
            icons[slot]=Add(row,new VisualElement(),"glyph");
            var info=Add(row,new VisualElement(),"grow");
            names[slot]=Text(info,"","bold");
            notes[slot]=Text(info,"","small");
            Text(row,T("input."+slot),"key");
        }
        public void Population(int number)
        {
            Count=number;
            Root.Q("few").EnableInClassList("selected",Count==3);
            Root.Q("many").EnableInClassList("selected",Count==11);
        }
        public void Select(string id)
        {
            Selection=id;
            var tuning=catalog.settings.combat;
            var kit=Array.Find(tuning.roster,c=>c.id==id);
            var art=catalog.Champion(id);
            var stats=tuning.Stats(kit.role);
            foreach(var card in cards)card.Value.EnableInClassList("selected",card.Key==id);
            Root.Q("portrait").style.backgroundImage=art.portrait;
            labels["champion"].text=T("hero."+id);
            labels["role"].text=T("common.name",T("realm."+regions[kit.region]),T("role."+kit.role)).ToUpperInvariant();
            labels["stats"].text=T("practice.stats",stats.hp,stats.speed);
            labels["range"].text=T("practice.range",stats.range);
            for(int i=0;i<4;i++)
            {
                var a=kit.actions[i];
                icons[i].style.backgroundImage=art.icons[i];
                names[i].text=T("ability."+id+"."+i);
                notes[i].text=Describe(a,i,stats);
            }
        }
        string Describe(ActionSpec a,int slot,ClassStats stats)
        {
            string target=a.self?"Self":a.shape==Shape.Aid?(a.group?"Allies":"Ally"):a.shape.ToString();
            float hit=slot==0?stats.damage:a.damage;
            string effect=hit>0?T("skill.damage",hit):a.heal>0?T("skill.heal",a.heal):
                a.shield>0?T("skill.shield",a.shield):T("skill.guard");
            string side=a.chains>0?"chain":a.slow>0?"slow":a.root>0?"root":a.blind>0?"blind":
                a.selfHeal>0?"selfHeal":a.drain>0?"drain":a.haste>0?"haste":a.vulnerable>0?"expose":null;
            if(side!=null)effect=T("skill."+side,effect);
            string duration=slot==0?T("skill.rate",stats.frequency):T("skill.recast",a.cooldown);
            return T("skill.summary",T("shape."+target),effect,duration);
        }
        public void ControllerHints(bool connected)
        {
            if(!labels.ContainsKey("practice-keyboard"))return;
            labels["practice-keyboard"].text=T(connected?"practice.gamepad":"practice.keyboard");
            labels["practice-drag"].text=T(connected?"practice.padFight":"practice.drag");
            if(session==null||!paused&&!session.Finished)return;
            labels["totals"].text=connected?T(session.Finished?"practice.padDone":"practice.padPause"):
                T("practice.summary",session.Player.Xp.Experience,session.Player.clears,session.Player.defeats);
        }
        public void ToggleMap()
        {
            map.ToggleInClassList("expanded");
            Toggle(Root.Q("pause"),!map.ClassListContains("expanded"));
        }
        public void StepChoice(int horizontal,int vertical)
        {
            // Traverse the same four columns and four rows as the visible portrait grid.
            var order=Root.Q("grid").Query<Button>().ToList();
            int i=order.FindIndex(x=>x==cards[Selection]);
            if(i<0||order.Count!=16)return;
            var pick=order[4*((i/4+horizontal+4)%4)+(i+vertical+4)%4];
            Select(pick.name.Substring("pick-".Length));
        }
        public void Confirm()=>Enter?.Invoke(Selection,Count);

        // Capture one pointer per gesture so moving, attacking and aiming can overlap on a phone.
        void BindStick()
        {
            void Position(Vector2 at)
            {
                var v=Vector2.ClampMagnitude((at-stick.worldBound.center)/44,1);
                Stick=new Vector2(v.x,-v.y);
                nub.style.translate=new Translate(v.x*36,v.y*36);
            }
            stick.RegisterCallback<PointerDownEvent>(e=>{
                if(!Active || moveId!=-1 || e.button!=0)return;
                moveId=e.pointerId;stick.CapturePointer(moveId);Position(e.position);
            });
            stick.RegisterCallback<PointerMoveEvent>(e=>{if(moveId==e.pointerId)Position(e.position);});
            stick.RegisterCallback<PointerUpEvent>(e=>{
                if(e.pointerId!=moveId)return;
                stick.ReleasePointer(moveId);ReleaseStick();
            });
            stick.RegisterCallback<PointerCaptureOutEvent>(e=>{if(e.pointerId==moveId)ReleaseStick();});
        }
        void ReleaseStick()
        {
            Stick=default;moveId=-1;nub.style.translate=new Translate(0,0);
        }
        void MakeAction(int slot)
        {
            var element=casts[slot]=Add(Root.Q("hotbar"),new VisualElement{name="cast-"+slot},"cast");
            if(slot==0)element.AddToClassList("basic");
            times[slot]=Text(element,"","cool","cover","center");
            Text(element,T("input."+slot),"shortcut");
            Vector2 origin=default;
            void Aim(Vector2 at)
            {
                var v=Vector2.ClampMagnitude((at-origin)/97,1);
                Drag=new Vector2(v.x,-v.y);
            }
            element.RegisterCallback<PointerDownEvent>(e=>{
                if(!Active || e.button!=0)return;
                if(slot==0)
                {
                    if(attackId!=-1)return;
                    attackId=e.pointerId;Attacking=true;
                }
                else
                {
                    if(aimId!=-1)return;
                    aimId=e.pointerId;Aiming=slot;origin=e.position;Aim(origin);
                    Hint(slot);
                }
                element.CapturePointer(e.pointerId);
                element.AddToClassList("aiming");
            });
            element.RegisterCallback<PointerMoveEvent>(e=>{
                if(slot==Aiming && aimId==e.pointerId)Aim(e.position);
            });
            element.RegisterCallback<PointerUpEvent>(e=>{
                if(slot==0?attackId!=e.pointerId:aimId!=e.pointerId)return;
                if(slot!=0)Aim(e.position);
                var target=slot==0?default:Drag;
                element.ReleasePointer(e.pointerId);
                ReleaseButton(slot);
                if(Active)ActionReleased?.Invoke(slot,target);
            });
            element.RegisterCallback<PointerCaptureOutEvent>(e=>{
                if((slot==0?attackId:aimId)==e.pointerId)ReleaseButton(slot);
            });
        }
        void ReleaseButton(int slot)
        {
            casts[slot].RemoveFromClassList("aiming");
            if(slot==0){attackId=-1;Attacking=false;}
            else {aimId=-1;Aiming=-1;Drag=default;Hint(-1);}
        }
        public void CancelGestures()
        {
            if(Root==null)return;
            if(moveId!=-1)stick.ReleasePointer(moveId);
            if(attackId!=-1)casts[0].ReleasePointer(attackId);
            if(aimId!=-1)casts[Aiming].ReleasePointer(aimId);
            ReleaseStick();ReleaseButton(0);if(Aiming>=0)ReleaseButton(Aiming);
        }
        public void Hint(int slot)
        {
            var hint=labels["aim-info"];
            Toggle(hint,slot>0);
            if(slot<1)return;
            var a=session.Player.Kit.actions[slot];
            hint.text=T("common.name",T("ability."+session.Player.Name+"."+slot),
                T(a.self?"shape.Self":a.shape==Shape.Aid&&!a.group?"shape.Ally":"practice.cast"));
        }
        public bool OverControl(Vector2 screen)
        {
            if(Root?.panel==null)return false;
            var p=RuntimePanelUtils.ScreenToPanel(Root.panel,new Vector2(screen.x,Screen.height-screen.y));
            var hit=Root.panel.Pick(p);
            return hit!=null && Root.Contains(hit);
        }

        public void Show(PracticeSession value,bool pause=false)
        {
            bool fresh=value!=session;
            session=value;paused=pause;
            if(Root==null)return;
            CancelGestures();Hint(-1);
            bool choose=session==null;
            bool summary=!choose && (pause || session.Finished);
            Toggle(game,!choose && !summary);Toggle(modal,summary);
            Toggle(menu,choose);Toggle(Root.Q("sky"),choose);
            if(fresh)
            {
                map.RemoveFromClassList("expanded");Toggle(Root.Q("pause"),true);
                hideAt=0;Tags.Clear();
            }
            if(choose)return;
            var u=session.Player;
            var art=catalog.Champion(u.Name);
            labels["player-name"].text=T("hero."+u.Name);
            Root.Q("avatar").style.backgroundImage=art.portrait;
            for(int i=0;i<4;i++)casts[i].style.backgroundImage=art.icons[i];
            if(summary)
            {
                labels["recap"].text=T("common.name",T("hero."+u.Name).ToUpperInvariant(),TimeText(session.Clock.MatchSeconds));
                labels["outcome"].text=T(!u.Alive?"practice.defeat":session.Finished?"practice.complete":"practice.paused");
                labels["totals"].text=T("practice.summary",u.Xp.Experience,u.clears,u.defeats);
                Toggle(Root.Q("resume"),!session.Finished);
                Root.Q("restart").EnableInClassList("primary",session.Finished);
            }
            else Refresh();
        }
        public void Toast(string message,float seconds=2)
        {
            if(session==null || Root==null)return;
            labels["toast"].text=message;
            hideAt=session.Clock.Now+seconds;
            Toggle(labels["toast"],true);
        }
        static string TimeText(double t)=>Timer((long)t);
        public void Refresh()
        {
            if(!Active||Root==null)return;
            var clock=session.Clock;
            var u=session.Player;
            var xpRules=session.Awards;
            int level=u.Xp.Level;
            var milestones=xpRules.thresholds;
            int start=milestones[level-1];
            bool full=level>=milestones.Length;
            string progress=full?T("practice.max",u.Xp.Experience):T("practice.xp",u.Xp.Experience,milestones[level]);
            labels["level"].text=T("hud.unlock",level);
            labels["hp-text"].text=T(u.shield>0?"practice.shielded":"common.units",Mathf.CeilToInt(u.hp),Mathf.CeilToInt(u.MaxHp),Mathf.CeilToInt(u.shield));
            labels["xp-text"].text=progress;
            hp.style.width=Length.Percent(100*u.hp/u.MaxHp);
            hp.EnableInClassList("critical",u.hp<.25f*u.MaxHp);
            xp.style.width=Length.Percent(full?100:100f*(u.Xp.Experience-start)/(milestones[level]-start));
            labels["phase"].text=clock.Combat?T("practice.combat",Math.Ceiling(clock.Radius)):T("phase.Preparation");
            // Preparation counts down to the fight. In the fight the clock counts down to the end of the match.
            labels["time"].text=TimeText(Math.Max(0,(clock.Combat?clock.DurationSeconds:clock.PreparationSeconds)-clock.MatchSeconds));
            // In a server match the countdown alone ends preparation, so there is no skip button.
            Toggle(skip,!clock.Combat && !session.Versus);
            Toggle(labels["toast"],clock.Now<hideAt);
            for(int i=0;i<4;i++)
            {
                bool locked=!u.Xp.Unlocked(i);
                float left=Prediction!=null?Prediction.Remaining(i):u.Remaining(i);
                Toggle(times[i],locked || left>0);
                if(!locked && left<=0){casts[i].RemoveFromClassList("dim");continue;}
                times[i].EnableInClassList("locked",locked);
                times[i].text=locked?Words.T("hud.unlock",i==2?2:4):left>0?T("practice.cool",left):"";
                casts[i].EnableInClassList("dim",locked || left>0);
            }
            Region(u,clock);
            radar.MarkDirtyRepaint();
        }
        /// <summary>Set in a networked match: the cooldown shown is the larger of the server's and the predicted one.</summary>
        [NonSerialized] public CastPrediction Prediction;
        void Region(Fighter u,PracticeClock clock)
        {
            var g=u.ground;
            int r=g.region;
            bool storm=g.charged && !g.trail;
            bool outside=clock.Combat && u.position.Length>clock.Radius;
            string terrain=storm?T("ground.storm"):g.high?T("ground.high"):u.Hidden?T("ground.hide"):
                g.cover!=0?T("status.Revealed"):g.speed<1?T("ground.sand",1-g.speed):g.trail?T("ground.trail"):"";
            string location=T("ground."+r);
            labels["location"].text=terrain==""?location:T("common.name",location,terrain);
            labels["location"].EnableInClassList("alert",storm);
            var weather=clock.Event(r);
            string warning=outside?T("ground.outside"):weather==Weather.Warning
                ?T("ground.soon",T("weather."+r),Math.Ceiling(session.Climate.eventInterval-clock.Cycle))
                :weather==Weather.Active?T("weather."+r):"";
            labels["warning"].text=warning;Toggle(labels["warning"],warning.Length>0);
            sentence.Clear();
            void State(string name,double until)
            {
                if(clock.Now>=until)return;
                if(sentence.Length>0)sentence.Append("   ").Append(T("practice.divider")).Append("   ");
                sentence.Append(T("practice.until",T(name),(int)Math.Ceiling(until-clock.Now)));
            }
            for(int i=0;i<4;i++)State("blessing."+i,u.blessing[i]);
            State("status.Cooldowns",u.buffEnd);
            if(u.shield>0)State("status.Shield",u.shieldEnd);
            State("status.Slowed",u.slowEnd);State("status.Haste",u.hasteEnd);State("status.Fortified",u.resistEnd);
            State("status.Exposed",u.vulnerableEnd);State("status.Blinded",u.blindEnd);State("status.Rooted",u.rootEnd);
            if(g.cover!=0)State("status.Revealed",u.revealed);
            Toggle(labels["effects"],sentence.Length>0);
            if(sentence.Length>0)labels["effects"].text=sentence.ToString();
        }
    }
}
