using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>The first thing you see: the eclipse seal, the name and the version. It moves on by itself or on touch.</summary>
    public sealed class SplashScreen : MenuScreen
    {
        protected override void Build()
        {
            var s = Card.style;
            s.width = 640; s.backgroundColor = ArmorTheme.Ink; s.alignItems = Align.Center; s.paddingTop = s.paddingBottom = 44;
            var seal = new VisualElement { name = "seal" };
            seal.style.width = seal.style.height = 150; seal.style.marginBottom = 18;
            seal.generateVisualContent += Arena.UI.Compass.Emblem;
            Card.Add(seal);
            Card.Add(Ui.Words("DIVINE ECLIPSE", 38, ArmorTheme.Gold, 6, FontStyle.Bold));
            Card.Add(Ui.Words("Cuatro panteones. Un solo eclipse.", 16, ArmorTheme.Muted, 22));
            var start = Ui.Action("Tocar para empezar");
            start.style.backgroundColor = ArmorTheme.Gold; start.style.color = ArmorTheme.Ink; start.style.alignSelf = Align.Stretch;
            start.clicked += Next;
            Card.Add(start);
            Card.Add(Ui.Words("Versión " + Application.version + " · prototipo en Solana Devnet", 12, ArmorTheme.Edge, 0));
            Run(async () => { await Awaitable.WaitForSecondsAsync(3.5f); if (Open) Next(); });
        }

        void Next() { if (Open) Flow.Go(new ServerScreen()); }
    }
}
