using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>A match that did not start or was cancelled by the server: what happens to your money.</summary>
    public sealed class CancelledScreen : MenuScreen
    {
        readonly ResultReply result;

        public CancelledScreen(ResultReply result) { this.result = result; }

        protected override void Build()
        {
            Card.style.width = 600; Card.style.backgroundColor = ArmorTheme.Ink;
            ResultRow mine = System.Array.Find(result.rows, r => r.wallet == Session.Wallet);
            Card.Add(Ui.Words("Partida cancelada", 28, ArmorTheme.Gold, 8, FontStyle.Bold));
            Card.Add(Ui.Words("La partida no pudo terminar con normalidad, y nadie pierde dinero por eso.", 17, ArmorTheme.Ivory, 12));
            Card.Add(Ui.Words(mine != null && mine.payout > 0
                ? $"Se te devuelven {Usdc.Show(mine.payout)} a tu billetera."
                : "Si ya pagaste tu entrada, el servidor la devuelve a tu billetera.", 17, ArmorTheme.Gold, 12, FontStyle.Bold));
            Card.Add(Ui.Words("El envío puede tardar unos segundos. Puedes revisar tu saldo en Mis fondos.", 14, ArmorTheme.Muted, 14));
            var funds = Ui.Action("Ver mis fondos");
            funds.style.backgroundColor = ArmorTheme.Gold; funds.style.color = ArmorTheme.Ink;
            funds.clicked += () => Flow.Go(new FundsScreen());
            var home = Ui.Action("Volver al inicio", false);
            home.clicked += () => Flow.Go(new HomeScreen());
            Card.Add(funds); Card.Add(home); Card.Add(Message);
        }
    }
}
