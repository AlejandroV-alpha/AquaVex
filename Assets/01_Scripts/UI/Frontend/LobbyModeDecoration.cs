using UnityEngine;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Renders modal-only glyphs and the naval edge fade without new textures.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LobbyModeDecoration : MaskableGraphic
    {
        internal enum Part { NavalFade, TitleSlashes, Close, Pair, Group, Information, Cancel, Apply, ExitWarning, ExitCancel, ExitPower, ExitWarningHalo }

        [SerializeField] private Part part;

        private static readonly float[] FadeStops = { 0f, 0.04f, 0.11f, 0.18f, 0.55f, 0.70f, 0.85f, 0.97f, 1f };
        private static readonly float[] FadeOpacity = { 1f, 1f, 0.22f, 0f, 0f, 0.30f, 0.75f, 1f, 1f };
        private static readonly Vector2[] WarningContour = BuildWarningContour();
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
                case Part.ExitWarning:
                    DrawExitWarning(mesh);
                    break;
                case Part.ExitCancel:
                    DrawExitChevron(mesh, 0f);
                    DrawExitChevron(mesh, 24f);
                    break;
                case Part.ExitPower:
                    DrawExitPower(mesh);
                    break;
                case Part.ExitWarningHalo:
                    DrawExitWarningHalo(mesh);
                    break;
            }
        }

        /// <summary>Draws the warning falloff around the sprite without a second pictogram.</summary>
        private void DrawExitWarningHalo(VertexHelper mesh)
        {
            Color inner = WarningTint(0);
            Color rim = WarningTint(102);
            Color soft = WarningTint(35);
            for (int index = 0; index < WarningContour.Length; index++)
            {
                int next = (index + 1) % WarningContour.Length;
                Vector2 a = WarningContour[index];
                Vector2 b = WarningContour[next];
                Vector2 normalA = WarningNormal(index);
                Vector2 normalB = WarningNormal(next);
                WarningBand(mesh, a, b, normalA, normalB, -3f, 3f, inner, rim);
                WarningBand(mesh, a, b, normalA, normalB, 3f, 7f, rim, soft);
                WarningBand(mesh, a, b, normalA, normalB, 7f, 12f, soft, inner);
            }
        }

        /// <summary>Draws the warning triangle with rounded joins and amber illumination.</summary>
        private void DrawExitWarning(VertexHelper mesh)
        {
            Color fill = new Color32(59, 44, 18, 255);
            Color edge = LobbyPalette.Warning;
            Color highlight = new Color32(255, 227, 122, 255);
            Color near = WarningTint(110);
            Color falloff = WarningTint(42);
            Color clear = WarningTint(0);
            Vector2 center = new Vector2(58f, 67f);
            for (int index = 0; index < WarningContour.Length; index++)
            {
                int next = (index + 1) % WarningContour.Length;
                Vector2 a = WarningContour[index];
                Vector2 b = WarningContour[next];
                Vector2 normalA = WarningNormal(index);
                Vector2 normalB = WarningNormal(next);
                Quad(mesh, center, a, b, b, fill, fill, fill, fill);
                WarningBand(mesh, a, b, normalA, normalB, 4f, 8f, near, falloff);
                WarningBand(mesh, a, b, normalA, normalB, 8f, 12f, falloff, clear);
                WarningBand(mesh, a, b, normalA, normalB, -4f, 4f, edge, edge);
                WarningBand(mesh, a, b, normalA, normalB, -2.5f, -1f, highlight, highlight);
            }
            Color punctuation = new Color32(255, 203, 56, 255);
            Stroke(mesh, new Vector2(58f, 38f), new Vector2(58f, 58f), 10f, punctuation);
            Circle(mesh, new Vector2(58f, 76f), 6f, 6f, punctuation);
        }

        /// <summary>Sets the opacity of the warning accent without changing its hue.</summary>
        private static Color32 WarningTint(byte opacity)
        {
            Color32 tint = LobbyPalette.Warning;
            tint.a = opacity;
            return tint;
        }

        /// <summary>Samples the rounded corners of the warning triangle in clockwise order.</summary>
        private static Vector2[] BuildWarningContour()
        {
            Vector2[] corners = { new Vector2(58f, 3f), new Vector2(114f, 95f), new Vector2(2f, 95f) };
            var points = new Vector2[27];
            for (int corner = 0; corner < 3; corner++)
            {
                Vector2 tip = corners[corner];
                Vector2 start = tip + (corners[(corner + 2) % 3] - tip).normalized * 16f;
                Vector2 end = tip + (corners[(corner + 1) % 3] - tip).normalized * 16f;
                for (int sample = 0; sample <= 8; sample++)
                {
                    float fraction = sample / 8f;
                    points[corner * 9 + sample] = Vector2.Lerp(Vector2.Lerp(start, tip, fraction),
                        Vector2.Lerp(tip, end, fraction), fraction);
                }
            }
            return points;
        }

        /// <summary>Returns the miter vector that keeps the stroke width consistent.</summary>
        private static Vector2 WarningNormal(int index)
        {
            int count = WarningContour.Length;
            Vector2 point = WarningContour[index];
            Vector2 before = (point - WarningContour[(index + count - 1) % count]).normalized;
            Vector2 after = (WarningContour[(index + 1) % count] - point).normalized;
            Vector2 a = new Vector2(before.y, -before.x);
            Vector2 b = new Vector2(after.y, -after.x);
            return (a + b) / (1f + Vector2.Dot(a, b));
        }

        /// <summary>Draws one matching section of the warning stroke or halo.</summary>
        private void WarningBand(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 normalA, Vector2 normalB,
            float inner, float outer, Color inside, Color outside)
        {
            Quad(mesh, a + normalA * inner, b + normalB * inner, b + normalB * outer,
                a + normalA * outer, inside, inside, outside, outside);
        }

        /// <summary>Draws a large left chevron within the exit cancel icon.</summary>
        private void DrawExitChevron(VertexHelper mesh, float x)
        {
            Solid(mesh, new Vector2(x + 13f, 0f), new Vector2(x + 20f, 0f),
                new Vector2(x + 7f, 17f), new Vector2(x, 17f));
            Solid(mesh, new Vector2(x, 17f), new Vector2(x + 7f, 17f),
                new Vector2(x + 20f, 34f), new Vector2(x + 13f, 34f));
        }

        /// <summary>Draws an open power ring and its separate vertical stroke.</summary>
        private void DrawExitPower(VertexHelper mesh)
        {
            Vector2 center = new Vector2(26f, 30f);
            const int count = 40;
            for (int i = 0; i < count; i++)
            {
                float a = (-49f + 278f * i / count) * Mathf.Deg2Rad;
                float b = (-49f + 278f * (i + 1) / count) * Mathf.Deg2Rad;
                Vector2 start = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Vector2 end = new Vector2(Mathf.Cos(b), Mathf.Sin(b));
                Solid(mesh, center + start * 26f, center + end * 26f, center + end * 18f, center + start * 18f);
            }
            Stroke(mesh, new Vector2(26f, 4f), new Vector2(26f, 27f), 8f);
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
                Color upper = LobbyPalette.ModeModalNavy;
                upper.a = FadeOpacity[i];
                Color lower = LobbyPalette.ModeModalNavy;
                lower.a = FadeOpacity[i + 1];
                Quad(mesh, new Vector2(0, start), new Vector2(5, start), new Vector2(5, end),
                    new Vector2(0, end), LobbyPalette.ModeModalNavy, LobbyPalette.ModeModalNavy, LobbyPalette.ModeModalNavy, LobbyPalette.ModeModalNavy);
                Quad(mesh, new Vector2(5, start), new Vector2(38, start), new Vector2(38, end),
                    new Vector2(5, end), LobbyPalette.ModeModalNavy, upper, lower, LobbyPalette.ModeModalNavy);
                Quad(mesh, new Vector2(38, start), new Vector2(w - 38, start), new Vector2(w - 38, end),
                    new Vector2(38, end), upper, upper, lower, lower);
                Quad(mesh, new Vector2(w - 38, start), new Vector2(w - 5, start), new Vector2(w - 5, end),
                    new Vector2(w - 38, end), upper, LobbyPalette.ModeModalNavy, LobbyPalette.ModeModalNavy, lower);
                Quad(mesh, new Vector2(w - 5, start), new Vector2(w, start), new Vector2(w, end),
                    new Vector2(w - 5, end), LobbyPalette.ModeModalNavy, LobbyPalette.ModeModalNavy, LobbyPalette.ModeModalNavy, LobbyPalette.ModeModalNavy);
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
            Stroke(mesh, start, end, thickness, color);
        }

        /// <summary>Draws a round-capped stroke using the supplied tint.</summary>
        private void Stroke(VertexHelper mesh, Vector2 start, Vector2 end, float thickness, Color tint)
        {
            Vector2 line = (end - start).normalized;
            float radius = thickness * 0.5f;
            Vector2 edge = new Vector2(-line.y, line.x) * radius;
            Quad(mesh, start + edge, end + edge, end - edge, start - edge, tint, tint, tint, tint);
            Circle(mesh, start, radius, radius, tint);
            Circle(mesh, end, radius, radius, tint);
        }

        /// <summary>Draws a filled disc or an even-width circular outline.</summary>
        private void Circle(VertexHelper mesh, Vector2 center, float radius, float thickness)
        {
            Circle(mesh, center, radius, thickness, color);
        }

        /// <summary>Draws a tinted disc or an even-width circular outline.</summary>
        private void Circle(VertexHelper mesh, Vector2 center, float radius, float thickness, Color tint)
        {
            const int segments = 28;
            float inner = radius - thickness;
            for (int i = 0; i < segments; i++)
            {
                float a = i * 2f * Mathf.PI / segments;
                float b = (i + 1) * 2f * Mathf.PI / segments;
                Vector2 start = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Vector2 end = new Vector2(Mathf.Cos(b), Mathf.Sin(b));
                Quad(mesh, center + start * radius, center + end * radius, center + end * inner, center + start * inner,
                    tint, tint, tint, tint);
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
