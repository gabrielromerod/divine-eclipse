using System;
using System.Collections.Generic;
using System.Linq;

namespace DivineEclipse.Arena
{
    // Fixed-step local practice. The same command path serves the human and every AI champion.
    public sealed partial class PracticeSession
    {
        public readonly ArenaMap Map;
        public readonly IArenaSurface Surface;
        public readonly CombatTuning Combat;
        public readonly ProgressionRules Awards;
        public readonly Climate Climate;
        public readonly PracticeClock Clock;
        public readonly TerrainRules Terrain;
        public readonly Fighter[] Units;
        public readonly int Population;
        readonly ClosingPass[] passes;
        bool closed;
        public Fighter Player=>Units[0];
        // Units driven by player commands in a multiplayer match. Everyone else follows the AI.
        public readonly HashSet<int> Humans=new HashSet<int>();
        public bool Versus{get;private set;}
        // Lets the match absorb damage into armor before health. Null in local practice.
        public IDamageFilter Filter;
        public bool Finished=>Versus?Clock.Finished:!Player.Alive||Clock.Finished;
        public event Action<Notice> OnNotice;
        readonly List<Site> destinations=new List<Site>();
        readonly HashSet<string> firstClears=new HashSet<string>();
        double Now=>Clock.Now;
        float Dt=>Clock.Step;

        public PracticeSession(ArenaMap map,IArenaSurface surface,Climate climate,ProgressionRules xp,
            CombatTuning tuning,string selection,int rivals,ClosingPass[] closures=null)
            :this(map,surface,climate,xp,tuning,Lineup(tuning,selection,rivals),closures){}

        // A multiplayer match: every listed champion belongs to a human and the rest of the arena is wildlife.
        public static PracticeSession ForMatch(ArenaMap map,IArenaSurface surface,Climate climate,ProgressionRules xp,
            CombatTuning tuning,IReadOnlyList<string> heroes,ClosingPass[] closures=null)
        {
            var lineup=heroes.Select(id=>tuning.roster.Single(c=>c.id==id)).ToArray();
            var game=new PracticeSession(map,surface,climate,xp,tuning,lineup,closures);
            game.Versus=true;
            for(int n=0;n<lineup.Length;n++)game.Humans.Add(n);
            return game;
        }

        static Champion[] Lineup(CombatTuning tuning,string selection,int rivals)
        {
            if(rivals!=3 && rivals!=11)throw new ArgumentOutOfRangeException(nameof(rivals));
            var player=tuning.roster.Single(c=>c.id==selection);
            var lineup=new Champion[rivals+1];
            // Rotate the class order per pantheon, using the chosen champion in the first slot.
            for(int n=0;n<lineup.Length;n++)
            {
                int team=(player.region+n)%4;
                var job=(Role)(((int)player.role+n%4+n/4)%4);
                lineup[n]=tuning.roster.Single(c=>c.region==team && c.role==job);
            }
            return lineup;
        }

