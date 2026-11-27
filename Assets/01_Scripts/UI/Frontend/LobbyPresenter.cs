using AquaVex.Networking;
using Fusion;
using UnityEngine;

namespace AquaVex.UI.Frontend
{
    /// <summary>Binds the view to the runner owned by the current private session.</summary>
    public sealed class LobbyPresenter : MonoBehaviour
    {
        private const float RefreshInterval = 0.10f;
        private const float RequestTimeout = 2f;

        [SerializeField] private LobbyView view;
        [SerializeField] private LobbyModeModalPresenter modeModal;
        [SerializeField] private LobbyExitModalPresenter exitModal;

        internal bool IsExitClosing { get { return exitModal != null && exitModal.IsClosing; } }

        private LobbyDisplay current = new LobbyDisplay();
        private LobbyDisplay next = new LobbyDisplay();
        private PrivateSessionController sessions;
        private NetworkSessionState observedLobby;
        private NetworkRunner displayedRunner;
        private float refreshAt;
        private float requestUntil;
        private float copiedUntil;
        private int requestedTeam;
        private bool requestedReady;
        private bool readyRequest;
        private bool initialized;

        /// <summary>Connects only the controls supported in this stage.</summary>
        private void OnEnable()
        {
            view.TeamA.onClick.AddListener(SelectTeamA);
            view.TeamB.onClick.AddListener(SelectTeamB);
            view.Ready.onClick.AddListener(ToggleReady);
            view.StartMatch.onClick.AddListener(StartMatch);
            view.Copy.onClick.AddListener(CopyRoomCode);
            view.ChangeMode.onClick.AddListener(OpenMode);
            view.Leave.onClick.AddListener(OpenExit);
        }

        /// <summary>Starts observing the supplied session and immediately hides unconfirmed data.</summary>
        internal void Bind(PrivateSessionController service)
        {
            sessions = service;
            initialized = false;
            refreshAt = 0f;
            Refresh();
        }

        /// <summary>Unbinds the current room and releases the control listeners.</summary>
        private void OnDisable()
        {
            view.TeamA.onClick.RemoveListener(SelectTeamA);
            view.TeamB.onClick.RemoveListener(SelectTeamB);
            view.Ready.onClick.RemoveListener(ToggleReady);
            view.StartMatch.onClick.RemoveListener(StartMatch);
            view.Copy.onClick.RemoveListener(CopyRoomCode);
            view.ChangeMode.onClick.RemoveListener(OpenMode);
            view.Leave.onClick.RemoveListener(OpenExit);
            if (exitModal != null)
            {
                exitModal.Close();
            }
            if (modeModal != null)
            {
                modeModal.CloseModal();
            }
            if (sessions != null)
            {
                view.Clear();
            }
            sessions = null;
            observedLobby = null;
            displayedRunner = null;
            copiedUntil = 0f;
            ClearRequest();
            current.Reset();
            next.Reset();
        }

        /// <summary>Polls confirmed state at a bounded rate while the real lobby is bound.</summary>
        private void Update()
        {
            if (sessions != null && Time.unscaledTime >= refreshAt)
            {
                Refresh();
            }
        }

        /// <summary>Opens the mode draft on the active host lobby.</summary>
        private void OpenMode()
        {
            if (!view.HasOpenModal && modeModal != null && TryGetActionState(out NetworkSessionState state, out _, out _))
            {
                modeModal.Open(sessions, state, view);
            }
        }

        /// <summary>Opens exit confirmation for the current participant.</summary>
        private void OpenExit()
        {
            if (!view.HasOpenModal && exitModal != null && TryGetActionState(out NetworkSessionState state, out _, out _))
            {
                exitModal.Open(sessions, state, view);
            }
        }

