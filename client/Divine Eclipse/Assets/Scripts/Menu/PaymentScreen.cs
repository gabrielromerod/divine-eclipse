using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Pay the ticket and stake, then wait for the other players to pay.</summary>
    public sealed class PaymentScreen : MenuScreen
    {
        readonly string matchId;

        public PaymentScreen(string matchId) { this.matchId = matchId; }

        protected override void Build()
        {
            Card.Add(Ui.Title("Pago de la partida"));
            var detail = Ui.Body("Cargando…");
            Card.Add(detail);
            var status = Ui.Quiet("");
            Card.Add(status);
            var pay = Ui.Action("Pagar");
            pay.SetEnabled(false);
            Card.Add(pay);
            var leave = Ui.Action("Salir de la partida", false);
            leave.clicked += () => Run(async () =>
            {
                await Calls.Leave(matchId);
                Flow.Go(new HomeScreen());
            });
            Card.Add(leave);
            Run(() => Follow(detail, status, pay));
        }

        async Awaitable Follow(Label detail, Label status, Button pay)
        {
            string reference = null;
            while (Open)
            {
                var match = await Calls.Match(matchId);
                if (!Open) return;
                if (match.state != "Funding" && match.state != "Open")
                {
                    if (match.state == "Cancelled") { Message.text = "La partida se canceló y se devolvió el dinero."; return; }
                    Flow.Go(new ReadyScreen(matchId));
                    return;
                }
                int paid = 0;
                foreach (var player in match.players) if (player.paid) paid++;
                status.text = $"Pagaron {paid} de {match.players.Length}.";
                if (reference == null && !Paid(match))
                {
                    var intent = await Calls.PaymentIntent(matchId);
                    reference = intent.reference;
                    detail.text = $"Entrada {Usdc.Show(intent.ticket)} + armadura {Usdc.Show(intent.stake)}\nTotal: {Usdc.Show(intent.amount)}";
                    pay.SetEnabled(true);
                    pay.clicked += () => Run(async () =>
                    {
                        pay.SetEnabled(false);
                        try
                        {
                            var paid = await Calls.PaymentConfirm(matchId, reference);
                            if (paid.payment != "Collected" && paid.payment != "AlreadyCollected")
                                throw new ApiException("BALANCE_SHORT", paid.payment);
                        }
                        catch (System.Exception) { pay.SetEnabled(true); throw; }
                        detail.text = "Pago hecho. Esperando a los demás…";
                    });
                }
                await Awaitable.WaitForSecondsAsync(1f);
            }
        }

        static bool Paid(MatchReply match)
        {
            foreach (var player in match.players) if (player.wallet == Session.Wallet) return player.paid;
            return false;
        }
    }
}
