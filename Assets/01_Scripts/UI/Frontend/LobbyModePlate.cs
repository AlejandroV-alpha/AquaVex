using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Draws the mode modal's clipped surfaces, trim and continuous halos.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LobbyModePlate : MaskableGraphic, ISelectHandler, IDeselectHandler
    {
        internal enum Part { Frame, Title, Card, Close, Information, Cancel, Apply, ExitFrame, ExitTitle, ExitCancel, ExitConfirm }

        [SerializeField] private Part part;

        private static readonly Color32 Steel = new Color32(11, 43, 67, 255);
        private static readonly Color32 Reflection = new Color32(168, 245, 255, 255);
        private static readonly Color32 Core = new Color32(196, 250, 255, 255);
        private static readonly Color32 CardEdge = new Color32(19, 188, 228, 255);
        private static readonly Color32 BlockedEdge = new Color32(100, 117, 136, 255);
        private static readonly Color32 CardTop = new Color32(8, 44, 69, 255);
        private static readonly Color32 CardMiddle = new Color32(6, 30, 49, 255);
        private static readonly Color32 CardBottom = new Color32(7, 28, 45, 255);
        private static readonly Color32 SelectedTop = new Color32(7, 80, 100, 255);
        private static readonly Color32 SelectedMiddle = new Color32(6, 50, 63, 255);
        private static readonly Color32 SelectedBottom = new Color32(7, 65, 76, 255);
        private static readonly Color32 BlockedTop = new Color32(36, 49, 67, 255);
        private static readonly Color32 BlockedBottom = new Color32(20, 31, 47, 255);
        private static readonly int[] ActiveHaloDistances = { 0, 2, 4, 7, 10 };
        private static readonly float[] ActiveHaloOpacities = { 0.45f, 0.35f, 0.20f, 0.08f, 0f };

        private readonly Vector2[] outline = new Vector2[8];
        private readonly Vector2[] inset = new Vector2[8];
        private readonly Vector2[] clipA = new Vector2[20];
        private readonly Vector2[] clipB = new Vector2[20];
        private Rect bounds;
        private int count;
        private bool selected;
        private bool blocked;
        private bool focused;

        /// <summary>Uses the vertex helper mesh path.</summary>
        public LobbyModePlate()
        {
            useLegacyMeshGeneration = false;
        }

        /// <summary>Shows the separate focus treatment without changing the selection.</summary>
        public void OnSelect(BaseEventData eventData)
        {
            focused = true;
            SetVerticesDirty();
        }

        /// <summary>Clears the focus treatment when input moves to another control.</summary>
        public void OnDeselect(BaseEventData eventData)
        {
            focused = false;
            SetVerticesDirty();
        }

        /// <summary>Clears transient focus when the modal is disabled.</summary>
        protected override void OnDisable()
        {
            focused = false;
            base.OnDisable();
        }

        /// <summary>Updates the visual state without changing the control's navigation or hit area.</summary>
        internal void SetState(bool highlighted, bool unavailable)
        {
            if (selected == highlighted && blocked == unavailable)
            {
                return;
            }
            selected = highlighted;
            blocked = unavailable;
            SetVerticesDirty();
        }

        /// <summary>Draws the palette and perimeter for the authored modal part.</summary>
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            bounds = GetPixelAdjustedRect();
            if (bounds.width < 48f || bounds.height < 48f)
            {
                return;
            }
            WriteOutline();
            switch (part)
            {
                case Part.Frame:
                    DrawFrame(mesh);
                    break;
                case Part.Card:
                    DrawCard(mesh);
                    break;
                case Part.Title:
                    DrawPlate(mesh, Steel, LobbyPalette.ModeModalNavy, LobbyPalette.Cyan, 2f, 8f, 0.18f, 0.07f, false);
                    break;
                case Part.Close:
                    DrawPlate(mesh, new Color32(8, 40, 60, 255), LobbyPalette.ModeModalNavy, LobbyPalette.Cyan, 2f, 5f, 0.18f, 0.06f, false);
                    break;
                case Part.Information:
                    DrawPlate(mesh, new Color32(25, 72, 112, 255), new Color32(16, 43, 71, 255),
                        new Color32(30, 94, 146, 255), 1f, 0f, 0f, 0f, false);
                    break;
                case Part.Cancel:
                    DrawSecondaryAction(mesh);
                    break;
                case Part.Apply:
                    DrawApply(mesh);
                    break;
                case Part.ExitFrame:
                    DrawExitFrame(mesh);
                    break;
                case Part.ExitTitle:
                    DrawPlate(mesh, Steel, LobbyPalette.ModeModalNavy, LobbyPalette.Cyan, 2f, 6f, 0.18f, 0.07f, false);
                    break;
                case Part.ExitCancel:
                    DrawSecondaryAction(mesh);
                    break;
                case Part.ExitConfirm:
                    DrawExitConfirm(mesh);
                    break;
            }
        }

        /// <summary>Draws the shared secondary action finish inside the authored silhouette.</summary>
        private void DrawSecondaryAction(VertexHelper mesh)
        {
            DrawPlate(mesh, new Color32(25, 69, 103, 255), new Color32(12, 41, 65, 255),
                new Color32(164, 216, 255, 255), 2f, 5f, 0.18f, 0.07f, false);
            float reflectionInset = outline[0].x + 13f;
            Reflect(mesh, reflectionInset, bounds.width - reflectionInset, 2f, new Color32(208, 233, 250, 255));
            if (focused && !blocked)
            {
                float focusInset = outline[0].x + 6f;
                Reflect(mesh, focusInset, bounds.width - focusInset, 5f, Core);
            }
        }

        /// <summary>Builds fixed design-space corner cuts and exact inset normals.</summary>
        private void WriteOutline()
        {
            float w = bounds.width;
            float h = bounds.height;
            if (part == Part.Title || part == Part.Cancel || part == Part.Apply || part == Part.Information ||
                part == Part.ExitCancel || part == Part.ExitConfirm)
            {
                float cut = 28f;
                if (part == Part.Information)
                {
                    cut = 24f;
                }
                else if (part == Part.ExitCancel || part == Part.ExitConfirm)
                {
                    cut = 30f;
                }
                count = 6;
                outline[0] = new Vector2(cut, 0f);
                outline[1] = new Vector2(w - cut, 0f);
                outline[2] = new Vector2(w, h * 0.5f);
                outline[3] = new Vector2(w - cut, h);
                outline[4] = new Vector2(cut, h);
                outline[5] = new Vector2(0f, h * 0.5f);
            }
            else
            {
                float cut = 22f;
                if (part == Part.Frame)
                {
                    cut = 34f;
                }
                else if (part == Part.Close)
                {
                    cut = 8f;
                }
                else if (part == Part.ExitFrame)
                {
                    cut = 32f;
                }
                else if (part == Part.ExitTitle)
                {
                    cut = 20f;
                }
                count = 8;
                outline[0] = new Vector2(cut, 0f);
                outline[1] = new Vector2(w - cut, 0f);
                outline[2] = new Vector2(w, cut);
                outline[3] = new Vector2(w, h - cut);
                outline[4] = new Vector2(w - cut, h);
                outline[5] = new Vector2(cut, h);
                outline[6] = new Vector2(0f, h - cut);
                outline[7] = new Vector2(0f, cut);
            }
            for (int i = 0; i < count; i++)
            {
                Vector2 before = (outline[i] - outline[(i + count - 1) % count]).normalized;
                Vector2 after = (outline[(i + 1) % count] - outline[i]).normalized;
                Vector2 normalA = new Vector2(-before.y, before.x);
                Vector2 normalB = new Vector2(-after.y, after.x);
                inset[i] = (normalA + normalB) / (1f + Vector2.Dot(normalA, normalB));
            }
        }

        /// <summary>Draws the exit frame and clips each accent against its own chamfers.</summary>
        private void DrawExitFrame(VertexHelper mesh)
        {
            float w = bounds.width;
            float h = bounds.height;
            Color body = new Color32(6, 29, 48, 255);
            Color orange = LobbyPalette.TeamB;
            DrawActiveHalo(mesh, LobbyPalette.Cyan);
            Ring(mesh, 0f, 2f, LobbyPalette.Cyan, LobbyPalette.Cyan);
            Ring(mesh, 2f, 3f, Core, Core);
            Face(mesh, 3f, body, body);
            Trim(mesh, orange, new Vector2(30, 1), new Vector2(71, 1), new Vector2(1, 85), new Vector2(1, 28));
            Trim(mesh, body, new Vector2(36, 15), new Vector2(48, 15), new Vector2(20, 49), new Vector2(15, 43));
            Trim(mesh, orange, new Vector2(670, 1), new Vector2(936, 1), new Vector2(915, 19), new Vector2(742, 19));
            Trim(mesh, orange, new Vector2(109, h - 14), new Vector2(299, h - 14), new Vector2(321, h), new Vector2(94, h));
            Trim(mesh, LobbyPalette.Cyan, new Vector2(315, h - 6), new Vector2(649, h - 6), new Vector2(649, h), new Vector2(315, h));
            Trim(mesh, orange, new Vector2(648, h - 19), new Vector2(w - 45, h - 19), new Vector2(w - 30, h), new Vector2(620, h));
            Trim(mesh, orange, new Vector2(850, h - 34), new Vector2(w - 37, h - 34), new Vector2(w - 15, h - 8), new Vector2(824, h - 8));
            Trim(mesh, orange, new Vector2(w - 42, h - 34), new Vector2(w, h - 76), new Vector2(w, h), new Vector2(w - 65, h));
            for (int i = 0; i < 4; i++)
            {
                float x = w - 155 + i * 27f;
                Trim(mesh, body, new Vector2(x, h - 26), new Vector2(x + 17f, h - 26),
                    new Vector2(x + 3f, h - 11), new Vector2(x - 14f, h - 11));
            }
        }

        /// <summary>Draws the destructive action using the existing radial falloff.</summary>
        private void DrawExitConfirm(VertexHelper mesh)
        {
            if (blocked)
            {
                DrawPlate(mesh, BlockedTop, BlockedBottom, BlockedEdge, 2f, 0f, 0f, 0f, false);
                return;
            }
            Color red = LobbyPalette.Destructive;
            Color highlight = new Color32(255, 208, 209, 255);
            DrawActiveHalo(mesh, red);
            Ring(mesh, 0f, 3f, red, red);
            Ring(mesh, 3f, 4f, highlight, highlight);
            Face(mesh, 4f, new Color32(100, 28, 39, 255), new Color32(49, 14, 24, 255));
            if (focused)
            {
                Reflect(mesh, 36f, bounds.width - 36f, 6f, highlight);
            }
        }

        /// <summary>Composes the two inset frame faces and joins the accents to the perimeter.</summary>
        private void DrawFrame(VertexHelper mesh)
        {
            float w = bounds.width;
            float h = bounds.height;
            DrawHalo(mesh, LobbyPalette.Cyan, 9f, 0.20f, 0.08f);
            Ring(mesh, 0f, 2f, LobbyPalette.Cyan, LobbyPalette.Cyan);
            Ring(mesh, 2f, 5f, Steel, Steel);
            Face(mesh, 5f, LobbyPalette.ModeModalNavy, LobbyPalette.ModeModalNavy);

            Color blue = LobbyPalette.TeamABand;
            Color orange = LobbyPalette.TeamB;
            Color darkBlue = new Color32(24, 83, 140, 255);
            Trim(mesh, blue, new Vector2(300, 1), new Vector2(920, 1), new Vector2(880, 6), new Vector2(316, 10));
            Trim(mesh, orange, new Vector2(744, 1), new Vector2(1132, 1), new Vector2(1118, 10), new Vector2(755, 10));
            Trim(mesh, orange, new Vector2(855, 8), new Vector2(1122, 8), new Vector2(1113, 14), new Vector2(870, 14));

            Trim(mesh, orange, new Vector2(32, 1), new Vector2(62, 1), new Vector2(1, 85), new Vector2(1, 30));
            Trim(mesh, LobbyPalette.ModeModalNavy, new Vector2(33, 15), new Vector2(42, 15), new Vector2(23, 43), new Vector2(15, 43));

            Trim(mesh, blue, new Vector2(0, h - 35), new Vector2(56, h - 12), new Vector2(122, h - 1), new Vector2(30, h - 1));
            Trim(mesh, orange, new Vector2(85, h - 12), new Vector2(322, h - 12), new Vector2(309, h - 1), new Vector2(105, h - 1));
            Trim(mesh, darkBlue, new Vector2(321, h - 12), new Vector2(w - 437, h - 13), new Vector2(w - 359, h - 1), new Vector2(309, h - 1));
            Trim(mesh, orange, new Vector2(w - 465, h - 13), new Vector2(w - 320, h - 13), new Vector2(w - 268, h - 1), new Vector2(w - 465, h - 1));
            Trim(mesh, orange, new Vector2(w - 440, h - 21), new Vector2(w - 63, h - 21), new Vector2(w - 30, h - 1), new Vector2(w - 465, h - 9));
            Trim(mesh, orange, new Vector2(w - 70, h - 21), new Vector2(w, h - 41), new Vector2(w, h - 1), new Vector2(w - 100, h - 1));
            for (int index = 0; index < 6; index++)
            {
                float x = w - 198 + index * 24f;
                Trim(mesh, LobbyPalette.ModeModalNavy, new Vector2(x, h - 17), new Vector2(x + 15f, h - 17),
                    new Vector2(x + 7f, h - 8), new Vector2(x - 8f, h - 8));
            }
            Reflect(mesh, 98f, 303f, 2f, Reflection);
            Reflect(mesh, w - 142f, w - 42f, 2f, Reflection);
        }

        /// <summary>Draws three clipped faces with a separate selected edge and highlight.</summary>
        private void DrawCard(VertexHelper mesh)
        {
            Color edge = CardEdge;
            Color top = CardTop;
            Color middle = CardMiddle;
            Color bottom = CardBottom;
            float depth = 2f;
            if (blocked)
            {
                edge = BlockedEdge;
                top = BlockedTop;
                middle = BlockedBottom;
                bottom = BlockedTop;
            }
            else if (selected)
            {
                edge = LobbyPalette.Cyan;
                top = SelectedTop;
                middle = SelectedMiddle;
                bottom = SelectedBottom;
                depth = 4f;
                DrawActiveHalo(mesh, LobbyPalette.Cyan);
            }
            if (selected && !blocked)
            {
                Ring(mesh, 0f, 3f, edge, edge);
                Ring(mesh, 3f, 4f, Core, Core);
            }
            else
            {
                Ring(mesh, 0f, depth, edge, edge);
            }
            Face(mesh, depth, top, bottom);
            Band(mesh, depth, depth, 80f, top, Color.Lerp(top, middle, 0.18f));
            Band(mesh, depth, 80f, 192f, middle, middle);
            Band(mesh, depth, 192f, bounds.height - depth, bottom, Color.Lerp(bottom, LobbyPalette.ModeModalNavy, 0.18f));
            Band(mesh, depth, 192f, 193f, Alpha(edge, 0.20f), Alpha(edge, 0.20f));
            if (!blocked)
            {
                Reflect(mesh, 33f, bounds.width - 33f, depth, Reflection);
                if (focused)
                {
                    Reflect(mesh, 36f, 107f, 8f, Core);
                    Reflect(mesh, bounds.width - 107f, bounds.width - 36f, 8f, Core);
                }
            }
        }

        /// <summary>Draws primary action chrome or a matte disabled surface at the same size.</summary>
        private void DrawApply(VertexHelper mesh)
        {
            if (blocked)
            {
                DrawPlate(mesh, BlockedTop, BlockedBottom, BlockedEdge, 2f, 0f, 0f, 0f, false);
                return;
            }
            DrawPlate(mesh, new Color32(11, 77, 97, 255), new Color32(7, 45, 66, 255),
                LobbyPalette.Cyan, 3f, 0f, 0f, 0f, true);
        }

        /// <summary>Composes a single angular plate with a clipped gradient face.</summary>
        private void DrawPlate(VertexHelper mesh, Color top, Color bottom, Color edge, float depth,
            float halo, float near, float far, bool core)
        {
            if (core)
            {
                DrawActiveHalo(mesh, LobbyPalette.Cyan);
            }
            else if (halo > 0f)
            {
                DrawHalo(mesh, edge, halo, near, far);
            }
            Ring(mesh, 0f, depth, edge, edge);
            Face(mesh, depth, top, bottom);
            if (core)
            {
                Ring(mesh, 3f, 4f, Core, Core);
            }
            if (!blocked && part != Part.Information)
            {
                Reflect(mesh, 30f, bounds.width - 30f, depth, Reflection);
            }
        }

        /// <summary>Samples a continuous falloff along the same perimeter as the active border.</summary>
        private void DrawActiveHalo(VertexHelper mesh, Color edge)
        {
            Color inside = Alpha(edge, ActiveHaloOpacities[0]);
            for (int segment = 1; segment < ActiveHaloDistances.Length; segment++)
            {
                int start = ActiveHaloDistances[segment - 1];
                int end = ActiveHaloDistances[segment];
                for (int distance = start + 1; distance <= end; distance++)
                {
                    float fraction = (float)(distance - start) / (end - start);
                    float opacity = Mathf.SmoothStep(ActiveHaloOpacities[segment - 1], ActiveHaloOpacities[segment], fraction);
                    Color outside = Alpha(edge, opacity);
                    Ring(mesh, -distance, 1f - distance, outside, inside);
                    inside = outside;
                }
            }
        }

        /// <summary>Interpolates halo opacity between adjacent rings without rigid outlines.</summary>
        private void DrawHalo(VertexHelper mesh, Color edge, float length, float near, float far)
        {
            float step = Mathf.Min(4f, length * 0.65f);
            Ring(mesh, -length, -step, Alpha(edge, 0f), Alpha(edge, far));
            Ring(mesh, -step, 0f, Alpha(edge, far), Alpha(edge, near));
        }

        /// <summary>Draws a one-pixel highlight with soft ends on a straight edge.</summary>
        private void Reflect(VertexHelper mesh, float left, float right, float y, Color reflection)
        {
            if (right <= left)
            {
                return;
            }
            float center = (left + right) * 0.5f;
            Color soft = Alpha(reflection, 0f);
            Color lit = Alpha(reflection, 0.75f);
            Quad(mesh, new Vector2(left, y), new Vector2(center, y), new Vector2(center, y + 1f),
                new Vector2(left, y + 1f), soft, lit, lit, soft);
            Quad(mesh, new Vector2(center, y), new Vector2(right, y), new Vector2(right, y + 1f),
                new Vector2(center, y + 1f), lit, soft, soft, lit);
        }

        /// <summary>Fills the inset polygon with an interpolated vertical gradient.</summary>
        private void Face(VertexHelper mesh, float depth, Color top, Color bottom)
        {
            int start = mesh.currentVertCount;
            for (int i = 0; i < count; i++)
            {
                Vector2 point = outline[i] + inset[i] * depth;
                Add(mesh, point, Color.Lerp(top, bottom, point.y / bounds.height));
            }
            for (int i = 1; i < count - 1; i++)
            {
                mesh.AddTriangle(start, start + i, start + i + 1);
            }
        }

        /// <summary>Draws a continuous strip between corresponding inset contours.</summary>
        private void Ring(VertexHelper mesh, float outer, float inner, Color outside, Color inside)
        {
            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                Quad(mesh, outline[i] + inset[i] * outer, outline[next] + inset[next] * outer,
                    outline[next] + inset[next] * inner, outline[i] + inset[i] * inner,
                    outside, outside, inside, inside);
            }
        }

        /// <summary>Clips a colored band to the same inner perimeter as the face.</summary>
        private void Band(VertexHelper mesh, float depth, float top, float bottom, Color upper, Color lower)
        {
            float w = bounds.width;
            Clip(mesh, depth, new Vector2(0f, top), new Vector2(w, top), new Vector2(w, bottom),
                new Vector2(0f, bottom), upper, lower, top, bottom);
        }

        /// <summary>Clips a structural accent inside the continuous outer edge.</summary>
        private void Trim(VertexHelper mesh, Color tint, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            Clip(mesh, 2f, a, b, c, d, tint, tint, 0f, bounds.height);
        }

        /// <summary>Intersects a quad with each half plane of the inset outline.</summary>
        private void Clip(VertexHelper mesh, float depth, Vector2 a, Vector2 b, Vector2 c, Vector2 d,
            Color upper, Color lower, float top, float bottom)
        {
            Vector2[] source = clipA;
            Vector2[] target = clipB;
            source[0] = a;
            source[1] = b;
            source[2] = c;
            source[3] = d;
            int length = 4;
            for (int edge = 0; edge < count && length > 0; edge++)
            {
                int next = (edge + 1) % count;
                Vector2 origin = outline[edge] + inset[edge] * depth;
                Vector2 direction = outline[next] + inset[next] * depth - origin;
                int written = 0;
                Vector2 previous = source[length - 1];
                float previousDistance = Side(direction, previous - origin);
                for (int i = 0; i < length; i++)
                {
                    Vector2 current = source[i];
                    float distance = Side(direction, current - origin);
                    if ((distance >= 0f) != (previousDistance >= 0f))
                    {
                        target[written++] = Vector2.Lerp(previous, current, previousDistance / (previousDistance - distance));
                    }
                    if (distance >= 0f)
                    {
                        target[written++] = current;
                    }
                    previous = current;
                    previousDistance = distance;
                }
                Vector2[] swap = source;
                source = target;
                target = swap;
                length = written;
            }
            int start = mesh.currentVertCount;
            for (int i = 0; i < length; i++)
            {
                Color tint = Color.Lerp(upper, lower, Mathf.InverseLerp(top, bottom, source[i].y));
                Add(mesh, source[i], tint);
            }
            for (int i = 1; i < length - 1; i++)
            {
                mesh.AddTriangle(start, start + i, start + i + 1);
            }
        }

        /// <summary>Returns the signed side of an edge in top-left design coordinates.</summary>
        private static float Side(Vector2 edge, Vector2 point)
        {
            return edge.x * point.y - edge.y * point.x;
        }

        /// <summary>Adds a quad with independently tinted vertices.</summary>
        private void Quad(VertexHelper mesh, Vector2 a, Vector2 b, Vector2 c, Vector2 d,
            Color first, Color second, Color third, Color fourth)
        {
            int start = mesh.currentVertCount;
            Add(mesh, a, first);
            Add(mesh, b, second);
            Add(mesh, c, third);
            Add(mesh, d, fourth);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }

        /// <summary>Converts design coordinates into the current uGUI rectangle.</summary>
        private void Add(VertexHelper mesh, Vector2 point, Color tint)
        {
            mesh.AddVert(new Vector3(bounds.xMin + point.x, bounds.yMax - point.y), tint, Vector2.zero);
        }

        /// <summary>Returns a tint with the requested opacity.</summary>
        private static Color Alpha(Color tint, float opacity)
        {
            tint.a = opacity;
            return tint;
        }
    }
}
