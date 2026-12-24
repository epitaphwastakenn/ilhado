using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudStatus : MonoBehaviour, IHudElement, IHudLayer
    {
        const float numbSpan = 15f;

        public Vector2 size = new Vector2(372f, 46f);

        Hud hud;
        HudSlot slot;
        RectTransform panel;
        RectTransform icon;
        Image fill;
        TextMeshProUGUI label;
        int shownSeconds = -1;
        bool shown = true;
        bool numb;
        readonly List<Image> edges = new List<Image>();

        public bool isEmpty => !shown;

        public void Build(Hud owner)
        {
            hud = owner;
            Image background = UiKit.Panel(transform, "BrokenLeg", UiTheme.panel, false);
            panel = background.rectTransform;
            UiKit.Place(panel, Vector2.zero, Vector2.zero, new Vector2(HudStack.edge, HudStack.edge), size);
            slot = hud.stack.Add(HudZone.Vitals, panel, 0);
            UiKit.Outline(panel, UiTheme.bad, 1f);
            foreach (Transform edge in panel) edges.Add(edge.GetComponent<Image>());
            icon = UiKit.CreateRect("Icon", panel);
            UiKit.Place(icon, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(26f, 0f), new Vector2(34f, 34f));
            Bone(icon, "Upper", new Vector2(-4f, 6f), 52f, 1f);
            Bone(icon, "Lower", new Vector2(4f, -6f), 28f, -1f);
            label = UiCoreStyle.Line(UiKit.Label(panel, "Label", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left));
            label.fontStyle = FontStyles.Bold;
            UiKit.Stretch(label.rectTransform, 52f, 10f, 4f, 14f);
            Image bar = UiKit.Bar(panel, "Bar", UiTheme.bad, out fill);
            RectTransform barRect = bar.rectTransform;
            barRect.anchorMin = Vector2.zero;
            barRect.anchorMax = new Vector2(1f, 0f);
            barRect.pivot = Vector2.zero;
            barRect.offsetMin = new Vector2(52f, 7f);
            barRect.offsetMax = new Vector2(-10f, 14f);
            Show(false);
        }

        static void Bone(RectTransform parent, string name, Vector2 position, float angle, float end)
        {
            var ink = new Color(0.96f, 0.93f, 0.85f, 1f);
            RectTransform half = UiKit.CreateRect(name, parent);
            UiKit.Place(half, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), position, new Vector2(16f, 6f));
            half.localRotation = Quaternion.Euler(0f, 0f, angle + 90f);
            Image shaft = UiKit.Panel(half, "Shaft", ink, false);
            UiKit.Stretch(shaft.rectTransform);
            for (int i = 0; i < 2; i++)
            {
                Image knob = UiKit.Panel(half, "Knob", ink, false);
                knob.sprite = UiCoreStyle.circleSprite;
                UiKit.Place(knob.rectTransform, new Vector2(end > 0f ? 1f : 0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, i == 0 ? 4f : -4f), new Vector2(9f, 9f));
            }
        }

        void Update()
        {
            if (hud == null || !hud.isVisible) return;
            PlayerAgent player = Game.localPlayer;
            PlayerVitals vitals = player != null ? player.vitals : null;
            float remaining = vitals != null && vitals.isAlive ? vitals.brokenLegRemaining : 0f;
            Show(remaining > 0f);
            if (remaining <= 0f) return;
            float relief = Mathf.Min(remaining, vitals.numbRemaining);
            if (numb != relief > 0f)
            {
                numb = !numb;
                shownSeconds = -1;
                Color tone = numb ? UiTheme.temporaryHealth : UiTheme.bad;
                fill.color = tone;
                foreach (Image edge in edges) edge.color = tone;
            }
            if (numb) remaining = relief;
            UiKit.Fill(fill, Mathf.Clamp01(remaining / (numb ? numbSpan : Mathf.Max(1f, vitals.brokenLegSeconds))));
            int seconds = Mathf.CeilToInt(remaining);
            if (seconds == shownSeconds) return;
            shownSeconds = seconds;
            label.SetText(numb ? "Perna sem dor  {0} s" : "Perna quebrada  {0} s", seconds);
        }

        void Show(bool visible)
        {
            if (shown == visible) return;
            shown = visible;
            shownSeconds = -1;
            slot.Show(visible, size.y);
            panel.gameObject.SetActive(visible);
        }
    }
}
