using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class CatalogTests
    {
        static readonly string[] Pantheons = { "Greek", "Egyptian", "Japanese", "Inca" };

        [Fact]
        public void EveryPantheonHasAFullArmorSet()
        {
            foreach (string pantheon in Pantheons)
                Assert.Equal(new[] { ArmorPiece.Head, ArmorPiece.Torso, ArmorPiece.Legs }, ArmorCatalog.SetOf(pantheon).Select(i => i.Piece));
        }

        [Fact]
        public void ArmorIdsAreUniqueAndEveryItemHasNameAndLore()
        {
            Assert.Equal(12, ArmorCatalog.Items.Count);
            Assert.Equal(12, ArmorCatalog.Items.Select(i => i.Id).Distinct().Count());
            Assert.All(ArmorCatalog.Items, i => { Assert.NotEmpty(i.Name); Assert.True(i.Lore.Length > 20); });
        }

        [Fact]
        public void EveryChampionPantheonHasArmor()
        {
            Assert.All(ChampionDraw.Roster, c => Assert.NotEmpty(ArmorCatalog.SetOf(c.Pantheon)));
        }

        [Fact]
        public void PlatesKeepTheShopPricesWhateverTheTheme()
        {
            Assert.Equal(16, ShopCatalog.Items.Count);
            foreach (PlateItem plate in ShopCatalog.Items)
                Assert.Equal(Shop.Items.Single(s => plate.Id.EndsWith(s.Id)).Price, plate.Price);
        }

        [Fact]
        public void ShopNamesFollowThePantheonAndFallBackToTheGenericOne()
        {
            Assert.Equal("Ojo de Ra", ShopCatalog.NameFor("Egyptian", "plate-xl"));
            Assert.Equal("Placa ligera", ShopCatalog.NameFor("Unknown", "plate-s"));
            Assert.Equal("nothing", ShopCatalog.NameFor("Greek", "nothing"));
        }
    }
}
