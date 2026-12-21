using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class ItemTooltip : MonoBehaviour
    {
        const float width = 430f;
        const float padding = 14f;

        RectTransform panel;
        RectTransform layer;
        Image frame;
        Image accent;
        TextMeshProUGUI label;
        Camera eventCamera;
        string shownText;

        public bool isVisible { get; private set; }
        public object owner { get; private set; }

        public static ItemTooltip Create(RectTransform layer)
        {
            Image background = UiKit.Panel(layer, "Dica", new Color(0.05f, 0.055f, 0.065f, 0.97f), false);
            var tooltip = background.gameObject.AddComponent<ItemTooltip>();
            tooltip.Setup(layer, background);
            return tooltip;
        }

        void Setup(RectTransform parent, Image background)
        {
            layer = parent;
            panel = background.rectTransform;
            var topLeft = new Vector2(0f, 1f);
            panel.anchorMin = new Vector2(0.5f, 0.5f);
            panel.anchorMax = new Vector2(0.5f, 0.5f);
            panel.pivot = topLeft;
            panel.sizeDelta = new Vector2(width, 100f);
            accent = UiKit.Panel(panel, "Faixa", Color.white, false);
            accent.rectTransform.anchorMin = new Vector2(0f, 1f);
            accent.rectTransform.anchorMax = new Vector2(1f, 1f);
            accent.rectTransform.pivot = new Vector2(0.5f, 1f);
            accent.rectTransform.anchoredPosition = Vector2.zero;
            accent.rectTransform.sizeDelta = new Vector2(0f, 3f);
            frame = InventoryUi.Frame(panel, UiTheme.border, 2f);
            label = UiKit.Label(panel, "Texto", "", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.TopLeft);
            label.richText = true;
            label.lineSpacing = 4f;
            UiKit.Stretch(label.rectTransform, padding, padding, padding + 2f, padding);
            var group = gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            gameObject.SetActive(false);
        }

        public void ShowItem(object source, ItemDefinition definition, ItemStack stack, TooltipContext context, Vector2 screenPosition)
        {
            Color color = definition != null ? ItemRules.RarityColor(definition.rarity) : UiTheme.textDim;
            ShowText(source, InventoryText.Tooltip(definition, stack, context), color, screenPosition);
        }

        public void ShowText(object source, string text, Color color, Vector2 screenPosition)
        {
            owner = source;
            if (eventCamera == null) eventCamera = InventoryUi.EventCamera(layer);
            isVisible = true;
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            if (shownText != text)
            {
                shownText = text;
                label.text = text;
                float height = label.GetPreferredValues(text, width - padding * 2f, 0f).y;
                panel.sizeDelta = new Vector2(width, Mathf.Ceil(height + padding * 2f + 4f));
            }
            accent.color = color;
            frame.color = InventoryUi.WithAlpha(color, 0.55f);
            panel.SetAsLastSibling();
            Move(screenPosition);
        }

        public void Move(Vector2 screenPosition)
        {
            if (!isVisible) return;
            if (!InventoryUi.ScreenToLocal(layer, screenPosition, eventCamera, out Vector2 local)) return;
            InventoryUi.PlacePopup(panel, layer, local, new Vector2(22f, -22f));
        }

        public void Hide()
        {
            owner = null;
            if (!isVisible) return;
            isVisible = false;
            gameObject.SetActive(false);
        }

        public void HideFor(object source)
        {
            if (owner == source) Hide();
        }
    }
}
