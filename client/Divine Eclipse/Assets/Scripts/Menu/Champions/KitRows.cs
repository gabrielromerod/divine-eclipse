using DivineEclipse.Arena;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>The four action rows of the arena's details panel: icon, name, numbers and key.</summary>
    public sealed class KitRows
    {
        static readonly string[] Keys = { "Espacio", "Q", "E", "R" };
        readonly VisualElement[] icons = new VisualElement[4];
        readonly Label[] names = new Label[4], notes = new Label[4];

        public KitRows(VisualElement kit)
        {
            for (int slot = 0; slot < 4; slot++)
            {
                var row = new VisualElement();
                row.AddToClassList("row"); row.AddToClassList("action");
                icons[slot] = new VisualElement(); icons[slot].AddToClassList("glyph");
                var info = new VisualElement(); info.AddToClassList("grow");
                names[slot] = new Label(); names[slot].AddToClassList("bold");
                notes[slot] = new Label(); notes[slot].AddToClassList("small");
                info.Add(names[slot]); info.Add(notes[slot]);
                var key = new Label(Keys[slot]); key.AddToClassList("key");
                row.Add(icons[slot]); row.Add(info); row.Add(key);
                kit.Add(row);
            }
        }

        public void Show(ChampionArt art, Champion kit, ClassStats stats)
        {
            for (int i = 0; i < 4; i++)
            {
                icons[i].style.backgroundImage = art.icons[i];
                names[i].text = kit.actions[i].name;
                notes[i].text = KitText.Action(kit.actions[i], i, stats);
            }
        }
    }
}
