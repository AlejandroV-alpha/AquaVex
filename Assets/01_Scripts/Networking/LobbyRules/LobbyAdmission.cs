using System;
using System.Collections.Generic;

namespace AquaVex.Networking
{
    /// <summary>Tracks accepted connection attempts until they join or expire.</summary>
    public sealed class LobbyAdmission
    {
        private readonly Dictionary<Guid, (string Address, double Deadline)> pending =
            new Dictionary<Guid, (string Address, double Deadline)>();
        private readonly List<Guid> expired = new List<Guid>();

        /// <summary>Reserves a free seat for a single remote connection attempt.</summary>
        public bool TryReserve(Guid token, string address, int registered, int capacity, double now, double lifetime)
        {
            RemoveExpired(now);
            if (pending.TryGetValue(token, out var reservation))
            {
                return reservation.Address == address;
            }
            if (registered + pending.Count >= capacity)
            {
                return false;
            }
            pending.Add(token, (address, now + lifetime));
            return true;
        }

        /// <summary>Consumes a live reservation only once.</summary>
        public bool TryConsume(Guid token, double now)
        {
            RemoveExpired(now);
            return pending.Remove(token);
        }

        /// <summary>Counts pending seats after reclaiming expired reservations.</summary>
        public int GetPendingCount(double now)
        {
            RemoveExpired(now);
            return pending.Count;
        }

        /// <summary>Releases all reservations for a closed runner.</summary>
        public void Clear()
        {
            pending.Clear();
        }

        /// <summary>Removes reservations whose handshake window has elapsed.</summary>
        private void RemoveExpired(double now)
        {
            foreach (var entry in pending)
            {
                if (entry.Value.Deadline <= now)
                {
                    expired.Add(entry.Key);
                }
            }
            foreach (Guid token in expired)
            {
                pending.Remove(token);
            }
            expired.Clear();
        }
    }
}
