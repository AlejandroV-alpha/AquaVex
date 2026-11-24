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
            var display = new LobbyDisplay
            {
                Code = "FC966CCF", Connection = "CONECTADO", TeamSize = capacity,
                Host = !client, LocalTeam = localTeam + 1, LocalReady = full,
                CanAct = true, CanReady = full || readyAvailable, CanStart = full,
                TeamAFull = occupied == capacity, TeamBFull = occupied == capacity,
                Message = "Selecciona un equipo y espera más jugadores"
            };
            if (sample == Sample.Incomplete || sample == Sample.UnassignedClient)
            {
                display.Message = "Falta asignar equipo y completar la sala";
            }
            if (readyAvailable)
            {
                display.Message = "Faltan jugadores para completar la sala";
            }
            if (full)
            {
                display.Message = "Todos los jugadores están listos";
            }
            for (int index = 0; index < occupied; index++)
            {
                string first = FirstTeamNames[index];
                if (index == 0 && hostAssigned)
                {
                    first = hostName;
                }
                else if (sample == Sample.NameStress && index == 1)
                {
                    first = CompactNames[2];
                }
                display.AddSeat(new LobbySeat
                {
                    Id = index + 1, Name = first, Team = 1, Host = hostAssigned && index == 0,
                    Local = localTeam == 0 && index == 0, Ready = full || (index == 0 && !readyAvailable)
                });
                display.AddSeat(new LobbySeat
                {
                    Id = index + 4, Name = SecondTeamNames[index], Team = 2,
                    Local = localTeam == 1 && index == 0, Ready = full || index == 0
                });
            }
            for (int index = 0; index < unassigned; index++)
            {
                string name = hostName;
                if (sample == Sample.UnassignedClient)
                {
                    name = "Marina";
                }
                if (sample == Sample.SixUnassigned)
                {
                    name = CompactNames[index];
                }
                display.AddSeat(new LobbySeat
                {
                    Id = index + occupied * 2 + 7, Name = name, Host = !hostAssigned && index == 0,
                    Local = localTeam < 0 && index == 0
                });
            }
            screen.GetComponent<LobbyView>().Render(display, true);
        }
    }
}
