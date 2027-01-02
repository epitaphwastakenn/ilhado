using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudMount : MonoBehaviour, IHudElement, IHudLayer
    {
        static readonly Color breathColor = new Color(0.93f, 0.78f, 0.46f, 1f);
        static readonly Color tiredColor = new Color(0.86f, 0.42f, 0.3f, 1f);
        static readonly Color panelColor = new Color(0.08f, 0.07f, 0.05f, 0.66f);
        const float hintSeconds = 9f;
        const float tall = 32f;

        Hud hud;
        HudSlot slot;
        CanvasGroup group;
        RectTransform panel;
        TextMeshProUGUI label;
        TextMeshProUGUI hint;
        CanvasGroup hintGroup;
        Image fill;
        string shownName;

        public bool isEmpty => group.alpha <= 0f;

        public void Build(Hud owner)
        {
            hud = owner;
            Image background = UiKit.Panel(transform, "Montaria", panelColor, false);
            panel = background.rectTransform;
            UiKit.Place(panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(320f, tall));
            slot = hud.stack.Add(HudZone.Hotbar, panel, 1);
            group = panel.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            label = UiCoreStyle.Line(UiKit.Label(panel, "Nome", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left));
            label.richText = false;
            UiKit.Place(label.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(128f, 24f));
            Image bar = UiKit.Bar(panel, "Folego", breathColor, out fill);
            RectTransform rect = bar.rectTransform;
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(1f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.offsetMin = new Vector2(148f, -5f);
            rect.offsetMax = new Vector2(-14f, 5f);
            hint = UiCoreStyle.Line(UiKit.Label(panel, "Dica", string.Empty, UiTheme.smallSize, UiTheme.textSoft, TextAlignmentOptions.Center));
            UiKit.Place(hint.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0f), new Vector2(0f, 6f), new Vector2(760f, 24f));
            hintGroup = hint.gameObject.AddComponent<CanvasGroup>();
        }

        void Update()
        {
            if (hud == null || !hud.isVisible) return;
            PlayerAgent player = Game.localPlayer;
            bool riding = player != null && player.isAlive && player.seat != null && player.seat.isMounted && player.motor != null;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            float shown = Mathf.MoveTowards(group.alpha, riding ? 1f : 0f, dt * 5f);
            if (shown != group.alpha) group.alpha = shown;
            slot.Show(shown > 0f, tall);
            if (!riding) return;
            string name = player.seat.steed.shownName;
            if (name != shownName)
            {
                shownName = name;
                label.text = name;
                hint.text = GameInput.FillKeys("[{Sprint}] galopar   [{Jump}] saltar, parado empina   [{Crouch}] coice   [{Interact}] descer");
            }
            UiKit.Fill(fill, player.motor.rideBreath);
            fill.color = player.motor.rideTired ? tiredColor : breathColor;
            hintGroup.alpha = Mathf.Clamp01(hintSeconds - player.seat.mountSeconds);
        }
    }
}
