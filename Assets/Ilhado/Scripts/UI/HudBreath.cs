using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudBreath : MonoBehaviour, IHudElement, IHudLayer
    {
        static readonly Color airColor = new Color(0.62f, 0.9f, 1f, 1f);
        static readonly Color panelColor = new Color(0.05f, 0.1f, 0.13f, 0.72f);

        public Vector2 size = new Vector2(330f, 34f);
        public float low = 0.25f;

        Hud hud;
        HudSlot slot;
        CanvasGroup group;
        RectTransform panel;
        RectTransform icon;
        Image fill;
        TextMeshProUGUI label;
        PlayerBreath source;
        PlayerAgent bound;
        float clock;

        public float shown01 => fill != null ? fill.fillAmount : 0f;
        public bool isShown => group != null && group.alpha > 0.5f;

        public bool isEmpty => group.alpha <= 0f;

        public void Build(Hud owner)
        {
            hud = owner;
            Image background = UiKit.Panel(transform, "Breath", panelColor, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, size);
            slot = hud.stack.Add(HudZone.Hotbar, panel, 0);
            UiKit.Outline(panel, new Color(airColor.r, airColor.g, airColor.b, 0.35f), 1f);
            group = panel.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            icon = UiKit.CreateRect("Icon", panel);
            UiKit.Place(icon, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(22f, 0f), new Vector2(26f, 26f));
            Bubble(new Vector2(-2f, -2f), 18f);
            Bubble(new Vector2(8f, 6f), 9f);
            label = UiCoreStyle.Line(UiKit.Label(panel, "Label", "Fôlego", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left));
            label.fontStyle = FontStyles.Bold;
            UiKit.Place(label.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(42f, 0f), new Vector2(66f, 24f));
            Image bar = UiKit.Bar(panel, "Bar", airColor, out fill);
            RectTransform rect = bar.rectTransform;
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(1f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.offsetMin = new Vector2(110f, -7f);
            rect.offsetMax = new Vector2(-12f, 7f);
        }

        void Bubble(Vector2 position, float diameter)
        {
            Image rim = UiKit.Panel(icon, "Bubble", airColor, false);
            rim.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(rim.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, new Vector2(diameter, diameter));
            Image inside = UiKit.Panel(rim.transform, "Inside", new Color(0.09f, 0.24f, 0.32f, 1f), false);
            inside.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(inside.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(diameter - 4f, diameter - 4f));
            Image spot = UiKit.Panel(rim.transform, "Spot", Color.white, false);
            spot.sprite = UiCoreStyle.circleSprite;
            UiKit.Place(spot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-diameter * 0.18f, diameter * 0.2f), new Vector2(diameter * 0.24f, diameter * 0.24f));
        }

        void Update()
        {
            if (hud == null || !hud.isVisible) return;
            PlayerAgent player = Game.localPlayer;
            if (player != bound)
            {
                bound = player;
                source = player != null ? player.GetComponent<PlayerBreath>() : null;
            }
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            clock += dt;
            bool wanted = source != null && player.isAlive && (source.isSubmerged || source.breath01 < 0.995f);
            float shown = Mathf.MoveTowards(group.alpha, wanted ? 1f : 0f, dt * (wanted ? 6f : 2.2f));
            if (shown != group.alpha) group.alpha = shown;
            slot.Show(shown > 0f, size.y);
            if (source == null || group.alpha <= 0f) return;
            float value = source.breath01;
            UiKit.Fill(fill, value);
            bool danger = value < low;
            bool blink = danger && Mathf.Repeat(clock * 3f, 1f) < 0.5f;
            fill.color = danger ? (blink ? UiTheme.bad : Color.Lerp(UiTheme.bad, Color.white, 0.45f)) : airColor;
            label.color = blink ? UiTheme.bad : UiTheme.text;
            icon.localScale = Vector3.one * (1f + 0.07f * Mathf.Sin(clock * (danger ? 9f : 2.6f)));
        }
    }
}
