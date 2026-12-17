using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>
    /// Rule G4: armor absorbs all damage from other players until a piece breaks, and damage splits
    /// equally across intact pieces. A broken piece pays its value to the attackers by damage dealt.
    /// Zone and creature damage bypasses armor, so a break always has a player to pay.
    /// </summary>
    public sealed class ArmorShield : IDamageFilter
    {
        private readonly Core.Match _match;
        private readonly IReadOnlyList<string> _wallets;
        private readonly Dictionary<string, double[]> _taken = new Dictionary<string, double[]>();
        private readonly Dictionary<string, Dictionary<string, double>[]> _by =
            new Dictionary<string, Dictionary<string, double>[]>();

        public ArmorShield(Core.Match match, IReadOnlyList<string> wallets)
        {
            _match = match;
            _wallets = wallets;
            foreach (string wallet in wallets)
            {
                _taken[wallet] = new double[3];
                _by[wallet] = new[] { New(), New(), New() };
            }
        }

        private static Dictionary<string, double> New() => new Dictionary<string, double>();

        /// <summary>Damage left on each piece before it breaks. Zero when the piece is gone.</summary>
        public long[] Remaining(string wallet)
        {
            var left = new long[3];
            for (int p = 0; p < 3; p++)
            {
                long value = _match.Economy.PieceValue(wallet, (ArmorPiece)p);
                if (value > 0) left[p] = (long)Math.Max(0, ArmorCurve.Durability(value) - _taken[wallet][p]);
            }
            return left;
        }

        public Action<int> OnArmorDamage { get; set; }

        public float Absorb(Fighter from, Fighter victim, float amount)
        {
            if (from == null || !from.Hero || !victim.Hero || from.Id >= _wallets.Count || victim.Id >= _wallets.Count) return amount;
            if (_match.State != MatchState.Combat && _match.State != MatchState.SuddenDeath) return amount;
            string target = _wallets[victim.Id], source = _wallets[from.Id];
            var intact = Enumerable.Range(0, 3).Where(p => _match.Economy.PieceValue(target, (ArmorPiece)p) > 0).ToList();
            if (intact.Count == 0 || target == source) return amount;

            OnArmorDamage?.Invoke(victim.Id);
            float through = 0;
            foreach (int piece in intact)
            {
                double share = amount / intact.Count;
                double room = ArmorCurve.Durability(_match.Economy.PieceValue(target, (ArmorPiece)piece)) - _taken[target][piece];
                double soaked = Math.Min(share, room);
                _taken[target][piece] += soaked;
                _by[target][piece][source] = _by[target][piece].GetValueOrDefault(source) + soaked;
                through += (float)(share - soaked);
                if (soaked >= room) Break(target, piece);
            }
            return through;
        }

        private void Break(string target, int piece)
        {
            var attackers = _by[target][piece].OrderBy(a => a.Key, StringComparer.Ordinal)
                .Select(a => new Attacker(a.Key, Math.Max(1, (long)Math.Round(a.Value)))).ToList();
            _taken[target][piece] = 0;
            _by[target][piece].Clear();
            _match.BreakArmor(target, (ArmorPiece)piece, attackers);
        }
    }
}
