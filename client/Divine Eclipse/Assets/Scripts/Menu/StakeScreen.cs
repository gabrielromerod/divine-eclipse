using UnityEngine;

namespace DivineEclipse.Menu
{
    /// <summary>Start looking for a match. The equipment, and so the stake, is chosen later, after the hero.</summary>
    public sealed class StakeScreen : MenuScreen
    {
        readonly bool withBots;

        public StakeScreen(bool withBots) { this.withBots = withBots; }

        protected override void Build()
        {
            Card.Add(Ui.Title(withBots ? "Partida con bots" : "Buscar partida"));
            Card.Add(Ui.Body("Primero eliges a tu héroe. Después armas tu equipo: cada pieza puede ser sencilla o más valiosa, y lo que pones en ellas es lo que arriesgas."));
            Card.Add(Ui.Quiet("Cada partida cuesta además 2 USDC de entrada."));
            var start = Ui.Action(withBots ? "Empezar con bots" : "Buscar partida");
            start.clicked += () => Flow.Go(new QueueScreen(0, withBots, false));
            var back = Ui.Action("Volver", false);
            back.clicked += () => Flow.Go(new HomeScreen());
            Card.Add(start); Card.Add(back);
        }
    }
}
