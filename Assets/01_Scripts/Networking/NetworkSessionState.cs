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
        [Networked, Capacity(6)] public NetworkDictionary<PlayerRef, LobbyMember> Members { get; }
        [Networked] public int TeamSize { get; set; }
        [Networked] public int Phase { get; set; }
        [Networked] public int Round { get; set; }
        [Networked] public PlayerRef Host { get; set; }

        /// <summary>Preserves the room object across Fusion scene changes.</summary>
        public override void Spawned()
        {
            Runner.MakeDontDestroyOnLoad(gameObject);
            if (HasStateAuthority)
            {
                TeamSize = 1;
                Host = Runner.LocalPlayer;
            }
        }

        /// <summary>Adds a lobby participant with a visible name before replication.</summary>
        public void AddLobbyMember(PlayerRef player, string confirmedName)
        {
            if (!HasStateAuthority || Phase != 0 || Members.ContainsKey(player))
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

        /// <summary>Validates lobby requests using the authenticated RPC sender.</summary>
        [Rpc(RpcSources.All, RpcTargets.StateAuthority, HostMode = RpcHostMode.SourceIsHostPlayer)]
        public void RPC_Select(int team, bool ready, RpcInfo info = default)
        {
            LobbyMember member;
            if (Phase != 0 || team < 1 || team > 2 || !Members.TryGet(info.Source, out member))
            {
                return;
            }
            int count = 0;
            foreach (var entry in Members)
            {
                if (entry.Key != info.Source && entry.Value.Team == team)
                {
                    count++;
                }
            }
            if (count >= TeamSize)
            {
                return;
            }
            member.Team = team;
            member.Ready = ready;
            Members.Set(info.Source, member);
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

        /// <summary>Changes the mode and invalidates all readiness confirmations.</summary>
        public void SetMode(int size)
        {
            if (!HasStateAuthority || Phase != 0 || size < 1 || size > 3)
            {
                return;
            }
            TeamSize = size;
            ResetReady();
        }

        /// <summary>Clears readiness before another match.</summary>
        public void ResetReady()
        {
            foreach (var entry in Members)
            {
                LobbyMember member = entry.Value;
                member.Ready = false;
                member.LoadedRound = 0;
                Members.Set(entry.Key, member);
            }
        }

        /// <summary>Checks exact player counts, balanced manual teams and readiness.</summary>
        public bool CanStart()
        {
            if (Phase != 0 || Members.Count != TeamSize * 2)
            {
                return false;
            }
            int first = 0;
            int second = 0;
            foreach (var entry in Members)
            {
                if (!entry.Value.Ready)
                {
                    return false;
                }
                if (entry.Value.Team == 1)
                {
                    first++;
                }
                if (entry.Value.Team == 2)
                {
                    second++;
                }
            }
            return first == TeamSize && second == TeamSize;
        }
    }
}
