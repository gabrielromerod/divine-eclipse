using System;
using System.Collections.Generic;

namespace DivineEclipse.Arena
{
    public enum ImpactType { Flight, Trap, Tick }
    public sealed class Impact
    {
        public ImpactType kind;
        public Fighter owner,target;
        public int slot,ticks;
        public GroundPoint position,direction,origin;
        public float range,damage;
        public double when;
        public ActionSpec Spec=>owner.Kit.actions[slot];
    }

    public sealed partial class PracticeSession
    {
        readonly List<Impact> impacts=new List<Impact>();
        public IReadOnlyList<Impact> Impacts=>impacts;

        public Fighter Assisted(Fighter u,float range)
        {
            Fighter best=null;
            float closest=range+.0001f;
            foreach(var t in Units)
            {
                if(!Rival(u,t)||!Sees(u,t))continue;
                float distance=u.position.Distance(t.position);
                if(distance>=closest || !Surface.Clear(u.position,t.position))continue;
                closest=distance;best=t;
            }
            return best;
        }
        Fighter Friendly(Fighter u,GroundPoint cursor)
        {
            // A direct self-cast wins even with an ally standing within the assist radius.
            float best=Math.Min(Combat.allyLock,cursor.Distance(u.position));
            Fighter result=u;
            foreach(var a in Units)
            {
                if(a==u || !a.Alive || !Ally(u,a)||!Sees(u,a))continue;
                float gap=cursor.Distance(a.position);
                if(gap<best && u.position.Distance(a.position)<=Combat.castRange && Surface.Clear(u.position,a.position))
                {result=a;best=gap;}
            }
            return result;
        }
        public float Reach(Fighter u,int slot)
        {
            if(slot==0)return u.Stats.range;
            var spec=u.Kit.actions[slot];
            return spec.shape==Shape.Dash?Math.Min(Combat.castRange,Combat.stepLimit):Combat.castRange;
        }
        static GroundPoint ClampAim(GroundPoint from,GroundPoint to,float range)
            => (to-from).Norm2>range*range ? from+(to-from).Unit*range:to;

        // Every check a cast must pass, with no side effects. Cast uses it, and a networked client
        // uses it to start its own animation before the server answers.
        // With timing off, cooldown and recovery are left to the caller, which knows its own delay.
        public bool Preview(Fighter u,int slot,ref GroundPoint aim,bool assist,int preferred,out Fighter target,bool timing=true)
        {
            target=null;
            if(Finished||!u.Hero||(timing?!u.Ready(slot):!u.Alive||!u.Xp.Unlocked(slot)))return false;
            ActionSpec spec=u.Kit.actions[slot];
            if(spec.shape==Shape.Dash && Now<u.rootEnd)return false;
            float range=Reach(u,slot);
            if(spec.self)aim=u.position;
            else if(spec.shape==Shape.Aid && !spec.group)
            {
                target=Friendly(u,aim);
                aim=target.position;
            }
            else if(spec.shape==Shape.Aid && assist)aim=u.position;
            else if(slot==0||assist)
            {
                var selected=preferred>=0&&preferred<Units.Length?Units[preferred]:null;
                target=selected!=null && Rival(u,selected) && Sees(u,selected)
                    && u.position.Distance(selected.position)<=range && Surface.Clear(u.position,selected.position)
                    ?selected:Assisted(u,range);
                if(target==null && slot==0)return false;
                aim=target?.position??u.position+u.direction*range;
            }
            aim=ClampAim(u.position,aim,range);
            if(spec.shape==Shape.Bolt && u.position.Distance(aim)<.01f)
                aim=u.position+u.direction*range;
            return !((spec.shape==Shape.Area||spec.shape==Shape.Trap||spec.shape==Shape.Aid)
                && !Surface.Clear(u.position,aim));
        }

        public bool Cast(Fighter u,int slot,GroundPoint aim,bool assist=false,int preferred=-1)
        {
            if(!Preview(u,slot,ref aim,assist,preferred,out var target))return false;
            ActionSpec spec=u.Kit.actions[slot];
            u.slot=slot;
            u.aim=aim;
            u.locked=target?.Id??-1;
            u.release=Now+spec.release;
            if(u.position.Distance(aim)>.001f)u.direction=(aim-u.position).Unit;
            // A windup exposes the attacker once. Releasing the same cast cannot renew visibility.
            if(spec.Offensive)u.revealed=Clock.After(Climate.coverReveal);
            float cooldown=slot==0?1/u.Stats.frequency:spec.cooldown;
            u.ready[slot]=Clock.After(cooldown*(slot==0?1:u.CooldownScale));
            Tell(Signal.Start,u,slot,spec.release,target,aim);
            return true;
        }

