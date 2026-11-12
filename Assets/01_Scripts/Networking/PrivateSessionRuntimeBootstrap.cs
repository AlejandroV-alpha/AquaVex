using UnityEngine;

namespace AquaVex.Networking
{
    /// <summary>
    /// Creates the temporary private session test components at runtime.
    /// </summary>
    public static class PrivateSessionRuntimeBootstrap
    {
        /// <summary>
        /// Creates one persistent connection test root after the scene loads.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateConnectionTestRoot()
        {
            PrivateSessionController existingController = Object.FindAnyObjectByType<PrivateSessionController>();

            if (existingController != null)
            {
                return;
            }

            GameObject testRoot = new GameObject("AquaVex Private Session Test");
            Object.DontDestroyOnLoad(testRoot);
            testRoot.AddComponent<PrivateSessionController>();
            testRoot.AddComponent<PrivateSessionDebugPanel>();
        }
    }
}
