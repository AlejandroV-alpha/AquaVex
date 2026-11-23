using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Controls the active frontend modal and restores its opener's focus.</summary>
    public sealed class FrontendNavigator : MonoBehaviour
    {
        [SerializeField] private CanvasGroup screenControls;
        [SerializeField] private Selectable initialFocus;

        private FrontendModal activeModal;
        private Selectable opener;
        private bool previousInteractable;
        private bool previousBlocksRaycasts;
        private int handledKeyFrame = -1;

        public event Action ModalOpened;

        public bool HasOpenModal
        {
            get
            {
                return activeModal != null;
            }
        }

        /// <summary>Opens a modal over the current screen.</summary>
        public void OpenModal(FrontendModal modal)
        {
            if (activeModal != null || modal == null)
            {
                return;
            }

            activeModal = modal;
            EventSystem events = EventSystem.current;
            opener = initialFocus;
            if (events != null && events.currentSelectedGameObject != null)
            {
                Selectable selected = events.currentSelectedGameObject.GetComponent<Selectable>();
                if (selected != null && selected.transform.IsChildOf(screenControls.transform))
                {
                    opener = selected;
                }
            }
            previousInteractable = screenControls.interactable;
            previousBlocksRaycasts = screenControls.blocksRaycasts;
            screenControls.interactable = false;
            screenControls.blocksRaycasts = false;
            modal.gameObject.SetActive(true);
            modal.FocusFirst();
            if (ModalOpened != null)
            {
                ModalOpened.Invoke();
            }
        }

        /// <summary>Closes the active modal and returns focus to its opener.</summary>
        public void CloseModal()
        {
            if (activeModal != null && activeModal.CanDismiss)
            {
                RestoreScreen(true);
            }
        }

        /// <summary>Provides a keyboard entry point when the frontend opens.</summary>
        private void Start()
        {
            if (initialFocus != null && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null)
            {
                initialFocus.Select();
            }
        }

        /// <summary>Routes Escape and Tab to the active modal.</summary>
        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || activeModal == null)
            {
                return;
            }

            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                HandleKey(KeyCode.Escape, false);
            }
            else if (keyboard.tabKey.wasPressedThisFrame)
            {
                HandleKey(KeyCode.Tab, keyboard.shiftKey.isPressed);
            }
        }

        /// <summary>Handles keyboard events delivered to the editor Game view.</summary>
        private void OnGUI()
        {
            Event input = Event.current;
            if (activeModal == null && input != null && input.type == EventType.KeyDown
                && (input.keyCode == KeyCode.Return || input.keyCode == KeyCode.KeypadEnter))
            {
                SubmitFocusedOpener(input);
                return;
            }
            if (activeModal != null && input != null && input.type == EventType.KeyDown)
            {
                if (input.keyCode == KeyCode.Escape || input.keyCode == KeyCode.Tab)
                {
                    HandleKey(input.keyCode, input.shift);
                    input.Use();
                }
            }
        }

        /// <summary>Routes Game View submit events that bypass the Input System.</summary>
        private void SubmitFocusedOpener(Event input)
        {
            EventSystem events = EventSystem.current;
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
            {
                return;
            }
            if (initialFocus != null && events != null && events.currentSelectedGameObject == initialFocus.gameObject)
            {
                ExecuteEvents.Execute(initialFocus.gameObject, new BaseEventData(events), ExecuteEvents.submitHandler);
                input.Use();
            }
        }

        /// <summary>Closes the dialog if TMP consumed Escape while editing.</summary>
        private void LateUpdate()
        {
            if (activeModal != null && activeModal.ConsumeInputCancellation())
            {
                CloseModal();
            }
        }

        /// <summary>Handles each modal navigation key once per frame.</summary>
        private void HandleKey(KeyCode key, bool backwards)
        {
            if (activeModal == null || handledKeyFrame == Time.frameCount)
            {
                return;
            }
            handledKeyFrame = Time.frameCount;
            if (key == KeyCode.Escape)
            {
                CloseModal();
            }
            else
            {
                activeModal.MoveFocus(backwards);
            }
        }

        /// <summary>Clears the modal when the frontend is hidden.</summary>
        private void OnDisable()
        {
            RestoreScreen(false);
        }

        /// <summary>Restores the previous screen interaction settings.</summary>
        private void RestoreScreen(bool returnFocus)
        {
            if (activeModal == null)
            {
                return;
            }

            FrontendModal modal = activeModal;
            activeModal = null;
            modal.gameObject.SetActive(false);
            screenControls.interactable = previousInteractable;
            screenControls.blocksRaycasts = previousBlocksRaycasts;
            if (returnFocus && opener != null && opener.isActiveAndEnabled && EventSystem.current != null)
            {
                opener.Select();
            }
            opener = null;
        }
    }
}
