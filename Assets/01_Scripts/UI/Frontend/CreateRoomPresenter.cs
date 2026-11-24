using AquaVex.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using SessionStartResult = AquaVex.Networking.PrivateSessionController.SessionStartResult;

namespace AquaVex.UI.Frontend
{
    /// <summary>Presents the public private-room creation action.</summary>
    internal sealed class CreateRoomPresenter : MonoBehaviour
    {
        [SerializeField] private Button createButton;
        [SerializeField] private RectTransform errorBannerPrefab;
        [SerializeField] private string failedMessage;
        [SerializeField] private string collisionMessage;
        [SerializeField] private string busyMessage;

        private PrivateSessionController sessions;
        private SessionDebugMenuPreview sessionPanel;
        private RectTransform errorBanner;
        private FrontendNavigator navigator;

        /// <summary>Connects the create action to the existing session service.</summary>
        private void Start()
        {
            sessions = FindAnyObjectByType<PrivateSessionController>();
            sessionPanel = GetComponentInParent<SessionDebugMenuPreview>();
            navigator = GetComponent<FrontendNavigator>();
            navigator.ModalOpened += ClearError;
            createButton.onClick.AddListener(CreateRoom);
        }

        /// <summary>Shows a session closure when the main menu becomes active.</summary>
        private void Update()
        {
            if (sessions == null || navigator == null || navigator.HasOpenModal || !createButton.isActiveAndEnabled)
            {
                return;
            }
            string notice = sessions.ConsumeSessionClosureNotice();
            if (!string.IsNullOrEmpty(notice))
            {
                ShowError(notice);
            }
        }

        /// <summary>Releases the button listener.</summary>
        private void OnDestroy()
        {
            createButton.onClick.RemoveListener(CreateRoom);
            if (navigator != null)
            {
                navigator.ModalOpened -= ClearError;
            }
        }

        /// <summary>Creates a room and presents the lobby or recoverable feedback.</summary>
        private async void CreateRoom()
        {
            if (sessions == null || sessionPanel == null)
            {
                ShowError(failedMessage);
                return;
            }
            ClearError();

            createButton.interactable = false;
            SessionStartResult result;
            try
            {
                result = await sessions.CreatePrivateRoomAsync();
            }
            finally
            {
                if (createButton != null)
                {
                    createButton.interactable = true;
                }
            }

            if (this == null)
            {
                return;
            }
            switch (result)
            {
                case SessionStartResult.Success:
                    sessionPanel.ShowSessionPanel();
                    break;
                case SessionStartResult.RoomCodeInUse:
                    ShowError(collisionMessage);
                    break;
                case SessionStartResult.Busy:
                case SessionStartResult.AlreadyConnected:
                    ShowError(busyMessage);
                    break;
                default:
                    ShowError(failedMessage);
                    break;
            }
        }

        /// <summary>Hides the previous creation error.</summary>
        private void ClearError()
        {
            if (errorBanner != null)
            {
                errorBanner.gameObject.SetActive(false);
            }
        }

        /// <summary>Shows the shared error banner over the menu.</summary>
        private void ShowError(string message)
        {
            if (navigator.HasOpenModal)
            {
                return;
            }
            if (errorBanner == null)
            {
                errorBanner = Instantiate(errorBannerPrefab, transform, false);
                errorBanner.anchorMin = new Vector2(0.5f, 0);
                errorBanner.anchorMax = errorBanner.anchorMin;
                errorBanner.anchoredPosition = new Vector2(0, 60);
            }
            errorBanner.GetComponentInChildren<TMP_Text>(true).text = message;
            errorBanner.gameObject.SetActive(true);
        }
    }
}
