using System.Collections.Generic;
using DivineEclipse.Arena;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace DivineEclipse.Visuals
{
    // The projected contours describe actual intent and impacts. VFX never resolve a hit.
    internal sealed class PracticeMarks
    {
        static readonly Color Gold=new Color32(255,212,91,240),Friendly=new Color32(59,253,216,243),
            Danger=new Color32(255,74,61,255),Aim=new Color32(154,231,255,245);
        sealed class Burst
        {
            public GameObject root;
            public ParticleSystem[] particles;
        }
        struct Pulse
        {
            public GroundPoint point;
            public double until;
            public float radius;
            public Color color;
        }
        readonly List<LineRenderer> lines=new List<LineRenderer>();
        readonly List<Pulse> pulses=new List<Pulse>();
        readonly Dictionary<int,Burst> effects=new Dictionary<int,Burst>();
        readonly PracticeCatalog catalog;
        readonly Transform root;
        int active;

        public PracticeMarks(PracticeCatalog book,Transform parent){catalog=book;root=parent;}
        LineRenderer Line(int count,float width,Color tint,bool loop)
        {
            if(active==lines.Count)
            {
                var obj=new GameObject("Contour "+active);
                obj.transform.SetParent(root,false);
                var stroke=obj.AddComponent<LineRenderer>();
                stroke.useWorldSpace=true;
                stroke.sharedMaterial=catalog.arc;
                stroke.shadowCastingMode=ShadowCastingMode.Off;
                stroke.receiveShadows=false;
                stroke.lightProbeUsage=LightProbeUsage.Off;
                stroke.reflectionProbeUsage=ReflectionProbeUsage.Off;
                lines.Add(stroke);
            }
            var line=lines[active++];
            line.enabled=true;line.loop=loop;line.positionCount=count;
            line.startColor=line.endColor=tint;
            line.startWidth=line.endWidth=width;
            return line;
        }
        static Vector3 At(GroundPoint point,float lift=.11f)
        {
            ArenaFooting.At(point,out var at);at.y+=lift;return at;
        }
        void Ring(GroundPoint p,float radius,Color tint,float width=.073f,float lift=.11f)
        {
            int count=radius>2?44:22;
            var line=Line(count,width,tint,true);
            for(int i=0;i<count;i++)
            {
                float a=2*Mathf.PI*i/count;
                var point=p+new GroundPoint(Mathf.Cos(a),Mathf.Sin(a))*radius;
                line.SetPosition(i,At(point,lift));
            }
        }
        void Segment(GroundPoint a,GroundPoint b,Color color,float width=.073f,float lift=.11f)
        {
            int count=Mathf.Clamp(Mathf.CeilToInt(a.Distance(b)*1.25f)+1,2,18);
            var line=Line(count,width,color,false);
            for(int i=0;i<count;i++)line.SetPosition(i,At(a+(b-a)*(i/(float)(count-1)),lift));
        }
        void Release(Fighter actor,int slot,GroundPoint target)
        {
            int key=actor.Id*4+slot;
            var art=catalog.Champion(actor.Name);
            if(!effects.TryGetValue(key,out var fx))
            {
                var model=Object.Instantiate(art.effects[slot],root);
                fx=new Burst{root=model,particles=model.GetComponentsInChildren<ParticleSystem>()};
                effects.Add(key,fx);
            }
            float length=art.traceLengths[slot];
            var offset=target-actor.position;
            var direction=offset.Length>.02f?offset.Unit:actor.direction;
            if(direction.Norm2<.001f)direction=new GroundPoint(0,1);
            fx.root.transform.SetPositionAndRotation(At(length>0?actor.position:target,.055f),
                Quaternion.LookRotation(ArenaFooting.World(direction)));
            fx.root.transform.localScale=new Vector3(1,1,length>0?Mathf.Max(.12f,offset.Length/length):1);
            foreach(var particle in fx.particles)
            {
                particle.Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);
                particle.Play(false);
            }
        }
        public void Cue(PracticeSession game,Notice n)
        {
            var u=game.Units[n.subject];
            bool seen=game.Sees(game.Player,u);
            if(n.kind==Signal.Release && u.Hero && seen)Release(u,n.slot,n.point);
            if(n.kind!=Signal.Impact && n.kind!=Signal.Heal && n.kind!=Signal.Protect && n.kind!=Signal.Damage)return;
            if(!seen && n.kind!=Signal.Impact || n.point.Distance(game.Player.position)>game.Player.ground.sight)return;
            if(n.kind==Signal.Damage && n.other<0)return;
            pulses.Add(new Pulse{point=n.point,until=game.Clock.Now+.32,radius=n.kind==Signal.Impact && n.amount>0?n.amount:.77f,
                color=n.kind==Signal.Heal||n.kind==Signal.Protect?Friendly:
                n.kind==Signal.Damage?Color.white:game.Ally(u,game.Player)?Gold:Danger});
        }
        void Outline(PracticeSession game,Fighter u,int slot,GroundPoint point,Color c)
        {
            var a=u.Kit.actions[slot];
            if(a.self)point=u.position;
            float reach=game.Reach(u,slot);
            if(point.Distance(u.position)>reach)point=u.position+(point-u.position).Unit*reach;
            if(a.shape==Shape.Bolt)
            {
                var dir=(point-u.position).Unit;
                if(dir.Norm2==0)dir=u.direction;
                point=u.position+dir*reach;
                Segment(u.position,point,c);
                Ring(point,game.Combat.boltRadius,c);
                return;
            }
            bool single=a.shape==Shape.Aid && !a.group;
            if(!a.self)Segment(u.position,point,c,.045f);
            Ring(point,single?.79f:game.Combat.Radius(slot),c,.093f);
        }
        public void Draw(PracticeSession game,int aimSlot,GroundPoint point,bool attacking)
        {
            active=0;
            var human=game.Player;
            Ring(human.position,.65f,human.Hidden?Friendly:Gold,.095f);
            if(aimSlot>0 && human.Xp.Unlocked(aimSlot))Outline(game,human,aimSlot,point,Aim);
            if(attacking)
            {
                Ring(human.position,human.Stats.range,new Color(1,.83f,.48f,.71f),.05f);
                var target=game.Assisted(human,human.Stats.range);
                if(target!=null)Ring(target.position,.77f,Danger,.09f);
            }
            foreach(var unit in game.Units)
            {
                if(!unit.Alive || !game.Sees(human,unit))continue;
                if(unit.shield>0)Ring(unit.position,.76f,Aim,.083f,.9f);
                if(unit.slot<1)continue;
                if(unit.Hero)Outline(game,unit,unit.slot,unit.aim,game.Ally(human,unit)?Friendly:Danger);
                else if(unit.slot==3)
                {
                    float fraction=Mathf.Clamp01((float)(unit.release-game.Clock.Now)/unit.Creature.warning);
                    Ring(unit.aim,unit.Creature.specialRadius,Danger,.15f);
                    Ring(unit.aim,unit.Creature.specialRadius*fraction,Gold,.11f);
                }
            }
            foreach(var shot in game.Impacts)
            {
                if(shot.kind==ImpactType.Tick || shot.position.Distance(human.position)>human.ground.sight)continue;
                var c=game.Ally(human,shot.owner)?Gold:Danger;
                if(shot.kind==ImpactType.Trap)Ring(shot.position,game.Combat.areaRadius,c);
                else
                {
                    Segment(shot.position-shot.direction*.87f,shot.position,c,.31f,1.04f);
                    Segment(shot.position-shot.direction*.51f,shot.position,Color.white,.13f,1.13f);
                }
            }
            for(int i=pulses.Count-1;i>=0;i--)
            {
                var p=pulses[i];
                float t=(float)((p.until-game.Clock.Now)/.32);
                if(t<=0){pulses.RemoveAt(i);continue;}
                var tint=p.color;tint.a*=t;
                Ring(p.point,p.radius*(1-.48f*t),tint,.13f+.08f*t,.23f);
            }
            for(int i=active;i<lines.Count;i++)lines[i].enabled=false;
        }
        public void Freeze(bool pause)
        {
            foreach(var fx in effects.Values)
                foreach(var p in fx.particles)
                    if(pause && p.isPlaying)p.Pause(false);
                    else if(!pause && p.isPaused)p.Play(false);
        }
    }
}
