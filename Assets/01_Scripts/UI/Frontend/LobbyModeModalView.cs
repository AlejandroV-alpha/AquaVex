using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Renders the mode options and confines focus to the modal.</summary>
    public sealed class LobbyModeModalView : MonoBehaviour
    {
        [SerializeField] private FrontendModal navigation;
        [SerializeField] private Button[] cards;
        [SerializeField] private LobbyModePlate[] plates;
        [SerializeField] private TMP_Text[] badges;
        [SerializeField] private Button cancel;
        [SerializeField] private Button apply;
        [SerializeField] private Button close;
        [SerializeField] private TMP_Text feedback;
        [SerializeField] private LobbyModePlate applyPlate;
        [SerializeField] private Graphic applyIcon;
        [SerializeField] private TMP_Text applyLabel;

        internal Button[] Cards { get { return cards; } }
        internal Button Cancel { get { return cancel; } }
        internal Button Apply { get { return apply; } }
        internal Button Close { get { return close; } }

        /// <summary>Draws current, selected and incompatible states on the same card.</summary>
        internal void ShowCard(int mode, bool current, bool selected, bool available, bool busy)
        {
            int index = mode - 1;
            cards[index].interactable = available && !busy;
            string badge = string.Empty;
            if (current)
            {
                badge = "ACTUAL";
            }
            if (!available)
            {
                badge = "INCOMPATIBLE";
            }
            plates[index].SetState(selected, !available);
            badges[index].text = badge;
            float opacity = 1f;
            if (!available)
            {
                opacity = 0.76f;
            }
            foreach (Graphic child in plates[index].GetComponentsInChildren<Graphic>(true))
            {
                if (child != plates[index])
                {
                    child.canvasRenderer.SetAlpha(opacity);
                }
            }
        }

        /// <summary>Updates confirmation, dismissal and contextual feedback.</summary>
        internal void ShowActions(bool canApply, bool busy, string message, GameObject previousFocus)
        {
            apply.interactable = canApply && !busy;
            applyPlate.SetState(false, !apply.interactable);
            applyIcon.color = LobbyPalette.Cyan;
            applyLabel.color = LobbyPalette.Text;
            if (!apply.interactable)
            {
                applyIcon.color = LobbyPalette.DisabledEdge;
                applyLabel.color = LobbyPalette.SecondaryText;
            }
            cancel.interactable = !busy;
            close.interactable = !busy;
            feedback.text = message;
            if (!busy && !HasModalFocus())
            {
                navigation.MoveFocusFrom(previousFocus, false);
            }
        }

        /// <summary>Focuses the authoritative mode independently of the pending selection.</summary>
        internal void FocusMode(int mode)
        {
            cards[mode - 1].Select();
        }

        /// <summary>Moves keyboard focus within the authored sequence.</summary>
        internal void MoveFocus(bool backwards)
        {
            navigation.MoveFocus(backwards);
        }

        /// <summary>Checks whether the current selection is still an eligible modal control.</summary>
        private bool HasModalFocus()
        {
            EventSystem events = EventSystem.current;
            if (events == null || events.currentSelectedGameObject == null)
            {
                return false;
            }
            GameObject target = events.currentSelectedGameObject;
            return target.transform.IsChildOf(transform) && target.TryGetComponent(out Selectable item) &&
                item.IsActive() && item.IsInteractable();
        }
    }
}
