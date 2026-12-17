using System;
using static DivineEclipse.Arena.Words;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>One armor slot: the icon of the chosen item, its name and durability, and the four tiers to pick from.</summary>
    public sealed class SlotColumn
    {
        static readonly Color[] Rarity =
        {
            new Color32(0x8D, 0x97, 0xAB, 255), new Color32(0xCF, 0xE3, 0xFF, 255),
            new Color32(0xFF, 0xD6, 0x84, 255), new Color32(0xC7, 0x92, 0xFF, 255),
        };

        public VisualElement View { get; } = new VisualElement();
        public int Chosen { get; private set; }
        public long Value => slot.options[Chosen].value;

        readonly SlotRow slot;
        readonly Action changed;
        bool broken;

        public SlotColumn(SlotRow slot, Action changed, bool locked)
        {
            this.slot = slot; this.changed = changed; Chosen = Math.Max(0,slot.chosen); Locked = locked;
            var s = View.style;
            s.flexGrow = 1; s.flexBasis = 0; s.marginLeft = s.marginRight = 6; s.paddingTop = s.paddingBottom = 14;
            s.paddingLeft = s.paddingRight = 12; s.backgroundColor = new Color(.045f, .055f, .13f, .92f);
            s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = 10;
            Draw();
        }

        bool Locked { get; }

        public void ShowBroken(bool value) { broken = value; Draw(); }

        void Draw()
        {
            View.Clear();
            ItemOption item = slot.options[Chosen];
            Color rarity = Rarity[item.tier];
            View.style.borderTopWidth = 4; View.style.borderTopColor = rarity;
            View.Add(Ui.Words(ArmorTheme.PieceName(slot.piece).ToUpperInvariant(), 13, rarity, 4, FontStyle.Bold));
            View.Add(ItemIcons.Make(slot.piece, rarity, broken));
            string key="gear."+(item.id??"").Replace("-t"+item.tier,"");
            View.Add(Words(Has(key)?T(key):ArmorTheme.PieceName(slot.piece), 17, ArmorTheme.Ivory, FontStyle.Bold));
            View.Add(Words(broken ? T("gear.broken",Usdc.Show(item.value)) : item.value==0 ? T("gear.none") : T("stake.durability",item.durability), 14, broken ? ArmorTheme.Danger : ArmorTheme.Muted, FontStyle.Normal));
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.marginTop = 8;
            for (int i = 0; i < slot.options.Length; i++) row.Add(Tier(i));
            View.Add(row);
        }

        Button Tier(int index)
        {
            var b = new Button { text = T("gear.tier."+index) + "\n" + (slot.options[index].value == 0 ? T("gear.free") : Usdc.Digits(slot.options[index].value)) };
            b.name = slot.piece+"-tier-"+index;
            var s = b.style; s.height = 52; s.whiteSpace = WhiteSpace.Normal;
            s.flexGrow = 1; s.flexBasis = 0; s.marginRight = 3; s.fontSize = 14; s.paddingLeft = s.paddingRight = 2;
            bool on = index == Chosen;
            s.backgroundColor = on ? Rarity[index] : new Color(0, 0, 0, .35f);
            s.color = on ? ArmorTheme.Ink : ArmorTheme.Ivory;
            s.borderTopWidth = s.borderBottomWidth = s.borderLeftWidth = s.borderRightWidth = on ? 0 : 1;
            s.borderTopColor = s.borderBottomColor = s.borderLeftColor = s.borderRightColor = Rarity[index];
            b.SetEnabled(!Locked);
            b.clicked += () => { Chosen = index; Draw(); changed(); };
            return b;
        }

        static Label Words(string text, int size, Color color, FontStyle weight)
        {
            var l = Ui.Words(text, size, color, 4, weight);
            l.style.minHeight = size * 2 + 6;
            l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal;
            return l;
        }
    }
}
