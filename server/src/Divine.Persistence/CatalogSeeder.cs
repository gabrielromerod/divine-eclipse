using System.Linq;
using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>Copies the champion, armor and plate catalogs from the code into their tables, so reports and support see the same list.</summary>
    public static class CatalogSeeder
    {
        public static void Seed(SqliteDatabase db) => db.InTransaction(() =>
        {
            foreach (Draw champion in ChampionDraw.Roster)
                db.Execute("INSERT INTO catalog_champions (name, pantheon, starter) VALUES ($n, $p, $s) ON CONFLICT (name) DO UPDATE SET pantheon = $p, starter = $s",
                    ("$n", champion.Champion), ("$p", champion.Pantheon), ("$s", ChampionDraw.Starters.Any(s => s.Champion == champion.Champion) ? 1 : 0));
            foreach (ArmorItem item in ArmorCatalog.Items)
                db.Execute("INSERT INTO catalog_armor (id, pantheon, piece, name, lore) VALUES ($i, $p, $c, $n, $l) ON CONFLICT (id) DO UPDATE SET name = $n, lore = $l",
                    ("$i", item.Id), ("$p", item.Pantheon), ("$c", (int)item.Piece), ("$n", item.Name), ("$l", item.Lore));
            foreach (PlateItem plate in ShopCatalog.Items)
                db.Execute("INSERT INTO catalog_plates (id, pantheon, tier, name, price) VALUES ($i, $p, $t, $n, $c) ON CONFLICT (id) DO UPDATE SET name = $n, price = $c",
                    ("$i", plate.Id), ("$p", plate.Pantheon), ("$t", plate.Tier), ("$n", plate.Name), ("$c", plate.Price));
            return 0;
        });
    }
}
