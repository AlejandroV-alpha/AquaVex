using System;
using TMPro;
using UnityEngine;

namespace AquaVex.UI.Frontend
{
    /// <summary>Presents the private room form and publishes the entered code.</summary>
    public sealed class JoinRoomModalView : MonoBehaviour
    {
        [SerializeField] private TMP_InputField roomCode;
        [SerializeField] private UnityEngine.UI.Button confirmButton;
        [SerializeField] private RectTransform errorBanner;

        public event Action<string> JoinRequested;

        private Color placeholderColor;
        private TMP_Text errorLabel;
        private FrontendModal modal;

        /// <summary>Caches the form's presentation components.</summary>
        private void Awake()
        {
            placeholderColor = roomCode.placeholder.color;
            errorLabel = errorBanner.GetComponentInChildren<TMP_Text>(true);
            modal = GetComponent<FrontendModal>();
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
            roomCode.interactable = !submitting;
            confirmButton.interactable = !submitting;
            if (submitting)
            {
                ClearError(string.Empty);
            }
        }
    }
}
