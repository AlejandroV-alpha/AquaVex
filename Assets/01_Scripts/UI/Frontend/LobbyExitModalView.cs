using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Presents the role-specific confirmation and its operation state.</summary>
    public sealed class LobbyExitModalView : MonoBehaviour
    {
        [SerializeField] private FrontendModal navigation;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text question;
        [SerializeField] private TMP_Text description;
        [SerializeField] private TMP_Text action;
        [SerializeField] private TMP_Text error;
        [SerializeField] private Image errorIcon;
        [SerializeField] private LobbyModePlate confirmPlate;
        [SerializeField] private RectTransform confirmIcon;
        [SerializeField] private Image confirmGlyph;
        [SerializeField] private Sprite powerIcon;
        [SerializeField] private Sprite leaveIcon;
        [SerializeField] private Button cancel;
        [SerializeField] private Button confirm;
        [SerializeField] private Button close;

        internal Button Cancel { get { return cancel; } }
        internal Button Confirm { get { return confirm; } }
        internal Button Close { get { return close; } }

        /// <summary>Applies the approved text for the current role.</summary>
        internal void ShowRole(bool host)
        {
            title.text = "SALIR DE LA SALA";
            question.text = "¿Seguro que quieres salir de la sala?";
            description.text = "Saldrás de esta sala y volverás al menú principal.";
            description.fontSize = 31f;
            description.characterSpacing = -4f;
            if (host)
            {
                title.text = "CERRAR LA SALA";
                question.text = "¿Seguro que quieres cerrar la sala?";
                description.text = "Eres el anfitrión. Si sales, la sala se cerrará para todos los jugadores.";
                description.fontSize = 29f;
                description.characterSpacing = -8.7f;
            }
            error.text = string.Empty;
            errorIcon.enabled = false;
            ShowClosing(host, false);
        }

        /// <summary>Gates every control and centers the current action label and icon.</summary>
        internal void ShowClosing(bool host, bool closing)
        {
            cancel.interactable = !closing;
            confirm.interactable = !closing;
            close.interactable = !closing;
            navigation.CanDismiss = !closing;
            confirmPlate.SetState(false, closing);
            action.color = LobbyPalette.Text;
            action.fontSize = 49f;
            confirmGlyph.color = LobbyPalette.Destructive;
            confirmGlyph.sprite = leaveIcon;
            action.text = "SALIR";
            if (host)
            {
                confirmGlyph.sprite = powerIcon;
                action.text = "CERRAR SALA";
            }
            if (closing)
            {
                error.text = string.Empty;
                errorIcon.enabled = false;
                action.color = LobbyPalette.SecondaryText;
                action.fontSize = 43f;
                confirmGlyph.color = LobbyPalette.DisabledEdge;
                action.text = "SALIENDO...";
                if (host)
                {
                    action.text = "CERRANDO SALA...";
                }
            }
            CenterAction();
        }

        /// <summary>Shows a recoverable local error while preserving the confirmation.</summary>
        internal void ShowFailure()
        {
            error.text = "No se pudo salir de la sala. Inténtalo de nuevo.";
            errorIcon.enabled = true;
            FocusCancel();
        }

        /// <summary>Starts keyboard interaction on the safe action.</summary>
        internal void FocusCancel()
        {
            cancel.Select();
        }

        /// <summary>Moves within the existing modal focus order.</summary>
        internal void MoveFocus(bool backwards)
        {
            navigation.MoveFocus(backwards);
        }

        /// <summary>Centers the complete action using the bounds of the rendered glyphs.</summary>
        private void CenterAction()
        {
            const float gap = 23f;
            action.ForceMeshUpdate(true);
            Bounds glyphs = action.textBounds;
            float iconWidth = confirmIcon.rect.width;
            float buttonWidth = ((RectTransform)confirm.transform).rect.width;
            float opaqueLeft = 10f;
            float opaqueWidth = 109f;
            if (confirmGlyph.sprite == powerIcon)
            {
                opaqueLeft = 18f;
                opaqueWidth = 92f;
            }
            float scale = iconWidth / 128f;
            float start = (buttonWidth - opaqueWidth * scale - gap - glyphs.size.x) * 0.5f;
            float labelX = start + opaqueWidth * scale + gap - (glyphs.min.x - action.rectTransform.rect.xMin);
            start -= opaqueLeft * scale;
            confirmIcon.anchoredPosition = new Vector2(start, confirmIcon.anchoredPosition.y);
            action.rectTransform.anchoredPosition = new Vector2(labelX, action.rectTransform.anchoredPosition.y);
        }
    }
}
