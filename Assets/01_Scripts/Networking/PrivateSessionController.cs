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
        private const int MinimumRoomCodeLength = 4;
        private const int MaximumRoomCodeLength = 12;
        private const int PublicRoomCodeLength = 8;
        private const int PublicRoomCreationAttempts = 4;
        private const string CreationTokenKey = "av_create";

        public enum SessionStartResult
        {
            Success,
            EmptyCode,
            InvalidLength,
            InvalidCharacters,
            Busy,
            AlreadyConnected,
            RoomNotFound,
            RoomClosed,
            RoomFull,
            RoomCodeInUse,
            ConnectionFailed,
            ConnectionRefused
        }

        private readonly LobbyAdmission admission = new LobbyAdmission();
        private NetworkRunner networkRunner;
        private NetworkRunner stoppingRunner;
        private NetworkSessionState hostLobby;
        private bool joinedAsClient;
        private bool leavingVoluntarily;
        private bool recoveringCloud;
        private bool loadingScene;
        private bool returningToMenu;
        private string sessionClosureNotice = string.Empty;
        private string activeRoomCode = string.Empty;
        private string statusMessage = "Ready.";

        public bool IsBusy { get; private set; }

        internal bool IsRecoveringCloud
        {
            get { return IsConnected && recoveringCloud && !networkRunner.HasGivenUpReconnecting; }
        }

        internal bool HasCloudSession
        {
            get { return IsConnected && !IsRecoveringCloud && networkRunner.IsInSession; }
        }

        internal bool HasLostCloudSession
        {
            get { return IsConnected && networkRunner.HasGivenUpReconnecting; }
        }

        internal enum Transition
        {
            None,
            Starting,
            LoadingArena,
            WaitingForPlayers,
            Returning,
            SynchronizingScene
        }

        /// <summary>Projects the replicated phase and the local scene state into transition feedback.</summary>
        internal Transition GetTransition()
        {
            if (returningToMenu)
            {
                return Transition.Returning;
            }
            if (!TryGetLobby(out NetworkSessionState state, out _))
            {
                if (IsConnected && loadingScene && !string.IsNullOrEmpty(activeRoomCode))
                {
                    return Transition.SynchronizingScene;
                }
                return Transition.None;
            }
            if (state.Phase == 3 || state.Phase == 4 ||
                (state.Phase == 0 && SceneManager.GetActiveScene().name == "NavalArena"))
            {
                return Transition.Returning;
            }
            if (state.Phase != 1)
            {
                return Transition.None;
            }

            if (SceneManager.GetActiveScene().name == "NavalArena" && !loadingScene && !networkRunner.IsSceneManagerBusy)
            {
                return Transition.WaitingForPlayers;
            }
            if (loadingScene || networkRunner.IsSceneManagerBusy)
            {
                return Transition.LoadingArena;
            }
            return Transition.Starting;
        }

        /// <summary>Clears the recovery flag after Fusion returns to the Photon room.</summary>
        private void Update()
        {
            if (recoveringCloud && networkRunner != null && networkRunner.IsInSession)
            {
                recoveringCloud = false;
            }
        }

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

        /// <summary>Checks whether a presentation belongs to the current running session.</summary>
        internal bool IsCurrentRunner(NetworkRunner runner)
        {
            return IsConnected && networkRunner == runner;
        }

        /// <summary>
        /// Exposes the lobby bound to the current local runner when it is valid.
        /// </summary>
        internal bool TryGetLobby(out NetworkSessionState state, out SessionMatchManager match)
        {
            state = null;
            match = null;
            if (!IsConnected || !networkRunner.TryGetComponent(out match))
            {
                return false;
            }
            state = match.Lobby;
            return state != null && state.Object != null && state.Object.IsValid;
        }

        /// <summary>Resolves the same authoritative lobby during an editable phase.</summary>
        internal bool TryGetModeLobby(NetworkSessionState expected, out NetworkSessionState actual)
        {
            actual = null;
            return !IsBusy && !IsRecoveringCloud && IsHost && TryGetLobby(out actual, out _) && actual == expected &&
                actual.HasStateAuthority && actual.Host == actual.Runner.LocalPlayer &&
                actual.TeamSize >= 1 && actual.TeamSize <= LobbyRules.MaximumPlayers / 2 &&
                actual.Phase == 0 && !actual.Runner.IsSceneManagerBusy;
        }

        /// <summary>Applies a mode on the current host runner and returns the authority verdict.</summary>
        internal LobbyBlock ApplyLobbyMode(NetworkSessionState expected, int size)
        {
            if (!TryGetModeLobby(expected, out NetworkSessionState actual))
            {
                return LobbyBlock.NotInLobby;
            }
            return actual.ApplyMode(size);
        }

        /// <summary>
        /// Generates a short room code for temporary private sessions.
        /// </summary>
        public string GenerateRoomCode()
        {
            string rawCode = Guid.NewGuid().ToString("N");
            return rawCode.Substring(0, PublicRoomCodeLength).ToUpperInvariant();
        }

        /// <summary>
        /// Starts a private session with this peer as host.
        /// </summary>
        public async Task<bool> StartHostAsync(string roomCode)
        {
            return await StartSessionAsync(GameMode.Host, roomCode, false) == SessionStartResult.Success;
        }

        /// <summary>
        /// Joins a private session with this peer as client.
        /// </summary>
        public async Task<bool> JoinClientAsync(string roomCode)
        {
            return await StartSessionAsync(GameMode.Client, roomCode, false) == SessionStartResult.Success;
        }

        /// <summary>Validates and joins an existing private room with a structured result.</summary>
        public Task<SessionStartResult> JoinPrivateRoomAsync(string roomCode)
        {
            return StartSessionAsync(GameMode.Client, roomCode, true);
        }

        /// <summary>Creates a public-flow private room and retries occupied identifiers.</summary>
        public async Task<SessionStartResult> CreatePrivateRoomAsync()
        {
            HashSet<string> attemptedCodes = new HashSet<string>();
            for (int attempt = 0; attempt < PublicRoomCreationAttempts; attempt++)
            {
                string code = GenerateRoomCode();
                if (!attemptedCodes.Add(code))
                {
                    continue;
                }

                SessionStartResult result = await StartSessionAsync(GameMode.Host, code, true);
                if (result != SessionStartResult.RoomCodeInUse)
                {
                    return result;
                }
            }

            return SessionStartResult.RoomCodeInUse;
        }

        /// <summary>
        /// Disconnects the active Fusion runner.
        /// </summary>
        public Task DisconnectAsync()
        {
            return StopSessionAsync(true);
        }

        /// <summary>Closes a host lobby whose original Photon room can no longer be reached.</summary>
        internal void CloseUnavailableLobby()
        {
            if (!IsBusy)
            {
                sessionClosureNotice = "Se perdi\u00f3 la conexi\u00f3n de la sala. Crea otra sala para compartir un nuevo c\u00f3digo.";
                _ = StopSessionAsync(false);
            }
        }

        /// <summary>Stops the runner while preserving whether the player chose to leave.</summary>
        private async Task StopSessionAsync(bool voluntary)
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
            leavingVoluntarily = voluntary;
            statusMessage = "Disconnecting...";
            NetworkRunner runnerToStop = networkRunner;
            stoppingRunner = runnerToStop;

            try
            {
                await runnerToStop.Shutdown(destroyGameObject: false);
            }
            catch (Exception exception)
            {
                statusMessage = "Disconnect failed: " + exception.Message;
            }
            finally
            {
                stoppingRunner = null;
                IsBusy = false;

                if (networkRunner == runnerToStop)
                {
                    bool interruptedLoad = loadingScene;
                    DestroyRunner();
                    StartCoroutine(ReturnToMenu(interruptedLoad));
                }
            }
        }

        /// <summary>
        /// Removes callback registration when this component is destroyed.
        /// </summary>
        private void OnDestroy()
        {
            NetworkRunner.CloudConnectionLost -= OnCloudConnectionLost;
            if (networkRunner != null)
            {
                networkRunner.RemoveCallbacks(this);
            }
        }

        /// <summary>
        /// Starts a Fusion peer with the requested session mode.
        /// </summary>
        private async Task<SessionStartResult> StartSessionAsync(GameMode gameMode, string roomCode, bool usePublicFormat)
        {
            if (IsBusy || returningToMenu)
            {
                statusMessage = "A connection operation is already running.";
                return SessionStartResult.Busy;
            }

            if (IsConnected)
            {
                statusMessage = "Disconnect before starting another session.";
                return SessionStartResult.AlreadyConnected;
            }

            string normalizedRoomCode = NormalizeRoomCode(roomCode);

            SessionStartResult validation = ValidateRoomCode(normalizedRoomCode, usePublicFormat);
            if (validation != SessionStartResult.Success)
            {
                statusMessage = "Invalid room code.";
                return validation;
            }

            int sceneIndex = SceneManager.GetActiveScene().buildIndex;

            if (sceneIndex < 0)
            {
                statusMessage = "The active scene must be enabled in Build Settings.";
                return SessionStartResult.ConnectionFailed;
            }

            NetworkSceneInfo sceneInfo = new NetworkSceneInfo();
            sceneInfo.AddSceneRef(SceneRef.FromIndex(sceneIndex), LoadSceneMode.Additive);
            DestroyRunner();
            CreateRunner();
            sessionClosureNotice = string.Empty;
            IsBusy = true;
            statusMessage = "Connecting...";

            string creationToken = string.Empty;
            Dictionary<string, SessionProperty> sessionProperties = null;
            if (usePublicFormat && gameMode == GameMode.Host)
            {
                creationToken = Guid.NewGuid().ToString("N");
                sessionProperties = new Dictionary<string, SessionProperty> { { CreationTokenKey, creationToken } };
            }

            byte[] connectionToken = null;
            if (gameMode == GameMode.Client)
            {
                connectionToken = Guid.NewGuid().ToByteArray();
            }

            NetworkRunner startingRunner = networkRunner;
            StartGameResult result;

            try
            {
                result = await startingRunner.StartGame(new StartGameArgs
                {
                    GameMode = gameMode,
                    SessionName = normalizedRoomCode,
                    SessionProperties = sessionProperties,
                    EnableClientSessionCreation = false,
                    ConnectionToken = connectionToken,
                    PlayerCount = LobbyRules.MaximumPlayers,
                    Scene = sceneInfo,
                    SceneManager = networkRunner.GetComponent<NetworkSceneManagerDefault>(),
                    IsVisible = false,
                    IsOpen = gameMode != GameMode.Host
                });
            }
            catch (Exception exception)
            {
                statusMessage = "Connection failed: " + exception.Message;
                IsBusy = false;
                DestroyRunner();
                return SessionStartResult.ConnectionFailed;
            }

            if (!result.Ok || networkRunner != startingRunner || !startingRunner.IsRunning)
            {
                statusMessage = "Connection failed: " + result.ShutdownReason + ". " + result.ErrorMessage;
                DestroyRunner();
                IsBusy = false;
                SessionStartResult failure = GetConnectionFailure(result.ShutdownReason);
                if (sessionProperties != null && (failure == SessionStartResult.RoomClosed || failure == SessionStartResult.RoomFull))
                {
                    return SessionStartResult.RoomCodeInUse;
                }
                return failure;
            }

            if (gameMode == GameMode.Host)
            {
                try
                {
                    if (sessionProperties != null && !OwnsCreatedRoom(creationToken))
                    {
                        await StopUnpublishedRoomAsync(startingRunner);
                        return SessionStartResult.RoomCodeInUse;
                    }
                    NetworkObject lobbyObject = startingRunner.Spawn(Resources.Load<NetworkObject>("NetworkSessionState"));
                    hostLobby = lobbyObject.GetComponent<NetworkSessionState>();
                    hostLobby.AddLobbyMember(startingRunner.LocalPlayer, UI.Frontend.LocalPlayerPreferences.GetPlayerName());
                    startingRunner.SessionInfo.IsOpen = true;
                }
                catch (Exception exception)
                {
                    await StopUnpublishedRoomAsync(startingRunner);
                    statusMessage = "Room initialization failed: " + exception.Message;
                    return SessionStartResult.ConnectionFailed;
                }
                finally
                {
                    IsBusy = false;
                }
            }
            IsBusy = false;
            joinedAsClient = gameMode == GameMode.Client;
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

            return SessionStartResult.Success;
        }

        /// <summary>Releases a rejected host runner even when Fusion reports a shutdown error.</summary>
        private async Task StopUnpublishedRoomAsync(NetworkRunner runner)
        {
            if (networkRunner != runner)
            {
                return;
            }
            try
            {
                await runner.Shutdown(destroyGameObject: false);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
            finally
            {
                if (networkRunner == runner)
                {
                    DestroyRunner();
                }
            }
        }

        /// <summary>Checks the creation marker received from Photon before spawning lobby state.</summary>
        private bool OwnsCreatedRoom(string creationToken)
        {
            return networkRunner.SessionInfo.Properties.TryGetValue(CreationTokenKey, out SessionProperty marker)
                && string.Equals((string)marker, creationToken, StringComparison.Ordinal);
        }

        /// <summary>Classifies a failed attempt for the session presentation.</summary>
        private static SessionStartResult GetConnectionFailure(ShutdownReason reason)
        {
            switch (reason)
            {
                case ShutdownReason.GameNotFound:
                    return SessionStartResult.RoomNotFound;
                case ShutdownReason.GameClosed:
                    return SessionStartResult.RoomClosed;
                case ShutdownReason.GameIsFull:
                    return SessionStartResult.RoomFull;
                case ShutdownReason.ConnectionRefused:
                    return SessionStartResult.ConnectionRefused;
                case ShutdownReason.GameIdAlreadyExists:
                    return SessionStartResult.RoomCodeInUse;
                default:
                    return SessionStartResult.ConnectionFailed;
            }
        }

        /// <summary>
        /// Creates and registers a fresh network runner.
        /// </summary>
        private void CreateRunner()
        {
            GameObject runnerObject = new GameObject("AquaVex NetworkRunner");
            NetworkRunner.CloudConnectionLostCurrentMode = NetworkRunner.CloudConnectionLostMode.QuickRejoin;
            networkRunner = runnerObject.AddComponent<NetworkRunner>();
            runnerObject.AddComponent<NetworkSceneManagerDefault>();
            runnerObject.AddComponent<PrivateSessionShips>();
            runnerObject.AddComponent<SessionMatchManager>().Initialize(this);
            networkRunner.ProvideInput = false;
            networkRunner.AddCallbacks(this);
            NetworkRunner.CloudConnectionLost += OnCloudConnectionLost;
        }

        /// <summary>Records Fusion's recovery notification for the current runner only.</summary>
        private void OnCloudConnectionLost(NetworkRunner runner, ShutdownReason reason, bool reconnecting)
        {
            if (networkRunner == runner)
            {
                recoveringCloud = reconnecting;
            }
        }

        /// <summary>Removes the current runner and releases its local session state.</summary>
        private void DestroyRunner()
        {
            if (networkRunner != null)
            {
                NetworkRunner.CloudConnectionLost -= OnCloudConnectionLost;
                networkRunner.RemoveCallbacks(this);
                Destroy(networkRunner.gameObject);
            }
            networkRunner = null;
            recoveringCloud = false;
            loadingScene = false;
            hostLobby = null;
            joinedAsClient = false;
            leavingVoluntarily = false;
            admission.Clear();
            activeRoomCode = string.Empty;
            ConnectedPlayerCount = 0;
        }

        /// <summary>Returns a closure message once to the active frontend.</summary>
        public string ConsumeSessionClosureNotice()
        {
            string notice = sessionClosureNotice;
            sessionClosureNotice = string.Empty;
            return notice;
        }

        /// <summary>Counts registered members and attempts that have not registered yet.</summary>
        public int GetOccupiedSeatCount()
        {
            return hostLobby.Members.Count + admission.GetPendingCount(Time.realtimeSinceStartupAsDouble);
        }

        /// <summary>Counts peers that are still part of the session.</summary>
        private static int CountCommittedPlayers(NetworkRunner runner)
        {
            int count = 0;
            foreach (PlayerRef player in runner.CommittedPlayers)
            {
                count++;
            }
            return count;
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
        private static SessionStartResult ValidateRoomCode(string roomCode, bool usePublicFormat)
        {
            if (roomCode.Length == 0)
            {
                return SessionStartResult.EmptyCode;
            }
            if (usePublicFormat && roomCode.Length != PublicRoomCodeLength)
            {
                return SessionStartResult.InvalidLength;
            }
            if (!usePublicFormat && (roomCode.Length < MinimumRoomCodeLength || roomCode.Length > MaximumRoomCodeLength))
            {
                return SessionStartResult.InvalidLength;
            }

            for (int index = 0; index < roomCode.Length; index++)
            {
                char character = roomCode[index];
                if (usePublicFormat)
                {
                    bool isDigit = character >= '0' && character <= '9';
                    bool isHexLetter = character >= 'A' && character <= 'F';
                    if (!isDigit && !isHexLetter)
                    {
                        return SessionStartResult.InvalidCharacters;
                    }
                }
                else if (!char.IsLetterOrDigit(character))
                {
                    return SessionStartResult.InvalidCharacters;
                }
            }

            return SessionStartResult.Success;
        }

        /// <summary>Updates the connected participant count from Fusion.</summary>
        private void UpdateConnectedPlayerCount(NetworkRunner runner)
        {
            ConnectedPlayerCount = CountCommittedPlayers(runner);
        }

        /// <summary>Registers a remote player only after consuming their live reservation.</summary>
        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
            if (runner != networkRunner)
            {
                return;
            }
            if (runner.IsServer && player != runner.LocalPlayer)
            {
                if (!TryGetAdmissionToken(runner.GetPlayerConnectionToken(player), out Guid token)
                    || !admission.TryConsume(token, Time.realtimeSinceStartupAsDouble)
                    || hostLobby == null || !hostLobby.Object.IsValid || hostLobby.Phase != 0
                    || hostLobby.Members.Count >= LobbyRules.GetCapacity(hostLobby.TeamSize))
                {
                    runner.Disconnect(player);
                    return;
                }
                hostLobby.AddLobbyMember(player, string.Empty);
            }
            UpdateConnectedPlayerCount(runner);
            statusMessage = "Player joined. Connected players: " + ConnectedPlayerCount + ".";
        }

        /// <summary>Removes a departing participant and their ship from the active session.</summary>
        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
        {
            if (runner != networkRunner)
            {
                return;
            }
            if (runner.IsServer)
            {
                runner.GetComponent<PrivateSessionShips>().RemovePlayer(player);
                if (hostLobby != null && hostLobby.Object.IsValid)
                {
                    hostLobby.Members.Remove(player);
                }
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

        /// <summary>Schedules local shutdown when an established client loses the host.</summary>
        public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
        {
            if (networkRunner != runner)
            {
                return;
            }
            statusMessage = "Disconnected: " + reason + ".";
            if (joinedAsClient && !leavingVoluntarily)
            {
                StartCoroutine(CloseAfterHostLoss(runner));
            }
        }

        /// <summary>Waits for Fusion to finish dispatching disconnection callbacks before closing.</summary>
        private System.Collections.IEnumerator CloseAfterHostLoss(NetworkRunner runner)
        {
            yield return null;
            if (networkRunner == runner && joinedAsClient && !IsBusy)
            {
                _ = StopSessionAsync(false);
            }
        }

        /// <summary>
        /// Records a failed connection attempt.
        /// </summary>
        public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
        {
            statusMessage = "Connection failed: " + reason + ".";
        }

        /// <summary>Reserves a seat before accepting a remote connection in the lobby.</summary>
        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
        {
            if (runner == networkRunner && runner.IsServer && hostLobby != null && hostLobby.Object.IsValid
                && hostLobby.Phase == 0 && !runner.IsSceneManagerBusy && runner.SessionInfo.IsOpen
                && TryGetAdmissionToken(token, out Guid attempt))
            {
                int registered = hostLobby.Members.Count;
                int capacity = LobbyRules.GetCapacity(hostLobby.TeamSize);
                NetworkConfiguration config = runner.Config.Network;
                double lifetime = config.ConnectionTimeout + config.ConnectAttempts * config.ConnectInterval;
                if (admission.TryReserve(attempt, request.RemoteAddress.ToString(), registered, capacity,
                    Time.realtimeSinceStartupAsDouble, lifetime))
                {
                    request.Accept();
                    return;
                }
            }
            request.Refuse();
        }

        /// <summary>Reads the attempt identifier carried by Fusion's connection token.</summary>
        private static bool TryGetAdmissionToken(byte[] token, out Guid attempt)
        {
            attempt = Guid.Empty;
            if (token == null || token.Length != 16)
            {
                return false;
            }
            attempt = new Guid(token);
            return attempt != Guid.Empty;
        }

        /// <summary>Clears the stopped runner and reports an involuntary session closure.</summary>
        public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
        {
            if (networkRunner != runner)
            {
                return;
            }
            if (joinedAsClient && !leavingVoluntarily)
            {
                sessionClosureNotice = "Se cerr\u00f3 la sala o se perdi\u00f3 la conexi\u00f3n con el anfitri\u00f3n.";
            }
            statusMessage = "Session closed: " + shutdownReason + ".";
            if (stoppingRunner == runner)
            {
                return;
            }
            bool interruptedLoad = loadingScene && !string.IsNullOrEmpty(activeRoomCode);
            DestroyRunner();
            StartCoroutine(ReturnToMenu(interruptedLoad));
        }

        /// <summary>Returns locally only after the network session has shut down.</summary>
        private System.Collections.IEnumerator ReturnToMenu(bool interruptedLoad)
        {
            if (returningToMenu || (!interruptedLoad && SceneManager.GetActiveScene().name == "Frontend"))
            {
                yield break;
            }
            returningToMenu = true;
            try
            {
                yield return null;
                if (networkRunner == null && (interruptedLoad || SceneManager.GetActiveScene().name != "Frontend"))
                {
                    yield return SceneManager.LoadSceneAsync(1);
                }
            }
            finally
            {
                returningToMenu = false;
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
        /// Leaves the closed session without transferring host authority.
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
        /// Tracks local loading for the current Fusion runner.
        /// </summary>
        public void OnSceneLoadStart(NetworkRunner runner)
        {
            if (networkRunner == runner)
            {
                loadingScene = true;
            }
        }

        /// <summary>
        /// Clears local loading after Fusion finishes the scene operation.
        /// </summary>
        public void OnSceneLoadDone(NetworkRunner runner)
        {
            if (networkRunner == runner)
            {
                loadingScene = false;
            }
        }
    }
}
