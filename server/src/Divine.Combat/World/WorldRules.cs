using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>
    /// Turns where champions stand into objective actions, once a second: walking over loot picks it
    /// up, entering a sanctuary secures it, standing on an altar earns its ticks, carrying the Lost
    /// Relic to a sanctuary completes its contract and holding the center alone captures the relic. The money rules
    /// themselves stay in the match; this only decides who is close enough.
    /// </summary>
    public sealed partial class WorldRules
    {
        public const float PickupReach = 2.2f;
        public const int AltarEverySeconds = ContractRules.AltarSeconds;
        public const int WaveEverySeconds = 60;
        public const int WaveCount = 4;
        private int _wave;
        private const float RelicReach = 2.7f + 2f;

        private readonly Core.Match _match;
        private readonly PracticeSession _game;
        private readonly IReadOnlyList<string> _wallets;
        private readonly Action<string, int, long, GroundPoint> _announce;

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

        public void Step(bool includeAltar = true)
        {
            if (includeAltar) Control(MatchCombat.StepsPerSecond);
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
                Attempt(() => LostRelic(i, unit));
            }
            Alliance();
        }

        // A refusal means the rules said no right now (not funded, expired, already paid): try again later.
        private static void Attempt(Action action)
        {
            try { action(); }
            catch (InvalidOperationException e) when (e.Message == "WRONG_STATE" || e.Message == "ALREADY_PAID" ||
                e.Message == "BUDGET_SHORT" || e.Message == "CAP_REACHED" || e.Message == "NOTHING_TO_FUND") { }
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
                    _game.ObjectiveXp(index,"loot:" + drop.Id,_game.Awards.secureLoot);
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

        private IEnumerable<Contract> Active(ContractKind kind) =>
            _match.Objectives.Contracts.Where(c => c.Kind == kind && c.State == ContractState.Active).ToList();

        private int _relicFrames, _holder = -1;
        public void Hit(int victim)
        {
            if (victim != _holder) return;
            _relicFrames = 0;
            _holder = -1;
            _match.Objectives.InterruptRelic();
        }

        private void Relic(int frames)
        {
            if (_match.Objectives.RelicState != RelicState.Funded || Map.Relic == null) return;
            var near = Enumerable.Range(0, _wallets.Count)
                .Where(i => _game.Units[i].Alive && _match.Alive.Contains(_wallets[i])
                            && _game.Units[i].position.Distance(Map.Relic.Point) <= RelicReach).ToList();
            if (near.Count != 1) { Hit(_holder); return; }
            if (near[0] != _holder)
            {
                Hit(_holder);
                _holder = near[0];
            }
            _relicFrames += frames;
            if (_relicFrames < MatchCombat.StepsPerSecond) return;
            _relicFrames -= MatchCombat.StepsPerSecond;
            _match.Objectives.CaptureRelic(_wallets[near[0]], 1);
            _announce(_match.Objectives.RelicState == RelicState.Captured ? "RelicCaptured" : "RelicProgress",
                near[0], _match.Objectives.RelicProgress, Map.Relic.Point);
        }
    }
}
