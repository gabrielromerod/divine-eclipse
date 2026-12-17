using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Choose how much to stake as armor, with the server's quote of how strong it will be.</summary>
    public sealed class StakeScreen : MenuScreen
    {
        readonly bool withBots;

        public StakeScreen(bool withBots) { this.withBots = withBots; }

        protected override void Build()
        {
            Card.Add(Ui.Title("Tu armadura"));
            Card.Add(Ui.Body("Lo que apuestas se convierte en armadura. Si te la rompen, el valor pasa a quien la rompió. Más armadura rinde cada vez menos."));
            var slider = new SliderInt("Apuesta (USDC)", 0, 15) { value = 3, showInputField = true };
            slider.style.marginBottom = 10;
            Card.Add(slider);
            var quote = Ui.Quiet("");
            Card.Add(quote);
            Card.Add(Ui.Quiet("Cada partida cuesta además 2 USDC de entrada."));
            slider.RegisterValueChangedCallback(change => Run(() => Quote(change.newValue, quote)));
            Run(() => Quote(slider.value, quote));
            var start = Ui.Action(withBots ? "Empezar con bots" : "Buscar partida");
            start.clicked += () => Flow.Go(new QueueScreen(slider.value * Usdc.PerUsdc, withBots, false));
            var back = Ui.Action("Volver", false);
            back.clicked += () => Flow.Go(new HomeScreen());
            Card.Add(start); Card.Add(back);
        }

        async Awaitable Quote(int usdc, Label quote)
        {
            var reply = await Calls.Quote(usdc * Usdc.PerUsdc);
            if (Open) quote.text = $"Durabilidad por pieza: {reply.durability} · 3 piezas (cabeza, torso, piernas)";
        }
    }
}
