using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudCaptive : MonoBehaviour, IHudElement, IHudLayer
    {
        static readonly Color flameColor = new Color(1f, 0.74f, 0.34f, 1f);
        static readonly Color timeColor = new Color(0.52f, 0.9f, 1f, 0.95f);
        static readonly Color panelColor = new Color(0.07f, 0.06f, 0.08f, 0.8f);

        public Vector2 size = new Vector2(440f, 66f);

        Hud hud;
        HudSlot slot;
        CanvasGroup group;
        RectTransform panel;
        Image fill;
        Image time;
        TextMeshProUGUI label;
        IGripHolder shownHolder;
        float struggle;
        float clock;

        public bool isEmpty => group.alpha <= 0f;

        public void Build(Hud owner)
        {
            hud = owner;
            Image background = UiKit.Panel(transform, "Preso", panelColor, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, size);
            slot = hud.stack.Add(HudZone.Hotbar, panel, -1);
            UiKit.Outline(panel, new Color(flameColor.r, flameColor.g, flameColor.b, 0.45f), 1f);
            group = panel.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            label = UiCoreStyle.Line(UiKit.Label(panel, "Dica", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            label.fontStyle = FontStyles.Bold;
            UiKit.Place(label.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -6f), new Vector2(size.x - 24f, 26f));
            fill = Strip("Forca", flameColor, 14f, 14f);
            time = Strip("Tempo", timeColor, 7f, 4f);
        }

        Image Strip(string stripName, Color color, float bottom, float thickness)
        {
            Image bar = UiKit.Bar(panel, stripName, color, out Image inside);
            RectTransform rect = bar.rectTransform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.offsetMin = new Vector2(12f, bottom);
            rect.offsetMax = new Vector2(-12f, bottom + thickness);
            return inside;
        }

        void Update()
        {
            if (hud == null || !hud.isVisible) return;
            PlayerAgent player = Game.localPlayer;
            IGripHolder holder = player != null && player.isAlive && player.motor != null && player.motor.isGripped ? player.motor.grip : null;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            clock += dt;
            if (holder != null && holder != shownHolder)
            {
                label.text = holder.gripHint;
                struggle = 0f;
            }
            shownHolder = holder;
            float shown = Mathf.MoveTowards(group.alpha, holder != null ? 1f : 0f, dt * (holder != null ? 5f : 3f));
            if (shown != group.alpha) group.alpha = shown;
            slot.Show(shown > 0f, size.y);
            if (holder == null) return;
            float wanted = holder.struggle01;
            if (wanted > struggle + 0.01f) panel.localScale = Vector3.one * 1.05f;
            struggle = Mathf.MoveTowards(struggle, wanted, dt * 1.8f);
            panel.localScale = Vector3.MoveTowards(panel.localScale, Vector3.one, dt * 0.5f);
            UiKit.Fill(fill, struggle);
            float left = holder.patience01;
            UiKit.Fill(time, left);
            Color tone = left < 0.35f && Mathf.Repeat(clock * 4f, 1f) < 0.5f ? UiTheme.bad : timeColor;
            if (time.color != tone) time.color = tone;
        }
    }
}
