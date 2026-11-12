using Fusion;
using UnityEngine;

namespace AquaVex.Networking
{
    /// <summary>
    /// Maintains one provisional ship per connected player on the host.
    /// </summary>
    public sealed class PrivateSessionShips : MonoBehaviour
    {
        private NetworkRunner runner;
        private NetworkObject shipPrefab;
        private bool matchStarted;

        /// <summary>
        /// Loads the shared provisional ship and runner references.
        /// </summary>
        private void Awake()
        {
            runner = GetComponent<NetworkRunner>();
            shipPrefab = Resources.Load<NetworkObject>("ProvisionalShip");
        }

        /// <summary>
        /// Reports whether this peer has entered the temporary match.
        /// </summary>
        public bool IsMatchStarted()
        {
            foreach (PlayerRef player in runner.ActivePlayers)
            {
                NetworkObject ship;
                if (runner.TryGetPlayerObject(player, out ship))
                {
                    return ship.GetComponent<ProvisionalShip>().MatchStarted;
                }
            }
            return false;
        }

        /// <summary>
        /// Starts the demonstration when at least two players are connected.
        /// </summary>
        public void StartMatch()
        {
            if (!runner.IsRunning || !runner.IsServer || runner.IsSceneManagerBusy)
            {
                return;
            }
            int count = 0;
            foreach (PlayerRef player in runner.ActivePlayers)
            {
                count++;
            }
            if (count < 2)
            {
                return;
            }
            matchStarted = true;
            foreach (PlayerRef player in runner.ActivePlayers)
            {
                NetworkObject ship;
                if (runner.TryGetPlayerObject(player, out ship))
                {
                    ship.GetComponent<ProvisionalShip>().MatchStarted = true;
                }
            }
        }

        /// <summary>
        /// Creates missing player ships after scene synchronization completes.
        /// </summary>
        private void Update()
        {
            if (!runner.IsRunning || !runner.IsServer || runner.IsSceneManagerBusy || shipPrefab == null)
            {
                return;
            }
            foreach (PlayerRef player in runner.ActivePlayers)
            {
                NetworkObject existing;
                if (runner.TryGetPlayerObject(player, out existing))
                {
                    continue;
                }
                int slot = 0;
                bool occupied = true;
                while (occupied && slot < 6)
                {
                    occupied = false;
                    Vector3 candidate = new Vector3((slot % 3 - 1) * 4.0f, 0.0f, slot / 3 * 6.0f);
                    foreach (PlayerRef other in runner.ActivePlayers)
                    {
                        NetworkObject otherShip;
                        if (runner.TryGetPlayerObject(other, out otherShip) && Vector3.Distance(otherShip.transform.position, candidate) < 0.1f)
                        {
                            occupied = true;
                            break;
                        }
                    }
                    if (occupied)
                    {
                        slot++;
                    }
                }
                Vector3 position = new Vector3((slot % 3 - 1) * 4.0f, 0.0f, slot / 3 * 6.0f);
                NetworkObject ship = runner.Spawn(shipPrefab, position, Quaternion.identity, player);
                runner.SetPlayerObject(player, ship);
                ship.GetComponent<ProvisionalShip>().MatchStarted = matchStarted;
            }
        }

        /// <summary>
        /// Despawns the departing player's ship on the host.
        /// </summary>
        public void RemovePlayer(PlayerRef player)
        {
            if (!runner.IsServer)
            {
                return;
            }
            NetworkObject ship;
            if (runner.TryGetPlayerObject(player, out ship))
            {
                runner.Despawn(ship);
            }
        }
    }
}
