using System;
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
        private const float MinimumMenuErrorWidth = 730f;
        private const float MaximumMenuErrorWidth = 1110f;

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
            if (!navigator.BeginRoomCreation())
            {
                return;
            }
            ClearError();

            TMP_Text label = createButton.GetComponentInChildren<TMP_Text>();
            string originalLabel = label.text;
            label.text = "CREANDO SALA…";
            SessionStartResult result;
            try
            {
                result = await sessions.CreatePrivateRoomAsync();
                if (result == SessionStartResult.Success && sessionPanel != null)
                {
                    sessionPanel.ShowSessionPanel();
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
                result = SessionStartResult.ConnectionFailed;
            }
            finally
            {
                if (this != null)
                {
                    label.text = originalLabel;
                    navigator.EndRoomCreation();
                    if (isActiveAndEnabled)
                    {
                        createButton.Select();
                    }
                }
            }

            if (this == null)
            {
                return;
            }
            switch (result)
            {
                case SessionStartResult.Success:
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
                errorBanner.anchoredPosition = new Vector2(0, 126);
                Image plate = errorBanner.GetComponent<Image>();
                plate.type = Image.Type.Sliced;
                plate.pixelsPerUnitMultiplier = plate.sprite.rect.height / errorBanner.rect.height;
            }
            TMP_Text label = errorBanner.GetComponentInChildren<TMP_Text>(true);
            if (label.text != message)
            {
                ResizeMenuErrorBanner(label, message);
                label.text = message;
            }
            errorBanner.gameObject.SetActive(true);
        }

        /// <summary>Fits the unwrapped message while preserving the icon space and padding.</summary>
        private void ResizeMenuErrorBanner(TMP_Text label, string message)
        {
            RectTransform textBox = label.rectTransform;
            float reservedWidth = errorBanner.rect.width - textBox.rect.width;
            float textWidth = label.GetPreferredValues(message, float.PositiveInfinity, float.PositiveInfinity).x;
            float bannerWidth = Mathf.Clamp(Mathf.Ceil(textWidth + reservedWidth), MinimumMenuErrorWidth, MaximumMenuErrorWidth);

            errorBanner.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, bannerWidth);
            textBox.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, bannerWidth - reservedWidth);
        }
    }
}
