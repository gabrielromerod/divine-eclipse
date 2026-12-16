using DivineEclipse.Arena;
using UnityEngine;
using UnityEngine.UIElements;
using Object=UnityEngine.Object;

namespace DivineEclipse.Visuals
{
    // One pooled model per participant. A hidden opponent has no world label or live transform updates.
    internal sealed class PracticeActor
    {
        readonly Fighter unit;
        readonly Animator animator;
        readonly GameObject model;
        readonly int idle,run,react,death;
        readonly int[] actions=new int[4];
        readonly float height;
        int pose;
        bool seen,showDeath;
        double holdUntil,fallUntil;
        VisualElement plate,bar;
        Label caption;
        int lastHp=-1,lastLevel=-1,lastSide=-1;
        bool returning;
        public Transform Body=>model.transform;
        public bool Visible=>model.activeSelf;

        public PracticeActor(Fighter fighter,PracticeCatalog catalog,Transform parent)
        {
            unit=fighter;
            model=Object.Instantiate(unit.Hero?catalog.Champion(unit.Name).prefab:catalog.Creature(unit.Name),parent);
            model.name=$"DE_{unit.Name}_{unit.Id}";
            animator=model.GetComponentInChildren<Animator>();
            animator.applyRootMotion=false;
            animator.keepAnimatorStateOnDisable=true;
            // Only the shared session can emit a release. Imported preview events otherwise duplicate the FX.
            animator.fireEvents=false;
            int State(string key)=>Animator.StringToHash("Base Layer."+(unit.Hero?"DE_"+unit.Name+"_Anim_":"")+key);
            idle=State("Idle");run=State("Run");react=State("HitReact");death=State("Death");
            actions[0]=State(unit.Hero?"BasicAttack":"Attack");
            if(unit.Hero){actions[1]=State("H1");actions[2]=State("H2");}
            if(unit.Hero||unit.Kind==Camp.Boss)actions[3]=State(unit.Hero?"Ultimate":"Special");
            float top=0;
            foreach(var r in model.GetComponentsInChildren<SkinnedMeshRenderer>())
                top=Mathf.Max(top,r.bounds.max.y-model.transform.position.y);
            height=unit.Hero?2.65f:Mathf.Clamp(top+.25f,1.45f,4.75f);
            model.SetActive(false);
        }
        void Animate(int state,float blend=.075f,bool again=false)
        {
            if(!Visible||(!again&&state==pose))return;
            if(pose==0)animator.Play(state,0,0);
            else animator.CrossFadeInFixedTime(state,blend,0,0);
            pose=state;
        }
        public void Cue(Notice n,double now)
        {
            if(n.kind==Signal.Respawn){fallUntil=holdUntil=0;showDeath=false;pose=0;return;}
            if(!Visible)return;
            if(n.kind==Signal.Start)
            {
                Animate(actions[n.slot],.045f,true);
                holdUntil=now+n.amount+.23;
                animator.speed=1;
            }
            if(n.kind==Signal.Damage && n.other>=0 && n.amount>0 && now>=holdUntil && !unit.Busy)
            {
                Animate(react,.04f,true);holdUntil=now+.19;animator.speed=1;
            }
            if(n.kind==Signal.Defeat)
            {
                showDeath=seen;
                Animate(death,.06f);animator.speed=1;fallUntil=now+1.75;
            }
        }
        public void Sync(PracticeSession game,float dt,bool snap)
        {
            seen=game.Sees(game.Player,unit);
            bool visible=unit.Alive?seen:showDeath&&game.Clock.Now<fallUntil;
            if(visible!=Visible)
            {
                model.SetActive(visible);pose=0;snap=true;
                if(!visible && plate!=null)plate.style.display=DisplayStyle.None;
            }
            if(!visible)return;
            ArenaFooting.At(unit.position,out var at);
            var dir=ArenaFooting.World(unit.direction);
            var heading=dir.sqrMagnitude<.001f?Body.rotation:Quaternion.LookRotation(dir);
            // Interpolate the visual, never the authoritative point or its capsule.
            float k=snap || (Body.position-at).sqrMagnitude>1?1:1-Mathf.Exp(-39*dt);
            Body.SetPositionAndRotation(Vector3.Lerp(Body.position,at,k),
                Quaternion.Slerp(Body.rotation,heading,snap?1:1-Mathf.Exp(-25*dt)));
            if(!unit.Alive)return;
            if(pose==0 && unit.Busy)Animate(actions[unit.slot]);
            if(game.Clock.Now<holdUntil || unit.Busy)return;
            Animate(unit.moving?run:idle);
            animator.speed=unit.moving && unit.Hero?unit.Speed/unit.Stats.speed:1;
        }
        void Tag(VisualElement parent)
        {
            plate=new VisualElement{name="unit-"+unit.Id,pickingMode=PickingMode.Ignore};
            plate.AddToClassList("tag");
            caption=new Label{pickingMode=PickingMode.Ignore};
            bar=new VisualElement{pickingMode=PickingMode.Ignore};
            plate.Add(caption);plate.Add(bar);parent.Add(plate);
            lastSide=lastLevel=lastHp=-1;
        }
        public void DrawTag(PracticeSession game,Camera cam,VisualElement parent)
        {
            if(unit==game.Player||parent?.panel==null)return;
            if(!Visible || !seen || !unit.Alive)
            {
                if(plate!=null)plate.style.display=DisplayStyle.None;
                return;
            }
            if(plate?.parent!=parent)Tag(parent);
            var point=RuntimePanelUtils.CameraTransformWorldToPanel(parent.panel,
                Body.position+Vector3.up*height,cam);
            Vector2 p=parent.WorldToLocal(point);
            bool onScreen=p.x>=42 && p.x<parent.contentRect.width-42 && p.y>24 && p.y<parent.contentRect.height-18;
            plate.style.display=onScreen?DisplayStyle.Flex:DisplayStyle.None;
            if(!onScreen)return;
            plate.style.translate=new Translate(p.x-42,p.y-22);
            int side=game.Ally(game.Player,unit)?1:unit.Kind==Camp.Boss?2:unit.Kind==Camp.Buff?3:0;
            if(side!=lastSide || returning!=unit.returning || lastLevel!=unit.Xp.Level)
            {
                Color fillColor=unit.returning?Color.gray:side==1?new Color32(68,225,212,255):
                    side==2?new Color32(255,180,72,255):side==3?new Color32(94,176,252,255):new Color32(253,88,85,255);
                bar.style.backgroundColor=fillColor;
                caption.text=unit.returning?"Returning":unit.Hero?unit.Name+"  "+unit.Xp.Level:
                    unit.Name+(unit.Kind==Camp.Buff?"  +":"");
                lastLevel=unit.Xp.Level;lastSide=side;returning=unit.returning;
            }
            int fill=Mathf.CeilToInt(unit.hp/unit.MaxHp*100);
            if(fill!=lastHp){bar.style.width=Length.Percent(fill);lastHp=fill;}
        }
        public void Freeze(bool value)
        {
            if(!Visible)return;
            if(value)animator.speed=0;
            else animator.speed=1;
        }
    }
}
