using System.Globalization;
using UnityEngine;

namespace AquaVex.UI.Frontend
{
    /// <summary>Stores the player's confirmed local preferences.</summary>
    public static class LocalPlayerPreferences
    {
        private const string NAME_KEY = "AquaVex.PlayerName";
        private const string VOLUME_KEY = "AquaVex.MasterVolume";
        private const int MIN_PLAYER_NAME_LENGTH = 2;
        public const int MAX_PLAYER_NAME_LENGTH = 15;

        /// <summary>Returns the confirmed name or persists a default when needed.</summary>
        public static string GetPlayerName()
        {
            string name = PlayerPrefs.GetString(NAME_KEY, string.Empty);
            if (IsValidName(name))
            {
                return name;
            }

            name = "Jugador-" + Random.Range(1000, 10000).ToString(CultureInfo.InvariantCulture);
            TrySavePlayerName(name);
            return name;
        }

        /// <summary>Saves names within the approved length range.</summary>
        public static bool TrySavePlayerName(string name)
        {
            if (!IsValidName(name))
            {
                return false;
            }
            PlayerPrefs.SetString(NAME_KEY, name);
            PlayerPrefs.Save();
            return true;
        }

        /// <summary>Checks the approved name length.</summary>
        public static bool IsValidName(string name)
        {
            return name != null && name.Length >= MIN_PLAYER_NAME_LENGTH && name.Length <= MAX_PLAYER_NAME_LENGTH;
        }

        /// <summary>Restores the master volume when the application starts.</summary>
        public static void ApplySavedVolume()
        {
            AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VOLUME_KEY, 1f));
        }

        /// <summary>Applies and stores the current master volume.</summary>
        public static void SetVolume(float volume)
        {
            float level = Mathf.Clamp01(volume);
            AudioListener.volume = level;
            PlayerPrefs.SetFloat(VOLUME_KEY, level);
            PlayerPrefs.Save();
        }
    }
}
