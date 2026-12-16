using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using DivineEclipse.Arena;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        public const string PracticeConfig=EnvironmentRoot+"/DE_Practice.asset";

        // Seed once. Rebuilding the map or bindings must preserve the team's Inspector tuning.
        public static PracticeSettings PracticeAsset()
        {
            var current=AssetDatabase.LoadAssetAtPath<PracticeSettings>(PracticeConfig);
            if(current)return current;
            var asset=ScriptableObject.CreateInstance<PracticeSettings>();
            var c=asset.combat;
            ClassStats Class(Role role,float hp,float damage,float frequency,float speed,float range)
                =>new ClassStats{role=role,hp=hp,damage=damage,frequency=frequency,speed=speed,range=range};
            c.classes=new[]{
                Class(Role.Tank,1250,60,.9f,5,2.5f),Class(Role.Assassin,850,85,1.2f,6,2.5f),
                Class(Role.Mage,950,75,1,5.5f,8),Class(Role.Support,1050,55,1,5.5f,7)
            };
            c.minor=new EncounterStats{hp=265,damage=21,speed=3.3f,attackRange=1.94f,
                interval=1.62f,windup=.47f,aggro=5.5f,leash=11};
            c.buff=new EncounterStats{hp=435,damage=32,speed=3.7f,attackRange=2.14f,
                interval=1.48f,windup=.47f,aggro=6.5f,leash=12};
            c.boss=new EncounterStats{hp=1375,damage=53,speed=3.5f,attackRange=2.5f,interval=1.75f,
                windup=.47f,aggro=8.5f,leash=15,warning=1.15f,specialRadius=3.5f,specialDamage=128,specialCooldown=7};
            c.wildlife=new[]{
                new CreatureSet{first="Harpy",second="Harpy",buff="Harpy",boss="Cyclops"},
                new CreatureSet{first="Kappa",second="Kappa",buff="Kappa",boss="Oni"},
                new CreatureSet{first="Condor",second="Puma",buff="Puma",boss="Amaru"},
                new CreatureSet{first="Scarab",second="Scarab",buff="Scarab",boss="Sphinx"}
            };
            c.roster=Abilities().GroupBy(a=>a.god).Select(group=>{
                var preview=group.OrderBy(p=>p.Index).ToArray();
                var role=(Role)Enum.Parse(typeof(Role),preview[0].role);
                var stats=c.Stats(role);
                var kit=new Champion{id=group.Key,role=role,region=Array.IndexOf(Compass,preview[0].realm),actions=new ActionSpec[4]};
                var release=Entry(kit.id).release;
                for(int slot=0;slot<4;slot++)
                {
                    var a=slot==0?new ActionSpec{shape=preview[0].shape=="Sweep"?Shape.Melee:Shape.Bolt,
                        damage=stats.damage,cooldown=1/stats.frequency}:Special(kit.id,slot);
                    a.release=(release.Length==4?release[slot]:new[]{12,17,23,36}[slot])/30f;
                    a.name=preview[slot].ability;
                    kit.actions[slot]=a;
                }
                return kit;
            }).ToArray();
            Require(c.roster.Length==16 && c.roster.All(k=>k.region>=0 && k.actions.All(a=>a.cooldown>0 && a.name.Length>0)),"complete combat config");
            AssetDatabase.CreateAsset(asset,PracticeConfig);
            AssetDatabase.SaveAssets();
            Record("Practice · Tuning","16 kits, three camp profiles, climate and progression",PracticeConfig);
            return asset;
        }

        // §4 fixes the four original kits. Other numbers and unspecified delivery details are
        // adjustable local defaults. The art preview never resolves a hit or a reward.
        static ActionSpec Special(string id,int slot)
        {
            var a=new ActionSpec{shape=Shape.Area};
            void Hit(float amount,float cooldown,Shape shape=Shape.Area){a.damage=amount;a.cooldown=cooldown;a.shape=shape;}
            void Aid(float healing,float shield,float cooldown,float seconds)
            {a.heal=healing;a.shield=shield;a.cooldown=cooldown;a.seconds=seconds;a.shape=Shape.Aid;}
            switch(id+slot)
            {
                case "Zeus1":Hit(120,7,Shape.Bolt);a.chains=1;break;
                case "Zeus2":Hit(90,10);break;
                case "Zeus3":Hit(260,40);break;
                case "Ra1":Hit(150,8,Shape.Bolt);break;
                case "Ra2":Hit(60,12);a.blind=1.5f;break;
                case "Ra3":Hit(280,45);break;
                case "Amaterasu1":Aid(140,0,10,0);break;
                case "Amaterasu2":Aid(0,160,12,5);break;
                case "Amaterasu3":Hit(180,45);a.selfHeal=180;break;
                case "Inti1":Hit(130,7);break;
                case "Inti2":Hit(100,11);a.ticks=4;a.tickInterval=.5f;a.slow=.25f;a.seconds=2;break;
                case "Inti3":Hit(270,42);break;

                case "Poseidon1":Aid(0,155,10,4);a.self=true;break;
                case "Poseidon2":Hit(104,9);a.slow=.28f;a.seconds=2;break;
                case "Poseidon3":Hit(214,39);a.root=1.15f;break;
                case "Ares1":Hit(112,8,Shape.Dash);break;
                case "Ares2":Hit(158,11);a.self=true;break;
                case "Ares3":Hit(247,39);a.self=true;a.haste=.24f;a.seconds=4;break;
                case "Athena1":Aid(0,150,10,5);break;
                case "Athena2":Aid(95,0,12,4);a.group=true;a.haste=.19f;break;
                case "Athena3":Aid(132,142,43,5);a.group=true;break;
                case "Horus1":Aid(0,132,10,4);a.self=true;a.resist=.15f;break;
                case "Horus2":Hit(116,10);a.root=.68f;break;
                case "Horus3":Hit(198,42);a.shield=146;a.seconds=4;a.group=true;break;
                case "Neith1":Hit(112,9,Shape.Trap);a.root=1.35f;break;
                case "Neith2":Hit(165,10,Shape.Bolt);break;
                case "Neith3":Hit(224,41);a.root=1.55f;break;
                case "Anubis1":Hit(95,8);a.root=.88f;break;
                case "Anubis2":Hit(126,10,Shape.Bolt);a.drain=.85f;break;
                case "Anubis3":Hit(186,42);a.heal=155;a.group=true;break;
                case "Tsukuyomi1":Hit(111,7);a.blind=1.2f;break;
                case "Tsukuyomi2":Hit(132,11);a.slow=.24f;a.seconds=2.2f;break;
                case "Tsukuyomi3":Hit(247,44);a.blind=2;break;
                case "Raijin1":Hit(98,7);a.self=true;a.slow=.27f;a.seconds=2;break;
                case "Raijin2":Aid(0,177,12,5);a.self=true;break;
                case "Raijin3":Hit(222,42);a.ticks=3;a.tickInterval=.5f;break;
                case "Susanoo1":Hit(93,7,Shape.Dash);a.haste=.21f;a.seconds=2.5f;break;
                case "Susanoo2":Hit(144,9);a.self=true;break;
                case "Susanoo3":Hit(251,41);a.slow=.24f;a.seconds=2.7f;break;
                case "Viracocha1":Aid(0,188,12,5);a.self=true;break;
                case "Viracocha2":Hit(101,9);a.root=1;break;
                case "Viracocha3":Hit(208,44);a.selfHeal=112;break;
                case "Supay1":Hit(104,7,Shape.Dash);break;
                case "Supay2":Hit(95,10);a.vulnerable=.15f;a.seconds=4;break;
                case "Supay3":Hit(257,43);a.drain=.36f;break;
                case "Pachamama1":Hit(83,8);a.root=1.22f;break;
                case "Pachamama2":Aid(126,0,11,4);a.group=true;a.resist=.12f;break;
                case "Pachamama3":Aid(242,85,46,4);a.group=true;break;
                default:throw new InvalidOperationException(id+" slot "+slot);
            }
            return a;
        }
    }
}
