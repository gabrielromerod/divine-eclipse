using System.Collections.Generic;
using DivineEclipse.Arena;
using static DivineEclipse.Arena.Words;
using UnityEngine.Rendering;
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
        readonly PoseFooting support;
        readonly PoseSprings springs;
        public readonly DivineMotion motion;
        readonly int idle,run,react,death;
        readonly int[] actions=new int[4];
        readonly float height;
        int pose;
        bool seen,showDeath;
        double holdUntil,fallUntil,releaseUntil;
        VisualElement plate,bar;
        Label caption;
        int armorSeen=-1;
        float hitUntil;
        int lastHp=-1,lastLevel=-1,lastSide=-1;
        bool returning;
        public Transform Body=>model.transform;
        public bool Visible=>model.activeSelf;

        public PracticeActor(Fighter fighter,PracticeCatalog catalog,Transform parent,PoseFooting.SurfaceTiles tiles=null)
        {
            unit=fighter;
            model=Object.Instantiate(unit.Hero?catalog.Champion(unit.Name).prefab:catalog.Creature(unit.Name),parent);
            model.name=$"DE_{unit.Name}_{unit.Id}";
            animator=model.GetComponentInChildren<Animator>();
            support=model.GetComponent<PoseFooting>();
            if(support)support.tiles=tiles;
            motion=model.GetComponent<DivineMotion>();
            if(unit.Hero)springs=new PoseSprings(model.transform,unit.Id,unit.Name=="Neith");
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
            {
                top=Mathf.Max(top,r.bounds.max.y-model.transform.position.y);
                if(unit.Id==0 && catalog.silhouette)AddSilhouette(r,catalog.silhouette);
            }
            height=unit.Hero?2.65f:Mathf.Clamp(top+.25f,1.45f,4.75f);
            model.SetActive(false);
        }
        // Reuse the local player's bones and mesh. No second Animator, hidden-target
        // rendering, or changes to the original model or character materials.
        static void AddSilhouette(SkinnedMeshRenderer source,Material material)
        {
            var obj=new GameObject("Local silhouette");
            obj.transform.SetParent(source.transform,false);
            var copy=obj.AddComponent<SkinnedMeshRenderer>();
            copy.sharedMesh=source.sharedMesh;
            copy.bones=source.bones;
            copy.rootBone=source.rootBone;
            copy.localBounds=source.localBounds;
            copy.shadowCastingMode=ShadowCastingMode.Off;
            copy.receiveShadows=false;
            copy.reflectionProbeUsage=ReflectionProbeUsage.Off;
            copy.lightProbeUsage=LightProbeUsage.Off;
            copy.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
            var materials=new Material[copy.sharedMesh.subMeshCount];
            for(int i=0;i<materials.Length;i++)materials[i]=material;
            copy.sharedMaterials=materials;
        }
        void Animate(int state,float blend=.075f,bool again=false)
        {
            if(!Visible||(!again&&state==pose))return;
            if(pose==0)animator.Play(state,0,0);
            else animator.CrossFadeInFixedTime(state,blend,0,0);
            pose=state;
        }
        /// <summary>Set for the local champion in a networked match. Display only.</summary>
        public CastPrediction Prediction;
        bool Busy=>Prediction!=null?Prediction.Busy(unit):unit.Busy;
        // The server refused a predicted cast: drop the windup and let the next frame blend to idle or run.
        public void CancelCast()
        {
            if(motion)motion.ResetMotion();
            releaseUntil=holdUntil=0;
        }
        public void Cue(Notice n,double now)
        {
            if(n.kind==Signal.Respawn){if(motion)motion.ResetMotion();fallUntil=holdUntil=0;showDeath=false;pose=0;return;}
            if(!Visible)return;
            if(motion)
            {
                if(n.kind==Signal.Start)motion.Charge((float)now,n.amount,n.slot);
                if(n.kind==Signal.Release || n.kind==Signal.Impact)
                {
                    ArenaFooting.At(n.point,out var point);
                    if(n.kind==Signal.Release)
                    {
                        springs.Release(n.slot);
                        motion.ConfirmRelease((float)now,n.slot,point+Vector3.up*.73f,unit.Kit.actions[n.slot].shape==Shape.Bolt);
                    }
                    else motion.Impact((float)now,point+Vector3.up*.76f);
                }
                if(n.kind==Signal.Defeat)motion.ResetMotion();
            }
            if(n.kind==Signal.Start)
            {
                Animate(actions[n.slot],.045f,true);
                releaseUntil=now+n.amount;holdUntil=releaseUntil+.23;
                animator.speed=1;
            }
            if(n.kind==Signal.Damage && n.other>=0 && n.amount>0 && now>=holdUntil && !unit.Busy)
            {
                Animate(react,.04f,true);releaseUntil=now+.09;holdUntil=now+.19;animator.speed=1;
            }
            if(n.kind==Signal.Defeat)
            {
                showDeath=seen;
                Animate(death,.06f);animator.speed=1;fallUntil=now+1.75;
            }
        }
        LineRenderer armorRing;
        // A cyan ring at the feet shows how many armor pieces are still intact (thicker is stronger).
        void ShowArmor(PracticeSession game)
        {
            int pieces=unit.Hero && unit.Id<game.Armor.Length?game.Armor[unit.Id]:0;
            if(pieces>0 && armorRing==null)
                armorRing=WorldProps.Ring(model.transform,new Color32(90,220,255,255),.95f,.08f,.1f);
            if(armorRing==null)return;
            armorRing.gameObject.SetActive(pieces>0 && unit.Alive);
            armorRing.startWidth=armorRing.endWidth=.05f+.06f*pieces;
        }
        public void Sync(PracticeSession game,float dt,bool snap,int observer=0)
        {
            seen=game.Sees(game.Units[observer],unit);
            bool visible=unit.Alive?seen:showDeath&&game.Clock.Now<fallUntil;
            if(visible!=Visible)
            {
                model.SetActive(visible);pose=0;snap=true;
                if(!visible && motion)motion.ResetMotion();
                if(!visible && plate!=null)plate.style.display=DisplayStyle.None;
            }
            if(!visible)return;
            ArenaFooting.At(unit.position,out var at);
            var dir=ArenaFooting.World(Prediction!=null&&Prediction.Enabled?Prediction.Heading:unit.direction);
            var heading=dir.sqrMagnitude<.001f?Body.rotation:Quaternion.LookRotation(dir);
            // Interpolate the visual, never the authoritative point or its capsule.
            bool local=game.Versus && unit==game.Player;
            float k=local || snap || (Body.position-at).sqrMagnitude>1?1:1-Mathf.Exp(-39*dt);
            Body.SetPositionAndRotation(Vector3.Lerp(Body.position,at,k),
                Quaternion.Slerp(Body.rotation,heading,snap?1:1-Mathf.Exp(-(local?38:25)*dt)));
            ShowArmor(game);
            springs?.Advance(dt,snap,MotionQuality.Detailed);
            bool busy=Busy;
            if(support)support.Advance(unit.moving,game.Clock.Now<holdUntil||busy,!unit.Alive,snap,dt);
            if(!unit.Alive)return;
            if(pose==0 && busy)Animate(actions[Prediction!=null&&Prediction.Posing?Prediction.Slot:unit.slot]);
            if(busy)return;
            bool resumeStride=unit.Hero && unit.moving && game.Clock.Now>=releaseUntil+.055;
            if(game.Clock.Now<holdUntil && !resumeStride)return;
            if(resumeStride)holdUntil=0;
            Animate(unit.moving?run:idle,unit.moving?.105f:.085f);
            animator.speed=unit.moving && unit.Hero?unit.Speed/unit.Stats.speed:1;
        }
        public void FitPose(ArenaStrokes strokes,float now)
        {
            if(!Visible || !support)return;
            support.Fit();
            springs?.Apply();
            strokes.Contact(support);
            if(motion)motion.Paint(strokes,now,MotionQuality.Detailed);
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
        public void DrawTag(PracticeSession game,Camera cam,VisualElement parent,List<Rect> placed)
        {
            if(unit==game.Player||parent?.panel==null)return;
            if(!Visible || !seen || !unit.Alive)
            {
                if(plate!=null)plate.style.display=DisplayStyle.None;
                return;
            }
            if(plate?.parent!=parent)Tag(parent);
            var world=Body.position+Vector3.up*height;
            Vector2 p;
            if(cam.targetTexture)
            {
                var q=cam.WorldToViewportPoint(world);
                p=new Vector2(q.x*parent.contentRect.width,(1-q.y)*parent.contentRect.height);
            }
            else p=parent.WorldToLocal(RuntimePanelUtils.CameraTransformWorldToPanel(parent.panel,world,cam));
            bool onScreen=p.x>=42 && p.x<parent.contentRect.width-42 && p.y>24 && p.y<parent.contentRect.height-18;
            plate.style.display=onScreen?DisplayStyle.Flex:DisplayStyle.None;
            if(!onScreen)return;
            // Try the closest free row first. Beside the HUD use the nearest side of
            // the group. Never paint over a control, another plate or a combat warning.
            Rect slot=default;
            bool Available(float x,float y)
            {
                slot=new Rect(x-42,y-22,86,24);
                if(slot.y<0 || slot.x<0 || slot.xMax>parent.contentRect.width ||
                   slot.yMax>parent.contentRect.height)return false;
                for(int j=0;j<placed.Count;j++)if(placed[j].Overlaps(slot))return false;
                return true;
            }
            bool found=false;
            for(int row=0;row<4 && !found;row++)
            {
                float y=p.y-row*24;
                found=Available(p.x,y);
                if(found)break;
                float left=p.x,right=p.x;
                // Slide to the nearest available edge of an occupied interval.
                for(int k=0;k<placed.Count;k++)
                {
                    var area=placed[k];
                    if(area.y>=y+2 || area.yMax<=y-22)continue;
                    if(left>area.x-44 && left<area.xMax+42){left=area.x-45;k=-1;}
                    if(right>area.x-44 && right<area.xMax+42){right=area.xMax+43;k=-1;}
                }
                bool Left()=>p.x-left<=104 && Available(left,y);
                bool Right()=>right-p.x<=104 && Available(right,y);
                found=p.x-left<right-p.x?Left()||Right():Right()||Left();
            }
            if(!found){plate.style.display=DisplayStyle.None;return;}
            placed.Add(slot);
            plate.style.translate=new Translate(slot.x,slot.y);
            int side=game.Ally(game.Player,unit)?1:unit.Kind==Camp.Boss?2:unit.Kind==Camp.Buff?3:0;
            bool armorHit=unit.visibleArmor>=0&&unit.visibleArmor<armorSeen;
            armorSeen=unit.visibleArmor;
            if(armorHit)hitUntil=Time.unscaledTime+.65f;
            if(Time.unscaledTime<hitUntil)
            {
                caption.text=T("hud.armorHit",armorSeen);
                caption.style.color=(Color)new Color32(90,220,255,255);
                lastSide=-1;
            }
            else if(side!=lastSide || returning!=unit.returning || lastLevel!=unit.Xp.Level)
            {
                caption.style.color=StyleKeyword.Null;
                Color fillColor=unit.returning?Color.gray:side==1?new Color32(68,225,212,255):
                    side==2?new Color32(255,180,72,255):side==3?new Color32(94,176,252,255):new Color32(253,88,85,255);
                bar.style.backgroundColor=fillColor;
                caption.text=unit.returning?T("practice.returning"):unit.Hero?T("practice.plate",TitleFor(unit),unit.Xp.Level):
                    unit.Kind==Camp.Buff?T("practice.buff",TitleFor(unit)):TitleFor(unit);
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
