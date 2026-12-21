using System;
using System.Linq;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    internal sealed partial class MatchBot
    {
        private Fighter ChooseTarget()
        {
            Fighter chosen = null;
            float top = float.NegativeInfinity;
            foreach (var target in Game.Units)
            {
                if (!Game.Sees(hero,target) || !Game.Rival(hero,target)) continue;
                // A distant camp behind a ridge should not override the current route.
                if(!target.Hero && !Game.Surface.Clear(Here,target.position) &&
                    target.position.Distance(Here)>target.Creature.aggro)continue;
                float d = target.position.Distance(Here);
                if (Combat && target.position.Length > Radius && d > hero.Stats.range) continue;
                // Before combat, fight for resources. Do not farm rivals stuck on the health floor.
                if (!Combat && target.Hero && (target.hp <= .35f * target.MaxHp || d > 4.5f || Health < .6f)) continue;
                if (target.Kind == Camp.Boss && Health < .57f && target.hp > target.MaxHp*.3f) continue;
                float value = target.Hero ? (Combat ? 23 : 1) : target.Kind == Camp.Buff ? 13 : target.Kind == Camp.Boss ? 14 : 9;
                float risk = target.hp / target.MaxHp * (target.Kind == Camp.Boss ? 11 : 6);
                if (target.Hero && Tasks.Loot.Any(l => l.State == Divine.Core.LootState.Carried && l.Carrier == fight.Wallets[target.Id])) value += 4;
                float score = value - d - risk + (target.Id == lastTarget ? 3 : 0);
                if (score > top) { chosen=target;top=score; }
            }
            return chosen;
        }

        private GroundPoint Escape(Fighter foe)
        {
            if (foe == null && previous == "retreat") return destination;
            GroundPoint source = foe?.position ?? Here.Unit * 90;
            var away = (Here-source).Unit;
            var cover = Game.Map.sites.Where(s => s.kind is "Cover" or "Sanctuary" or "Junction" &&
                s.point.Length < Radius-2 && Here.Distance(s.point) < 15 && (s.point-Here).Dot(away) > 3)
                .OrderByDescending(s => s.point.Distance(source) + (s.kind == "Cover" ? 4 : 0)).FirstOrDefault();
            return cover?.point ?? Here + away * 8;
        }

        private void Engage(Fighter foe)
        {
            var delta = foe.position-Here;
            float range = hero.Stats.range;
            if (!Game.Surface.Clear(Here,foe.position)) { Set("seek-sight",foe.position); return; }
            var side = new GroundPoint(-delta.Unit.z,delta.Unit.x) * (hero.Id%2 == 0 ? 1 : -1);
            switch (hero.Kit.role)
            {
                case Role.Tank:
                    Set("engage",delta.Length < range*.8f ? Here : foe.position); break;
                case Role.Assassin:
                    Set("flank",delta.Length > range ? foe.position + side * Math.Min(3,delta.Length*.38f) : Here); break;
                case Role.Support:
                    Set("protect",delta.Length < range*.58f ? Here - delta.Unit * 3 : foe.position - delta.Unit * range*.73f); break;
                default:
                    var offset = delta.Length < range*.64f ? Here - delta.Unit * 3 : foe.position - delta.Unit * range*.78f;
                    Set("kite",offset + side * .8f); break;
            }
            // Keep a fighting stance inside a visible camp. Otherwise a ranged bot can
            // repeatedly draw the guard over its leash and restore all of its health.
            if (foe.Hero) return;
            var offsetFromCamp = destination - foe.Home.point;
            float margin = Math.Max(1f, hero.Speed * (delay + 1) * Game.Clock.Step);
            float limit = Math.Max(0, foe.Creature.leash - margin);
            if (offsetFromCamp.Length > limit)
                Set(intent, foe.Home.point + offsetFromCamp.Unit * limit);
        }

        private int Support(bool threat)
        {
            if (hero.Busy) return -1;
            var ally = Game.Units.Where(u => u.Hero && Game.Ally(hero,u) && Game.Sees(hero,u)
                && Here.Distance(u.position) <= Game.Combat.castRange && Game.Surface.Clear(Here,u.position))
                .OrderBy(u => u.hp/u.MaxHp).FirstOrDefault() ?? hero;
            for (int i=1;i<=3;i++)
            {
                var action = hero.Kit.actions[i];
                if (!hero.Ready(i) || action.shape != Shape.Aid) continue;
                var affected = action.self ? hero : ally;
                bool heal = action.heal > 0 && affected.hp < affected.MaxHp * .76f;
                bool protect = action.shield > 0 && affected.shield < 1 && threat;
                if (!heal && !protect) continue;
                fight.Order(wallet,i,affected.position,false);
                return i;
            }
            return -1;
        }

        private int Attack(Fighter target)
        {
            if (hero.Busy || !Game.Surface.Clear(Here,target.position)) return -1;
            float d = Here.Distance(target.position);
            for (int i=3;i>=0;i--)
            {
                if (!hero.Ready(i)) continue;
                var power = hero.Kit.actions[i];
                if (power.shape == Shape.Aid) continue;
                if (d > (power.self ? Game.Combat.Radius(i) : Game.Reach(hero,i))) continue;
                if (i == 3 && (target.Kind == Camp.Minor || target.hp < hero.Stats.damage && hero.Ready(0))) continue;
                if (power.shape == Shape.Dash && (d < hero.Stats.range*.8f || Game.Clock.Now < hero.rootEnd)) continue;
                var cursor = target.position;
                if (target.moving && i != 0 && !power.self)
                {
                    float lead = power.release + (power.shape == Shape.Bolt ? d/Game.Combat.boltSpeed : 0);
                    cursor += target.direction * (lead * confidence * target.Speed);
                }
                Game.Order(hero.Id,i,cursor,i == 0,target.Id);
                return i;
            }
            return -1;
        }
    }
}
