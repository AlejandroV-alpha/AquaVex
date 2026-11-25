using System;
using AquaVex.Networking;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AquaVex.UI.Frontend
{
    /// <summary>Switches between the visual menu and the existing session debug panel.</summary>
    internal sealed class SessionDebugMenuPreview : MonoBehaviour
    {
        [SerializeField] private GameObject menu;
        [SerializeField] private LobbyPresenter lobby;

        private PrivateSessionDebugPanel debugPanel;
        private bool restoreDebugPanel;
        private bool showedSession;
        private PrivateSessionController sessions;
        private bool useDevelopmentLobby;

        /// <summary>Checks whether a session operation can take over the frontend.</summary>
        public bool CanOpenSettings()
        {
            return debugPanel == null || (!debugPanel.IsSessionBusy && !debugPanel.HasActiveSession);
        }

        /// <summary>Opens the visual menu after Bootstrap has created the debug panel.</summary>
        private void Start()
        {
            debugPanel = FindAnyObjectByType<PrivateSessionDebugPanel>();
            sessions = FindAnyObjectByType<PrivateSessionController>();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            useDevelopmentLobby = Array.Exists(Environment.GetCommandLineArgs(), IsLobbyArgument);
#endif
            if (debugPanel == null || menu == null)
            {
                return;
            }

            restoreDebugPanel = debugPanel.enabled;
            if (debugPanel.HasActiveSession)
            {
                ShowSessionPanel();
                return;
            }
            if (restoreDebugPanel)
            {
                debugPanel.enabled = false;
            }
        }

        /// <summary>Recognizes the development command line switch.</summary>
        private static bool IsLobbyArgument(string argument)
        {
            return string.Equals(argument, "-avLobbyUi", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Toggles the debug panel and menu when F8 is pressed.</summary>
        private void Update()
        {
            if (lobby != null && lobby.IsExitClosing)
            {
                return;
            }
            if (debugPanel != null && debugPanel.HasActiveSession)
            {
                showedSession = true;
            }
            if (showedSession && debugPanel != null && !debugPanel.HasActiveSession)
            {
                SetSessionPanelVisible(false);
            }
            Keyboard keyboard = Keyboard.current;
            if (Debug.isDebugBuild && keyboard != null && keyboard.f8Key.wasPressedThisFrame)
            {
                if (showedSession && useDevelopmentLobby && debugPanel.HasActiveSession)
                {
                    SetConnectedPanel(debugPanel.enabled);
                }
                else if (CanTogglePreview())
                {
                    TogglePreview();
                }
            }
        }

        /// <summary>Offers a clickable debug toggle in editor and development builds.</summary>
        private void OnGUI()
        {
            if (!Debug.isDebugBuild || !CanTogglePreview())
            {
                return;
            }

            string label = "Panel de pruebas";
            if (debugPanel.enabled)
            {
                label = "Volver al menu";
            }

            if (GUI.Button(new Rect(Screen.width - 164, Screen.height - 37, 152, 25), label))
            {
                TogglePreview();
            }
        }

        /// <summary>Keeps the debug toggle off sibling frontend screens.</summary>
        private bool CanTogglePreview()
        {
            return restoreDebugPanel && debugPanel != null && !debugPanel.HasActiveSession && (menu.activeSelf || debugPanel.enabled);
        }

        /// <summary>Shows only one of the two presentations at a time.</summary>
        private void TogglePreview()
        {
            if (restoreDebugPanel && debugPanel != null && menu != null)
            {
                SetSessionPanelVisible(!debugPanel.enabled);
            }
        }

        /// <summary>Shows the existing lobby after a successful public operation.</summary>
        public void ShowSessionPanel()
        {
            if (restoreDebugPanel && debugPanel != null && menu != null)
            {
                SetConnectedPanel(useDevelopmentLobby);
            }
        }

        /// <summary>Switches between the two frontend presentations.</summary>
        private void SetSessionPanelVisible(bool visible)
        {
            showedSession = false;
            if (lobby != null)
            {
                lobby.gameObject.SetActive(false);
            }
            debugPanel.enabled = visible;
            menu.SetActive(!visible);
        }

        /// <summary>Shows one connected presentation without changing the underlying session.</summary>
        private void SetConnectedPanel(bool visual)
        {
            bool showLobby = visual && lobby != null && sessions != null;
            debugPanel.enabled = !showLobby;
            menu.SetActive(false);
            if (lobby != null)
            {
                lobby.gameObject.SetActive(showLobby);
            }
            if (showLobby)
            {
                lobby.Bind(sessions);
            }
            showedSession = true;
        }

        /// <summary>Restores the debug panel when leaving the frontend.</summary>
        private void OnDestroy()
        {
            if (restoreDebugPanel && debugPanel != null)
            {
                debugPanel.enabled = true;
            }
        }
    }
}
