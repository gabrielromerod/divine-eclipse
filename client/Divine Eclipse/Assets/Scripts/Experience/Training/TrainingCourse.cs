using System;
using System.Linq;
using DivineEclipse.Arena;
using UnityEngine;

namespace DivineEclipse.Experience
{
    // A short strip of the real northern road. No wallet operation is possible
    // in this class. Each checkpoint reconstructs the exercise at its start.
    public sealed class TrainingCourse
    {
        public readonly RuleSet Rules;
        public readonly PracticeSession Game;
        public readonly string[] Steps={
            "welcome","funds","future","pot","stake","map","olympus","desert","shrines","andes","move",
            "cache","basic","one","two","ultimate","floor","minor","boss","accept","altar","ledger","pickup",
            "secure","lost","alliance","trade","forge","combat","exit","return","relic","prizes","leave",
            "disconnect","settle","finish"
        };
        public string Key=>Steps[Index];
        public int Index {get;private set;}
        public int Mistakes {get;private set;}
        public int Ticks {get;private set;}
        public bool Satisfied {get;private set;}
        public bool Done {get;private set;}
        public bool MaySkip=>Interactive&&Mistakes>=3&&!Satisfied;
        public bool Interactive=>Moving||Arena.Words.Has("wrong."+Key);
        public bool Moving=>Key is "move" or "basic" or "one" or "two" or "ultimate" or
            "minor" or "floor" or "altar" or "pickup" or "secure" or "exit" or "return";
        public bool Carrying=>Key=="pickup"&&Satisfied||Key=="secure"&&!Satisfied;
        public bool CanAct=>Moving&&!Satisfied&&!Done;
        public GroundPoint Target {get;private set;}
        public float Distance=>Game.Player.position.Distance(Target);
        public float GoalRadius {get;private set;}
        public int RequiredSlot=>Key switch{"basic"=>0,"one"=>1,"two"=>2,"ultimate"=>3,"minor"=>0,_=>-1};
        int altarFrames;
        public float Holding => altarFrames * Game.Clock.Step;
        public event Action Changed;
        public event Action<int> Progress;
        public event Action<string> Hint;
        public event Action Finished;
        GroundPoint move;
        double accrued,timeSinceAttempt,settled;
        bool advancing;
        readonly GroundPoint cache,altar,spawn,shrine;
        readonly GroundPoint bounty=new GroundPoint(0,38);
        Fighter Rival=>Game.Units[1];
        Fighter Harpy=>Game.Units[2];
        public long TickValue=>Rules.contracts.Single(c=>c.kind=="AltarOfFaith").reward/Rules.tickCap;
        public long ExampleStake=>Math.Min(1000000,Rules.maxEntryStake);
        public long Alliance=>Rules.contracts.Single(c=>c.kind=="DivineAlliance").reward*6/10;
        public long Plate=>Rules.shop.Min(x=>x.price);
        public long Provisional=>Ticks*TickValue+(AtOrPast("secure")?Rules.drop:0)+
            (AtOrPast("alliance")?Alliance:0)-(AtOrPast("forge")?Plate:0);
        public long Armor=>(AtOrPast("stake")?ExampleStake:0)+(AtOrPast("move")?Rules.cache:0)+(AtOrPast("forge")?Plate:0);
        public long Payout=>Armor+Provisional+Rules.prizes[2];
        public long Net=>Payout-ExampleStake-Rules.ticket;
        bool AtOrPast(string id)=>Index>Array.IndexOf(Steps,id)||Key==id&&Satisfied;

