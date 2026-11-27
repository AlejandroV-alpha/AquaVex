using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AquaVex.UI.Frontend
{
    /// <summary>Renders the approved lobby and exposes its local controls.</summary>
    public sealed class LobbyView : MonoBehaviour
    {
        [SerializeField] private Transform summary;
        [SerializeField] private Transform actions;
        [SerializeField] private Transform footer;
        [SerializeField] private TMP_Text roomCode;
        [SerializeField] private TMP_Text mode;
        [SerializeField] private TMP_Text connection;
        [SerializeField] private TMP_Text previewLabel;
        [SerializeField] private TMP_Text[] seatLabels;
        [SerializeField] private LobbyPlayerRow[] rows;
        [SerializeField] private Button[] controls;
        [SerializeField] private Sprite readyIcon;
        [SerializeField] private Sprite returnIcon;
        [SerializeField] private Sprite warningIcon;
        [SerializeField] private Sprite powerIcon;
        [SerializeField] private Sprite leaveIcon;

        private readonly LobbySeat[] displayed = new LobbySeat[6];
        private Button focusBeforeRequest;
        private bool previewActive;
        private bool modeModalOpen;
        private AngularPanel connectionPlate;
        private Image connectionIcon;
        private CanvasGroup summaryPresentation;
        private CanvasGroup[] rowPresentation;
        private CanvasGroup[] sideActionPresentation;
        private Button[] sideActions;
        private AngularPanel[] sideActionPlates;
        private float[] sideActionGlow;

        internal Button TeamA { get { return controls[0]; } }
        internal Button TeamB { get { return controls[1]; } }
        internal Button Copy { get { return controls[2]; } }
        internal Button Ready { get { return controls[3]; } }
        internal Button StartMatch { get { return controls[4]; } }
        internal Button ChangeMode { get { return controls[5]; } }
        internal Button Leave { get { return controls[6]; } }
        internal bool HasOpenModal { get { return modeModalOpen; } }

        /// <summary>Reserves keyboard focus for the mode modal and restores its opener on close.</summary>
        internal void SetModeModalOpen(bool open)
        {
            SetModalOpen(open, ChangeMode);
        }

        /// <summary>Reserves focus for the exit modal and restores its opener on cancellation.</summary>
        internal void SetExitModalOpen(bool open)
        {
            SetModalOpen(open, Leave);
        }

        /// <summary>Returns selection to an eligible opener when its modal closes.</summary>
        private void SetModalOpen(bool open, Button opener)
        {
            modeModalOpen = open;
            focusBeforeRequest = null;
            if (!open && isActiveAndEnabled && opener.IsActive() && opener.IsInteractable())
            {
                opener.Select();
            }
        }

        /// <summary>Draws a complete presentation and updates only changed player rows.</summary>
        internal void Render(LobbyDisplay display, bool preview = false)
        {
            previewActive = preview;
            EventSystem events = EventSystem.current;
            bool holdFocus = display.LocalRequestPending || !display.CanAct;
            if (!preview && holdFocus && focusBeforeRequest == null && events != null)
            {
                focusBeforeRequest = GetSelectedControl(events);
            }
            previewLabel.gameObject.SetActive(preview);
            roomCode.text = display.Code;
            mode.text = string.Empty;
            if (display.TeamSize > 0)
            {
                mode.text = display.TeamSize + " vs " + display.TeamSize;
            }
            ShowConnection(display.Connection);
            ShowRows(display);
            ShowSummary(display);
            ShowRoomDataFreshness(display.RoomDataStale);
            ShowActions(display);
            ShowFooter(display);
            connectionPlate.gameObject.SetActive(!display.TransitionCovered);
            footer.Find("Message").gameObject.SetActive(!display.TransitionCovered);
            if (!preview && !modeModalOpen)
            {
                RestoreFocus(holdFocus);
            }
        }

        /// <summary>Dims retained room information while it awaits a fresh snapshot.</summary>
        private void ShowRoomDataFreshness(bool stale)
        {
            if (summaryPresentation == null)
            {
                summaryPresentation = summary.gameObject.AddComponent<CanvasGroup>();
                rowPresentation = new CanvasGroup[rows.Length];
                for (int index = 0; index < rows.Length; index++)
                {
                    rowPresentation[index] = rows[index].gameObject.AddComponent<CanvasGroup>();
                }
            }
            float alpha = 1f;
            if (stale)
            {
                alpha = 0.78f;
            }
            summaryPresentation.alpha = alpha;
            foreach (CanvasGroup row in rowPresentation)
            {
                row.alpha = alpha;
            }
        }

        /// <summary>Uses the success treatment only for a confirmed cloud session.</summary>
        private void ShowConnection(string status)
        {
            if (connectionPlate == null)
            {
                connectionPlate = connection.GetComponentInParent<AngularPanel>(true);
                connectionIcon = connectionPlate.GetComponentInChildren<Image>(true);
            }
            bool connected = status == "CONECTADO";
            connection.text = status;
            if (connected)
            {
                connectionPlate.color = LobbyPalette.ConfirmationFill;
                connectionPlate.EdgeColor = LobbyPalette.Ready;
                connectionIcon.color = LobbyPalette.Ready;
                return;
            }
            connectionPlate.color = LobbyPalette.WarningFill;
            connectionPlate.EdgeColor = LobbyPalette.Warning;
            connectionIcon.color = LobbyPalette.Warning;
        }

        /// <summary>Removes all prior session data before showing the next connection.</summary>
        internal void Clear()
        {
            focusBeforeRequest = null;
            Render(new LobbyDisplay(), true);
            previewLabel.gameObject.SetActive(false);
        }

        /// <summary>Cycles the visible interactive controls using Tab and Shift plus Tab.</summary>
        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            EventSystem events = EventSystem.current;
            if (!previewActive && !modeModalOpen && events != null && events.sendNavigationEvents &&
                keyboard != null && keyboard.tabKey.wasPressedThisFrame)
            {
                focusBeforeRequest = null;
                Button next = FindNextControl(GetSelectedControl(events), keyboard.shiftKey.isPressed);
                if (next != null)
                {
                    next.Select();
                }
            }
        }

        /// <summary>Finds the next eligible control in the authored reading order.</summary>
        private Button FindNextControl(Button selected, bool reverse)
        {
            int index = Array.IndexOf(controls, selected);
            int direction = 1;
            if (reverse)
            {
                direction = -1;
                if (index < 0)
                {
                    index = 0;
                }
            }
            for (int step = 0; step < controls.Length; step++)
            {
                index = (index + direction + controls.Length) % controls.Length;
                Button control = controls[index];
                if (control.IsActive() && control.IsInteractable())
                {
                    return control;
                }
            }
            return null;
        }

        /// <summary>Updates existing row instances when their visible data or capacity changes.</summary>
        private void ShowRows(LobbyDisplay display)
        {
            for (int team = 0; team < 2; team++)
            {
                Color color = LobbyPalette.TeamA;
                if (team == 1)
                {
                    color = LobbyPalette.TeamB;
                }
                seatLabels[team].text = string.Empty;
                if (display.TeamSize > 0)
                {
                    seatLabels[team].text = display.GetTeamCount(team + 1) + " / " + display.TeamSize;
                }
                for (int slot = 0; slot < 3; slot++)
                {
                    int index = team * 3 + slot;
                    LobbyPlayerRow row = rows[index];
                    LobbySeat next = display.GetTeamSeat(team + 1, slot);
                    bool visible = slot < display.TeamSize;
                    if (row.gameObject.activeSelf != visible || !displayed[index].Matches(next))
                    {
                        row.Show(next.Name, next.Local, next.Host, next.Ready, color);
                        displayed[index] = next;
                        row.gameObject.SetActive(visible);
                    }
                }
            }
        }

        /// <summary>Renders the unassigned roster between the fixed title and occupancy regions.</summary>
        private void ShowSummary(LobbyDisplay display)
        {
            bool hasRoom = display.TeamSize > 0;
            int count = display.GetTeamCount(0);
            TMP_Text title = Label(summary, "Count");
            TMP_Text total = Label(summary, "Total");
            TMP_Text local = Label(summary, "LocalIndicator");
            RectTransform crown = (RectTransform)summary.Find("CompactHostCrown");
            RectTransform leftDivider = (RectTransform)summary.Find("Divider");
            RectTransform rightDivider = (RectTransform)summary.Find("OccupancyDivider");

            title.gameObject.SetActive(hasRoom);
            title.text = "SIN EQUIPO · " + count;
            total.text = string.Empty;
            if (hasRoom)
            {
                total.text = display.Count + "/" + display.TeamSize * 2 + " jugadores";
            }
            total.enableAutoSizing = true;
            total.fontSizeMin = 19f;
            total.fontSizeMax = 26f;
            summary.Find("People").gameObject.SetActive(hasRoom);
            leftDivider.gameObject.SetActive(hasRoom);
            rightDivider.gameObject.SetActive(hasRoom);
            summary.Find("LocalPortrait").gameObject.SetActive(false);
            summary.Find("HostName").gameObject.SetActive(false);
            crown.gameObject.SetActive(false);
            local.gameObject.SetActive(false);

            const int maxRows = 3;
            const float rowHeight = 22f;
            const float inset = 12f;
            const float columnGap = 12f;
            int rowsPerColumn = count;
            float listLeft = leftDivider.anchoredPosition.x + leftDivider.rect.width + inset;
            float listRight = rightDivider.anchoredPosition.x - inset;
            float columnWidth = listRight - listLeft;
            if (count > maxRows)
            {
                rowsPerColumn = Mathf.CeilToInt(count * 0.5f);
                columnWidth = (columnWidth - columnGap) * 0.5f;
            }
            float top = (((RectTransform)summary).rect.height - rowsPerColumn * rowHeight) * 0.5f;

            for (int index = 0; index < displayed.Length; index++)
            {
                TMP_Text name = Label(summary, "Player" + index);
                bool visible = index < count;
                name.gameObject.SetActive(visible);
                if (!visible)
                {
                    name.text = string.Empty;
                    continue;
                }

                LobbySeat seat = display.GetTeamSeat(0, index);
                float x = listLeft + index / rowsPerColumn * (columnWidth + columnGap);
                float y = top + index % rowsPerColumn * rowHeight;
                float width = columnWidth;
                if (seat.Host)
                {
                    crown.gameObject.SetActive(true);
                    Bounds(crown, x, y + (rowHeight - crown.rect.height) * 0.5f, crown.rect.width, crown.rect.height);
                    float crownSpace = crown.rect.width + 5f;
                    x += crownSpace;
                    width -= crownSpace;
                }
                ShowUnassignedName(name, local, seat, new Rect(x, y, width, rowHeight));
            }
        }

        /// <summary>Fits the whole name and its optional local marker inside one row.</summary>
        private static void ShowUnassignedName(TMP_Text name, TMP_Text marker, LobbySeat seat, Rect row)
        {
            const float nameSize = 22f;
            const float markerRatio = 0.84f;
            const float gap = 5f;
            const float fitMargin = 2f;
            name.text = seat.Name;
            name.richText = false;
            name.textWrappingMode = TextWrappingModes.NoWrap;
            name.enableAutoSizing = false;
            name.fontSize = nameSize;
            Vector2 preferred = name.GetPreferredValues(seat.Name, float.PositiveInfinity, float.PositiveInfinity);
            float markerWidth = 0f;
            float markerGap = 0f;
            if (seat.Local)
            {
                marker.gameObject.SetActive(true);
                marker.text = "(Tú)";
                marker.color = LobbyPalette.Cyan;
                marker.enableAutoSizing = false;
                marker.textWrappingMode = TextWrappingModes.NoWrap;
                marker.fontSize = nameSize * markerRatio;
                markerWidth = marker.preferredWidth;
                markerGap = gap;
            }

            float widthScale = (row.width - markerGap - fitMargin) / Mathf.Max(1f, preferred.x + markerWidth);
            float heightScale = (row.height - 1f) / Mathf.Max(1f, preferred.y);
            float scale = Mathf.Min(1f, Mathf.Min(widthScale, heightScale));
            name.fontSize = nameSize * scale;
            Bounds(name.rectTransform, row.x, row.y, row.width - markerWidth * scale - markerGap, row.height);
            if (seat.Local)
            {
                float end = row.x + preferred.x * scale;
                marker.fontSize = name.fontSize * markerRatio;
                Bounds(marker.rectTransform, end + gap, row.y, row.xMax - end - gap, row.height);
            }
        }

        /// <summary>Applies permissions and positions the role-dependent room actions.</summary>
        private void ShowActions(LobbyDisplay display)
        {
            ShowTeamSelector(TeamA.transform, display.LocalTeam == 1, display.TeamAFull, display.CanAct, LobbyPalette.Cyan, LobbyPalette.SecondaryPanel);
            ShowTeamSelector(TeamB.transform, display.LocalTeam == 2, display.TeamBFull, display.CanAct, LobbyPalette.TeamB, new Color32(48, 29, 19, 255));
            Button modeAction = controls[5];
            Button leave = controls[6];
            var leavePictogram = leave.transform.Find("LobbyPictogram").GetComponent<Image>();
            leavePictogram.sprite = leaveIcon;
            if (display.Host)
            {
                leavePictogram.sprite = powerIcon;
            }
            // The door has one extra pixel on the right in the source alpha bounds.
            float leaveX = 31f;
            if (!display.Host)
            {
                leaveX -= 0.15f;
            }
            Bounds(leavePictogram.rectTransform, leaveX, 15.5f, 39.5f, 39.5f);
            modeAction.gameObject.SetActive(display.Host);
            modeAction.interactable = !previewActive && display.Host && display.CanAct;
            leave.interactable = !previewActive && display.CanAct;
            Copy.interactable = !string.IsNullOrEmpty(display.Code) && (previewActive || display.CanAct);
            ShowSideActionAvailability();
            float copyY = -304;
            float leaveY = -397;
            if (!display.Host)
            {
                copyY = -213;
                leaveY = -304;
            }
            ((RectTransform)Copy.transform).anchoredPosition = new Vector2(0, copyY);
            ((RectTransform)leave.transform).anchoredPosition = new Vector2(0, leaveY);
        }

        /// <summary>Removes active illumination and dims blocked room actions during session operations.</summary>
        private void ShowSideActionAvailability()
        {
            if (sideActionPresentation == null)
            {
                sideActions = new[] { ChangeMode, Copy, Leave };
                sideActionPresentation = new CanvasGroup[sideActions.Length];
                sideActionPlates = new AngularPanel[sideActions.Length];
                sideActionGlow = new float[sideActions.Length];
                for (int index = 0; index < sideActions.Length; index++)
                {
                    Button action = sideActions[index];
                    sideActionPresentation[index] = action.gameObject.AddComponent<CanvasGroup>();
                    sideActionPlates[index] = action.transform.Find("LobbyPlate").GetComponent<AngularPanel>();
                    sideActionGlow[index] = sideActionPlates[index].GlowStrength;
                }
            }
            for (int index = 0; index < sideActionPresentation.Length; index++)
            {
                if (!previewActive && !sideActions[index].interactable)
                {
                    sideActionPresentation[index].alpha = 0.62f;
                    sideActionPlates[index].GlowStrength = 0f;
                }
                else
                {
                    sideActionPresentation[index].alpha = 1f;
                    sideActionPlates[index].GlowStrength = sideActionGlow[index];
                }
            }
        }

        /// <summary>Renders action eligibility and the host verdict in the existing footer.</summary>
        private void ShowFooter(LobbyDisplay display)
        {
            Transform wait = footer.Find("ClientWait");
            bool waiting = !display.Host && display.CanStart;
            StartMatch.gameObject.SetActive(display.Host);
            wait.gameObject.SetActive(waiting);
            footer.Find("ActionDivider").gameObject.SetActive(display.Host || waiting);
            SetAction(StartMatch.transform, display.Host && display.CanStart, LobbyPalette.Cyan, LobbyPalette.StartFill, 1f, true);
            Sprite icon = readyIcon;
            Color accent = LobbyPalette.Ready;
            Color fill = LobbyPalette.ReadyFill;
            TMP_Text label = Label(Ready.transform, "Label");
            label.text = "ESTOY LISTO";
            if (display.LocalReady)
            {
                icon = returnIcon;
                accent = LobbyPalette.Cyan;
                fill = LobbyPalette.CancelFill;
                label.text = "CANCELAR LISTO";
            }
            SetAction(Ready.transform, display.CanReady, accent, fill, 0.83f, false);
            Ready.transform.Find("LobbyPictogram").GetComponent<Image>().sprite = icon;
            Rect readyInk = new Rect(10f, 10f, 108f, 108f);
            if (display.LocalReady)
            {
                readyInk = new Rect(12f, 11f, 101f, 104f);
            }
            CenterFooterPair(label, (RectTransform)Ready.transform.Find("LobbyPictogram"), readyInk, 237, 360);
            if (waiting)
            {
                CenterFooterPair(Label(wait, "Label"), (RectTransform)wait.Find("Clock"),
                    new Rect(10f, 10f, 108f, 108f), 324, 491);
            }
            Transform plate = footer.Find("Message");
            TMP_Text message = Label(plate, "Label");
            message.text = display.Message;
            var mark = plate.Find("StateIcon").GetComponent<Image>();
            var background = plate.GetComponent<AngularPanel>();
            accent = LobbyPalette.Warning;
            background.color = LobbyPalette.WarningFill;
            mark.sprite = warningIcon;
            if (display.CanStart)
            {
                accent = LobbyPalette.Ready;
                background.color = LobbyPalette.ConfirmationFill;
                mark.sprite = readyIcon;
            }
            background.EdgeColor = accent;
            background.GlowStrength = 0.81f;
            mark.color = accent;
            plate.Find("Diagonal").GetComponent<Image>().color = accent;
            CenterPair(message, mark.rectTransform, 42, 20, 477, 76, 749);
        }

        /// <summary>Restores focus after a request unless the player selected another action.</summary>
        private void RestoreFocus(bool requestPending)
        {
            EventSystem events = EventSystem.current;
            if (events == null)
            {
                return;
            }
            Button selected = GetSelectedControl(events);
            if (selected != null && selected.IsActive() && selected.IsInteractable())
            {
                focusBeforeRequest = null;
                return;
            }
            if (requestPending)
            {
                return;
            }
            Button previous = focusBeforeRequest;
            focusBeforeRequest = null;
            events.SetSelectedGameObject(null);
            if (previous != null && previous.IsActive() && previous.IsInteractable())
            {
                previous.Select();
                return;
            }
            Button fallback = FindNextControl(null, false);
            if (fallback != null)
            {
                fallback.Select();
            }
        }

        /// <summary>Returns the selected button only when it belongs to this lobby.</summary>
        private Button GetSelectedControl(EventSystem events)
        {
            GameObject target = events.currentSelectedGameObject;
            if (target != null && target.transform.IsChildOf(transform) && target.TryGetComponent(out Button control))
            {
                return control;
            }
            return null;
        }

        /// <summary>Distinguishes the current team from an unavailable destination in the preview.</summary>
        private static void ShowTeamSelector(Transform selector, bool current, bool full, bool enabled, Color accent, Color fill)
        {
            bool blocked = !current && full;
            TMP_Text state = Label(selector, "TeamState");
            state.gameObject.SetActive(current || blocked);
            state.text = "ACTUAL";
            state.color = accent;
            selector.GetComponent<Button>().interactable = enabled && !blocked;
            selector.Find("LobbyChevron").gameObject.SetActive(!current && !blocked);
            AngularPanel plate = selector.Find("LobbyPlate").GetComponent<AngularPanel>();
            plate.GlowStrength = 0.76f;
            if (current)
            {
                plate.GlowStrength = 0.85f;
            }
            if (!enabled)
            {
                plate.GlowStrength = 0f;
            }
            if (blocked)
            {
                state.text = "LLENO";
                state.color = LobbyPalette.SecondaryText;
                fill = LobbyPalette.Panel;
                plate.GlowStrength = 0f;
            }
            if (!enabled)
            {
                accent = LobbyPalette.DisabledEdge;
                fill = LobbyPalette.DisabledFill;
                state.color = LobbyPalette.SecondaryText;
                plate.GlowStrength = 0f;
            }
            plate.color = fill;
            plate.EdgeColor = accent;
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

        /// <summary>Aligns footer pairs using the authored alpha bounds and visible TMP glyphs.</summary>
        private static void CenterFooterPair(TMP_Text label, RectTransform icon, Rect ink, float center, float labelWidth)
        {
            const float height = 98f;
            const float opticalHeight = 40f;
            const float gap = 24f;
            RectTransform rect = label.rectTransform;
            Bounds(rect, 0, 0, labelWidth, height);
            label.ForceMeshUpdate();
            Vector2 min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            Vector2 max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            TMP_TextInfo text = label.textInfo;
            for (int i = 0; i < text.characterCount; i++)
            {
                TMP_CharacterInfo glyph = text.characterInfo[i];
                if (glyph.isVisible)
                {
                    min = Vector2.Min(min, glyph.bottomLeft);
                    max = Vector2.Max(max, glyph.topRight);
                }
            }
            if (float.IsInfinity(min.x))
            {
                return;
            }
            float scale = opticalHeight / ink.height;
            float opaqueWidth = ink.width * scale;
            float left = center - (opaqueWidth + gap + max.x - min.x) * 0.5f;
            float top = -(min.y + max.y) * 0.5f - ink.center.y * scale;
            Bounds(icon, left - ink.x * scale, top, 128f * scale, 128f * scale);
            Bounds(rect, left + opaqueWidth + gap - min.x, 0, labelWidth, height);
        }

        /// <summary>Applies the palette for a single available or disabled footer action.</summary>
        private static void SetAction(Transform action, bool enabled, Color accent, Color fill, float glow, bool emphasizeIcon)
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
            var icon = action.Find("LobbyPictogram").GetComponent<Image>();
            plate.EdgeColor = accent;
            plate.GlowStrength = glow;
            plate.color = fill;
            icon.color = accent;
            if (enabled && emphasizeIcon)
            {
                icon.color = LobbyPalette.Text;
            }
            Transform chevron = action.Find("LobbyChevron");
            if (chevron != null)
            {
                chevron.GetComponent<Image>().color = accent;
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
