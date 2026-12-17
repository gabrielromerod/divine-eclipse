using System.Text;
using DivineEclipse.Net;
using UnityEngine;

namespace DivineEclipse.Menu
{
    /// <summary>Everyone paid. Shows the roster and champions while the match prepares.</summary>
    public sealed class ReadyScreen : MenuScreen
    {
        readonly string matchId;

        public ReadyScreen(string matchId) { this.matchId = matchId; }

        protected override void Build()
        {
            Card.Add(Ui.Title("Partida lista"));
            var roster = Ui.Body("");
            Card.Add(roster);
            var state = Ui.Quiet("");
            Card.Add(state);
            var enter = Ui.Action("Entrar a la arena");
            enter.clicked += () => Run(async () =>
            {
                var match = await Calls.Match(matchId);
                DivineEclipse.Match.MatchHandoff.Enter(matchId, match.players);
            });
            Card.Add(enter);
            Run(() => Follow(roster, state));
        }

        async Awaitable Follow(UnityEngine.UIElements.Label roster, UnityEngine.UIElements.Label state)
        {
            while (Open)
            {
                var match = await Calls.Match(matchId);
                if (!Open) return;
                var lines = new StringBuilder();
                foreach (var p in match.players)
                    lines.AppendLine($"{(p.wallet == Session.Wallet ? "Tú" : p.wallet)} · {p.champion} ({p.pantheon})");
                roster.text = lines.ToString();
                state.text = $"Fase: {match.state}";
                await Awaitable.WaitForSecondsAsync(1f);
            }
        }
    }
}
