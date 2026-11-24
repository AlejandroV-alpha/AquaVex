using AquaVex.Networking;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace AquaVex.UI.Frontend
{
    /// <summary>Coordinates the host-only mode draft and its authoritative confirmation.</summary>
    public sealed class LobbyModeModalPresenter : MonoBehaviour
    {
        [SerializeField] private LobbyModeModalView view;

        private PrivateSessionController sessions;
        private NetworkSessionState room;
        private LobbyView lobby;
        private int pending;
        private bool applying;
        private string rejection;
        private readonly LobbyBlock[] previous = new LobbyBlock[3];
        private int previousCurrent;
        private int previousPending;
        private string previousMessage;

        /// <summary>Opens a fresh draft when the same authoritative lobby is available.</summary>
        internal void Open(PrivateSessionController service, NetworkSessionState state, LobbyView owner)
        {
            if (gameObject.activeSelf || service == null || !service.TryGetModeLobby(state, out NetworkSessionState actual))
            {
                return;
            }
            sessions = service;
            room = actual;
            lobby = owner;
            pending = actual.TeamSize;
            previousCurrent = 0;
            rejection = string.Empty;
            owner.SetModeModalOpen(true);
            gameObject.SetActive(true);
            Refresh(false);
            view.FocusMode(pending);
        }

        /// <summary>Connects the authored controls for one opening.</summary>
        private void OnEnable()
        {
            view.Cards[0].onClick.AddListener(SelectOne);
            view.Cards[1].onClick.AddListener(SelectTwo);
            view.Cards[2].onClick.AddListener(SelectThree);
            view.Apply.onClick.AddListener(Apply);
            view.Cancel.onClick.AddListener(Cancel);
            view.Close.onClick.AddListener(Cancel);
        }

        /// <summary>Releases events and resets the owning lobby even after scene or F8 changes.</summary>
        private void OnDisable()
        {
            view.Cards[0].onClick.RemoveListener(SelectOne);
            view.Cards[1].onClick.RemoveListener(SelectTwo);
            view.Cards[2].onClick.RemoveListener(SelectThree);
            view.Apply.onClick.RemoveListener(Apply);
            view.Cancel.onClick.RemoveListener(Cancel);
            view.Close.onClick.RemoveListener(Cancel);
            if (lobby != null)
            {
                lobby.SetModeModalOpen(false);
            }
            sessions = null;
            room = null;
            lobby = null;
            pending = 0;
            applying = false;
        }

        /// <summary>Reevaluates live admission and team data and handles modal input.</summary>
        private void Update()
        {
            if (!Refresh(applying) || applying)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                Cancel();
                return;
            }
            if (keyboard.tabKey.wasPressedThisFrame)
            {
                view.MoveFocus(keyboard.shiftKey.isPressed);
            }
        }

        /// <summary>Draws a new state only when a relevant authority verdict changes.</summary>
        private bool Refresh(bool busy)
        {
            if (sessions == null || !sessions.TryGetModeLobby(room, out NetworkSessionState actual))
            {
                CloseModal();
                return false;
            }
            int current = actual.TeamSize;
            bool changed = current != previousCurrent || pending != previousPending || busy;
            for (int index = 0; index < previous.Length; index++)
            {
                LobbyBlock result = actual.GetModeBlock(index + 1);
                if (result != previous[index])
                {
                    previous[index] = result;
                    changed = true;
                }
            }
            LobbyBlock block = previous[pending - 1];
            string message = "Solo el anfitrión puede cambiar la modalidad.";
            if (busy)
            {
                message = "Aplicando modalidad…";
            }
            else if (!IsAvailable(block))
            {
                message = GetMessage(block);
            }
            else if (!string.IsNullOrEmpty(rejection))
            {
                message = rejection;
            }
            if (changed || message != previousMessage)
            {
                GameObject previousFocus = null;
                if (EventSystem.current != null)
                {
                    previousFocus = EventSystem.current.currentSelectedGameObject;
                }
                previousCurrent = current;
                previousPending = pending;
                previousMessage = message;
                for (int index = 0; index < previous.Length; index++)
                {
                    int mode = index + 1;
                    view.ShowCard(mode, mode == current, mode == pending, IsAvailable(previous[index]), busy);
                }
                view.ShowActions(block == LobbyBlock.None && pending != current, busy, message, previousFocus);
            }
            return true;
        }

        /// <summary>Allows the current mode to retain focus without making it applicable.</summary>
        private static bool IsAvailable(LobbyBlock block)
        {
            return block == LobbyBlock.None || block == LobbyBlock.CurrentMode;
        }

        /// <summary>Explains a live incompatibility in the modal footer.</summary>
        private static string GetMessage(LobbyBlock block)
        {
            if (block == LobbyBlock.TeamCapacity)
            {
                return "Un equipo supera el cupo de esta modalidad.";
            }
            if (block == LobbyBlock.RoomCapacity)
            {
                return "El cupo no admite a todos los jugadores.";
            }
            return "La modalidad no está disponible en este momento.";
        }

        /// <summary>Stages the one-versus-one option.</summary>
        private void SelectOne()
        {
            Select(1);
        }

        /// <summary>Stages the two-versus-two option.</summary>
        private void SelectTwo()
        {
            Select(2);
        }

        /// <summary>Stages the three-versus-three option.</summary>
        private void SelectThree()
        {
            Select(3);
        }

        /// <summary>Updates only the local draft and discards the previous feedback.</summary>
        private void Select(int mode)
        {
            if (!applying && Refresh(false) && IsAvailable(previous[mode - 1]))
            {
                pending = mode;
                rejection = string.Empty;
                Refresh(false);
            }
        }

        /// <summary>Requests and checks the synchronous authority result for this room.</summary>
        private void Apply()
        {
            if (applying || !Refresh(false) || previous[pending - 1] != LobbyBlock.None)
            {
                return;
            }
            applying = true;
            int requested = pending;
            Refresh(true);
            LobbyBlock result = sessions.ApplyLobbyMode(room, requested);
            applying = false;
            if (result == LobbyBlock.None && sessions.TryGetModeLobby(room, out NetworkSessionState actual) && actual.TeamSize == requested)
            {
                CloseModal();
                return;
            }
            rejection = GetMessage(result);
            previousCurrent = 0;
            Refresh(false);
        }

        /// <summary>Discards the draft without affecting the session.</summary>
        private void Cancel()
        {
            if (!applying)
            {
                CloseModal();
            }
        }

        /// <summary>Closes the popup and returns focus to its opener if still valid.</summary>
        internal void CloseModal()
        {
            if (gameObject.activeSelf)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
