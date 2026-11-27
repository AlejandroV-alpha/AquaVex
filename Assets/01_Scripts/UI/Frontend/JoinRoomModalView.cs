using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Presents the private room form and publishes the entered code.</summary>
    public sealed class JoinRoomModalView : MonoBehaviour
    {
        [SerializeField] private TMP_InputField roomCode;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private RectTransform errorBanner;
        [SerializeField] private TMP_Text help;

        public event Action<string> JoinRequested;

        private Color placeholderColor;
        private TMP_Text errorLabel;
        private FrontendModal modal;
        private string initialHelp;
        private PendingButtonAppearance[] submissionAppearance;
        private bool submittingCode;

        /// <summary>Caches the form's presentation components.</summary>
        private void Awake()
        {
            placeholderColor = roomCode.placeholder.color;
            errorLabel = errorBanner.GetComponentInChildren<TMP_Text>(true);
            modal = GetComponent<FrontendModal>();
            initialHelp = help.text;
            submissionAppearance = new PendingButtonAppearance[]
            {
                new PendingButtonAppearance(confirmButton),
                new PendingButtonAppearance(cancelButton),
                new PendingButtonAppearance(closeButton)
            };
        }

        /// <summary>Starts the form with an empty code.</summary>
        private void OnEnable()
        {
            roomCode.onSelect.AddListener(HidePlaceholder);
            roomCode.onDeselect.AddListener(RestorePlaceholder);
            roomCode.onSubmit.AddListener(SubmitCode);
            roomCode.onValueChanged.AddListener(ClearError);
            roomCode.SetTextWithoutNotify(string.Empty);
            RestorePlaceholder(string.Empty);
            ClearError(string.Empty);
        }

        /// <summary>Releases the focus listeners when the form closes.</summary>
        private void OnDisable()
        {
            roomCode.onSelect.RemoveListener(HidePlaceholder);
            roomCode.onDeselect.RemoveListener(RestorePlaceholder);
            roomCode.onSubmit.RemoveListener(SubmitCode);
            roomCode.onValueChanged.RemoveListener(ClearError);
        }

        /// <summary>Leaves the caret clear of placeholder text while editing.</summary>
        private void HidePlaceholder(string value)
        {
            Color hidden = placeholderColor;
            hidden.a = 0;
            roomCode.placeholder.color = hidden;
        }

        /// <summary>Restores the placeholder appearance after editing.</summary>
        private void RestorePlaceholder(string value)
        {
            roomCode.placeholder.color = placeholderColor;
        }

        /// <summary>Publishes the form when the confirm button is pressed.</summary>
        public void RequestJoin()
        {
            SubmitCode(roomCode.text);
        }

        /// <summary>Publishes the exact entered code for an enabled form.</summary>
        private void SubmitCode(string code)
        {
            if (confirmButton.interactable && JoinRequested != null)
            {
                JoinRequested.Invoke(code);
            }
        }

        /// <summary>Clears feedback when the code changes or the form opens.</summary>
        private void ClearError(string value)
        {
            errorBanner.gameObject.SetActive(false);
        }

        /// <summary>Displays feedback in the reserved error area.</summary>
        public void ShowError(string message)
        {
            if (isActiveAndEnabled)
            {
                errorLabel.text = message;
                errorBanner.gameObject.SetActive(true);
            }
        }

        /// <summary>Locks the form until the active join attempt completes.</summary>
        public void SetSubmitting(bool submitting)
        {
            modal.CanDismiss = !submitting;
            submittingCode = submitting;
            if (submitting)
            {
                ReleaseFormFocus();
            }
            roomCode.interactable = !submitting;
            confirmButton.interactable = !submitting;
            cancelButton.interactable = !submitting;
            closeButton.interactable = !submitting;
            foreach (PendingButtonAppearance appearance in submissionAppearance)
            {
                appearance.SetBlocked(submitting);
            }
            help.text = initialHelp;
            if (submitting)
            {
                ClearError(string.Empty);
                help.text = "Uniéndose a la sala…";
            }
        }

        /// <summary>Clears a deferred TMP activation when submission starts in the same frame as opening.</summary>
        private void LateUpdate()
        {
            if (submittingCode && roomCode.isFocused)
            {
                ReleaseFormFocus();
            }
        }

        /// <summary>Releases the code field and modal focus without replacing the entered text.</summary>
        private void ReleaseFormFocus()
        {
            if (roomCode.isFocused && roomCode.IsInteractable())
            {
                roomCode.DeactivateInputField(true);
            }
            else
            {
                roomCode.DeactivateInputField();
                roomCode.ReleaseSelection();
            }
            EventSystem events = EventSystem.current;
            if (events != null && !events.alreadySelecting && events.currentSelectedGameObject != null &&
                events.currentSelectedGameObject.transform.IsChildOf(transform))
            {
                events.SetSelectedGameObject(null);
            }
        }

        /// <summary>Returns focus to the code field when a join attempt fails.</summary>
        internal void FocusCode()
        {
            roomCode.Select();
            roomCode.ActivateInputField();
        }
    }
}
