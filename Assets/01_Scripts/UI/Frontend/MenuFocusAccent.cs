using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Shows an interior reflection when the authored menu action has focus.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class MenuFocusAccent : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerDownHandler
    {
        private Button button;
        private Image reflection;

        /// <summary>Creates a non-interactive stroke inside the existing button.</summary>
        private void Awake()
        {
            button = GetComponent<Button>();
            var stroke = new GameObject("FocusAccent", typeof(RectTransform), typeof(Image));
            stroke.layer = gameObject.layer;
            var rect = (RectTransform)stroke.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = new Vector2(0.18f, 1f);
            rect.anchorMax = new Vector2(0.82f, 1f);
            rect.anchoredPosition = new Vector2(0f, -27f);
            rect.sizeDelta = new Vector2(0f, 3f);
            reflection = stroke.GetComponent<Image>();
            reflection.color = new Color32(185, 240, 255, 255);
            reflection.raycastTarget = false;
            reflection.enabled = false;
        }

        /// <summary>Restores the reflection if this control already owns focus.</summary>
        private void OnEnable()
        {
            EventSystem events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject == gameObject)
            {
                OnSelect(null);
            }
        }

        /// <summary>Clears the reflection when the control is hidden.</summary>
        private void OnDisable()
        {
            reflection.enabled = false;
        }

        /// <summary>Shows the focus mark without submitting the button.</summary>
        public void OnSelect(BaseEventData eventData)
        {
            reflection.enabled = !(eventData is PointerEventData) && button.IsInteractable();
        }

        /// <summary>Clears the accent when a pointer presses the already selected button.</summary>
        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                reflection.enabled = false;
            }
        }

        /// <summary>Clears the mark when focus moves away.</summary>
        public void OnDeselect(BaseEventData eventData)
        {
            reflection.enabled = false;
        }
    }
}
