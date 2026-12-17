namespace Divine.Core
{
    /// <summary>One armor piece of a pantheon's set: what the player sees on the armor screen.</summary>
    public sealed class ArmorItem
    {
        public string Id { get; }
        public string Pantheon { get; }
        public ArmorPiece Piece { get; }
        public string Name { get; }
        public string Lore { get; }

        public ArmorItem(string id, string pantheon, ArmorPiece piece, string name, string lore)
        { Id = id; Pantheon = pantheon; Piece = piece; Name = name; Lore = lore; }
    }

    /// <summary>One plate a player can buy in the match shop, named by the buyer's pantheon.</summary>
    public sealed class PlateItem
    {
        public string Id { get; }
        public string Pantheon { get; }
        public string Tier { get; }
        public string Name { get; }
        public long Price { get; }

        public PlateItem(string id, string pantheon, string tier, string name, long price)
        { Id = id; Pantheon = pantheon; Tier = tier; Name = name; Price = price; }
    }
}
