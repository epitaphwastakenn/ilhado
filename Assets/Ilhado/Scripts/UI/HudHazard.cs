using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class HudHazard : MonoBehaviour, IHudElement, IHudLayer
    {
        static readonly Color doseColor = new Color(0.72f, 0.95f, 0.28f, 1f);
        static readonly Color panelColor = new Color(0.07f, 0.09f, 0.04f, 0.76f);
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
        float clock;
        float shown;
        float mask;
        int adviceKind = -1;
        float iconTurn;
        readonly HashSet<DeadzoneSet> known = new HashSet<DeadzoneSet>();
        float lookAgain;
        bool warned;
        bool inside;

        public bool isShown => group != null && group.alpha > 0.5f;
        public float shown01 => fill != null ? fill.fillAmount : 0f;
        public float visor01 => mask;
        public bool isVisorShown => visor != null && visor.enabled;

        public bool isEmpty => !visor.enabled && !sickness.enabled && group.alpha <= 0f && maskGroup.alpha <= 0f;

        public void Build(Hud owner)
        {
            hud = owner;
            transform.SetAsFirstSibling();
            visor = Layer("Visor", Color.white, null);
            DressVisor();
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
            BuildMask();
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

        void Update()
        {
            if (hud == null || !hud.isVisible)
            {
                visor.enabled = false;
                breaking = -1f;
                mask = 0f;
                Fade(sickness, 0f);
                return;
            }
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            clock += dt;
            PlayerAgent player = Game.localPlayer;
            PlayerVitals vitals = player != null ? player.vitals : null;
            bool ready = vitals != null && vitals.isAlive && Deadzone.exists;
            bool within = ready && Deadzone.Irradiates(player.transform.position);
            bool clean = ready && !within && Deadzone.Clean(player.transform.position);
            ItemStack worn = ItemStack.empty;
            bool masked = ready && GasMask.TryWorn(player, out worn);
            float dose = ready ? vitals.dose01 : 0f;
            if (ready) Warn(player, within, masked);
            shown = Mathf.MoveTowards(shown, dose, dt * Mathf.Max(0.3f, Mathf.Abs(dose - shown) * 5f));
            bool wanted = ready && (within || clean || dose > 0.01f);
            float visible = Mathf.MoveTowards(group.alpha, wanted ? 1f : 0f, dt * (wanted ? 5f : 2f));
            if (visible != group.alpha) group.alpha = visible;
            slot.Show(visible > 0f, size.y);
            bool firstPerson = SeesVisor(player);
            bool near = masked && Deadzone.Approaches(player.transform.position, 6f);
            mask = Mathf.MoveTowards(mask, near && firstPerson ? 1f : 0f, dt * 2.6f);
            ShowMask(worn, near, within, clean, dt);
            ShowVisor(player, dt);
            Fade(sickness, dose * (dose >= 0.999f ? 0.62f + 0.16f * Mathf.Sin(clock * 5.2f) : 0.42f));
            if (group.alpha <= 0f) return;
            bool danger = within && !masked;
            bool blink = danger && Mathf.Repeat(clock * (dose > 0.7f ? 5f : 2.6f), 1f) < 0.5f;
            UiKit.Fill(fill, shown);
            fill.color = dose >= 0.999f ? (blink ? UiTheme.bad : Color.Lerp(UiTheme.bad, Color.white, 0.4f)) : Color.Lerp(doseColor, UiTheme.accent, shown);
            label.color = blink ? UiTheme.bad : UiTheme.text;
            float tremble = danger ? Mathf.Sin(clock * 17f) * 5f : 0f;
            if (tremble != iconTurn)
            {
                iconTurn = tremble;
                icon.localRotation = Quaternion.Euler(0f, 0f, tremble);
            }
            Advise(danger ? (Carries(player) ? 3 : 0) : clean ? 4 : masked && within ? 1 : 2, blink);
        }

        void Advise(int kind, bool blink)
        {
            bool alarm = kind == 0 || kind == 3;
            advice.color = alarm ? (blink ? Color.white : UiTheme.bad) : kind == 2 ? UiTheme.textDim : UiTheme.good;
            if (kind == adviceKind) return;
            adviceKind = kind;
            advice.text = kind == 0 ? "Sem máscara de gás" : kind == 1 ? "Máscara protegendo" : kind == 3 ? "[" + GameInput.KeyLabel(GameButton.Inventory) + "] Vista outra máscara" : kind == 4 ? "Ar limpo" : "Baixando";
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
            if (masked) GameEvents.Notify("Zona Morta à frente. Sua máscara aguenta " + GasMask.Clock(GasMask.Left(player.inventory.model.Equipped(EquipSlot.Mask))) + " lá dentro e depois quebra.", UiTheme.accent);
            else GameEvents.Notify(Carries(player) ? "Zona Morta à frente. Vista a máscara de gás: cada uma aguenta 3 minutos." : "Zona Morta à frente: a radiação mata em segundos. Só dá para entrar com máscara de gás.", UiTheme.bad);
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
