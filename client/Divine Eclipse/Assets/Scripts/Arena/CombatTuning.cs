using System;

namespace DivineEclipse.Arena
{
    public enum Role { Tank, Assassin, Mage, Support }
    public enum Shape { Melee, Bolt, Area, Aid, Dash, Trap }
    public enum Camp { None, Minor, Buff, Boss }

    [Serializable] public sealed class ClassStats
    {
        public Role role;
        public float hp,damage,frequency,speed,range;
    }

    [Serializable] public sealed class ActionSpec
    {
        public string name;
        public Shape shape;
        public float damage,heal,shield,selfHeal,cooldown,release;
        public float seconds,slow,blind,root,haste,resist,vulnerable;
        public int ticks=1,chains;
        public float tickInterval,drain;
        public bool self,group;
        public bool Offensive=>damage>0 || slow>0 || blind>0 || root>0 || vulnerable>0;
    }

    [Serializable] public sealed class Champion
    {
        public string id;
        public int region;
        public Role role;
        public ActionSpec[] actions;
    }
    [Serializable] public sealed class EncounterStats
    {
        public float hp,damage,speed,attackRange,interval,windup,aggro,leash;
        public float warning,specialRadius,specialDamage,specialCooldown;
    }
    [Serializable] public sealed class CreatureSet
    {
        public string first,second,buff,boss;
        public string Pick(Site site)=>site.kind=="Boss"?boss:site.kind=="Buff"?buff:site.id.EndsWith(".m2")?second:first;
    }

    [Serializable] public sealed class CombatTuning
    {
        public float regenDelay,regenFraction,altarHeal,bossJoinRadius,bossExtraHp,bossExtraDamage;
        public float rangedPvP=1,meleePvP=1;
        public Champion[] roster;
        public ClassStats[] classes;
        public CreatureSet[] wildlife;
        public EncounterStats minor,buff,boss;
        public int defaultRivals=11;
        public float castRange=12,areaRadius=3,ultimateRadius=5,boltSpeed=21,boltRadius=.46f;
        public float allyLock=2.2f,trapSeconds=6,chainRange=3,stepLimit=6;
        public float homeTolerance=.26f,resetCooldown=1.2f;
        public float thinkSeconds=.24f,exploreRadius=2.3f,investigate=3,disengage=3.7f;
        public float targetMemory=2.2f,retreatHealth=.19f,formation=.97f,engageRange=10;
        public float castRecovery=.21f,arrival=.36f;
        public ClassStats Stats(Role role)=>classes[(int)role];
        public EncounterStats Encounter(Camp kind)=>kind==Camp.Minor?minor:kind==Camp.Buff?buff:boss;
        public float Radius(int slot)=>slot==3?ultimateRadius:areaRadius;
    }
}