        public TrainingCourse(RuleSet rules,ArenaMap map,IArenaSurface surface,CombatTuning combat,Climate climate,
            ProgressionRules xp,int start=0)
        {
            Rules=rules;
            spawn=map.sites.Single(s=>s.id.EndsWith("Spawn.0_0")).point;
            cache=map.sites.First(s=>s.kind=="StartingCache"&&s.point.z>10).point;
            shrine=map.sites.First(s=>s.kind=="Sanctuary"&&s.region==0).point;
            altar=map.sites.First(s=>s.kind=="Altar"&&s.region==0).point;
            // Exercises have no time pressure. Only the explicit combat lesson
            // lifts the preparation floor. Use an existing late-game ring size.
            var practice=JsonUtility.FromJson<Climate>(JsonUtility.ToJson(climate));
            practice.preparation=3600;practice.duration=7200;
            var radius=climate.radius[climate.radius.Length-2];
            practice.radius=new[]{radius};practice.minutes=new[]{0f};
            practice.eclipseDamage=new[]{climate.eclipseDamage[0]};
            practice.eventInterval=7200;
            var points=map.sites.Where(s=>s.kind=="Spawn"||s.kind=="Altar"&&s.region==0||s.kind=="StartingCache"||s.kind=="Sanctuary").ToList();
            points.Add(new Site{kind="Minor",id="Training.Minor.m1",region=0,point=cache+new GroundPoint(0,5),radius=2});
            var trail=new ArenaMap{sites=points.ToArray(),center=map.center,halfSize=map.halfSize,roads=Array.Empty<Trail>()};
            Game=PracticeSession.ForMatch(trail,surface,practice,xp,combat,new[]{"Zeus","Ra"});
            Game.Player.Xp.Grant("training",xp.thresholds[3]);Game.Player.hp=Game.Player.MaxHp;
            Game.OnNotice+=Observe;
            Index=Math.Clamp(start,0,Steps.Length-1);
            Rival.hp=Harpy.hp=0;
            if(Index>=Array.IndexOf(Steps,"exit"))Game.Skip();
            Begin(true);
        }
        void Begin(bool restoring=false)
        {
            Satisfied=advancing=false;Mistakes=0;timeSinceAttempt=accrued=settled=altarFrames=0;move=default;
            var me=Game.Player;
            Game.Steer(0,default);
            Ticks=Index>Array.IndexOf(Steps,"altar")?2:0;
            GoalRadius=1.5f;Game.Markers.Clear();
            Target=spawn;
            if(restoring)
            {
                me.position=Index>=Array.IndexOf(Steps,"ledger")?altar:Index>Array.IndexOf(Steps,"move")?cache:spawn;
                if(Index>=Array.IndexOf(Steps,"secure"))me.position=bounty;
                if(Index>=Array.IndexOf(Steps,"lost"))me.position=shrine;
                if(Index>=Array.IndexOf(Steps,"combat"))me.position=spawn;
            }
            switch(Key)
            {
                case "move":Target=cache;Mark(MarkerKind.Cache);break;
                case "basic":case "one":case "two":case "ultimate":
                    Rival.position=cache+new GroundPoint(0,5);Rival.hp=Rival.MaxHp;
                    Target=Rival.position;GoalRadius=Game.Reach(me,RequiredSlot);
                    Array.Clear(me.ready,0,me.ready.Length);
                    break;
                case "floor":case "minor":
                    Rival.hp=0;Harpy.ResetGuard();
                    if(Key=="floor"){me.hp=2;me.shield=0;me.position=cache;}
                    else {me.hp=me.MaxHp;Array.Clear(me.ready,0,me.ready.Length);}
                    Target=Harpy.position;GoalRadius=2;break;
                case "boss":Harpy.hp=0;me.hp=me.MaxHp;break;
                case "accept":case "altar":Target=altar;GoalRadius=2.6f;Mark(MarkerKind.Altar);break;
                case "pickup":Target=bounty;Mark(MarkerKind.Loot);break;
                case "secure":case "trade":case "forge":
                    Target=shrine;GoalRadius=4.5f;Mark(MarkerKind.Sanctuary);break;
                case "combat":me.position=spawn;me.hp=me.MaxHp;break;
                case "exit":Target=new GroundPoint(0,Game.Clock.Radius+1.5f);Mark(MarkerKind.Relic);break;
                case "return":
                    if(restoring)me.position=new GroundPoint(0,Game.Clock.Radius+1.5f);
                    Target=spawn;Mark(MarkerKind.Sanctuary);break;
            }
            Game.Sample(me,false);Changed?.Invoke();
        }
        void Mark(MarkerKind kind)=>Game.Markers.Add(new Marker{kind=kind,at=Target,radius=GoalRadius});
        public void Answer(bool correct=true)
        {
            if(Done||Satisfied||Moving)return;
            if(!correct){Miss();return;}
            if(Key=="forge"&&(Provisional<Plate||Distance>GoalRadius)){Miss();return;}
            if(Key=="combat")Game.Skip();
            Complete();
        }
        public void Skip()
        {
            if(!MaySkip)return;
            if(Key=="altar")Ticks=2;
            if(Key=="floor"||Key=="minor")Harpy.hp=0;
            if(Key=="move"||Key=="secure"||Key=="return"||Key=="pickup"||Key=="altar")Game.Player.position=Target;
            Complete();
        }
        public void Next()
        {
            if(!Satisfied||Done||advancing)return;
            advancing=true;
            if(Index+1==Steps.Length){Done=true;Finished?.Invoke();return;}
            Index++;Progress?.Invoke(Index);Begin();
        }
        public void Retry()
        {
            if(!CanAct)return;
            int failures=Mistakes+1;
            Begin(true);
            Mistakes=failures;Changed?.Invoke();
        }
        void Miss()
        {
            Mistakes++;timeSinceAttempt=0;Hint?.Invoke("train.again");Changed?.Invoke();
        }
        void Complete()
        {
            if(Satisfied)return;
            Satisfied=true;move=default;Game.Steer(0,default);Changed?.Invoke();
        }
        public void Steer(GroundPoint delta)
        {
            if(!CanAct)return;
            move=delta;
        }
        public void Cast(int slot,GroundPoint point,bool assist)
        {
            if(!CanAct)return;
            if(slot<0||slot!=RequiredSlot)
            {
                if(timeSinceAttempt>.7)Miss();
                return;
            }

            if(!Game.Player.Ready(slot))return;
            if(!Game.Cast(Game.Player,slot,point,assist)&&timeSinceAttempt>.9)Miss();
        }
        void Observe(Notice n)
        {
            if(!CanAct)return;
            if(n.kind==Signal.Release&&n.subject==0&&n.slot==RequiredSlot&&RequiredSlot>0)Complete();
            if(n.kind==Signal.Damage&&n.subject==Rival.Id&&n.other==0&&Key=="basic")Complete();
            if(n.kind==Signal.Defeat&&n.subject==Harpy.Id&&Key=="minor")Complete();
            if(n.kind==Signal.Damage&&n.subject==0&&Key=="floor"&&Game.Player.hp==1)Complete();
        }
        public void Step(float seconds)
        {
            if(!Moving||Done)return;
            accrued+=Math.Min(.25f,seconds);
            while(accrued>=Game.Clock.Step)
            {
                accrued-=Game.Clock.Step;
                if(Satisfied)
                {
                    settled+=Game.Clock.Step;
                    if(settled>.95||Key=="floor"||Key=="exit")continue;
                }
                Game.Steer(0,CanAct?move:default);
                Game.Tick(default);
                if(!CanAct)continue;
                timeSinceAttempt+=Game.Clock.Step;
                var me=Game.Player;
                if(!me.Alive){me.position=spawn;me.hp=me.MaxHp;Miss();}
                if(Key=="floor"||Key=="minor")Target=Harpy.position;
                if(timeSinceAttempt>24)Miss();
                switch(Key)
                {
                    case "move":case "pickup":case "secure":if(Distance<=GoalRadius)Complete();break;
                    case "altar":
                        if(Distance<=GoalRadius)
                        {
                            timeSinceAttempt=0;
                            if(++altarFrames>=(int)Math.Round(Rules.altarSeconds/Game.Clock.Step))
                            {
                                altarFrames=0;
                                Ticks++;
                                Changed?.Invoke();
                                if(Ticks==2)Complete();
                            }
                        }
                        break;
                    case "exit":if(me.position.Length>Game.Clock.Radius+.08f)Complete();break;
                    case "return":if(me.position.Length<Game.Clock.Radius-1)Complete();break;
                }
            }
        }
    }
}
