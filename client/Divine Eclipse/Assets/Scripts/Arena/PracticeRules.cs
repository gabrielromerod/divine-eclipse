using System;
using System.Collections.Generic;

namespace DivineEclipse.Arena
{
    [Serializable] public sealed class Climate
    {
        public int ticksPerSecond=30, preparation=300, duration=900;
        public float[] minutes={5,7,9,11,13,15};
        public float[] radius={113,73,53,33,16,4};
        public float[] eclipseDamage={.01f,.015f,.02f,.03f,.04f,.06f};
        public float sandSpeed=.8f, stormDamage=.02f, lightningDamage=.08f;
        public float eventInterval=90, warning=5, lightningFlash=1, fog=20, closure=15, sandstorm=20;
        public float coverReveal=2, highElevation=1.25f, highSightBonus=5;
        public float vision=19, duneVision=16, fogVision=8, sandstormVision=7, blindVision=3;
    }

    [Serializable] public sealed class ProgressionRules
    {
        public int[] thresholds={0,100,250,450,700};
        public float levelBonus=.1f;
        public int discovery=40, elimination=100, minor=20, firstBuff=30, boss=120;
        public int contract=120, secureLoot=30;
        public float buffReduction=.15f, buffSeconds=60, respawn=90, blessingSeconds=90;
        public float strength=.10f, healing=.10f, vitality=.10f, resistance=.10f;
    }

    public sealed class Progression
    {
        readonly ProgressionRules rules;
        readonly HashSet<string> completed=new HashSet<string>();
        public int Experience { get; private set; }
        public int Level { get; private set; }=1;
        public float Scale => 1+rules.levelBonus*(Level>=5?2:Level>=3?1:0);
        public Progression(ProgressionRules rules) => this.rules=rules;
        public bool Unlocked(int slot)=>slot>=0 && slot<4 && (slot<2 || Level>=(slot==2?2:4));
        public bool Grant(string id,int amount)
        {
            if(string.IsNullOrEmpty(id) || amount<=0 || !completed.Add(id))return false;
            Experience+=amount;
            while(Level<rules.thresholds.Length && Experience>=rules.thresholds[Level])Level++;
            return true;
        }
    }

    public enum Weather { Quiet, Warning, Active }

    // Only the match clock jumps. Effects, projectiles, cooldowns, events and AI use elapsed ticks.
    public sealed class PracticeClock
    {
        readonly Climate c;
        long offset;
        public long Ticks { get; private set; }
        public double Now=>(double)Ticks/c.ticksPerSecond;
        public double MatchSeconds=>(double)(Ticks+offset)/c.ticksPerSecond;
        public float Step=>1f/c.ticksPerSecond;
        // Add seconds in tick space so a two-second reveal ends exactly 60 steps after the cast.
        public double After(float seconds)=>(Ticks+(double)(seconds*c.ticksPerSecond))/c.ticksPerSecond;
        public double PreparationSeconds=>c.preparation;
        public double DurationSeconds=>c.duration;
        public bool Combat=>MatchSeconds>=c.preparation;
        long overtime;
        // Only a funded match opts into sudden death. Local practice keeps its original time limit.
        public void AllowOvertime(long seconds)=>overtime=Math.Max(0,seconds);
        public bool Finished=>MatchSeconds>=c.duration+overtime;
        public int Tier { get; private set; }
        public float Radius { get; private set; }
        public float EclipseRate { get; private set; }
        public PracticeClock(Climate config){c=config;Interpolate();}
        public void Skip()
        {
            if(Combat)return;
            offset=(long)c.preparation*c.ticksPerSecond-Ticks;
            Interpolate();
        }
        public void Advance()
        {
            if(Finished)return;
            Ticks++;
            Interpolate();
        }
        public float EventDuration(int region)=>region==0?c.lightningFlash:region==1?c.fog:region==2?c.closure:c.sandstorm;
        public double Cycle=>Now%c.eventInterval;
        public bool Strike=>Now>=c.eventInterval && Cycle<Step*.5;
        public Weather Event(int region)
        {
            if(region<0 || region>=4)return Weather.Quiet;
            if(Cycle>=c.eventInterval-c.warning)return Weather.Warning;
            return Now>=c.eventInterval && Cycle<EventDuration(region)?Weather.Active:Weather.Quiet;
        }
        void Interpolate()
        {
            double minute=MatchSeconds/60.0;
            while(Tier+1<c.minutes.Length && minute>=c.minutes[Tier+1])Tier++;
            int next=Math.Min(Tier+1,c.minutes.Length-1);
            float t=next==Tier?0:(float)Math.Clamp((minute-c.minutes[Tier])/(c.minutes[next]-c.minutes[Tier]),0,1);
            Radius=c.radius[Tier]+(c.radius[next]-c.radius[Tier])*t;
            EclipseRate=Combat?c.eclipseDamage[Tier]+(c.eclipseDamage[next]-c.eclipseDamage[Tier])*t:0;
            if(overtime>0 && MatchSeconds>c.duration)
                EclipseRate*=1+(float)((MatchSeconds-c.duration)/overtime);
        }
    }

    public struct Footing
    {
        public int region,cover;
        public bool trail,charged,high;
        public float speed,sight;
    }

    public sealed class TerrainRules
    {
        readonly Climate c;
        readonly ArenaMap map;
        public TerrainRules(ArenaMap map, Climate config){this.map=map;c=config;}
        public Footing Sample(GroundPoint p,float elevation,PracticeClock clock)
        {
            int region=map.Region(p);
            var f=new Footing{region=region,trail=map.OnTrail(p),speed=1,sight=c.vision};
            for(int n=0;n<map.sites.Length;n++)
            {
                var s=map.sites[n];
                if(s.region!=region || (s.kind!="Lightning" && s.kind!="Cover"))continue;
                if((p-s.point).Norm2>s.radius*s.radius)continue;
                if(s.kind=="Lightning")f.charged=true;else f.cover=n+1;
            }
            var weather=clock.Event(region);
            if(region==3)
            {
                if(!f.trail)f.speed=c.sandSpeed;
                f.sight=weather==Weather.Active?c.sandstormVision:c.duneVision;
            }
            if(region==1 && weather==Weather.Active)f.sight=c.fogVision;
            if(region==2 && elevation>=c.highElevation){f.high=true;f.sight+=c.highSightBonus;}
            return f;
        }
        public float Fraction(GroundPoint pos,Footing f,PracticeClock clock)
        {
            float rate=f.charged && !f.trail?c.stormDamage:0;
            if(clock.Combat && pos.Norm2>clock.Radius*clock.Radius)rate+=clock.EclipseRate;
            return rate*clock.Step+(f.charged && clock.Strike?c.lightningDamage:0);
        }
        public static bool Visible(Footing from,Footing target,float distance,double revealedUntil,double now)
            =>distance<=from.sight && (target.cover==0 || target.cover==from.cover || now<revealedUntil);
        public static float HealthAfter(float health,float amount,bool isChampion,bool combat)
            => Math.Max(isChampion && !combat?1:0,health-Math.Max(0,amount));
    }
}
