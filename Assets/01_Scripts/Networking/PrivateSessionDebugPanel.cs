using System.Threading.Tasks;
using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace AquaVex.Networking
{
    /// <summary>Presents temporary menu, lobby, match controls and test results.</summary>
    public sealed class PrivateSessionDebugPanel : MonoBehaviour
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private PrivateSessionController service;
        private string code = "";
        private bool settings;

        internal bool IsVisible { get; private set; }

        /// <summary>Connects the presenter to the local session service.</summary>
        private void Awake()
        {
            service = GetComponent<PrivateSessionController>();
            code = service.GenerateRoomCode();
        }

        /// <summary>Shows or hides the diagnostic controls on explicit request.</summary>
        internal void SetVisible(bool visible)
        {
            IsVisible = visible;
        }

        /// <summary>Allows QA to open match tools after Frontend has been unloaded.</summary>
        private void Update()
        {
            if (SceneManager.GetActiveScene().name != "NavalArena")
            {
                return;
            }
            if (!service.TryGetLobby(out NetworkSessionState state, out _) ||
                state.Phase != 2 || service.IsBusy || state.Runner.IsSceneManagerBusy)
            {
                SetVisible(false);
                return;
            }
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f8Key.wasPressedThisFrame)
            {
                SetVisible(!IsVisible);
            }
        }

        /// <summary>Displays session state and submits explicit user actions.</summary>
        private void OnGUI()
        {
            if (!IsVisible)
            {
                return;
            }
            GUILayout.BeginArea(new Rect(20, 20, 440, 650), GUI.skin.box);
            GUILayout.Label("AquaVex | Low Poly Sci-Fi Naval");
            GUILayout.Label(service.StatusMessage);
            if (service.IsConnected)
            {
                DrawRoom();
            }
            else
            {
                code = GUILayout.TextField(code, 12);
                GUI.enabled = !service.IsBusy;
                if (GUILayout.Button("Create private room"))
                {
                    Task<bool> operation = service.StartHostAsync(code);
                }
                if (GUILayout.Button("Join by code"))
                {
                    Task<bool> operation = service.JoinClientAsync(code);
                }
                GUI.enabled = true;
            }
            settings = GUILayout.Toggle(settings, "Basic settings");
            if (settings)
            {
                GUILayout.Label("Local audio volume");
                float volume = GUILayout.HorizontalSlider(AudioListener.volume, 0, 1);
                if (!Mathf.Approximately(volume, AudioListener.volume))
                {
                    AquaVex.UI.Frontend.LocalPlayerPreferences.SetVolume(volume);
                }
            }
            GUILayout.EndArea();
        }

        /// <summary>Shows authoritative lobby configuration and test match actions.</summary>
        private void DrawRoom()
        {
            GUILayout.Label("Room: " + service.ActiveRoomCode);
            NetworkSessionState state = Object.FindAnyObjectByType<NetworkSessionState>();
            if (state == null || !state.Object.IsValid)
            {
                GUILayout.Label("Synchronizing room...");
                return;
            }
            GUILayout.Label("Phase: " + GetPhaseName(state.Phase) + " | Round: " + state.Round);
            GUILayout.Label("Map: NavalArena | Mode: " + state.TeamSize + " vs " + state.TeamSize);
            GUILayout.Label("Players: " + state.Members.Count + "/" + LobbyRules.GetCapacity(state.TeamSize));
            foreach (var entry in state.Members)
            {
                string role = "Client";
                if (entry.Key == state.Host)
                {
                    role = "Host";
                }
                GUILayout.Label(entry.Value.DisplayName.Value + " | " + entry.Key + " | " + role + " | Team " + entry.Value.Team + " | Ready: " + entry.Value.Ready);
            }
            NetworkRunner runner = state.Runner;
            if (state.Phase == 0)
            {
                for (int size = 1; size <= 3; size++)
                {
                    LobbyBlock modeBlock = state.GetModeBlock(size);
                    GUI.enabled = modeBlock == LobbyBlock.None;
                    string modeLabel = size + " vs " + size;
                    if (modeBlock != LobbyBlock.None)
                    {
                        modeLabel += " - " + modeBlock;
                    }
                    if (GUILayout.Button(modeLabel))
                    {
                        state.SetMode(size);
                    }
                }
                GUI.enabled = true;
                if (GUILayout.Button("Select Team A"))
                {
                    state.RPC_SelectTeam(1);
                }
                if (GUILayout.Button("Select Team B"))
                {
                    state.RPC_SelectTeam(2);
                }
                LobbyMember member;
                if (state.Members.TryGet(runner.LocalPlayer, out member))
                {
                    GUI.enabled = LobbyRules.CanSetReady(member.Team);
                    if (GUILayout.Button("Toggle ready"))
                    {
                        state.RPC_SetReady(!member.Ready);
                    }
                }
                LobbyBlock startBlock = state.GetStartBlock();
                if (service.IsHost && startBlock != LobbyBlock.None)
                {
                    GUILayout.Label("Start blocked: " + startBlock);
                }
                GUI.enabled = startBlock == LobbyBlock.None;
                if (GUILayout.Button("Start match"))
                {
                    runner.GetComponent<SessionMatchManager>().StartMatch();
                }
                GUI.enabled = true;
            }
            if (state.Phase == 2 && service.IsHost && GUILayout.Button("TEST ONLY: finish match"))
            {
                SetVisible(false);
                runner.GetComponent<SessionMatchManager>().FinishTestMatch();
            }
            if (state.Phase == 4)
            {
                GUILayout.Label("TEST RESULTS: no winner. Returning to lobby...");
            }
            if (GUILayout.Button("Leave room"))
            {
                Task operation = service.DisconnectAsync();
            }
        }

        /// <summary>Provides a readable label for the synchronized session phase.</summary>
        private string GetPhaseName(int phase)
        {
            switch (phase)
            {
                case 0:
                    return "Lobby";
                case 1:
                    return "Loading map - waiting for participants";
                case 2:
                    return "Match";
                case 3:
                    return "Returning to frontend";
                case 4:
                    return "Test results";
                default:
                    return "Synchronizing";
            }
        }
#endif
    }
}
