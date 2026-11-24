using AquaVex.Networking;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AquaVex.UI.Frontend
{
    /// <summary>Switches between the visual menu and the existing session debug panel.</summary>
    internal sealed class SessionDebugMenuPreview : MonoBehaviour
    {
        [SerializeField] private GameObject menu;

        private PrivateSessionDebugPanel debugPanel;
        private bool restoreDebugPanel;
        private bool showedSession;

        /// <summary>Checks whether a session operation can take over the frontend.</summary>
        public bool CanOpenSettings()
        {
            return debugPanel == null || (!debugPanel.IsSessionBusy && !debugPanel.HasActiveSession);
        }

        /// <summary>Opens the visual menu after Bootstrap has created the debug panel.</summary>
        private void Start()
        {
            debugPanel = FindAnyObjectByType<PrivateSessionDebugPanel>();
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

        /// <summary>Toggles the debug panel and menu when F8 is pressed.</summary>
        private void Update()
        {
            if (debugPanel != null && debugPanel.HasActiveSession)
            {
                showedSession = true;
            }
            if (showedSession && debugPanel != null && !debugPanel.HasActiveSession)
            {
                SetSessionPanelVisible(false);
            }
            Keyboard keyboard = Keyboard.current;
            if (Debug.isDebugBuild && keyboard != null && keyboard.f8Key.wasPressedThisFrame && CanTogglePreview())
            {
                TogglePreview();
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
            return restoreDebugPanel && debugPanel != null && (menu.activeSelf || debugPanel.enabled);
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
                SetSessionPanelVisible(true);
                showedSession = true;
            }
        }

        /// <summary>Switches between the two frontend presentations.</summary>
        private void SetSessionPanelVisible(bool visible)
        {
            showedSession = false;
            debugPanel.enabled = visible;
            menu.SetActive(!visible);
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
