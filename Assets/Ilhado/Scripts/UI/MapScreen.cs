using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class MapScreen : UiScreen, IPointerMoveHandler, IScrollHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        const float windowWidth = 1460f;
        const float windowHeight = 988f;
        const float viewSize = 900f;
        const float viewTop = UiCoreStyle.headerHeight + UiTheme.gapLarge;
        const float legendStep = 32f;
        const float minZoom = 1f;
        const float maxZoom = 8f;
        const int gridDivisions = 8;
        const float buttonsWidth = 384f;
        const float buttonsHeight = 58f;

        class Marker
        {
            public RectTransform rect;
            public Image icon;
            public Image halo;
            public TextMeshProUGUI glyph;
            public TextMeshProUGUI label;
            public Image labelBack;
            public Vector3 world;
            public float labelZoom;
            public bool hasLabel;
            public bool clamp;
            public bool visible;
            public int side;
        }

        static readonly Vector2[] labelSides = { new Vector2(0f, -1f), new Vector2(0f, 1f), new Vector2(1f, 0f), new Vector2(-1f, 0f) };

        readonly List<Marker> poiMarkers = new List<Marker>();
        readonly List<Marker> allyMarkers = new List<Marker>();
        readonly List<Marker> flagMarkers = new List<Marker>();
        readonly List<Marker> allyBedMarkers = new List<Marker>();
        readonly List<Marker> bagMarkers = new List<Marker>();
        readonly List<Image> verticalLines = new List<Image>();
        readonly List<Image> horizontalLines = new List<Image>();
        readonly List<TextMeshProUGUI> columnLabels = new List<TextMeshProUGUI>();
        readonly List<TextMeshProUGUI> rowLabels = new List<TextMeshProUGUI>();
        readonly List<InventoryHover> poiRows = new List<InventoryHover>();
        readonly List<TextMeshProUGUI> poiDistanceLabels = new List<TextMeshProUGUI>();
        readonly List<int> poiDistances = new List<int>();
        RectTransform host;
        RectTransform window;
        RectTransform viewport;
        RectTransform poiLayer;
        RectTransform dynamicLayer;
        RectTransform gridLayer;
        RawImage mapImage;
        RawImage chartImage;
        TextMeshProUGUI titleLabel;
        TextMeshProUGUI clockLabel;
        TextMeshProUGUI cursorLabel;
        TextMeshProUGUI unavailableLabel;
        Image cursorBack;
        RectTransform listContent;
        ScreenTabs tabs;
        ScrollRect listScroll;
        Marker playerMarker;
        Marker bedMarker;
        readonly List<Marker> bossMarkers = new List<Marker>();
        readonly List<Marker> altarMarkers = new List<Marker>();
        readonly List<Rect> taken = new List<Rect>();
        Camera eventCamera;
        Texture2D mapTexture;
        MapDefinition builtMap;
        int builtSeed = int.MinValue;
        Vector2 center = new Vector2(0.5f, 0.5f);
        Vector2 targetCenter = new Vector2(0.5f, 0.5f);
        float zoom = 1f;
        float targetZoom = 1f;
        float nextSlowUpdate;
        Marker focusMarker;
        float focusUntil;
        Vector3 bedPosition;
        bool hasBed;
        bool panning;
        bool refreshNames;
        bool subscribed;
        int cursorColumn = -1;
        int cursorRow = -1;
        int cursorDistance = -1;

        protected override void Build()
        {
            host = InventoryUi.PrepareHost(this);
            Image background = UiKit.Panel(host, "Fundo", ScreenTabs.backdrop);
            UiKit.Stretch(background.rectTransform);
            window = InventoryUi.Window(host, "Mapa", new Vector2(windowWidth, windowHeight));
            window.anchoredPosition = new Vector2(0f, -ScreenTabs.height * 0.5f);
            tabs = ScreenTabs.Create(host, root, ScreenTab.Map);
            titleLabel = UiCoreStyle.Header(window, "Mapa");
            clockLabel = UiCoreStyle.HeaderNote((RectTransform)titleLabel.transform.parent, "", UiTheme.textDim);
            BuildViewport();
            BuildSidebar();
            if (!subscribed)
            {
                subscribed = true;
                GameEvents.worldReady += HandleWorldReady;
            }
        }

        protected override void OnDestroy()
        {
            if (subscribed)
            {
                subscribed = false;
                GameEvents.worldReady -= HandleWorldReady;
            }
            base.OnDestroy();
        }

        void HandleWorldReady()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            WorldState world = Game.world;
            TerrainGenerator terrain = Game.terrain;
            if (world == null || terrain == null || !terrain.isGenerated) return;
            terrain.BuildMapTexture(TerrainGenerator.mapResolution);
        }

        void BuildViewport()
        {
            Image frame = UiKit.Panel(window, "Visor", new Color(0.04f, 0.1f, 0.16f, 1f));
            viewport = frame.rectTransform;
            UiKit.Place(viewport, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(UiTheme.gapLarge, -viewTop), new Vector2(viewSize, viewSize));
            viewport.gameObject.AddComponent<RectMask2D>();
            RectTransform chartRect = UiKit.CreateRect("Carta", viewport);
            UiKit.Stretch(chartRect);
            chartImage = chartRect.gameObject.AddComponent<RawImage>();
            chartImage.raycastTarget = false;
            chartImage.enabled = false;
            RectTransform imageRect = UiKit.CreateRect("Imagem", viewport);
            UiKit.Stretch(imageRect);
            mapImage = imageRect.gameObject.AddComponent<RawImage>();
            mapImage.raycastTarget = true;
            mapImage.color = Color.white;
            gridLayer = UiKit.CreateRect("Grade", viewport);
            UiKit.Stretch(gridLayer);
            var middle = new Vector2(0.5f, 0.5f);
            for (int i = 1; i < gridDivisions; i++)
            {
                Image vertical = UiKit.Panel(gridLayer, "LinhaV", new Color(1f, 1f, 1f, 0.13f), false);
                UiKit.Place(vertical.rectTransform, middle, middle, Vector2.zero, new Vector2(1f, viewSize));
                verticalLines.Add(vertical);
                Image horizontal = UiKit.Panel(gridLayer, "LinhaH", new Color(1f, 1f, 1f, 0.13f), false);
                UiKit.Place(horizontal.rectTransform, middle, middle, Vector2.zero, new Vector2(viewSize, 1f));
                horizontalLines.Add(horizontal);
            }
            for (int i = 0; i < gridDivisions; i++)
            {
                TextMeshProUGUI column = UiKit.Label(gridLayer, "Coluna", ((char)('A' + i)).ToString(), UiTheme.smallSize, new Color(1f, 1f, 1f, 0.7f), TextAlignmentOptions.Center);
                column.fontStyle = FontStyles.Bold;
                UiKit.Place(column.rectTransform, middle, middle, Vector2.zero, new Vector2(30f, 22f));
                columnLabels.Add(column);
                TextMeshProUGUI row = UiKit.Label(gridLayer, "Linha", (i + 1).ToString(), UiTheme.smallSize, new Color(1f, 1f, 1f, 0.7f), TextAlignmentOptions.Center);
                row.fontStyle = FontStyles.Bold;
                UiKit.Place(row.rectTransform, middle, middle, Vector2.zero, new Vector2(30f, 22f));
                rowLabels.Add(row);
            }
            poiLayer = UiKit.CreateRect("Locais", viewport);
            UiKit.Stretch(poiLayer);
            dynamicLayer = UiKit.CreateRect("Marcadores", viewport);
            UiKit.Stretch(dynamicLayer);
            bedMarker = CreateMarker(dynamicLayer, MapIcons.diamondSprite, 22f, HudMinimap.bedColor, "⌂", "Sua cama");
            playerMarker = CreateMarker(dynamicLayer, MapIcons.arrowSprite, 30f, UiTheme.accent, "", "");
            playerMarker.clamp = true;
            playerMarker.halo = CreateHalo(playerMarker, UiTheme.accent);
            Image frameBorder = InventoryUi.Frame(viewport, new Color(1f, 1f, 1f, 0.25f), 2f);
            frameBorder.transform.SetAsLastSibling();
            unavailableLabel = UiKit.Label(viewport, "Indisponivel", "O mapa aparece quando você estiver em um mundo.", UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Stretch(unavailableLabel.rectTransform, 40f, 40f, 40f, 40f);
            cursorBack = UiKit.Panel(viewport, "Cursor", UiTheme.panel, false);
            UiKit.Place(cursorBack.rectTransform, Vector2.zero, Vector2.zero, new Vector2(10f, 10f), new Vector2(210f, 32f));
            cursorBack.gameObject.SetActive(false);
            cursorLabel = UiKit.Label(cursorBack.rectTransform, "Texto", "", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left);
            cursorLabel.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(cursorLabel.rectTransform, 10f, 6f, 0f, 0f);
            var corner = new Vector2(1f, 0f);
            Button recenter = UiCoreStyle.Button(viewport, "Centralizar", "Centralizar", CenterOnPlayer, UiTheme.smallSize);
            UiKit.Place((RectTransform)recenter.transform, corner, corner, new Vector2(-106f, 10f), new Vector2(130f, UiTheme.buttonHeight));
            Button zoomOut = UiCoreStyle.IconButton(viewport, "Menos", UiIcon.Minus, () => ZoomBy(1f / 1.6f, Vector2.zero), 18f);
            UiKit.Place((RectTransform)zoomOut.transform, corner, corner, new Vector2(-58f, 10f), new Vector2(UiTheme.buttonHeight, UiTheme.buttonHeight));
            Button zoomIn = UiCoreStyle.IconButton(viewport, "Mais", UiIcon.Plus, () => ZoomBy(1.6f, Vector2.zero), 18f);
            UiKit.Place((RectTransform)zoomIn.transform, corner, corner, new Vector2(-10f, 10f), new Vector2(UiTheme.buttonHeight, UiTheme.buttonHeight));
            BuildMarkButton();
            BuildPanel();
        }

        void BuildSidebar()
        {
            RectTransform side = UiKit.CreateRect("Lateral", window);
            float width = windowWidth - viewSize - UiTheme.gapLarge * 3f;
            UiCoreStyle.TopLeft(side, viewSize + UiTheme.gapLarge * 2f, viewTop, width, viewSize);
            UiCoreStyle.Section(side, "Legenda", "Legenda", 0f, width);
            int index = 0;
            Legend(side, MapIcons.arrowSprite, UiTheme.accent, "", "Você", index++);
            Legend(side, MapIcons.circleSprite, UiTheme.good, "", "Aliados", index++);
            Legend(side, MapIcons.diamondSprite, HudMinimap.bedColor, "⌂", "Camas", index++);
            Legend(side, MapIcons.diamondSprite, HudMinimap.flagColor, "▲", "Território", index++);
            Legend(side, MapIcons.circleSprite, HudMinimap.bagColor, "×", "Sua mochila", index++);
            Legend(side, MapIcons.circleSprite, new Color(0.9f, 0.12f, 0.16f, 1f), "!", "Chefe", index++);
            Legend(side, MapIcons.diamondSprite, MapIntel.altarColor, "3", "Altar de desafio", index++);
            Legend(side, MapIcons.circleSprite, MapIntel.KindColor(PoiKind.Camp), MapIntel.KindGlyph(PoiKind.Camp), "Acampamento", index++);
            Legend(side, MapIcons.circleSprite, MapIntel.KindColor(PoiKind.Military), MapIntel.KindGlyph(PoiKind.Military), "Base militar", index++);
            Legend(side, MapIcons.circleSprite, MapIntel.KindColor(PoiKind.DeadZone), MapIntel.KindGlyph(PoiKind.DeadZone), "Zona Morta", index++);
            Legend(side, MapIcons.circleSprite, MapIntel.KindColor(PoiKind.Airfield), MapIntel.KindGlyph(PoiKind.Airfield), "Base aérea", index++);
            Legend(side, UiIcons.Get(UiIcon.Pin), MarkStyle.ColorOf(0), "", "Marcação", index++);
            float y = legendTop + (index + 1) / 2 * legendStep + UiTheme.gapLarge;
            float marksTop = y;
            placesSection = UiCoreStyle.Section(side, "Locais", "Locais", y, width);
            listScroll = InventoryUi.ScrollArea(side, "Lista", out listContent);
            RectTransform listRect = (RectTransform)listScroll.transform;
            listRect.anchorMin = new Vector2(0f, 0f);
            listRect.anchorMax = new Vector2(1f, 1f);
            listRect.pivot = new Vector2(0.5f, 0.5f);
            listRect.offsetMin = Vector2.zero;
            listRect.offsetMax = new Vector2(0f, -y - 34f);
            BuildMarkList(side, width, marksTop);
            BuildAurora(side);
        }

        const float legendTop = 36f;

        void Legend(RectTransform parent, Sprite sprite, Color color, string glyph, string text, int index)
        {
            float x = index % 2 * parent.sizeDelta.x * 0.5f;
            float y = legendTop + index / 2 * legendStep;
            Image icon = UiKit.Panel(parent, "Icone", color, false);
            icon.sprite = sprite;
            UiCoreStyle.TopLeft(icon.rectTransform, x + 4f, y + 4f, 20f, 20f);
            if (glyph.Length > 0)
            {
                TextMeshProUGUI mark = UiKit.Label(icon.rectTransform, "Simbolo", glyph, UiTheme.tinySize - 2f, new Color(0.08f, 0.08f, 0.1f, 1f), TextAlignmentOptions.Midline);
                mark.fontStyle = FontStyles.Bold;
                UiKit.Stretch(mark.rectTransform);
            }
            TextMeshProUGUI label = UiCoreStyle.Line(UiKit.Label(parent, "Texto", text, UiTheme.smallSize, UiTheme.text));
            UiCoreStyle.TopLeft(label.rectTransform, x + 34f, y, parent.sizeDelta.x * 0.5f - 40f, 28f);
        }

        Marker CreateMarker(RectTransform parent, Sprite sprite, float size, Color color, string glyph, string label)
        {
            var marker = new Marker();
            marker.rect = UiKit.CreateRect("Marcador", parent);
            var middle = new Vector2(0.5f, 0.5f);
            UiKit.Place(marker.rect, middle, middle, Vector2.zero, new Vector2(size, size));
            marker.icon = UiKit.Panel(marker.rect, "Icone", color, false);
            marker.icon.sprite = sprite;
            UiKit.Stretch(marker.icon.rectTransform);
            if (glyph.Length > 0)
            {
                marker.glyph = UiKit.Label(marker.rect, "Simbolo", glyph, Mathf.Max(11f, size * 0.55f), new Color(0.07f, 0.07f, 0.09f, 1f), TextAlignmentOptions.Midline);
                marker.glyph.fontStyle = FontStyles.Bold;
                marker.glyph.textWrappingMode = TextWrappingModes.NoWrap;
                UiKit.Stretch(marker.glyph.rectTransform);
            }
            marker.labelBack = UiKit.Panel(marker.rect, "FundoNome", new Color(0f, 0f, 0f, 0.62f), false);
            UiKit.Place(marker.labelBack.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 1f), new Vector2(0f, -2f), new Vector2(40f, 20f));
            var layout = marker.labelBack.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(6, 6, 1, 1);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            var fitter = marker.labelBack.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            marker.label = UiKit.Label(marker.labelBack.rectTransform, "Nome", label, UiTheme.tinySize, UiTheme.text, TextAlignmentOptions.Center);
            marker.label.fontStyle = FontStyles.Bold;
            marker.label.textWrappingMode = TextWrappingModes.NoWrap;
            SetMarkerLabel(marker, label);
            marker.rect.gameObject.SetActive(false);
            return marker;
        }

        Image CreateHalo(Marker marker, Color color)
        {
            Image halo = UiKit.Panel(marker.rect, "Halo", color, false);
            halo.sprite = MapIcons.ringSprite;
            var middle = new Vector2(0.5f, 0.5f);
            UiKit.Place(halo.rectTransform, middle, middle, Vector2.zero, marker.rect.sizeDelta * 1.6f);
            halo.transform.SetAsFirstSibling();
            return halo;
        }

        static void SetMarkerLabel(Marker marker, string text)
        {
            bool show = !string.IsNullOrEmpty(text);
            marker.hasLabel = show;
            if (marker.labelBack.gameObject.activeSelf != show) marker.labelBack.gameObject.SetActive(show);
            if (show && marker.label.text != text) marker.label.text = text;
        }

        protected override void OnOpened()
        {
            eventCamera = InventoryUi.EventCamera(this);
            InventoryUi.FitWindow(window, host, new Vector2(windowWidth, windowHeight), 18f + ScreenTabs.height);
            EnsureWorld();
            FollowPlayer();
            nextSlowUpdate = 0f;
            refreshNames = true;
            tabs.Refresh();
            StartTargeting();
            if (!root.switchingTab) Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            panning = false;
            ClosePanel(true);
            EndTargeting();
            if (focusMarker != null) focusMarker.rect.localScale = Vector3.one;
            focusMarker = null;
            if (!root.switchingTab) Sfx.Play(SfxId.UiClose, 0.45f);
        }

        void EnsureWorld()
        {
            TerrainGenerator terrain = Game.terrain;
            bool available = terrain != null && terrain.isGenerated;
            unavailableLabel.enabled = !available;
            mapImage.enabled = available;
            gridLayer.gameObject.SetActive(available);
            if (!available) return;
            MapDefinition map = terrain.map;
            if (map != builtMap || terrain.seed != builtSeed || mapTexture == null)
            {
                builtMap = map;
                builtSeed = terrain.seed;
                mapTexture = terrain.BuildMapTexture(TerrainGenerator.mapResolution);
                center = new Vector2(0.5f, 0.5f);
                targetCenter = center;
                zoom = terrain.hasOcean ? 2.2f : 1f;
                targetZoom = zoom;
                BuildPoiMarkers();
            }
            mapImage.texture = mapTexture;
            mapImage.enabled = mapTexture != null;
            chartImage.texture = terrain.chartTexture;
            chartImage.enabled = mapImage.enabled && chartImage.texture != null;
            titleLabel.text = map != null && !string.IsNullOrEmpty(map.displayName) ? map.displayName : "Mapa";
            UpdatePoiList();
        }

        void BuildPoiMarkers()
        {
            for (int i = 0; i < poiMarkers.Count; i++) Destroy(poiMarkers[i].rect.gameObject);
            poiMarkers.Clear();
            for (int i = 0; i < poiRows.Count; i++) Destroy(poiRows[i].gameObject);
            poiRows.Clear();
            poiDistanceLabels.Clear();
            poiDistances.Clear();
            PoiGenerator pois = Game.pois;
            if (pois == null || pois.pois == null) return;
            IReadOnlyList<PoiInfo> list = pois.pois;
            for (int i = 0; i < list.Count; i++)
            {
                PoiInfo poi = list[i];
                string name = string.IsNullOrEmpty(poi.name) ? MapIntel.KindName(poi) : poi.name;
                float size = MarkerSize(poi.kind);
                Marker marker = CreateMarker(poiLayer, MapIcons.circleSprite, size, MapIntel.KindColor(poi), MapIntel.KindGlyph(poi), name);
                marker.world = poi.position;
                marker.labelZoom = MapIntel.KindLabelZoom(poi.kind);
                marker.rect.gameObject.SetActive(true);
                poiMarkers.Add(marker);
                poiRows.Add(CreatePoiRow(i, poi, name));
            }
            listContent.sizeDelta = new Vector2(0f, poiRows.Count * 52f + 6f);
        }

        static float MarkerSize(PoiKind kind)
        {
            switch (kind)
            {
                case PoiKind.Town: return 28f;
                case PoiKind.Cabin:
                case PoiKind.SurvivorCamp:
                case PoiKind.FishingCamp:
                case PoiKind.Outpost:
                case PoiKind.GasStation: return 18f;
                default: return 24f;
            }
        }

        InventoryHover CreatePoiRow(int index, PoiInfo poi, string name)
        {
            Image row = UiKit.Panel(listContent, "Local", UiTheme.row);
            RectTransform rect = row.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(0f, 48f);
            rect.anchoredPosition = new Vector2(0f, -index * 52f);
            Image icon = UiKit.Panel(rect, "Icone", MapIntel.KindColor(poi), false);
            icon.sprite = MapIcons.circleSprite;
            UiKit.Place(icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(26f, 26f));
            TextMeshProUGUI mark = UiKit.Label(icon.rectTransform, "Simbolo", MapIntel.KindGlyph(poi), UiTheme.tinySize, new Color(0.08f, 0.08f, 0.1f, 1f), TextAlignmentOptions.Midline);
            mark.fontStyle = FontStyles.Bold;
            UiKit.Stretch(mark.rectTransform);
            TextMeshProUGUI title = InventoryUi.Text(rect, name, UiTheme.smallSize, UiTheme.text, new Vector2(46f, -4f), new Vector2(300f, 22f));
            title.fontStyle = FontStyles.Bold;
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.overflowMode = TextOverflowModes.Ellipsis;
            TextMeshProUGUI kind = InventoryUi.Text(rect, MapIntel.KindName(poi), UiTheme.tinySize, UiTheme.textDim, new Vector2(46f, -26f), new Vector2(300f, 20f));
            kind.textWrappingMode = TextWrappingModes.NoWrap;
            TextMeshProUGUI distance = UiKit.Label(rect, "Distancia", "", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right);
            distance.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(distance.rectTransform, 300f, 12f, 0f, 0f);
            poiDistanceLabels.Add(distance);
            poiDistances.Add(-1);
            InventoryHover hover = InventoryHover.Attach(row.gameObject, index);
            hover.clicked = (h, eventData) => FocusPoi(h.index);
            hover.entered = (h, eventData) => HighlightRow(h, true);
            hover.exited = h => HighlightRow(h, false);
            return hover;
        }

        void HighlightRow(InventoryHover row, bool highlighted)
        {
            var image = row.GetComponent<Image>();
            if (image != null) image.color = highlighted ? UiTheme.rowHover : UiTheme.row;
        }

        void UpdatePoiList()
        {
            PlayerAgent player = Game.localPlayer;
            int count = Mathf.Min(poiDistanceLabels.Count, poiMarkers.Count);
            for (int i = 0; i < count; i++)
            {
                int meters = -1;
                if (player != null)
                {
                    Vector3 delta = poiMarkers[i].world - player.transform.position;
                    delta.y = 0f;
                    meters = Mathf.RoundToInt(delta.magnitude / 5f) * 5;
                }
                if (poiDistances[i] == meters) continue;
                poiDistances[i] = meters;
                poiDistanceLabels[i].text = meters >= 0 ? meters + " m" : "";
            }
        }

        void FocusPoi(int index)
        {
            if (index < 0 || index >= poiMarkers.Count || Game.terrain == null) return;
            Focus(poiMarkers[index]);
        }

        void Focus(Marker marker)
        {
            targetCenter = Game.terrain.WorldToMap01(marker.world);
            targetZoom = Mathf.Max(targetZoom, 2.6f);
            targetCenter = ClampCenter(targetCenter, targetZoom);
            if (focusMarker != null) focusMarker.rect.localScale = Vector3.one;
            focusMarker = marker;
            focusUntil = Time.unscaledTime + 2.2f;
            Sfx.Play(SfxId.UiMove, 0.45f);
        }

        void FollowPlayer()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || Game.terrain == null || !Game.terrain.isGenerated || targetZoom <= 1f) return;
            Vector2 at = Game.terrain.WorldToMap01(player.transform.position);
            float half = 0.45f / targetZoom;
            if (Mathf.Abs(at.x - targetCenter.x) < half && Mathf.Abs(at.y - targetCenter.y) < half) return;
            targetCenter = ClampCenter(at, targetZoom);
            center = targetCenter;
        }

        void CenterOnPlayer()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || Game.terrain == null) return;
            targetZoom = Mathf.Max(targetZoom, 2.4f);
            targetCenter = ClampCenter(Game.terrain.WorldToMap01(player.transform.position), targetZoom);
            Sfx.Play(SfxId.UiMove, 0.45f);
        }

        void ZoomBy(float factor, Vector2 local)
        {
            Vector2 focus = targetCenter + local / (viewSize * targetZoom);
            targetZoom = Mathf.Clamp(targetZoom * factor, minZoom, Game.terrain != null && Game.terrain.hasOcean ? maxZoom * 2f : maxZoom);
            targetCenter = ClampCenter(focus - local / (viewSize * targetZoom), targetZoom);
        }

        static Vector2 ClampCenter(Vector2 value, float scale)
        {
            float half = 0.5f / Mathf.Max(minZoom, scale);
            return new Vector2(Mathf.Clamp(value.x, half, 1f - half), Mathf.Clamp(value.y, half, 1f - half));
        }

        public void OnScroll(PointerEventData eventData)
        {
            if (OverPanel(eventData.position) || !TryViewportLocal(eventData.position, out Vector2 local)) return;
            float amount = eventData.scrollDelta.y;
            if (Mathf.Approximately(amount, 0f)) return;
            ZoomBy(amount > 0f ? 1.3f : 1f / 1.3f, local);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            panning = eventData.button == PointerEventData.InputButton.Left && !OverPanel(eventData.pressPosition) && TryViewportLocal(eventData.pressPosition, out Vector2 pressLocal);
            dragged = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            TrackPointer(eventData.position);
            if (!panning || HoldsDrag(eventData)) return;
            if (!InventoryUi.ScreenToLocal(viewport, eventData.position, eventCamera, out Vector2 now)) return;
            if (!InventoryUi.ScreenToLocal(viewport, eventData.position - eventData.delta, eventCamera, out Vector2 before)) return;
            Vector2 delta = (now - before) / (viewSize * zoom);
            targetCenter = ClampCenter(targetCenter - delta, targetZoom);
            center = ClampCenter(center - delta, zoom);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            panning = false;
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            TrackPointer(eventData.position);
            UpdateCursor(eventData.position);
        }

        bool TryViewportLocal(Vector2 screenPosition, out Vector2 local)
        {
            if (!InventoryUi.ScreenToLocal(viewport, screenPosition, eventCamera, out local)) return false;
            local -= viewport.rect.center;
            float half = viewSize * 0.5f;
            return Mathf.Abs(local.x) <= half && Mathf.Abs(local.y) <= half;
        }

        void UpdateCursor(Vector2 screenPosition)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || !TryViewportLocal(screenPosition, out Vector2 local))
            {
                if (cursorColumn != -1)
                {
                    cursorColumn = -1;
                    UiKit.SetActive(cursorBack, false);
                }
                return;
            }
            Vector2 map01 = center + local / (viewSize * zoom);
            int column = Mathf.Clamp(Mathf.FloorToInt(map01.x * gridDivisions), 0, gridDivisions - 1);
            int row = Mathf.Clamp(Mathf.FloorToInt((1f - map01.y) * gridDivisions), 0, gridDivisions - 1);
            int distance = -1;
            PlayerAgent player = Game.localPlayer;
            if (player != null)
            {
                Vector3 world = terrain.Map01ToWorld(map01);
                Vector3 delta = world - player.transform.position;
                delta.y = 0f;
                distance = Mathf.RoundToInt(delta.magnitude / 5f) * 5;
            }
            if (column == cursorColumn && row == cursorRow && distance == cursorDistance) return;
            cursorColumn = column;
            cursorRow = row;
            cursorDistance = distance;
            string cell = (char)('A' + column) + (row + 1).ToString();
            UiKit.SetActive(cursorBack, true);
            cursorLabel.text = distance >= 0 ? "<b>" + cell + "</b>   " + distance + " m daqui" : "<b>" + cell + "</b>";
        }

        void Update()
        {
            if (!isOpen) return;
            InventoryUi.FitWindow(window, host, new Vector2(windowWidth, windowHeight), 18f + ScreenTabs.height);
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated)
            {
                if (mapImage.enabled) EnsureWorld();
                return;
            }
            if (terrain.map != builtMap || terrain.seed != builtSeed) EnsureWorld();
            float blend = 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime);
            zoom = Mathf.Lerp(zoom, targetZoom, blend);
            if (Mathf.Abs(zoom - targetZoom) < 0.001f) zoom = targetZoom;
            center = ClampCenter(Vector2.Lerp(center, targetCenter, panning ? 1f : blend), zoom);
            float half = 0.5f / zoom;
            chartImage.uvRect = new Rect(center.x - half, center.y - half, half * 2f, half * 2f);
            mapImage.uvRect = terrain.LandCrop(chartImage.uvRect);
            UpdateGrid();
            UpdateMarkers(terrain);
            UpdateTargeting(terrain);
            if (Time.unscaledTime >= nextSlowUpdate)
            {
                nextSlowUpdate = Time.unscaledTime + 0.5f;
                UpdateHeader();
                UpdatePoiList();
                UpdateMarkRows();
                RefreshBed();
                refreshNames = true;
            }
        }

        void UpdateGrid()
        {
            float half = viewSize * 0.5f;
            float scale = viewSize * zoom;
            for (int i = 0; i < verticalLines.Count; i++)
            {
                float u = (i + 1f) / gridDivisions;
                float x = (u - center.x) * scale;
                bool show = Mathf.Abs(x) < half;
                if (verticalLines[i].enabled != show) verticalLines[i].enabled = show;
                if (show) verticalLines[i].rectTransform.anchoredPosition = new Vector2(x, 0f);
                float y = (u - center.y) * scale;
                bool showRow = Mathf.Abs(y) < half;
                if (horizontalLines[i].enabled != showRow) horizontalLines[i].enabled = showRow;
                if (showRow) horizontalLines[i].rectTransform.anchoredPosition = new Vector2(0f, y);
            }
            for (int i = 0; i < gridDivisions; i++)
            {
                float u = (i + 0.5f) / gridDivisions;
                float x = (u - center.x) * scale;
                bool showColumn = Mathf.Abs(x) < half - 14f;
                if (columnLabels[i].enabled != showColumn) columnLabels[i].enabled = showColumn;
                if (showColumn) columnLabels[i].rectTransform.anchoredPosition = new Vector2(x, half - 14f);
                float v = 1f - (i + 0.5f) / gridDivisions;
                float y = (v - center.y) * scale;
                bool showRow = Mathf.Abs(y) < half - 14f;
                if (rowLabels[i].enabled != showRow) rowLabels[i].enabled = showRow;
                if (showRow) rowLabels[i].rectTransform.anchoredPosition = new Vector2(-half + 16f, y);
            }
        }

        void UpdateMarkers(TerrainGenerator terrain)
        {
            float time = Time.unscaledTime;
            for (int i = 0; i < poiMarkers.Count; i++)
            {
                Marker marker = poiMarkers[i];
                Place(marker, terrain);
                if (!marker.visible) continue;
                bool showLabel = marker.hasLabel && zoom >= marker.labelZoom;
                if (marker.labelBack.gameObject.activeSelf != showLabel) marker.labelBack.gameObject.SetActive(showLabel);
            }
            PlayerAgent local = Game.localPlayer;
            if (local != null)
            {
                playerMarker.world = local.transform.position;
                Place(playerMarker, terrain);
                playerMarker.icon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -local.transform.eulerAngles.y);
                Pulse(playerMarker, time, 1.8f);
            }
            else
            {
                Hide(playerMarker);
            }
            UpdateHomes(terrain, local);
            UpdateBed(terrain);
            UpdateAllies(terrain, local);
            UpdateAltars(terrain);
            UpdateBosses(terrain, time);
            UpdateSupplies(terrain, time);
            UpdateAurora(terrain, time);
            UpdateMarks(terrain, time);
            ArrangeLabels();
            refreshNames = false;
            if (focusMarker == null) return;
            float left = focusUntil - time;
            if (left <= 0f)
            {
                focusMarker.rect.localScale = Vector3.one;
                focusMarker = null;
                return;
            }
            focusMarker.rect.localScale = Vector3.one * (1f + 0.45f * Mathf.Abs(Mathf.Sin(time * 7f)) * Mathf.Clamp01(left));
        }

        void ArrangeLabels()
        {
            taken.Clear();
            taken.Add(new Rect(viewSize * 0.5f - buttonsWidth, -viewSize * 0.5f, buttonsWidth, buttonsHeight));
            foreach (Marker marker in bossMarkers) Occupy(marker);
            foreach (Marker marker in auroraMarkers) Occupy(marker);
            foreach (Marker marker in supplyMarkers) Occupy(marker);
            foreach (Marker marker in altarMarkers) Occupy(marker);
            foreach (Marker marker in flagMarkers) Occupy(marker);
            foreach (Marker marker in allyBedMarkers) Occupy(marker);
            foreach (Marker marker in bagMarkers) Occupy(marker);
            foreach (Marker marker in poiMarkers) Occupy(marker);
            Occupy(bedMarker);
            OccupyMarks();
            foreach (Marker marker in bossMarkers) SeatLabel(marker);
            foreach (Marker marker in supplyMarkers) SeatLabel(marker);
            foreach (Marker marker in auroraMarkers) SeatLabel(marker);
            SeatMarkLabels();
            foreach (Marker marker in poiMarkers) SeatLabel(marker);
            foreach (Marker marker in altarMarkers) SeatLabel(marker);
            SeatLabel(bedMarker);
            foreach (Marker marker in bagMarkers) SeatLabel(marker);
            foreach (Marker marker in flagMarkers) SeatLabel(marker);
            foreach (Marker marker in allyBedMarkers) SeatLabel(marker);
        }

        void Occupy(Marker marker)
        {
            if (!marker.visible) return;
            Vector2 size = marker.rect.sizeDelta - Vector2.one * 4f;
            taken.Add(new Rect(marker.rect.anchoredPosition - size * 0.5f, size));
        }

        void SeatLabel(Marker marker)
        {
            if (!marker.visible || !marker.hasLabel || !marker.labelBack.gameObject.activeSelf) return;
            int side = IsFree(LabelBox(marker, marker.side)) ? marker.side : -1;
            for (int i = 0; i < labelSides.Length && side < 0; i++) if (IsFree(LabelBox(marker, i))) side = i;
            if (side < 0) side = 0;
            taken.Add(LabelBox(marker, side));
            if (side == marker.side) return;
            marker.side = side;
            Vector2 way = labelSides[side];
            RectTransform rect = marker.labelBack.rectTransform;
            rect.anchorMin = new Vector2(0.5f + way.x * 0.5f, 0.5f + way.y * 0.5f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = Vector2.one - rect.anchorMin;
            rect.anchoredPosition = way * 2f;
        }

        static Rect LabelBox(Marker marker, int side)
        {
            Vector2 size = marker.labelBack.rectTransform.rect.size;
            Vector2 middle = marker.rect.anchoredPosition + Vector2.Scale(labelSides[side], marker.rect.sizeDelta * 0.5f + size * 0.5f + Vector2.one * 2f);
            return new Rect(middle - size * 0.5f, size);
        }

        bool IsFree(Rect box)
        {
            float half = viewSize * 0.5f;
            if (box.xMin < -half || box.xMax > half || box.yMin < -half || box.yMax > half) return false;
            for (int i = 0; i < taken.Count; i++) if (taken[i].Overlaps(box)) return false;
            return true;
        }

        void UpdateBosses(TerrainGenerator terrain, float time)
        {
            IReadOnlyList<BossBase> bosses = BossBase.all;
            int used = 0;
            for (int i = 0; i < bosses.Count; i++)
            {
                BossBase boss = bosses[i];
                if (boss == null || !boss.IsSpawned || !boss.isAlive || boss.unmarked) continue;
                if (used >= bossMarkers.Count)
                {
                    Marker created = CreateMarker(dynamicLayer, MapIcons.circleSprite, 34f, new Color(0.9f, 0.12f, 0.16f, 1f), "!", "Chefe");
                    created.clamp = true;
                    created.halo = CreateHalo(created, new Color(1f, 0.2f, 0.2f, 1f));
                    bossMarkers.Add(created);
                }
                Marker marker = bossMarkers[used++];
                SetMarkerLabel(marker, boss.displayName);
                marker.world = boss.transform.position;
                Place(marker, terrain);
                Pulse(marker, time, 3f);
            }
            if (BossDirector.TryShowDom(Game.localPlayer, out Enemy dom))
            {
                if (used >= bossMarkers.Count)
                {
                    Marker made = CreateMarker(dynamicLayer, MapIcons.circleSprite, 34f, new Color(0.9f, 0.12f, 0.16f, 1f), "!", "Chefe");
                    made.clamp = true;
                    made.halo = CreateHalo(made, new Color(1f, 0.2f, 0.2f, 1f));
                    bossMarkers.Add(made);
                }
                Marker marker = bossMarkers[used++];
                SetMarkerLabel(marker, dom.displayName);
                marker.world = dom.transform.position;
                Place(marker, terrain);
                Pulse(marker, time, 3f);
            }
            for (int i = used; i < bossMarkers.Count; i++) Hide(bossMarkers[i]);
        }

        void UpdateAltars(TerrainGenerator terrain)
        {
            IReadOnlyList<ChallengeAltar> altars = ChallengeAltar.all;
            for (int i = 0; i < altars.Count; i++)
            {
                if (i >= altarMarkers.Count) altarMarkers.Add(CreateMarker(dynamicLayer, MapIcons.diamondSprite, 26f, MapIntel.altarColor, "3", "Altar"));
                Marker marker = altarMarkers[i];
                marker.icon.color = altars[i].phase == AltarState.Cooling ? MapIntel.altarDimColor : MapIntel.altarColor;
                if (refreshNames || !marker.visible) SetMarkerLabel(marker, zoom >= 1.4f ? MapIntel.AltarName(altars[i]) : string.Empty);
                marker.world = altars[i].transform.position;
                Place(marker, terrain);
            }
            for (int i = altars.Count; i < altarMarkers.Count; i++) Hide(altarMarkers[i]);
        }

        void UpdateAllies(TerrainGenerator terrain, PlayerAgent local)
        {
            int used = 0;
            GroupManager groups = Game.groups;
            if (local != null && groups != null)
            {
                for (int i = 0; i < Game.players.Count; i++)
                {
                    PlayerAgent other = Game.players[i];
                    if (other == null || other == local || !other.IsSpawned || !groups.AreAllies(local, other)) continue;
                    if (used >= allyMarkers.Count) allyMarkers.Add(CreateMarker(dynamicLayer, MapIcons.circleSprite, 22f, UiTheme.good, "?", ""));
                    Marker marker = allyMarkers[used];
                    used++;
                    if (refreshNames || !marker.visible)
                    {
                        string name = other.displayName;
                        SetMarkerLabel(marker, name);
                        marker.icon.color = other.isAlive ? groups.ColorOf(other) : UiTheme.textDim;
                        marker.glyph.text = !other.isAlive ? "†" : string.IsNullOrEmpty(name) ? "?" : name.Substring(0, 1).ToUpperInvariant();
                    }
                    marker.world = other.transform.position;
                    marker.clamp = true;
                    Place(marker, terrain);
                }
            }
            for (int i = used; i < allyMarkers.Count; i++) Hide(allyMarkers[i]);
        }

        void UpdateHomes(TerrainGenerator terrain, PlayerAgent local)
        {
            int flagCount = 0;
            int bedCount = 0;
            int bagCount = 0;
            BuildingSystem building = Game.building;
            if (local != null && building != null)
            {
                for (int i = 0; i < building.claimFlags.Count; i++)
                {
                    ClaimFlag flag = building.claimFlags[i];
                    if (flag == null || !flag.isActiveClaim || !BuildingSystem.IsAlly(flag.structure, local)) continue;
                    string owner = NetText.SameName(flag.ownerName, local.displayName) ? "Seu território" : flag.ownerName;
                    PlaceHome(flagMarkers, flagCount++, MapIcons.diamondSprite, HudMinimap.flagColor, "▲", owner, flag.transform.position, terrain, 2f);
                    ShowReach(flagMarkers[flagCount - 1], flag.radius, terrain);
                }
                for (int i = 0; i < building.allBeds.Count; i++)
                {
                    Bed bed = building.allBeds[i];
                    if (bed == null || !bed.isUsable || NetText.SameName(bed.assignedName, local.displayName)) continue;
                    var piece = bed.GetComponent<StructurePiece>();
                    if (piece == null || !BuildingSystem.IsAlly(piece, local)) continue;
                    PlaceHome(allyBedMarkers, bedCount++, MapIcons.diamondSprite, HudMinimap.allyBedColor, "⌂", string.IsNullOrEmpty(bed.assignedName) ? "Cama livre" : "Cama: " + bed.assignedName, bed.transform.position, terrain, 2f);
                }
            }
            for (int i = 0; i < DeathBag.all.Count; i++)
            {
                DeathBag bag = DeathBag.all[i];
                if (bag != null && bag.BelongsTo(local)) PlaceHome(bagMarkers, bagCount++, MapIcons.circleSprite, HudMinimap.bagColor, "×", "Sua mochila", bag.transform.position, terrain, 1f);
            }
            for (int i = flagCount; i < flagMarkers.Count; i++) Hide(flagMarkers[i]);
            for (int i = bedCount; i < allyBedMarkers.Count; i++) Hide(allyBedMarkers[i]);
            for (int i = bagCount; i < bagMarkers.Count; i++) Hide(bagMarkers[i]);
        }

        void PlaceHome(
            List<Marker> markers,
            int index,
            Sprite sprite,
            Color color,
            string glyph,
            string label,
            Vector3 position,
            TerrainGenerator terrain,
            float labelZoom
        )
        {
            if (index >= markers.Count) markers.Add(CreateMarker(dynamicLayer, sprite, 20f, color, glyph, label));
            Marker marker = markers[index];
            if (refreshNames || !marker.visible) SetMarkerLabel(marker, zoom >= labelZoom ? label : string.Empty);
            marker.world = position;
            Place(marker, terrain);
        }

        void ShowReach(Marker marker, float radius, TerrainGenerator terrain)
        {
            if (marker.halo == null)
            {
                marker.halo = CreateHalo(marker, new Color(HudMinimap.flagColor.r, HudMinimap.flagColor.g, HudMinimap.flagColor.b, 0.8f));
                marker.halo.sprite = MapIcons.reachSprite;
            }
            float size = radius * 2f / Mathf.Max(1f, terrain.chartSize) * viewSize * zoom;
            marker.halo.rectTransform.sizeDelta = new Vector2(size, size);
        }

        void RefreshBed()
        {
            PlayerAgent local = Game.localPlayer;
            BuildingSystem building = Game.building;
            Vector3? bed = local != null && building != null ? building.FindBed(local.displayName) : null;
            hasBed = bed.HasValue;
            if (hasBed) bedPosition = bed.Value;
        }

        void UpdateBed(TerrainGenerator terrain)
        {
            if (!hasBed)
            {
                Hide(bedMarker);
                return;
            }
            bedMarker.world = bedPosition;
            Place(bedMarker, terrain);
        }

        void Place(Marker marker, TerrainGenerator terrain)
        {
            Vector2 map01 = terrain.WorldToMap01(marker.world);
            Vector2 local = (map01 - center) * (viewSize * zoom);
            float half = viewSize * 0.5f - 10f;
            bool inside = Mathf.Abs(local.x) <= half && Mathf.Abs(local.y) <= half;
            if (!inside && !marker.clamp)
            {
                Hide(marker);
                return;
            }
            if (!inside)
            {
                float scale = Mathf.Min(half / Mathf.Max(0.001f, Mathf.Abs(local.x)), half / Mathf.Max(0.001f, Mathf.Abs(local.y)));
                local *= scale;
            }
            marker.visible = true;
            if (!marker.rect.gameObject.activeSelf) marker.rect.gameObject.SetActive(true);
            marker.rect.anchoredPosition = local;
        }

        static void Pulse(Marker marker, float time, float speed)
        {
            if (marker.halo == null || !marker.visible) return;
            float t = time * speed % 1f;
            marker.halo.rectTransform.localScale = Vector3.one * (0.7f + t * 0.9f);
            Color color = marker.halo.color;
            color.a = (1f - t) * 0.8f;
            marker.halo.color = color;
        }

        static void Hide(Marker marker)
        {
            marker.visible = false;
            if (marker.rect.gameObject.activeSelf) marker.rect.gameObject.SetActive(false);
        }

        void UpdateHeader()
        {
            WorldState world = Game.world;
            if (world == null || !world.IsSpawned)
            {
                clockLabel.text = "";
                return;
            }
            int days = world.daysUntilBoss;
            BossBase loose = Game.bosses != null ? Game.bosses.activeBoss : null;
            string boss = loose != null ? UiKit.Colored(loose.displayName + " à solta", UiTheme.bad) : days <= 0 ? UiKit.Colored("Chefe hoje", UiTheme.bad) : days == 1 ? "Chefe amanhã" : "Chefe em " + days + " dias";
            clockLabel.text = "Dia " + world.day.Value + "   ·   " + world.clockText + "   ·   " + boss;
        }
    }
}
