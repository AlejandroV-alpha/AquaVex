using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Keeps keyboard focus within a modal's controls.</summary>
    public sealed class FrontendModal : MonoBehaviour
    {
        [SerializeField] private Selectable[] focusOrder;

        private TMP_InputField codeInput;
        private bool inputCanceled;

        public bool CanDismiss { get; set; } = true;

        /// <summary>Watches the initial text field for its native Escape event.</summary>
        private void OnEnable()
        {
            inputCanceled = false;
            if (focusOrder.Length > 0)
            {
                codeInput = focusOrder[0] as TMP_InputField;
                if (codeInput != null)
                {
                    codeInput.onEndEdit.AddListener(OnInputEnded);
                }
            }
        }

        /// <summary>Releases the text field event when the modal closes.</summary>
        private void OnDisable()
        {
            if (codeInput != null)
            {
                codeInput.onEndEdit.RemoveListener(OnInputEnded);
            }
        }

        /// <summary>Records Escape separately from normal submission or focus changes.</summary>
        private void OnInputEnded(string value)
        {
            inputCanceled = codeInput.wasCanceled;
        }

        /// <summary>Consumes the Escape event reported by the input field.</summary>
        public bool ConsumeInputCancellation()
        {
            bool canceled = inputCanceled;
            inputCanceled = false;
            return canceled;
        }

        /// <summary>Focuses the first available control.</summary>
        public void FocusFirst()
        {
            MoveFocus(false);
        }

        /// <summary>Moves focus to the next available control and wraps at either end.</summary>
        public void MoveFocus(bool backwards)
        {
            EventSystem events = EventSystem.current;
            if (events == null)
            {
                return;
            }
            MoveFocusFrom(events.currentSelectedGameObject, backwards);
        }

        /// <summary>Continues traversal from a control that may have just become disabled.</summary>
        internal void MoveFocusFrom(GameObject previous, bool backwards)
        {
            int direction = 1;
            int index = -1;
            if (backwards)
            {
                direction = -1;
                index = 0;
            }
            for (int i = 0; i < focusOrder.Length; i++)
            {
                if (focusOrder[i].gameObject == previous)
                {
                    index = i;
                    break;
                }
            }
            for (int i = 0; i < focusOrder.Length; i++)
            {
                index = (index + direction + focusOrder.Length) % focusOrder.Length;
                Selectable candidate = focusOrder[index];
                if (candidate.IsActive() && candidate.IsInteractable())
                {
                    candidate.Select();
                    return;
                }
            }
        }
    }
}
