using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    public enum LootState { OnMap, Carried, Secured, Void }

    /// <summary>One SOL drop. It pays only when its carrier secures it at a sanctuary.</summary>
    public sealed class LootDrop
    {
        public string Id { get; }
        public int Region { get; }
        public long Value { get; }
        public LootState State { get; internal set; } = LootState.OnMap;
        public string? Carrier { get; internal set; }

        internal LootDrop(string id, int region, long value)
        {
            Id = id;
            Region = region;
            Value = value;
        }
    }

    /// <summary>
    /// The MVP loot: 8 drops of 0.0001 SOL, two in each of four regions, funded by the loot budget.
    /// Carrying moves no money. Securing credits the carrier. A dead or departed carrier drops it.
    /// </summary>
    internal sealed class LootBook
    {
        public const int Drops = 8;
        public const long DropValue = 100_000;

        private readonly MatchEconomy _economy;
        private readonly List<LootDrop> _drops = new List<LootDrop>();

        public LootBook(MatchEconomy economy)
        {
            _economy = economy;
            for (int i = 0; i < Drops; i++) _drops.Add(new LootDrop("l" + (i + 1), i / 2, DropValue));
        }

        public IReadOnlyList<LootDrop> All => _drops;

        public LootDrop Get(string id) =>
            _drops.FirstOrDefault(d => d.Id == id) ?? throw new InvalidOperationException("LOOT_NOT_FOUND");

        public void Pickup(string id, string player)
        {
            LootDrop drop = Get(id);
            Guard.Require(drop.State == LootState.OnMap, "WRONG_STATE");
            drop.State = LootState.Carried;
            drop.Carrier = player;
        }

        public void Secure(string id, string player)
        {
            LootDrop drop = Get(id);
            if (drop.State == LootState.Secured && drop.Carrier == player) return;
            if (drop.State != LootState.Carried || drop.Carrier != player) throw new InvalidOperationException("NOT_CARRIED");

            _economy.Record("loot:" + id, "secure_loot", new[]
                { new LedgerEntry(Accounts.Loot, Accounts.Earnings(player), drop.Value) });
            drop.State = LootState.Secured;
        }

        /// <summary>The carrier was eliminated or abandoned: the unsecured loot returns to the map.</summary>
        public void DropCarriedBy(string player)
        {
            foreach (LootDrop drop in _drops.Where(d => d.State == LootState.Carried && d.Carrier == player))
            {
                drop.State = LootState.OnMap;
                drop.Carrier = null;
            }
        }

        /// <summary>The relic takes the unclaimed loot money, so the remaining drops disappear.</summary>
        public void VoidUnsecured()
        {
            foreach (LootDrop drop in _drops.Where(d => d.State != LootState.Secured)) drop.State = LootState.Void;
        }
    }
}