        void Release(Fighter u)
        {
            int slot=u.slot;
            var spec=u.Kit.actions[slot];
            var target=u.locked<0?null:Units[u.locked];
            u.slot=u.locked=-1;u.recovery=Now+Combat.castRecovery;
            float limit=Reach(u,slot);
            GroundPoint point=spec.self?u.position:ClampAim(u.position,u.aim,limit);
            if(slot==0 || (spec.shape==Shape.Aid && !spec.group))
            {
                if(spec.self)target=u;
                if(target==null || !Sees(u,target) || !target.Alive || u.position.Distance(target.position)>limit ||
                    !Surface.Clear(u.position,target.position) || (slot==0?!Rival(u,target):!Ally(u,target)))return;
                point=target.position;
                // Lead a moving basic target once at release. The bolt still flies straight
                // and must pass the normal wall, collision, visibility and range checks.
                if(slot==0 && spec.shape==Shape.Bolt && target.moving && Combat.boltSpeed>0)
                {
                    for(int pass=0;pass<3;pass++)
                        point=target.position+target.velocity*(u.position.Distance(point)/Combat.boltSpeed);
                    point=ClampAim(u.position,point,limit);
                }
            }
            if(point.Distance(u.position)>.001f)u.direction=(point-u.position).Unit;
            if(spec.shape!=Shape.Bolt&&spec.shape!=Shape.Dash && !Surface.Clear(u.position,point))return;
            Tell(Signal.Release,u,slot,other:target,point:point);
            switch(spec.shape)
            {
                case Shape.Melee:
                    Inflict(u,target,slot);
                    break;
                case Shape.Bolt:
                    impacts.Add(new Impact{owner=u,kind=ImpactType.Flight,position=u.position,origin=u.position,direction=u.direction,
                        range=limit,slot=slot,damage=Power(u,slot)});
                    break;
                case Shape.Dash:
                    if(Now<u.rootEnd)return;
                    int parts=(int)Math.Ceiling(point.Distance(u.position)/.135f);
                    var step=(point-u.position)*(1f/Math.Max(1,parts));
                    for(int j=0;j<parts;j++)
                    {
                        var next=Surface.Move(u.position,step);
                        bool blocked=false;
                        foreach(var body in Units)
                            if(body!=u && body.Alive && next.Distance(body.position)<Combat.formation){blocked=true;break;}
                        if(blocked||next.Distance(u.position+step)>.035f)break;
                        u.position=next;
                    }
                    Sample(u);
                    Area(u,u.position,slot);
                    break;
                case Shape.Trap:
                    impacts.Add(new Impact{kind=ImpactType.Trap,owner=u,slot=slot,position=point,when=Now+Combat.trapSeconds});
                    break;
                case Shape.Aid:
                    if(spec.group)Area(u,point,slot);
                    else Aid(u,target,spec);
                    break;
                default:Area(u,point,slot);break;
            }
            if(spec.selfHeal>0)Heal(u,u,spec.selfHeal);
            if(spec.haste>0 && spec.shape!=Shape.Aid)
            {u.hasteEnd=Now+spec.seconds;u.haste=spec.haste;}
        }

