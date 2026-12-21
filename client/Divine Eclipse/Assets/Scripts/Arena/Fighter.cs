using System;
using System.Collections.Generic;

namespace DivineEclipse.Arena
{
    // The scene supplies only geometry. Combat, perception, AI and rewards use no engine types.
    public interface IArenaSurface
    {
        float Height(GroundPoint p);
        GroundPoint Move(GroundPoint from,GroundPoint delta);
        bool Clear(GroundPoint from,GroundPoint to);
        bool Path(GroundPoint from,GroundPoint to,List<GroundPoint> corners);
    }

    public enum Signal { Start, Release, Damage, Heal, Protect, Defeat, Respawn, Level, Experience, Buff, Blessing, Warning, Impact }
    public readonly struct Notice
    {
        public readonly Signal kind;
        public readonly int subject,other,slot;
        public readonly float amount;
        public readonly GroundPoint point;
        public Notice(Signal kind,Fighter actor,GroundPoint pos,int slot=-1,float amount=0,Fighter other=null)
        {
            this.kind=kind;subject=actor.Id;point=pos;
            this.slot=slot;this.amount=amount;this.other=other?.Id??-1;
        }
    }

    public enum Intent { Idle, Explore, Hunt, Chase, Search, Return, Retreat }
    public sealed class Mind
    {
        public Intent intent;
        public int target=-1,site=-1,nextSite,previous=-1,decision;
        public GroundPoint destination,lastSeen;
        public double think,forget,repath,abandon,avoid,interest;
        public readonly List<GroundPoint> route=new List<GroundPoint>();
        public int corner;
        public GroundPoint routeGoal;
        public GroundPoint Next(GroundPoint position,GroundPoint goal,float stride)
        {
            // A turn must be reached to within one stride. Never discard an
            // offset corner from farther away than the move that follows.
            while(corner<route.Count && position.Distance(route[corner])<stride)corner++;
            return corner<route.Count?route[corner]:goal;
        }
        public void Clear()
        {
            target=site=previous=-1;
            route.Clear();
            think=forget=repath=abandon=avoid=interest=0;
            intent=Intent.Idle;
        }
    }

    public sealed class Fighter
    {
        public readonly int Id,Team;
        public readonly string Name;
        public readonly Camp Kind;
        public readonly Site Home;
        public readonly EncounterStats Creature;
        public readonly Champion Kit;
        public readonly ClassStats Stats;
        public readonly Progression Xp;
        public readonly Mind Brain=new Mind();
        public readonly double[] ready=new double[4],blessing=new double[4];
        public readonly bool[] explored=new bool[4];
        readonly ProgressionRules rules;
        readonly PracticeClock clock;
        public GroundPoint position,direction,aim;
        public GroundPoint velocity;
        public int visibleArmor=-1; // Snapshot display only. No authority over damage.
        public Footing ground;
        public int slot=-1,locked=-1,lastHit=-1,defeats,clears;
        public bool moving,returning,masked;
        public float hp,shield,slow,haste,resist,vulnerable;
        public double release,recovery,shieldEnd,slowEnd,hasteEnd,resistEnd,vulnerableEnd;
        public double revealed,blindEnd,rootEnd,buffEnd,respawnAt=double.PositiveInfinity;
        public float distance;
        public double lastDamage;
        public float bossHealthScale=1,bossDamageScale=1;
        public bool Alive=>hp>0;
        public bool Hero=>Kind==Camp.None;
        public bool Busy=>slot>=0;
        public bool Hidden=>ground.cover!=0 && clock.Now>=revealed;
        public bool Blessed(int index)=>clock.Now<blessing[index];
        public float Scale=>Xp.Scale;
        public float BaseHp=>Hero ? Stats.hp:Creature.hp*bossHealthScale;
        public float MaxHp=>BaseHp*Scale*(Blessed(2)?1+rules.vitality:1);
        public float Damage=>Scale*(Blessed(0)?1+rules.strength:1);
        public float Healing=>Scale*(Blessed(1)?1+rules.healing:1);
        public float Resistance=>(Blessed(3)?1-rules.resistance:1)*(clock.Now<resistEnd?1-resist:1)
            *(clock.Now<vulnerableEnd?1+vulnerable:1);
        public float Speed=>(clock.Now<rootEnd?0:Hero?Stats.speed*ground.speed:Creature.speed)
            *(clock.Now<hasteEnd?1+haste:1)*(clock.Now<slowEnd?1-slow:1);
        public float CooldownScale=>clock.Now<buffEnd ? 1-rules.buffReduction:1;
        public float Remaining(int index)=>(float)Math.Max(0,ready[index]-clock.Now);
        public bool Ready(int index)=>Alive && !Busy && clock.Now>=recovery && Xp.Unlocked(index) && clock.Now>=ready[index];
        public Fighter(int id,Site spawn,ProgressionRules rules,PracticeClock clock,
            Champion hero,CombatTuning tuning,Camp kind=Camp.None)
        {
            Id=id;Home=spawn;this.clock=clock;this.rules=rules;
            Xp=new Progression(rules);Kind=kind;Kit=hero;
            position=spawn.point;direction=(position*-1).Unit;
            if(hero!=null)
            {
                Team=hero.region;Name=hero.id;Stats=tuning.Stats(hero.role);
                Brain.nextSite=id+Team;
            }
            else
            {
                Team=-1;Creature=tuning.Encounter(kind);Name=tuning.wildlife[spawn.region].Pick(spawn);
            }
            hp=MaxHp;
        }
        public void ResetGuard()
        {
            Brain.Clear();returning=false;slot=locked=lastHit=-1;
            Array.Clear(ready,0,ready.Length);
            hp=MaxHp;shield=0;
            release=recovery=blindEnd=rootEnd=slowEnd=hasteEnd=vulnerableEnd=resistEnd=shieldEnd=0;
            respawnAt=double.PositiveInfinity;
        }
    }
}
