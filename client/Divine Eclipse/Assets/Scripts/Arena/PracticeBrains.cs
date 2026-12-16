using System;

namespace DivineEclipse.Arena
{
    public sealed partial class PracticeSession
    {
        void Remember(Fighter u,Fighter enemy)
        {
            var mind=u.Brain;
            mind.lastSeen=enemy.position;
            mind.forget=Now+Combat.targetMemory;
            mind.target=enemy.Id;
            mind.intent=enemy.Hero?Intent.Chase:Intent.Hunt;
        }

        Fighter Track(Fighter u)
        {
            var m=u.Brain;
            if(m.target<0)return null;
            var t=Units[m.target];
            if(Rival(u,t) && Sees(u,t))
            {
                Remember(u,t);
                return t;
            }
            // Lose the lock immediately. A hidden unit's transform is never a navigation goal.
            m.target=-1;
            if(t.Alive && Now<m.forget)
            {
                m.intent=Intent.Search;
                m.destination=m.lastSeen;
                m.abandon=Math.Min(m.forget,Now+Combat.investigate);
            }
            else m.intent=Intent.Idle;
            return null;
        }

        void Travel(Fighter u,GroundPoint goal)
        {
            var m=u.Brain;
            if(u.position.Distance(goal)<=Combat.arrival&&!u.returning)return;
            if(Now>=m.repath||m.routeGoal.Distance(goal)>1.8f)
            {
                m.repath=Now+Combat.thinkSeconds*2;
                m.routeGoal=goal;
                m.route.Clear();m.corner=0;
                if(!Surface.Path(u.position,goal,m.route))
                {m.intent=Intent.Idle;m.target=-1;return;}
            }
            var next=m.Next(u.position,goal,u.Speed*Dt);
            Move(u,(next-u.position).Unit);
        }

        void ReturnHome(Fighter u)
        {
            if(!u.returning)
            {
                u.returning=true;u.slot=-1;u.Brain.Clear();u.Brain.intent=Intent.Return;
            }
            if(u.position.Distance(u.Home.point)<=Combat.homeTolerance)
            {
                u.position=u.Home.point;u.ResetGuard();u.recovery=Now+Combat.resetCooldown;
                u.ready[3]=Now+u.Creature.specialCooldown;
                return;
            }
            Travel(u,u.Home.point);
        }

        void Guard(Fighter u)
        {
            var mind=u.Brain;
            var cfg=u.Creature;
            if(u.returning||u.position.Distance(u.Home.point)>cfg.leash){ReturnHome(u);return;}
            var enemy=Track(u);
            if(u.Busy)return;
            if(enemy==null && Now>=mind.think && Now>=u.recovery)
            {
                mind.think=Now+Combat.thinkSeconds;
                enemy=Assisted(u,cfg.aggro);
                if(enemy!=null)Remember(u,enemy);
            }
            if(enemy==null)
            {
                if(mind.intent==Intent.Search && Now<mind.abandon && u.position.Distance(mind.lastSeen)>Combat.arrival)
                    Travel(u,mind.lastSeen);
                else if(u.position.Distance(u.Home.point)>Combat.homeTolerance || u.hp<u.MaxHp)ReturnHome(u);
                return;
            }
            if(enemy.position.Distance(u.Home.point)>cfg.leash){ReturnHome(u);return;}
            u.direction=(enemy.position-u.position).Unit;
            bool special=u.Kind==Camp.Boss && Now>=u.ready[3];
            float range=special?cfg.aggro:cfg.attackRange;
            if(u.position.Distance(enemy.position)>range || !Surface.Clear(u.position,enemy.position))
            {
                Travel(u,enemy.position);return;
            }
            if(Now<u.recovery || Now<u.ready[0])return;
            u.aim=enemy.position;
            u.slot=special?3:0;u.locked=enemy.Id;
            u.release=Now+(special?cfg.warning:cfg.windup);
            u.ready[0]=Now+cfg.interval;
            if(special)
            {
                u.ready[3]=Now+cfg.specialCooldown;
                Tell(Signal.Warning,u,3,cfg.specialRadius,enemy,u.aim);
            }
            Tell(Signal.Start,u,u.slot,special?cfg.warning:cfg.windup,enemy,u.aim);
        }

        void Strike(Fighter u)
        {
            var cfg=u.Creature;
            int slot=u.slot;
            var target=Units[u.locked];
            u.slot=u.locked=-1;
            u.recovery=Now+Combat.castRecovery;
            Tell(Signal.Release,u,slot,other:target,point:u.aim);
            if(slot==3)
            {
                foreach(var t in Units)
                    if(Rival(u,t) && u.aim.Distance(t.position)<=cfg.specialRadius && Surface.Clear(u.aim,t.position))
                        Hurt(u,t,cfg.specialDamage);
                Tell(Signal.Impact,u,3,cfg.specialRadius,point:u.aim);
            }
            else if(Sees(u,target)&&u.position.Distance(target.position)<=cfg.attackRange&&Surface.Clear(u.position,target.position))
                Hurt(u,target,cfg.damage);
        }

