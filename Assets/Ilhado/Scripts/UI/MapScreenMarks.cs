using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class MapScreen : IMenuFocus
    {
        const float markHereWidth = 136f;
        const float markPinSize = 54f;
        const float markRowHeight = 46f;
        const float markRowStep = 49f;
        const int markRowsShown = 5;
        static readonly Vector2 markBox = new Vector2(32f, 47f);

        class MarkMarker
        {
            public Marker marker;
            public MarkPin pin;
            public MapMarks.View view;
        }

        class MarkRow
        {
            public Button button;
            public RectTransform rect;
            public MarkPin pin;
            public TextMeshProUGUI title;
            public TextMeshProUGUI note;
            public TextMeshProUGUI distance;
            public Button follow;
            public Button edit;
            public MapMarks.View view;
            public int meters = -1;
        }

        readonly List<MarkMarker> markMarkers = new List<MarkMarker>();
        readonly List<MarkRow> markRows = new List<MarkRow>();
        readonly List<MapMarks.View> markOrder = new List<MapMarks.View>();
        Button markHere;
        RectTransform markSection;
        TextMeshProUGUI markCount;
        TextMeshProUGUI markEmpty;
        ScrollRect markScroll;
        RectTransform markContent;
        RectTransform placesSection;
        float markTop;
        int markVersion = -1;
        bool markDirty;
        int hoveredMark = -1;
        Vector2 markPointer = new Vector2(-10000f, -10000f);

        public override bool closeOnEscape => !panelOpen;
        public int shownMarks { get; private set; }
        public int listedMarks => markOrder.Count;

        void BuildMarkButton()
        {
            var corner = new Vector2(1f, 0f);
            markHere = UiCoreStyle.AccentButton(viewport, "MarcarAqui", "Marcar aqui", MarkHere, UiTheme.smallSize);
            UiKit.Place((RectTransform)markHere.transform, corner, corner, new Vector2(-240f, 10f), new Vector2(markHereWidth, UiTheme.buttonHeight));
        }

        void BuildMarkList(RectTransform side, float width, float top)
        {
            markTop = top;
            markSection = UiCoreStyle.Section(side, "Marcacoes", "Marcações", top, width);
            markCount = UiCoreStyle.Line(UiKit.Label(markSection, "Quantas", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.BottomRight));
            UiKit.Stretch(markCount.rectTransform);
            markEmpty = UiKit.Label(side, "Vazio", "Clique com o botão direito no mapa para marcar um lugar, ou use <b>Marcar aqui</b> para guardar onde você está.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            UiCoreStyle.TopLeft(markEmpty.rectTransform, 0f, top + 36f, width, 46f);
            markScroll = InventoryUi.ScrollArea(side, "Marcas", out markContent);
            UiCoreStyle.TopLeft((RectTransform)markScroll.transform, 0f, top + 34f, width, markRowStep);
            LayoutMarkList(0);
        }

        void LayoutMarkList(int count)
        {
            float room = count == 0 ? 48f : Mathf.Min(count, markRowsShown) * markRowStep + (count > markRowsShown ? 18f : 0f);
            UiKit.SetActive(markEmpty, count == 0);
            UiKit.SetActive(markScroll, count > 0);
            RectTransform scroll = (RectTransform)markScroll.transform;
            scroll.sizeDelta = new Vector2(scroll.sizeDelta.x, room);
            markContent.sizeDelta = new Vector2(0f, count * markRowStep);
            float y = markTop + 34f + room + UiTheme.gapLarge;
            if (placesSection != null) placesSection.anchoredPosition = new Vector2(0f, -y);
            if (listScroll != null) ((RectTransform)listScroll.transform).offsetMax = new Vector2(0f, -y - 34f);
        }

        MarkMarker CreateMarkMarker()
        {
            var made = new MarkMarker { marker = CreateMarker(dynamicLayer, MapIcons.circleSprite, 10f, Color.clear, "", "") };
            Marker marker = made.marker;
            marker.icon.enabled = false;
            marker.rect.sizeDelta = markBox;
            marker.label.richText = false;
            marker.halo = UiKit.Panel(marker.rect, "Halo", UiTheme.accent, false);
            marker.halo.sprite = MapIcons.ringSprite;
            marker.halo.enabled = false;
            var foot = new Vector2(0.5f, 0f);
            UiKit.Place(marker.halo.rectTransform, foot, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46f, 46f));
            made.pin = MarkPin.Create(marker.rect, markPinSize);
            UiKit.Place(made.pin.rect, foot, foot, Vector2.zero, Vector2.zero);
            marker.labelBack.transform.SetAsLastSibling();
            marker.side = 2;
            Vector2 way = labelSides[marker.side];
            RectTransform back = marker.labelBack.rectTransform;
            back.anchorMin = new Vector2(0.5f + way.x * 0.5f, 0.5f + way.y * 0.5f);
            back.anchorMax = back.anchorMin;
            back.pivot = Vector2.one - back.anchorMin;
            back.anchoredPosition = way * 2f;
            return made;
        }

        void UpdateMarks(TerrainGenerator terrain, float time)
        {
            MapMarks marks = MapMarks.instance;
            int count = marks != null ? marks.visible.Count : 0;
            int version = marks != null ? marks.version : -1;
            if (version != markVersion || markDirty)
            {
                markVersion = version;
                markDirty = false;
                CheckPanel(marks);
                while (markMarkers.Count < count) markMarkers.Add(CreateMarkMarker());
                for (int i = 0; i < count; i++) Dress(markMarkers[i], marks.visible[i], marks);
                BuildMarkRows(marks);
            }
            hoveredMark = panelOpen || isTargeting || panning ? -1 : HitMark(markPointer);
            shownMarks = 0;
            for (int i = 0; i < markMarkers.Count; i++)
            {
                MarkMarker made = markMarkers[i];
                if (i >= count)
                {
                    Hide(made.marker);
                    continue;
                }
                made.marker.world = made.view.position;
                PlaceMark(made, terrain, time);
                if (made.marker.visible) shownMarks++;
                if (made.marker != focusMarker) made.marker.rect.localScale = Vector3.one * (i == hoveredMark ? 1.12f : 1f);
            }
            UpdatePanel(terrain, time);
        }

        void PlaceMark(MarkMarker made, TerrainGenerator terrain, float time)
        {
            Marker marker = made.marker;
            Place(marker, terrain);
            if (!marker.visible) return;
            marker.rect.anchoredPosition += new Vector2(0f, markBox.y * 0.5f);
            if (marker.halo.enabled) Pulse(marker, time, 1.4f);
        }

        void Dress(MarkMarker made, MapMarks.View view, MapMarks marks)
        {
            made.view = view;
            bool editing = panelOpen && !isDraft && view.id == editedId && view.mine;
            Color color = editing ? MarkStyle.ColorOf(editColor) : MarkStyle.ColorOf(view);
            made.pin.Set(editing ? editIcon : view.data.icon, color);
            made.marker.halo.enabled = view.isQuick || view.id == marks.followedId;
            made.marker.halo.color = view.isQuick ? MarkStyle.quickColor : UiTheme.accent;
            SetMarkerLabel(made.marker, editing ? EditedTitle() : view.title);
        }

        void OccupyMarks()
        {
            for (int i = 0; i < markMarkers.Count; i++) Occupy(markMarkers[i].marker);
            if (draft != null) Occupy(draft.marker);
            if (panelOpen) taken.Add(new Rect(panel.anchoredPosition - viewport.rect.center - new Vector2(0f, panel.sizeDelta.y), panel.sizeDelta));
        }

        void SeatMarkLabels()
        {
            if (draft != null) SeatLabel(draft.marker);
            for (int i = 0; i < markMarkers.Count; i++) SeatLabel(markMarkers[i].marker);
        }

        int HitMark(Vector2 local)
        {
            int best = -1;
            float least = float.MaxValue;
            for (int i = 0; i < markMarkers.Count; i++)
            {
                Marker marker = markMarkers[i].marker;
                if (!marker.visible) continue;
                Vector2 away = local - marker.rect.anchoredPosition;
                if (Mathf.Abs(away.x) > markBox.x * 0.5f + 2f || Mathf.Abs(away.y) > markBox.y * 0.5f + 3f || away.sqrMagnitude >= least) continue;
                least = away.sqrMagnitude;
                best = i;
            }
            return best;
        }

        Vector3 SnapToMark(Vector2 local, Vector3 point)
        {
            int hit = HitMark(local);
            return hit >= 0 ? markMarkers[hit].view.position : point;
        }

        bool MarkClick(PointerEventData eventData)
        {
            if (isTargeting) return false;
            TerrainGenerator terrain = Game.terrain;
            if (eventData.dragging || terrain == null || !terrain.isGenerated || MapMarks.instance == null || OverPanel(eventData.position)) return true;
            if (!TryViewportLocal(eventData.position, out Vector2 local)) return true;
            bool right = eventData.button == PointerEventData.InputButton.Right;
            if (!right && eventData.button != PointerEventData.InputButton.Left) return true;
            int hit = HitMark(local);
            MapMarks.View target = hit >= 0 ? markMarkers[hit].view : null;
            ClosePanel(true);
            if (target != null && !target.isQuick) OpenPanel(target);
            else if (right) BeginDraft(MapMarks.Ground(terrain.Map01ToWorld(center + local / (viewSize * zoom))));
            return true;
        }

        void TrackMarks(Vector2 screenPosition)
        {
            if (!TryViewportLocal(screenPosition, out markPointer)) markPointer = new Vector2(-10000f, -10000f);
        }

        public void MarkHere()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || Game.terrain == null || !Game.terrain.isGenerated || isTargeting) return;
            ClosePanel(true);
            Vector2 at = Game.terrain.WorldToMap01(player.transform.position);
            float half = 0.4f / targetZoom;
            if (Mathf.Abs(at.x - targetCenter.x) > half || Mathf.Abs(at.y - targetCenter.y) > half) targetCenter = ClampCenter(at, targetZoom);
            BeginDraft(player.transform.position);
        }

        void BuildMarkRows(MapMarks marks)
        {
            markOrder.Clear();
            int mine = 0;
            for (int i = 0; marks != null && i < marks.visible.Count; i++)
            {
                MapMarks.View view = marks.visible[i];
                if (view.mine && !view.isQuick) mine++;
                int rank = Rank(view, marks);
                int at = markOrder.Count;
                while (at > 0 && Rank(markOrder[at - 1], marks) > rank) at--;
                markOrder.Insert(at, view);
            }
            markCount.text = mine > 0 ? "Suas: " + mine + " de " + MapMarks.limit : string.Empty;
            while (markRows.Count < markOrder.Count) markRows.Add(CreateMarkRow(markRows.Count));
            for (int i = 0; i < markRows.Count; i++)
            {
                MarkRow row = markRows[i];
                bool used = i < markOrder.Count;
                UiKit.SetActive(row.rect, used);
                if (!used) continue;
                MapMarks.View view = markOrder[i];
                bool followed = view.id == marks.followedId;
                row.view = view;
                row.meters = -1;
                row.pin.Set(view.data.icon, MarkStyle.ColorOf(view));
                InventoryUi.SetText(row.title, view.isQuick ? view.mine ? "Seu aviso" : view.owner + " marcou aqui" : view.title);
                UiCoreStyle.Paint(row.button, followed ? UiTheme.rowSelected : UiTheme.row, followed ? UiTheme.rowSelectedHover : UiTheme.rowHover);
                UiKit.SetActive(row.follow, !view.isQuick);
                UiKit.SetActive(row.edit, !view.isQuick && view.mine);
                row.follow.GetComponent<MenuButtonFx>().SetColor(followed ? UiTheme.accent : UiTheme.textDim);
            }
            LayoutMarkList(markOrder.Count);
            UpdateMarkRows();
        }

        static int Rank(MapMarks.View view, MapMarks marks) => view.isQuick ? 0 : view.id == marks.followedId ? 1 : view.mine ? 2 : 3;

        static string NoteOf(MapMarks.View view)
        {
            if (view.isQuick) return "Some em " + Mathf.Max(0, Mathf.CeilToInt(view.data.until - MapMarks.instance.clock)) + " s";
            if (!view.mine) return "De " + view.owner;
            return view.data.shared ? "Seu grupo vê" : "Só você vê";
        }

        void UpdateMarkRows()
        {
            PlayerAgent player = Game.localPlayer;
            for (int i = 0; i < markOrder.Count && i < markRows.Count; i++)
            {
                MarkRow row = markRows[i];
                if (row.meters < 0 || row.view.isQuick) InventoryUi.SetText(row.note, NoteOf(row.view));
                if (player == null) continue;
                int meters = FlatMeters(player.transform.position, row.view.position);
                if (meters == row.meters) continue;
                row.meters = meters;
                row.distance.SetText("{0} m", meters);
            }
        }

        static int FlatMeters(Vector3 from, Vector3 to) => Mathf.RoundToInt(new Vector2(to.x - from.x, to.z - from.z).magnitude);

        MarkRow CreateMarkRow(int index)
        {
            var row = new MarkRow();
            row.button = UiCoreStyle.Button(markContent, "Marcacao", string.Empty, () => FocusMark(row.view));
            row.rect = (RectTransform)row.button.transform;
            row.rect.anchorMin = new Vector2(0f, 1f);
            row.rect.anchorMax = Vector2.one;
            row.rect.pivot = new Vector2(0.5f, 1f);
            row.rect.sizeDelta = new Vector2(0f, markRowHeight);
            row.rect.anchoredPosition = new Vector2(0f, -index * markRowStep);
            var left = new Vector2(0f, 0.5f);
            row.pin = MarkPin.Create(row.rect, 48f);
            row.pin.SetBadge(true);
            UiKit.Place(row.pin.rect, left, left, new Vector2(24f, 0f), Vector2.zero);
            row.title = InventoryUi.Text(row.rect, string.Empty, UiTheme.smallSize, UiTheme.text, new Vector2(48f, -3f), new Vector2(250f, 22f));
            row.title.fontStyle = FontStyles.Bold;
            row.title.richText = false;
            row.title.textWrappingMode = TextWrappingModes.NoWrap;
            row.title.overflowMode = TextOverflowModes.Ellipsis;
            row.note = InventoryUi.Text(row.rect, string.Empty, UiTheme.tinySize, UiTheme.textDim, new Vector2(48f, -24f), new Vector2(250f, 19f));
            row.note.richText = false;
            row.note.textWrappingMode = TextWrappingModes.NoWrap;
            row.distance = UiCoreStyle.Line(UiKit.Label(row.rect, "Distancia", string.Empty, UiTheme.smallSize, UiTheme.textSoft, TextAlignmentOptions.Right));
            UiKit.Stretch(row.distance.rectTransform, 300f, 88f, 0f, 0f);
            var right = new Vector2(1f, 0.5f);
            row.edit = RowButton(row.rect, "Editar", UiIcon.Edit, () => EditMark(row.view));
            UiKit.Place((RectTransform)row.edit.transform, right, right, new Vector2(-42f, 0f), new Vector2(36f, 36f));
            row.follow = RowButton(row.rect, "Seguir", UiIcon.Follow, () => FollowMark(row.view));
            UiKit.Place((RectTransform)row.follow.transform, right, right, new Vector2(-4f, 0f), new Vector2(36f, 36f));
            InventoryHover.Attach(row.button.gameObject, index).clicked = (hover, eventData) =>
            {
                if (eventData.button == PointerEventData.InputButton.Right) EditMark(row.view);
            };
            return row;
        }

        static Button RowButton(Transform parent, string name, UiIcon icon, UnityEngine.Events.UnityAction action)
        {
            Button button = UiCoreStyle.IconButton(parent, name, icon, action, 19f);
            UiCoreStyle.Paint(button, Color.clear, new Color(1f, 1f, 1f, 0.1f));
            button.GetComponent<MenuButtonFx>().SetColor(UiTheme.textDim);
            return button;
        }

        void FocusMark(MapMarks.View view)
        {
            for (int i = 0; view != null && i < markMarkers.Count; i++)
            {
                if (markMarkers[i].view != view) continue;
                Focus(markMarkers[i].marker);
                return;
            }
        }

        void EditMark(MapMarks.View view)
        {
            if (view == null || view.isQuick || isTargeting) return;
            ClosePanel(true);
            FocusMark(view);
            OpenPanel(view);
        }

        void FollowMark(MapMarks.View view)
        {
            if (view != null && MapMarks.instance != null) MapMarks.instance.Follow(view.id);
        }

        public void FocusDefault()
        {
            if (!isOpen || !GameInput.usingPad && !GameInput.navigating) return;
            UiCoreStyle.Select(panelOpen ? panelMain : markHere);
        }

        public bool ScreenPointOf(Vector3 world, out Vector2 screen)
        {
            Vector2 local = (Game.terrain.WorldToMap01(world) - center) * (viewSize * zoom);
            screen = RectTransformUtility.WorldToScreenPoint(eventCamera, viewport.TransformPoint(local + viewport.rect.center));
            return Mathf.Abs(local.x) <= viewSize * 0.5f && Mathf.Abs(local.y) <= viewSize * 0.5f;
        }

        public void LookAt(Vector3 world, float scale)
        {
            targetZoom = Mathf.Clamp(scale, minZoom, maxZoom);
            targetCenter = ClampCenter(Game.terrain.WorldToMap01(world), targetZoom);
            zoom = targetZoom;
            center = targetCenter;
        }
    }
}
