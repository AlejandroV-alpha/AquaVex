using Fusion;

namespace AquaVex.Networking
{
    /// <summary>
    /// Replicates the temporary match phase on each player's ship.
    /// </summary>
    public sealed class ProvisionalShip : NetworkBehaviour
    {
        [Networked] public NetworkBool MatchStarted { get; set; }

        /// <summary>
        /// Shows the provisional ship only during the match.
        /// </summary>
        public override void Render()
        {
            foreach (UnityEngine.Renderer renderer in GetComponentsInChildren<UnityEngine.Renderer>())
            {
                renderer.enabled = MatchStarted;
            }
        }
    }
}
