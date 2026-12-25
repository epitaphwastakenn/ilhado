using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudGrenade : MonoBehaviour, IHudElement, IHudLayer
    {
        const int capacity = 3;
        const float margin = 3f;
        const float ring = 250f;
        const float badge = 46f;

        static readonly Color nearColor = new Color(1f, 0.78f, 0.3f, 1f);
        static readonly Color hitColor = new Color(1f, 0.27f, 0.2f, 1f);

        sealed class Marker
        {
            public RectTransform root;
            public CanvasGroup group;
            public RectTransform pointer;
            public Image pointerImage;
            public Image rim;
            public Image picture;
            public ExplosiveKind shownKind = ExplosiveKind.Fire;
        }

        readonly Marker[] markers = new Marker[capacity];
        Hud hud;
        Sprite grenadeIcon;
        Sprite stickyIcon;
        int shown;

        public bool isEmpty => shown == 0;
        public int shownCount => shown;

        public void Build(Hud owner)
        {
            hud = owner;
            for (int i = 0; i < capacity; i++) markers[i] = Create();
        }

        Marker Create()
        {
            var marker = new Marker { root = UiKit.CreateRect("Granada", transform) };
            UiKit.Place(marker.root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(badge, badge));
            marker.group = marker.root.gameObject.AddComponent<CanvasGroup>();
            marker.group.blocksRaycasts = false;
            marker.pointer = UiKit.CreateRect("Seta", marker.root);
            UiKit.Place(marker.pointer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(badge, badge));
            marker.pointerImage = UiKit.Panel(marker.pointer, "Ponta", nearColor, false);
            UiKit.Place(marker.pointerImage.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, 1f), new Vector2(16f, 16f));
            marker.pointerImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            marker.rim = Disc(marker.root, "Aro", nearColor, badge);
            Disc(marker.root, "Fundo", new Color(0.2f, 0.21f, 0.23f, 0.95f), badge - 6f);
            marker.picture = UiKit.Panel(marker.root, "Icone", Color.white, false);
            marker.picture.preserveAspect = true;
            UiKit.Place(marker.picture.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(badge - 12f, badge - 12f));
            marker.root.gameObject.SetActive(false);
            return marker;
        }

        static Image Disc(Transform parent, string discName, Color color, float size)
        {
            Image disc = UiKit.Panel(parent, discName, color, false);
            disc.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(disc.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
            return disc;
        }

        void Update()
        {
            int count = 0;
            PlayerAgent player = Game.localPlayer;
            if (Explosive.armed.Count > 0 && hud.isVisible && player != null && player.isAlive)
            {
                Camera view = HudProjection.LocalCamera();
                Vector3 self = player.transform.position;
                for (int i = 0; i < Explosive.armed.Count && count < capacity; i++)
                {
                    Explosive explosive = Explosive.armed[i];
                    if (explosive == null || !explosive.isThreat) continue;
                    Vector3 spot = explosive.transform.position;
                    float away = Vector3.Distance(self, spot);
                    if (away > explosive.explosionRadius + margin) continue;
                    Show(markers[count++], explosive, away, HudProjection.Bearing(self, spot) - HudProjection.Heading(view, player));
                }
            }
            for (int i = count; i < shown; i++) markers[i].root.gameObject.SetActive(false);
            shown = count;
        }

        void Show(Marker marker, Explosive explosive, float away, float angle)
        {
            if (!marker.root.gameObject.activeSelf) marker.root.gameObject.SetActive(true);
            float turn = angle * Mathf.Deg2Rad;
            marker.root.anchoredPosition = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn)) * ring;
            marker.pointer.localRotation = Quaternion.Euler(0f, 0f, -angle);
            float urgency = 1f - Mathf.Clamp01(explosive.fuseLeft / Mathf.Max(0.1f, explosive.fuseTime));
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * Mathf.Lerp(7f, 24f, urgency));
            bool reached = away <= explosive.explosionRadius;
            Color color = reached ? hitColor : nearColor;
            marker.rim.color = color;
            marker.pointerImage.color = color;
            marker.group.alpha = Mathf.Lerp(reached ? 0.7f : 0.45f, reached ? 1f : 0.7f, pulse);
            if (marker.shownKind == explosive.kind) return;
            marker.shownKind = explosive.kind;
            marker.picture.sprite = explosive.kind == ExplosiveKind.Sticky ? Icon(ref stickyIcon, "c4") : Icon(ref grenadeIcon, "granada");
        }

        static Sprite Icon(ref Sprite known, string id)
        {
            if (known == null && Game.items != null) known = Game.items.Get(Game.items.IndexOf(id))?.icon;
            return known;
        }
    }
}
