using UnityEngine;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Draws a scalable chamfered plate with a fixed-width edge.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class AngularPanel : MaskableGraphic
    {
        [SerializeField] private Color edgeColor = Color.cyan;
        [SerializeField] private float corner = 20f;
        [SerializeField, Range(0f, 1f)] private float glowStrength = 0.45f;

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

        /// <summary>Enables the vertex helper mesh path.</summary>
        public AngularPanel()
        {
            useLegacyMeshGeneration = false;
        }

        /// <summary>Draws the outer edge and inset fill.</summary>
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = GetPixelAdjustedRect();
            if (glowStrength > 0f)
            {
                AddGlow(mesh, rect, 10f, 0.10f);
                AddGlow(mesh, rect, 6f, 0.16f);
                AddGlow(mesh, rect, 3f, 0.24f);
            }

            Color upperEdge = Color.Lerp(edgeColor, Color.white, glowStrength * 0.63f);
            AddPlate(mesh, rect, upperEdge, edgeColor * new Color(0.60f, 0.77f, 0.87f, 1f), corner);
            Rect bevel = Inset(rect, 2f);
            Color bevelTint = Color.Lerp(color, edgeColor, 0.34f);
            AddPlate(mesh, bevel, bevelTint, color, corner - 1f);
            Rect fill = Inset(rect, 5f);
            if (fill.width > 0f && fill.height > 0f)
            {
                Color top = Color.Lerp(color, edgeColor, 0.13f);
                Color bottom = color * new Color(0.69f, 0.78f, 0.91f, 1f);
                AddPlate(mesh, fill, top, bottom, corner - 2f);
            }
        }

        /// <summary>Adds one translucent layer of the edge glow.</summary>
        private void AddGlow(VertexHelper mesh, Rect rect, float radius, float opacity)
        {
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
