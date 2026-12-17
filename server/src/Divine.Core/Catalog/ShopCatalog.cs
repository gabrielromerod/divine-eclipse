using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>
    /// The four match-shop plates (<see cref="Shop"/>) dressed for each pantheon. Prices come from the
    /// shop, so a themed name never changes what a plate costs.
    /// </summary>
    public static class ShopCatalog
    {
        static readonly Dictionary<string, string[]> Names = new()
        {
            ["Greek"] = new[] { "Escudo de bronce", "Escudo de hoplita", "Égida de guerra", "Égida del Olimpo" },
            ["Egyptian"] = new[] { "Amuleto de lino", "Escarabajo de oro", "Ankh protector", "Ojo de Ra" },
            ["Japanese"] = new[] { "Placa de cuero laqueado", "Placa de samurái", "Placa del shōgun", "Placa de Amaterasu" },
            ["Inca"] = new[] { "Manto de llama", "Escudo de Qhapaq", "Peto de oro del Cusco", "Aegis de Inti" },
        };

        static readonly string[] Tiers = { "common", "rare", "epic", "divine" };

        public static readonly IReadOnlyList<PlateItem> Items = Names
            .SelectMany(p => Shop.Items.Select((s, i) => new PlateItem(p.Key.ToLowerInvariant() + "-" + s.Id, p.Key, Tiers[i], p.Value[i], s.Price)))
            .ToList();

        /// <summary>The name of a shop item for a pantheon; the generic name if the pantheon is unknown.</summary>
        public static string NameFor(string pantheon, string shopItemId)
        {
            int index = Shop.Items.ToList().FindIndex(s => s.Id == shopItemId);
            if (index < 0) return shopItemId;
            return Names.TryGetValue(pantheon, out var names) ? names[index] : Shop.Items[index].Name;
        }
    }
}
