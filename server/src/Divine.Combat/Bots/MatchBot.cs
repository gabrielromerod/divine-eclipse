using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>Decide using public objectives and the same perception, command and collision paths as human seats.</summary>
    internal sealed partial class MatchBot
    {
        private readonly MatchCombat fight;
        private readonly MatchEntry room;
        private readonly Fighter hero;
        private readonly string wallet;
        private readonly int delay;
        private readonly float confidence;
        private readonly List<GroundPoint> route = new();
        private readonly HashSet<string> cleared = new();
        private readonly Dictionary<string,long> revisit = new();
        private int corner, lastTarget=-1;
        private long next, repath, retreat, lastLogged;
        private string intent = "", previous = "";
        private GroundPoint destination, lastGoal;
        private readonly Action<BotDecision> log;
        private PracticeSession Game => fight.Game;
        private GroundPoint Here => hero.position;
        private float Health => hero.hp / hero.MaxHp;
        private float Radius => Game.Clock.Radius;
        private long Tick => fight.Steps;
        private bool Combat => Game.Clock.Combat;
        private WorldMap Map => fight.World.Map;
        private Objectives Tasks => room.Match.Objectives;

        internal MatchBot(MatchCombat fight, MatchEntry room, int seat, Action<BotDecision> log)
        {
            this.fight = fight;
            this.room = room;
            this.log = log;
            hero = Game.Units[seat];
            wallet = room.Match.Roster[seat];
            delay = room.Difficulty == "easy" ? 16 : room.Difficulty == "hard" ? 5 : 9;
            confidence = room.Difficulty == "easy" ? .3f : room.Difficulty == "hard" ? .92f : .62f;
            Game.Humans.Add(seat); // Disable practice AI for this seat, including seat zero.
        }

        internal void Step()
        {
            if (!hero.Alive || room.Match.HasAbandoned(wallet)) return;
            if (Tick >= next)
            {
                next = Tick + delay;
                Plan();
            }
            Travel();
        }

        private void Plan()
        {
            var foe = ChooseTarget();
            var jobs = Tasks.ContractsFor(wallet).Where(c => c.State == ContractState.Active &&
                room.Match.Now < c.ExpiresAt).ToArray();
            var partner = Negotiate(jobs);
            var objective = Objective(jobs);
            float danger = Math.Min(Radius*.24f,4f);
            bool urgent = Combat && Here.Length >= Radius-danger;
            bool threat = foe != null && Here.Distance(foe.position) < Game.Combat.engageRange;
            if (threat && Health < .32f && (retreat == 0 || Tick > retreat + 90))
                retreat = Tick + (long)(Game.Combat.disengage * MatchCombat.StepsPerSecond);
            int slot = Support(threat);
            bool cooperating = partner != null && foe != null && foe.Hero && fight.Wallets[foe.Id] == partner;
            if (urgent) Set("safe-zone", Here.Unit * Math.Max(0, Radius-danger-5));
            else if (Tick < retreat)
                Set("retreat", Escape(foe));
            else if (objective.kind is "deliver" or "alliance" or "relic" || cooperating)
                Set(objective.kind,objective.point);
            else if (foe != null && (threat || objective.kind is "patrol" or "camp" || Combat && foe.Hero))
                Engage(foe);
            else Set(objective.kind,objective.point);
            if (slot < 0 && !cooperating && foe != null && (!urgent || threat)) slot = Attack(foe);
            if (intent == "shop" && Map.NearShop(Here)) Purchase();
            int id = foe?.Id ?? -1;
            if (intent != previous || lastTarget != id || slot >= 0 || Tick - lastLogged >= 150)
            {
                log(new BotDecision(Tick,hero.Id,room.Difficulty,hero.Kit.role.ToString(),intent,id,
                    destination.x,destination.z,slot,Health));
                previous = intent; lastTarget = id; lastLogged = Tick;
            }
        }

        private void Set(string action,GroundPoint point)
        {
            intent = action;
            float safe = Radius - Math.Min(2,Radius*.2f);
            destination = Combat && point.Length > safe ? point.Unit * safe : point;
        }

        private void Travel()
        {
            float stride = hero.Speed * Game.Clock.Step;
            if (hero.Busy || Here.Distance(destination) < Math.Max(.21f,stride))
            { fight.Steer(wallet,default); return; }
            if (Tick >= repath || lastGoal.Distance(destination) > .68f || corner >= route.Count)
            {
                repath = Tick+60;
                lastGoal = destination;
                route.Clear(); corner = 0;
                if (!Game.Surface.Path(Here,destination,route))
                { fight.Steer(wallet,default); return; }
            }
            while (corner < route.Count && Here.Distance(route[corner]) < .005f) corner++;
            var towards = (corner < route.Count ? route[corner] : destination) - Here;
            fight.Steer(wallet,stride>0 && towards.Length<stride ? towards*(1f/stride) : towards.Unit);
        }
    }
}
