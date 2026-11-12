using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Fusion;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquaVex.Networking
{
    /// <summary>
    /// Manages the temporary private Fusion session flow.
    /// </summary>
    public sealed class PrivateSessionController : MonoBehaviour, INetworkRunnerCallbacks
    {
        private const int MaximumPlayerCount = 6;
        private const int MinimumRoomCodeLength = 4;
        private const int MaximumRoomCodeLength = 12;

        private NetworkRunner networkRunner;
        private string activeRoomCode = string.Empty;
        private string statusMessage = "Ready.";

        public bool IsBusy { get; private set; }

        public int ConnectedPlayerCount { get; private set; }

        public string ActiveRoomCode
        {
            get
            {
                return activeRoomCode;
            }
        }

        public string StatusMessage
        {
            get
            {
                return statusMessage;
            }
        }

        public bool IsConnected
        {
            get
            {
                return networkRunner != null && networkRunner.IsRunning;
            }
        }

        public bool IsHost
        {
            get
            {
                return IsConnected && networkRunner.IsServer;
            }
        }

        /// <summary>
        /// Generates a short room code for temporary private sessions.
        /// </summary>
        public string GenerateRoomCode()
        {
            string rawCode = Guid.NewGuid().ToString("N");
            return rawCode.Substring(0, 8).ToUpperInvariant();
        }

        /// <summary>
        /// Starts a private session with this peer as host.
        /// </summary>
        public Task<bool> StartHostAsync(string roomCode)
        {
            return StartSessionAsync(GameMode.Host, roomCode);
        }

        /// <summary>
        /// Joins a private session with this peer as client.
        /// </summary>
        public Task<bool> JoinClientAsync(string roomCode)
        {
            return StartSessionAsync(GameMode.Client, roomCode);
        }

        /// <summary>
        /// Disconnects the active Fusion runner.
        /// </summary>
        public async Task DisconnectAsync()
        {
            if (IsBusy)
            {
                return;
            }

            if (networkRunner == null)
            {
                statusMessage = "No active connection.";
                return;
            }

            IsBusy = true;
            statusMessage = "Disconnecting...";
            NetworkRunner runnerToStop = networkRunner;

            try
            {
                await runnerToStop.Shutdown();
            }
            catch (Exception exception)
            {
                statusMessage = "Disconnect failed: " + exception.Message;
            }
            finally
            {
                IsBusy = false;

                if (networkRunner == runnerToStop)
                {
                    DestroyRunner();
                }
            }
        }

        /// <summary>
        /// Removes callback registration when this component is destroyed.
        /// </summary>
        private void OnDestroy()
        {
            if (networkRunner != null)
            {
                networkRunner.RemoveCallbacks(this);
            }
        }

        /// <summary>
        /// Starts a Fusion peer with the requested session mode.
        /// </summary>
        private async Task<bool> StartSessionAsync(GameMode gameMode, string roomCode)
        {
            if (IsBusy)
            {
                statusMessage = "A connection operation is already running.";
                return false;
            }

            if (IsConnected)
            {
                statusMessage = "Disconnect before starting another session.";
                return false;
            }

            string normalizedRoomCode = NormalizeRoomCode(roomCode);

            if (!IsRoomCodeValid(normalizedRoomCode))
            {
                statusMessage = "Room code must contain 4 to 12 letters or numbers.";
                return false;
            }

            int sceneIndex = SceneManager.GetActiveScene().buildIndex;

            if (sceneIndex < 0)
            {
                statusMessage = "The active scene must be enabled in Build Settings.";
                return false;
            }

            NetworkSceneInfo sceneInfo = new NetworkSceneInfo();
            sceneInfo.AddSceneRef(SceneRef.FromIndex(sceneIndex), LoadSceneMode.Additive);
            DestroyRunner();
            CreateRunner();
            IsBusy = true;
            statusMessage = "Connecting...";

            StartGameResult result;

            try
            {
                result = await networkRunner.StartGame(new StartGameArgs
                {
                    GameMode = gameMode,
                    SessionName = normalizedRoomCode,
                    PlayerCount = MaximumPlayerCount,
                    Scene = sceneInfo,
                    SceneManager = networkRunner.GetComponent<NetworkSceneManagerDefault>(),
                    IsVisible = false,
                    IsOpen = true
                });
            }
            catch (Exception exception)
            {
                statusMessage = "Connection failed: " + exception.Message;
                IsBusy = false;
                DestroyRunner();
                return false;
            }

            IsBusy = false;

            if (!result.Ok)
            {
                statusMessage = "Connection failed: " + result.ShutdownReason + ". " + result.ErrorMessage;
                DestroyRunner();
                return false;
            }

            if (gameMode == GameMode.Host)
            {
                try
                {
                    networkRunner.Spawn(Resources.Load<NetworkObject>("NetworkSessionState"));
                }
                catch (Exception exception)
                {
                    await networkRunner.Shutdown();
                    statusMessage = "Room initialization failed: " + exception.Message;
                    return false;
                }
            }
            activeRoomCode = normalizedRoomCode;
            UpdateConnectedPlayerCount(networkRunner);

            if (gameMode == GameMode.Host)
            {
                statusMessage = "Hosting private room " + activeRoomCode + ".";
            }
            else
            {
                statusMessage = "Joined private room " + activeRoomCode + ".";
            }

            return true;
        }

        /// <summary>
        /// Creates and registers a fresh network runner.
        /// </summary>
        private void CreateRunner()
        {
            GameObject runnerObject = new GameObject("AquaVex NetworkRunner");
            networkRunner = runnerObject.AddComponent<NetworkRunner>();
            runnerObject.AddComponent<NetworkSceneManagerDefault>();
            runnerObject.AddComponent<PrivateSessionShips>();
            runnerObject.AddComponent<SessionMatchManager>();
            networkRunner.ProvideInput = false;
            networkRunner.AddCallbacks(this);
        }

        /// <summary>
        /// Removes the current network runner object.
        /// </summary>
        private void DestroyRunner()
        {
            if (networkRunner == null)
            {
                return;
            }

            networkRunner.RemoveCallbacks(this);
            Destroy(networkRunner.gameObject);
            networkRunner = null;
            activeRoomCode = string.Empty;
            ConnectedPlayerCount = 0;
        }

        /// <summary>
        /// Normalizes a room code for consistent session lookup.
        /// </summary>
        private string NormalizeRoomCode(string roomCode)
        {
            if (string.IsNullOrWhiteSpace(roomCode))
            {
                return string.Empty;
            }

            return roomCode.Trim().ToUpperInvariant();
        }

        /// <summary>
        /// Checks whether a room code uses the supported format.
        /// </summary>
        private bool IsRoomCodeValid(string roomCode)
        {
            if (roomCode.Length < MinimumRoomCodeLength || roomCode.Length > MaximumRoomCodeLength)
            {
                return false;
            }

            for (int index = 0; index < roomCode.Length; index++)
            {
                if (!char.IsLetterOrDigit(roomCode[index]))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Counts the players currently exposed by the runner.
        /// </summary>
        private void UpdateConnectedPlayerCount(NetworkRunner runner)
        {
            int playerCount = 0;

            foreach (PlayerRef player in runner.ActivePlayers)
            {
                playerCount++;
            }

            ConnectedPlayerCount = playerCount;
        }

        /// <summary>
        /// Updates the temporary status when a player joins.
        /// </summary>
        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
            UpdateConnectedPlayerCount(runner);
            statusMessage = "Player joined. Connected players: " + ConnectedPlayerCount + ".";
        }

        /// <summary>
        /// Updates the temporary status when a player leaves.
        /// </summary>
        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
        {
            runner.GetComponent<PrivateSessionShips>().RemovePlayer(player);
            NetworkSessionState state = UnityEngine.Object.FindAnyObjectByType<NetworkSessionState>();
            if (runner.IsServer && state != null)
            {
                state.Members.Remove(player);
            }
            UpdateConnectedPlayerCount(runner);
            statusMessage = "Player left. Connected players: " + ConnectedPlayerCount + ".";
        }

        /// <summary>
        /// Records successful connection to a server or host.
        /// </summary>
        public void OnConnectedToServer(NetworkRunner runner)
        {
            statusMessage = "Connected to session.";
        }

        /// <summary>
        /// Records a server or host disconnection.
        /// </summary>
        public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
        {
            statusMessage = "Disconnected: " + reason + ".";
        }

        /// <summary>
        /// Records a failed connection attempt.
        /// </summary>
        public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
        {
            statusMessage = "Connection failed: " + reason + ".";
        }

        /// <summary>
        /// Accepts connection requests while the private session has capacity.
        /// </summary>
        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
        {
            if (runner.IsServer && ConnectedPlayerCount < MaximumPlayerCount && runner.SessionInfo.IsOpen)
            {
                request.Accept();
                return;
            }

            request.Refuse();
        }

        /// <summary>
        /// Clears local session state after runner shutdown.
        /// </summary>
        public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
        {
            statusMessage = "Session closed. The host left or the connection ended: " + shutdownReason + ".";
            StartCoroutine(ReturnToMenu());
            ConnectedPlayerCount = 0;
            activeRoomCode = string.Empty;

            if (networkRunner == runner)
            {
                networkRunner.RemoveCallbacks(this);
                Destroy(networkRunner.gameObject);
                networkRunner = null;
            }
        }

        /// <summary>Returns locally only after the network session has shut down.</summary>
        private System.Collections.IEnumerator ReturnToMenu()
        {
            yield return null;
            if (networkRunner == null && SceneManager.GetActiveScene().name != "Frontend")
            {
                SceneManager.LoadScene(1);
            }
        }

        /// <summary>
        /// Leaves input collection empty until player controls are implemented.
        /// </summary>
        public void OnInput(NetworkRunner runner, NetworkInput input)
        {
        }

        /// <summary>
        /// Ignores missing input until player controls are implemented.
        /// </summary>
        public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
        {
        }

        /// <summary>
        /// Ignores session list updates because rooms join by explicit code.
        /// </summary>
        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
        {
        }

        /// <summary>
        /// Ignores custom authentication data in this connection prototype.
        /// </summary>
        public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
        {
        }

        /// <summary>
        /// Leaves host migration unresolved for the dedicated follow-up task.
        /// </summary>
        public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
        {
            statusMessage = "Host migration is not configured.";
        }

        /// <summary>
        /// Ignores reliable payloads until a gameplay message requires them.
        /// </summary>
        public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data)
        {
        }

        /// <summary>
        /// Ignores reliable transfer progress until payloads are implemented.
        /// </summary>
        public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
        {
        }

        /// <summary>
        /// Ignores user simulation messages until gameplay requires them.
        /// </summary>
#pragma warning disable CS0618
        public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
        {
        }
#pragma warning restore CS0618

        /// <summary>
        /// Ignores area entry until interest management is implemented.
        /// </summary>
        public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject networkObject, PlayerRef player)
        {
        }

        /// <summary>
        /// Ignores area exit until interest management is implemented.
        /// </summary>
        public void OnObjectExitAOI(NetworkRunner runner, NetworkObject networkObject, PlayerRef player)
        {
        }

        /// <summary>
        /// Ignores scene load start because this increment does not change scenes.
        /// </summary>
        public void OnSceneLoadStart(NetworkRunner runner)
        {
        }

        /// <summary>
        /// Ignores scene load completion because this increment does not change scenes.
        /// </summary>
        public void OnSceneLoadDone(NetworkRunner runner)
        {
        }
    }
}
