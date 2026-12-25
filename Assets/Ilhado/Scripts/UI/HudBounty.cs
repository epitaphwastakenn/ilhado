using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudBounty : MonoBehaviour, IHudElement, IHudLayer
    {
        public Vector2 size = new Vector2(372f, 46f);

        Hud hud;
        HudSlot slot;
        RectTransform panel;
        RectTransform icon;
        TextMeshProUGUI label;
        int shown = -1;
        float pulse;

        public bool isEmpty => shown <= 0;

        public void Build(Hud owner)
        {
            hud = owner;
            panel = UiKit.Panel(transform, "Recompensa", UiTheme.panel, false).rectTransform;
            UiKit.Place(panel, Vector2.zero, Vector2.zero, new Vector2(HudStack.edge, HudStack.edge), size);
            slot = hud.stack.Add(HudZone.Vitals, panel, 1);
            UiKit.Outline(panel, UiTheme.accent, 1f);
            Image skull = UiKit.Icon(panel, "Caveira", UiIcons.Get(UiIcon.Skull));
            skull.color = UiTheme.accent;
            icon = skull.rectTransform;
            UiKit.Place(icon, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(27f, 0f), new Vector2(32f, 32f));
            label = UiCoreStyle.Line(UiKit.Label(panel, "Texto", string.Empty, UiTheme.smallSize, UiTheme.text));
            label.fontStyle = FontStyles.Bold;
            UiKit.Stretch(label.rectTransform, 54f, 10f, 0f, 0f);
            Show(0);
        }

        void Update()
        {
            if (hud == null || !hud.isVisible) return;
            PlayerAgent player = Game.localPlayer;
            Show(player != null && player.isAlive ? player.bounty.Value : 0);
            if (pulse <= 0f) return;
            pulse = Mathf.Max(0f, pulse - Mathf.Min(Time.unscaledDeltaTime, 0.1f));
            float beat = 1f + 0.22f * Mathf.Abs(Mathf.Sin(pulse * 6f)) * Mathf.Clamp01(pulse);
            icon.localScale = new Vector3(beat, beat, 1f);
        }

        void Show(int amount)
        {
            if (shown == amount) return;
            shown = amount;
            bool visible = amount > 0;
            slot.Show(visible, size.y);
            panel.gameObject.SetActive(visible);
            if (!visible) return;
            pulse = 4f;
            label.text = "Sua cabeça vale " + UiKit.Colored(InventoryUi.Thousands(amount) + " moedas", InventoryUi.coinColor);
        }
    }
}