        PracticeSession(ArenaMap map,IArenaSurface surface,Climate climate,ProgressionRules xp,
            CombatTuning tuning,Champion[] lineup,ClosingPass[] closures)
        {
            passes=closures??Array.Empty<ClosingPass>();
            Map=map;Surface=surface;Climate=climate;Awards=xp;Combat=tuning;
            Clock=new PracticeClock(climate);Terrain=new TerrainRules(map,climate);
            Population=lineup.Length;
            var units=new List<Fighter>();
            for(int n=0;n<Population;n++)
            {
                var hero=lineup[n];
                int group=lineup.Take(n).Count(h=>h.region==hero.region);
                var spawn=map.sites.Single(s=>s.kind=="Spawn"&&s.id.EndsWith("."+hero.region+"_"+(group==2?-1:group)));
                var unit=new Fighter(n,spawn,xp,Clock,hero,tuning);
                units.Add(unit);
            }
            foreach(var site in map.sites)
            {
                if(site.kind=="Explorer"||site.kind=="Landmark"||site.kind=="Village"||site.kind=="Altar"||
                    site.kind=="Sanctuary"||site.kind=="Junction"||site.kind=="Minor"||site.kind=="Buff"||site.kind=="Boss") destinations.Add(site);
                if(site.kind!="Minor" && site.kind!="Boss" && site.kind!="Buff")continue;
                units.Add(new Fighter(units.Count,site,xp,Clock,null,tuning,(Camp)Enum.Parse(typeof(Camp),site.kind)));
            }
            Units=units.ToArray();
            foreach(var u in Units)Sample(u,false);
        }
        public bool Ally(Fighter a,Fighter b)=>a==b || (!Clock.Combat && a.Hero && b.Hero && a.Team==b.Team);
        public bool Rival(Fighter a,Fighter b)=>b.Alive && !b.returning && !Ally(a,b) && (a.Hero||b.Hero);
        public bool Sees(Fighter a,Fighter b)
        {
            if(b.masked)return false;
            if(a==b)return true;
            if(!a.Alive||!b.Alive)return false;
            float distance=a.position.Distance(b.position);
            if(Ally(a,b))return distance<=a.ground.sight;
            return TerrainRules.Visible(a.ground,b.ground,distance,b.revealed,Now);
        }
        public void Skip()
        {
            if(!Finished && !Clock.Combat)
            {
                Clock.Skip();
                foreach(var u in Units)if(u.Hero)u.Brain.think=0;
            }
        }
        public void Sample(Fighter u,bool explore=true)
        {
            u.ground=Terrain.Sample(u.position,Surface.Height(u.position),Clock);
            if(Now<u.blindEnd)u.ground.sight=Math.Min(u.ground.sight,Climate.blindVision);
            int region=u.ground.region;
            if(!explore||!u.Hero||region>=4||u.explored[region])return;
            u.explored[region]=true;
            Grant(u,"region:"+region,Awards.discovery);
        }
        public void Tick(GroundPoint movement,bool basic=false)
        {
            if(Finished)return;
            bool before=Clock.Combat;
            Clock.Advance();
            foreach(var u in Units)
            {
                u.velocity=default;u.moving=false;
                if(!u.Alive)
                {
                    if(u.Kind!=Camp.Buff||Now<u.respawnAt)continue;
                    u.position=u.Home.point;u.ResetGuard();
                    Tell(Signal.Respawn,u);
                }
                if(!before && Clock.Combat)u.Brain.think=0;
                if(Now>=u.shieldEnd)u.shield=0;
                if(u.Kind==Camp.Boss)ScaleBoss(u);
                if(u.Hero && Now-u.lastDamage>=Combat.regenDelay && u.hp<u.MaxHp)
                    u.hp+=u.MaxHp*Combat.regenFraction*Dt;
                u.hp=Math.Min(u.MaxHp,u.hp);
                Sample(u);
            }
            if(Versus)ApplyCommands();
            else{Move(Player,movement);if(basic)Cast(Player,0,Player.position,true);}
            for(int i=1;i<Units.Length;i++)
            {
                var u=Units[i];
                if(!u.Alive)continue;
                if(!u.Hero)Guard(u);else if(!Humans.Contains(u.Id))Think(u);
            }
            foreach(var u in Units)
            {
                if(!u.Alive)continue;
                if(u.Hero)
                {
                    float amount=Terrain.Fraction(u.position,u.ground,Clock)*u.MaxHp;
                    if(amount>0)Hurt(null,u,amount);
                }
                if(u.Alive && u.Busy && Now+.000001>=u.release)
                {
                    if(u.Hero)Release(u);else Strike(u);
                }
            }
            AdvanceImpacts();
            // Resolve occupancy against the open surface, before the scene enables the rocks.
            bool closing=Clock.Event(2)==Weather.Active;
            if(closing && !closed)
                foreach(var pass in passes)pass.ClearOccupants(this);
            closed=closing;
        }
        void Move(Fighter u,GroundPoint d)
        {
            if(!u.Alive || d.Norm2<.0001f || u.Speed<=0)return;
            if(d.Norm2>1)d=d.Unit;
            var prior=u.position;
            var step=Surface.Move(prior,d*(u.Speed*Dt));
            for(int i=0;i<Units.Length;i++)
            {
                var other=Units[i];
                if(other==u || !other.Alive || other.returning || u.returning)continue;
                if(!Sees(u,other) && !Ally(u,other))continue;
                float separation=Combat.formation;
                if((step-other.position).Norm2>=separation*separation)continue;
                var normal=(prior-other.position).Unit;
                var dif=step-prior;
                if(dif.Dot(normal)>=0)continue;
                var slide=dif-normal*dif.Dot(normal);
                if(u!=Player && slide.Norm2<.002f)
                    slide=slide+new GroundPoint(normal.z,-normal.x)*(u.Speed*Dt*.76f);
                step=Surface.Move(prior,slide);
            }
            u.velocity=(step-prior)*(1f/Dt);u.position=step;
            float traveled=step.Distance(prior);
            u.distance+=traveled;
            u.moving=traveled>.0001f;
            if(!u.Busy && u.moving)u.direction=(step-prior).Unit;
            if(u.moving)Sample(u);
        }
        void Tell(Signal kind,Fighter unit,int slot=-1,float amount=0,Fighter other=null,GroundPoint? point=null)
            =>OnNotice?.Invoke(new Notice(kind,unit,point??unit.position,slot,amount,other));
        void Grant(Fighter u,string id,int amount)
        {
            int previous=u.Xp.Level;
            float hp=u.MaxHp;
            if(!u.Xp.Grant(id,amount))return;
            if(u.Alive)u.hp+=u.MaxHp-hp;
            Tell(Signal.Experience,u,amount:amount);
            if(previous!=u.Xp.Level)Tell(Signal.Level,u,amount:u.Xp.Level);
        }
        void Heal(Fighter from,Fighter u,float baseValue)
        {
            if(!u.Alive||baseValue<=0)return;
            float amount=Math.Min(baseValue*from.Healing,u.MaxHp-u.hp);
            if(amount<=0)return;
            u.hp+=amount;
            Tell(Signal.Heal,u,amount:amount,other:from);
        }
        float Hurt(Fighter from,Fighter u,float amount)
        {
            if(!u.Alive||u.returning||amount<=0||from!=null&&!Rival(from,u))return 0;
            if(!u.Hero && from!=null && from.Alive)
            {
                if(Sees(u,from)) Remember(u,from);
                else u.Brain.think=0;
            }
            if(u.Hero && from!=null && from.Hero)
                amount*=from.Kit.role==Role.Mage || from.Kit.role==Role.Support ? Combat.rangedPvP : Combat.meleePvP;
            if(from!=null && from.Kind==Camp.Boss)amount*=from.bossDamageScale;
            amount*=u.Resistance;
            if(amount>0)u.lastDamage=Now;
            if(Filter!=null && u.Hero && Clock.Combat)amount=Filter.Absorb(from,u,amount);
            float absorbed=Math.Min(amount,u.shield);
            u.shield-=absorbed;
            float prior=u.hp;
            u.hp=TerrainRules.HealthAfter(u.hp,amount-absorbed,u.Hero,Clock.Combat);
            if(prior>u.hp||absorbed>0)Tell(Signal.Damage,u,amount:prior-u.hp,other:from);
            if(!u.Alive)
            {
                u.lastHit=from?.Id??-1;
                u.slot=-1;u.moving=false;
                Tell(Signal.Defeat,u,other:from);
                if(from!=null && from.Hero)Award(from,u);
            }
            return prior-u.hp;
        }
        void ScaleBoss(Fighter boss)
        {
            int count=0;
            for(int i=0;i<Population;i++)
                if(Units[i].Alive && Units[i].position.Distance(boss.position)<=Combat.bossJoinRadius)count++;
            int extra=Math.Max(0,count-1);
            float scale=1+extra*Combat.bossExtraHp;
            if(scale==boss.bossHealthScale)return;
            boss.hp*=scale/boss.bossHealthScale;
            boss.bossHealthScale=scale;
            boss.bossDamageScale=1+extra*Combat.bossExtraDamage;
        }

