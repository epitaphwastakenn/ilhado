using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public class ItemView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        Image background;
        Image icon;
        Image fallback;
        Image stripe;
        Image frame;
        TextMeshProUGUI initials;
        TextMeshProUGUI amountLabel;
        TextMeshProUGUI ammoLabel;
        TextMeshProUGUI keyLabel;
        Image levelBadge;
        Image wearBar;
        Image wearFill;
        TextMeshProUGUI levelLabel;
        CanvasGroup group;
        Vector2 drawnSize;
        bool drawnRotated;
        bool hasDrawn;
        bool hovered;
        bool held;
        int hotkey;

        public InventoryScreen screen { get; set; }
        public RectTransform rectTransform { get; private set; }
        public InventoryRef location { get; private set; }
        public ItemStack stack { get; private set; }
        public bool rotated { get; private set; }
        public int entryIndex { get; set; } = -1;

        public static ItemView Create(Transform parent, string name)
        {
            Image backgroundImage = UiKit.Panel(parent, name, UiTheme.slot);
            var view = backgroundImage.gameObject.AddComponent<ItemView>();
            view.Setup(backgroundImage);
            return view;
        }

        void Setup(Image backgroundImage)
        {
            background = backgroundImage;
            rectTransform = backgroundImage.rectTransform;
            var topLeft = new Vector2(0f, 1f);
            rectTransform.anchorMin = topLeft;
            rectTransform.anchorMax = topLeft;
            rectTransform.pivot = topLeft;
            group = gameObject.AddComponent<CanvasGroup>();
            fallback = UiKit.Panel(rectTransform, "Reserva", Color.gray, false);
            fallback.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            fallback.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            initials = UiKit.Label(fallback.transform, "Iniciais", "", UiTheme.bodySize, Color.white, TextAlignmentOptions.Center);
            initials.fontStyle = FontStyles.Bold;
            initials.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(initials.rectTransform);
            icon = UiKit.Icon(rectTransform, "Icone", null);
            icon.preserveAspect = true;
            icon.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            icon.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            stripe = UiKit.Panel(rectTransform, "Raridade", Color.white, false);
            stripe.rectTransform.anchorMin = new Vector2(0f, 0f);
            stripe.rectTransform.anchorMax = new Vector2(1f, 0f);
            stripe.rectTransform.pivot = new Vector2(0.5f, 0f);
            stripe.rectTransform.anchoredPosition = Vector2.zero;
            stripe.rectTransform.sizeDelta = new Vector2(0f, 3f);
            amountLabel = Corner("Quantidade", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.BottomRight, new Vector2(1f, 0f));
            amountLabel.fontStyle = FontStyles.Bold;
            ammoLabel = Corner("Municao", UiTheme.tinySize, UiTheme.accent, TextAlignmentOptions.BottomLeft, new Vector2(0f, 0f));
            ammoLabel.fontStyle = FontStyles.Bold;
            keyLabel = Corner("Atalho", UiTheme.tinySize, UiTheme.accent, TextAlignmentOptions.TopLeft, new Vector2(0f, 1f));
            keyLabel.fontStyle = FontStyles.Bold;
            levelBadge = UiKit.Panel(rectTransform, "Nivel", new Color(0.04f, 0.045f, 0.055f, 0.94f), false);
            UiKit.Place(levelBadge.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-2f, -2f), new Vector2(31f, 17f));
            levelLabel = UiKit.Label(levelBadge.rectTransform, "Texto", "", UiTheme.tinySize, UiTheme.accent, TextAlignmentOptions.Center);
            levelLabel.fontStyle = FontStyles.Bold;
            levelLabel.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(levelLabel.rectTransform);
            levelBadge.gameObject.SetActive(false);
            wearBar = UiKit.Bar(rectTransform, "Vida", UiTheme.good, out wearFill);
            wearBar.rectTransform.anchorMin = new Vector2(0f, 0f);
            wearBar.rectTransform.anchorMax = new Vector2(1f, 0f);
            wearBar.rectTransform.pivot = new Vector2(0.5f, 0f);
            wearBar.rectTransform.anchoredPosition = new Vector2(0f, 6f);
            wearBar.rectTransform.sizeDelta = new Vector2(-10f, 8f);
            wearBar.gameObject.SetActive(false);
            frame = InventoryUi.Frame(rectTransform, Color.white, 2f);
            frame.enabled = false;
        }

        TextMeshProUGUI Corner(string name, float size, Color color, TextAlignmentOptions alignment, Vector2 corner)
        {
            TextMeshProUGUI label = UiKit.Label(rectTransform, name, "", size, color, alignment);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            RectTransform rect = label.rectTransform;
            rect.anchorMin = corner;
            rect.anchorMax = corner;
            rect.pivot = corner;
            rect.anchoredPosition = new Vector2(corner.x > 0.5f ? -4f : 4f, corner.y > 0.5f ? -1f : 3f);
            rect.sizeDelta = new Vector2(80f, size + 4f);
            label.enabled = false;
            return label;
        }

        public void Bind(InventoryRef where, ItemStack value, bool isRotated, Vector2 size)
        {
            bool leveled = hasDrawn && where.Equals(location) && stack.item == value.item && value.data > stack.data && ItemLevels.Level(value) > 1;
            location = where;
            bool changed = !hasDrawn || !stack.Equals(value) || isRotated != drawnRotated || size != drawnSize;
            stack = value;
            rotated = isRotated;
            if (rectTransform.sizeDelta != size) rectTransform.sizeDelta = size;
            if (changed) Redraw(size);
            if (leveled) LevelPulse.Play(this);
        }

        public void Clear()
        {
            hasDrawn = false;
            stack = ItemStack.empty;
            entryIndex = -1;
            hotkey = 0;
            held = false;
            hovered = false;
            screen = null;
            if (keyLabel != null) keyLabel.enabled = false;
            SetDimmed(false);
            UpdateFrame();
        }

        void Redraw(Vector2 size)
        {
            hasDrawn = true;
            drawnSize = size;
            drawnRotated = rotated;
            ItemDefinition definition = stack.definition;
            Color rarityColor = definition != null ? ItemRules.RarityColor(definition.rarity) : UiTheme.textDim;
            background.color = InventoryUi.WithAlpha(Color.Lerp(UiTheme.panelLight, rarityColor, 0.14f), 0.94f);
            bool showStripe = definition != null && definition.rarity != Rarity.Common;
            stripe.enabled = showStripe;
            if (showStripe) stripe.color = InventoryUi.WithAlpha(rarityColor, 0.9f);
            DrawIcon(definition, size, rarityColor);
            DrawLabels(definition, size);
        }

        void DrawIcon(ItemDefinition definition, Vector2 size, Color rarityColor)
        {
            Sprite sprite = definition != null ? WeaponIcons.Of(stack) : null;
            Vector2 content = rotated ? new Vector2(size.y, size.x) : size;
            float shortSide = Mathf.Min(size.x, size.y);
            if (sprite == null)
            {
                icon.enabled = false;
                fallback.enabled = true;
                initials.enabled = true;
                float side = Mathf.Max(16f, shortSide - 14f);
                fallback.rectTransform.sizeDelta = new Vector2(side, side);
                fallback.rectTransform.anchoredPosition = Vector2.zero;
                fallback.color = InventoryUi.Shade(rarityColor, 0.42f);
                initials.color = Color.Lerp(rarityColor, Color.white, 0.6f);
                initials.fontSize = Mathf.Clamp(side * 0.38f, 12f, 40f);
                initials.text = InventoryUi.Initials(definition != null ? definition.displayName : "?");
                return;
            }
            fallback.enabled = false;
            initials.enabled = false;
            icon.enabled = true;
            icon.sprite = sprite;
            Vector2 box = new Vector2(Mathf.Max(8f, content.x - 6f), Mathf.Max(8f, content.y - 6f));
            Rect spriteRect = sprite.rect;
            float spriteAspect = spriteRect.height > 0f ? spriteRect.width / spriteRect.height : 1f;
            float boxAspect = box.x / box.y;
            Vector2 iconSize = box;
            if (Mathf.Abs(spriteAspect - 1f) < 0.05f && Mathf.Abs(boxAspect - 1f) > 0.2f)
            {
                float side = Mathf.Min(Mathf.Sqrt(box.x * box.y), Mathf.Min(box.x, box.y) * 1.45f);
                iconSize = new Vector2(side, side);
            }
            icon.rectTransform.sizeDelta = iconSize;
            icon.rectTransform.anchoredPosition = Vector2.zero;
            icon.rectTransform.localRotation = rotated ? Quaternion.Euler(0f, 0f, -90f) : Quaternion.identity;
        }

        void DrawLabels(ItemDefinition definition, Vector2 size)
        {
            bool showAmount = definition != null && definition.maxStack > 1 && stack.amount > 1;
            amountLabel.enabled = showAmount;
            if (showAmount) amountLabel.SetText("{0}", stack.amount);
            bool showAmmo = InventoryRules.IsGun(definition) && definition.weapon.usesAmmo && size.x >= 50f;
            ammoLabel.enabled = showAmmo;
            if (showAmmo)
            {
                int magazine = Mathf.Max(1, definition.weapon.magazineSize);
                ammoLabel.color = stack.data == 0 ? UiTheme.bad : UiTheme.accent;
                ammoLabel.SetText("{0}/{1}", stack.data, magazine);
            }
            int level = ItemLevels.Level(definition, stack);
            bool showLevel = level > 1;
            if (levelBadge.gameObject.activeSelf != showLevel) levelBadge.gameObject.SetActive(showLevel);
            if (showLevel) levelLabel.SetText("Nv {0}", level);
            bool fuel = FuelCan.Is(definition);
            bool crystal = OverCrystal.Is(definition);
            bool dagger = Obsidian.IsDagger(definition);
            bool watering = FarmRules.IsCan(definition);
            bool showWear = watering || fuel || crystal || dagger || GasMask.Is(definition);
            if (wearBar.gameObject.activeSelf != showWear) wearBar.gameObject.SetActive(showWear);
            if (!showWear) return;
            if (crystal)
            {
                wearFill.fillAmount = OverCrystal.Left01(OverCrystal.WearOf(stack));
                wearFill.color = OverCrystal.Tone(OverCrystal.WearOf(stack));
                return;
            }
            wearFill.fillAmount = watering ? FarmRules.CanLeft(stack) / (float)FarmRules.canUses : fuel ? FuelCan.Left01(definition, stack) : dagger ? Obsidian.Left01(stack) : GasMask.Left01(stack);
            wearFill.color = watering ? new Color(0.35f, 0.72f, 0.95f) : fuel ? FuelCan.Tone(wearFill.fillAmount) : GasMask.Tone(wearFill.fillAmount);
        }

        public void SetHotkey(int key)
        {
            if (hotkey == key) return;
            hotkey = key;
            keyLabel.enabled = key > 0;
            if (key > 0) keyLabel.SetText("{0}", key);
        }

        public void SetHeld(bool value)
        {
            if (held == value) return;
            held = value;
            UpdateFrame();
        }

        public void SetHovered(bool value)
        {
            if (hovered == value) return;
            hovered = value;
            UpdateFrame();
        }

        public void SetDimmed(bool dimmed)
        {
            if (group != null) group.alpha = dimmed ? 0.3f : 1f;
        }

        public void SetGhost()
        {
            group.blocksRaycasts = false;
            group.interactable = false;
            background.raycastTarget = false;
        }

        void UpdateFrame()
        {
            if (frame == null) return;
            bool show = held || hovered;
            frame.enabled = show;
            if (show) frame.color = held ? UiTheme.accent : new Color(1f, 1f, 1f, 0.55f);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (screen != null) screen.OnItemEnter(this, eventData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (screen != null) screen.OnItemExit(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (screen != null) screen.OnItemClick(this, eventData);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (screen != null) screen.OnItemBeginDrag(this, eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (screen != null) screen.OnItemDrag(eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (screen != null) screen.OnItemEndDrag(eventData);
        }

        void OnEnable() => WeaponIcons.drawn += OnIconDrawn;

        void OnIconDrawn(ushort item, uint extra)
        {
            if (hasDrawn && stack.item == item && OverCrystal.Canonical(stack.extra) == extra) Redraw(drawnSize);
        }

        void OnDisable()
        {
            WeaponIcons.drawn -= OnIconDrawn;
            if (hovered && screen != null) screen.OnItemExit(this);
            hovered = false;
            UpdateFrame();
        }
    }
}
