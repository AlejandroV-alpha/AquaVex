using UnityEngine;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Renders modal-only glyphs and the naval edge fade without new textures.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LobbyModeDecoration : MaskableGraphic
    {
        internal enum Part { NavalFade, TitleSlashes, Close, Pair, Group, Information, Cancel, Apply }

        [SerializeField] private Part part;

        private static readonly float[] FadeStops = { 0f, 0.04f, 0.11f, 0.18f, 0.55f, 0.70f, 0.85f, 0.97f, 1f };
        private static readonly float[] FadeOpacity = { 1f, 1f, 0.22f, 0f, 0f, 0.30f, 0.75f, 1f, 1f };
        private static readonly Color32 Navy = new Color32(6, 27, 45, 255);
        private Rect bounds;

        /// <summary>Renders a non-interactive accent in its local design rectangle.</summary>
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            bounds = GetPixelAdjustedRect();
            switch (part)
            {
                case Part.NavalFade:
                    DrawNavalFade(mesh);
                    break;
                case Part.TitleSlashes:
                    for (int i = 0; i < 3; i++)
                    {
                        float x = i * 18f;
                        Solid(mesh, new Vector2(x + 15f, 0), new Vector2(x + 28f, 0),
                            new Vector2(x + 13f, 26), new Vector2(x, 26));
                    }
                    break;
                case Part.Close:
                    Stroke(mesh, new Vector2(3, 3), new Vector2(29, 29), 6f);
                    Stroke(mesh, new Vector2(29, 3), new Vector2(3, 29), 6f);
                    break;
                case Part.Pair:
                    Person(mesh, new Vector2(31, 18), 0.79f);
                    Person(mesh, new Vector2(15, 10), 1f);
                    break;
                case Part.Group:
                    Person(mesh, new Vector2(10, 14), 0.72f);
                    Person(mesh, new Vector2(34, 14), 0.72f);
                    Person(mesh, new Vector2(22, 10), 1f);
                    break;
                case Part.Information:
                    Circle(mesh, new Vector2(15f, 15f), 15f, 2.5f);
                    Circle(mesh, new Vector2(15f, 9f), 1.65f, 1.65f);
                    Stroke(mesh, new Vector2(15f, 15f), new Vector2(15f, 21.5f), 3.1f);
                    break;
                case Part.Cancel:
                    Chevron(mesh, 0f);
                    Chevron(mesh, 17f);
                    break;
                case Part.Apply:
                    Stroke(mesh, new Vector2(4, 16), new Vector2(15, 27), 6f);
                    Stroke(mesh, new Vector2(15, 27), new Vector2(36, 5), 6f);
                    break;
            }
        }

        /// <summary>Blends the existing image into navy at its sides and at the waterline.</summary>
        private void DrawNavalFade(VertexHelper mesh)
        {
            float w = bounds.width;
            float h = bounds.height;
            for (int i = 0; i < FadeStops.Length - 1; i++)
            {
                float start = FadeStops[i] * h;
                float end = FadeStops[i + 1] * h;
                Color upper = Navy;
                upper.a = FadeOpacity[i];
                Color lower = Navy;
                lower.a = FadeOpacity[i + 1];
                Quad(mesh, new Vector2(0, start), new Vector2(5, start), new Vector2(5, end),
                    new Vector2(0, end), Navy, Navy, Navy, Navy);
                Quad(mesh, new Vector2(5, start), new Vector2(38, start), new Vector2(38, end),
                    new Vector2(5, end), Navy, upper, lower, Navy);
                Quad(mesh, new Vector2(38, start), new Vector2(w - 38, start), new Vector2(w - 38, end),
                    new Vector2(38, end), upper, upper, lower, lower);
                Quad(mesh, new Vector2(w - 38, start), new Vector2(w - 5, start), new Vector2(w - 5, end),
                    new Vector2(w - 38, end), upper, Navy, Navy, lower);
                Quad(mesh, new Vector2(w - 5, start), new Vector2(w, start), new Vector2(w, end),
                    new Vector2(w - 5, end), Navy, Navy, Navy, Navy);
            }
        }

        /// <summary>Draws a left-facing chevron with a four-pixel stroke.</summary>
        private void Chevron(VertexHelper mesh, float x)
        {
            Stroke(mesh, new Vector2(x + 12, 2), new Vector2(x + 2, 13), 4f);
            Stroke(mesh, new Vector2(x + 2, 13), new Vector2(x + 12, 24), 4f);
        }

        /// <summary>Draws one head and shoulders at the specified scale.</summary>
        private void Person(VertexHelper mesh, Vector2 head, float scale)
        {
            Circle(mesh, head, 7f * scale, 7f * scale);
            Vector2 topLeft = head + new Vector2(-7f, 10f) * scale;
            Vector2 topRight = head + new Vector2(7f, 10f) * scale;
            Vector2 left = head + new Vector2(-13f, 18f) * scale;
            Vector2 right = head + new Vector2(13f, 18f) * scale;
            Vector2 drop = new Vector2(0, 13f * scale);
            Solid(mesh, topLeft, topRight, right, left);
            Solid(mesh, left, right, right + drop, left + drop);
        }

        /// <summary>Draws a round-capped stroke between design-space endpoints.</summary>
        private void Stroke(VertexHelper mesh, Vector2 start, Vector2 end, float thickness)
        {
            Vector2 line = (end - start).normalized;
            float radius = thickness * 0.5f;
            Vector2 edge = new Vector2(-line.y, line.x) * radius;
            Solid(mesh, start + edge, end + edge, end - edge, start - edge);
            Circle(mesh, start, radius, radius);
            Circle(mesh, end, radius, radius);
        }

        /// <summary>Draws a filled disc or an even-width circular outline.</summary>
        private void Circle(VertexHelper mesh, Vector2 center, float radius, float thickness)
        {
            const int segments = 28;
            float inner = radius - thickness;
            for (int i = 0; i < segments; i++)
            {
                float a = i * 2f * Mathf.PI / segments;
                float b = (i + 1) * 2f * Mathf.PI / segments;
                Vector2 start = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Vector2 end = new Vector2(Mathf.Cos(b), Mathf.Sin(b));
                Solid(mesh, center + start * radius, center + end * radius, center + end * inner, center + start * inner);
            }
        }

        /// <summary>Draws a shape with the authored glyph tint.</summary>
        private void Solid(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            Quad(mesh, a, b, c, d, color, color, color, color);
        }

        /// <summary>Adds a quad with independently tinted vertices in top-left coordinates.</summary>
        private void Quad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d,
            Color first, Color second, Color third, Color fourth)
        {
            int start = mesh.currentVertCount;
            mesh.AddVert(new Vector3(bounds.xMin + a.x, bounds.yMax - a.y), first, Vector2.zero);
            mesh.AddVert(new Vector3(bounds.xMin + b.x, bounds.yMax - b.y), second, Vector2.zero);
            mesh.AddVert(new Vector3(bounds.xMin + c.x, bounds.yMax - c.y), third, Vector2.zero);
            mesh.AddVert(new Vector3(bounds.xMin + d.x, bounds.yMax - d.y), fourth, Vector2.zero);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }
    }
}
