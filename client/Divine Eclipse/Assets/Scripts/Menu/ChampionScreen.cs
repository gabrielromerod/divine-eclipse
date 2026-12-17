using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>
    /// Pick one of the four champions before paying. A champion another player already locked is
    /// unavailable. Anyone who skips keeps the champion the server assigned.
    /// </summary>
    public sealed class ChampionScreen : MenuScreen
    {
        readonly string matchId;
        VisualElement list;

        public ChampionScreen(string matchId) { this.matchId = matchId; }

        protected override void Build()
        {
            Card.Add(Ui.Title("Elige tu campeón"));
            Card.Add(Ui.Quiet("Cada panteón tiene un campeón y no se repiten. Quien no elija recibe el que sobre."));
            list = new VisualElement();
            Card.Add(list);
            var keep = Ui.Action("Seguir con el campeón asignado", false);
            keep.clicked += () => Flow.Go(new PaymentScreen(matchId));
            Card.Add(keep);
            Run(Follow);
        }

        async Awaitable Follow()
        {
            while (Open)
            {
                var view = await Calls.Champions(matchId);
                if (!Open) return;
                if (!view.open || view.mine.locked) { Flow.Go(new PaymentScreen(matchId)); return; }
                Draw(view);
                await Awaitable.WaitForSecondsAsync(1f);
            }
        }

        void Draw(ChampionsReply view)
        {
            list.Clear();
            foreach (var c in view.champions)
            {
                bool taken = !string.IsNullOrEmpty(c.takenBy);
                string note = taken ? $"  —  elegido por {c.takenBy}" : c.mine ? "  —  asignado a ti" : "";
                var button = Ui.Action($"{c.champion}  ({c.pantheon}){note}", c.mine);
                button.SetEnabled(!taken);
                string champion = c.champion;
                button.clicked += () => Run(async () =>
                {
                    await Calls.Pick(matchId, champion);
                    Flow.Go(new PaymentScreen(matchId));
                });
                list.Add(button);
            }
        }
    }
}
