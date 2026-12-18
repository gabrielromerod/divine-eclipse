using System;
using System.Linq;
using Divine.Core;

namespace Divine.Combat
{
    /// <summary>The objectives as one player sees them: where they are and what state they are in.</summary>
    public static class WorldFrame
    {
        public static object For(MatchCombat fight, Core.Match match, string wallet)
        {
            WorldMap map = fight.World.Map;
            Objectives o = match.Objectives;
            return new
            {
                loot = o.Loot.Where(d => (d.State == LootState.OnMap && fight.World.IsVisible(d)) ||
                    (d.State == LootState.Carried && fight.VisibleTo(fight.IndexOf(wallet),fight.IndexOf(d.Carrier)))).Select(d =>
                {
                    var at = d.State == LootState.Carried ? Carrier(fight, d) : map.LootAt(d.Id);
                    return new { id = d.Id, x = At(at?.x), z = At(at?.z), carried = d.State == LootState.Carried, mine = d.Carrier == wallet };
                }).ToArray(),
                caches = o.Caches.Select((c, i) => new
                {
                    id = c.Id, x = i < map.Caches.Count ? map.Caches[i].Point.x : 0, z = i < map.Caches.Count ? map.Caches[i].Point.z : 0,
                    taken = c.TakenBy != null, mine = c.TakenBy == wallet, value = c.Value,
                }).ToArray(),
                shops = map.Shops.Select(s => new { x = s.Point.x, z = s.Point.z, r = s.Radius + 3f }).ToArray(),
                atShop = AtShop(fight, wallet),
                altars = map.Altars.Select(s => new { x = s.Point.x, z = s.Point.z, r = s.Radius }).ToArray(),
                sanctuaries = map.Sanctuaries.Select(s => new { x = s.Point.x, z = s.Point.z, r = s.Radius }).ToArray(),
                lostRelic = new { x = map.LostRelic?.Point.x ?? 0, z = map.LostRelic?.Point.z ?? 0, active = o.ContractsFor(wallet).Any(c => c.State == ContractState.Active && c.Kind == ContractKind.LostRelic && c.Carrier == null),
                    mine = o.ContractsFor(wallet).Any(c => c.Carrier == wallet && c.State == ContractState.Active) },
                altarOpen = Open(match, ContractKind.AltarOfFaith),
                relic = new
                {
                    x = map.Relic?.Point.x ?? 0, z = map.Relic?.Point.z ?? 0, r = map.Relic?.Radius ?? 0,
                    state = o.RelicState.ToString(), progress = o.RelicProgress, fund = o.RelicFund,
                },
                carrying = o.Loot.Count(d => d.State == LootState.Carried && d.Carrier == wallet),
            };
        }

        private static bool AtShop(MatchCombat fight, string wallet)
        {
            int unit = fight.IndexOf(wallet);
            return unit >= 0 && fight.Game.Units[unit].Alive && fight.World.Map.NearShop(fight.Game.Units[unit].position);
        }

        private static bool Open(Core.Match match, ContractKind kind) =>
            match.Objectives.Contracts.Any(c => c.Kind == kind && c.State == ContractState.Active);

        private static DivineEclipse.Arena.GroundPoint? Carrier(MatchCombat fight, LootDrop drop)
        {
            int unit = fight.IndexOf(drop.Carrier ?? "");
            return unit < 0 ? (DivineEclipse.Arena.GroundPoint?)null : fight.Game.Units[unit].position;
        }

        private static double At(float? value) => Math.Round(value ?? 0, 2);
    }
}
