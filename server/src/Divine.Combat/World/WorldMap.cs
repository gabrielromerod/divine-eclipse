using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>Where the match objectives stand in the arena, read from the map layout.</summary>
    public sealed class WorldMap
    {
        public sealed class Spot
        {
            public string Id;
            public GroundPoint Point;
            public float Radius;
            public int Region;
        }

        public IReadOnlyList<Spot> Altars { get; }
        public IReadOnlyList<Spot> Sanctuaries { get; }
        public IReadOnlyList<Spot> Caches { get; }
        public IReadOnlyList<Spot> Shops { get; }
        public Spot Relic { get; }
        public Spot LostRelic { get; }
        private readonly Dictionary<string, Spot> _loot = new Dictionary<string, Spot>();

        public WorldMap(ArenaMap map)
        {
            Altars = Of(map, "Altar");
            Sanctuaries = Of(map, "Sanctuary");
            Caches = Of(map, "StartingCache").OrderBy(s => s.Id.Length).ThenBy(s => s.Id).ToList();
            Shops = Of(map, "Village").Concat(Sanctuaries.Where(s => s.Id != "Eclipse.Sanctuary.1")).ToList();
            Relic = Of(map, "Relic").FirstOrDefault();
            LostRelic = Of(map, "LostRelic").FirstOrDefault();
            // The loot book numbers its drops l1..l8, two per region in region order.
            foreach (var region in Of(map, "Gold10G").GroupBy(s => s.Region).OrderBy(g => g.Key))
            {
                int k = 0;
                foreach (Spot spot in region.OrderBy(s => s.Id)) _loot["l" + (region.Key * 2 + ++k)] = spot;
            }
        }

        public bool NearShop(GroundPoint p) => Shops.Any(s => p.Distance(s.Point) <= s.Radius + 3f);

        public GroundPoint? LootAt(string lootId) => _loot.TryGetValue(lootId, out Spot s) ? s.Point : (GroundPoint?)null;

        private static List<Spot> Of(ArenaMap map, string kind) => map.sites.Where(s => s.kind == kind)
            .Select(s => new Spot { Id = s.id, Point = s.point, Radius = s.radius, Region = s.region }).ToList();
    }
}