        public void CaptureHeal(int holder)
        {
            var u=Units[holder];
            if(!u.Alive || !u.Hero)return;
            float amount=Math.Min(u.MaxHp-u.hp,u.MaxHp*Combat.altarHeal);
            if(amount<=0)return;
            u.hp+=amount;
            Tell(Signal.Heal,u,amount:amount,other:u);
        }

        void Award(Fighter source,Fighter victim)
        {
            if(victim.Hero)
            {
                source.defeats++;
                Grant(source,"champion:"+victim.Id,Awards.elimination);
                return;
            }
            source.clears++;
            string id=victim.Home.id;
            if(firstClears.Add(id))
                Grant(source,id,victim.Kind==Camp.Boss?Awards.boss:victim.Kind==Camp.Buff?Awards.firstBuff:Awards.minor);
            if(victim.Kind==Camp.Buff)
            {
                victim.respawnAt=Clock.After(Awards.respawn);
                source.buffEnd=Clock.After(Awards.buffSeconds);
                Tell(Signal.Buff,source,amount:Awards.buffSeconds);
            }
            if(victim.Kind!=Camp.Boss)return;
            foreach(var ally in Units)
            {
                if(ally!=source && (Population!=12||!Ally(source,ally)||!ally.Alive))continue;
                float hp=ally.MaxHp;
                ally.blessing[victim.Home.region]=Clock.After(Awards.blessingSeconds);
                if(ally.Alive)ally.hp+=ally.MaxHp-hp;
                Tell(Signal.Blessing,ally,victim.Home.region,Awards.blessingSeconds,source);
            }
        }
    }
}
