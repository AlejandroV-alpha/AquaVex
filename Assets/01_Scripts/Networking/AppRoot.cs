using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquaVex.Networking
{
    /// <summary>Composes persistent local services exclusively from Bootstrap.</summary>
    public sealed class AppRoot : MonoBehaviour
    {
        /// <summary>Creates the session service once and opens the frontend.</summary>
        private void Awake()
        {
            if (Object.FindAnyObjectByType<PrivateSessionController>() != null)
            {
                Destroy(gameObject);
                return;
            }
            DontDestroyOnLoad(gameObject);
            AquaVex.UI.Frontend.LocalPlayerPreferences.GetPlayerName();
            AquaVex.UI.Frontend.LocalPlayerPreferences.ApplySavedVolume();
            gameObject.AddComponent<PrivateSessionController>();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            gameObject.AddComponent<PrivateSessionDebugPanel>();
#endif
            SceneManager.LoadScene(1);
        }
    }
}
