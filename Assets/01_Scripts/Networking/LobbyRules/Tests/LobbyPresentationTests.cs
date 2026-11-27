using System;
using System.Collections;
using System.Reflection;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

namespace AquaVex.Networking.Tests
{
    public sealed class LobbyPresentationTests
    {
        private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        private GameObject instance;
        private Component view;
        private object display;

        /// <summary>Loads the authored lobby and prepares a presentation snapshot.</summary>
        [SetUp]
        public void LoadLobby()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/02_Prefabs/UI/Frontend/LobbyScreen.prefab");
            instance = UnityEngine.Object.Instantiate(prefab);
            view = instance.GetComponent(GetRuntimeType("LobbyView"));
            display = Activator.CreateInstance(GetRuntimeType("LobbyDisplay"), true);
        }

        /// <summary>Releases the instantiated lobby.</summary>
        [TearDown]
        public void UnloadLobby()
        {
            UnityEngine.Object.DestroyImmediate(instance);
        }

        /// <summary>Verifies authored slots against each supported mode.</summary>
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void CapacityShowsOnlyValidSlots(int capacity)
        {
            Set(display, "TeamSize", capacity);
            Draw();
            for (int team = 0; team < 2; team++)
            {
                string panel = "Teams/TeamA";
                if (team == 1)
                {
                    panel = "Teams/TeamB";
                }
                for (int slot = 0; slot < 3; slot++)
                {
                    Assert.That(Node(panel + "/Player" + slot).gameObject.activeSelf, Is.EqualTo(slot < capacity));
                }
            }
        }

        /// <summary>Verifies that repeated names preserve distinct role and local markers.</summary>
        [Test]
        public void DuplicateNamesUseIdentityAndClearReusedRows()
        {
            Set(display, "TeamSize", 1);
            Seat(10, 1, "Duplicado", true, false, true);
            Seat(20, 2, "Duplicado", false, true, true);
            Draw();
            Assert.That(Node("Teams/TeamA/Player0/HostCrown").gameObject.activeSelf, Is.True);
            Assert.That(Node("Teams/TeamA/Player0/LocalMarker").gameObject.activeSelf, Is.False);
            Assert.That(Node("Teams/TeamB/Player0/HostCrown").gameObject.activeSelf, Is.False);
            Assert.That(Node("Teams/TeamB/Player0/LocalMarker").gameObject.activeSelf, Is.True);
            Assert.That(Text("Teams/TeamA/Player0/PlayerName"), Is.EqualTo("Duplicado"));
            Assert.That(Text("Teams/TeamB/Player0/PlayerName"), Is.EqualTo("Duplicado"));
            display.GetType().GetMethod("Reset", Members).Invoke(display, null);
            Set(display, "TeamSize", 1);
            Draw();
            Assert.That(Text("Teams/TeamA/Player0/PlayerName"), Is.EqualTo("Espacio libre"));
            Assert.That(Node("Teams/TeamA/Player0/HostCrown").gameObject.activeSelf, Is.False);
            Assert.That(Node("Teams/TeamB/Player0/LocalMarker").gameObject.activeSelf, Is.False);
            Assert.That(Node("Teams/TeamA/Player0/Availability").gameObject.activeSelf, Is.False);
        }

