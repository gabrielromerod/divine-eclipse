using System.Text;
using DivineEclipse.Net;
using UnityEngine;

namespace DivineEclipse.Menu
{
    /// <summary>The player's balance, wins and the ways to start a match.</summary>
    public sealed class HomeScreen : MenuScreen
    {
        protected override void Build()
        {
            Card.Add(Ui.Title("Inicio"));
            var summary = Ui.Body("Cargando…");
            Card.Add(summary);
            var history = Ui.Quiet("");
            Card.Add(history);
            var play = Ui.Action("Jugar con otras personas");
            play.clicked += () => Flow.Go(new StakeScreen(false));
            var bots = Ui.Action("Jugar ahora con bots", false);
            bots.clicked += () => Flow.Go(new StakeScreen(true));
            var profile = Ui.Action("Mi perfil e historial", false);
            profile.clicked += () => Flow.Go(new StatsScreen());
            var rankings = Ui.Action("Rankings", false);
            rankings.clicked += () => Flow.Go(new RankingScreen());
            var funds = Ui.Action("Mis fondos", false);
            funds.clicked += () => Flow.Go(new FundsScreen());
            var shop = Ui.Action("Tienda y contratos", false);
            shop.clicked += () => Flow.Go(new ShopScreen());
            var settings = Ui.Action("Ajustes y cómo se juega", false);
            settings.clicked += () => Flow.Go(new SettingsScreen());
            var faucet = Ui.Action("Pedir 20 USDC de prueba", false);
            faucet.clicked += () => Run(async () => { await Calls.Faucet(); await Refresh(summary, history); });
            var leave = Ui.Action("Salir", false);
            leave.clicked += () => { Session.Logout(); Flow.Go(new ServerScreen()); };
            var menu = Rows.Scroll(360);
            Card.Add(menu);
            foreach (var b in new[] { play, bots, profile, rankings, funds, shop, settings }) menu.Add(b);
            if (Session.RealWallet) WalletPanel.AddTo(menu, work => Run(work));
            else menu.Add(faucet);
            menu.Add(leave);
            Run(() => Refresh(summary, history));
        }

        async Awaitable Refresh(UnityEngine.UIElements.Label summary, UnityEngine.UIElements.Label history)
        {
            var me = await Calls.Me();
            if (!Open) return;
            if (Session.PendingResult != null)
            {
                string done = Session.PendingResult; Session.PendingResult = null;
                if (string.IsNullOrEmpty(me.openMatchId)) { Flow.Go(new ResultScreen(done)); return; }
            }
            if (!string.IsNullOrEmpty(me.openMatchId)) { Flow.Go(new ChampionScreen(me.openMatchId)); return; }
            if (me.queued) { Flow.Go(new QueueScreen(0, false, true)); return; }
            string who = string.IsNullOrEmpty(me.name) ? me.wallet : $"{me.name} ({me.country})";
            summary.text = $"{who}\nBilletera: {me.wallet}\nSaldo: {Usdc.Show(me.balance)}\nVictorias: {me.wins}";
            var lines = new StringBuilder();
            foreach (var row in me.history ?? new HistoryRow[0])
                lines.AppendLine($"Partida {row.id}: puesto {row.place}, cobraste {Usdc.Show(row.payout)}");
            history.text = lines.Length > 0 ? lines.ToString() : "Aún no has terminado partidas.";
        }
    }
}