        Fighter ChooseOpponent(Fighter u)
        {
            Fighter best=null;
            float score=float.MaxValue;
            foreach(var v in Units)
            {
                if(!Rival(u,v)||!Sees(u,v))continue;
                float d=u.position.Distance(v.position);
                if(v.Hero && !Clock.Combat)
                {
                    // PvP cannot score an elimination yet. Disengage after forcing a rival
                    // to retreat, even if it hasn't reached the one-health floor.
                    if(v.hp<=v.MaxHp*Combat.retreatHealth || u.ground.region==4 ||
                        d>Combat.engageRange || Now<u.Brain.avoid)continue;
                    if(u.hp<u.MaxHp*Combat.retreatHealth)continue;
                }
                if(Clock.Combat && v.position.Length>Clock.Radius && d>u.Stats.range)continue;
                float priority=d+v.hp/v.MaxHp*Combat.exploreRadius;
                if(v.Kind==Camp.Boss)priority-=Combat.engageRange;
                if(v.Kind==Camp.Buff)priority-=Combat.exploreRadius;
                if(Clock.Combat && v.Hero)priority-=Combat.engageRange;
                if(!Clock.Combat && v.Hero)priority+=Combat.exploreRadius;
                if(priority<score){score=priority;best=v;}
            }
            return best;
        }

        void Explore(Fighter u)
        {
            var m=u.Brain;
            if(m.intent==Intent.Explore && u.position.Distance(m.destination)>Combat.exploreRadius &&
                Now<m.abandon && (!Clock.Combat||m.destination.Length<Clock.Radius))return;
            Site goal=null;
            // Patrol a public camp location even if its occupants have disappeared out of sight.
            // Cycle across different borders rather than disclosing which camps are still alive.
            for(int i=0;i<4 && goal==null;i++)
            {
                int region=(u.Team+u.Id/4+i)%4;
                if(!u.explored[region])
                    foreach(var site in Map.sites)
                        if(site.region==region && site.kind=="Explorer" && (!Clock.Combat || site.point.Length<Clock.Radius))
                        {goal=site;break;}
            }
            if(goal==null)
            {
                int tries=destinations.Count;
                while(tries-->0)
                {
                    m.nextSite=(m.nextSite+7)%destinations.Count;
                    var s=destinations[m.nextSite];
                    if(u.position.Distance(s.point)<Combat.engageRange ||
                        (Clock.Combat && s.point.Length>Clock.Radius*.88f))continue;
                    goal=s;break;
                }
            }
            m.intent=Intent.Explore;m.destination=goal?.point??default;
            m.abandon=Now+u.position.Distance(m.destination)/u.Stats.speed*2+Combat.disengage;
            m.repath=0;
        }

        bool Support(Fighter u)
        {
            Fighter hurt=u;
            foreach(var t in Units)
            {
                if(!t.Alive||!Ally(u,t)||!Sees(u,t) || t.position.Distance(u.position)>Combat.castRange ||
                    !Surface.Clear(u.position,t.position))continue;
                if(t.hp/t.MaxHp<hurt.hp/hurt.MaxHp)hurt=t;
            }
            for(int i=3;i>=1;i--)
            {
                var a=u.Kit.actions[i];
                if(!u.Ready(i)||a.shape!=Shape.Aid)continue;
                var target=a.self?u:hurt;
                if(a.heal>0 && target.MaxHp-target.hp<a.heal*.58f)continue;
                if(a.shield>0 && target.shield>0)continue;
                if(a.heal<=0 && u.Brain.target<0)continue;
                if(Cast(u,i,target.position))return true;
            }
            return false;
        }

