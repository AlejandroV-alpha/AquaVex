using Fusion;
using UnityEngine;

namespace AquaVex.Networking
{
    /// <summary>Spawns and removes one authoritative ship per match participant.</summary>
    public sealed class PrivateSessionShips : MonoBehaviour
    {
        /// <summary>Creates ships only after all participants finish loading.</summary>
        public void SpawnPlayers(NetworkSessionState state)
        {
            NetworkRunner runner = GetComponent<NetworkRunner>();
            NetworkObject prefab = Resources.Load<NetworkObject>("ProvisionalShip");
            int first = 0;
            int second = 0;
            foreach (var entry in state.Members)
            {
                NetworkObject existing;
                if (runner.TryGetPlayerObject(entry.Key, out existing))
                {
                    continue;
                }
                string team = "TeamA";
                int slot = first++;
                if (entry.Value.Team == 2)
                {
                    team = "TeamB";
                    first--;
                    slot = second++;
                }
                GameObject point = GameObject.Find("SpawnPoints/" + team + slot);
                if (point == null)
                {
                    throw new System.InvalidOperationException("Missing map spawn point: " + team + slot);
                }
                NetworkObject ship = runner.Spawn(prefab, point.transform.position, point.transform.rotation, entry.Key);
                runner.SetPlayerObject(entry.Key, ship);
            }
        }

        /// <summary>Removes a departed participant without respawning replacements.</summary>
        public void RemovePlayer(PlayerRef player)
        {
            NetworkRunner runner = GetComponent<NetworkRunner>();
            NetworkObject ship;
            if (runner.IsServer && runner.TryGetPlayerObject(player, out ship))
            {
                runner.Despawn(ship);
            }
        }

        /// <summary>Removes all ships at the end of a test match.</summary>
        public void RemoveAll()
        {
            NetworkRunner runner = GetComponent<NetworkRunner>();
            foreach (PlayerRef player in runner.ActivePlayers)
            {
                RemovePlayer(player);
            }
        }
    }
}
