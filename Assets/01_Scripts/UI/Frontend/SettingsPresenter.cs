using System;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Connects the settings controls to local preferences and read-only bindings.</summary>
    public sealed class SettingsPresenter : MonoBehaviour
    {
        [SerializeField] private GameObject settingsContent;
        [SerializeField] private GameObject controlsContent;
        [SerializeField] private PlayerNameInputField playerName;
        [SerializeField] private TMP_Text nameFeedback;
        [SerializeField] private TMP_Text nameCounter;
        [SerializeField] private TMP_Text percentage;
        [SerializeField] private TMP_Text bindings;
        [SerializeField] private Slider volume;
        [SerializeField] private Button save;
        [SerializeField] private Button consult;
        [SerializeField] private Button backToMenu;
        [SerializeField] private Button backToSettings;
        [SerializeField] private string nameHelp;
        [SerializeField] private string emptyName;
        [SerializeField] private string shortName;
        [SerializeField] private string nameSaved;
        [SerializeField] private string pasteTooLong;
        [SerializeField] private Color errorColor;
        [SerializeField] private Color successColor;

        private FrontendNavigator navigator;
        private Selectable menuButton;
        private Selectable[] focusOrder;
        private AngularPanel nameFrame;
        private Color normalNameEdge;
        private Color normalNameFeedback;
        private bool nameInvalid;
        private int navigationKeyFrame = -1;

        /// <summary>Wires settings actions before the screen receives input.</summary>
        private void Awake()
        {
            nameFrame = playerName.GetComponent<AngularPanel>();
            normalNameEdge = nameFrame.EdgeColor;
            normalNameFeedback = nameFeedback.color;
            playerName.characterLimit = LocalPlayerPreferences.MAX_PLAYER_NAME_LENGTH;
            focusOrder = new Selectable[] { playerName, save, volume, consult, backToMenu };
            save.onClick.AddListener(SaveName);
            playerName.onSubmit.AddListener(SubmitName);
            playerName.onValueChanged.AddListener(ClearFeedback);
            playerName.PasteTooLong += ShowPasteTooLong;
            volume.onValueChanged.AddListener(ChangeVolume);
            consult.onClick.AddListener(OpenControls);
            backToSettings.onClick.AddListener(CloseControls);
            backToMenu.onClick.AddListener(CloseSettings);
        }

        /// <summary>Restores confirmed preferences when settings opens.</summary>
        private void OnEnable()
        {
            settingsContent.SetActive(true);
            controlsContent.SetActive(false);
            playerName.SetTextWithoutNotify(LocalPlayerPreferences.GetPlayerName());
            UpdateNameCounter(playerName.text);
            volume.SetValueWithoutNotify(AudioListener.volume * 100f);
            UpdatePercentage(volume.value);
            RestoreNameHelp();
        }

        /// <summary>Opens the screen from its menu entry point.</summary>
        public void OpenSettings(Selectable opener)
        {
            menuButton = opener;
            navigator = opener.GetComponentInParent<FrontendNavigator>();
            navigator.SetSettingsVisible(gameObject, playerName, true);
        }

        /// <summary>Returns to the menu and restores the settings button focus.</summary>
        private void CloseSettings()
        {
            navigator.SetSettingsVisible(gameObject, menuButton, false);
        }

        /// <summary>Routes navigation keys through the keyboard event stream used by TMP.</summary>
        private void OnGUI()
        {
            Event input = Event.current;
            if (input.type != EventType.KeyDown)
            {
                return;
            }
            if (input.keyCode == KeyCode.Tab)
            {
                HandleNavigationKey(KeyCode.Tab, input.shift);
                input.Use();
                return;
            }
            if (input.keyCode == KeyCode.Escape)
            {
                HandleNavigationKey(input.keyCode, input.shift);
                input.Use();
            }
            else if (input.keyCode == KeyCode.Return || input.keyCode == KeyCode.KeypadEnter)
            {
                SubmitFocusedButton(input);
            }
        }

        /// <summary>Submits a focused button for Enter keys outside the active submit binding.</summary>
        private void SubmitFocusedButton(Event input)
        {
            EventSystem events = EventSystem.current;
            if (events == null || events.currentSelectedGameObject == null)
            {
                return;
            }
            var module = events.currentInputModule as InputSystemUIInputModule;
            if (module != null && module.submit != null && module.submit.action != null && module.submit.action.enabled)
            {
                Keyboard keyboard = Keyboard.current;
                if (keyboard != null)
                {
                    InputControl key = keyboard.enterKey;
                    if (input.keyCode == KeyCode.KeypadEnter)
                    {
                        key = keyboard.numpadEnterKey;
                    }
                    foreach (InputControl control in module.submit.action.controls)
                    {
                        if (control == key)
                        {
                            return;
                        }
                    }
                }
            }
            Button button = events.currentSelectedGameObject.GetComponent<Button>();
            if (button != null && button.transform.IsChildOf(transform))
            {
                ExecuteEvents.Execute(button.gameObject, new BaseEventData(events), ExecuteEvents.submitHandler);
                input.Use();
            }
        }

        /// <summary>Routes a navigation key at most once per frame.</summary>
        private void HandleNavigationKey(KeyCode key, bool reverse)
        {
            if (navigationKeyFrame == Time.frameCount)
            {
                return;
            }
            navigationKeyFrame = Time.frameCount;
            if (key == KeyCode.Tab)
            {
                if (!controlsContent.activeSelf)
                {
                    MoveFocus(reverse);
                }
                return;
            }
            if (controlsContent.activeSelf)
            {
                CloseControls();
            }
            else
            {
                CloseSettings();
            }
        }

        /// <summary>Moves focus through settings in display order.</summary>
        private void MoveFocus(bool reverse)
        {
            int direction = 1;
            int index = -1;
            if (reverse)
            {
                direction = -1;
                index = 0;
            }
            EventSystem events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject != null)
            {
                index = Array.IndexOf(focusOrder, events.currentSelectedGameObject.GetComponent<Selectable>());
                if (reverse && index < 0)
                {
                    index = 0;
                }
            }
            focusOrder[(index + direction + focusOrder.Length) % focusOrder.Length].Select();
        }

        /// <summary>Submits the edited name from the keyboard.</summary>
        private void SubmitName(string value)
        {
            SaveName();
        }

        /// <summary>Validates the draft and reports whether it was saved.</summary>
        private void SaveName()
        {
            if (LocalPlayerPreferences.TrySavePlayerName(playerName.text))
            {
                RestoreNameHelp();
                nameFeedback.color = successColor;
                nameFeedback.text = nameSaved;
                return;
            }
            string message = shortName;
            if (playerName.text.Length == 0)
            {
                message = emptyName;
            }
            else if (playerName.text.Length > playerName.characterLimit)
            {
                message = pasteTooLong;
            }
            ShowNameError(message);
            playerName.ActivateInputField();
        }

        /// <summary>Clears feedback when the player resumes editing.</summary>
        private void ClearFeedback(string value)
        {
            UpdateNameCounter(value);
            if (nameInvalid && value.Length < 2)
            {
                ShowNameError(shortName);
                if (value.Length == 0)
                {
                    ShowNameError(emptyName);
                }
                return;
            }
            RestoreNameHelp();
        }

        /// <summary>Displays the current draft length without changing the input.</summary>
        private void UpdateNameCounter(string value)
        {
            nameCounter.SetText("{0}/{1}", value.Length, playerName.characterLimit);
        }

        /// <summary>Explains why the previous draft was kept after a paste.</summary>
        private void ShowPasteTooLong()
        {
            ShowNameError(pasteTooLong);
        }

        /// <summary>Shows validation feedback in the help row and highlights the field.</summary>
        private void ShowNameError(string message)
        {
            nameInvalid = true;
            nameFeedback.color = errorColor;
            nameFeedback.text = message;
            nameFrame.EdgeColor = errorColor;
        }

        /// <summary>Restores the help text and normal field outline.</summary>
        private void RestoreNameHelp()
        {
            nameInvalid = false;
            nameFeedback.color = normalNameFeedback;
            nameFeedback.text = nameHelp;
            nameFrame.EdgeColor = normalNameEdge;
        }

        /// <summary>Applies the selected master volume immediately.</summary>
        private void ChangeVolume(float value)
        {
            LocalPlayerPreferences.SetVolume(value / 100f);
            UpdatePercentage(value);
        }

        /// <summary>Updates the displayed volume percentage.</summary>
        private void UpdatePercentage(float value)
        {
            percentage.text = Mathf.RoundToInt(value) + " %";
        }

        /// <summary>Displays bindings used by the active frontend input module.</summary>
        private void OpenControls()
        {
            var input = EventSystem.current.currentInputModule as InputSystemUIInputModule;
            StringBuilder text = new StringBuilder();
            if (input != null)
            {
                AddBinding(text, "Navegar", input.move);
                AddBinding(text, "Confirmar", input.submit);
                AddBinding(text, "Cancelar", input.cancel);
                AddBinding(text, "Seleccionar", input.leftClick);
            }
            if (Keyboard.current != null)
            {
                text.Append("Cambiar de campo   ");
                text.Append(Keyboard.current.tabKey.displayName);
            }
            bindings.text = text.ToString();
            settingsContent.SetActive(false);
            controlsContent.SetActive(true);
            backToSettings.Select();
        }

        /// <summary>Lists bound keyboard and mouse controls for a frontend action.</summary>
        private static void AddBinding(StringBuilder text, string label, InputActionReference reference)
        {
            if (reference == null || reference.action == null)
            {
                return;
            }

            InputAction action = reference.action;
            var labels = new System.Collections.Generic.List<string>();
            foreach (InputControl control in action.controls)
            {
                string binding = string.Empty;
                if (control.device is Keyboard)
                {
                    binding = control.displayName;
                }
                else if (Mouse.current != null && control == Mouse.current.leftButton)
                {
                    binding = "Clic izquierdo";
                }
                if (binding.Length > 0 && !labels.Contains(binding))
                {
                    labels.Add(binding);
                }
            }
            if (labels.Count > 0)
            {
                text.AppendLine(label + "   " + string.Join(" / ", labels));
            }
        }

        /// <summary>Returns from the controls reference and restores its opener focus.</summary>
        private void CloseControls()
        {
            controlsContent.SetActive(false);
            settingsContent.SetActive(true);
            consult.Select();
        }
    }
}
