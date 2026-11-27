[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Assembly-CSharp-Editor")]

namespace AquaVex.UI.Frontend
{
    internal struct LobbySeat
    {
        internal string Name;
        internal int Id;
        internal int Team;
        internal bool Local;
        internal bool Host;
        internal bool Ready;

        /// <summary>Compares identity and the rendered state of a seat.</summary>
        internal bool Matches(LobbySeat other)
        {
            return Id == other.Id && Name == other.Name && Team == other.Team &&
                Local == other.Local && Host == other.Host && Ready == other.Ready;
        }
    }

    /// <summary>Holds a reusable presentation snapshot derived from a room.</summary>
    internal sealed class LobbyDisplay
    {
        private readonly LobbySeat[] seats = new LobbySeat[6];

        internal string Connection = "SINCRONIZANDO";
        internal string Message = "Esperando sincronización";
        internal string Code = string.Empty;
        internal int TeamSize;
        internal int LocalTeam;
        internal bool LocalReady;
        internal bool Host;
        internal bool CanAct;
        internal bool LocalRequestPending;
        internal bool CanReady;
        internal bool CanStart;
        internal bool TeamAFull;
        internal bool TeamBFull;
        internal bool RoomDataStale;
        internal bool TransitionCovered;
        internal int Count { get; private set; }

        /// <summary>Returns this buffer to its synchronization presentation.</summary>
        internal void Reset()
        {
            System.Array.Clear(seats, 0, Count);
            Count = 0;
            Connection = "SINCRONIZANDO";
            Message = "Esperando sincronización";
            Code = string.Empty;
            TeamSize = 0;
            LocalTeam = 0;
            LocalReady = false;
            Host = false;
            CanAct = false;
            LocalRequestPending = false;
            CanReady = false;
            CanStart = false;
            TeamAFull = false;
            TeamBFull = false;
            RoomDataStale = false;
            TransitionCovered = false;
        }

        /// <summary>Copies confirmed room data without copying the permissions of the source snapshot.</summary>
        internal void KeepRoomData(LobbyDisplay confirmed)
        {
            Code = confirmed.Code;
            TeamSize = confirmed.TeamSize;
            LocalTeam = confirmed.LocalTeam;
            LocalReady = confirmed.LocalReady;
            Host = confirmed.Host;
            TeamAFull = confirmed.TeamAFull;
            TeamBFull = confirmed.TeamBFull;
            Count = confirmed.Count;
            System.Array.Copy(confirmed.seats, seats, Count);
            RoomDataStale = true;
        }

        /// <summary>Adds a seat in a stable order using its network identity.</summary>
        internal void AddSeat(LobbySeat seat)
        {
            int index = Count;
            while (index > 0 && seats[index - 1].Id > seat.Id)
            {
                seats[index] = seats[index - 1];
                index--;
            }
            seats[index] = seat;
            Count++;
        }

        /// <summary>Counts the displayed participants assigned to a team.</summary>
        internal int GetTeamCount(int team)
        {
            int count = 0;
            for (int index = 0; index < Count; index++)
            {
                if (seats[index].Team == team)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>Returns the seat corresponding to the given team and position.</summary>
        internal LobbySeat GetTeamSeat(int team, int slot)
        {
            for (int index = 0; index < Count; index++)
            {
                if (seats[index].Team == team && slot-- == 0)
                {
                    return seats[index];
                }
            }
            return default;
        }

        /// <summary>Returns the authority's identity from the current roster.</summary>
        internal LobbySeat GetHost()
        {
            for (int index = 0; index < Count; index++)
            {
                if (seats[index].Host)
                {
                    return seats[index];
                }
            }
            return default;
        }

        /// <summary>Returns a participant without a team outside the dedicated host identity.</summary>
        internal LobbySeat GetUnassigned(int slot)
        {
            for (int index = 0; index < Count; index++)
            {
                if (seats[index].Team == 0 && !seats[index].Host && slot-- == 0)
                {
                    return seats[index];
                }
            }
            return default;
        }

        /// <summary>Detects changes in the rendered fields without allocating a new collection.</summary>
        internal bool Matches(LobbyDisplay other)
        {
            if (Count != other.Count || TeamSize != other.TeamSize || Code != other.Code ||
                Connection != other.Connection || Message != other.Message || LocalTeam != other.LocalTeam ||
                LocalReady != other.LocalReady || Host != other.Host || CanAct != other.CanAct || LocalRequestPending != other.LocalRequestPending ||
                CanReady != other.CanReady || CanStart != other.CanStart ||
                TeamAFull != other.TeamAFull || TeamBFull != other.TeamBFull ||
                RoomDataStale != other.RoomDataStale || TransitionCovered != other.TransitionCovered)
            {
                return false;
            }
            for (int index = 0; index < Count; index++)
            {
                if (!seats[index].Matches(other.seats[index]))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
