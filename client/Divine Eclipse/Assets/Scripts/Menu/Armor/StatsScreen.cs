using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Your record from the server's history: totals and the ten latest matches.</summary>
    public sealed class StatsScreen : MenuScreen
    {
        protected override void Build()
        {
            Card.style.width = 700; Card.style.backgroundColor = ArmorTheme.Ink;
            Card.Add(Ui.Words("Mi perfil", 28, ArmorTheme.Gold, 6, FontStyle.Bold));
            Card.Add(Ui.Words("Cargando…", 15, ArmorTheme.Muted, 0));
            Run(Load);
        }

        async Awaitable Load()
        {
            StatsReply stats = await Calls.Stats();
            MeReply me = await Calls.Me();
            if (!Open) return;
            Card.Clear();
            string who = string.IsNullOrEmpty(me.name) ? me.wallet : $"{me.name} · {me.country}";
            Card.Add(Ui.Words("Mi perfil", 28, ArmorTheme.Gold, 4, FontStyle.Bold));
            Card.Add(Ui.Words(who, 16, ArmorTheme.Muted, 12));

            var tiles = new VisualElement(); tiles.style.flexDirection = FlexDirection.Row; tiles.style.marginBottom = 14;
            tiles.Add(Rows.Tile(stats.matches.ToString(), "Partidas")); tiles.Add(Rows.Tile(stats.wins.ToString(), "Victorias"));
            tiles.Add(Rows.Tile(stats.podiums.ToString(), "Podios")); tiles.Add(Rows.Tile(stats.matches == 0 ? "—" : Rows.Place(stats.bestPlace), "Mejor puesto"));
            Card.Add(tiles);
            Card.Add(Ui.Words($"Ganado en total: {Usdc.Show(stats.totalWon)}   ·   Apostado en armadura: {Usdc.Show(stats.totalStaked)}", 15, ArmorTheme.Ivory, 14));

            Card.Add(Ui.Words("ÚLTIMAS PARTIDAS", 13, ArmorTheme.Gold, 6, FontStyle.Bold));
            if (stats.recent.Length == 0) Card.Add(Ui.Words("Aún no has terminado partidas.", 15, ArmorTheme.Muted, 8));
            foreach (StatMatch m in stats.recent)
            {
                var line = Rows.Line(new Color(1, 1, 1, .05f));
                line.Add(Rows.Cell(Rows.Place(m.mine.place), 17, ArmorTheme.Gold, .5f, true));
                line.Add(Rows.Cell(m.mine.champion, 15, ArmorTheme.Ivory, 1.3f));
                line.Add(Rows.Cell(m.mine.payout > 0 ? "+" + Usdc.Show(m.mine.payout) : "—", 15, ArmorTheme.Ivory, 1f, m.mine.payout > 0));
                Card.Add(line);
            }
            var edit = Ui.Action("Cambiar apodo y país", false);
            edit.clicked += () => Flow.Go(new ProfileScreen());
            var back = Ui.Action("Volver", false);
            back.clicked += () => Flow.Go(new HomeScreen());
            Card.Add(edit); Card.Add(back); Card.Add(Message);
        }
    }
}
