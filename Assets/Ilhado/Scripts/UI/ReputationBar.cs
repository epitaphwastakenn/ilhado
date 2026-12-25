using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class ReputationBar
    {
        public const float height = 76f;
        const float barLeft = 300f;
        const float barWidth = 380f;

        static readonly int[] marks = { -150, -100, -50, -25, 25, 50, 100, 150 };

        public RectTransform rect;
        TextMeshProUGUI points;
        TextMeshProUGUI tier;
        TextMeshProUGUI perk;
        TextMeshProUGUI bounty;
        Image fill;
        int shownPoints = int.MinValue;
        int shownBounty = int.MinValue;

        public static ReputationBar Create(Transform parent)
        {
            var view = new ReputationBar();
            view.rect = UiKit.Panel(parent, "Reputacao", UiTheme.panelInset, false).rectTransform;
            var left = new Vector2(0f, 0.5f);
            var right = new Vector2(1f, 0.5f);
            var middle = new Vector2(0.5f, 0.5f);
            TextMeshProUGUI title = UiCoreStyle.Line(UiKit.Label(view.rect, "Titulo", "Sua reputação", UiTheme.tinySize, UiTheme.textDim));
            UiKit.Place(title.rectTransform, left, left, new Vector2(UiTheme.gapLarge, 21f), new Vector2(170f, 20f));
            view.tier = UiCoreStyle.Line(UiKit.Label(view.rect, "Patamar", string.Empty, UiTheme.bodySize, UiTheme.text));
            view.tier.fontStyle = FontStyles.Bold;
            UiKit.Place(view.tier.rectTransform, left, left, new Vector2(UiTheme.gapLarge, -7f), new Vector2(180f, 30f));
            view.points = UiCoreStyle.Line(UiKit.Label(view.rect, "Pontos", string.Empty, UiTheme.headerSize, UiTheme.text, TextAlignmentOptions.Right));
            view.points.fontStyle = FontStyles.Bold;
            UiKit.Place(view.points.rectTransform, left, right, new Vector2(barLeft - 18f, 0f), new Vector2(84f, 40f));
            RectTransform bar = UiKit.Panel(view.rect, "Barra", UiTheme.barBackground, false).rectTransform;
            UiKit.Place(bar, left, left, new Vector2(barLeft, 4f), new Vector2(barWidth, 14f));
            view.fill = UiKit.Panel(bar, "Cheio", UiTheme.good, false);
            foreach (int mark in marks)
            {
                RectTransform tick = UiKit.Panel(bar, "Marca", new Color(1f, 1f, 1f, 0.22f), false).rectTransform;
                UiKit.Place(tick, middle, middle, new Vector2(mark * barWidth * 0.5f / Reputation.limit, 0f), new Vector2(2f, 14f));
            }
            RectTransform zero = UiKit.Panel(bar, "Zero", UiTheme.text, false).rectTransform;
            UiKit.Place(zero, middle, middle, Vector2.zero, new Vector2(3f, 22f));
            Corner(view.rect, "-" + Reputation.limit, barLeft, TextAlignmentOptions.Left);
            Corner(view.rect, "0", barLeft + barWidth * 0.5f - 30f, TextAlignmentOptions.Center);
            Corner(view.rect, "+" + Reputation.limit, barLeft + barWidth - 60f, TextAlignmentOptions.Right);
            view.perk = UiCoreStyle.Line(UiKit.Label(view.rect, "Desconto", string.Empty, UiTheme.smallSize, UiTheme.textSoft, TextAlignmentOptions.Right));
            view.bounty = UiCoreStyle.Line(UiKit.Label(view.rect, "Cabeca", string.Empty, UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Right));
            return view;
        }

        static void Corner(RectTransform parent, string text, float x, TextAlignmentOptions alignment)
        {
            TextMeshProUGUI label = UiCoreStyle.Line(UiKit.Label(parent, "Escala", text, UiTheme.tinySize, UiTheme.textDim, alignment));
            UiKit.Place(label.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(x, -18f), new Vector2(60f, 18f));
        }

        public void Refresh()
        {
            PlayerAgent player = Game.localPlayer;
            int now = player != null ? player.reputation.Value : 0;
            int prize = player != null ? player.bounty.Value : 0;
            if (now == shownPoints && prize == shownBounty) return;
            shownPoints = now;
            shownBounty = prize;
            Color tone = Reputation.ColorOf(now);
            tier.text = Reputation.TierName(now);
            tier.color = tone;
            points.text = Reputation.Signed(now);
            points.color = tone;
            fill.color = now < 0 ? UiTheme.bad : UiTheme.good;
            UiKit.Place(fill.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(now < 0 ? 1f : 0f, 0.5f), Vector2.zero, new Vector2(Mathf.Abs(now) * barWidth * 0.5f / Reputation.limit, 10f));
            int discount = Reputation.Discount(now);
            perk.text = discount > 0 ? discount + "% de desconto na loja" : "Sem desconto na loja";
            perk.color = discount > 0 ? UiTheme.text : UiTheme.textDim;
            bounty.text = prize > 0 ? "Sua cabeça vale " + InventoryUi.Thousands(prize) + " moedas" : string.Empty;
            var right = new Vector2(1f, 0.5f);
            UiKit.Place(perk.rectTransform, right, right, new Vector2(-UiTheme.gapLarge, prize > 0 ? 12f : 0f), new Vector2(320f, 24f));
            UiKit.Place(bounty.rectTransform, right, right, new Vector2(-UiTheme.gapLarge, -13f), new Vector2(320f, 24f));
        }
    }
}
