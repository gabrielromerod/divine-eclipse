using Divine.Core;

namespace Divine.Api.Http
{
    /// <summary>The equipment screen of one player: what is worn on each slot and what else could be worn.</summary>
    public static class ArmorViews
    {
        public static object Loadout(MatchEntry entry, string wallet)
        {
            string pantheon = entry.Draws[wallet].Pantheon;
            long[] worn = entry.Match.PiecesOf(wallet);
            var items = ArmorTiers.ItemsFor(pantheon);
            return new
            {
                pantheon, champion = entry.Draws[wallet].Champion, stake = entry.Match.StakeOf(wallet), cap = Lamports.MaxEntryStake,
                paid = entry.Match.Paid.Contains(wallet), ticket = Lamports.Ticket,
                pieces = ArmorCatalog.SetOf(pantheon).Select(a => new
                {
                    piece = a.Piece.ToString(), id = a.Id, name = a.Name, lore = a.Lore,
                    value = worn[(int)a.Piece], durability = ArmorCurve.Durability(worn[(int)a.Piece]),
                }),
                slots = Enum.GetValues<ArmorPiece>().Select(piece => new
                {
                    piece = piece.ToString(),
                    chosen = Array.IndexOf(ArmorTiers.Values.ToArray(), worn[(int)piece]),
                    options = items.Where(i => i.Piece == piece).Select(i => new
                        { id = i.Id, tier = i.Tier, name = i.Name, lore = i.Lore, value = i.Value, durability = i.Durability }),
                }),
            };
        }
    }
}
