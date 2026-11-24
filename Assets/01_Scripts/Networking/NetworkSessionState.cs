using System.Globalization;
using AquaVex.UI.Frontend;
using Fusion;

namespace AquaVex.Networking
{
    public struct LobbyMember : INetworkStruct
    {
        public int Team;
        public NetworkBool Ready;
        public int LoadedRound;
        public NetworkString<_32> DisplayName;
    }

    /// <summary>Stores authoritative room state independently of ships and maps.</summary>
    public sealed class NetworkSessionState : NetworkBehaviour
    {
        [Networked, Capacity(LobbyRules.MaximumPlayers)] public NetworkDictionary<PlayerRef, LobbyMember> Members { get; }
        [Networked] public int TeamSize { get; private set; }
        [Networked] public int Phase { get; set; }
        [Networked] public int Round { get; set; }
        [Networked] public PlayerRef Host { get; set; }
        [Networked] public LobbyBlock ReplicatedStartBlock { get; private set; }

        /// <summary>Preserves the room object across Fusion scene changes.</summary>
        public override void Spawned()
        {
            Runner.GetComponent<SessionMatchManager>().Lobby = this;
            Runner.MakeDontDestroyOnLoad(gameObject);
            if (HasStateAuthority)
            {
                TeamSize = 1;
                Host = Runner.LocalPlayer;
                ReplicatedStartBlock = LobbyBlock.SynchronizingPlayers;
            }
        }

        /// <summary>Clears the runner's lobby reference when the state despawns.</summary>
        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            if (runner.TryGetComponent(out SessionMatchManager match) && match.Lobby == this)
            {
                match.Lobby = null;
            }
        }

        /// <summary>Publishes the existing host verdict for clients to display.</summary>
        internal void PublishStartBlock()
        {
            ReplicatedStartBlock = GetStartBlock();
        }

        /// <summary>Adds a lobby participant with a visible name before replication.</summary>
        public void AddLobbyMember(PlayerRef player, string confirmedName)
        {
            if (!HasStateAuthority || Phase != 0 || Members.ContainsKey(player) || Members.Count >= LobbyRules.GetCapacity(TeamSize))
            {
                return;
            }

            string displayName = confirmedName;
            if (!IsVisibleName(displayName))
            {
                displayName = "Jugador-" + (player.AsIndex % 10000).ToString("D4", CultureInfo.InvariantCulture);
            }
            Members.Add(player, new LobbyMember { DisplayName = displayName });
        }

