using AquaVex.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Shows local session feedback across scene changes on the persistent AppRoot.</summary>
    internal sealed class SessionTransitionOverlay : MonoBehaviour
    {
        private PrivateSessionController sessions;
        private Image backdrop;
        private AngularPanel plate;
        private TMP_Text label;
        private LobbyGlyph spinner;
        private const float SpinnerSize = 32f;
        private const float SpinnerGap = 16f;
        private const float SpinSpeed = 300f;
        private float spinAngle;
        private EventSystem lockedEvents;
        private bool previousNavigation;

        /// <summary>Creates a non-interactive surface with the approved font and angular plate.</summary>
        internal void Initialize(PrivateSessionController controller, TMP_FontAsset font)
        {
            sessions = controller;
            var layer = new GameObject("Session transition", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            layer.transform.SetParent(transform, false);
            Canvas canvas = layer.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            CanvasScaler scaler = layer.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            backdrop = AddGraphic<Image>("Backdrop", layer.transform);
            FillParent(backdrop.rectTransform);
            plate = AddGraphic<AngularPanel>("Status plate", backdrop.transform);
            plate.rectTransform.sizeDelta = new Vector2(720, 106);
            plate.color = LobbyPalette.Panel;
            plate.ConfigureOutline(AngularPanel.OutlineShape.Hexagon, 0.30f);
            plate.GlowStrength = 0.36f;

            label = AddGraphic<TextMeshProUGUI>("Status", plate.transform);
            FillParent(label.rectTransform);
            label.font = font;
            label.fontSize = 42;
            label.alignment = TextAlignmentOptions.Center;
            label.color = LobbyPalette.Text;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            spinner = AddGraphic<LobbyGlyph>("Activity", plate.transform);
            spinner.rectTransform.sizeDelta = new Vector2(SpinnerSize, SpinnerSize);
            spinner.Pictogram = LobbyGlyph.Shape.LoadingArc;
            spinner.color = LobbyPalette.Cyan;
            backdrop.gameObject.SetActive(false);
        }

        /// <summary>Creates one non-blocking graphic under its layout parent.</summary>
        private static T AddGraphic<T>(string name, Transform parent) where T : Graphic
        {
            var item = new GameObject(name, typeof(RectTransform));
            item.transform.SetParent(parent, false);
            T graphic = item.AddComponent<T>();
            graphic.raycastTarget = false;
            return graphic;
        }

        /// <summary>Extends a graphic to the bounds of its parent.</summary>
        private static void FillParent(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        /// <summary>Updates feedback after Fusion and frontend scene objects have updated.</summary>
        private void LateUpdate()
        {
            Present(sessions.GetTransition(), sessions.IsRecoveringCloud, sessions.HasLostCloudSession,
                SceneManager.GetActiveScene().name == "Frontend", sessions.IsConnected);
            if (spinner.isActiveAndEnabled)
            {
                spinAngle = Mathf.Repeat(spinAngle + SpinSpeed * Time.unscaledDeltaTime, 360f);
                spinner.rectTransform.localEulerAngles = new Vector3(0f, 0f, -spinAngle);
            }
        }

        /// <summary>Projects one observed session state onto the overlay.</summary>
        internal void Present(PrivateSessionController.Transition transition, bool recovering, bool cloudLost, bool inFrontend, bool hasSession)
        {
            bool blocking = transition != PrivateSessionController.Transition.None;
            string message = GetMessage(transition);
            if (transition == PrivateSessionController.Transition.Returning && !hasSession)
            {
                message = "Volviendo al menú…";
            }
            else if (recovering && (blocking || !inFrontend))
            {
                message = "Reconectando…";
            }
            else if (!blocking && cloudLost && !inFrontend)
            {
                message = "La partida sigue por conexión directa";
            }
            bool visible = !string.IsNullOrEmpty(message);
            bool animated = visible && (blocking || recovering);
            Color edge = LobbyPalette.Cyan;
            if (message == "Reconectando…" || (!blocking && cloudLost))
            {
                edge = LobbyPalette.Warning;
            }
            if (backdrop.gameObject.activeSelf != visible)
            {
                backdrop.gameObject.SetActive(visible);
            }
            if (visible && (label.text != message || backdrop.raycastTarget != blocking ||
                spinner.gameObject.activeSelf != animated || plate.EdgeColor != edge))
            {
                label.text = message;
                plate.EdgeColor = edge;
                backdrop.color = Color.clear;
                plate.rectTransform.anchoredPosition = new Vector2(0, 450);
                if (blocking)
                {
                    backdrop.color = new Color32(0, 8, 17, 204);
                    plate.rectTransform.anchoredPosition = Vector2.zero;
                }
                backdrop.raycastTarget = blocking;
                PositionContent(animated);
            }
            SetNavigationBlocked(blocking);
        }

        /// <summary>Centers the visible text and the activity glyph as one group.</summary>
        private void PositionContent(bool animated)
        {
            spinner.gameObject.SetActive(animated);
            label.rectTransform.anchoredPosition = Vector2.zero;
            if (!animated)
            {
                return;
            }
            label.ForceMeshUpdate();
            Bounds textBounds = label.textBounds;
            float left = -(textBounds.size.x + SpinnerSize + SpinnerGap) * 0.5f;
            spinner.rectTransform.anchoredPosition = new Vector2(left + SpinnerSize * 0.5f, 0f);
            label.rectTransform.anchoredPosition = new Vector2(left + SpinnerSize + SpinnerGap - textBounds.min.x, -textBounds.center.y);
        }

        /// <summary>Restores the active EventSystem after a blocking transition.</summary>
        private void SetNavigationBlocked(bool blocking)
        {
            EventSystem target = null;
            if (blocking)
            {
                target = EventSystem.current;
            }
            if (lockedEvents == target)
            {
                return;
            }
            if (lockedEvents != null)
            {
                lockedEvents.sendNavigationEvents = previousNavigation;
            }
            lockedEvents = target;
            if (lockedEvents != null)
            {
                previousNavigation = lockedEvents.sendNavigationEvents;
                lockedEvents.sendNavigationEvents = false;
            }
        }

        /// <summary>Releases navigation when the persistent surface is disabled.</summary>
        private void OnDisable()
        {
            SetNavigationBlocked(false);
        }

        /// <summary>Selects feedback for the observed scene transition.</summary>
        private static string GetMessage(PrivateSessionController.Transition transition)
        {
            switch (transition)
            {
                case PrivateSessionController.Transition.Starting:
                    return "Iniciando partida…";
                case PrivateSessionController.Transition.LoadingArena:
                    return "Cargando Arena Naval…";
                case PrivateSessionController.Transition.WaitingForPlayers:
                    return "Esperando a los jugadores…";
                case PrivateSessionController.Transition.Returning:
                    return "Regresando a la sala…";
                case PrivateSessionController.Transition.SynchronizingScene:
                    return "Sincronizando la escena…";
                default:
                    return string.Empty;
            }
        }
    }
}
