using System.Linq;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Who wins the most: the four pantheons, the best players and the best countries.</summary>
    public sealed class RankingScreen : MenuScreen
    {
        protected override void Build()
        {
            Card.style.width = 700; Card.style.backgroundColor = ArmorTheme.Ink;
            Card.Add(Ui.Words("Rankings", 28, ArmorTheme.Gold, 6, FontStyle.Bold));
            Card.Add(Ui.Words("Cargando…", 15, ArmorTheme.Muted, 0));
            Run(Load);
        }

        async Awaitable Load()
        {
            PantheonRow[] pantheons = await Calls.Rankings();
            LeaderRow[] leaders = await Calls.Leaders();
            CountryTop[] countries = await Calls.CountryTops();
            CountryRow[] names = await Calls.Countries();
            string myName = (await Calls.Me()).name;
            if (!Open) return;
            Card.Clear();
            Card.Add(Ui.Words("Rankings", 28, ArmorTheme.Gold, 10, FontStyle.Bold));

            var list = Rows.Scroll(470);
            Card.Add(list);
            list.Add(Head("PANTEONES"));
            int most = Mathf.Max(1, pantheons.Length == 0 ? 1 : pantheons.Max(p => p.wins));
            foreach (PantheonRow p in pantheons.OrderByDescending(p => p.wins))
            {
                var line = Rows.Line(new Color(1, 1, 1, .05f));
                line.Add(Rows.Cell(ArmorTheme.PantheonName(p.pantheon), 16, ArmorTheme.Stripe(p.pantheon), 1.4f, true));
                line.Add(Bar(p.wins / (float)most, ArmorTheme.Stripe(p.pantheon)));
                line.Add(Rows.Cell(p.wins.ToString(), 16, ArmorTheme.Ivory, .4f, true));
                list.Add(line);
            }

            list.Add(Head("MEJORES JUGADORES"));
            if (leaders.Length == 0) list.Add(Ui.Words("Aún no hay partidas terminadas.", 15, ArmorTheme.Muted, 8));
            foreach (LeaderRow l in leaders)
            {
                bool me = !string.IsNullOrEmpty(l.name) && l.name == myName;
                var line = Rows.Line(me ? new Color(1f, .84f, .52f, .18f) : new Color(1, 1, 1, .05f));
                line.Add(Rows.Cell("#" + l.rank, 16, ArmorTheme.Gold, .4f, true));
                line.Add(Rows.Cell($"{l.name} · {l.country}", 16, ArmorTheme.Ivory, 1.6f, me));
                line.Add(Rows.Cell($"{l.wins} vict.", 15, ArmorTheme.Muted, .8f));
                line.Add(Rows.Cell(Usdc.Show(l.totalWon), 15, ArmorTheme.Ivory, 1f));
                list.Add(line);
            }

            list.Add(Head("PAÍSES"));
            foreach (CountryTop c in countries.Take(5))
            {
                var line = Rows.Line(new Color(1, 1, 1, .05f));
                line.Add(Rows.Cell("#" + c.rank, 16, ArmorTheme.Gold, .4f, true));
                line.Add(Rows.Cell(CountryName(names, c.country), 16, ArmorTheme.Ivory, 1.6f));
                line.Add(Rows.Cell($"{c.wins} vict. · {c.players} jug.", 15, ArmorTheme.Muted, 1.4f));
                list.Add(line);
            }

            var back = Ui.Action("Volver", false);
            back.clicked += () => Flow.Go(new HomeScreen());
            Card.Add(back); Card.Add(Message);
        }

        static Label Head(string text)
        {
            var l = Ui.Words(text, 13, ArmorTheme.Gold, 6, FontStyle.Bold);
            l.style.marginTop = 10;
            return l;
        }

        static string CountryName(CountryRow[] names, string code) => names.FirstOrDefault(n => n.code == code)?.name ?? code;

        static VisualElement Bar(float share, Color color)
        {
            var track = new VisualElement();
            track.style.flexGrow = 2; track.style.flexBasis = 0; track.style.height = 8; track.style.marginRight = 10;
            track.style.backgroundColor = new Color(0, 0, 0, .35f);
            var fill = new VisualElement();
            fill.style.height = 8; fill.style.width = Length.Percent(Mathf.Clamp01(share) * 100f); fill.style.backgroundColor = color;
            track.Add(fill);
            return track;
        }
    }
}