        // Look for a teammate or cover using public terrain and visible units only.
        // No free healing. An ally must have an unlocked heal and cast it normally.
        bool Recover(Fighter u)
        {
            if(Clock.Combat || u.hp>u.MaxHp*Combat.retreatHealth)return false;
            var m=u.Brain;
            Fighter threat=null,healer=null;
            foreach(var t in Units)
            {
                if(t==u || !t.Alive || !Sees(u,t))continue;
                if(Ally(u,t))
                {
                    for(int i=1;i<4;i++)
                    {
                        var a=t.Kit.actions[i];
                        if(a.shape!=Shape.Aid || a.heal<=0 || a.self || !t.Xp.Unlocked(i) || t.Remaining(i)>Combat.disengage)continue;
                        if(healer==null || u.position.Distance(t.position)<u.position.Distance(healer.position))
                            healer=t;
                    }
                    continue;
                }
                // Withdrawal is a PvP decision. A nearby camp still offers XP and a possible blessing.
                if(!t.Hero || !Rival(u,t) || u.position.Distance(t.position)>Combat.engageRange ||
                    t.hp<=t.MaxHp*Combat.retreatHealth)continue;
                if(threat==null || u.position.Distance(t.position)<u.position.Distance(threat.position))threat=t;
            }
            GroundPoint next=default;
            if(m.target>=Population)return false;
            if(healer!=null && u.position.Distance(healer.position)>Combat.exploreRadius)
                next=healer.position;
            else if(threat!=null && !u.Hidden)
            {
                float best=float.MinValue;
                foreach(var s in Map.sites)
                {
                    if(s.kind!="Junction" && s.kind!="Cover" && s.kind!="Village" && s.kind!="Gate" &&
                        s.kind!="Sanctuary" && s.kind!="Altar")continue;
                    float distance=u.position.Distance(s.point);
                    if(distance<Combat.exploreRadius || distance>u.ground.sight)continue;
                    float gain=s.point.Distance(threat.position)-u.position.Distance(threat.position);
                    if(s.kind=="Cover")gain+=Combat.engageRange;
                    if(gain<=best)continue;
                    best=gain;next=s.point;
                }
                if(best<=0)return false;
            }
            else return false;
            m.intent=Intent.Retreat;m.target=-1;m.destination=next;
            m.abandon=m.avoid=Now+Combat.disengage;m.repath=0;
            return true;
        }

        void Battle(Fighter u,Fighter enemy)
        {
            var m=u.Brain;
            float distance=u.position.Distance(enemy.position);
            if(!u.Busy)
            {
                if(distance>0)u.direction=(enemy.position-u.position).Unit;
                if(Surface.Clear(u.position,enemy.position))
                {
                    for(int i=3;i>=1;i--)
                    {
                        var a=u.Kit.actions[i];
                        if(!u.Ready(i)||a.shape==Shape.Aid)continue;
                        if(distance>(a.self?Combat.Radius(i):Reach(u,i)))continue;
                        if(Cast(u,i,enemy.position))return;
                    }
                    if(u.Ready(0) && distance<=u.Stats.range && Cast(u,0,enemy.position,true))return;
                }
            }
            if(u.Busy)return;
            if(distance>u.Stats.range*.83f || !Surface.Clear(u.position,enemy.position))Travel(u,enemy.position);
            else if(u.Stats.range>Combat.areaRadius && distance<Combat.areaRadius)
                Move(u,(u.position-enemy.position).Unit);
        }

        void Think(Fighter u)
        {
            var m=u.Brain;
            if(Clock.Combat && u.position.Length>Clock.Radius-Combat.arrival)
            {
                m.intent=Intent.Retreat;m.target=-1;Travel(u,default);return;
            }
            // Dodge a seen ground warning. Only the locked impact position is known.
            for(int j=Population;j<Units.Length;j++)
            {
                var v=Units[j];
                if(v.slot!=3 || !Sees(u,v) || u.position.Distance(v.aim)>v.Creature.specialRadius+Combat.arrival)continue;
                GroundPoint away=u.position-v.aim;
                Move(u,away.Norm2>.001f?away.Unit:new GroundPoint(u.direction.z,-u.direction.x));return;
            }
            if(m.intent==Intent.Retreat && !Clock.Combat && Now<m.abandon &&
                u.hp<=u.MaxHp*Combat.retreatHealth && u.position.Distance(m.destination)>Combat.arrival)
            {
                if(!u.Busy && Now>=m.think)
                {
                    m.think=Now+Combat.thinkSeconds;
                    if(Support(u))return;
                }
                Travel(u,m.destination);return;
            }
            var enemy=Track(u);
            if(Now>=m.think)
            {
                m.think=Now+Combat.thinkSeconds;
                var next=ChooseOpponent(u);
                if(next!=null)
                {
                    if(next!=enemy)m.repath=0;
                    Remember(u,next);enemy=next;
                }
                else if(enemy!=null && enemy.Hero && !Clock.Combat)
                {
                    if(enemy.hp<=enemy.MaxHp*Combat.retreatHealth || u.hp<u.MaxHp*Combat.retreatHealth)m.avoid=Now+Combat.disengage;
                    enemy=null;m.target=-1;m.intent=Intent.Idle;
                }
                if(!u.Busy && Support(u))return;
                if(!u.Busy && Recover(u)){Travel(u,m.destination);return;}
            }
            if(enemy!=null){Battle(u,enemy);return;}
            if(m.intent==Intent.Search && Now<m.abandon && u.position.Distance(m.lastSeen)>Combat.arrival)
            {Travel(u,m.lastSeen);return;}
            Explore(u);
            Travel(u,m.destination);
        }
    }
}
