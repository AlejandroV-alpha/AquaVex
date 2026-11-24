namespace AquaVex.Networking
{
    public enum LobbyBlock
    {
        None,
        NotHost,
        NotInLobby,
        InvalidMode,
        CurrentMode,
        RoomCapacity,
        TeamCapacity,
        TeamUnchanged,
        InvalidTeam,
        SynchronizingPlayers,
        MissingPlayers,
        UnbalancedTeams,
        PlayersNotReady
    }

    /// <summary>Evaluates lobby rules using the confirmed room counts.</summary>
    public static class LobbyRules
    {
        public const int MaximumPlayers = 6;

        /// <summary>Returns the effective capacity for a team size.</summary>
        public static int GetCapacity(int teamSize)
        {
            return teamSize * 2;
        }

        /// <summary>Checks whether a requested mode can retain every participant.</summary>
        public static LobbyBlock GetModeBlock(int currentSize, int requestedSize, int occupied, int teamA, int teamB)
        {
            if (requestedSize < 1 || requestedSize > MaximumPlayers / 2)
            {
                return LobbyBlock.InvalidMode;
            }
            if (requestedSize == currentSize)
            {
                return LobbyBlock.CurrentMode;
            }
            if (occupied > GetCapacity(requestedSize))
            {
                return LobbyBlock.RoomCapacity;
            }
            if (teamA > requestedSize || teamB > requestedSize)
            {
                return LobbyBlock.TeamCapacity;
            }
            return LobbyBlock.None;
        }

        /// <summary>Checks whether a participant can change to the requested team.</summary>
        public static LobbyBlock GetTeamBlock(int currentTeam, int requestedTeam, int occupancy, int teamSize)
        {
            if (requestedTeam != 1 && requestedTeam != 2)
            {
                return LobbyBlock.InvalidTeam;
            }
            if (requestedTeam == currentTeam)
            {
                return LobbyBlock.TeamUnchanged;
            }
            if (occupancy >= teamSize)
            {
                return LobbyBlock.TeamCapacity;
            }
            return LobbyBlock.None;
        }

        /// <summary>Checks whether the participant belongs to a playable team.</summary>
        public static bool CanSetReady(int team)
        {
            return team == 1 || team == 2;
        }

        /// <summary>Checks membership, team balance and readiness before starting.</summary>
        public static LobbyBlock GetStartBlock(int teamSize, int members, int teamA, int teamB, int ready, bool synchronized)
        {
            if (!synchronized)
            {
                return LobbyBlock.SynchronizingPlayers;
            }
            if (members != GetCapacity(teamSize))
            {
                return LobbyBlock.MissingPlayers;
            }
            if (teamA != teamSize || teamB != teamSize)
            {
                return LobbyBlock.UnbalancedTeams;
            }
            if (ready != members)
            {
                return LobbyBlock.PlayersNotReady;
            }
            return LobbyBlock.None;
        }
    }
}
