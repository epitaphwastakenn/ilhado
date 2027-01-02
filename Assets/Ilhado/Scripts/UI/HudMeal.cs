using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class HudMeal : MonoBehaviour, IHudElement, IHudLayer
    {
        static readonly Vector2 size = new Vector2(300f, 46f);

        Hud hud;
        HudSlot slot;
        RectTransform panel;
        Image fill;
        Image stripe;
        TextMeshProUGUI label;
        MealEffect showing;
        int shownSeconds = -1;
        float span = 1f;
        bool shown = true;

        public bool isEmpty => !shown;

        public void Build(Hud owner)
        {
            hud = owner;
            panel = UiKit.Panel(transform, "Refeicao", UiTheme.panel, false).rectTransform;
            UiKit.Place(panel, Vector2.zero, Vector2.zero, new Vector2(HudStack.edge, HudStack.edge), size);
            slot = hud.stack.Add(HudZone.Vitals, panel, 0);
            stripe = UiKit.Panel(panel, "Faixa", Color.white, false);
            stripe.rectTransform.anchorMin = Vector2.zero;
            stripe.rectTransform.anchorMax = new Vector2(0f, 1f);
            stripe.rectTransform.pivot = new Vector2(0f, 0.5f);
            stripe.rectTransform.sizeDelta = new Vector2(5f, 0f);
            label = UiCoreStyle.Line(UiKit.Label(panel, "Texto", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left));
            label.fontStyle = FontStyles.Bold;
            UiKit.Stretch(label.rectTransform, 16f, 10f, 4f, 14f);
            RectTransform bar = UiKit.Bar(panel, "Barra", Color.white, out fill).rectTransform;
            bar.anchorMin = Vector2.zero;
            bar.anchorMax = new Vector2(1f, 0f);
            bar.pivot = Vector2.zero;
            bar.offsetMin = new Vector2(16f, 7f);
            bar.offsetMax = new Vector2(-10f, 13f);
            Show(false);
        }

        void Update()
        {
            PlayerAgent player = Game.localPlayer;
            RecipeBook.Watch(player);
            if (hud == null || !hud.isVisible) return;
            PlayerVitals vitals = player != null ? player.vitals : null;
            MealEffect effect = vitals != null ? vitals.meal : MealEffect.None;
            Show(effect != MealEffect.None);
            if (effect == MealEffect.None)
            {
                showing = effect;
                return;
            }
            float remaining = vitals.mealRemaining;
            if (effect != showing || remaining > span) span = remaining;
            if (effect != showing)
            {
                showing = effect;
                shownSeconds = -1;
                fill.color = Meals.ColorOf(effect);
                stripe.color = fill.color;
            }
            UiKit.Fill(fill, Mathf.Clamp01(remaining / Mathf.Max(1f, span)));
            int seconds = Mathf.CeilToInt(remaining);
            if (seconds == shownSeconds) return;
            shownSeconds = seconds;
            label.SetText(Meals.NameOf(effect) + "  {0}:{1:00}", seconds / 60, seconds % 60);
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
