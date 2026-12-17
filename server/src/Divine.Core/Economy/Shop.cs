using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>One thing a player can buy at a shop: a piece of armor paid from earnings.</summary>
    public sealed class ShopItem
    {
        public string Id { get; }
        public string Name { get; }
        public long Price { get; }

        public ShopItem(string id, string name, long price) { Id = id; Name = name; Price = price; }
    }

    /// <summary>The shop catalog. Every item adds its price in armor, spread over head, torso and legs.</summary>
    public static class Shop
    {
        public static readonly IReadOnlyList<ShopItem> Items = new[]
        {
            new ShopItem("plate-s", "Placa ligera", 250_000),
            new ShopItem("plate-m", "Placa reforzada", 500_000),
            new ShopItem("plate-l", "Placa pesada", 1_000_000),
            new ShopItem("plate-xl", "Placa divina", 2_000_000),
        };
    }
}
