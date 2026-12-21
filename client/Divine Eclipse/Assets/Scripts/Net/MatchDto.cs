using System;

namespace DivineEclipse.Net
{
    // A snapshot of the consequences shown to a player, never a source of credited amounts.
    [Serializable] public sealed class DepartureReview
    {
        public string kind;
        public long loss,protectedArmor,ticket;
        public int pickups;

        public static DepartureReview Cancel()=>new DepartureReview{kind="cancel"};
        public static DepartureReview Abandon((long loss,long protectedArmor,long ticket,int pickups) shown)
            =>new DepartureReview{kind="abandon",loss=shown.loss,protectedArmor=shown.protectedArmor,
                ticket=shown.ticket,pickups=shown.pickups};
    }

    // What the realtime channel sends. Field names match the server exactly.
    [Serializable] public sealed class Typed { public string type, code; public int seq; public float browserMs; }

    [Serializable] public sealed class UnitRow
    {
        public int id, slot, level, team, durability;
        // Protocol 2: which groups of fields this row carries. See UnitState on the server.
        public int f;
        public string name;
        public bool hero, alive, hidden, masked, moving;
        public float x, z, dx, dz, hp, max, shield;
    }

    [Serializable] public sealed class EventRow
    {
        public long n;
        public string kind;
        public int unit, other, slot;
        public float amount, x, z;
    }

    [Serializable] public sealed class YouRow
    {
        public int unit, xp;
        // Movement acknowledgment and cast status are separate channels.
        public int ack, castId, castState;
        public long held;
        public float pace;
        public float[] cooldowns;
        public long[] armorLeft;
    }

    [Serializable] public sealed class ZoneRow { public float radius, rate; public int tier; }

    [Serializable] public sealed class LootRow { public string id; public float x, z; public bool carried, mine; }
    [Serializable] public sealed class SpotRow { public float x, z, r; public bool active, mine; }
    [Serializable] public sealed class CacheRow { public string id; public float x, z; public bool taken, mine; public long value; }
    [Serializable] public sealed class RelicRow { public float x, z, r, progress; public string state; public long fund; }

    [Serializable] public sealed class WorldRow
    {
        public LootRow[] loot;
        public SpotRow[] altars, sanctuaries;
        public SpotRow lostRelic;
        public RelicRow relic;
        public bool altarOpen, atShop;
        public CacheRow[] caches;
        public SpotRow[] shops;
        public int carrying;
    }

    [Serializable] public sealed class SnapshotMessage
    {
        public long step;
        // 2 when the frame carries only what changed, field by field. Absent on the first protocol.
        public int v;
        public bool delta, reuseWorld;
        public double seconds;
        public ZoneRow zone;
        public UnitRow[] units;
        public YouRow you;
        public EventRow[] events;
        public WorldRow world;
        public int[] armor;
    }

    // What the server's latency features allow. Absent on an older server, so everything reads false.
    [Serializable] public sealed class NetRow { public bool ack, casts, target, v2; public int buffer; }

    [Serializable] public sealed class WelcomeMessage { public long armor, earnings; public NetRow net; }

    [Serializable] public sealed class BalanceMessage { public long armor, earnings; }

    [Serializable] public sealed class PhaseMessage { public string state; }

    [Serializable] public sealed class EndedResult { public string[] standings; }

    [Serializable] public sealed class EndedMessage { public EndedResult result; }
}
