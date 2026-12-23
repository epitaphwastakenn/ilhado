using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class HudHazard : MonoBehaviour, IHudElement
    {
        static readonly Color doseColor = new Color(0.72f, 0.95f, 0.28f, 1f);
        static readonly Color panelColor = new Color(0.07f, 0.09f, 0.04f, 0.76f);
        static Sprite visorSprite;

        public Vector2 size = new Vector2(330f, 46f);
        public float warnMargin = 24f;

        Hud hud;
        HudSlot slot;
        CanvasGroup group;
        RectTransform panel;
        RectTransform icon;
        Image fill;
        TextMeshProUGUI label;
        TextMeshProUGUI advice;
        Image sickness;
        Image visor;
        Image breath;
        float clock;
        float shown;
        float mask;
        int adviceKind = -1;
        readonly HashSet<DeadzoneSet> known = new HashSet<DeadzoneSet>();
        float lookAgain;
        bool warned;
        bool inside;

        public bool isShown => group != null && group.alpha > 0.5f;
        public float shown01 => fill != null ? fill.fillAmount : 0f;
        public float visor01 => mask;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => visorSprite = null;

        public void Build(Hud owner)
        {
            hud = owner;
            transform.SetAsFirstSibling();
            breath = Layer("Breath", new Color(0.86f, 0.93f, 0.9f, 1f), UiCoreStyle.radialSprite);
            visor = Layer("Visor", Color.white, Visor());
            sickness = Layer("Sickness", new Color(0.42f, 0.62f, 0.08f, 1f), UiCoreStyle.radialSprite);
            Image background = UiKit.Panel(transform, "Radiation", panelColor, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, size);
            slot = hud.stack.Add(HudZone.Hotbar, panel, 5);
            UiKit.Outline(panel, new Color(doseColor.r, doseColor.g, doseColor.b, 0.35f), 1f);
            group = panel.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            icon = UiKit.CreateRect("Icon", panel);
            UiKit.Place(icon, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(25f, 0f), new Vector2(34f, 34f));
            Trefoil();
            label = UiCoreStyle.Line(UiKit.Label(panel, "Label", "Radiação", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left));
            label.fontStyle = FontStyles.Bold;
            UiKit.Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(50f, -5f), new Vector2(110f, 22f));
            advice = UiCoreStyle.Line(UiKit.Label(panel, "Advice", string.Empty, UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Right));
            UiKit.Place(advice.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-12f, -6f), new Vector2(190f, 20f));
            Image bar = UiKit.Bar(panel, "Bar", doseColor, out fill);
            RectTransform rect = bar.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = Vector2.zero;
            rect.offsetMin = new Vector2(50f, 7f);
            rect.offsetMax = new Vector2(-12f, 17f);
        }

        Image Layer(string layerName, Color color, Sprite sprite)
        {
            Image layer = UiKit.Panel(transform, layerName, color, false);
            layer.sprite = sprite;
            UiKit.Stretch(layer.rectTransform);
            layer.enabled = false;
            return layer;
        }

        void Trefoil()
        {
            for (int i = 0; i < 3; i++)
            {
                Image blade = UiKit.Panel(icon, "Blade", doseColor, false);
                blade.sprite = UiCoreStyle.circleSprite;
                blade.type = Image.Type.Filled;
                blade.fillMethod = Image.FillMethod.Radial360;
                blade.fillOrigin = (int)Image.Origin360.Top;
                blade.fillClockwise = true;
                blade.fillAmount = 1f / 6f;
                UiKit.Stretch(blade.rectTransform);
                blade.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 30f + i * 120f);
            }
            Image ring = UiKit.Panel(icon, "Ring", new Color(0.09f, 0.11f, 0.05f, 1f), false);
            ring.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(ring.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(12f, 12f));
            Image dot = UiKit.Panel(icon, "Dot", doseColor, false);
            dot.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(7f, 7f));
        }

        static Sprite Visor()
        {
            if (visorSprite != null) return visorSprite;
            const int width = 512;
            const int height = 288;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) { name = "VisorMascara", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float u = ((x + 0.5f) / width * 2f - 1f) * 1.02f;
                    float v = (y + 0.5f) / height * 2f - 1f;
                    float nose = Mathf.Exp(-u * u * 26f) * 0.34f;
                    float limit = v < 0f ? 0.97f - nose : 0.99f;
                    float distance = Mathf.Pow(Mathf.Pow(Mathf.Abs(u), 3.6f) + Mathf.Pow(Mathf.Abs(v) / limit, 3.6f), 1f / 3.6f);
                    float rubber = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.93f, 0.985f, distance));
                    float shade = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.7f, 0.96f, distance)) * 0.42f;
                    float shine = Mathf.Clamp01(1f - Mathf.Abs(distance - 0.945f) / 0.012f) * Mathf.Clamp01(v * 0.8f + 0.35f) * 0.5f;
                    float gray = Mathf.Lerp(0.02f, 0.1f, shine) + shine * 0.12f;
                    pixels[y * width + x] = new Color(gray, gray * 1.03f, gray * 0.98f, Mathf.Max(shade, Mathf.Max(rubber, shine)));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            visorSprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
            return visorSprite;
        }

        void Update()
        {
            if (hud == null || !hud.isVisible)
            {
                Fade(visor, 0f);
                Fade(breath, 0f);
                Fade(sickness, 0f);
                return;
            }
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            clock += dt;
            PlayerAgent player = Game.localPlayer;
            PlayerVitals vitals = player != null ? player.vitals : null;
            bool ready = vitals != null && vitals.isAlive && Deadzone.exists;
            bool within = ready && Deadzone.Irradiates(player.transform.position);
            bool masked = ready && Deadzone.Wearing(player);
            float dose = ready ? vitals.dose01 : 0f;
            if (ready) Warn(player, within, masked);
            shown = Mathf.MoveTowards(shown, dose, dt * Mathf.Max(0.3f, Mathf.Abs(dose - shown) * 5f));
            bool wanted = ready && (within || dose > 0.01f);
            group.alpha = Mathf.MoveTowards(group.alpha, wanted ? 1f : 0f, dt * (wanted ? 5f : 2f));
            slot.Show(group.alpha > 0f, size.y);
            bool firstPerson = player != null && player.cameraRig != null && player.cameraRig.isActive && !player.cameraRig.isThirdPerson;
            mask = Mathf.MoveTowards(mask, masked && firstPerson && Deadzone.Approaches(player.transform.position, 6f) ? 1f : 0f, dt * 2.6f);
            float inhale = 0.5f + 0.5f * Mathf.Sin(clock * 1.9f);
            Fade(visor, Mathf.SmoothStep(0f, 1f, mask));
            float clear = mask > 0f && player != null ? Mathf.Lerp(1f, 0.07f, DeadzoneAtmosphere.GloomAt(player.transform.position)) : 1f;
            Fade(breath, mask * (0.03f + 0.06f * inhale * inhale) * clear);
            Fade(sickness, dose * (dose >= 0.999f ? 0.62f + 0.16f * Mathf.Sin(clock * 5.2f) : 0.42f));
            if (group.alpha <= 0f) return;
            bool danger = within && !masked;
            bool blink = danger && Mathf.Repeat(clock * (dose > 0.7f ? 5f : 2.6f), 1f) < 0.5f;
            fill.fillAmount = shown;
            fill.color = dose >= 0.999f ? (blink ? UiTheme.bad : Color.Lerp(UiTheme.bad, Color.white, 0.4f)) : Color.Lerp(doseColor, UiTheme.accent, shown);
            label.color = blink ? UiTheme.bad : UiTheme.text;
            icon.localRotation = Quaternion.Euler(0f, 0f, danger ? Mathf.Sin(clock * 17f) * 5f : 0f);
            Advise(danger ? 0 : masked ? 1 : 2, blink);
        }

        void Advise(int kind, bool blink)
        {
            advice.color = kind == 0 ? (blink ? Color.white : UiTheme.bad) : kind == 1 ? UiTheme.good : UiTheme.textDim;
            if (kind == adviceKind) return;
            adviceKind = kind;
            advice.text = kind == 0 ? "Sem máscara de gás" : kind == 1 ? "Máscara protegendo" : "Baixando";
        }

        void Warn(PlayerAgent player, bool within, bool masked)
        {
            bool near = Deadzone.Approaches(player.transform.position, warnMargin);
            if (within && !inside)
            {
                string place = Game.pois != null && Game.pois.TryFind(PoiKind.DeadZone, out PoiInfo zone) ? zone.name : string.Empty;
                hud.banner.Show("ZONA MORTA", place, doseColor);
            }
            if (inside && within) Discover(player.transform.position);
            inside = near && (inside || within);
            if (!near) warned = false;
            if (!near || warned) return;
            warned = true;
            if (!masked) GameEvents.Notify(Carries(player) ? "Zona Morta à frente. Vista a máscara de gás antes de entrar." : "Zona Morta à frente: a radiação mata em segundos. O comerciante vende máscara de gás.", UiTheme.bad);
        }

        void Discover(Vector3 point)
        {
            if (Time.time < lookAgain) return;
            lookAgain = Time.time + 0.6f;
            IReadOnlyList<Deadzone.Shelter> places = Deadzone.shelters;
            for (int i = 0; i < places.Count; i++)
            {
                DeadzoneSet place = places[i].set;
                if (place == null || place.title.Length == 0) continue;
                float x = point.x - places[i].position.x;
                float z = point.z - places[i].position.z;
                if (x * x + z * z > place.flat * place.flat || !known.Add(place)) continue;
                hud.banner.Show(place.title, "Zona Morta", doseColor);
                return;
            }
        }

        static bool Carries(PlayerAgent player)
        {
            if (player.inventory == null || player.inventory.model == null || Game.items == null) return false;
            return player.inventory.model.Count(Game.items.IndexOf(Deadzone.maskId)) > 0;
        }

        static void Fade(Image image, float alpha)
        {
            bool show = alpha > 0.001f;
            if (image.enabled != show) image.enabled = show;
            if (show) image.canvasRenderer.SetAlpha(alpha);
        }
    }
}
