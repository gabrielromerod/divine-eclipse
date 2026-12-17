using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Small builders so every screen looks the same without a style sheet.</summary>
    public static class Ui
    {
        public static readonly Color Ink = new Color(.08f, .07f, .06f);
        public static readonly Color Panel = new Color(.14f, .12f, .10f);
        public static readonly Color Gold = new Color(.91f, .70f, .29f);
        public static readonly Color Text = new Color(.95f, .92f, .86f);
        public static readonly Color Muted = new Color(.66f, .62f, .55f);
        public static readonly Color Bad = new Color(.93f, .42f, .36f);

        public static VisualElement Card()
        {
            var card = new VisualElement();
            var s = card.style;
            s.backgroundColor = Panel; s.width = 560; s.maxWidth = Length.Percent(92);
            s.paddingTop = s.paddingBottom = 28; s.paddingLeft = s.paddingRight = 32;
            s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = 14;
            s.borderTopWidth = s.borderBottomWidth = s.borderLeftWidth = s.borderRightWidth = 1;
            s.borderTopColor = s.borderBottomColor = s.borderLeftColor = s.borderRightColor = new Color(.35f, .28f, .15f);
            return card;
        }

        public static Label Title(string text) => Words(text, 30, Gold, 6, FontStyle.Bold);

        public static Label Body(string text) => Words(text, 17, Text, 10);

        public static Label Quiet(string text) => Words(text, 14, Muted, 8);

        public static Label Error(string text) => Words(text, 15, Bad, 10);

        public static Label Words(string text, int size, Color color, int gap = 0, FontStyle weight = FontStyle.Normal)
        {
            var label = new Label(text);
            label.style.fontSize = size; label.style.color = color; label.style.marginBottom = gap;
            label.style.unityFontStyleAndWeight = weight; label.style.whiteSpace = WhiteSpace.Normal;
            return label;
        }

        public static Button Action(string text, bool primary = true)
        {
            var button = new Button { text = text };
            var s = button.style;
            s.height = 48; s.marginTop = 10; s.fontSize = 18;
            s.unityFontStyleAndWeight = FontStyle.Bold;
            s.backgroundColor = primary ? Gold : new Color(.22f, .19f, .15f);
            s.color = primary ? Ink : Text;
            s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = 10;
            s.borderTopWidth = s.borderBottomWidth = s.borderLeftWidth = s.borderRightWidth = 0;
            return button;
        }

        public static TextField Input(string label, string value)
        {
            var field = new TextField(label) { value = value };
            field.style.marginBottom = 10; field.style.fontSize = 17;
            field.labelElement.style.color = Muted;
            return field;
        }

        public static Label Hint(VisualElement parent) => parent.Q<Label>("hint");
    }
}
