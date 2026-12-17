using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>The end of a match: your place and prize, then everyone's place, champion and payout.</summary>
    public sealed class ResultScreen : MenuScreen
    {
        readonly string matchId;

        public ResultScreen(string matchId) { this.matchId = matchId; }

        protected override void Build()
        {
            Card.style.width = 640; Card.style.backgroundColor = ArmorTheme.Ink;
            Card.Add(Ui.Words("Resultado de la partida", 28, ArmorTheme.Gold, 8, FontStyle.Bold));
            Card.Add(Ui.Words("Calculando el reparto…", 15, ArmorTheme.Muted, 0));
            Run(Load);
        }

        async Awaitable Load()
        {
            ResultReply result = await Calls.Result(matchId);
            if (!Open) return;
            if (result.state == "Cancelled") { Flow.Go(new CancelledScreen(result)); return; }
            Card.Clear();
            bool cancelled = result.state == "Cancelled";
            ResultRow mine = System.Array.Find(result.rows, r => r.wallet == Session.Wallet);
            Card.Add(Ui.Words(cancelled ? "Partida cancelada" : "Resultado de la partida", 28, ArmorTheme.Gold, 6, FontStyle.Bold));
            Card.Add(Ui.Words(Headline(result, mine, cancelled), 17, ArmorTheme.Ivory, 14));
            foreach (ResultRow r in result.rows) Card.Add(Row(r, r.wallet == Session.Wallet));
            Card.Add(Ui.Words(cancelled ? "Tu dinero vuelve a tu billetera. El estado del envío está en tu historial." : "El pago a tu billetera se envía desde el servidor y puede tardar unos segundos.", 14, ArmorTheme.Muted, 10));
            var stats = Ui.Action("Ver mis estadísticas");
            stats.style.backgroundColor = ArmorTheme.Gold; stats.style.color = ArmorTheme.Ink;
            stats.clicked += () => Flow.Go(new StatsScreen());
            var home = Ui.Action("Volver al inicio", false);
            home.clicked += () => Flow.Go(new HomeScreen());
            Card.Add(stats); Card.Add(home); Card.Add(Message);
        }

        static string Headline(ResultReply result, ResultRow mine, bool cancelled)
        {
            if (cancelled) return "Nadie pierde nada: se devuelven las entradas.";
            if (mine == null) return "Terminó la partida.";
            string prize = mine.payout > 0 ? $"Ganaste {Usdc.Show(mine.payout)}" : "Esta vez no hubo premio";
            return $"Quedaste en el puesto {mine.place}. {prize}.";
        }

        static VisualElement Row(ResultRow r, bool me)
        {
            var line = Rows.Line(me ? new Color(1f, .84f, .52f, .18f) : new Color(1, 1, 1, .05f));
            line.Add(Rows.Cell(Rows.Place(r.place), 18, ArmorTheme.Gold, .5f, true));
            line.Add(Rows.Cell(me ? "Tú" : Short(r.wallet), 16, ArmorTheme.Ivory, 1.4f, me));
            line.Add(Rows.Cell(r.champion, 15, ArmorTheme.Stripe(r.pantheon), 1.2f));
            line.Add(Rows.Cell(r.payout > 0 ? "+" + Usdc.Show(r.payout) : "—", 16, ArmorTheme.Ivory, 1f, r.payout > 0));
            return line;
        }

        static string Short(string wallet) => wallet.Length > 10 ? wallet.Substring(0, 4) + ".." + wallet.Substring(wallet.Length - 4) : wallet;
    }
}
