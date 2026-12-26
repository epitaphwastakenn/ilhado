using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudMarks : MonoBehaviour, IHudElement, IHudLayer
    {
        class Tag
        {
            public RectTransform rect;
            public CanvasGroup group;
            public MarkPin pin;
            public RectTransform pointer;
            public Image pointerIcon;
            public Image halo;
            public TextMeshProUGUI title;
            public TextMeshProUGUI distance;
            public MapMarks.View view;
            public int version = -1;
            public int meters = -1;
            public float alpha;
            public bool shown = true;
            public bool edge;
            public bool strong;
            public bool named = true;
            public Vector2 place;
        }

        public float fadeFrom = 150f;
        public float fadeTo = 400f;
        public float sight = 1000f;
        const float pinSize = 62f;
        const float lift = 1.1f;
        const float nearHide = 6f;
        const float edgeSeconds = 10f;
        const float edgeInset = 110f;
        const float focusRadius = 90f;

        readonly List<Tag> tags = new List<Tag>();
        Hud hud;
        RectTransform space;
        Tag preview;
        bool aiming;
        bool hasSpot;
        Vector3 spot;
        int shownCount;

        public bool isEmpty => shownCount == 0;
        public int visibleCount => shownCount;
        public bool isAiming => aiming;

        public void Build(Hud owner)
        {
            hud = owner;
            space = (RectTransform)transform;
            preview = Create();
        }

        Tag Create()
        {
            var middle = new Vector2(0.5f, 0.5f);
            var tag = new Tag { rect = UiKit.CreateRect("Marca", transform) };
            UiKit.Place(tag.rect, middle, middle, Vector2.zero, Vector2.zero);
            tag.group = tag.rect.gameObject.AddComponent<CanvasGroup>();
            tag.group.blocksRaycasts = false;
            tag.halo = UiKit.Panel(tag.rect, "Halo", MarkStyle.quickColor, false);
            tag.halo.sprite = MapIcons.ringSprite;
            UiKit.Place(tag.halo.rectTransform, middle, middle, Vector2.zero, new Vector2(54f, 54f));
            tag.halo.enabled = false;
            tag.pointer = UiKit.CreateRect("Direcao", tag.rect);
            UiKit.Place(tag.pointer, middle, middle, Vector2.zero, Vector2.zero);
            tag.pointerIcon = UiKit.Panel(tag.pointer, "Ponta", Color.white, false);
            tag.pointerIcon.sprite = MapIcons.arrowSprite;
            UiKit.Place(tag.pointerIcon.rectTransform, middle, middle, new Vector2(0f, 32f), new Vector2(20f, 20f));
            tag.pointer.gameObject.SetActive(false);
            tag.pin = MarkPin.Create(tag.rect, pinSize);
            tag.title = UiCoreStyle.Line(UiCoreStyle.OutlinedText(tag.rect, "Nome", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Bottom));
            tag.title.fontStyle = FontStyles.Bold;
            tag.title.richText = false;
            UiKit.Place(tag.title.rectTransform, middle, new Vector2(0.5f, 0f), new Vector2(0f, pinSize - 4f), new Vector2(280f, 24f));
            tag.distance = UiCoreStyle.Line(UiCoreStyle.OutlinedText(tag.rect, "Distancia", string.Empty, UiTheme.tinySize, UiTheme.text, TextAlignmentOptions.Top));
            tag.distance.fontStyle = FontStyles.Bold;
            UiKit.Place(tag.distance.rectTransform, middle, new Vector2(0.5f, 1f), new Vector2(0f, -3f), new Vector2(120f, 18f));
            Hide(tag);
            return tag;
        }

        static void Hide(Tag tag)
        {
            tag.alpha = 0f;
            if (!tag.shown) return;
            tag.shown = false;
            tag.rect.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            PlayerAgent local = Game.localPlayer;
            Camera view = HudProjection.LocalCamera();
            bool active = hud.isVisible && local != null && view != null && Game.worldReady;
            bool playing = active && hud.showGameplay && local.isAlive;
            UpdateAim(local, view, playing);
            MapMarks marks = MapMarks.instance;
            IReadOnlyList<MapMarks.View> list = active && marks != null ? marks.visible : null;
            int count = list != null ? list.Count : 0;
            bool all = GameSettings.worldMarks;
            shownCount = preview.shown ? 1 : 0;
            while (tags.Count < count) tags.Add(Create());
            for (int i = 0; i < tags.Count; i++)
            {
                Tag tag = tags[i];
                if (i >= count || !all && !list[i].isQuick)
                {
                    Hide(tag);
                    continue;
                }
                Present(tag, list[i], marks, local, view, playing, dt);
                if (tag.shown) shownCount++;
            }
        }

        void Present(
            Tag tag,
            MapMarks.View mark,
            MapMarks marks,
            PlayerAgent local,
            Camera view,
            bool playing,
            float dt
        )
        {
            bool followed = mark.id == marks.followedId;
            Vector3 point = mark.position + Vector3.up * (mark.isQuick ? 0.1f : lift);
            Vector3 eye = view.transform.position;
            float distance = Vector3.Distance(local.transform.position, mark.position);
            bool fresh = mark.isQuick && Time.unscaledTime - mark.seenAt < edgeSeconds;
            if (!followed && !mark.isQuick && distance > fadeTo || !fresh && Vector3.Dot(point - eye, view.transform.forward) <= 0f)
            {
                Hide(tag);
                return;
            }
            bool seen = HudProjection.WorldToLocal(view, space, point, out Vector2 place);
            Rect bounds = space.rect;
            bool outside = !seen || Mathf.Abs(place.x) > bounds.width * 0.5f - 20f || Mathf.Abs(place.y) > bounds.height * 0.5f - 20f;
            if (outside && !fresh)
            {
                Hide(tag);
                return;
            }
            float angle = 0f;
            if (outside)
            {
                Vector3 inside = view.transform.InverseTransformPoint(point);
                var way = new Vector2(inside.x, inside.y);
                if (way.sqrMagnitude < 0.0001f) way = Vector2.down;
                way.Normalize();
                place = new Vector2(way.x * (bounds.width * 0.5f - edgeInset), way.y * (bounds.height * 0.5f - edgeInset * 1.4f));
                angle = Mathf.Atan2(-way.x, way.y) * Mathf.Rad2Deg;
            }
            if (tag.view != mark || tag.version != marks.version)
            {
                if (tag.view != mark) tag.alpha = 0f;
                tag.view = mark;
                tag.version = marks.version;
                Color color = MarkStyle.ColorOf(mark);
                tag.pin.Set(mark.data.icon, color);
                tag.pointerIcon.color = color;
                InventoryUi.SetText(tag.title, mark.title);
                tag.halo.enabled = mark.isQuick;
            }
            Edge(tag, outside);
            if (outside) tag.pointer.localRotation = Quaternion.Euler(0f, 0f, angle);
            bool centred = !outside && place.sqrMagnitude < focusRadius * focusRadius;
            float wanted = followed || mark.isQuick ? 1f : centred ? 0.95f : 0.8f * (1f - Mathf.InverseLerp(fadeFrom, fadeTo, distance));
            if (!mark.isQuick) wanted *= Mathf.InverseLerp(nearHide - 2f, nearHide + 1f, distance);
            if (playing && GameInput.aimHeld && !mark.isQuick) wanted *= 0.35f;
            if (!playing) wanted *= 0.5f;
            tag.strong = followed || mark.isQuick;
            Name(tag, followed || mark.isQuick || centred || distance < 60f);
            Show(tag, place, distance, wanted, dt);
            if (mark.isQuick) Pulse(tag, Time.unscaledTime - mark.seenAt, outside);
        }

        static void Edge(Tag tag, bool outside)
        {
            if (tag.edge == outside) return;
            tag.edge = outside;
            tag.pin.SetBadge(outside);
            tag.pointer.gameObject.SetActive(outside);
            tag.title.rectTransform.anchoredPosition = new Vector2(0f, outside ? 42f : pinSize - 4f);
            tag.distance.rectTransform.anchoredPosition = new Vector2(0f, outside ? -42f : -3f);
        }

        static void Name(Tag tag, bool named)
        {
            if (tag.named == named) return;
            tag.named = named;
            tag.title.enabled = named;
        }

        static void Show(Tag tag, Vector2 place, float distance, float alpha, float dt)
        {
            tag.alpha = Mathf.MoveTowards(tag.alpha, alpha, dt * 5f);
            if (tag.alpha <= 0.01f && alpha <= 0.01f)
            {
                Hide(tag);
                return;
            }
            if (!tag.shown)
            {
                tag.shown = true;
                tag.rect.gameObject.SetActive(true);
            }
            if (!Mathf.Approximately(tag.group.alpha, tag.alpha)) tag.group.alpha = tag.alpha;
            UiKit.Move(tag.rect, ref tag.place, place);
            float scale = tag.edge ? 1f : Mathf.Lerp(1f, tag.strong ? 0.9f : 0.76f, Mathf.InverseLerp(30f, 300f, distance));
            tag.rect.localScale = new Vector3(scale, scale, 1f);
            int meters = Mathf.RoundToInt(distance);
            if (meters == tag.meters) return;
            tag.meters = meters;
            tag.distance.SetText("{0} m", meters);
        }

        static void Pulse(Tag tag, float age, bool outside)
        {
            float t = age * 1.1f % 1f;
            Color color = MarkStyle.quickColor;
            color.a = (1f - t) * (age < edgeSeconds ? 0.9f : 0.4f);
            tag.halo.color = color;
            tag.halo.rectTransform.localScale = Vector3.one * (0.35f + t * 1.1f);
            tag.halo.rectTransform.anchoredPosition = Vector2.zero;
        }

        void UpdateAim(PlayerAgent local, Camera view, bool playing)
        {
            bool held = playing && MapMarks.instance != null && GameInput.markHeld;
            if (held)
            {
                aiming = true;
                hasSpot = TrySpot(local, out spot);
                if (preview.version != 0)
                {
                    preview.version = 0;
                    preview.pin.Set(MarkStyle.alertIcon, MarkStyle.quickColor);
                }
                InventoryUi.SetText(preview.title, "Solte para marcar");
                if (hasSpot && HudProjection.WorldToLocal(view, space, spot, out Vector2 place)) Show(preview, place, Vector3.Distance(local.transform.position, spot), 0.9f, 1f);
                else Hide(preview);
                return;
            }
            if (!aiming) return;
            aiming = false;
            Hide(preview);
            if (!playing) return;
            if (hasSpot) MapMarks.instance?.Point(spot);
            else
            {
                GameEvents.Notify("Longe demais para marcar.", UiTheme.textDim);
                Sfx.Play(SfxId.UiError, 0.5f);
            }
        }

        bool TrySpot(PlayerAgent local, out Vector3 point)
        {
            Ray ray = local.cameraRig.AimRay();
            point = local.cameraRig.AimPoint(sight);
            TerrainGenerator terrain = Game.terrain;
            float level = terrain.WaterLevelAt(point.x, point.z);
            if (ray.origin.y > level && point.y < level && ray.direction.y < -0.0001f) point = ray.origin + ray.direction * ((ray.origin.y - level) / -ray.direction.y);
            return Vector3.Distance(ray.origin, point) < sight - 1f;
        }
    }
}
