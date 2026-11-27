using System.Threading.Tasks;
using AquaVex.Networking;
using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AquaVex.UI.Frontend
{
    /// <summary>Coordinates local confirmation with the current private session.</summary>
    public sealed class LobbyExitModalPresenter : MonoBehaviour
    {
        [SerializeField] private LobbyExitModalView view;

        private PrivateSessionController sessions;
        private NetworkSessionState room;
        private LobbyView lobby;
        private Task closing;
        private bool host;

        internal bool IsClosing { get { return closing != null; } }

        /// <summary>Opens one confirmation bound to the current lobby and local role.</summary>
        internal void Open(PrivateSessionController service, NetworkSessionState state, LobbyView owner)
        {
            if (gameObject.activeSelf || owner.HasOpenModal || !TryGetRole(service, state, out bool localHost))
            {
                return;
            }
            sessions = service;
            room = state;
            lobby = owner;
            host = localHost;
            owner.SetExitModalOpen(true);
            gameObject.SetActive(true);
            view.ShowRole(host);
            view.FocusCancel();
        }

        /// <summary>Subscribes the authored controls for one opening.</summary>
        private void OnEnable()
        {
            view.Cancel.onClick.AddListener(Cancel);
            view.Close.onClick.AddListener(Cancel);
            view.Confirm.onClick.AddListener(Confirm);
        }

        /// <summary>Removes listeners and references when the modal disappears.</summary>
        private void OnDisable()
        {
            view.Cancel.onClick.RemoveListener(Cancel);
            view.Close.onClick.RemoveListener(Cancel);
            view.Confirm.onClick.RemoveListener(Confirm);
            if (lobby != null)
            {
                lobby.SetExitModalOpen(false);
            }
            lobby = null;
            sessions = null;
            room = null;
            closing = null;
            host = false;
        }

        /// <summary>Processes close completion, external shutdown and modal keyboard input.</summary>
        private void Update()
        {
            if (IsClosing)
            {
                FinishClosing();
                return;
            }
            if (!TryGetRole(sessions, room, out bool currentHost) || currentHost != host)
            {
                Close();
                return;
            }
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                Cancel();
            }
            else if (keyboard.tabKey.wasPressedThisFrame)
            {
                view.MoveFocus(keyboard.shiftKey.isPressed);
            }
        }

        /// <summary>Checks the live phase, participant and authority on the bound runner.</summary>
        private static bool TryGetRole(PrivateSessionController service, NetworkSessionState state, out bool localHost)
        {
            localHost = false;
            if (service == null || service.IsBusy || service.IsRecoveringCloud || !service.TryGetLobby(out NetworkSessionState current, out _) ||
                current != state || current.Phase != 0 || current.Runner.IsSceneManagerBusy || current.Host == PlayerRef.None ||
                !current.Members.TryGet(current.Runner.LocalPlayer, out _))
            {
                return false;
            }
            localHost = current.Host == current.Runner.LocalPlayer;
            return localHost == service.IsHost && (!localHost || current.HasStateAuthority);
        }

        /// <summary>Starts one voluntary close through the existing session controller.</summary>
        private void Confirm()
        {
            if (IsClosing)
            {
                return;
            }
            if (!TryGetRole(sessions, room, out bool currentHost) || currentHost != host)
            {
                Close();
                return;
            }
            view.ShowClosing(host, true);
            closing = sessions.DisconnectAsync();
        }

        /// <summary>Waits for safe controller cleanup and recovers if the same room survives.</summary>
        private void FinishClosing()
        {
            if (!closing.IsCompleted)
            {
                return;
            }
            if (closing.IsFaulted)
            {
                Debug.LogException(closing.Exception, this);
            }
            closing = null;
            if (!TryGetRole(sessions, room, out bool currentHost) || currentHost != host)
            {
                Close();
                return;
            }
            view.ShowClosing(host, false);
            view.ShowFailure();
        }

        /// <summary>Dismisses only a confirmation that has not been sent.</summary>
        private void Cancel()
        {
            if (!IsClosing)
            {
                Close();
            }
        }

        /// <summary>Clears the modal when its owning presentation is no longer active.</summary>
        internal void Close()
        {
            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
