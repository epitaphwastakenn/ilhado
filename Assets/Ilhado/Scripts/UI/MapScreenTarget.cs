using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class MapScreen : IPointerClickHandler
    {
        const float chosenDelay = 0.95f;
        const float clickSlack = 12f;

        VehicleLauncher aiming;
        Marker aimMarker;
        Marker truckMarker;
        MapAimLines aimLines;
        RectTransform aimCross;
        Image aimRing;
        Image[] aimTicks;
        Image[] aimShades;
        Image aimTagBack;
        TextMeshProUGUI aimTag;
        Image aimBanner;
        Image aimEdge;
        TextMeshProUGUI aimLabel;
        Vector2 pointerAt;
        Vector3 hovered;
        Vector3 hoveredFrom;
        string hoverRefusal;
        int hoverMeters = -1;
        bool pointerKnown;
        bool dragged;
        float closeAt;
        float bannerUntil;

        public bool isTargeting => aiming != null;
        public bool isPointingWell => aimCross != null && aimCross.gameObject.activeSelf && hoverRefusal == null;

        public void BeginTargeting(VehicleLauncher launcher)
        {
            if (launcher == null || root == null) return;
            aiming = launcher;
            ClosePanel(true);
            root.OpenMap();
            if (!isOpen) aiming = null;
        }

        static VehicleLauncher MannedLauncher()
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || !local.isAlive || local.seat == null || !local.seat.isSeated) return null;
            var launcher = local.seat.vehicle as VehicleLauncher;
            return launcher != null && launcher.isRunnable && launcher.armament != null && launcher.armament.Mans(local.seat.index) ? launcher : null;
        }

        void StartTargeting()
        {
            if (aiming == null) aiming = MannedLauncher();
            if (aiming == null) return;
            if (aimBanner == null) BuildTargeting();
            closeAt = 0f;
            bannerUntil = 0f;
            pointerKnown = false;
            hoverMeters = -1;
            aimLines.gameObject.SetActive(true);
            aimBanner.gameObject.SetActive(true);
            Invite();
        }

        void Say(string text, Color color)
        {
            aimLabel.text = text;
            aimLabel.color = color;
            aimEdge.color = color == UiTheme.text ? UiTheme.accent : color;
        }

        void Invite()
        {
            if (aiming.aimed.Value) Say("Alvo travado a " + Mathf.RoundToInt(aiming.FlatDistance(aiming.target.Value)) + " m. Clique em outro lugar para trocar", UiTheme.text);
            else Say("Clique onde o míssil deve cair", UiTheme.text);
        }

        void BuildTargeting()
        {
            var middle = new Vector2(0.5f, 0.5f);
            RectTransform lines = UiKit.CreateRect("LinhasAlvo", viewport);
            UiKit.Stretch(lines);
            lines.SetSiblingIndex(dynamicLayer.GetSiblingIndex());
            aimLines = lines.gameObject.AddComponent<MapAimLines>();
            truckMarker = CreateMarker(dynamicLayer, MapIcons.diamondSprite, 18f, UiTheme.accent, "", "");
            truckMarker.halo = CreateHalo(truckMarker, new Color(UiTheme.bad.r, UiTheme.bad.g, UiTheme.bad.b, 0.35f));
            truckMarker.halo.sprite = MapIcons.reachSprite;
            aimMarker = CreateMarker(dynamicLayer, MapIcons.circleSprite, 12f, UiTheme.bad, "", "Alvo");
            aimMarker.halo = CreateHalo(aimMarker, UiTheme.bad);
            aimMarker.halo.sprite = MapIcons.reachSprite;
            aimCross = UiKit.CreateRect("MiraAlvo", dynamicLayer);
            UiKit.Place(aimCross, middle, middle, Vector2.zero, new Vector2(40f, 40f));
            aimRing = UiKit.Panel(aimCross, "Explosao", UiTheme.good, false);
            aimRing.sprite = MapIcons.reachSprite;
            UiKit.Place(aimRing.rectTransform, middle, middle, Vector2.zero, new Vector2(40f, 40f));
            aimTicks = new Image[4];
            aimShades = new Image[4];
            for (int i = 0; i < 4; i++)
            {
                aimShades[i] = UiKit.Panel(aimCross, "Sombra", new Color(0f, 0f, 0f, 0.75f), false);
                UiKit.Place(aimShades[i].rectTransform, middle, middle, Vector2.zero, i < 2 ? new Vector2(7f, 21f) : new Vector2(21f, 7f));
                aimTicks[i] = UiKit.Panel(aimCross, "Traco", UiTheme.good, false);
                UiKit.Place(aimTicks[i].rectTransform, middle, middle, Vector2.zero, i < 2 ? new Vector2(3f, 17f) : new Vector2(17f, 3f));
            }
            aimTagBack = UiKit.Panel(aimCross, "Dados", new Color(0.03f, 0.04f, 0.05f, 0.9f), false);
            UiKit.Place(aimTagBack.rectTransform, middle, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(150f, 30f));
            aimTag = UiCoreStyle.Line(UiKit.Label(aimTagBack.rectTransform, "Texto", string.Empty, UiTheme.smallSize, UiTheme.good, TextAlignmentOptions.Center));
            aimTag.fontStyle = FontStyles.Bold;
            UiKit.Stretch(aimTag.rectTransform);
            aimBanner = UiKit.Panel(viewport, "FaixaAlvo", UiTheme.panel, false);
            UiKit.Place(aimBanner.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -34f), new Vector2(720f, 46f));
            aimEdge = UiKit.Panel(aimBanner.rectTransform, "Risco", UiTheme.accent, false);
            UiKit.Place(aimEdge.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(5f, 46f));
            aimLabel = UiCoreStyle.Line(UiKit.Label(aimBanner.rectTransform, "Texto", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            aimLabel.fontStyle = FontStyles.Bold;
            aimLabel.enableAutoSizing = true;
            aimLabel.fontSizeMin = 14f;
            aimLabel.fontSizeMax = UiTheme.bodySize;
            UiKit.Stretch(aimLabel.rectTransform, 16f, 16f, 0f, 0f);
        }

        void EndTargeting()
        {
            aiming = null;
            closeAt = 0f;
            if (aimBanner == null) return;
            aimBanner.gameObject.SetActive(false);
            aimLines.gameObject.SetActive(false);
            aimCross.gameObject.SetActive(false);
            Hide(aimMarker);
            Hide(truckMarker);
        }

        static float MapPixels(float meters, float zoomed, TerrainGenerator terrain) => meters / Mathf.Max(1f, terrain.mapWorldSize) * viewSize * zoomed;

        static void Reach(Marker marker, float radius, float least, float zoomed, TerrainGenerator terrain)
        {
            float size = Mathf.Max(least, MapPixels(radius * 2f, zoomed, terrain));
            marker.halo.rectTransform.sizeDelta = new Vector2(size, size);
        }

        Vector2 MapSpot(Vector3 world, TerrainGenerator terrain) => (terrain.WorldToMap01(world) - center) * (viewSize * zoom);

        void UpdateTargeting(TerrainGenerator terrain)
        {
            if (aiming == null) return;
            if (!aiming.IsSpawned || aiming.armament == null || aiming.armament.current == null)
            {
                Close();
                return;
            }
            truckMarker.world = aiming.transform.position;
            Place(truckMarker, terrain);
            Reach(truckMarker, aiming.nearLimit, 20f, zoom, terrain);
            aimLines.Set(MapSpot(aiming.transform.position, terrain), MapPixels(aiming.farLimit, zoom, terrain), MapPixels(aiming.nearLimit, zoom, terrain), viewSize * 0.5f);
            if (aiming.aimed.Value)
            {
                aimMarker.world = aiming.target.Value;
                Place(aimMarker, terrain);
                Reach(aimMarker, aiming.blastCircle, 34f, zoom, terrain);
                aimLines.Lock(MapSpot(aiming.target.Value, terrain));
            }
            else Hide(aimMarker);
            UpdateCross(terrain);
            if (bannerUntil > 0f && closeAt <= 0f && Time.unscaledTime >= bannerUntil)
            {
                bannerUntil = 0f;
                Invite();
            }
            if (closeAt > 0f && Time.unscaledTime >= closeAt) Close();
        }

        void UpdateCross(TerrainGenerator terrain)
        {
            Vector2 local = Vector2.zero;
            bool show = pointerKnown && closeAt <= 0f && !(panning && dragged) && TryViewportLocal(pointerAt, out local);
            if (aimCross.gameObject.activeSelf != show) aimCross.gameObject.SetActive(show);
            if (!show) return;
            Vector3 world = terrain.Map01ToWorld(center + local / (viewSize * zoom));
            Vector3 from = aiming.transform.position;
            if (hoverMeters < 0 || (world - hovered).sqrMagnitude > 0.25f || (from - hoveredFrom).sqrMagnitude > 0.25f) Hover(world, from);
            Color tint = hoverRefusal == null ? Color.white : UiTheme.bad;
            aimCross.anchoredPosition = local;
            float size = Mathf.Max(32f, MapPixels(aiming.blastCircle * 2f, zoom, terrain));
            aimRing.rectTransform.sizeDelta = new Vector2(size, size);
            aimRing.color = tint;
            for (int i = 0; i < 4; i++)
            {
                float side = i % 2 == 0 ? 1f : -1f;
                float away = size * 0.5f + 8f;
                Vector2 at = i < 2 ? new Vector2(0f, side * away) : new Vector2(side * away, 0f);
                aimTicks[i].rectTransform.anchoredPosition = at;
                aimShades[i].rectTransform.anchoredPosition = at;
                aimTicks[i].color = tint;
            }
            float gap = size * 0.5f + 26f;
            float width = aimTagBack.rectTransform.sizeDelta.x;
            bool left = local.x + gap + width > viewSize * 0.5f - 6f;
            aimTagBack.rectTransform.anchoredPosition = new Vector2(left ? -gap - width : gap, 0f);
            tint.a = 0.8f;
            aimLines.Point(local, tint);
        }

        void Hover(Vector3 world, Vector3 from)
        {
            hovered = world;
            hoveredFrom = from;
            string refusal = aiming.Refusal(world, true);
            int meters = Mathf.RoundToInt(aiming.FlatDistance(world));
            if (meters == hoverMeters && refusal == hoverRefusal) return;
            hoverMeters = meters;
            hoverRefusal = refusal;
            aimTag.text = refusal != null ? meters + " m   " + refusal : meters + " m   " + Mathf.RoundToInt(VehicleMissile.FlightSeconds(meters)) + " s de voo";
            aimTag.color = refusal != null ? UiTheme.bad : UiTheme.good;
            aimTagBack.rectTransform.sizeDelta = new Vector2(UiCoreStyle.Measure(aimTag, aimTag.text).x + 24f, 30f);
        }

        void TrackPointer(Vector2 position)
        {
            pointerAt = position;
            pointerKnown = true;
            TrackMarks(position);
        }

        bool HoldsDrag(PointerEventData eventData)
        {
            if (aiming == null || dragged) return false;
            if (InventoryUi.ScreenToLocal(viewport, eventData.position, eventCamera, out Vector2 now) && InventoryUi.ScreenToLocal(viewport, eventData.pressPosition, eventCamera, out Vector2 pressed) && (now - pressed).sqrMagnitude <= clickSlack * clickSlack) return true;
            dragged = true;
            return false;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (MarkClick(eventData)) return;
            TerrainGenerator terrain = Game.terrain;
            if (aiming == null || closeAt > 0f || eventData.dragging && dragged || eventData.button != PointerEventData.InputButton.Left || terrain == null || !terrain.isGenerated) return;
            if (!TryViewportLocal(eventData.dragging ? eventData.pressPosition : eventData.position, out Vector2 local)) return;
            ChooseTarget(SnapToMark(local, terrain.Map01ToWorld(center + local / (viewSize * zoom))));
        }

        public void ChooseTarget(Vector3 point)
        {
            if (aiming == null) return;
            string refusal = aiming.Refusal(point);
            if (refusal != null)
            {
                Say(aiming.aimed.Value ? refusal + ". Alvo anterior mantido" : refusal, UiTheme.bad);
                bannerUntil = Time.unscaledTime + 3.5f;
                Sfx.Play(SfxId.UiError, 0.8f);
                return;
            }
            aiming.TargetRpc(point);
            float meters = aiming.FlatDistance(point);
            Say("Alvo travado: " + Mathf.RoundToInt(meters) + " m, " + Mathf.RoundToInt(VehicleMissile.FlightSeconds(meters)) + " s de voo", UiTheme.good);
            Sfx.Play(SfxId.UiConfirm, 0.9f);
            closeAt = Time.unscaledTime + chosenDelay;
        }
    }
}
