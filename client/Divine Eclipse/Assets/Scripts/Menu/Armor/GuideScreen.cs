using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>A short tutorial: what a match is, how the money moves and what to do on the map.</summary>
    public sealed class GuideScreen : MenuScreen
    {
        static readonly string[][] Pages =
        {
            new[] { "La partida", "Cuatro jugadores entran a una arena. Cada uno elige un campeón de un panteón: griego, japonés, inca o egipcio. El último en pie gana el premio más grande." },
            new[] { "Tu dinero", "Pagas una entrada de 2 USDC de prueba más una apuesta de armadura opcional. Dentro de la partida el dinero es del servidor; al final se reparte y se envía a tu billetera." },
            new[] { "La armadura", "Tu apuesta se reparte en tres piezas: cabeza, torso y piernas. Cuanto más apuestas, más resiste cada pieza. Si una se rompe, su valor pasa a quien la rompió." },
            new[] { "Contratos", "Altar de la Fe: mantén el altar y cobra cada 15 segundos. Reliquia Perdida: llévala a un santuario (0,60 USDC). Alianza Divina: cumple un objetivo con el reparto pactado (0,80 USDC)." },
            new[] { "El eclipse", "En el minuto 12 aparece la reliquia final: quien la capture solo en el centro durante 20 segundos domina el cierre. Los mobs nunca dan USDC." },
        };

        int page;

        protected override void Build()
        {
            Card.style.width = 640; Card.style.backgroundColor = ArmorTheme.Ink;
            Show();
        }

        void Show()
        {
            Card.Clear();
            Card.Add(Ui.Words("Cómo se juega", 28, ArmorTheme.Gold, 4, FontStyle.Bold));
            Card.Add(Ui.Words($"{page + 1} de {Pages.Length}", 13, ArmorTheme.Edge, 14));
            Card.Add(Ui.Words(Pages[page][0], 22, ArmorTheme.Ivory, 8, FontStyle.Bold));
            Card.Add(Ui.Words(Pages[page][1], 17, ArmorTheme.Muted, 18));
            var next = Ui.Action(page == Pages.Length - 1 ? "Entendido" : "Siguiente");
            next.style.backgroundColor = ArmorTheme.Gold; next.style.color = ArmorTheme.Ink;
            next.clicked += () => { if (page == Pages.Length - 1) Flow.Go(new HomeScreen()); else { page++; Show(); } };
            Card.Add(next);
            if (page > 0) { var prev = Ui.Action("Anterior", false); prev.clicked += () => { page--; Show(); }; Card.Add(prev); }
            Card.Add(Message);
        }
    }
}
