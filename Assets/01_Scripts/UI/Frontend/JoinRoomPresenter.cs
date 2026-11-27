using System;
using AquaVex.Networking;
using UnityEngine;
using SessionStartResult = AquaVex.Networking.PrivateSessionController.SessionStartResult;

namespace AquaVex.UI.Frontend
{
    /// <summary>Connects the join form to the private session service.</summary>
    internal sealed class JoinRoomPresenter : MonoBehaviour
    {
        [SerializeField] private JoinRoomModalView view;
        [SerializeField] private string emptyCodeMessage;
        [SerializeField] private string invalidLengthMessage;
        [SerializeField] private string invalidCharactersMessage;
        [SerializeField] private string busyMessage;
        [SerializeField] private string alreadyConnectedMessage;
        [SerializeField] private string roomNotFoundMessage;
        [SerializeField] private string roomClosedMessage;
        [SerializeField] private string roomFullMessage;
        [SerializeField] private string connectionRefusedMessage;
        [SerializeField] private string connectionFailedMessage;

        private PrivateSessionController sessions;
        private SessionDebugMenuPreview sessionPanel;
        private bool submitting;

        /// <summary>Finds the existing session service and frontend panel.</summary>
        private void Awake()
        {
            sessions = FindAnyObjectByType<PrivateSessionController>();
            sessionPanel = GetComponentInParent<SessionDebugMenuPreview>();
        }

        /// <summary>Listens for submissions while the modal is open.</summary>
        private void OnEnable()
        {
            view.JoinRequested += Join;
        }

        /// <summary>Releases the form event when the modal closes.</summary>
        private void OnDisable()
        {
            view.JoinRequested -= Join;
        }

        /// <summary>Runs one join request and presents the resulting state.</summary>
        private async void Join(string code)
        {
            if (submitting)
            {
                return;
            }
            if (sessions == null || sessionPanel == null)
            {
                view.ShowError(connectionFailedMessage);
                return;
            }

            submitting = true;
            view.SetSubmitting(true);
            SessionStartResult result;
            try
            {
                result = await sessions.JoinPrivateRoomAsync(code);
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
                if (view != null)
                {
                    view.SetSubmitting(false);
                }
                submitting = false;
            }

            if (result != SessionStartResult.Success && view != null && view.isActiveAndEnabled)
            {
                view.ShowError(GetErrorMessage(result));
                view.FocusCode();
            }
        }

        /// <summary>Selects the authored Spanish message for the result.</summary>
        private string GetErrorMessage(SessionStartResult result)
        {
            switch (result)
            {
                case SessionStartResult.EmptyCode:
                    return emptyCodeMessage;
                case SessionStartResult.InvalidLength:
                    return invalidLengthMessage;
                case SessionStartResult.InvalidCharacters:
                    return invalidCharactersMessage;
                case SessionStartResult.Busy:
                    return busyMessage;
                case SessionStartResult.AlreadyConnected:
                    return alreadyConnectedMessage;
                case SessionStartResult.RoomNotFound:
                    return roomNotFoundMessage;
                case SessionStartResult.RoomClosed:
                    return roomClosedMessage;
                case SessionStartResult.RoomFull:
                    return roomFullMessage;
                case SessionStartResult.ConnectionRefused:
                    return connectionRefusedMessage;
                default:
                    return connectionFailedMessage;
            }
        }
    }
}
