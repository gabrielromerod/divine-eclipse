using System.Linq;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>
    /// After picking the hero: choose the item on each of the three slots. The three prices add up to the stake,
    /// the ticket is added on top, and nothing is charged until the next screen.
    /// </summary>
    public sealed class LoadoutScreen : MenuScreen
    {
        readonly string matchId;
        SlotColumn[] columns;
        Label total;
        ArmorReply armor;

        public LoadoutScreen(string matchId) { this.matchId = matchId; }

        protected override void Build()
        {
            Card.style.width = 1020; Card.style.paddingTop = Card.style.paddingBottom = 18; Card.style.backgroundColor = ArmorTheme.Ink;
            Card.Add(Ui.Words("Cargando tu equipo…", 16, ArmorTheme.Muted, 0));
            Run(Load);
        }

        async Awaitable Load()
        {
            armor = await Calls.Armor(matchId);
            if (!Open) return;
            Card.Clear();
            Card.Add(Ui.Words("Elige tu equipo", 28, ArmorTheme.Gold, 2, FontStyle.Bold));
            Card.Add(Ui.Words($"{armor.champion} · {ArmorTheme.PantheonName(armor.pantheon)}", 17, ArmorTheme.Stripe(armor.pantheon), 12, FontStyle.Bold));

            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.marginBottom = 8;
            columns = armor.slots.Select(s => new SlotColumn(s, Refresh, armor.paid)).ToArray();
            foreach (SlotColumn c in columns) row.Add(c.View);
            Card.Add(row);

            total = Ui.Words("", 17, ArmorTheme.Ivory, 10, FontStyle.Bold);
            Card.Add(total);
            var preview = Ui.Action("Ver qué pasa si se rompen", false);
            bool showing = false;
            preview.clicked += () => { showing = !showing; foreach (SlotColumn c in columns) c.ShowBroken(showing); preview.text = showing ? "Ocultar roturas" : "Ver qué pasa si se rompen"; };
            var go = Ui.Action(armor.paid ? "Seguir" : "Confirmar y pagar");
            go.style.backgroundColor = ArmorTheme.Gold; go.style.color = ArmorTheme.Ink;
            go.clicked += () => Run(async () =>
            {
                if (!armor.paid) await Calls.SetLoadout(matchId, columns.Select(c => c.Value).ToArray());
                Flow.Go(new PaymentScreen(matchId));
            });
            Card.Add(preview); Card.Add(go); Card.Add(Message);
            Refresh();
        }

        void Refresh()
        {
            long stake = columns.Sum(c => c.Value);
            total.text = $"Equipo {Usdc.Show(stake)} + entrada {Usdc.Show(armor.ticket)} = {Usdc.Show(stake + armor.ticket)}";
        }
    }
}