        /// <summary>Counts and lists the same identities while clearing outdated names and badges.</summary>
        [Test]
        public void UnassignedSummaryTracksTheSameRosterAsItsCounter()
        {
            const string path = "UnassignedPlayers/";
            Set(display, "TeamSize", 3);
            Seat(3, 0, "Duplicado", false, true, false);
            Seat(2, 0, "Duplicado", false, false, false);
            Seat(1, 1, "Almirante", true, false, false);
            Draw();
            Assert.That(Text(path + "Count"), Is.EqualTo("SIN EQUIPO · 2"));
            Assert.That(Text(path + "Total"), Is.EqualTo("3/6 jugadores"));
            Assert.That(Text(path + "Player0"), Is.EqualTo("Duplicado"));
            Assert.That(Text(path + "Player1"), Is.EqualTo("Duplicado"));
            Assert.That(Node(path + "HostName").gameObject.activeSelf, Is.False);
            Assert.That(Node(path + "CompactHostCrown").gameObject.activeSelf, Is.False);
            Assert.That(Node(path + "LocalIndicator").gameObject.activeSelf, Is.True);

            display.GetType().GetMethod("Reset", Members).Invoke(display, null);
            Set(display, "TeamSize", 3);
            Seat(1, 0, "Almirante", true, true, false);
            Draw();
            Assert.That(Text(path + "Count"), Is.EqualTo("SIN EQUIPO · 1"));
            Assert.That(Text(path + "Player0"), Is.EqualTo("Almirante"));
            Assert.That(Text(path + "Player1"), Is.Empty);
            Assert.That(Node(path + "Player1").gameObject.activeSelf, Is.False);
            Assert.That(Node(path + "CompactHostCrown").gameObject.activeSelf, Is.True);

            display.GetType().GetMethod("Reset", Members).Invoke(display, null);
            Set(display, "TeamSize", 3);
            Seat(1, 1, "Almirante", true, true, false);
            Draw();
            Assert.That(Text(path + "Count"), Is.EqualTo("SIN EQUIPO · 0"));
            Assert.That(Text(path + "Total"), Is.EqualTo("1/6 jugadores"));
            Assert.That(Node(path + "Player0").gameObject.activeSelf, Is.False);
            Assert.That(Node(path + "LocalIndicator").gameObject.activeSelf, Is.False);
            Assert.That(Node(path + "CompactHostCrown").gameObject.activeSelf, Is.False);
            Assert.That(Node("Teams/TeamA/Player0/HostCrown").gameObject.activeSelf, Is.True);
            Assert.That(Node("Teams/TeamA/Player0/LocalMarker").gameObject.activeSelf, Is.True);
        }

        /// <summary>Centers a single name in the panel and keeps the occupancy column stationary.</summary>
        [Test]
        public void UnassignedSingleNameStaysBetweenTheDividers()
        {
            const string path = "UnassignedPlayers/";
            Set(display, "TeamSize", 2);
            Seat(1, 1, "Almirante", true, true, false);
            Draw();
            var total = (RectTransform)Node(path + "Total");
            Vector2 originalPosition = total.anchoredPosition;
            Seat(2, 0, "Mar", false, false, false);
            Draw();
            var panel = (RectTransform)Node("UnassignedPlayers");
            var name = (RectTransform)Node(path + "Player0");
            var left = (RectTransform)Node(path + "Divider");
            var right = (RectTransform)Node(path + "OccupancyDivider");
            Assert.That(name.anchoredPosition.x, Is.GreaterThan(left.anchoredPosition.x + left.rect.width));
            Assert.That(name.anchoredPosition.x + name.rect.width, Is.LessThan(right.anchoredPosition.x));
            Assert.That(-name.anchoredPosition.y + name.rect.height * 0.5f, Is.EqualTo(panel.rect.height * 0.5f));
            Assert.That(total.anchoredPosition, Is.EqualTo(originalPosition));
        }

        /// <summary>Verifies the empty synchronization state and role-based action visibility.</summary>
        [Test]
        public void SynchronizationAndRoleVisibility()
        {
            Draw();
            Assert.That(Text("RoomSummary/CodeValue"), Is.Empty);
            Assert.That(Text("RoomSummary/ModeValue"), Is.Empty);
            Assert.That(Interactable("LobbyFooter/Ready"), Is.False);
            Assert.That(Node("LobbyFooter/Start").gameObject.activeSelf, Is.False);
            Set(display, "Host", true);
            Set(display, "TeamSize", 1);
            Draw();
            Assert.That(Node("LobbyFooter/Start").gameObject.activeSelf, Is.True);
            Assert.That(Interactable("LobbyFooter/Start"), Is.False);
            Assert.That(Interactable("RoomActions/ChangeMode"), Is.False);
            Assert.That(Interactable("RoomActions/Leave"), Is.False);
        }

