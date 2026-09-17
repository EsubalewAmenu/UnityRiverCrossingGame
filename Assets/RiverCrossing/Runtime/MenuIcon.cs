using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing
{
    /// <summary>Resolution-independent, code-native menu illustrations.</summary>
    public sealed class MenuIcon : VisualElement
    {
        public Color HullColor { get; set; } = new Color(.63f, .34f, .15f);
        private readonly string kind;
        public MenuIcon(string kind)
        {
            this.kind = kind;
            AddToClassList("menu-icon");
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        private void Draw(MeshGenerationContext ctx)
        {
            var p = ctx.painter2D;
            float scale = Mathf.Min(contentRect.width, contentRect.height) / 64f;
            Vector2 offset = new Vector2((contentRect.width - 64 * scale) / 2, (contentRect.height - 64 * scale) / 2);
            Vector2 V(float x, float y) => offset + new Vector2(x, y) * scale;
            void Line(Color color, float width, params Vector2[] points)
            {
                p.strokeColor = color; p.lineWidth = width * scale; p.lineCap = LineCap.Round; p.lineJoin = LineJoin.Round;
                p.BeginPath(); p.MoveTo(V(points[0].x, points[0].y));
                for (int i = 1; i < points.Length; i++) p.LineTo(V(points[i].x, points[i].y));
                p.Stroke();
            }
            void Polygon(Color color, params Vector2[] points)
            {
                p.fillColor = color; p.BeginPath(); p.MoveTo(V(points[0].x, points[0].y));
                for (int i = 1; i < points.Length; i++) p.LineTo(V(points[i].x, points[i].y));
                p.ClosePath(); p.Fill();
            }
            void Circle(float x, float y, float radius, Color color)
            {
                p.fillColor = color; p.BeginPath(); p.Arc(V(x, y), radius * scale, 0, 360); p.Fill();
            }
            Color white = new Color(.95f, .99f, 1), navy = new Color(.09f, .26f, .34f), gold = new Color(1, .79f, .30f);
            switch (kind)
            {
                case "lock":
                    Line(white,6,new Vector2(20,30),new Vector2(20,19),new Vector2(25,12),new Vector2(39,12),new Vector2(44,19),new Vector2(44,30));
                    Polygon(navy,new Vector2(13,28),new Vector2(51,28),new Vector2(51,56),new Vector2(13,56));
                    Circle(32,39,4,gold);Line(gold,4,new Vector2(32,41),new Vector2(32,47));break;
                case "rules":
                    Line(white,4,new Vector2(14,12),new Vector2(50,12),new Vector2(50,52),new Vector2(14,52),new Vector2(14,12));
                    for(int y=23;y<=43;y+=10) Line(white,3,new Vector2(23,y),new Vector2(41,y)); break;
                case "undo":
                    Line(white,4,new Vector2(16,27),new Vector2(39,27),new Vector2(48,34),new Vector2(48,44),new Vector2(40,50),new Vector2(27,50));
                    Line(white,4,new Vector2(26,16),new Vector2(15,27),new Vector2(26,38)); break;
                case "boat":
                    Line(new Color(.50f, .86f, .97f), 3, new Vector2(5, 55), new Vector2(20, 57), new Vector2(40, 56), new Vector2(58, 54));
                    Polygon(navy, new Vector2(6, 38), new Vector2(60, 38), new Vector2(49, 53), new Vector2(19, 53));
                    Polygon(HullColor, new Vector2(7, 36), new Vector2(59, 36), new Vector2(48, 49), new Vector2(20, 49));
                    Line(gold, 3, new Vector2(9, 36), new Vector2(57, 36));
                    Line(navy, 3, new Vector2(31, 9), new Vector2(31, 36));
                    Polygon(white, new Vector2(28, 11), new Vector2(12, 31), new Vector2(28, 31));
                    Polygon(new Color(1, .55f, .29f), new Vector2(34, 13), new Vector2(48, 30), new Vector2(34, 30));
                    break;
                case "gear":
                    for (int i = 0; i < 8; i++)
                    {
                        float angle = i * Mathf.PI / 4;
                        Line(white, 9, new Vector2(32 + Mathf.Cos(angle) * 14, 32 + Mathf.Sin(angle) * 14), new Vector2(32 + Mathf.Cos(angle) * 22, 32 + Mathf.Sin(angle) * 22));
                    }
                    Circle(32, 32, 19, white); Circle(32, 32, 9, navy); Circle(32, 32, 5, new Color(.4f, .79f, .92f));
                    break;
                case "levels":
                    Line(white, 4, new Vector2(16, 46), new Vector2(45, 39), new Vector2(20, 23), new Vector2(46, 13));
                    Circle(16, 46, 7, gold); Circle(45, 39, 6, white); Circle(20, 23, 6, white); Circle(46, 13, 6, gold);
                    break;
                default:
                    Circle(32, 32, 24, white);
                    Line(navy, 5, new Vector2(23, 23), new Vector2(26, 18), new Vector2(37, 18), new Vector2(42, 23), new Vector2(40, 29), new Vector2(32, 34), new Vector2(32, 38));
                    Circle(32, 46, 3, navy);
                    break;
            }
        }
    }
}
