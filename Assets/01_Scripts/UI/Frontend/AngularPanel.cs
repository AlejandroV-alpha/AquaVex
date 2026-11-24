using UnityEngine;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Draws a scalable angular plate with a fixed-width edge.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class AngularPanel : MaskableGraphic
    {
        public enum OutlineShape
        {
            Chamfered,
            Hexagon,
            SlantedTitle
        }

        [SerializeField] private Color edgeColor = Color.cyan;
        [SerializeField] private float corner = 20f;
        [SerializeField, Range(0f, 1f)] private float glowStrength = 0.45f;
        [SerializeField, Range(0.4f, 1f)] private float trimScale = 1f;
        [SerializeField, Range(0.3f, 1f)] private float haloScale = 1f;
        [SerializeField] private OutlineShape outlineShape;
        [SerializeField, Range(0.1f, 0.65f)] private float cutRatio = 0.38f;
        [SerializeField] private bool fineTrim;

        private const float BorderInset = 2f;
        private readonly Vector2[] outline = new Vector2[8];
        private readonly Vector2[] insetDirections = new Vector2[8];

        public Color EdgeColor
        {
            get
            {
                return edgeColor;
            }
            set
            {
                edgeColor = value;
                SetVerticesDirty();
            }
        }

        public float GlowStrength
        {
            get
            {
                return glowStrength;
            }
            set
            {
                glowStrength = Mathf.Clamp01(value);
                SetVerticesDirty();
            }
        }

        /// <summary>Enables the vertex helper mesh path.</summary>
        public AngularPanel()
        {
            useLegacyMeshGeneration = false;
        }

        /// <summary>Sets the outline profile and enables thin trim with a soft halo.</summary>
        public void ConfigureOutline(OutlineShape profile, float ratio = 0.38f)
        {
            outlineShape = profile;
            cutRatio = Mathf.Clamp(ratio, 0.1f, 0.65f);
            fineTrim = true;
            SetVerticesDirty();
        }

        /// <summary>Draws the outer edge and inset fill.</summary>
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = GetPixelAdjustedRect();
            if (fineTrim || outlineShape != OutlineShape.Chamfered)
            {
                DrawFinePlate(mesh, rect);
                return;
            }
            if (glowStrength > 0f)
            {
                AddGlow(mesh, rect, 10f, 0.10f);
                AddGlow(mesh, rect, 6f, 0.16f);
                AddGlow(mesh, rect, 3f, 0.24f);
            }

            Color upperEdge = Color.Lerp(edgeColor, Color.white, glowStrength * 0.63f);
            AddPlate(mesh, rect, upperEdge, edgeColor * new Color(0.60f, 0.77f, 0.87f, 1f), corner);
            Rect bevel = Inset(rect, 2f * trimScale);
            Color bevelTint = Color.Lerp(color, edgeColor, 0.34f);
            AddPlate(mesh, bevel, bevelTint, color, corner - 1f);
            Rect fill = Inset(rect, 5f * trimScale);
            if (fill.width > 0f && fill.height > 0f)
            {
                Color top = Color.Lerp(color, edgeColor, 0.13f);
                Color bottom = color * new Color(0.69f, 0.78f, 0.91f, 1f);
                AddPlate(mesh, fill, top, bottom, corner - 2f);
            }
        }

        /// <summary>Builds the selected perimeter and draws its halo, border, reflection and fill.</summary>
        private void DrawFinePlate(VertexHelper mesh, Rect bounds)
        {
            if (bounds.width <= 6f || bounds.height <= 6f)
            {
                return;
            }

            int count = WriteOutline(bounds);
            SetInsetDirections(count);
            if (glowStrength > 0f)
            {
                Color clear = new Color(edgeColor.r, edgeColor.g, edgeColor.b, 0f);
                Color diffuse = WithScaledAlpha(edgeColor, 0.08f * glowStrength);
                Color near = WithScaledAlpha(edgeColor, 0.20f * glowStrength);
                AddRing(mesh, count, bounds, -9f * haloScale, -4f * haloScale, clear, clear, diffuse, diffuse);
                AddRing(mesh, count, bounds, -4f * haloScale, 0f, diffuse, diffuse, near, near);
            }

            Color litEdge = Color.Lerp(edgeColor, Color.white, glowStrength * 0.30f);
            Color topFill = Color.Lerp(color, Color.white, 0.035f);
            Color bottomFill = color * new Color(0.86f, 0.89f, 0.94f, 1f);
            Color reflection = Color.Lerp(topFill, litEdge, 0.38f);
            AddRing(mesh, count, bounds, 0f, BorderInset, litEdge, edgeColor, litEdge, edgeColor);
            AddRing(mesh, count, bounds, BorderInset, 3f, reflection, bottomFill, topFill, bottomFill);
            AddFace(mesh, count, bounds, 3f, topFill, bottomFill);
        }

        /// <summary>Copies the fine plate border's inner perimeter in local space.</summary>
        internal int CopyInnerBorder(Vector2[] destination)
        {
            int count = WriteOutline(GetPixelAdjustedRect());
            SetInsetDirections(count);
            for (int index = 0; index < count; index++)
            {
                destination[index] = outline[index] + insetDirections[index] * BorderInset;
            }
            return count;
        }

        /// <summary>Writes the primary vertices in clockwise order for the selected profile.</summary>
        private int WriteOutline(Rect bounds)
        {
            if (outlineShape == OutlineShape.Hexagon)
            {
                float tip = Mathf.Min(bounds.height * cutRatio, bounds.width * 0.49f);
                outline[0] = new Vector2(bounds.xMin + tip, bounds.yMin);
                outline[1] = new Vector2(bounds.xMin, bounds.center.y);
                outline[2] = new Vector2(bounds.xMin + tip, bounds.yMax);
                outline[3] = new Vector2(bounds.xMax - tip, bounds.yMax);
                outline[4] = new Vector2(bounds.xMax, bounds.center.y);
                outline[5] = new Vector2(bounds.xMax - tip, bounds.yMin);
                return 6;
            }
            if (outlineShape == OutlineShape.SlantedTitle)
            {
                float left = Mathf.Min(bounds.height * 0.55f, bounds.width * 0.45f);
                float right = Mathf.Min(bounds.height * 0.30f, bounds.width * 0.25f);
                outline[0] = new Vector2(bounds.xMin, bounds.yMin);
                outline[1] = new Vector2(bounds.xMin + left, bounds.yMax);
                outline[2] = new Vector2(bounds.xMax - right, bounds.yMax);
                outline[3] = new Vector2(bounds.xMax, bounds.center.y);
                outline[4] = new Vector2(bounds.xMax - right, bounds.yMin);
                return 5;
            }

            float cut = Mathf.Clamp(corner, 0.01f, Mathf.Min(bounds.width, bounds.height) * 0.5f - 0.01f);
            outline[0] = new Vector2(bounds.xMin + cut, bounds.yMin);
            outline[1] = new Vector2(bounds.xMin, bounds.yMin + cut);
            outline[2] = new Vector2(bounds.xMin, bounds.yMax - cut);
            outline[3] = new Vector2(bounds.xMin + cut, bounds.yMax);
            outline[4] = new Vector2(bounds.xMax - cut, bounds.yMax);
            outline[5] = new Vector2(bounds.xMax, bounds.yMax - cut);
            outline[6] = new Vector2(bounds.xMax, bounds.yMin + cut);
            outline[7] = new Vector2(bounds.xMax - cut, bounds.yMin);
            return 8;
        }

        /// <summary>Computes miter vectors so inset distances are measured perpendicular to each side.</summary>
        private void SetInsetDirections(int count)
        {
            for (int index = 0; index < count; index++)
            {
                Vector2 start = outline[index];
                Vector2 incoming = (start - outline[(index + count - 1) % count]).normalized;
                Vector2 outgoing = (outline[(index + 1) % count] - start).normalized;
                Vector2 firstNormal = new Vector2(incoming.y, -incoming.x);
                Vector2 secondNormal = new Vector2(outgoing.y, -outgoing.x);
                float denominator = Mathf.Max(0.01f, 1f + Vector2.Dot(firstNormal, secondNormal));
                insetDirections[index] = (firstNormal + secondNormal) / denominator;
            }
        }

        /// <summary>Adds a ring with independently colored inner and outer boundaries.</summary>
        private void AddRing(VertexHelper mesh, int count, Rect bounds, float outer, float inner,
            Color outerTop, Color outerBottom, Color innerTop, Color innerBottom)
        {
            int start = mesh.currentVertCount;
            for (int index = 0; index < count; index++)
            {
                AddOutlineVertex(mesh, index, bounds, outer, outerTop, outerBottom);
                AddOutlineVertex(mesh, index, bounds, inner, innerTop, innerBottom);
            }
            for (int index = 0; index < count; index++)
            {
                int a = start + index * 2;
                int b = start + ((index + 1) % count) * 2;
                mesh.AddTriangle(a, b, b + 1);
                mesh.AddTriangle(a, b + 1, a + 1);
            }
        }

        /// <summary>Adds the inset polygon surface as a triangle fan.</summary>
        private void AddFace(VertexHelper mesh, int count, Rect bounds, float inset, Color top, Color bottom)
        {
            int start = mesh.currentVertCount;
            for (int index = 0; index < count; index++)
            {
                AddOutlineVertex(mesh, index, bounds, inset, top, bottom);
            }
            for (int index = 1; index < count - 1; index++)
            {
                mesh.AddTriangle(start, start + index, start + index + 1);
            }
        }

        /// <summary>Writes one outline vertex with vertical color interpolation.</summary>
        private void AddOutlineVertex(VertexHelper mesh, int index, Rect bounds, float inset, Color top, Color bottom)
        {
            Vector2 offset = insetDirections[index] * inset;
            if (inset < 0f)
            {
                offset = Vector2.ClampMagnitude(offset, -inset + 1f);
            }
            Vector2 point = outline[index] + offset;
            float height = Mathf.InverseLerp(bounds.yMin, bounds.yMax, point.y);
            mesh.AddVert(point, Color.Lerp(bottom, top, height), Vector2.zero);
        }

        /// <summary>Scales only the alpha channel of a color.</summary>
        private static Color WithScaledAlpha(Color value, float multiplier)
        {
            value.a *= multiplier;
            return value;
        }

        /// <summary>Adds one translucent layer of the edge glow.</summary>
        private void AddGlow(VertexHelper mesh, Rect rect, float radius, float opacity)
        {
            radius *= haloScale;
            Color tint = edgeColor;
            tint.a *= opacity * glowStrength;
            AddPlate(mesh, Inset(rect, -radius), tint, tint, corner + radius * 0.54f);
        }

        /// <summary>Offsets all four edges by the same distance.</summary>
        private static Rect Inset(Rect rect, float distance)
        {
            return Rect.MinMaxRect(rect.xMin + distance, rect.yMin + distance, rect.xMax - distance, rect.yMax - distance);
        }

        /// <summary>Adds a chamfered plate with a vertical gradient.</summary>
        private static void AddPlate(VertexHelper mesh, Rect rect, Color top, Color bottom, float cut)
        {
            if (rect.width <= 0f || rect.height <= 0f)
            {
                return;
            }
            cut = Mathf.Clamp(cut, 0f, Mathf.Min(rect.width, rect.height) * 0.5f);
            int start = mesh.currentVertCount;
            float fraction = cut / rect.height;
            Color nearTop = Color.Lerp(top, bottom, fraction);
            Color nearBottom = Color.Lerp(bottom, top, fraction);
            mesh.AddVert(new Vector2(rect.xMin + cut, rect.yMin), bottom, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMin, rect.yMin + cut), nearBottom, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMin, rect.yMax - cut), nearTop, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMin + cut, rect.yMax), top, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax - cut, rect.yMax), top, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax, rect.yMax - cut), nearTop, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax, rect.yMin + cut), nearBottom, Vector2.zero);
            mesh.AddVert(new Vector2(rect.xMax - cut, rect.yMin), bottom, Vector2.zero);
            for (int index = 1; index < 7; index++)
            {
                mesh.AddTriangle(start, start + index, start + index + 1);
            }
        }
    }
}
