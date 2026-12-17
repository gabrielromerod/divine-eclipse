using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>
    /// The four armor sets, one per pantheon, three pieces each. The stake a player puts in is spread
    /// over these pieces; each piece breaks on its own. Names and lore are display only: they never
    /// change durability or money, which come from <see cref="ArmorCurve"/> and the stake.
    /// </summary>
    public static class ArmorCatalog
    {
        public static readonly IReadOnlyList<ArmorItem> Items = new[]
        {
            new ArmorItem("greek-head", "Greek", ArmorPiece.Head, "Yelmo del Eclipse Olímpico", "Forjado a la sombra del Olimpo cuando el sol se apagó sobre los dioses."),
            new ArmorItem("greek-torso", "Greek", ArmorPiece.Torso, "Égida Eclipsada", "El escudo de Atenea, oscurecido por la luna; devuelve el miedo a quien lo golpea."),
            new ArmorItem("greek-legs", "Greek", ArmorPiece.Legs, "Grebas de Hermes Nocturno", "Ligeras como el viento. Corren más rápido cuando la luz se va."),
            new ArmorItem("egyptian-head", "Egyptian", ArmorPiece.Head, "Corona del Sol Velado", "El tocado de Ra mientras cruza el inframundo. Guarda un último rayo."),
            new ArmorItem("egyptian-torso", "Egyptian", ArmorPiece.Torso, "Pectoral de Maat", "Pesa el corazón de quien lo viste; solo resiste a los que juegan con justicia."),
            new ArmorItem("egyptian-legs", "Egyptian", ArmorPiece.Legs, "Faldellín de Oro Eclipsado", "Oro del Nilo que brilla negro bajo el eclipse."),
            new ArmorItem("japanese-head", "Japanese", ArmorPiece.Head, "Kabuto de la Luna Negra", "Casco con cuernos de Tsukuyomi. Ve en la oscuridad más profunda."),
            new ArmorItem("japanese-torso", "Japanese", ArmorPiece.Torso, "Dō de Amaterasu", "Coraza laqueada que guarda el calor del sol detrás de la cueva."),
            new ArmorItem("japanese-legs", "Japanese", ArmorPiece.Legs, "Suneate del Trueno", "Espinilleras de Raijin; chispean con cada paso en la tormenta."),
            new ArmorItem("inca-head", "Inca", ArmorPiece.Head, "Tocado del Inti Oculto", "Plumas y oro del sol escondido tras la luna. Corona de los elegidos."),
            new ArmorItem("inca-torso", "Inca", ArmorPiece.Torso, "Unku de Oro Sagrado", "Túnica tejida con hilos de oro; la Pachamama sostiene a quien la lleva."),
            new ArmorItem("inca-legs", "Inca", ArmorPiece.Legs, "Ojotas del Qhapaq Ñan", "Sandalias del Camino Inca. Nadie cansa los pies de quien las porta."),
        };

        /// <summary>The three pieces of a pantheon in the order head, torso, legs.</summary>
        public static IReadOnlyList<ArmorItem> SetOf(string pantheon) =>
            Items.Where(i => i.Pantheon == pantheon).OrderBy(i => i.Piece).ToList();

        public static ArmorItem Of(string pantheon, ArmorPiece piece) =>
            Items.First(i => i.Pantheon == pantheon && i.Piece == piece);
    }
}
