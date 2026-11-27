using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Draws small tintable lobby pictograms independently of font glyphs.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LobbyGlyph : MaskableGraphic
    {
        public enum Shape
        {
            Person, Team, Lock, Mode, Map, Check, Return, Play, Clock, Warning,
            Connection, Power, Copy, Chevron, Band, Naval, Crown, Circle, Sliders, Trident, TeamBand, Stripes, LowerRail,
            SidebarFrame, BottomFrame, TeamHeaderA, TeamHeaderB, PreparationSlashes, LoadingArc
        }

        private static readonly Vector2[] SidebarEdge =
        {
            new Vector2(520f, 0f), new Vector2(490f, 80f), new Vector2(350f, 307f),
            new Vector2(400f, 382f), new Vector2(400f, 865f), new Vector2(390.69f, 880f),
            new Vector2(350.34f, 945f), new Vector2(310f, 1010f)
        };
        private static readonly Vector2[] BottomFrameEdge =
        {
            new Vector2(0f, 0f), new Vector2(290f, 0f), new Vector2(320f, 19f),
            new Vector2(880f, 19f), new Vector2(910f, 0f), new Vector2(1280f, 0f)
        };
        private static readonly Vector2[] BottomFrameAccent =
        {
            new Vector2(263f, 5f), new Vector2(287f, 5f), new Vector2(320f, 25f),
            new Vector2(880f, 25f), new Vector2(912f, 5f), new Vector2(1220f, 5f)
        };

        [SerializeField] private Shape shape;
        [SerializeField, Min(0f)] private float strokeWidth;

        public Shape Pictogram
        {
            get
            {
                return shape;
            }
            set
            {
                shape = value;
                SetVerticesDirty();
            }
        }

        public float StrokeWidth
        {
            get
            {
                return strokeWidth;
            }
            set
            {
                strokeWidth = Mathf.Max(0f, value);
                SetVerticesDirty();
            }
        }

        /// <summary>Enables the vertex helper path used to draw the pictogram.</summary>
        public LobbyGlyph()
        {
            useLegacyMeshGeneration = false;
        }

        /// <summary>Builds the selected pictogram in normalized coordinates.</summary>
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            switch (shape)
            {
                case Shape.LoadingArc:
                    Arc(mesh, 0.5f, 0.5f, 0.45f, 0f, 270f, 0.09f);
                    break;
                case Shape.Person:
                    DrawVacantPerson(mesh);
                    break;
                case Shape.Team:
                    Person(mesh, 0.25f, 0.58f);
                    Person(mesh, 0.75f, 0.58f);
                    Person(mesh, 0.5f, 0.82f);
                    break;
                case Shape.Lock:
                    Arc(mesh, 0.5f, 0.56f, 0.22f, 0, 180, 0.08f);
                    Polygon(mesh, new Vector2(0.19f, 0.17f), new Vector2(0.81f, 0.17f),
                        new Vector2(0.81f, 0.58f), new Vector2(0.19f, 0.58f));
                    break;
                case Shape.Mode:
                    Line(mesh, 0.16f, 0.21f, 0.82f, 0.79f);
                    Line(mesh, 0.18f, 0.79f, 0.84f, 0.21f);
                    Line(mesh, 0.26f, 0.22f, 0.15f, 0.35f);
                    Line(mesh, 0.74f, 0.22f, 0.85f, 0.35f);
                    break;
                case Shape.Map:
                    Line(mesh, 0.11f, 0.22f, 0.11f, 0.71f);
                    Line(mesh, 0.11f, 0.71f, 0.37f, 0.83f);
                    Line(mesh, 0.37f, 0.83f, 0.63f, 0.71f);
                    Line(mesh, 0.63f, 0.71f, 0.89f, 0.83f);
                    Line(mesh, 0.89f, 0.83f, 0.89f, 0.34f);
                    Line(mesh, 0.89f, 0.34f, 0.63f, 0.22f);
                    Line(mesh, 0.63f, 0.22f, 0.37f, 0.34f);
                    Line(mesh, 0.37f, 0.34f, 0.11f, 0.22f);
                    Line(mesh, 0.37f, 0.34f, 0.37f, 0.83f);
                    Line(mesh, 0.63f, 0.22f, 0.63f, 0.71f);
                    break;
                case Shape.Circle:
                    Ring(mesh);
                    break;
                case Shape.Check:
                    Ring(mesh);
                    Line(mesh, 0.28f, 0.50f, 0.44f, 0.35f);
                    Line(mesh, 0.44f, 0.35f, 0.73f, 0.66f);
                    break;
                case Shape.Return:
                    if (strokeWidth > 0f)
                    {
                        Arc(mesh, 0.52f, 0.48f, 0.40f, -145, 144, 0.08f);
                        Line(mesh, 0.20f, 0.71f, 0.20f, 0.93f);
                        Line(mesh, 0.20f, 0.71f, 0.43f, 0.71f);
                    }
                    else
                    {
                        Arc(mesh, 0.52f, 0.48f, 0.30f, -145, 144, 0.08f);
                        Line(mesh, 0.26f, 0.65f, 0.26f, 0.87f);
                        Line(mesh, 0.26f, 0.65f, 0.48f, 0.65f);
                    }
                    break;
                case Shape.Play:
                    if (strokeWidth > 0f)
                    {
                        DrawPlayOutline(mesh);
                    }
                    else
                    {
                        Line(mesh, 0.25f, 0.16f, 0.80f, 0.50f);
                        Line(mesh, 0.80f, 0.50f, 0.25f, 0.84f);
                        Line(mesh, 0.25f, 0.84f, 0.25f, 0.16f);
                    }
                    break;
                case Shape.Clock:
                    Ring(mesh);
                    Line(mesh, 0.5f, 0.70f, 0.5f, 0.50f);
                    Line(mesh, 0.5f, 0.50f, 0.65f, 0.40f);
                    break;
                case Shape.Warning:
                    Line(mesh, 0.50f, 0.88f, 0.10f, 0.15f);
                    Line(mesh, 0.10f, 0.15f, 0.90f, 0.15f);
                    Line(mesh, 0.90f, 0.15f, 0.50f, 0.88f);
                    Line(mesh, 0.50f, 0.62f, 0.50f, 0.39f);
                    Disc(mesh, 0.50f, 0.27f, 0.045f);
                    break;
                case Shape.Connection:
                    Line(mesh, 0.25f, 0.27f, 0.75f, 0.73f);
                    Disc(mesh, 0.25f, 0.27f, 0.13f);
                    Disc(mesh, 0.75f, 0.73f, 0.13f);
                    break;
                case Shape.Power:
                    Arc(mesh, 0.50f, 0.48f, 0.33f, 130, 410, 0.08f);
                    Line(mesh, 0.50f, 0.91f, 0.50f, 0.54f);
                    break;
                case Shape.Copy:
                    Arc(mesh, 0.30f, 0.32f, 0.18f, 45, 315, 0.08f);
                    Arc(mesh, 0.70f, 0.68f, 0.18f, -135, 135, 0.08f);
                    Line(mesh, 0.35f, 0.38f, 0.65f, 0.62f);
                    break;
                case Shape.Chevron:
                    Line(mesh, 0.18f, 0.18f, 0.45f, 0.50f);
                    Line(mesh, 0.45f, 0.50f, 0.18f, 0.82f);
                    Line(mesh, 0.53f, 0.18f, 0.80f, 0.50f);
                    Line(mesh, 0.80f, 0.50f, 0.53f, 0.82f);
                    break;
                case Shape.Band:
                    Polygon(mesh, new Vector2(0, 0), new Vector2(0.89f, 0),
                        new Vector2(1, 1), new Vector2(0.06f, 1));
                    break;
                case Shape.Crown:
                    Polygon(mesh, new Vector2(0.13f, 0.27f), new Vector2(0.87f, 0.27f),
                        new Vector2(0.95f, 0.76f), new Vector2(0.65f, 0.56f),
                        new Vector2(0.50f, 0.91f), new Vector2(0.35f, 0.56f), new Vector2(0.05f, 0.76f));
                    break;
                case Shape.Sliders:
                    Line(mesh, 0.12f, 0.25f, 0.88f, 0.25f);
                    Line(mesh, 0.12f, 0.50f, 0.88f, 0.50f);
                    Line(mesh, 0.12f, 0.75f, 0.88f, 0.75f);
                    Disc(mesh, 0.61f, 0.25f, 0.11f);
                    Disc(mesh, 0.33f, 0.50f, 0.11f);
                    Disc(mesh, 0.69f, 0.75f, 0.11f);
                    break;
                case Shape.Trident:
                    Line(mesh, 0.50f, 0.82f, 0.50f, 0.13f);
                    Line(mesh, 0.21f, 0.69f, 0.21f, 0.43f);
                    Line(mesh, 0.79f, 0.69f, 0.79f, 0.43f);
                    Line(mesh, 0.21f, 0.43f, 0.50f, 0.26f);
                    Line(mesh, 0.79f, 0.43f, 0.50f, 0.26f);
                    Prong(mesh, 0.21f, 0.77f);
                    Prong(mesh, 0.50f, 0.91f);
                    Prong(mesh, 0.79f, 0.77f);
                    break;
                case Shape.TeamBand:
                    Polygon(mesh, new Color32(124, 147, 171, 255), new Vector2(0, 0),
                        new Vector2(0.88f, 0), new Vector2(1, 1), new Vector2(0.06f, 1));
                    break;
                case Shape.Stripes:
                    for (int index = 0; index < 3; index++)
                    {
                        float left = index * 0.28f;
                        Polygon(mesh, new Vector2(left, 0), new Vector2(left + 0.13f, 0),
                            new Vector2(left + 0.29f, 1), new Vector2(left + 0.16f, 1));
                    }
                    break;
                case Shape.LowerRail:
                    Polygon(mesh, new Vector2(0, 0.23f), new Vector2(0.57f, 0.23f),
                        new Vector2(0.57f, 0.56f), new Vector2(0, 0.56f));
                    Polygon(mesh, new Vector2(0.57f, 0.23f), new Vector2(0.61f, 0.65f),
                        new Vector2(0.61f, 0.98f), new Vector2(0.57f, 0.56f));
                    Polygon(mesh, new Vector2(0.61f, 0.65f), new Vector2(0.984f, 0.65f),
                        new Vector2(1, 0.98f), new Vector2(0.61f, 0.98f));
                    break;
                case Shape.Naval:
                    Line(mesh, 0.50f, 0.82f, 0.50f, 0.19f);
                    Line(mesh, 0.29f, 0.61f, 0.71f, 0.61f);
                    Arc(mesh, 0.50f, 0.42f, 0.28f, 180, 360, 0.08f);
                    Disc(mesh, 0.50f, 0.83f, 0.09f);
                    break;
                case Shape.SidebarFrame:
                    DrawSidebarFrame(mesh);
                    break;
                case Shape.BottomFrame:
                    DrawBottomFrame(mesh);
                    break;
                case Shape.TeamHeaderA:
                    DrawTeamHeader(mesh, LobbyPalette.Cyan, LobbyPalette.TeamABand, LobbyPalette.TeamABandShadow);
                    break;
                case Shape.TeamHeaderB:
                    DrawTeamHeader(mesh, LobbyPalette.OrangeLight, LobbyPalette.TeamB, LobbyPalette.TeamBBandShadow);
                    break;
                case Shape.PreparationSlashes:
                    DrawPreparationSlashes(mesh);
                    break;
            }
        }

        /// <summary>Builds the side panel from contiguous spans of its approved contour.</summary>
        private void DrawSidebarFrame(VertexHelper mesh)
        {
            Vector2 size = new Vector2(520f, 1010f);
            Color top = LobbyPalette.SecondaryPanel;
            Color bottom = LobbyPalette.Panel;
            for (int index = 0; index < SidebarEdge.Length - 1; index++)
            {
                Vector2 start = SidebarEdge[index];
                Vector2 end = SidebarEdge[index + 1];
                Color upper = SidebarTint(Color.Lerp(top, bottom, start.y / size.y), start.y);
                Color lower = SidebarTint(Color.Lerp(top, bottom, end.y / size.y), end.y);
                AddQuad(mesh, DesignPoint(new Vector2(0f, start.y), size), DesignPoint(start, size),
                    DesignPoint(end, size), DesignPoint(new Vector2(0f, end.y), size), upper, upper, lower, lower);
                Vector2 inset = new Vector2(12f, 0f);
                Color rail = Color.Lerp(LobbyPalette.SecondaryPanel, LobbyPalette.TeamA, 0.48f);
                upper = SidebarTint(rail, start.y);
                lower = SidebarTint(rail, end.y);
                AddQuad(mesh, DesignPoint(start - inset, size), DesignPoint(start, size),
                    DesignPoint(end, size), DesignPoint(end - inset, size), upper, upper, lower, lower);
            }
            DesignQuad(mesh, size, LobbyPalette.TeamB, LobbyPalette.TeamB,
                new Vector2(0f, 25f), new Vector2(285f, 25f), new Vector2(273f, 33f), new Vector2(0f, 33f));
        }

        /// <summary>Lets the original foreground art show through below the sidebar actions.</summary>
        private static Color SidebarTint(Color tint, float y)
        {
            tint.a *= 1f - 0.94f * Mathf.InverseLerp(880f, 945f, y);
            return tint;
        }

        /// <summary>Builds the stepped naval lower frame and integrates its orange strip.</summary>
        private void DrawBottomFrame(VertexHelper mesh)
        {
            Vector2 size = new Vector2(1280f, 52f);
            for (int index = 0; index < BottomFrameEdge.Length - 1; index++)
            {
                Vector2 a = BottomFrameEdge[index];
                Vector2 b = BottomFrameEdge[index + 1];
                DesignQuad(mesh, size, LobbyPalette.SecondaryPanel, LobbyPalette.Panel,
                    a, b, new Vector2(b.x, size.y), new Vector2(a.x, size.y));
                Vector2 rim = new Vector2(0f, 3f);
                Color steel = Color.Lerp(LobbyPalette.SecondaryPanel, LobbyPalette.TeamA, 0.55f);
                DesignQuad(mesh, size, steel, steel, a, b, b + rim, a + rim);
            }
            for (int index = 0; index < BottomFrameAccent.Length - 1; index++)
            {
                Vector2 a = BottomFrameAccent[index];
                Vector2 b = BottomFrameAccent[index + 1];
                Vector2 thickness = new Vector2(0f, 7f);
                DesignQuad(mesh, size, LobbyPalette.TeamB, LobbyPalette.TeamB, a, b, b + thickness, a + thickness);
            }
        }

        /// <summary>Draws a saturated team band with a diagonal cut and a small upper glint.</summary>
        private void DrawTeamHeader(VertexHelper mesh, Color light, Color middle, Color shadow)
        {
            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }

            AngularPanel frame = GetComponentInParent<AngularPanel>();
            if (frame == null)
            {
                return;
            }
            var perimeter = new Vector2[8];
            int count = frame.CopyInnerBorder(perimeter);
            float left = 0f;
            float bottom = float.PositiveInfinity;
            float top = float.NegativeInfinity;
            for (int index = 0; index < count; index++)
            {
                Vector3 point = transform.InverseTransformPoint(frame.transform.TransformPoint(perimeter[index]));
                perimeter[index] = point;
                left = Mathf.Min(left, (point.x - rect.xMin) / rect.width);
                bottom = Mathf.Min(bottom, (point.y - rect.yMin) / rect.height);
                top = Mathf.Max(top, (point.y - rect.yMin) / rect.height);
            }

            float cut = Mathf.Clamp01(rect.height * 0.40f / rect.width);
            AddBandSpan(mesh, cut, left, bottom, 0.56f, shadow, middle);
            AddBandSpan(mesh, cut, left, 0.56f, top, middle, light);
            float bottomOfGlint = top - 2f / rect.height;
            Color noLight = new Color(light.r, light.g, light.b, 0f);
            Color glint = Color.Lerp(light, Color.white, 0.55f);
            AddQuad(mesh, new Vector2(left, bottomOfGlint), new Vector2(0.86f, bottomOfGlint),
                new Vector2(0.86f, top), new Vector2(left, top), noLight, noLight, noLight, glint);
            DrawTeamReadabilityShade(mesh);
            ClipTeamBand(mesh, perimeter, count);
        }

        /// <summary>Adds a gradient strip matching the team band right edge.</summary>
        private void AddBandSpan(VertexHelper mesh, float cut, float left, float from, float to, Color lower, Color upper)
        {
            AddQuad(mesh, new Vector2(left, from), new Vector2(1f - cut * (1f - from), from),
                new Vector2(1f - cut * (1f - to), to), new Vector2(left, to), lower, lower, upper, upper);
        }

        /// <summary>Clips the band, glint and shade triangles to the frame's inner perimeter.</summary>
        private static void ClipTeamBand(VertexHelper mesh, Vector2[] perimeter, int count)
        {
            var triangles = new List<UIVertex>();
            mesh.GetUIVertexStream(triangles);
            mesh.Clear();
            var polygon = new List<UIVertex>(count + 3);
            var clipped = new List<UIVertex>(count + 3);
            for (int index = 0; index < triangles.Count; index += 3)
            {
                polygon.Clear();
                polygon.Add(triangles[index]);
                polygon.Add(triangles[index + 1]);
                polygon.Add(triangles[index + 2]);
                for (int edge = 0; edge < count && polygon.Count > 0; edge++)
                {
                    ClipBandEdge(polygon, clipped, perimeter[edge], perimeter[(edge + 1) % count]);
                    var previous = polygon;
                    polygon = clipped;
                    clipped = previous;
                }
                if (polygon.Count < 3)
                {
                    continue;
                }
                int first = mesh.currentVertCount;
                foreach (UIVertex vertex in polygon)
                {
                    mesh.AddVert(vertex);
                }
                for (int vertex = 1; vertex < polygon.Count - 1; vertex++)
                {
                    mesh.AddTriangle(first, first + vertex, first + vertex + 1);
                }
            }
        }

        /// <summary>Keeps vertices to the right of one clockwise edge and interpolates intersections.</summary>
        private static void ClipBandEdge(List<UIVertex> polygon, List<UIVertex> clipped, Vector2 from, Vector2 to)
        {
            clipped.Clear();
            Vector2 direction = to - from;
            Vector2 inward = new Vector2(direction.y, -direction.x);
            UIVertex previous = polygon[polygon.Count - 1];
            float previousDistance = Vector2.Dot((Vector2)previous.position - from, inward);
            foreach (UIVertex current in polygon)
            {
                float distance = Vector2.Dot((Vector2)current.position - from, inward);
                if ((previousDistance >= 0f) != (distance >= 0f))
                {
                    float fraction = previousDistance / (previousDistance - distance);
                    UIVertex intersect = previous;
                    intersect.position = Vector3.LerpUnclamped(previous.position, current.position, fraction);
                    intersect.color = Color32.Lerp(previous.color, current.color, fraction);
                    clipped.Add(intersect);
                }
                if (distance >= 0f)
                {
                    clipped.Add(current);
                }
                previous = current;
                previousDistance = distance;
            }
        }

        /// <summary>Softly darkens the letter area while keeping the band edges saturated.</summary>
        private void DrawTeamReadabilityShade(VertexHelper mesh)
        {
            Color tint = LobbyPalette.Panel;
            tint.a = 0.46f;
            float topOfShade = 0.74f;
            if (shape == Shape.TeamHeaderB)
            {
                tint.a = 0.59f;
                topOfShade = 0.83f;
            }
            Color clear = new Color(tint.r, tint.g, tint.b, 0f);
            AddShadeSpan(mesh, 0.15f, 0.30f, clear, tint, clear);
            AddShadeSpan(mesh, 0.30f, topOfShade, tint, tint, clear);
            AddShadeSpan(mesh, topOfShade, 0.91f, tint, clear, clear);
        }

        /// <summary>Extends a team text shade with a fade at both horizontal ends.</summary>
        private void AddShadeSpan(VertexHelper mesh, float from, float to, Color bottom, Color top, Color clear)
        {
            AddQuad(mesh, new Vector2(0.04f, from), new Vector2(0.19f, from),
                new Vector2(0.19f, to), new Vector2(0.04f, to), clear, bottom, top, clear);
            AddQuad(mesh, new Vector2(0.19f, from), new Vector2(0.76f, from),
                new Vector2(0.76f, to), new Vector2(0.19f, to), bottom, bottom, top, top);
            AddQuad(mesh, new Vector2(0.76f, from), new Vector2(0.92f, from),
                new Vector2(0.92f, to), new Vector2(0.76f, to), bottom, clear, clear, top);
        }

        /// <summary>Draws three nominal 12 px accents with a 27 degree slant.</summary>
        private void DrawPreparationSlashes(VertexHelper mesh)
        {
            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }
            float slant = Mathf.Tan(27f * Mathf.Deg2Rad) * rect.height / rect.width;
            float width = 12f / rect.width;
            float gap = 5f / rect.width;
            for (int index = 0; index < 3; index++)
            {
                float left = (width + gap) * index;
                Polygon(mesh, new Vector2(left, 0f), new Vector2(left + width, 0f),
                    new Vector2(left + width + slant, 1f), new Vector2(left + slant, 1f));
            }
        }

        /// <summary>Adds a quad expressed in the top-left design coordinate system.</summary>
        private void DesignQuad(VertexHelper mesh, Vector2 size, Color top, Color bottom,
            Vector2 first, Vector2 second, Vector2 third, Vector2 fourth)
        {
            Vector2 a = DesignPoint(first, size);
            Vector2 b = DesignPoint(second, size);
            Vector2 c = DesignPoint(third, size);
            Vector2 d = DesignPoint(fourth, size);
            AddQuad(mesh, a, b, c, d,
                Color.Lerp(bottom, top, a.y), Color.Lerp(bottom, top, b.y),
                Color.Lerp(bottom, top, c.y), Color.Lerp(bottom, top, d.y));
        }

        /// <summary>Converts a top-left design point to normalized glyph coordinates.</summary>
        private static Vector2 DesignPoint(Vector2 point, Vector2 size)
        {
            return new Vector2(point.x / size.x, 1f - point.y / size.y);
        }

        /// <summary>Adds a colored quad in normalized glyph coordinates.</summary>
        private void AddQuad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d,
            Color aColor, Color bColor, Color cColor, Color dColor)
        {
            Rect rect = GetPixelAdjustedRect();
            int first = mesh.currentVertCount;
            AddGlyphVertex(mesh, rect, a, aColor);
            AddGlyphVertex(mesh, rect, b, bColor);
            AddGlyphVertex(mesh, rect, c, cColor);
            AddGlyphVertex(mesh, rect, d, dColor);
            mesh.AddTriangle(first, first + 1, first + 2);
            mesh.AddTriangle(first, first + 2, first + 3);
        }

        /// <summary>Writes a vertex in rect space with the configured glyph tint.</summary>
        private void AddGlyphVertex(VertexHelper mesh, Rect rect, Vector2 point, Color tint)
        {
            mesh.AddVert(new Vector2(rect.xMin + point.x * rect.width, rect.yMin + point.y * rect.height),
                tint * color, Vector2.zero);
        }

        /// <summary>Draws one of the trident arrowheads.</summary>
        private void Prong(VertexHelper mesh, float center, float top)
        {
            Polygon(mesh, new Vector2(center - 0.12f, top - 0.19f),
                new Vector2(center + 0.12f, top - 0.19f), new Vector2(center, top));
        }

        /// <summary>Fills the dedicated vacancy pictogram box with a head and shoulders.</summary>
        private void DrawVacantPerson(VertexHelper mesh)
        {
            Disc(mesh, 0.5f, 0.72f, 0.22f);
            Polygon(mesh, new Vector2(0.04f, 0.06f), new Vector2(0.96f, 0.06f),
                new Vector2(0.91f, 0.24f), new Vector2(0.77f, 0.41f),
                new Vector2(0.62f, 0.47f), new Vector2(0.38f, 0.47f),
                new Vector2(0.23f, 0.41f), new Vector2(0.09f, 0.24f));
        }

        /// <summary>Draws a compact person with a circular head and faceted shoulders.</summary>
        private void Person(VertexHelper mesh, float center, float scale)
        {
            Disc(mesh, center, 0.57f + 0.14f * scale, 0.15f * scale);
            Polygon(mesh, new Vector2(center - 0.25f * scale, 0.16f),
                new Vector2(center + 0.25f * scale, 0.16f), new Vector2(center + 0.22f * scale, 0.42f),
                new Vector2(center + 0.12f * scale, 0.54f), new Vector2(center - 0.12f * scale, 0.54f),
                new Vector2(center - 0.22f * scale, 0.42f));
        }

        /// <summary>Draws a circular status frame.</summary>
        private void Ring(VertexHelper mesh)
        {
            float radius = 0.37f;
            if (strokeWidth > 0f)
            {
                radius = 0.48f - GetNormalizedStroke() * 0.5f;
            }
            Arc(mesh, 0.50f, 0.50f, radius, 0, 360, 0.075f);
        }

        /// <summary>Tessellates a circular outline or partial arc.</summary>
        private void Arc(VertexHelper mesh, float x, float y, float radius, float start, float end, float width, bool respectStroke = true)
        {
            if (respectStroke && strokeWidth > 0f)
            {
                width = GetNormalizedStroke();
            }
            Vector2 pivot = new Vector2(x, y);
            for (int index = 0; index < 24; index++)
            {
                Vector2 a = Direction(Mathf.Lerp(start, end, index / 24f));
                Vector2 b = Direction(Mathf.Lerp(start, end, (index + 1) / 24f));
                float inner = radius - width * 0.5f;
                float outer = radius + width * 0.5f;
                Polygon(mesh, pivot + a * inner, pivot + a * outer, pivot + b * outer, pivot + b * inner);
            }
        }

        /// <summary>Draws a filled circular mark.</summary>
        private void Disc(VertexHelper mesh, float x, float y, float radius)
        {
            Arc(mesh, x, y, radius * 0.5f, 0, 360, radius, false);
        }

        /// <summary>Converts degrees into a unit direction.</summary>
        private static Vector2 Direction(float degrees)
        {
            float angle = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }

        /// <summary>Draws a thick line between normalized points.</summary>
        private void Line(VertexHelper mesh, float x1, float y1, float x2, float y2)
        {
            Vector2 a = new Vector2(x1, y1);
            Vector2 b = new Vector2(x2, y2);
            Vector2 d = (b - a).normalized;
            Vector2 n = new Vector2(-d.y, d.x) * 0.04f;
            if (strokeWidth > 0f)
            {
                Vector2 size = GetPixelAdjustedRect().size;
                if (size.x <= 0f || size.y <= 0f)
                {
                    return;
                }
                d = Vector2.Scale(b - a, size).normalized;
                Vector2 pixels = new Vector2(-d.y, d.x) * (strokeWidth * 0.5f);
                n = new Vector2(pixels.x / size.x, pixels.y / size.y);
            }
            Polygon(mesh, a - n, a + n, b + n, b - n);
        }

        /// <summary>Converts the configured line stroke to units relative to the shorter side.</summary>
        private float GetNormalizedStroke()
        {
            Rect rect = GetPixelAdjustedRect();
            return Mathf.Clamp(strokeWidth / Mathf.Max(1f, Mathf.Min(rect.width, rect.height)), 0f, 0.40f);
        }

        /// <summary>Draws a joined triangle outline with the configured physical stroke.</summary>
        private void DrawPlayOutline(VertexHelper mesh)
        {
            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }
            Vector2 size = rect.size;
            Vector2 a = Vector2.Scale(new Vector2(0.18f, 0.08f), size);
            Vector2 b = Vector2.Scale(new Vector2(0.18f, 0.92f), size);
            Vector2 c = Vector2.Scale(new Vector2(0.86f, 0.5f), size);
            Vector2 ai = InsideCorner(c, a, b);
            Vector2 bi = InsideCorner(a, b, c);
            Vector2 ci = InsideCorner(b, c, a);
            Vector2 inv = new Vector2(1f / size.x, 1f / size.y);
            Polygon(mesh, Vector2.Scale(a, inv), Vector2.Scale(b, inv), Vector2.Scale(bi, inv), Vector2.Scale(ai, inv));
            Polygon(mesh, Vector2.Scale(b, inv), Vector2.Scale(c, inv), Vector2.Scale(ci, inv), Vector2.Scale(bi, inv));
            Polygon(mesh, Vector2.Scale(c, inv), Vector2.Scale(a, inv), Vector2.Scale(ai, inv), Vector2.Scale(ci, inv));
        }

        /// <summary>Moves a clockwise outline corner inward along its miter.</summary>
        private Vector2 InsideCorner(Vector2 previous, Vector2 corner, Vector2 next)
        {
            Vector2 incoming = (corner - previous).normalized;
            Vector2 outgoing = (next - corner).normalized;
            Vector2 first = new Vector2(incoming.y, -incoming.x);
            Vector2 second = new Vector2(outgoing.y, -outgoing.x);
            return corner + (first + second) * (strokeWidth / Mathf.Max(0.01f, 1f + Vector2.Dot(first, second)));
        }

        /// <summary>Adds a convex polygon to the current UI mesh.</summary>
        private void Polygon(VertexHelper mesh, params Vector2[] points)
        {
            Polygon(mesh, Color.white, points);
        }

        /// <summary>Adds a convex polygon with a vertically shaded fill.</summary>
        private void Polygon(VertexHelper mesh, Color bottomTint, params Vector2[] points)
        {
            Rect rect = GetPixelAdjustedRect();
            int first = mesh.currentVertCount;
            foreach (Vector2 point in points)
            {
                mesh.AddVert(new Vector3(rect.xMin + point.x * rect.width, rect.yMin + point.y * rect.height),
                    Color.Lerp(color * bottomTint, color, point.y), Vector2.zero);
            }
            for (int index = 1; index < points.Length - 1; index++)
            {
                mesh.AddTriangle(first, first + index, first + index + 1);
            }
        }
    }
}
