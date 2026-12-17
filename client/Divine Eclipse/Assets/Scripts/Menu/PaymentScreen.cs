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
                            var paid = await Settle(intent, reference, detail);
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

        /// <summary>A real wallet sends the USDC to Devnet first; the simulated one just confirms the reference.</summary>
        async Awaitable<PayReply> Settle(IntentReply intent, string reference, Label detail)
        {
            if (intent.chain == null || string.IsNullOrEmpty(intent.chain.treasury) || !Session.RealWallet)
                return await Calls.PaymentConfirm(matchId, reference);

            detail.text = "Enviando el pago a Devnet y esperando la confirmación…";
            string signature = await Chain.TicketPayment.Send(intent.chain.treasury, intent.chain.mint, intent.amount);
            for (int attempt = 0; ; attempt++)
            {
                try { return await Calls.ConfirmWith(matchId, signature); }
                catch (ApiException error) when (error.Code == "PAYMENT_NOT_FOUND" && attempt < 8)
                { await Awaitable.WaitForSecondsAsync(2f); }
            }
        }

        static bool Paid(MatchReply match)
        {
            foreach (var player in match.players) if (player.wallet == Session.Wallet) return player.paid;
            return false;
        }
    }
}
