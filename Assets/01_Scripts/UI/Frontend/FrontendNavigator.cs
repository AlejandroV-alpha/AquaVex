using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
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
        private bool creatingRoom;
        private PendingButtonAppearance[] creationActionAppearance;

        /// <summary>Reserves the menu for one room creation and blocks its controls.</summary>
        internal bool BeginRoomCreation()
        {
            if (creatingRoom || activeModal != null || !screenControls.interactable)
            {
                return false;
            }
            creatingRoom = true;
            EventSystem events = EventSystem.current;
            if (events != null && !events.alreadySelecting && events.currentSelectedGameObject != null &&
                events.currentSelectedGameObject.transform.IsChildOf(screenControls.transform))
            {
                events.SetSelectedGameObject(null);
            }
            screenControls.interactable = false;
            SetCreationAppearance(true);
            return true;
        }

        /// <summary>Reenables the menu after room creation completes.</summary>
        internal void EndRoomCreation()
        {
            creatingRoom = false;
            screenControls.interactable = true;
            SetCreationAppearance(false);
        }

        /// <summary>Dims the action artwork while the menu cannot accept input.</summary>
        private void SetCreationAppearance(bool blocked)
        {
            if (creationActionAppearance == null)
            {
                Button[] buttons = screenControls.GetComponentsInChildren<Button>(true);
                creationActionAppearance = new PendingButtonAppearance[buttons.Length];
                for (int index = 0; index < buttons.Length; index++)
                {
                    creationActionAppearance[index] = new PendingButtonAppearance(buttons[index]);
                }
            }
            foreach (PendingButtonAppearance appearance in creationActionAppearance)
            {
                appearance.SetBlocked(blocked);
            }
        }

        /// <summary>Switches between the menu and its sibling settings screen.</summary>
        public void SetSettingsVisible(GameObject settingsScreen, Selectable focus, bool visible)
        {
            if (visible && (creatingRoom || activeModal != null || !gameObject.activeSelf))
            {
                return;
            }
            if (visible)
            {
                var sessionPreview = GetComponentInParent<SessionDebugMenuPreview>();
                if (sessionPreview != null && !sessionPreview.CanOpenSettings())
                {
                    return;
                }
            }

            gameObject.SetActive(!visible);
            settingsScreen.SetActive(visible);
            focus.Select();
        }

        public event Action ModalOpened;

        public bool HasOpenModal
        {
            get
            {
                return activeModal != null;
            }
        }

        /// <summary>Closes the player from the main menu when its modal is closed.</summary>
        public void QuitGame()
        {
            if (activeModal == null && !creatingRoom)
            {
                Application.Quit();
            }
        }

        /// <summary>Opens a modal over the current screen.</summary>
        public void OpenModal(FrontendModal modal)
        {
            if (creatingRoom || activeModal != null || modal == null)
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

        /// <summary>Restores keyboard focus when the menu becomes visible again.</summary>
        private void OnEnable()
        {
            FocusMenuIfUnselected();
        }

        /// <summary>Restores initial focus after the event system has started.</summary>
        private void Start()
        {
            FocusMenuIfUnselected();
        }

        /// <summary>Selects the authored entry point when no visible control has focus.</summary>
        private void FocusMenuIfUnselected()
        {
            EventSystem events = EventSystem.current;
            if (initialFocus == null || events == null)
            {
                return;
            }

            GameObject selected = events.currentSelectedGameObject;
            if (selected == null || !selected.activeInHierarchy)
            {
                initialFocus.Select();
            }
        }

        /// <summary>Routes Escape and Tab to the active modal.</summary>
        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            EventSystem events = EventSystem.current;
            if (keyboard == null || activeModal == null || (events != null && !events.sendNavigationEvents))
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

        /// <summary>Handles frontend keys delivered through the GUI event stream.</summary>
        private void OnGUI()
        {
            Event input = Event.current;
            EventSystem events = EventSystem.current;
            if (input == null || input.type != EventType.KeyDown || (events != null && !events.sendNavigationEvents))
            {
                return;
            }
            if (activeModal == null)
            {
                HandleMenuKey(input);
                return;
            }
            if (input.keyCode == KeyCode.Escape || input.keyCode == KeyCode.Tab)
            {
                HandleKey(input.keyCode, input.shift);
                input.Use();
            }
        }

        /// <summary>Submits fallback keys and moves only when there is no active move action.</summary>
        private void HandleMenuKey(Event input)
        {
            bool submit = input.keyCode == KeyCode.Return || input.keyCode == KeyCode.KeypadEnter;
            bool up = input.keyCode == KeyCode.UpArrow;
            if (!submit && !up && input.keyCode != KeyCode.DownArrow)
            {
                return;
            }
            EventSystem events = EventSystem.current;
            if (events == null || events.currentSelectedGameObject == null)
            {
                return;
            }
            var module = events.currentInputModule as InputSystemUIInputModule;
            if (!events.currentSelectedGameObject.TryGetComponent(out Button button)
                || !button.isActiveAndEnabled || !button.IsInteractable()
                || !button.transform.IsChildOf(screenControls.transform))
            {
                return;
            }

            if (module != null)
            {
                if (submit && HasSubmitBinding(module, input.keyCode))
                {
                    return;
                }
                if (!submit && module.move != null && module.move.action != null && module.move.action.enabled)
                {
                    return;
                }
            }

            input.Use();
            if (submit)
            {
                ExecuteEvents.Execute(button.gameObject, new BaseEventData(events), ExecuteEvents.submitHandler);
                return;
            }

            var movement = new AxisEventData(events);
            movement.moveDir = MoveDirection.Down;
            movement.moveVector = Vector2.down;
            if (up)
            {
                movement.moveDir = MoveDirection.Up;
                movement.moveVector = Vector2.up;
            }
            ExecuteEvents.Execute(button.gameObject, movement, ExecuteEvents.moveHandler);
        }

        /// <summary>Checks whether the active module owns this Enter key before routing a fallback.</summary>
        internal static bool HasSubmitBinding(InputSystemUIInputModule module, KeyCode keyCode)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || module == null || module.submit == null || module.submit.action == null || !module.submit.action.enabled)
            {
                return false;
            }

            InputControl key = keyboard.enterKey;
            if (keyCode == KeyCode.KeypadEnter)
            {
                key = keyboard.numpadEnterKey;
            }
            foreach (InputControl control in module.submit.action.controls)
            {
                if (control == key)
                {
                    return true;
                }
            }
            return false;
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
