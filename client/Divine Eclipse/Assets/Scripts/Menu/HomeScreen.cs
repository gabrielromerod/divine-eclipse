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
            profile.clicked += () => Flow.Go(new ProfileScreen());
            var faucet = Ui.Action("Pedir 20 USDC de prueba", false);
            faucet.clicked += () => Run(async () => { await Calls.Faucet(); await Refresh(summary, history); });
            var leave = Ui.Action("Salir", false);
            leave.clicked += () => { Session.Logout(); Flow.Go(new ServerScreen()); };
            Card.Add(play); Card.Add(bots); Card.Add(profile);
            if (Session.RealWallet) WalletPanel.AddTo(Card, work => Run(work));
            else Card.Add(faucet);
            Card.Add(leave);
            Run(() => Refresh(summary, history));
        }

        async Awaitable Refresh(UnityEngine.UIElements.Label summary, UnityEngine.UIElements.Label history)
        {
            var me = await Calls.Me();
            if (!Open) return;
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
