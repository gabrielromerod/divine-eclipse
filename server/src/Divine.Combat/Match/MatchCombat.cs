using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Divine.Core;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>
    /// The authoritative fight of one match. It runs the shared arena rules at 30 steps a second,
    /// turns each player's commands into unit actions and feeds results back to the money rules:
    /// broken armor and eliminations. Units without a human (bots) follow the shared AI.
    /// </summary>
    public sealed partial class MatchCombat
    {
        public const int StepsPerSecond = 30;
        private const int MaxStepsPerUpdate = 12;

        private readonly Core.Match _match;
        private readonly IReadOnlyList<string> _wallets;
        private readonly ArmorShield _shield;
        private readonly Stopwatch _wall = Stopwatch.StartNew();
        private readonly Dictionary<int, (int by, double at)> _lastDamager = new Dictionary<int, (int, double)>();
        private readonly double[] _dealt;
        private readonly WorldRules _world;
        private long _steps, _restored;

        public PracticeSession Game { get; }
        public IReadOnlyList<string> Wallets => _wallets;
        public IReadOnlyCollection<string> Bots { get; }

        public MatchCombat(ArenaData data, Core.Match match, IReadOnlyList<string> wallets,
            IReadOnlyList<string> champions, IReadOnlyCollection<string> bots,
            IArenaSurface surface = null, ClosingPass[] passes = null)
        {
            _match = match;
            _wallets = wallets;
            Bots = bots;
            Game = PracticeSession.ForMatch(data.Map, surface ?? new FlatSurface(data.Map.halfSize), data.Climate,
                data.Progression, data.Tuning, champions, passes);
            for (int i = 0; i < wallets.Count; i++) if (bots.Contains(wallets[i])) Game.Humans.Remove(i);
            _shield = new ArmorShield(match, wallets);
            Game.Filter = _shield;
            _dealt = new double[wallets.Count];
            _kills = new int[wallets.Count];
            Game.Clock.AllowOvertime(MatchTiming.SuddenDeathSeconds);
            Game.OnNotice += Receive;
            _world = new WorldRules(new WorldMap(data.Map), match, Game, wallets, Announce);
            _shield.OnArmorDamage = _world.Hit;
        }

        partial void BeforeStep();
        partial void AfterStep();
        public long Steps => _steps;

        // Exclude replay CPU time from the amount of live simulation owed.
        public void ResumeClock() => _restored = _steps - (long)(_wall.Elapsed.TotalSeconds * StepsPerSecond);

        public WorldRules World => _world;

        public long[] ArmorLeft(string wallet) => _shield.Remaining(wallet);

        /// <summary>Bound work per call without discarding outstanding simulation steps.</summary>
        public void Update()
        {
            if (!Running()) return;
            long owed = _restored + (long)(_wall.Elapsed.TotalSeconds * StepsPerSecond) - _steps;
            for (long i = 0; i < Math.Min(owed, MaxStepsPerUpdate); i++) AdvanceStep();
        }

        private bool Running()
        {
            if (_match.State == MatchState.Ending && _match.Alive.Count > 1) SettleTie();
            if (_match.State != MatchState.Combat && _match.State != MatchState.SuddenDeath &&
                _match.State != MatchState.Preparation) return false;
            if (_match.State == MatchState.Preparation && Game.Clock.Ticks + 1 >= MatchTiming.PreparationSeconds * StepsPerSecond)
                return false;
            if (_match.Elapsed >= MatchTiming.PreparationSeconds && !Game.Clock.Combat) Game.Skip();
            return true;
        }

        /// <summary>Exact fixed step used by the host, recovery replay and accelerated tests.</summary>
        public void AdvanceStep()
        {
            if (!Running()) return;
            BeforeStep();
            _inStep = true;
            try { Game.Tick(default); }
            finally { _inStep = false; }
            _steps++;
            AfterStep();
            ResolveDeaths();
            if (_match.State == MatchState.Ending) return;
            _world.Control();
            if (_steps % StepsPerSecond == 0) _world.Step(false);
        }

        public void Steer(string wallet, GroundPoint move)
        {
            int unit = IndexOf(wallet);
            if (unit >= 0 && Game.Units[unit].Alive) Game.Steer(unit, move);
        }

        public void Order(string wallet, int slot, GroundPoint aim, bool assist)
        {
            int unit = IndexOf(wallet);
            if (unit >= 0 && Game.Units[unit].Alive) Game.Order(unit, slot, aim, assist || slot == 0);
        }

        /// <summary>The player left: the champion drops out of the arena without a payout to anyone.</summary>
        public void Remove(string wallet)
        {
            int unit = IndexOf(wallet);
            if (unit >= 0) Game.Units[unit].hp = 0;
        }

        public int IndexOf(string wallet)
        {
            for (int i = 0; i < _wallets.Count; i++) if (_wallets[i] == wallet) return i;
            return -1;
        }
    }
}
