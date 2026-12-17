using static DivineEclipse.Arena.Words;
using DivineEclipse.Arena;
using DivineEclipse.Net;

namespace DivineEclipse.Match
{
    /// <summary>Turns the server's objectives into minimap markers and a plain sentence about what to do next.</summary>
    public static class WorldMirror
    {
        public static void Apply(PracticeSession game, WorldRow world)
        {
            var marks = game.Markers;
            marks.Clear();
            if (world == null) return;
            foreach (var s in world.sanctuaries) marks.Add(Mark(MarkerKind.Sanctuary, s.x, s.z, s.r));
            if (world.shops != null) foreach (var s in world.shops) marks.Add(Mark(MarkerKind.Shop, s.x, s.z, s.r));
            if (world.caches != null) foreach (var c in world.caches) if (!c.taken) marks.Add(Mark(MarkerKind.Cache, c.x, c.z, 0));
            foreach (var a in world.altars) marks.Add(Mark(MarkerKind.Altar, a.x, a.z, a.r));
            foreach (var d in world.loot) marks.Add(Mark(MarkerKind.Loot, d.x, d.z, 0, d.mine));
            if (world.lostRelic != null && world.lostRelic.active) marks.Add(Mark(MarkerKind.LostRelic, world.lostRelic.x, world.lostRelic.z, 0));
            if (world.relic != null && world.relic.state == "Funded") marks.Add(Mark(MarkerKind.Relic, world.relic.x, world.relic.z, world.relic.r));
        }

        static Marker Mark(MarkerKind kind, float x, float z, float radius, bool mine = false) =>
            new Marker { kind = kind, at = new GroundPoint(x, z), radius = radius, mine = mine };

        public static void Armor(PracticeSession game, SnapshotMirror mirror, int[] pieces)
        {
            if (pieces == null) return;
            if (game.Armor.Length != game.Units.Length) game.Armor = new int[game.Units.Length];
            for (int server = 0; server < pieces.Length; server++)
            {
                int local = mirror.Local(server);
                if (local < game.Armor.Length) game.Armor[local] = pieces[server];
            }
        }

        public static string Goal(WorldRow world)
        {
            if (world == null) return "";
            if (world.carrying > 0) return T("hud.pickup");
            if (world.relic?.state == "Funded") return T("bridge.center",(int)world.relic.progress);
            if (world.caches != null && !HasCache(world) && AnyFree(world)) return T("bridge.cache");
            if (world.altarOpen) return T("bridge.altar");
            if (world.lostRelic?.active == true) return T("bridge.find");
            return T("bridge.goal");
        }

        static bool AnyFree(WorldRow world)
        {
            foreach (var c in world.caches) if (!c.taken) return true;
            return false;
        }

        static bool HasCache(WorldRow world)
        {
            foreach (var c in world.caches) if (c.mine) return true;
            return false;
        }

        public static string Say(string kind, long amount)
        {
            switch (kind)
            {
                case "LootPicked": return T("hud.pickup");
                case "LootSecured": return T("hud.posted",T("event.loot"),Usdc.Delta(amount));
                case "BountyAppeared": return T("common.pair",T("hud.wave"),Usdc.Show(amount));
                case "CacheTaken": return T("hud.posted",T("event.cache"),Usdc.Delta(amount));
                case "AltarTick": return T("hud.posted",T("event.altar"),Usdc.Delta(amount));
                case "ContractDone": return T("hud.posted",T("event.contract"),Usdc.Delta(amount));
                case "RelicProgress": return T("bridge.center",amount);
                case "RelicCaptured": return T("bridge.captured");
                default: return null;
            }
        }
    }
}