        void Aid(Fighter from,Fighter target,ActionSpec spec)
        {
            Heal(from,target,spec.heal);
            if(spec.shield>0)
            {
                target.shield=Math.Max(target.shield,spec.shield);
                target.shieldEnd=Now+spec.seconds;
                Tell(Signal.Protect,target,amount:spec.shield,other:from);
            }
            if(spec.resist>0){target.resist=spec.resist;target.resistEnd=Now+spec.seconds;}
            if(spec.haste>0){target.haste=spec.haste;target.hasteEnd=Now+spec.seconds;}
        }
        void Area(Fighter source,GroundPoint pos,int slot)
        {
            ActionSpec a=source.Kit.actions[slot];
            float radius=Combat.Radius(slot);
            foreach(var t in Units)
            {
                if(!t.Alive||pos.Distance(t.position)>radius || !Surface.Clear(pos,t.position))continue;
                if(Ally(source,t))
                {
                    if(a.group)Aid(source,t,a);
                }
                else if(a.Offensive && Rival(source,t))Inflict(source,t,slot);
            }
            Tell(Signal.Impact,source,slot,radius,point:pos);
        }
        float Power(Fighter source,int slot)=>source.Damage*(slot==0?source.Stats.damage:source.Kit.actions[slot].damage);
        void Inflict(Fighter source,Fighter t,int slot,float? power=null)
        {
            if(!Rival(source,t))return;
            var a=source.Kit.actions[slot];
            if(a.root>0)t.rootEnd=Math.Max(t.rootEnd,Now+a.root);
            if(a.slow>0){t.slow=a.slow;t.slowEnd=Now+a.seconds;}
            if(a.blind>0){t.blindEnd=Now+a.blind;t.ground.sight=Math.Min(t.ground.sight,Climate.blindVision);}
            int ticks=Math.Max(1,a.ticks);
            float damage=(power??Power(source,slot))/ticks;
            float lost=Hurt(source,t,damage);
            if(a.vulnerable>0){t.vulnerable=a.vulnerable;t.vulnerableEnd=Now+a.seconds;}
            if(a.drain>0)Heal(source,source,lost*a.drain);
            if(ticks>1 && t.Alive)
                impacts.Add(new Impact{kind=ImpactType.Tick,owner=source,slot=slot,target=t,damage=damage,
                    ticks=ticks-1,when=Now+a.tickInterval});
        }
        bool Fly(Impact shot)
        {
            var u=shot.owner;
            var from=shot.position;
            float step=Math.Min(shot.range,Combat.boltSpeed*Dt);
            Fighter first=null;
            float closest=step+1;
            // A ray never tracks a concealed target. Resolve the earliest intersection along its fixed heading.
            foreach(var t in Units)
            {
                if(!Rival(u,t))continue;
                var d=t.position-from;
                float along=Math.Clamp(d.Dot(shot.direction),0,step);
                if(along>=closest || (d-shot.direction*along).Norm2>Combat.boltRadius*Combat.boltRadius)continue;
                if(t.position.Distance(shot.origin)>Reach(u,shot.slot))continue;
                closest=along;first=t;
            }
            var end=from+shot.direction*(first!=null?closest:step);
            if(!Surface.Clear(from,end))return false;
            shot.position=end;
            shot.range-=step;
            if(first==null)return shot.range>.0001f;
            Inflict(u,first,shot.slot,shot.damage);
            Tell(Signal.Impact,u,shot.slot,other:first,point:end);
            if(shot.Spec.chains>0)
            {
                int left=shot.Spec.chains;
                foreach(var next in Units)
                {
                    if(next==first || !Rival(u,next)||!Sees(u,next)||
                        next.position.Distance(shot.origin)>Combat.castRange || end.Distance(next.position)>Combat.chainRange || !Surface.Clear(end,next.position))continue;
                    Inflict(u,next,shot.slot,shot.damage);
                    if(--left==0)break;
                }
            }
            return false;
        }
        void AdvanceImpacts()
        {
            // Stable insertion order fixes ownership for simultaneous lethal hits.
            for(int i=0;i<impacts.Count;)
            {
                var impact=impacts[i];
                bool keep=true;
                if(impact.kind==ImpactType.Flight)keep=Fly(impact);
                else if(impact.kind==ImpactType.Tick)
                {
                    if(!impact.target.Alive)keep=false;
                    else if(Now+.000001>=impact.when)
                    {
                        Hurt(impact.owner,impact.target,impact.damage);
                        impact.when+=impact.Spec.tickInterval;
                        keep=--impact.ticks>0;
                    }
                }
                else
                {
                    keep=Now<impact.when;
                    foreach(var unit in Units)
                        if(keep && Rival(impact.owner,unit) && unit.position.Distance(impact.position)<=Combat.areaRadius &&
                            Surface.Clear(impact.position,unit.position))
                        {Area(impact.owner,impact.position,impact.slot);keep=false;break;}
                }
                if(keep)i++;else impacts.RemoveAt(i);
            }
        }
    }
}
