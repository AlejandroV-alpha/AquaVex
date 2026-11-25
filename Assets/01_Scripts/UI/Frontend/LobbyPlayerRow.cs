using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Displays a participant or an available seat using shared lobby artwork.</summary>
    public sealed class LobbyPlayerRow : MonoBehaviour
    {
        private const float RowHeight = 74f;
        private const float NameX = 80f;
        private const float NameWidth = 194f;
        private const float MaximumNameWidth = 224f;
        private const float InitialNameSize = 28f;
        private const float MinimumNameSize = 19f;
        private const float MarkerScale = 0.83f;
        private const float MarkerGap = 5f;
        private const float ShipRight = 390f;
        private const float ShipHeight = 38f;
        private const float ShipNameGap = 6f;

        [SerializeField] private TMP_Text playerName;
        [SerializeField] private TMP_Text localMarker;
        [SerializeField] private RectTransform hostMarker;
        [SerializeField] private TMP_Text availability;
        [SerializeField] private Image portrait;
        [SerializeField] private Image ship;
        [SerializeField] private GameObject emptyPortrait;
        [SerializeField] private AngularPanel portraitFrame;
        [SerializeField] private Image availabilityIcon;
        [SerializeField] private Sprite readyIcon;
        [SerializeField] private Sprite unreadyIcon;

        /// <summary>Applies the display state without storing session identity.</summary>
        public void Show(string displayName, bool local, bool host, bool ready, Color teamColor)
        {
            bool occupied = !string.IsNullOrEmpty(displayName);
            localMarker.gameObject.SetActive(occupied && local);
            if (occupied)
            {
                LayoutName(displayName, local);
            }
            else
            {
                playerName.text = "Espacio libre";
                playerName.color = LobbyPalette.NotReady;
                playerName.fontStyle = FontStyles.Italic;
                playerName.characterSpacing = 0f;
                playerName.fontSize = InitialNameSize;
                playerName.textWrappingMode = TextWrappingModes.NoWrap;
                Place(playerName.rectTransform, NameX, 0f, NameWidth, RowHeight);
            }

            hostMarker.gameObject.SetActive(occupied && host);
            ship.gameObject.SetActive(occupied);
            ship.color = teamColor;
            portrait.enabled = occupied;
            emptyPortrait.SetActive(!occupied);
            portraitFrame.EdgeColor = new Color32(66, 97, 126, 255);
            Place(portraitFrame.rectTransform, 10f, 6f, 62f, 62f);
            if (occupied)
            {
                portraitFrame.EdgeColor = teamColor;
                if (((Color32)teamColor).Equals(LobbyPalette.TeamA))
                {
                    portraitFrame.EdgeColor = LobbyPalette.Cyan;
                }
                Place(portraitFrame.rectTransform, 8f, 4f, 66f, 66f);
            }
            availabilityIcon.gameObject.SetActive(occupied);
            availability.gameObject.SetActive(occupied);
            ShowAvailability(ready);
        }

        /// <summary>Fits the literal name and keeps the local marker beside it whenever possible.</summary>
        private void LayoutName(string displayName, bool local)
        {
            playerName.text = displayName;
            playerName.color = LobbyPalette.Text;
            playerName.fontStyle = FontStyles.Bold;
            playerName.characterSpacing = -playerName.font.boldSpacing;
            playerName.textWrappingMode = TextWrappingModes.NoWrap;
            localMarker.text = "(Tú)";
            localMarker.color = LobbyPalette.Cyan;

            float nameSize = InitialNameSize;
            float nameLength = PreferredWidth(playerName, nameSize);
            float markerLength = 0f;
            float markerSpace = 0f;
            if (local)
            {
                markerLength = PreferredWidth(localMarker, nameSize * MarkerScale);
                markerSpace = markerLength + MarkerGap;
            }

            if (nameLength + markerSpace > MaximumNameWidth)
            {
                nameSize = Mathf.Clamp(nameSize * (MaximumNameWidth - 1f) / (nameLength + markerSpace), MinimumNameSize, InitialNameSize);
                nameLength = PreferredWidth(playerName, nameSize);
                if (local)
                {
                    markerLength = PreferredWidth(localMarker, nameSize * MarkerScale);
                    markerSpace = markerLength + MarkerGap;
                }
            }

            bool moveMarkerBelow = local && nameLength + markerSpace > MaximumNameWidth;
            if (moveMarkerBelow)
            {
                markerSpace = 0f;
            }
            float nameRegion = Mathf.Clamp(nameLength + markerSpace, NameWidth, MaximumNameWidth);
            float shipX = NameX + nameRegion + ShipNameGap;
            Place(ship.rectTransform, shipX, (RowHeight - ShipHeight) * 0.5f, ShipRight - shipX, ShipHeight);

            float nameHeight = RowHeight;
            if (moveMarkerBelow)
            {
                nameHeight = 52f;
                Place(localMarker.rectTransform, NameX, 51f, markerLength, 19f);
            }
            else if (local)
            {
                Place(localMarker.rectTransform, NameX + nameLength + MarkerGap, 1f, markerLength, RowHeight);
            }
            if (nameLength > MaximumNameWidth)
            {
                playerName.textWrappingMode = TextWrappingModes.Normal;
            }
            Place(playerName.rectTransform, NameX, 0f, nameRegion - markerSpace, nameHeight);
        }

        /// <summary>Shows ready and not-ready states in the same fixed column.</summary>
        private void ShowAvailability(bool ready)
        {
            availability.characterSpacing = -availability.font.boldSpacing;
            availabilityIcon.sprite = unreadyIcon;
            availability.text = "No listo";
            availability.color = LobbyPalette.NotReady;
            if (ready)
            {
                availabilityIcon.sprite = readyIcon;
                availability.text = "Listo";
                availability.color = LobbyPalette.Ready;
            }
            availabilityIcon.color = availability.color;
        }

        /// <summary>Measures the advance of the current literal label with a small fitting margin.</summary>
        private static float PreferredWidth(TMP_Text label, float size)
        {
            label.fontSize = size;
            return Mathf.Ceil(label.GetPreferredValues(label.text).x) + 1f;
        }

        /// <summary>Places a top-left anchored element in row design coordinates.</summary>
        private static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
