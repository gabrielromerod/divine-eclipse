using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>One thing a player can wear on a slot: the same piece in a richer tier.</summary>
    public sealed class LoadoutItem
    {
        public string Id { get; }
        public ArmorPiece Piece { get; }
        public int Tier { get; }
        public string Name { get; }
        public string Lore { get; }
        public long Value { get; }
        public long Durability { get; }

        public LoadoutItem(string id, ArmorPiece piece, int tier, string name, string lore, long value)
        { Id = id; Piece = piece; Tier = tier; Name = name; Lore = lore; Value = value; Durability = ArmorCurve.Durability(value); }
    }

    /// <summary>
    /// The four tiers every armor slot offers. The value of the chosen tier is what the player puts at risk on that
    /// slot, so three slots at the top tier equal the 0.015 SOL cap. Proposed rule, pending team consensus.
    /// </summary>
    public static class ArmorTiers
    {
        public static readonly IReadOnlyList<long> Values = new long[] { 0, 1 * Lamports.PerMilliSol, 3 * Lamports.PerMilliSol, 5 * Lamports.PerMilliSol };
        static readonly string[] Epithets = { "Sencillo", "de Plata", "de Oro", "Divino" };

        public static IReadOnlyList<LoadoutItem> ItemsFor(string pantheon) =>
            ArmorCatalog.SetOf(pantheon).SelectMany(a => Values.Select((v, tier) =>
                new LoadoutItem(a.Id + "-t" + tier, a.Piece, tier, a.Name + " " + Epithets[tier], a.Lore, v))).ToList();

        /// <summary>Throws BAD_LOADOUT unless there are three pieces and each one is a value a tier offers.</summary>
        public static void Validate(IReadOnlyList<long>? pieces)
        {
            if (pieces == null || pieces.Count != 3 || pieces.Any(p => !Values.Contains(p))) throw new InvalidOperationException("BAD_LOADOUT");
            if (pieces.Sum() > Lamports.MaxEntryStake) throw new InvalidOperationException("BAD_LOADOUT");
        }
    }
}
