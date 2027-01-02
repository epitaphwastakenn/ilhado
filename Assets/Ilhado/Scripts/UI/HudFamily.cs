using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudFamily : MonoBehaviour, IHudElement, IHudLayer
    {
        public Vector2 size = new Vector2(372f, 38f);

        Hud hud;
        HudSlot slot;
        RectTransform panel;
        Image icon;
        TextMeshProUGUI label;
        string shown;
        float timer;

        public bool isEmpty => string.IsNullOrEmpty(shown);
        public string text => shown;

        public void Build(Hud owner)
        {
            hud = owner;
            panel = UiKit.Panel(transform, "Familia", UiTheme.panel, false).rectTransform;
            UiKit.Place(panel, Vector2.zero, Vector2.zero, new Vector2(HudStack.edge, HudStack.edge), size);
            slot = hud.stack.Add(HudZone.Vitals, panel, 2);
            icon = UiKit.Icon(panel, "Icone", UiIcons.Get(UiIcon.Hat));
            UiKit.Place(icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(27f, 0f), new Vector2(24f, 24f));
            label = UiCoreStyle.Line(UiKit.Label(panel, "Texto", string.Empty, UiTheme.tinySize, UiTheme.text));
            label.fontStyle = FontStyles.Bold;
            UiKit.Stretch(label.rectTransform, 54f, 10f, 0f, 0f);
            shown = string.Empty;
            slot.Show(false, size.y);
            panel.gameObject.SetActive(false);
        }

        void Update()
        {
            if (hud == null || !hud.isVisible) return;
            timer -= Time.unscaledDeltaTime;
            if (timer > 0f) return;
            timer = 0.2f;
            string next = Compose(Game.localPlayer, out UiIcon picture, out Color color);
            if (next == shown) return;
            bool visible = next.Length > 0;
            shown = next;
            slot.Show(visible, size.y);
            panel.gameObject.SetActive(visible);
            if (!visible) return;
            label.text = next;
            label.color = color;
            icon.sprite = UiIcons.Get(picture);
            icon.color = color;
        }

        public static string Clock(int seconds) => seconds / 60 + ":" + (seconds % 60).ToString("00");

        public static string Compose(PlayerAgent player, out UiIcon picture, out Color color)
        {
            picture = UiIcon.Hat;
            color = UiTheme.textSoft;
            if (player == null || !player.isAlive) return string.Empty;
            if (player.huntPhase != HuntPhase.Calm)
            {
                picture = UiIcon.Alert;
                color = player.huntPhase == HuntPhase.Chase ? UiTheme.bad : UiTheme.accent;
                string mood = player.huntPhase == HuntPhase.Siren ? "Sirene ao longe" : player.huntPhase == HuntPhase.Search ? "Polícia procurando você" : "Polícia atrás de você";
                return mood + "   nível " + player.huntLevel;
            }
            if (MafiaRules.FullSuit(player) && player.coverLeft.Value > 0)
            {
                color = UiTheme.bad;
                return "Disfarce caiu   volta em " + Clock(player.coverLeft.Value);
            }
            bool disguised = MafiaRules.Disguised(player);
            if (disguised && PieceHooks.Inside(MafiaRules.forbiddenHook, player.transform.position))
            {
                picture = UiIcon.Warning;
                color = UiTheme.accent;
                return "Sala proibida: não deixe ninguém ver";
            }
            if (FamilyJobs.TryHeld(player, out _, out ItemStack stack) && FamilyJobs.TargetOf(stack.data) >= 0)
            {
                picture = UiIcon.Loot;
                color = player.packageLeft.Value > 0 ? UiTheme.text : UiTheme.bad;
                return player.packageLeft.Value > 0 ? "Pacote   entregar em " + Clock(player.packageLeft.Value) : "Pacote atrasado   paga menos";
            }
            return disguised ? "Disfarçado de Família" : string.Empty;
        }
    }
}
