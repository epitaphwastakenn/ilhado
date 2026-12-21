using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public class InventorySlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        Image background;
        Image frame;
        TextMeshProUGUI emptyLabel;
        TextMeshProUGUI keyLabel;
        TextMeshProUGUI countLabel;
        TextMeshProUGUI underLabel;
        InventoryUi.ItemIcon boundIcon;
        InventoryScreen screen;
        Color baseColor;
        Color frameColor;
        int dropState;
        bool hovered;

        public bool isHotbar { get; private set; }
        public EquipSlot slot { get; private set; }
        public int hotkey { get; private set; }
        public string caption { get; private set; }
        public RectTransform rectTransform { get; private set; }
        public ItemView view { get; private set; }
        public ItemStack stack { get; private set; }
        public ushort boundItem { get; private set; }

        public static InventorySlot CreateEquipment(Transform parent, InventoryScreen owner, EquipSlot slot, Vector2 position, Vector2 size)
        {
            InventorySlot result = Create(parent, owner, "Espaco" + slot, position, size);
            result.slot = slot;
            result.caption = InventoryText.EquipSlotName(slot);
            result.emptyLabel = UiKit.Label(result.rectTransform, "Vazio", "+", UiTheme.headerSize, InventoryUi.WithAlpha(UiTheme.textDim, 0.7f), TextAlignmentOptions.Center);
            UiKit.Stretch(result.emptyLabel.rectTransform, 4f, 4f, 4f, 4f);
            result.view = ItemView.Create(result.rectTransform, "Item");
            result.view.screen = owner;
            result.view.rectTransform.anchoredPosition = Vector2.zero;
            result.view.gameObject.SetActive(false);
            result.frame.transform.SetAsLastSibling();
            if (slot == EquipSlot.Relic)
            {
                result.frameColor = InventoryUi.WithAlpha(ItemRules.RarityColor(Rarity.Relic), 0.6f);
                result.frame.color = result.frameColor;
            }
            TextMeshProUGUI under = UiKit.Label(result.rectTransform, "Legenda", result.caption, UiTheme.tinySize + 1f, UiTheme.textDim, TextAlignmentOptions.Center);
            under.overflowMode = TextOverflowModes.Ellipsis;
            under.textWrappingMode = TextWrappingModes.NoWrap;
            RectTransform underRect = under.rectTransform;
            underRect.anchorMin = new Vector2(0f, 0f);
            underRect.anchorMax = new Vector2(1f, 0f);
            underRect.pivot = new Vector2(0.5f, 1f);
            underRect.anchoredPosition = new Vector2(0f, -2f);
            underRect.sizeDelta = new Vector2(16f, 20f);
            result.underLabel = under;
            return result;
        }

        public static InventorySlot CreateHotbar(Transform parent, InventoryScreen owner, int key, Vector2 position, Vector2 size)
        {
            InventorySlot result = Create(parent, owner, "Atalho" + key, position, size);
            result.isHotbar = true;
            result.hotkey = key;
            result.caption = "Atalho " + key;
            result.boundIcon = InventoryUi.ItemIcon.Create(result.rectTransform, "Icone", size.y - 10f);
            result.boundIcon.rect.anchoredPosition = Vector2.zero;
            result.boundIcon.SetVisible(false);
            result.keyLabel = UiKit.Label(result.rectTransform, "Tecla", key.ToString(), UiTheme.tinySize, UiTheme.accent, TextAlignmentOptions.TopLeft);
            result.keyLabel.fontStyle = FontStyles.Bold;
            UiKit.Stretch(result.keyLabel.rectTransform, 4f, 2f, 1f, 2f);
            result.countLabel = UiKit.Label(result.rectTransform, "Quantidade", "", UiTheme.tinySize, UiTheme.text, TextAlignmentOptions.BottomRight);
            result.countLabel.fontStyle = FontStyles.Bold;
            UiKit.Stretch(result.countLabel.rectTransform, 2f, 4f, 2f, 2f);
            result.frame.transform.SetAsLastSibling();
            return result;
        }

        static InventorySlot Create(Transform parent, InventoryScreen owner, string name, Vector2 position, Vector2 size)
        {
            Image image = UiKit.Panel(parent, name, UiTheme.slot);
            RectTransform rect = image.rectTransform;
            UiKit.Place(rect, new Vector2(0f, 1f), new Vector2(0f, 1f), position, size);
            var result = image.gameObject.AddComponent<InventorySlot>();
            result.background = image;
            result.rectTransform = rect;
            result.screen = owner;
            result.baseColor = UiTheme.slot;
            result.frameColor = UiTheme.border;
            result.frame = InventoryUi.Frame(rect, result.frameColor, 2f);
            return result;
        }

        public void Bind(ItemStack value)
        {
            stack = value;
            bool filled = !value.isEmpty;
            if (view.gameObject.activeSelf != filled) view.gameObject.SetActive(filled);
            if (emptyLabel.enabled == filled) emptyLabel.enabled = !filled;
            if (!filled) return;
            view.screen = screen;
            view.entryIndex = -1;
            view.Bind(InventoryRef.AtEquip(slot), value, false, rectTransform.sizeDelta);
            screen.DecorateView(view);
        }

        public void SetCaption(string text, Color color)
        {
            InventoryUi.SetText(underLabel, text);
            InventoryUi.SetColor(underLabel, color);
        }

        public void BindHotkey(ushort item, int count, bool selected)
        {
            keyLabel.text = GameInput.KeyLabel(GameButton.Hotbar1 + (hotkey - 1));
            boundItem = item;
            ItemDefinition definition = Game.items != null ? Game.items.Get(item) : null;
            bool bound = definition != null;
            boundIcon.SetVisible(bound);
            if (bound) boundIcon.Set(definition);
            countLabel.enabled = bound;
            if (bound)
            {
                countLabel.SetText("{0}", count);
                countLabel.color = count > 0 ? UiTheme.text : UiTheme.bad;
            }
            frameColor = selected ? UiTheme.accent : UiTheme.border;
            UpdateVisual();
        }

        public void SetDropState(int state)
        {
            if (dropState == state) return;
            dropState = state;
            UpdateVisual();
        }

        void UpdateVisual()
        {
            if (background == null || frame == null) return;
            Color color = baseColor;
            if (dropState == 1) color = UiTheme.slotValid;
            else if (dropState == 2) color = UiTheme.slotBlocked;
            else if (hovered) color = UiTheme.slotHover;
            background.color = color;
            frame.color = dropState == 1 ? UiTheme.good : dropState == 2 ? UiTheme.bad : frameColor;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            UpdateVisual();
            if (screen != null) screen.OnSlotEnter(this, eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            UpdateVisual();
            if (screen != null) screen.OnSlotExit(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (screen != null) screen.OnSlotClick(this, eventData);
        }

        void OnDisable()
        {
            hovered = false;
            dropState = 0;
            UpdateVisual();
        }
    }
}
