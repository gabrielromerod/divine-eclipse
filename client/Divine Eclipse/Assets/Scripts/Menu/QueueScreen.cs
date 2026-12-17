using DivineEclipse.Net;
using UnityEngine;

namespace DivineEclipse.Menu
{
    /// <summary>Waiting for a room. The server opens the match when four are ready, or fills it with bots.</summary>
    public sealed class QueueScreen : MenuScreen
    {
        readonly long stake;
        readonly bool withBots, alreadyQueued;

        public QueueScreen(long stake, bool withBots, bool alreadyQueued)
        {
            this.stake = stake; this.withBots = withBots; this.alreadyQueued = alreadyQueued;
        }

        protected override void Build()
        {
            Card.Add(Ui.Title(withBots ? "Preparando con bots" : "Buscando partida"));
            var status = Ui.Body("Un momento…");
            Card.Add(status);
            var cancel = Ui.Action("Cancelar", false);
            cancel.clicked += () => Run(async () =>
            {
                try { await Calls.LeaveQueue(); } catch (ApiException) { }
                Flow.Go(new HomeScreen());
            });
            Card.Add(cancel);
            Run(() => Wait(status));
        }

        async Awaitable Wait(UnityEngine.UIElements.Label status)
        {
            if (!alreadyQueued)
            {
                var queued = await Calls.Queue(stake, withBots);
                if (queued.status == "matched") { Flow.Go(new ChampionScreen(queued.matchId)); return; }
            }
            status.text = "Esperando a otros jugadores. El servidor puede completar la sala con bots.";
            while (Open)
            {
                await Awaitable.WaitForSecondsAsync(1.5f);
                if (!Open) return;
                var me = await Calls.Me();
                if (!string.IsNullOrEmpty(me.openMatchId)) { Flow.Go(new ChampionScreen(me.openMatchId)); return; }
            }
        }
    }
}