        /// <summary>Verifies that the join modal describes only the failure confirmed by Fusion.</summary>
        [TestCase("GameIsFull", "La sala est\u00e1 llena.")]
        [TestCase("GameClosed", "La sala ya no admite jugadores.")]
        [TestCase("GameNotFound", "La sala no existe o el c\u00f3digo es incorrecto.")]
        [TestCase("ConnectionRefused", "La sala rechaz\u00f3 la conexi\u00f3n.")]
        [TestCase("PhotonCloudTimeout", "No se pudo conectar. Int\u00e9ntalo de nuevo.")]
        public void JoinFailureShowsMessageForConfirmedReason(string reason, string expected)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/02_Prefabs/UI/Frontend/JoinRoomModal.prefab");
            Component presenter = prefab.GetComponent(GetRuntimeType("JoinRoomPresenter"));
            Type controller = Type.GetType("AquaVex.Networking.PrivateSessionController, Assembly-CSharp", true);
            MethodInfo classify = controller.GetMethod("GetConnectionFailure", BindingFlags.NonPublic | BindingFlags.Static);
            object shutdownReason = Enum.Parse(classify.GetParameters()[0].ParameterType, reason);
            object result = classify.Invoke(null, new[] { shutdownReason });
            object message = presenter.GetType().GetMethod("GetErrorMessage", Members).Invoke(presenter, new[] { result });
            Assert.That(message, Is.EqualTo(expected));
        }

        /// <summary>Verifies retained room data renders without retaining live action permissions.</summary>
        [Test]
        public void RecoveryRetainsRoomDataAndBlocksActions()
        {
            Set(display, "Code", "001122AA");
            Set(display, "TeamSize", 1);
            Set(display, "Host", true);
            Set(display, "CanAct", true);
            Set(display, "CanReady", true);
            Set(display, "CanStart", true);
            Seat(1, 1, "Almirante", true, true, true);
            Seat(2, 2, "Marina", false, false, true);
            object pending = Activator.CreateInstance(display.GetType(), true);
            MethodInfo keepRoom = display.GetType().GetMethod("KeepRoomData", Members);
            Assert.That(keepRoom, Is.Not.Null);
            keepRoom.Invoke(pending, new[] { display });
            Set(pending, "Connection", "RECONECTANDO");
            view.GetType().GetMethod("Render", Members).Invoke(view, new[] { pending, false });

            Assert.That(Text("RoomSummary/CodeValue"), Is.EqualTo("001122AA"));
            Assert.That(Text("RoomSummary/ModeValue"), Is.EqualTo("1 vs 1"));
            Assert.That(Text("Teams/TeamA/Player0/PlayerName"), Is.EqualTo("Almirante"));
            Assert.That(Text("Teams/TeamB/Player0/PlayerName"), Is.EqualTo("Marina"));
            Assert.That(Interactable("RoomActions/CopyCode"), Is.False);
            Assert.That(Interactable("RoomActions/ChangeMode"), Is.False);
            Assert.That(Interactable("LobbyFooter/Ready"), Is.False);
            Assert.That(Interactable("LobbyFooter/Start"), Is.False);
        }

        /// <summary>Verifies that the transition surface owns state feedback until it releases the lobby.</summary>
        [Test]
        public void CoveredLobbyHidesCompetingStatusFeedback()
        {
            FieldInfo coverage = display.GetType().GetField("TransitionCovered", Members);
            Assert.That(coverage, Is.Not.Null);
            coverage.SetValue(display, true);
            Draw();
            Assert.That(Node("LobbyFooter/Message").gameObject.activeSelf, Is.False);
            coverage.SetValue(display, false);
            Draw();
            Assert.That(Node("LobbyFooter/Message").gameObject.activeSelf, Is.True);
        }

        /// <summary>Verifies that the current team remains available while the other is full.</summary>
        [Test]
        public void TeamStatesAndClientWait()
        {
            Set(display, "TeamSize", 1);
            Set(display, "CanAct", true);
            Set(display, "LocalTeam", 2);
            Set(display, "TeamAFull", true);
            Set(display, "CanStart", true);
            Draw();
            Assert.That(Text("RoomActions/SelectA/TeamState"), Is.EqualTo("LLENO"));
            Assert.That(Text("RoomActions/SelectB/TeamState"), Is.EqualTo("ACTUAL"));
            Assert.That(Interactable("RoomActions/SelectA"), Is.False);
            Assert.That(Interactable("RoomActions/SelectB"), Is.True);
            Assert.That(Node("LobbyFooter/ClientWait").gameObject.activeSelf, Is.True);
            Assert.That(Node("LobbyFooter/Start").gameObject.activeSelf, Is.False);
        }

        /// <summary>Verifies forward and reverse traversal exclude hidden and disabled actions.</summary>
        [Test]
        public void ClientTabOrderSkipsUnavailableActions()
        {
            instance.SetActive(true);
            Set(display, "TeamSize", 1);
            Set(display, "CanAct", true);
            Set(display, "LocalTeam", 2);
            Set(display, "TeamAFull", true);
            Set(display, "Code", "001122AA");
            Set(display, "CanReady", true);
            Set(display, "CanStart", true);
            Draw();
            Type type = Type.GetType("UnityEngine.UI.Button, UnityEngine.UI", true);
            Component teamB = Node("RoomActions/SelectB").GetComponent(type);
            Component copy = Node("RoomActions/CopyCode").GetComponent(type);
            Component ready = Node("LobbyFooter/Ready").GetComponent(type);
            MethodInfo find = view.GetType().GetMethod("FindNextControl", Members);
            Assert.That(find.Invoke(view, new object[] { teamB, false }), Is.EqualTo(copy));
            Assert.That(find.Invoke(view, new object[] { copy, false }), Is.EqualTo(ready));
            Assert.That(find.Invoke(view, new object[] { ready, false }), Is.EqualTo(teamB));
            Assert.That(find.Invoke(view, new object[] { teamB, true }), Is.EqualTo(ready));
        }

        /// <summary>Verifies that the current and draft markers remain independent.</summary>
        [Test]
        public void ModeCardsDistinguishCurrentDraftAndIncompatible()
        {
            GameObject modal = Node("LobbyModeModal").gameObject;
            Component modeView = modal.GetComponent(GetRuntimeType("LobbyModeModalView"));
            MethodInfo show = modeView.GetType().GetMethod("ShowCard", Members);
            show.Invoke(modeView, new object[] { 1, true, false, true, false });
            show.Invoke(modeView, new object[] { 2, false, true, true, false });
            show.Invoke(modeView, new object[] { 3, false, false, false, false });
            const string frame = "LobbyModeModal/Frame/";
            Assert.That(Text(frame + "Mode1/Badge"), Is.EqualTo("ACTUAL"));
            Assert.That(Interactable(frame + "Mode1"), Is.True);
            Assert.That(Interactable(frame + "Mode2"), Is.True);
            Assert.That(Text(frame + "Mode3/Badge"), Is.EqualTo("INCOMPATIBLE"));
            Assert.That(Interactable(frame + "Mode3"), Is.False);
            show.Invoke(modeView, new object[] { 2, false, true, false, false });
            Assert.That(Interactable(frame + "Mode2"), Is.False);
            show.Invoke(modeView, new object[] { 2, false, true, true, false });
            Assert.That(Interactable(frame + "Mode2"), Is.True);
        }

        /// <summary>Verifies the nested modal dims the full canvas and uses the measured frame.</summary>
        [Test]
        public void ModeModalStretchesAcrossTheLobby()
        {
            var modal = (RectTransform)Node("LobbyModeModal");
            var frame = (RectTransform)Node("LobbyModeModal/Frame");
            Assert.That(modal.anchorMin, Is.EqualTo(Vector2.zero));
            Assert.That(modal.anchorMax, Is.EqualTo(Vector2.one));
            Assert.That(modal.offsetMin, Is.EqualTo(Vector2.zero));
            Assert.That(modal.offsetMax, Is.EqualTo(Vector2.zero));
            Assert.That(frame.anchoredPosition, Is.EqualTo(new Vector2(-635, 386)));
            Assert.That(frame.sizeDelta, Is.EqualTo(new Vector2(1286, 736)));
        }

        /// <summary>Verifies that apply and dismissal reflect the synchronous operation gate.</summary>
        [Test]
        public void ModeModalLocksConfirmationAndDismissalDuringApply()
        {
            GameObject modal = Node("LobbyModeModal").gameObject;
            Component modeView = modal.GetComponent(GetRuntimeType("LobbyModeModalView"));
            MethodInfo show = modeView.GetType().GetMethod("ShowActions", Members);
            const string frame = "LobbyModeModal/Frame/";
            show.Invoke(modeView, new object[] { false, false, "Actual", null });
            Assert.That(Interactable(frame + "Apply"), Is.False);
            show.Invoke(modeView, new object[] { true, false, "Compatible", null });
            Assert.That(Interactable(frame + "Apply"), Is.True);
            show.Invoke(modeView, new object[] { true, true, "Aplicando", null });
            Assert.That(Interactable(frame + "Apply"), Is.False);
            Assert.That(Interactable(frame + "Cancel"), Is.False);
            Assert.That(Interactable(frame + "Close"), Is.False);
            show.Invoke(modeView, new object[] { false, false, "Rechazado", null });
            Assert.That(Text(frame + "FeedbackPlate/Feedback"), Is.EqualTo("Rechazado"));
            Assert.That(Interactable(frame + "Cancel"), Is.True);
        }

        /// <summary>Verifies that repeated activation leaves exactly one listener on each connected action.</summary>
        [Test]
        public void PresenterRemovesListenersOnEveryDeactivation()
        {
            string[] paths = { "RoomActions/SelectA", "RoomActions/SelectB", "RoomActions/ChangeMode", "RoomActions/CopyCode", "RoomActions/Leave", "LobbyFooter/Ready", "LobbyFooter/Start" };
            AssertListenerLifecycle(instance.GetComponent(GetRuntimeType("LobbyPresenter")), paths);
        }

        /// <summary>Verifies that repeated modal openings never accumulate confirmation or dismissal listeners.</summary>
        [Test]
        public void ModeModalRemovesListenersOnEveryClose()
        {
            const string frame = "LobbyModeModal/Frame/";
            string[] paths = { frame + "Mode1", frame + "Mode2", frame + "Mode3", frame + "Apply", frame + "Cancel", frame + "Close" };
            Component presenter = Node("LobbyModeModal").GetComponent(GetRuntimeType("LobbyModeModalPresenter"));
            AssertListenerLifecycle(presenter, paths);
        }

        /// <summary>Checks the approved modal text across consecutive role changes.</summary>
        [Test]
        public void ExitModalReplacesAllRoleTextOnReuse()
        {
            const string frame = "LobbyExitModal/Frame/";
            Component exitView = Node("LobbyExitModal").GetComponent(GetRuntimeType("LobbyExitModalView"));
            MethodInfo show = exitView.GetType().GetMethod("ShowRole", Members);
            show.Invoke(exitView, new object[] { true });
            Assert.That(Text(frame + "TitlePlate/Title"), Is.EqualTo("CERRAR LA SALA"));
            Assert.That(Text(frame + "Question"), Is.EqualTo("¿Seguro que quieres cerrar la sala?"));
            Assert.That(Text(frame + "Description"), Is.EqualTo("Eres el anfitrión. Si sales, la sala se cerrará para todos los jugadores."));
            Assert.That(Text(frame + "Confirm/Action"), Is.EqualTo("CERRAR SALA"));
            show.Invoke(exitView, new object[] { false });
            Assert.That(Text(frame + "TitlePlate/Title"), Is.EqualTo("SALIR DE LA SALA"));
            Assert.That(Text(frame + "Question"), Is.EqualTo("¿Seguro que quieres salir de la sala?"));
            Assert.That(Text(frame + "Description"), Is.EqualTo("Saldrás de esta sala y volverás al menú principal."));
            Assert.That(Text(frame + "Confirm/Action"), Is.EqualTo("SALIR"));
        }

        /// <summary>Checks safe focus order and the visual closing gate.</summary>
        [Test]
        public void ExitModalStartsWithCancelAndLocksAllControls()
        {
            const string frame = "LobbyExitModal/Frame/";
            Transform modal = Node("LobbyExitModal");
            Component modalNav = modal.GetComponent(GetRuntimeType("FrontendModal"));
            var order = (Array)modalNav.GetType().GetField("focusOrder", Members).GetValue(modalNav);
            Assert.That(((Component)order.GetValue(0)).transform, Is.EqualTo(Node(frame + "Cancel")));
            Assert.That(((Component)order.GetValue(1)).transform, Is.EqualTo(Node(frame + "Confirm")));
            Assert.That(((Component)order.GetValue(2)).transform, Is.EqualTo(Node(frame + "Close")));
            Component exitView = modal.GetComponent(GetRuntimeType("LobbyExitModalView"));
            exitView.GetType().GetMethod("ShowClosing", Members).Invoke(exitView, new object[] { true, true });
            Assert.That(Text(frame + "Confirm/Action"), Is.EqualTo("CERRANDO SALA..."));
            Assert.That(Interactable(frame + "Confirm"), Is.False);
            Assert.That(Interactable(frame + "Cancel"), Is.False);
            Assert.That(Interactable(frame + "Close"), Is.False);
        }

        /// <summary>Verifies duplicate confirmation and cancellation cannot replace a pending operation.</summary>
        [Test]
        public void ExitModalKeepsPendingCloseAndCleansExternalEnd()
        {
            Transform modal = Node("LobbyExitModal");
            Component presenter = modal.GetComponent(GetRuntimeType("LobbyExitModalPresenter"));
            Type type = presenter.GetType();
            var pending = new TaskCompletionSource<bool>();
            modal.gameObject.SetActive(true);
            Set(presenter, "closing", pending.Task);
            type.GetMethod("Confirm", Members).Invoke(presenter, null);
            type.GetMethod("Cancel", Members).Invoke(presenter, null);
            Assert.That(type.GetField("closing", Members).GetValue(presenter), Is.SameAs(pending.Task));
            Assert.That(modal.gameObject.activeSelf, Is.True);
            pending.SetResult(true);
            type.GetMethod("Update", Members).Invoke(presenter, null);
            Assert.That(modal.gameObject.activeSelf, Is.False);
            modal.gameObject.SetActive(true);
            type.GetMethod("Cancel", Members).Invoke(presenter, null);
            Assert.That(modal.gameObject.activeSelf, Is.False);
            Assert.That(type.GetField("closing", Members).GetValue(presenter), Is.Null);
        }

        /// <summary>Verifies repeated exit confirmations do not accumulate listeners.</summary>
        [Test]
        public void ExitModalRemovesListenersOnEveryClose()
        {
            const string frame = "LobbyExitModal/Frame/";
            string[] paths = { frame + "Cancel", frame + "Confirm", frame + "Close" };
            Component presenter = Node("LobbyExitModal").GetComponent(GetRuntimeType("LobbyExitModalPresenter"));
            AssertListenerLifecycle(presenter, paths);
        }

        /// <summary>Checks listener counts through two activation and deactivation cycles.</summary>
        private void AssertListenerLifecycle(Component presenter, string[] paths)
        {
            var clickEvents = new UnityEventBase[paths.Length];
            var baseline = new int[paths.Length];
            Type buttonType = Type.GetType("UnityEngine.UI.Button, UnityEngine.UI", true);
            MethodInfo prepare = typeof(UnityEventBase).GetMethod("PrepareInvoke", Members);
            Type presenterType = presenter.GetType();
            for (int index = 0; index < paths.Length; index++)
            {
                clickEvents[index] = (UnityEventBase)buttonType.GetProperty("onClick").GetValue(Node(paths[index]).GetComponent(buttonType));
                baseline[index] = ((IList)prepare.Invoke(clickEvents[index], null)).Count;
            }
            for (int pass = 0; pass < 2; pass++)
            {
                presenterType.GetMethod("OnEnable", Members).Invoke(presenter, null);
                for (int index = 0; index < paths.Length; index++)
                {
                    Assert.That(((IList)prepare.Invoke(clickEvents[index], null)).Count, Is.EqualTo(baseline[index] + 1), paths[index]);
                }
                presenterType.GetMethod("OnDisable", Members).Invoke(presenter, null);
                for (int index = 0; index < paths.Length; index++)
                {
                    Assert.That(((IList)prepare.Invoke(clickEvents[index], null)).Count, Is.EqualTo(baseline[index]), paths[index]);
                }
            }
        }

        /// <summary>Assembles one seat with independently assigned identity flags.</summary>
        private void Seat(int id, int team, string name, bool host, bool local, bool ready)
        {
            object seat = Activator.CreateInstance(GetRuntimeType("LobbySeat"));
            Set(seat, "Id", id);
            Set(seat, "Team", team);
            Set(seat, "Name", name);
            Set(seat, "Host", host);
            Set(seat, "Local", local);
            Set(seat, "Ready", ready);
            display.GetType().GetMethod("AddSeat", Members).Invoke(display, new[] { seat });
        }

        /// <summary>Runs the same rendering method used in the runtime lobby.</summary>
        private void Draw()
        {
            view.GetType().GetMethod("Render", Members).Invoke(view, new[] { display, true });
        }

        /// <summary>Returns an authored node by its prefab path.</summary>
        private Transform Node(string path)
        {
            return instance.transform.Find(path);
        }

        /// <summary>Reads the label through the registered TMP type.</summary>
        private string Text(string path)
        {
            Type type = Type.GetType("TMPro.TMP_Text, Unity.TextMeshPro", true);
            return (string)type.GetProperty("text").GetValue(Node(path).GetComponent(type));
        }

        /// <summary>Reads whether the authored button can be interacted with.</summary>
        private bool Interactable(string path)
        {
            Type type = Type.GetType("UnityEngine.UI.Button, UnityEngine.UI", true);
            return (bool)type.GetProperty("interactable").GetValue(Node(path).GetComponent(type));
        }

        /// <summary>Resolves the runtime assembly without a dependency on the default assembly at compile time.</summary>
        private static Type GetRuntimeType(string name)
        {
            return Type.GetType("AquaVex.UI.Frontend." + name + ", Assembly-CSharp", true);
        }

        /// <summary>Sets one field in a presentation sample.</summary>
        private static void Set(object target, string field, object value)
        {
            target.GetType().GetField(field, Members).SetValue(target, value);
        }
    }
}