        /// <summary>Registers the confirmed name only for the actual sender.</summary>
        [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
        public void RPC_RegisterDisplayName(string displayName, RpcInfo info = default)
        {
            if (!HasStateAuthority || !Members.TryGet(info.Source, out LobbyMember member) || !IsVisibleName(displayName))
            {
                return;
            }

            member.DisplayName = displayName;
            Members.Set(info.Source, member);
        }

        /// <summary>Checks that a name fits the local contract and can be displayed on one line.</summary>
        private static bool IsVisibleName(string name)
        {
            if (!LocalPlayerPreferences.IsValidName(name) || string.IsNullOrWhiteSpace(name))
            {
                return false;
            }
            foreach (char character in name)
            {
                if (char.IsControl(character))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Changes only the sender's team and clears their readiness on success.</summary>
        [Rpc(RpcSources.All, RpcTargets.StateAuthority, HostMode = RpcHostMode.SourceIsHostPlayer)]
        public void RPC_SelectTeam(int team, RpcInfo info = default)
        {
            if (!HasStateAuthority || Phase != 0 || !Members.TryGet(info.Source, out LobbyMember member))
            {
                return;
            }
            if (LobbyRules.GetTeamBlock(member.Team, team, GetTeamCount(team), TeamSize) != LobbyBlock.None)
            {
                return;
            }
            member.Team = team;
            member.Ready = false;
            Members.Set(info.Source, member);
        }

        /// <summary>Changes readiness only for the sender and their confirmed team.</summary>
        [Rpc(RpcSources.All, RpcTargets.StateAuthority, HostMode = RpcHostMode.SourceIsHostPlayer)]
        public void RPC_SetReady(bool ready, RpcInfo info = default)
        {
            if (!HasStateAuthority || Phase != 0 || !Members.TryGet(info.Source, out LobbyMember member)
                || !LobbyRules.CanSetReady(member.Team) || member.Ready == ready)
            {
                return;
            }
            member.Ready = ready;
            Members.Set(info.Source, member);
        }

        /// <summary>Counts members assigned to the requested team.</summary>
        public int GetTeamCount(int team)
        {
            int count = 0;
            foreach (var entry in Members)
            {
                if (entry.Value.Team == team)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>Records that a participant has completed the current map load.</summary>
        [Rpc(RpcSources.All, RpcTargets.StateAuthority, HostMode = RpcHostMode.SourceIsHostPlayer)]
        public void RPC_Loaded(int round, RpcInfo info = default)
        {
            LobbyMember member;
            if (Phase != 1 || round != Round || !Members.TryGet(info.Source, out member))
            {
                return;
            }
            member.LoadedRound = round;
            Members.Set(info.Source, member);
        }

        /// <summary>Changes the mode only after the host checks current occupancy.</summary>
        public void SetMode(int size)
        {
            ApplyMode(size);
        }

        /// <summary>Returns the authoritative outcome of the current mode request.</summary>
        internal LobbyBlock ApplyMode(int size)
        {
            LobbyBlock block = GetModeBlock(size);
            if (block != LobbyBlock.None)
            {
                return block;
            }
            TeamSize = size;
            ResetReady();
            return LobbyBlock.None;
        }

        /// <summary>Returns the host's current reason for rejecting a mode change.</summary>
        public LobbyBlock GetModeBlock(int size)
        {
            if (!HasStateAuthority || !Runner.IsServer)
            {
                return LobbyBlock.NotHost;
            }
            if (Phase != 0 || Runner.IsSceneManagerBusy)
            {
                return LobbyBlock.NotInLobby;
            }
            if (!Runner.TryGetComponent(out SessionMatchManager match))
            {
                return LobbyBlock.SynchronizingPlayers;
            }
            int occupied = match.GetOccupiedSeatCount();
            return LobbyRules.GetModeBlock(TeamSize, size, occupied, GetTeamCount(1), GetTeamCount(2));
        }

        /// <summary>Clears readiness before another match.</summary>
        public void ResetReady()
        {
            if (!HasStateAuthority)
            {
                return;
            }
            foreach (var entry in Members)
            {
                LobbyMember member = entry.Value;
                member.Ready = false;
                member.LoadedRound = 0;
                Members.Set(entry.Key, member);
            }
        }

        /// <summary>Returns the host's current reason for blocking match start.</summary>
        public LobbyBlock GetStartBlock()
        {
            if (!HasStateAuthority || !Runner.IsServer)
            {
                return LobbyBlock.NotHost;
            }
            if (Phase != 0 || Runner.IsSceneManagerBusy)
            {
                return LobbyBlock.NotInLobby;
            }
            if (!Runner.TryGetComponent(out SessionMatchManager match))
            {
                return LobbyBlock.SynchronizingPlayers;
            }

            int committed = 0;
            foreach (PlayerRef player in Runner.CommittedPlayers)
            {
                if (!Members.ContainsKey(player))
                {
                    return LobbyBlock.SynchronizingPlayers;
                }
                committed++;
            }
            int ready = 0;
            foreach (var entry in Members)
            {
                if (entry.Value.Ready)
                {
                    ready++;
                }
            }
            bool synchronized = committed == Members.Count && match.GetOccupiedSeatCount() == committed;
            return LobbyRules.GetStartBlock(TeamSize, Members.Count, GetTeamCount(1), GetTeamCount(2), ready, synchronized);
        }
    }
}
