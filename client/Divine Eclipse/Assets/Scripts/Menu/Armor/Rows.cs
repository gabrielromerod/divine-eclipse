using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Small building blocks shared by the navy and gold screens.</summary>
    public static class Rows
    {
        public static Label Cell(string text, int size, Color color, float grow = 1, bool bold = false)
        {
            var l = Ui.Words(text, size, color, 0, bold ? FontStyle.Bold : FontStyle.Normal);
            l.style.flexGrow = grow; l.style.flexBasis = 0;
            return l;
        }

        public static VisualElement Line(Color tint)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.Center;
            row.style.paddingTop = row.style.paddingBottom = 9; row.style.paddingLeft = row.style.paddingRight = 12;
            row.style.flexShrink = 0; row.style.marginBottom = 5; row.style.backgroundColor = tint;
            row.style.borderTopLeftRadius = row.style.borderTopRightRadius = row.style.borderBottomLeftRadius = row.style.borderBottomRightRadius = 8;
            return row;
        }

        /// <summary>A list that scrolls when it is taller than the window, so long screens never run off it.</summary>
        public static ScrollView Scroll(float maxHeight)
        {
            var view = new ScrollView(ScrollViewMode.Vertical);
            view.style.maxHeight = maxHeight; view.style.flexShrink = 1; view.style.marginBottom = 8;
            return view;
        }

        public static VisualElement Tile(string value, string caption)
        {
            var tile = new VisualElement();
            tile.style.flexGrow = 1; tile.style.flexBasis = 0; tile.style.marginRight = 8; tile.style.paddingTop = tile.style.paddingBottom = 12;
            tile.style.backgroundColor = new Color(1, 1, 1, .06f); tile.style.alignItems = Align.Center;
            tile.style.borderTopLeftRadius = tile.style.borderTopRightRadius = tile.style.borderBottomLeftRadius = tile.style.borderBottomRightRadius = 10;
            tile.Add(Ui.Words(value, 24, ArmorTheme.Gold, 2, FontStyle.Bold));
            tile.Add(Ui.Words(caption, 13, ArmorTheme.Muted, 0));
            return tile;
        }

        public static string Place(int place) => place switch { 1 => "1.º", 2 => "2.º", 3 => "3.º", _ => place + ".º" };
    }
}
