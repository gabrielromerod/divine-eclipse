using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>
    /// Turns where champions stand into objective actions, once a second: walking over loot picks it
    /// up, entering a sanctuary secures it, standing on an altar earns its ticks, reaching the lost
    /// relic completes its contract and holding the center alone captures the relic. The money rules
    /// themselves stay in the match; this only decides who is close enough.
    /// </summary>
    public sealed class WorldRules
    {
        public const float PickupReach = 2.2f;
        public const int AltarEverySeconds = 5;
        public const int WaveEverySeconds = 60;
        public const int WaveCount = 4;
        private int _wave;
        private const float RelicReach = 2.7f + 2f;

        private readonly Core.Match _match;
        private readonly PracticeSession _game;
        private readonly IReadOnlyList<string> _wallets;
        private readonly Action<string, int, long, GroundPoint> _announce;
        private readonly Dictionary<string, long> _lastTick = new Dictionary<string, long>();
        private long _seconds;

        public WorldMap Map { get; }

        public WorldRules(WorldMap map, Core.Match match, PracticeSession game, IReadOnlyList<string> wallets,
            Action<string, int, long, GroundPoint> announce)
        {
            Map = map; _match = match; _game = game; _wallets = wallets; _announce = announce;
        }

        /// <summary>Loot appears in waves, two drops every minute from minute 1, like bounty runes.</summary>
        public static long AppearsAt(string lootId) =>
            WaveEverySeconds * (1 + (int.Parse(lootId.Substring(1)) - 1) / 2);

        public bool IsVisible(LootDrop drop) => _match.Elapsed >= AppearsAt(drop.Id);

        public void Step()
        {
            _seconds++;
            if (_wave < WaveCount && _match.Elapsed >= WaveEverySeconds * (_wave + 1))
            {
                _wave++;
                var first = _match.Objectives.Loot.FirstOrDefault(d => AppearsAt(d.Id) == WaveEverySeconds * _wave);
                var at = first == null ? null : Map.LootAt(first.Id);
                if (at.HasValue) _announce("BountyAppeared", -1, _match.Objectives.Loot.Where(d => AppearsAt(d.Id) == WaveEverySeconds * _wave).Sum(d => d.Value), at.Value);
            }
            for (int i = 0; i < _wallets.Count; i++)
            {
                Fighter unit = _game.Units[i];
                if (!unit.Alive || !_match.Alive.Contains(_wallets[i])) continue;
                Attempt(() => Cache(i, unit));
                Attempt(() => Loot(i, unit));
                Attempt(() => Altar(i, unit));
                Attempt(() => LostRelic(i, unit));
            }
            Attempt(Relic);
        }

        // A refusal means the rules said no right now (not funded, expired, already paid): try again later.
        private static void Attempt(Action action)
        {
            try { action(); }
            catch (InvalidOperationException) { }
        }

        private void Loot(int index, Fighter unit)
        {
            string wallet = _wallets[index];
            foreach (LootDrop drop in _match.Objectives.Loot)
            {
                var at = Map.LootAt(drop.Id);
                if (drop.State == LootState.OnMap && at.HasValue && IsVisible(drop) && unit.position.Distance(at.Value) <= PickupReach)
                {
                    _match.Objectives.Pickup(drop.Id, wallet);
                    _announce("LootPicked", index, drop.Value, at.Value);
                }
                else if (drop.State == LootState.Carried && drop.Carrier == wallet && InSanctuary(unit.position))
                {
                    _match.Objectives.Secure(drop.Id, wallet);
                    _announce("LootSecured", index, drop.Value, unit.position);
                }
            }
        }

        private void Cache(int index, Fighter unit)
        {
            for (int i = 0; i < Map.Caches.Count && i < _match.Objectives.Caches.Count; i++)
            {
                ArmorCache cache = _match.Objectives.Caches[i];
                if (cache.TakenBy != null || unit.position.Distance(Map.Caches[i].Point) > PickupReach + 1) continue;
                _match.Objectives.TakeCache(cache.Id, _wallets[index]);
                _announce("CacheTaken", index, cache.Value, unit.position);
            }
        }

        private bool InSanctuary(GroundPoint p) => Map.Sanctuaries.Any(s => p.Distance(s.Point) <= s.Radius);

        private void Altar(int index, Fighter unit)
        {
            if (!Map.Altars.Any(a => unit.position.Distance(a.Point) <= a.Radius + 1f)) return;
            string wallet = _wallets[index];
            foreach (Contract c in Active(ContractKind.AltarOfFaith))
            {
                if (!c.Accepted.Contains(wallet)) _match.Objectives.Accept(c.Id, wallet);
                string key = c.Id;
                if (_lastTick.TryGetValue(key, out long last) && _seconds - last < AltarEverySeconds) continue;
                _lastTick[key] = _seconds;
                _match.Objectives.AltarTick(c.Id, wallet, c.TicksPaid + 1);
                _announce("AltarTick", index, ContractRules.AltarTick, unit.position);
            }
        }

        private void LostRelic(int index, Fighter unit)
        {
            if (Map.LostRelic == null || unit.position.Distance(Map.LostRelic.Point) > PickupReach + 1) return;
            string wallet = _wallets[index];
            foreach (Contract c in Active(ContractKind.LostRelic))
            {
                if (!c.Accepted.Contains(wallet)) _match.Objectives.Accept(c.Id, wallet);
                _match.Objectives.Complete(c.Id, wallet);
                _announce("ContractDone", index, c.Reward, unit.position);
            }
        }

        private IEnumerable<Contract> Active(ContractKind kind) =>
            _match.Objectives.Contracts.Where(c => c.Kind == kind && c.State == ContractState.Active).ToList();

        private void Relic()
        {
            if (_match.Objectives.RelicState != RelicState.Funded || Map.Relic == null) return;
            var near = Enumerable.Range(0, _wallets.Count)
                .Where(i => _game.Units[i].Alive && _match.Alive.Contains(_wallets[i])
                            && _game.Units[i].position.Distance(Map.Relic.Point) <= RelicReach).ToList();
            if (near.Count != 1) { _match.Objectives.InterruptRelic(); return; }
            _match.Objectives.CaptureRelic(_wallets[near[0]], 1);
            _announce(_match.Objectives.RelicState == RelicState.Captured ? "RelicCaptured" : "RelicProgress",
                near[0], _match.Objectives.RelicProgress, Map.Relic.Point);
        }
    }
}
