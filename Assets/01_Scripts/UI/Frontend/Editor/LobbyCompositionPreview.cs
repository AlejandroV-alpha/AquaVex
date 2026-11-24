using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Displays isolated visual samples in the Editor during Play Mode.</summary>
    public static class LobbyCompositionPreview
    {
        private enum Sample
        {
            Initial, Incomplete, ReadyHost, ReadyClient, ReadyAvailable, UnassignedClient, SixUnassigned, NameStress
        }

        private static readonly string[] FirstTeamNames = { "Almirante", "Lucía", "Álvaro Muñoz" };
        private static readonly string[] SecondTeamNames = { "Vega", "Diego", "Nerea" };
        private static readonly string[] CompactNames =
        {
            "WWWWWWWWWWWWWWW", "Capitana Érikaz", "WWWWWWWWWWWWWWW", "Ñáutica del Mar", "Marina del Alba", "Sol de la Costa"
        };

        /// <summary>Previews a host who has just created a room.</summary>
        [MenuItem("AquaVex/Lobby Preview/Inicial")]
        public static void Initial()
        {
            Show(Sample.Initial, 3);
        }

        /// <summary>Previews a host who has not joined either partially filled team.</summary>
        [MenuItem("AquaVex/Lobby Preview/Incompleto")]
        public static void Incomplete()
        {
            Show(Sample.Incomplete, 3);
        }

        /// <summary>Previews a full room ready to launch from the host perspective.</summary>
        [MenuItem("AquaVex/Lobby Preview/Preparado")]
        public static void ReadyHost()
        {
            Show(Sample.ReadyHost, 3);
        }

        /// <summary>Previews a full room from the client perspective.</summary>
        [MenuItem("AquaVex/Lobby Preview/Client")]
        public static void ReadyClient()
        {
            Show(Sample.ReadyClient, 3);
        }

        /// <summary>Previews an unassigned client in a room with a different host.</summary>
        [MenuItem("AquaVex/Lobby Preview/Client sin equipo")]
        public static void ClientUnassigned()
        {
            Show(Sample.UnassignedClient, 3);
        }

        /// <summary>Previews a full roster of six unassigned 15-character names.</summary>
        [MenuItem("AquaVex/Lobby Preview/Sin equipo - 6")]
        public static void SixUnassigned()
        {
            Show(Sample.SixUnassigned, 3);
        }

        /// <summary>Previews a ready room with one seat per team.</summary>
        [MenuItem("AquaVex/Lobby Preview/Capacidad - 2")]
        public static void TwoSeats()
        {
            Show(Sample.ReadyHost, 1);
        }

        /// <summary>Previews a ready room with two seats per team.</summary>
        [MenuItem("AquaVex/Lobby Preview/Capacidad - 4")]
        public static void FourSeats()
        {
            Show(Sample.ReadyHost, 2);
        }

        /// <summary>Previews an assigned player who can mark themselves ready.</summary>
        [MenuItem("AquaVex/Lobby Preview/Listo disponible")]
        public static void ReadyAvailable()
        {
            Show(Sample.ReadyAvailable, 3);
        }

        /// <summary>Previews wide names, accents and repeated display names.</summary>
        [MenuItem("AquaVex/Lobby Preview/Casos tipográficos")]
        public static void NameStress()
        {
            Show(Sample.NameStress, 3);
        }

        /// <summary>Applies sample data to the existing prefab instance in an idle frontend.</summary>
        private static void Show(Sample sample, int capacity)
        {
            if (!EditorApplication.isPlaying || SceneManager.GetActiveScene().name != "Frontend")
            {
                return;
            }
            var sessions = Object.FindAnyObjectByType<AquaVex.Networking.PrivateSessionController>();
            if (sessions != null && (sessions.IsConnected || sessions.IsBusy))
            {
                return;
            }

            Transform root = GameObject.Find("FrontendRoot").transform;
            Transform screen = root.Find("LobbyScreen");
            foreach (Transform child in root)
            {
                child.gameObject.SetActive(child == screen);
            }
            var debugPanel = Object.FindAnyObjectByType<AquaVex.Networking.PrivateSessionDebugPanel>();
            if (debugPanel != null)
            {
                debugPanel.enabled = false;
            }

            bool full = sample == Sample.ReadyHost || sample == Sample.ReadyClient || sample == Sample.NameStress;
            bool client = sample == Sample.ReadyClient || sample == Sample.UnassignedClient;
            bool readyAvailable = sample == Sample.ReadyAvailable;
            bool hostAssigned = full || readyAvailable || sample == Sample.UnassignedClient;
            int occupied = 0;
            int unassigned = 1;
            int localTeam = -1;
            if (sample == Sample.Incomplete || sample == Sample.UnassignedClient || readyAvailable)
            {
                occupied = 2;
            }
            if (full)
            {
                occupied = capacity;
                unassigned = 0;
                localTeam = 0;
                if (client)
                {
                    localTeam = 1;
                }
            }
            if (readyAvailable)
            {
                unassigned = 0;
                localTeam = 0;
            }
            if (sample == Sample.SixUnassigned)
            {
                unassigned = CompactNames.Length;
            }

            string hostName = "Jugador-4821";
            if (sample == Sample.NameStress)
            {
                hostName = CompactNames[0];
            }
            Label(screen, "Header/PreviewLabel").gameObject.SetActive(true);
            Label(screen, "Header/Connection/Label").text = "CONECTADO";
            Label(screen, "RoomSummary/CodeValue").text = "FC966CCF";
            Label(screen, "RoomSummary/ModeValue").text = capacity + " vs " + capacity;
            ShowSummary(screen.Find("UnassignedPlayers"), sample, unassigned, occupied * 2 + unassigned, capacity * 2, hostName);
            PopulateTeam(screen.Find("Teams/TeamA"), capacity, occupied, full, localTeam == 0, true, hostAssigned, hostName, sample);
            PopulateTeam(screen.Find("Teams/TeamB"), capacity, occupied, full, localTeam == 1, false, false, hostName, sample);
            ShowRoomActions(screen.Find("RoomActions"), client, localTeam, occupied < capacity);
            ShowFooter(screen.Find("LobbyFooter"), sample, full, client, readyAvailable);
        }

        /// <summary>Places role-specific left actions in the same fixed-size slots.</summary>
        private static void ShowRoomActions(Transform panel, bool client, int localTeam, bool seatsAvailable)
        {
            ShowTeamSelector(panel.Find("SelectA"), localTeam == 0, seatsAvailable, LobbyPalette.Cyan, LobbyPalette.SecondaryPanel);
            ShowTeamSelector(panel.Find("SelectB"), localTeam == 1, seatsAvailable, LobbyPalette.TeamB, new Color32(48, 29, 19, 255));
            panel.Find("ChangeMode").gameObject.SetActive(!client);
            float copyY = -304;
            float leaveY = -397;
            if (client)
            {
                copyY = -213;
                leaveY = -304;
            }
            ((RectTransform)panel.Find("CopyCode")).anchoredPosition = new Vector2(0, copyY);
            ((RectTransform)panel.Find("Leave")).anchoredPosition = new Vector2(0, leaveY);
        }

        /// <summary>Distinguishes the current team from an unavailable destination in the preview.</summary>
        private static void ShowTeamSelector(Transform selector, bool current, bool seatsAvailable, Color accent, Color fill)
        {
            bool blocked = !current && !seatsAvailable;
            TMP_Text state = Label(selector, "TeamState");
            state.gameObject.SetActive(current || blocked);
            state.text = "ACTUAL";
            state.color = accent;
            selector.GetComponent<Button>().interactable = !blocked;
            selector.Find("LobbyChevron").gameObject.SetActive(!current && !blocked);
            AngularPanel plate = selector.Find("LobbyPlate").GetComponent<AngularPanel>();
            plate.GlowStrength = 0.76f;
            if (current)
            {
                plate.GlowStrength = 0.85f;
            }
            if (blocked)
            {
                state.text = "LLENO";
                state.color = LobbyPalette.SecondaryText;
                fill = LobbyPalette.Panel;
                plate.GlowStrength = 0f;
            }
            plate.color = fill;
            plate.EdgeColor = accent;
        }

        /// <summary>Separates unassigned names, the host and occupancy inside one plate.</summary>
        private static void ShowSummary(Transform panel, Sample sample, int count, int occupied, int capacity, string hostName)
        {
            bool compact = count > 1;
            bool clientUnassigned = sample == Sample.UnassignedClient;
            bool localHost = sample != Sample.ReadyClient && !clientUnassigned;
            TMP_Text unassigned = Label(panel, "Count");
            TMP_Text total = Label(panel, "Total");
            TMP_Text host = Label(panel, "HostName");
            TMP_Text local = Label(panel, "LocalIndicator");
            Transform portrait = panel.Find("LocalPortrait");
            Transform crown = panel.Find("CompactHostCrown");
            Transform separator = panel.Find("Divider");

            unassigned.gameObject.SetActive(count > 0);
            unassigned.text = "SIN EQUIPO · " + count;
            total.text = occupied + "/" + capacity + " jugadores";
            total.enableAutoSizing = true;
            total.fontSizeMin = 19f;
            total.fontSizeMax = 26f;
            host.text = hostName;
            host.richText = false;
            host.enableAutoSizing = true;
            host.fontSizeMin = 19f;
            host.fontSizeMax = 28f;
            host.gameObject.SetActive(!compact);
            local.gameObject.SetActive(false);
            portrait.gameObject.SetActive(!compact);
            portrait.Find("LocalCrown").gameObject.SetActive(!compact);
            crown.gameObject.SetActive(compact);
            panel.Find("OccupancyDivider").gameObject.SetActive(count > 0);

            Bounds(unassigned.rectTransform, 64, 0, 143, 73);
            Bounds(total.rectTransform, 627, 0, 115, 73);
            Bounds((RectTransform)separator, 207, 12, 2, 49);
            Bounds((RectTransform)portrait, 225, 7, 58, 58);
            Bounds(host.rectTransform, 296, 0, 298, 73);
            if (count == 0)
            {
                Bounds(total.rectTransform, 65, 0, 206, 73);
                Bounds((RectTransform)separator, 280, 12, 2, 49);
                Bounds((RectTransform)portrait, 310, 7, 58, 58);
                Bounds(host.rectTransform, 382, 0, 352, 73);
            }
            if (clientUnassigned)
            {
                Bounds(unassigned.rectTransform, 64, 4, 143, 32);
            }

            TMP_Text localName = host;
            for (int index = 0; index < CompactNames.Length; index++)
            {
                TMP_Text name = Label(panel, "Player" + index);
                name.gameObject.SetActive(compact || (clientUnassigned && index == 0));
                name.richText = false;
                name.enableAutoSizing = true;
                name.fontSizeMin = 15f;
                name.fontSizeMax = 22f;
                if (compact)
                {
                    name.text = CompactNames[index];
                    float width = 168f;
                    if (index % 2 == 0)
                    {
                        width = 181f;
                    }
                    Bounds(name.rectTransform, 235 + index % 2 * 207, 3 + index / 2 * 22, width, 22);
                    if (index == 0)
                    {
                        // The crown is in the gutter; reserve space for the local marker beside this name.
                        Bounds((RectTransform)crown, 217, 5, 16, 15);
                        Bounds(name.rectTransform, 235, 3, 171, 22);
                        localName = name;
                    }
                }
                else if (clientUnassigned && index == 0)
                {
                    name.text = "Marina";
                    Bounds(name.rectTransform, 64, 34, 121, 28);
                    localName = name;
                }
            }
            if (localHost || clientUnassigned)
            {
                ShowLocalName(local, localName);
            }
        }

        /// <summary>Places the local marker after the last rendered glyph without interpreting name markup.</summary>
        private static void ShowLocalName(TMP_Text marker, TMP_Text name)
        {
            name.ForceMeshUpdate();
            marker.gameObject.SetActive(true);
            marker.text = "(Tú)";
            marker.color = LobbyPalette.Cyan;
            marker.enableAutoSizing = false;
            marker.fontSize = name.fontSize * 0.84f;
            float end = name.rectTransform.anchoredPosition.x + name.textBounds.max.x;
            Bounds(marker.rectTransform, end + 5f, -name.rectTransform.anchoredPosition.y, 60f, name.rectTransform.rect.height);
        }

        /// <summary>Fills active rows using identities and readiness from the same sample.</summary>
        private static void PopulateTeam(Transform team, int capacity, int occupied, bool full, bool localTeam, bool firstTeam,
            bool hostAssigned, string hostName, Sample sample)
        {
            Label(team, "Header/Seats").text = occupied + " / " + capacity;
            Color color = LobbyPalette.TeamB;
            string[] names = SecondTeamNames;
            if (firstTeam)
            {
                color = LobbyPalette.TeamA;
                names = FirstTeamNames;
            }
            for (int index = 0; index < 3; index++)
            {
                Transform row = team.Find("Player" + index);
                row.gameObject.SetActive(index < capacity);
                string displayName = string.Empty;
                bool host = hostAssigned && index == 0;
                if (index < occupied)
                {
                    displayName = names[index];
                    if (host)
                    {
                        displayName = hostName;
                    }
                    else if (sample == Sample.NameStress && firstTeam && index == 1)
                    {
                        displayName = CompactNames[2];
                    }
                }
                bool ready = full || (index == 0 && (!firstTeam || sample != Sample.ReadyAvailable));
                row.GetComponent<LobbyPlayerRow>().Show(displayName, localTeam && index == 0, host, ready, color);
            }
        }

        /// <summary>Applies mutually exclusive host and client footer states.</summary>
        private static void ShowFooter(Transform footer, Sample sample, bool full, bool client, bool readyAvailable)
        {
            Transform start = footer.Find("Start");
            Transform wait = footer.Find("ClientWait");
            Transform ready = footer.Find("Ready");
            start.gameObject.SetActive(!client);
            bool waitingForHost = client && full;
            wait.gameObject.SetActive(waitingForHost);
            footer.Find("ActionDivider").gameObject.SetActive(!client || waitingForHost);
            SetAction(start, full && !client, LobbyPalette.Cyan, LobbyPalette.StartFill, LobbyGlyph.Shape.Play, 1f);
            LobbyGlyph.Shape icon = LobbyGlyph.Shape.Check;
            Color accent = LobbyPalette.Ready;
            Color fill = LobbyPalette.ReadyFill;
            TMP_Text label = Label(ready, "Label");
            label.text = "ESTOY LISTO";
            if (full)
            {
                icon = LobbyGlyph.Shape.Return;
                accent = LobbyPalette.Cyan;
                fill = LobbyPalette.CancelFill;
                label.text = "CANCELAR LISTO";
            }
            SetAction(ready, full || readyAvailable, accent, fill, icon, 0.83f);
            CenterPair(label, (RectTransform)ready.Find("LobbyPictogram"), 48, 24, 237, 98, 360);
            if (waitingForHost)
            {
                CenterPair(Label(wait, "Label"), (RectTransform)wait.Find("Clock"), 44, 22, 324, 98, 491);
            }
            ShowPreparation(footer.Find("Message"), sample, full, readyAvailable);
        }

        /// <summary>Updates the localized state of the preparation plate.</summary>
        private static void ShowPreparation(Transform plate, Sample sample, bool full, bool readyAvailable)
        {
            TMP_Text message = Label(plate, "Label");
            message.text = "Selecciona un equipo y espera más jugadores";
            Color accent = LobbyPalette.Warning;
            var icon = plate.Find("StateIcon").GetComponent<LobbyGlyph>();
            icon.Pictogram = LobbyGlyph.Shape.Warning;
            AngularPanel background = plate.GetComponent<AngularPanel>();
            background.color = LobbyPalette.WarningFill;
            if (sample == Sample.Incomplete || sample == Sample.UnassignedClient)
            {
                message.text = "Falta asignar equipo y completar la sala";
            }
            if (readyAvailable)
            {
                message.text = "Faltan jugadores para completar la sala";
            }
            if (full)
            {
                message.text = "Todos los jugadores están listos";
                accent = LobbyPalette.Ready;
                icon.Pictogram = LobbyGlyph.Shape.Check;
                background.color = LobbyPalette.ConfirmationFill;
            }
            background.EdgeColor = accent;
            background.GlowStrength = 0.81f;
            icon.color = accent;
            plate.Find("Diagonal").GetComponent<LobbyGlyph>().color = accent;
            CenterPair(message, icon.rectTransform, 42, 20, 477, 76, 749);
        }

        /// <summary>Centers an icon and measured label as a pair within their available space.</summary>
        private static void CenterPair(TMP_Text label, RectTransform icon, float iconSize, float gap, float center,
            float height, float labelWidth)
        {
            RectTransform rect = label.rectTransform;
            Bounds(rect, 0, 0, labelWidth, height);
            label.ForceMeshUpdate();
            float textWidth = Mathf.Min(labelWidth, label.textBounds.size.x);
            float left = center - (iconSize + gap + textWidth) * 0.5f;
            Bounds(icon, left, (height - iconSize) * 0.5f, iconSize, iconSize);
            Bounds(rect, left + iconSize + gap - label.textBounds.min.x, 0, labelWidth, height);
        }

        /// <summary>Applies the palette for a single available or disabled footer action.</summary>
        private static void SetAction(Transform action, bool enabled, Color accent, Color fill, LobbyGlyph.Shape shape, float glow)
        {
            action.GetComponent<Button>().interactable = enabled;
            Color labelColor = LobbyPalette.Text;
            if (!enabled)
            {
                accent = LobbyPalette.DisabledEdge;
                fill = LobbyPalette.DisabledFill;
                labelColor = LobbyPalette.NotReady;
                glow = 0f;
            }
            var plate = action.Find("LobbyPlate").GetComponent<AngularPanel>();
            var icon = action.Find("LobbyPictogram").GetComponent<LobbyGlyph>();
            plate.EdgeColor = accent;
            plate.GlowStrength = glow;
            plate.color = fill;
            icon.Pictogram = shape;
            icon.color = accent;
            if (enabled && shape == LobbyGlyph.Shape.Play)
            {
                icon.color = LobbyPalette.Text;
            }
            Transform chevron = action.Find("LobbyChevron");
            if (chevron != null)
            {
                chevron.GetComponent<LobbyGlyph>().color = accent;
            }
            Transform divider = action.Find("IconDivider");
            if (divider != null)
            {
                divider.GetComponent<LobbyGlyph>().color = accent;
            }
            Label(action, "Label").color = labelColor;
        }

        /// <summary>Places a top-left-anchored design rectangle.</summary>
        private static void Bounds(RectTransform item, float x, float y, float width, float height)
        {
            item.anchoredPosition = new Vector2(x, -y);
            item.sizeDelta = new Vector2(width, height);
        }

        /// <summary>Finds a text field on the isolated preview hierarchy.</summary>
        private static TMP_Text Label(Transform root, string path)
        {
            return root.Find(path).GetComponent<TMP_Text>();
        }
    }
}
