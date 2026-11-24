using AquaVex.UI.Frontend;
using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquaVex.Networking
{
    /// <summary>Coordinates authoritative scene transitions and test match completion.</summary>
    public sealed class SessionMatchManager : MonoBehaviour
    {
        private NetworkRunner runner;
        private PrivateSessionController session;
        private int acknowledgedRound;
        private float resultsUntil;
        private bool sentLocalName;
        internal NetworkSessionState Lobby { get; set; }

        /// <summary>Finds the runner owned by this session.</summary>
        private void Awake()
        {
            runner = GetComponent<NetworkRunner>();
        }

        /// <summary>Connects this match to the controller that owns the runner.</summary>
        public void Initialize(PrivateSessionController controller)
        {
            session = controller;
        }

        /// <summary>Counts registered participants and pending seats for lobby validation.</summary>
        public int GetOccupiedSeatCount()
        {
            return session.GetOccupiedSeatCount();
        }

        /// <summary>Synchronizes identity and waits for explicit load confirmations.</summary>
        private void Update()
        {
            if (!runner.IsRunning)
            {
                return;
            }
            NetworkSessionState state = Lobby;
            if (state == null || !state.Object.IsValid)
            {
                return;
            }
            if (state.Phase == 1 && !runner.IsSceneManagerBusy && SceneManager.GetActiveScene().name == "NavalArena" && acknowledgedRound != state.Round)
            {
                acknowledgedRound = state.Round;
                state.RPC_Loaded(state.Round);
            }
            if (!runner.IsServer)
            {
                // Wait for the host membership snapshot before sending a reliable RPC.
                if (!sentLocalName && state.Members.ContainsKey(runner.LocalPlayer))
                {
                    sentLocalName = true;
                    state.RPC_RegisterDisplayName(LocalPlayerPreferences.GetPlayerName());
                }
                return;
            }
            if (state.Phase == 0 && runner.HasGivenUpReconnecting)
            {
                session.CloseUnavailableLobby();
                return;
            }
            if (state.Phase == 1 && !runner.IsSceneManagerBusy)
            {
                foreach (var member in state.Members)
                {
                    if (member.Value.LoadedRound != state.Round)
                    {
                        return;
                    }
                }
                runner.GetComponent<PrivateSessionShips>().SpawnPlayers(state);
                state.Phase = 2;
            }
            if (state.Phase == 3 && !runner.IsSceneManagerBusy && SceneManager.GetActiveScene().name == "Frontend")
            {
                state.Phase = 4;
                resultsUntil = Time.unscaledTime + 3.0f;
            }
            if (state.Phase == 4 && Time.unscaledTime >= resultsUntil)
            {
                state.ResetReady();
                state.Phase = 0;
                runner.SessionInfo.IsOpen = true;
            }
            state.PublishStartBlock();
        }

        /// <summary>Starts a valid lobby through Fusion scene synchronization.</summary>
        public void StartMatch()
        {
            NetworkSessionState state = Lobby;
            if (!runner.IsServer || state == null || state.Runner != runner || !state.Object.IsValid || state.GetStartBlock() != LobbyBlock.None)
            {
                return;
            }
            state.Round++;
            state.Phase = 1;
            runner.SessionInfo.IsOpen = false;
            runner.LoadScene(SceneRef.FromIndex(2), LoadSceneMode.Single);
        }

        /// <summary>Ends the test match without declaring a gameplay winner.</summary>
        public void FinishTestMatch()
        {
            NetworkSessionState state = Lobby;
            if (!runner.IsServer || state == null || state.Phase != 2)
            {
                return;
            }
            runner.GetComponent<PrivateSessionShips>().RemoveAll();
            state.Phase = 3;
            runner.LoadScene(SceneRef.FromIndex(1), LoadSceneMode.Single);
        }
    }
}