        /// <summary>Builds and applies a snapshot for the currently valid runner only.</summary>
        private void Refresh()
        {
            float now = Time.unscaledTime;
            refreshAt = now + RefreshInterval;
            next.Reset();
            next.Host = sessions.IsHost;
            bool recovering = sessions.IsRecoveringCloud;
            bool transitioning = sessions.GetTransition() != PrivateSessionController.Transition.None;
            if (!recovering && sessions.TryGetLobby(out NetworkSessionState state, out _) && TryGetLocalMember(state, out LobbyMember local))
            {
                if (observedLobby != state)
                {
                    copiedUntil = 0f;
                    ClearRequest();
                    observedLobby = state;
                }
                if (now >= requestUntil || state.Phase != 0 ||
                    (requestedTeam != 0 && local.Team == requestedTeam) || (readyRequest && local.Ready == requestedReady))
                {
                    ClearRequest();
                }
                Capture(state, local, now, transitioning);
                displayedRunner = state.Runner;
            }
            else
            {
                observedLobby = null;
                copiedUntil = 0f;
                ClearRequest();
                next.Message = "Sincronizando sala…";
                if (sessions.IsCurrentRunner(displayedRunner) && (recovering || current.RoomDataStale) && !sessions.HasLostCloudSession)
                {
                    next.KeepRoomData(current);
                }
                else
                {
                    displayedRunner = null;
                }
                if (recovering)
                {
                    next.Connection = "RECONECTANDO";
                    next.Message = "Reconectando…";
                }
                else if (!sessions.IsConnected)
                {
                    next.Connection = "CONECTANDO";
                    next.Message = "Conectando con la sala";
                }
            }
            next.TransitionCovered = transitioning;

            if (!initialized || !next.Matches(current))
            {
                view.Render(next);
                LobbyDisplay previous = current;
                current = next;
                next = previous;
                initialized = true;
            }
        }

        /// <summary>Projects replicated session data and rules onto the view's snapshot.</summary>
        private void Capture(NetworkSessionState state, LobbyMember local, float now, bool transitioning)
        {
            PlayerRef identity = state.Runner.LocalPlayer;
            foreach (var entry in state.Members)
            {
                next.AddSeat(new LobbySeat
                {
                    Id = entry.Key.AsIndex, Name = entry.Value.DisplayName.Value, Team = entry.Value.Team,
                    Ready = entry.Value.Ready, Host = entry.Key == state.Host, Local = entry.Key == identity
                });
            }
            if (sessions.HasCloudSession)
            {
                next.Connection = "CONECTADO";
                next.Code = sessions.ActiveRoomCode;
            }
            else if (sessions.HasLostCloudSession)
            {
                next.Connection = "CONEXIÓN DIRECTA";
            }
            next.TeamSize = state.TeamSize;
            next.LocalTeam = local.Team;
            next.LocalReady = local.Ready;
            next.Host = sessions.IsHost && state.Host == identity;
            bool inLobby = !transitioning && state.Phase == 0 && !state.Runner.IsSceneManagerBusy && !sessions.IsBusy;
            next.LocalRequestPending = inLobby && requestUntil > now;
            next.CanAct = inLobby && !next.LocalRequestPending;
            next.TeamAFull = LobbyRules.GetTeamBlock(local.Team, 1, next.GetTeamCount(1), next.TeamSize) == LobbyBlock.TeamCapacity;
            next.TeamBFull = LobbyRules.GetTeamBlock(local.Team, 2, next.GetTeamCount(2), next.TeamSize) == LobbyBlock.TeamCapacity;
            next.CanReady = next.CanAct && LobbyRules.CanSetReady(local.Team);
            LobbyBlock block = state.ReplicatedStartBlock;
            if (next.Host)
            {
                block = state.GetStartBlock();
            }
            if (!inLobby)
            {
                block = LobbyBlock.NotInLobby;
            }
            next.CanStart = block == LobbyBlock.None;
            next.Message = GetMessage(block, local.Team, next.GetTeamCount(0));
            if (sessions.HasLostCloudSession)
            {
                next.Message = "La sala sigue activa por conexión directa";
            }
            else if (copiedUntil > now && inLobby)
            {
                next.Message = "Código copiado";
            }
        }

