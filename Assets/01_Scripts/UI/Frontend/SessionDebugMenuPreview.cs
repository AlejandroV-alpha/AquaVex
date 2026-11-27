using AquaVex.Networking;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AquaVex.UI.Frontend
{
    /// <summary>Selects the public session view and coordinates the optional diagnostic panel.</summary>
    internal sealed class SessionDebugMenuPreview : MonoBehaviour
    {
        [SerializeField] private GameObject menu;
        [SerializeField] private LobbyPresenter lobby;

        private PrivateSessionController sessions;
        private bool showedSession;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private PrivateSessionDebugPanel debugPanel;
#endif

        /// <summary>Checks whether settings can open without interrupting a session operation.</summary>
        public bool CanOpenSettings()
        {
            return sessions == null || (!sessions.IsBusy && !sessions.IsConnected);
        }

        /// <summary>Resolves persistent services and rebinds a session when Frontend is rebuilt.</summary>
        private void Start()
        {
            sessions = FindAnyObjectByType<PrivateSessionController>();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            debugPanel = FindAnyObjectByType<PrivateSessionDebugPanel>();
            HideDiagnostics();
#endif
            ShowSessionPanel();
        }

        /// <summary>Returns to the menu when the current session ends.</summary>
        private void Update()
        {
            if (sessions == null || (lobby != null && lobby.IsExitClosing))
            {
                return;
            }
            if (sessions.IsConnected)
            {
                showedSession = true;
            }
            else if (showedSession && !sessions.IsBusy)
            {
                showedSession = false;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                HideDiagnostics();
#endif
                lobby.gameObject.SetActive(false);
                menu.SetActive(true);
            }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f8Key.wasPressedThisFrame)
            {
                ToggleDiagnostics();
            }
#endif
        }

        /// <summary>Shows the public lobby for the current session without starting another connection.</summary>
        public void ShowSessionPanel()
        {
            if (sessions == null || !sessions.IsConnected || menu == null || lobby == null)
            {
                return;
            }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            HideDiagnostics();
#endif
            menu.SetActive(false);
            if (!lobby.gameObject.activeSelf)
            {
                lobby.gameObject.SetActive(true);
                lobby.Bind(sessions);
            }
            showedSession = true;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        /// <summary>Switches to tools on demand or restores the appropriate public screen.</summary>
        private void ToggleDiagnostics()
        {
            if (debugPanel == null || !debugPanel.isActiveAndEnabled || sessions.IsBusy || sessions.IsRecoveringCloud ||
                sessions.GetTransition() != PrivateSessionController.Transition.None ||
                (!debugPanel.IsVisible && !menu.activeSelf && !(showedSession && lobby.gameObject.activeSelf)))
            {
                return;
            }
            if (debugPanel.IsVisible)
            {
                HideDiagnostics();
                if (sessions.IsConnected)
                {
                    ShowSessionPanel();
                }
                else
                {
                    menu.SetActive(true);
                }
                return;
            }

            lobby.gameObject.SetActive(false);
            menu.SetActive(false);
            debugPanel.SetVisible(true);
        }

        /// <summary>Clears diagnostic visibility when Frontend is entered or unloaded.</summary>
        private void HideDiagnostics()
        {
            if (debugPanel != null)
            {
                debugPanel.SetVisible(false);
            }
        }

        /// <summary>Hides persistent tools before the next scene takes over.</summary>
        private void OnDestroy()
        {
            HideDiagnostics();
        }
#endif
    }
}
