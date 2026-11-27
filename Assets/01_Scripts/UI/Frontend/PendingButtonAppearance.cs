using UnityEngine;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Applies the muted appearance of an unavailable frontend action while an operation runs.</summary>
    internal sealed class PendingButtonAppearance
    {
        private readonly CanvasGroup composition;
        private readonly Graphic outline;
        private readonly Graphic glow;
        private readonly Color outlineColor;
        private readonly bool glowEnabled;

        /// <summary>Remembers the authored layers so the original treatment can be restored.</summary>
        internal PendingButtonAppearance(Button button)
        {
            composition = button.gameObject.AddComponent<CanvasGroup>();
            outline = button.targetGraphic;
            if (outline != null)
            {
                outlineColor = outline.color;
            }
            Transform glowNode = button.transform.Find("Glow");
            if (glowNode != null && glowNode.TryGetComponent(out glow))
            {
                glowEnabled = glow.enabled;
            }
        }

        /// <summary>Mutes the outline and removes the separate glow while preserving readable content.</summary>
        internal void SetBlocked(bool blocked)
        {
            composition.alpha = 1f;
            if (outline != null)
            {
                outline.color = outlineColor;
            }
            if (glow != null)
            {
                glow.enabled = glowEnabled && !blocked;
            }
            if (blocked)
            {
                composition.alpha = 0.72f;
                if (outline != null)
                {
                    Color tint = LobbyPalette.DisabledEdge;
                    tint.a = outlineColor.a;
                    outline.color = tint;
                }
            }
        }
    }
}