        /// <summary>Selects the existing reason to display for the confirmed authority verdict.</summary>
        private static string GetMessage(LobbyBlock block, int localTeam, int unassigned)
        {
            switch (block)
            {
                case LobbyBlock.None:
                    return "Todos los jugadores están listos";
                case LobbyBlock.NotInLobby:
                    return "Esperando la transición de la sesión";
                case LobbyBlock.MissingPlayers:
                    if (localTeam == 0)
                    {
                        return "Selecciona un equipo y espera más jugadores";
                    }
                    return "Faltan jugadores para completar la sala";
                case LobbyBlock.UnbalancedTeams:
                    if (unassigned > 0)
                    {
                        return "Hay jugadores sin equipo";
                    }
                    return "Los equipos todavía no están completos";
                case LobbyBlock.PlayersNotReady:
                    return "Hay jugadores que aún no están listos";
                default:
                    return "Esperando sincronización";
            }
        }

        /// <summary>Checks that the replicated mode and local membership are available.</summary>
        private static bool TryGetLocalMember(NetworkSessionState state, out LobbyMember member)
        {
            member = default;
            return state.TeamSize >= 1 && state.TeamSize <= 3 &&
                state.Host != PlayerRef.None && state.Members.ContainsKey(state.Host) &&
                state.Members.TryGet(state.Runner.LocalPlayer, out member);
        }

        /// <summary>Copies the live code exactly and briefly confirms it in the preparation strip.</summary>
        private void CopyRoomCode()
        {
            if (sessions == null || sessions.IsBusy || !sessions.HasCloudSession || sessions.GetTransition() != PrivateSessionController.Transition.None ||
                !sessions.TryGetLobby(out NetworkSessionState state, out _) || !TryGetLocalMember(state, out _))
            {
                return;
            }
            GUIUtility.systemCopyBuffer = sessions.ActiveRoomCode;
            copiedUntil = Time.unscaledTime + 1.6f;
            Refresh();
        }

        /// <summary>Requests Team A for the local runner.</summary>
        private void SelectTeamA()
        {
            SelectTeam(1);
        }

        /// <summary>Requests Team B for the local runner.</summary>
        private void SelectTeamB()
        {
            SelectTeam(2);
        }

        /// <summary>Requests a valid team change without predicting the authority's response.</summary>
        private void SelectTeam(int team)
        {
            if (!TryGetActionState(out NetworkSessionState state, out _, out LobbyMember member) ||
                LobbyRules.GetTeamBlock(member.Team, team, state.GetTeamCount(team), state.TeamSize) != LobbyBlock.None)
            {
                return;
            }
            requestedTeam = team;
            requestUntil = Time.unscaledTime + RequestTimeout;
            state.RPC_SelectTeam(team);
            Refresh();
        }

        /// <summary>Requests the opposite of the local participant's confirmed readiness.</summary>
        private void ToggleReady()
        {
            if (!TryGetActionState(out NetworkSessionState state, out _, out LobbyMember member) || !LobbyRules.CanSetReady(member.Team))
            {
                return;
            }
            requestedReady = !member.Ready;
            readyRequest = true;
            requestUntil = Time.unscaledTime + RequestTimeout;
            state.RPC_SetReady(requestedReady);
            Refresh();
        }

        /// <summary>Starts through the existing coordinator after checking the live host verdict.</summary>
        private void StartMatch()
        {
            if (TryGetActionState(out NetworkSessionState state, out SessionMatchManager match, out _) &&
                sessions.IsHost && state.GetStartBlock() == LobbyBlock.None)
            {
                match.StartMatch();
                Refresh();
            }
        }

        /// <summary>Resolves the current session again before dispatching any action.</summary>
        private bool TryGetActionState(out NetworkSessionState state, out SessionMatchManager match, out LobbyMember member)
        {
            state = null;
            match = null;
            member = default;
            return sessions != null && !sessions.IsBusy && !sessions.IsRecoveringCloud && Time.unscaledTime >= requestUntil &&
                sessions.GetTransition() == PrivateSessionController.Transition.None &&
                sessions.TryGetLobby(out state, out match) && state == observedLobby && state.Phase == 0 &&
                !state.Runner.IsSceneManagerBusy && TryGetLocalMember(state, out member);
        }

        /// <summary>Releases the local request gate without altering the confirmed session.</summary>
        private void ClearRequest()
        {
            requestUntil = 0f;
            requestedTeam = 0;
            readyRequest = false;
        }
    }
}
