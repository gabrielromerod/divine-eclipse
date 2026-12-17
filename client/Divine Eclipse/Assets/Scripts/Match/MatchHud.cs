using System;
using System.Collections.Generic;
using DivineEclipse.Menu;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Match
{
    /// <summary>The money side of the match HUD: earnings, armor, buying armor and the final result.</summary>
    public sealed class MatchHud
    {
        readonly VisualElement root;
        readonly Label money, toast, goal, shopNote;
        readonly System.Collections.Generic.List<KeyValuePair<Button, long>> items = new System.Collections.Generic.List<KeyValuePair<Button, long>>();
        long earned;
        bool here;
        VisualElement ending;

        public MatchHud(VisualElement hudRoot, Action<long> buy, ShopRow[] shop)
        {
            root = new VisualElement { pickingMode = PickingMode.Position };
            var s = root.style;
            // Right edge below the minimap and above the ability buttons, so it covers neither.
            s.position = Position.Absolute; s.right = 8; s.top = Length.Percent(50); s.width = 200;
            s.backgroundColor = new Color(.08f, .07f, .06f, .72f); s.paddingTop = s.paddingBottom = 6;
            s.paddingLeft = s.paddingRight = 8;
            s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = 10;
            money = Ui.Body("");
            money.style.fontSize = 14;
            root.Add(money);
            var title = Ui.Words("Tienda de armadura", 13, Ui.Gold);
            title.style.marginTop = 4;
            root.Add(title);
            shopNote = Ui.Quiet("");
            shopNote.style.fontSize = 11;
            root.Add(shopNote);
            foreach (var item in shop ?? new ShopRow[0])
            {
                var button = Ui.Action($"{item.name}  +{Usdc.Show(item.price)}", false);
                button.style.height = 26; button.style.fontSize = 12;
                long price = item.price;
                button.clicked += () => buy(price);
                items.Add(new KeyValuePair<Button, long>(button, price));
                root.Add(button);
            }
            AtShop(false);
            // Hints and results sit bottom-center, between the stick and the ability buttons.
            var notes = new VisualElement { pickingMode = PickingMode.Ignore };
            var n = notes.style;
            n.position = Position.Absolute; n.bottom = 10; n.left = Length.Percent(50); n.width = 380;
            n.translate = new Translate(Length.Percent(-50), 0); n.alignItems = Align.Center;
            goal = Ui.Words("", 13, Ui.Gold);
            goal.style.unityTextAlign = TextAnchor.MiddleCenter;
            toast = Ui.Quiet("");
            toast.style.unityTextAlign = TextAnchor.MiddleCenter;
            toast.style.fontSize = 13;
            notes.Add(goal);
            notes.Add(toast);
            hudRoot.Add(root);
            hudRoot.Add(notes);
        }

        public void Money(long earnings, long armor, long[] pieces)
        {
            earned = earnings;
            money.text = $"Ganado: {Usdc.Show(earnings)}\nArmadura: {Usdc.Show(armor)}";
            Refresh();
        }

        /// <summary>Items can only be bought next to a village or sanctuary.</summary>
        public void AtShop(bool value)
        {
            here = value;
            Refresh();
        }

        // A button works only in a shop and only for what the player has already earned (loot, altars, contracts).
        void Refresh()
        {
            shopNote.text = !here ? "Ve a una aldea (rosa) o a un santuario (verde)."
                : "Estás en una tienda. Solo puedes gastar lo que ya ganaste (botín, altares, contratos).";
            foreach (var item in items) item.Key.SetEnabled(here && earned >= item.Value);
        }

        public void Say(string text) => toast.text = text;

        public void Goal(string text) => goal.text = text;

        VisualElement lost;

        /// <summary>The server stopped answering: say so and offer the way back instead of freezing.</summary>
        public void Lost(Action leave)
        {
            if (lost != null || ending != null) return;
            lost = Ui.Card();
            lost.style.position = Position.Absolute;
            lost.style.top = 120; lost.style.left = Length.Percent(50); lost.style.translate = new Translate(Length.Percent(-50), 0);
            lost.Add(Ui.Title("Se perdió la conexión"));
            lost.Add(Ui.Body("El servidor dejó de responder. La partida no se puede continuar desde aquí."));
            var back = Ui.Action("Volver al menú");
            back.clicked += () => leave();
            lost.Add(back);
            root.parent.Add(lost);
        }

        public void End(string wallet, string[] standings, long payout, Action leave)
        {
            ending = Ui.Card();
            ending.style.position = Position.Absolute; ending.style.alignSelf = Align.Center;
            ending.style.top = 120; ending.style.left = Length.Percent(50); ending.style.translate = new Translate(Length.Percent(-50), 0);
            int place = Array.IndexOf(standings, wallet) + 1;
            ending.Add(Ui.Title(place == 1 ? "¡Victoria!" : "Fin de la partida"));
            ending.Add(Ui.Body($"Tu puesto: {place} de {standings.Length}\nCobraste: {Usdc.Show(payout)}"));
            var back = Ui.Action("Volver al menú");
            back.clicked += () => leave();
            ending.Add(back);
            root.parent.Add(ending);
        }
    }
}
