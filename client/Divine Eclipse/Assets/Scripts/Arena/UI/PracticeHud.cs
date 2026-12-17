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
        readonly string[] places={"Olympus","Shrines","Andes","Desert","Sanctuary"};
        readonly string[] keys={"Space","Q","E","R"};
        readonly string[] effects={"Strength","Healing","Vitality","Resistance"};
        readonly string[] forecasts={"Lightning","Fog","Landslide","Sandstorm"};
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
            ButtonAction("map",()=>{
                map.ToggleInClassList("expanded");Toggle(Root.Q("pause"),!map.ClassListContains("expanded"));
            });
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
        void Layout()
        {
            Rect r=Screen.safeArea;
            var size=Root.contentRect.size;
            if(Screen.width<=0 || Screen.height<=0 || r.width==0)return;
            safe.style.left=size.x*r.xMin/Screen.width;
            safe.style.right=size.x*(1-r.xMax/Screen.width);
            safe.style.top=size.y*(1-r.yMax/Screen.height);
            safe.style.bottom=size.y*r.yMin/Screen.height;
        }
        void MakeRoster()
        {
            cards.Clear();
            for(int i=0;i<regions.Length;i++)
            {
                var col=Add(Root.Q("grid"),new VisualElement(),"column");
                Text(col,regions[i].ToUpperInvariant(),"realm","realm-"+i);
                foreach(var kit in catalog.settings.combat.roster.Where(c=>c.region==i).OrderBy(c=>c.role))
                {
                    var id=kit.id;
                    var card=new Button(()=>Select(id)){name="pick-"+id,focusable=false};
                    cards.Add(id,card);
                    Add(col,card,"card");
                    var face=Add(card,new VisualElement{pickingMode=PickingMode.Ignore},"face");
                    face.style.backgroundImage=catalog.Champion(id).portrait;
                    Text(card,id,"card-name");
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
            Text(row,keys[slot],"key");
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
            labels["champion"].text=id;
            labels["role"].text=$"{regions[kit.region]}   /   {kit.role}".ToUpperInvariant();
            labels["stats"].text=$"{stats.hp:N0} HP    ·    {stats.speed:0.#} m/s";
            labels["range"].text=$"{stats.range:0.#} m basic range";
            for(int i=0;i<4;i++)
            {
                var a=kit.actions[i];
                icons[i].style.backgroundImage=art.icons[i];
                names[i].text=a.name;
                notes[i].text=Describe(a,i,stats);
            }
        }
        string Describe(ActionSpec a,int slot,ClassStats stats)
        {
            string form=a.self?"Self":a.shape==Shape.Bolt?"Projectile":a.shape==Shape.Aid
                ?(a.group?"Allies":"Self or ally"):a.shape.ToString();
            float hit=slot==0?stats.damage:a.damage;
            string effect=hit>0?$"{hit:0} damage":a.heal>0?$"{a.heal:0} healing":a.shield>0?$"{a.shield:0} shield":"Protection";
            if(a.chains>0)effect+=" + chain";
            else if(a.slow>0)effect+=" + slow";
            else if(a.root>0)effect+=" + root";
            else if(a.blind>0)effect+=" + blind";
            else if(a.selfHeal>0)effect+=" + heal";
            else if(a.drain>0)effect+=" + drain";
            else if(a.haste>0)effect+=" + haste";
            else if(a.vulnerable>0)effect+=" + expose";
            string duration=slot==0?$"{stats.frequency:0.#}/s":$"{a.cooldown:0.#}s";
            return $"{form}   ·   {effect}   ·   {duration}";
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
            Text(element,keys[slot],"shortcut");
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
            hint.text=a.name+"    /    "+(a.self?"Self":a.shape==Shape.Aid && !a.group?"Self or ally":"Release to cast");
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
            labels["player-name"].text=u.Name;
            Root.Q("avatar").style.backgroundImage=art.portrait;
            for(int i=0;i<4;i++)casts[i].style.backgroundImage=art.icons[i];
            if(summary)
            {
                labels["recap"].text=$"{u.Name.ToUpperInvariant()}    /    {TimeText(session.Clock.MatchSeconds)}";
                labels["outcome"].text=!u.Alive?"Defeated":session.Finished?"Practice complete":"Practice paused";
                labels["totals"].text=$"{u.Xp.Experience} XP    ·    {u.clears} camps    ·    {u.defeats} eliminations";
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
        static string TimeText(double t)=>$"{(int)t/60:00}:{(int)t%60:00}";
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
            string progress=full?$"{u.Xp.Experience} XP   ·   Max level":$"{u.Xp.Experience} / {milestones[level]} XP";
            labels["level"].text="Lv "+level;
            labels["hp-text"].text=$"{Mathf.CeilToInt(u.hp)} / {Mathf.CeilToInt(u.MaxHp)}"+(u.shield>0?$"   +{Mathf.CeilToInt(u.shield)}":"");
            labels["xp-text"].text=progress;
            hp.style.width=Length.Percent(100*u.hp/u.MaxHp);
            hp.EnableInClassList("critical",u.hp<.25f*u.MaxHp);
            xp.style.width=Length.Percent(full?100:100f*(u.Xp.Experience-start)/(milestones[level]-start));
            labels["phase"].text=clock.Combat?$"Combat    {Math.Ceiling(clock.Radius)} m":"Preparation";
            // Preparation counts down to the fight. In the fight the clock counts down to the end of the match.
            labels["time"].text=TimeText(Math.Max(0,(clock.Combat?clock.DurationSeconds:clock.PreparationSeconds)-clock.MatchSeconds));
            // In a server match the countdown alone ends preparation, so there is no skip button.
            Toggle(skip,!clock.Combat && !session.Versus);
            Toggle(labels["toast"],clock.Now<hideAt);
            for(int i=0;i<4;i++)
            {
                bool locked=!u.Xp.Unlocked(i);
                float left=u.Remaining(i);
                Toggle(times[i],locked || left>0);
                if(!locked && left<=0){casts[i].RemoveFromClassList("dim");continue;}
                times[i].EnableInClassList("locked",locked);
                times[i].text=locked?Words.T("hud.unlock",i==2?2:4):left>0?$"{left:0.0}":"";
                casts[i].EnableInClassList("dim",locked || left>0);
            }
            Region(u,clock);
            radar.MarkDirtyRepaint();
        }
        void Region(Fighter u,PracticeClock clock)
        {
            var g=u.ground;
            int r=g.region;
            bool storm=g.charged && !g.trail;
            bool outside=clock.Combat && u.position.Length>clock.Radius;
            string terrain=storm?"Storm damage":g.high?"High ground":u.Hidden?"Concealed":
                g.cover!=0?"Revealed":g.speed<1?$"Sand  −{(1-g.speed)*100:0}% speed":g.trail?"Trail":"";
            labels["location"].text=places[r]+(terrain==""?"":"   /   "+terrain);
            labels["location"].EnableInClassList("alert",storm);
            var weather=clock.Event(r);
            string warning=outside?"Outside the Eclipse":weather==Weather.Warning
                ?$"{forecasts[r]} in {Math.Ceiling(session.Climate.eventInterval-clock.Cycle)}s"
                :weather==Weather.Active?forecasts[r]:"";
            labels["warning"].text=warning;Toggle(labels["warning"],warning.Length>0);
            sentence.Clear();
            void State(string name,double until)
            {
                if(clock.Now>=until)return;
                if(sentence.Length>0)sentence.Append("   ·   ");
                sentence.Append(name).Append(" ").Append((int)Math.Ceiling(until-clock.Now)).Append("s");
            }
            for(int i=0;i<4;i++)State(effects[i],u.blessing[i]);
            State("Cooldowns",u.buffEnd);
            if(u.shield>0)State("Shield",u.shieldEnd);
            State("Slowed",u.slowEnd);State("Haste",u.hasteEnd);State("Fortified",u.resistEnd);
            State("Exposed",u.vulnerableEnd);State("Blinded",u.blindEnd);State("Rooted",u.rootEnd);
            if(g.cover!=0)State("Revealed",u.revealed);
            Toggle(labels["effects"],sentence.Length>0);
            if(sentence.Length>0)labels["effects"].text=sentence.ToString();
        }
    }
}
