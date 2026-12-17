using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Menu
{
    /// <summary>Silhouettes of the three armor slots, drawn with code until there is real art. A broken item shows cracks.</summary>
    public static class ItemIcons
    {
        public static VisualElement Make(string piece, Color color, bool broken)
        {
            var icon = new VisualElement();
            icon.style.width = icon.style.height = 110; icon.style.marginBottom = 4; icon.style.alignSelf = Align.Center;
            icon.generateVisualContent += ctx => Draw(ctx, piece, color, broken);
            return icon;
        }

        static void Draw(MeshGenerationContext ctx, string piece, Color color, bool broken)
        {
            var p = ctx.painter2D;
            p.fillColor = broken ? new Color(color.r, color.g, color.b, .35f) : color;
            p.strokeColor = broken ? new Color(1f, .47f, .4f) : new Color(0, 0, 0, .45f);
            p.lineWidth = broken ? 3 : 2;
            if (piece == "Head") Helm(p); else if (piece == "Torso") Chest(p); else Boots(p);
            if (broken) Cracks(p);
        }

        static void Poly(Painter2D p, params float[] xy)
        {
            p.BeginPath(); p.MoveTo(new Vector2(xy[0], xy[1]));
            for (int i = 2; i < xy.Length; i += 2) p.LineTo(new Vector2(xy[i], xy[i + 1]));
            p.ClosePath(); p.Fill(); p.Stroke();
        }

        static void Helm(Painter2D p)
        {
            p.BeginPath(); p.Arc(new Vector2(55, 58), 38, 180, 360); p.LineTo(new Vector2(93, 92)); p.LineTo(new Vector2(17, 92)); p.ClosePath(); p.Fill(); p.Stroke();
            p.fillColor = new Color(0, 0, 0, .5f);
            Poly(p, 30, 62, 80, 62, 76, 74, 34, 74);
            p.fillColor = new Color(1, 1, 1, .35f);
            Poly(p, 50, 14, 60, 14, 58, 52, 52, 52);
        }

        static void Chest(Painter2D p)
        {
            Poly(p, 22, 20, 88, 20, 100, 44, 88, 52, 84, 98, 26, 98, 22, 52, 10, 44);
            p.fillColor = new Color(0, 0, 0, .35f);
            Poly(p, 45, 20, 65, 20, 55, 40);
            p.fillColor = new Color(1, 1, 1, .3f);
            Poly(p, 52, 46, 58, 46, 58, 90, 52, 90);
        }

        static void Boots(Painter2D p)
        {
            Poly(p, 16, 14, 48, 14, 48, 78, 66, 92, 66, 100, 12, 100, 12, 76);
            Poly(p, 62, 14, 94, 14, 98, 76, 98, 100, 44, 100, 44, 92, 62, 78);
        }

        static void Cracks(Painter2D p)
        {
            p.lineWidth = 3; p.strokeColor = new Color(1f, .47f, .4f);
            p.BeginPath(); p.MoveTo(new Vector2(60, 10)); p.LineTo(new Vector2(48, 38)); p.LineTo(new Vector2(66, 56)); p.LineTo(new Vector2(52, 88)); p.Stroke();
            p.BeginPath(); p.MoveTo(new Vector2(48, 38)); p.LineTo(new Vector2(30, 46)); p.Stroke();
        }
    }
}
