using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class AttachmentScreen
    {
        const float mendHeight = 78f;

        RectTransform mendPanel;
        Image mendFill;
        TextMeshProUGUI mendCharge;
        TextMeshProUGUI mendCost;
        Button mendButton;
        TextMeshProUGUI mendCaption;

        void BuildCrystal()
        {
            Image back = UiKit.Panel(stage, "Cristal", UiTheme.row);
            mendPanel = back.rectTransform;
            UiKit.Place(mendPanel, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -14f - cardHeight - 6f), new Vector2(cardWidth, mendHeight));
            UiKit.Outline(mendPanel, UiTheme.border);
            mendCharge = UiCoreStyle.Line(UiKit.Label(mendPanel, "Carga", string.Empty, UiTheme.tinySize, UiTheme.text, TextAlignmentOptions.Left));
            mendCharge.fontStyle = FontStyles.Bold;
            UiKit.Place(mendCharge.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -6f), new Vector2(110f, 20f));
            mendCost = UiCoreStyle.Line(UiKit.Label(mendPanel, "Custo", string.Empty, 13f, UiTheme.textDim, TextAlignmentOptions.Right));
            UiKit.Place(mendCost.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-12f, -6f), new Vector2(124f, 20f));
            Image track = UiKit.Bar(mendPanel, "Barra", OverCrystal.glow, out mendFill);
            UiKit.Place(track.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -30f), new Vector2(cardWidth - 24f, 8f));
            mendButton = UiCoreStyle.Button(mendPanel, "Reparar", "Reparar", Mend, UiTheme.smallSize);
            mendCaption = mendButton.GetComponentInChildren<TextMeshProUGUI>(true);
            UiKit.Place((RectTransform)mendButton.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -43f), new Vector2(cardWidth - 24f, 30f));
            mendPanel.gameObject.SetActive(false);
        }

        public bool canMend => mendPanel != null && mendPanel.gameObject.activeSelf && mendButton.interactable;

        public void Mend()
        {
            if (chosen >= guns.Count || Game.localPlayer == null) return;
            Game.localPlayer.inventory.RequestMendCrystalRpc(guns[chosen].at, guns[chosen].stack.item);
        }

        void DrawCrystal(ItemDefinition gun, uint extra)
        {
            bool show = gun != null && OverCrystal.IsMounted(extra);
            UiKit.SetActive(mendPanel, show);
            if (!show) return;
            int wear = OverCrystal.WearOf(extra);
            int need = OverCrystal.ShardsFor(wear);
            int owned = InventoryBridge.LocalCount(Game.items.Find(OverCrystal.shardId));
            mendCharge.text = wear >= OverCrystal.spent ? "Apagado" : "Carga " + OverCrystal.Percent(wear) + "%";
            mendCharge.color = OverCrystal.Tone(wear);
            mendFill.fillAmount = OverCrystal.Left01(wear);
            mendFill.color = OverCrystal.Tone(wear);
            mendCost.text = "Estilhaços: " + owned;
            mendCost.color = need > 0 && owned < need ? UiTheme.bad : UiTheme.textDim;
            mendButton.interactable = need > 0 && owned > 0;
            mendCaption.text = need <= 0 ? "Inteiro" : owned <= 0 ? "Faltam " + need + " estilhaços" : owned < need ? "Reparar parte com " + owned : "Reparar com " + need;
            mendCaption.color = mendButton.interactable ? UiTheme.text : UiTheme.textDim;
        }

        static string CrystalNote(PartRow row, ItemStack gun)
        {
            if (row.installed) return "NA ARMA · " + OverCrystal.Percent(OverCrystal.WearOf(gun.extra)) + "%";
            PlayerAgent player = Game.localPlayer;
            if (player == null || !OverCrystal.TryBest(player.inventory.model, Game.items.IndexOf(OverCrystal.itemId), out _, out ItemStack best)) return row.state.text;
            return (row.owned > 1 ? "x" + row.owned + " · " : string.Empty) + OverCrystal.Percent(OverCrystal.WearOf(best)) + "%";
        }
    }
}
