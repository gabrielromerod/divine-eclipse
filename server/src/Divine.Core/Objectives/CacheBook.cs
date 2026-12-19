using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>One armor cache. The first player to reach it turns it into armor.</summary>
    public sealed class ArmorCache
    {
        public string Id { get; }
        public long Value { get; }
        public string? TakenBy { get; internal set; }

        internal ArmorCache(string id, long value) { Id = id; Value = value; }
    }

    /// <summary>
    /// Four starting caches, one per region, so a player with no stake can still gear up. Each holds
    /// 0.0005 SOL paid from the contract budget straight into armor, never into earnings.
    /// </summary>
    internal sealed class CacheBook
    {
        public const int Count = 4;
        public const long CacheValue = 500_000;

        private readonly MatchEconomy _economy;
        private readonly List<ArmorCache> _caches = new List<ArmorCache>();

        public CacheBook(MatchEconomy economy)
        {
            _economy = economy;
            for (int i = 0; i < Count; i++) _caches.Add(new ArmorCache("c" + (i + 1), CacheValue));
        }

        public IReadOnlyList<ArmorCache> All => _caches;

        public void Take(string id, string player)
        {
            ArmorCache cache = _caches.FirstOrDefault(c => c.Id == id) ?? throw new InvalidOperationException("CACHE_NOT_FOUND");
            if (cache.TakenBy == player) return;
            Guard.Require(cache.TakenBy == null, "WRONG_STATE");
            if (_economy.Balance(Accounts.Contracts) < cache.Value) throw new InvalidOperationException("NOTHING_TO_FUND");

            _economy.GrantArmor("cache:" + id, Accounts.Contracts, player, cache.Value);
            cache.TakenBy = player;
        }
    }
}
