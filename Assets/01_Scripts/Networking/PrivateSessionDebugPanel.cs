using System.Threading.Tasks;
using UnityEngine;

namespace AquaVex.Networking
{
    /// <summary>
    /// Provides temporary controls for private session connection tests.
    /// </summary>
    public sealed class PrivateSessionDebugPanel : MonoBehaviour
    {
        private PrivateSessionController sessionController;
        private string roomCode = string.Empty;

        /// <summary>
        /// Initializes the temporary room code and controller reference.
        /// </summary>
        private void Awake()
        {
            sessionController = GetComponent<PrivateSessionController>();

            if (sessionController != null)
            {
                roomCode = sessionController.GenerateRoomCode();
            }
        }

        /// <summary>
        /// Draws the temporary Host Mode connection controls.
        /// </summary>
        private void OnGUI()
        {
            if (sessionController == null)
            {
                return;
            }

            GUILayout.BeginArea(new Rect(20.0f, 20.0f, 390.0f, 260.0f), GUI.skin.box);
            GUILayout.Label("AquaVex Private Session Test");
            GUILayout.Label("Photon Fusion 2.1.4 | Maximum players: 6");
            GUILayout.Space(8.0f);
            GUILayout.Label("Room code");
            roomCode = GUILayout.TextField(roomCode, 12);

            bool canStart = !sessionController.IsBusy && !sessionController.IsConnected;
            GUI.enabled = canStart;

            if (GUILayout.Button("Generate code"))
            {
                roomCode = sessionController.GenerateRoomCode();
            }

            if (GUILayout.Button("Create as Host"))
            {
                Task<bool> ignoredTask = sessionController.StartHostAsync(roomCode);
            }

            if (GUILayout.Button("Join as Client"))
            {
                Task<bool> ignoredTask = sessionController.JoinClientAsync(roomCode);
            }

            GUI.enabled = sessionController.IsConnected && !sessionController.IsBusy;

            if (GUILayout.Button("Disconnect"))
            {
                Task ignoredTask = sessionController.DisconnectAsync();
            }

            GUI.enabled = true;
            GUILayout.Space(8.0f);

            string peerRole = "Disconnected";

            if (sessionController.IsConnected)
            {
                peerRole = "Client";

                if (sessionController.IsHost)
                {
                    peerRole = "Host";
                }
            }

            GUILayout.Label("Role: " + peerRole);
            GUILayout.Label("Players: " + sessionController.ConnectedPlayerCount + "/6");
            GUILayout.Label("Status: " + sessionController.StatusMessage);
            GUILayout.EndArea();
        }
    }
}
