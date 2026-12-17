using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>What can be bought and earned: the four plates of a pantheon and the three contracts.</summary>
    public sealed class ShopScreen : MenuScreen
    {
        static readonly string[][] Contracts =
        {
            new[] { "Altar de la Fe", "Mantén el altar: 0,05 USDC cada 15 s, hasta 8 veces.", "0,40 USDC" },
            new[] { "Reliquia Perdida", "Recupérala y llévala a un santuario.", "0,60 USDC" },
            new[] { "Alianza Divina", "Objetivo cooperativo con el reparto pactado.", "0,80 USDC" },
        };

        string pantheon = "Greek";

        protected override void Build()
        {
            Card.style.width = 760; Card.style.backgroundColor = ArmorTheme.Ink;
            Run(Load);
        }

        async Awaitable Load()
        {
            PlateList plates = await Calls.Plates();
            if (!Open) return;
            Draw(plates);
        }

        void Draw(PlateList plates)
        {
            Card.Clear();
            Card.Add(Ui.Words("Tienda y contratos", 28, ArmorTheme.Gold, 4, FontStyle.Bold));
            Card.Add(Ui.Words("Las placas se compran en aldeas y santuarios con lo que ganes en la partida.", 15, ArmorTheme.Muted, 10));

            var tabs = new VisualElement(); tabs.style.flexDirection = FlexDirection.Row; tabs.style.marginBottom = 10;
            foreach (string p in new[] { "Greek", "Egyptian", "Japanese", "Inca" })
            {
                var b = Ui.Action(ArmorTheme.PantheonName(p).Replace("Panteón ", ""), false);
                b.style.flexGrow = 1; b.style.marginRight = 6; b.style.height = 38; b.style.fontSize = 15;
                if (p == pantheon) { b.style.backgroundColor = ArmorTheme.Stripe(p); b.style.color = ArmorTheme.Ink; }
                string chosen = p;
                b.clicked += () => { pantheon = chosen; Draw(plates); };
                tabs.Add(b);
            }
            Card.Add(tabs);

            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.marginBottom = 14;
            foreach (PlateRow plate in plates.rows)
            {
                if (plate.pantheon != pantheon) continue;
                var c = Rows.Tile(Usdc.Show(plate.price), plate.name);
                c.style.borderTopWidth = 3; c.style.borderTopColor = ArmorTheme.Stripe(pantheon);
                row.Add(c);
            }
            Card.Add(row);

            Card.Add(Ui.Words("CONTRATOS", 13, ArmorTheme.Gold, 6, FontStyle.Bold));
            foreach (string[] c in Contracts)
            {
                var line = Rows.Line(new Color(1, 1, 1, .05f));
                line.Add(Rows.Cell(c[0], 16, ArmorTheme.Ivory, 1.2f, true));
                line.Add(Rows.Cell(c[1], 14, ArmorTheme.Muted, 2.2f));
                line.Add(Rows.Cell(c[2], 15, ArmorTheme.Gold, .8f, true));
                Card.Add(line);
            }
            var back = Ui.Action("Volver", false);
            back.clicked += () => Flow.Go(new HomeScreen());
            Card.Add(back); Card.Add(Message);
        }
    }
}
