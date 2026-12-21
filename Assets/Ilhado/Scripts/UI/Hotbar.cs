using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class Hotbar : MonoBehaviour, IHudElement
    {
        public float slotSize = 64f;
        public float spacing = 6f;
        public float bottom = 24f;
        public float raise = 6f;
        public float nameTime = 1.8f;

        class Slot
        {
            public RectTransform rect;
            public Image background;
            public Image frame;
            public Image icon;
            public TextMeshProUGUI key;
            public TextMeshProUGUI fallback;
            public TextMeshProUGUI amount;
            public Image rarity;
            public ushort item;
            public int shownAmount = int.MinValue;
            public float lift;
        }

        Hud hud;
        RectTransform bar;
        Slot[] slots;
        TextMeshProUGUI heldName;
        CanvasGroup heldGroup;
        PlayerAgent boundPlayer;
        PlayerInventory boundInventory;
        int selected = -1;
        float nameTimer;
        bool dirty = true;
        int displayedVersion = -1;

        public void Build(Hud owner)
        {
            hud = owner;
            int count = GameInput.hotbarCount;
            float total = count * slotSize + (count - 1) * spacing;
            bar = UiKit.CreateRect("Bar", transform);
            UiKit.Place(bar, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, bottom), new Vector2(total, slotSize + raise));
            slots = new Slot[count];
            for (int i = 0; i < count; i++) slots[i] = CreateSlot(i, total);
            heldName = UiCoreStyle.Line(UiCoreStyle.Text(transform, "HeldName", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center));
            heldName.fontStyle = FontStyles.Bold;
            UiKit.Place(heldName.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, bottom + slotSize + raise + 46f), new Vector2(600f, 30f));
            heldGroup = heldName.gameObject.AddComponent<CanvasGroup>();
            heldGroup.alpha = 0f;
            GameEvents.localInventoryChanged += MarkDirty;
        }

        void OnDestroy()
        {
            GameEvents.localInventoryChanged -= MarkDirty;
        }

        void MarkDirty()
        {
            dirty = true;
        }

        Slot CreateSlot(int index, float total)
        {
            var slot = new Slot();
            slot.rect = UiKit.CreateRect("Slot" + (index + 1), bar);
            UiKit.Place(slot.rect, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(index * (slotSize + spacing), 0f), new Vector2(slotSize, slotSize));
            slot.background = UiKit.Panel(slot.rect, "Background", UiTheme.slot, false);
            UiKit.Stretch(slot.background.rectTransform);
            slot.frame = UiKit.Panel(slot.rect, "Frame", Color.clear, false);
            UiKit.Stretch(slot.frame.rectTransform);
            UiKit.Outline(slot.frame.rectTransform, UiTheme.border);
            slot.icon = UiKit.Icon(slot.rect, "Icon", null);
            UiKit.Stretch(slot.icon.rectTransform, 6f, 6f, 6f, 6f);
            slot.icon.enabled = false;
            slot.fallback = UiKit.Label(slot.rect, "Initials", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Center);
            slot.fallback.fontStyle = FontStyles.Bold;
            UiKit.Stretch(slot.fallback.rectTransform, 4f, 4f, 4f, 4f);
            slot.rarity = UiKit.Panel(slot.rect, "Rarity", Color.white, false);
            RectTransform rarityRect = slot.rarity.rectTransform;
            rarityRect.anchorMin = new Vector2(0f, 0f);
            rarityRect.anchorMax = new Vector2(1f, 0f);
            rarityRect.pivot = new Vector2(0.5f, 0f);
            rarityRect.anchoredPosition = new Vector2(0f, 2f);
            rarityRect.sizeDelta = new Vector2(-4f, 3f);
            slot.rarity.enabled = false;
            TextMeshProUGUI key = UiCoreStyle.OutlinedText(slot.rect, "Key", (index + 1).ToString(), UiTheme.tinySize + 1f, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            slot.key = key;
            UiKit.Stretch(key.rectTransform, 5f, 4f, 3f, 4f);
            slot.amount = UiCoreStyle.OutlinedText(slot.rect, "Amount", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.BottomRight);
            slot.amount.fontStyle = FontStyles.Bold;
            UiKit.Stretch(slot.amount.rectTransform, 4f, 5f, 4f, 4f);
            return slot;
        }

        void Update()
        {
            if (hud == null || !hud.isVisible) return;
            PlayerAgent player = Game.localPlayer;
            PlayerInventory inventory = player != null ? player.inventory : null;
            if (player != boundPlayer || inventory != boundInventory)
            {
                boundPlayer = player;
                boundInventory = inventory;
                dirty = true;
                selected = -2;
            }
            if (inventory == null) return;
            if (displayedVersion != GameInput.bindingsVersion)
            {
                displayedVersion = GameInput.bindingsVersion;
                for (int i = 0; i < slots.Length; i++) slots[i].key.text = GameInput.KeyLabel(GameButton.Hotbar1 + i);
            }
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            int current = inventory.heldSlot.Value - 1;
            if (current != selected)
            {
                bool first = selected == -2;
                selected = current;
                dirty = true;
                if (!first) ShowHeldName(inventory, current);
            }
            if (dirty)
            {
                dirty = false;
                Refresh(player, inventory);
            }
            else
            {
                RefreshHeldAmmo(player);
            }
            Animate(dt);
        }

        void Refresh(PlayerAgent player, PlayerInventory inventory)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                Slot slot = slots[i];
                ItemStack stack = StackFor(inventory, i);
                ItemDefinition definition = ItemOf(stack.item);
                if (stack.item != slot.item)
                {
                    slot.item = stack.item;
                    slot.shownAmount = int.MaxValue;
                    ApplyVisual(slot, definition);
                }
                int amount = AmountFor(player, inventory, i, stack, definition);
                SetAmount(slot, amount, definition);
                bool missing = i >= 2 && stack.item != 0 && amount <= 0;
                Color iconColor = missing ? new Color(1f, 1f, 1f, 0.3f) : Color.white;
                if (slot.icon.color != iconColor) slot.icon.color = iconColor;
            }
        }

        void RefreshHeldAmmo(PlayerAgent player)
        {
            if (selected < 0 || selected > 1 || selected >= slots.Length) return;
            Slot slot = slots[selected];
            ItemDefinition definition = ItemOf(slot.item);
            if (definition == null || definition.weapon == null || !definition.weapon.usesAmmo) return;
            WeaponController weapon = player.weapon;
            if (weapon == null || weapon.heldItem != definition) return;
            SetAmount(slot, weapon.ammoInMagazine, definition);
        }

        static ItemStack StackFor(PlayerInventory inventory, int index)
        {
            InventoryModel model = inventory.model;
            if (index <= 1)
            {
                if (model == null || model.equipment == null) return ItemStack.empty;
                int slot = index == 0 ? (int)EquipSlot.Primary : (int)EquipSlot.Secondary;
                return slot < model.equipment.Length ? model.equipment[slot] : ItemStack.empty;
            }
            ushort[] bindings = inventory.hotbar;
            if (bindings == null || index >= bindings.Length || bindings[index] == 0) return ItemStack.empty;
            return new ItemStack(bindings[index], 1);
        }

        static int AmountFor(PlayerAgent player, PlayerInventory inventory, int index, ItemStack stack, ItemDefinition definition)
        {
            if (stack.item == 0 || definition == null) return int.MinValue;
            if (index <= 1)
            {
                if (definition.weapon != null && definition.weapon.usesAmmo)
                {
                    WeaponController weapon = player.weapon;
                    if (weapon != null && weapon.heldItem == definition && inventory.heldSlot.Value == index + 1) return weapon.ammoInMagazine;
                    return stack.data;
                }
                return stack.amount > 1 ? stack.amount : int.MinValue;
            }
            InventoryModel model = inventory.model;
            return model != null ? model.Count(stack.item) : 0;
        }

        static ItemDefinition ItemOf(ushort item) => Game.items != null ? Game.items.Get(item) : null;

        void ApplyVisual(Slot slot, ItemDefinition definition)
        {
            Sprite sprite = definition != null ? definition.icon : null;
            slot.icon.sprite = sprite;
            slot.icon.enabled = sprite != null;
            string initials = definition != null && sprite == null ? Initials(definition.displayName) : string.Empty;
            if (slot.fallback.text != initials) slot.fallback.text = initials;
            bool showRarity = definition != null && definition.rarity != Rarity.Common;
            slot.rarity.enabled = showRarity;
            if (showRarity) slot.rarity.color = ItemRules.RarityColor(definition.rarity);
        }

        void SetAmount(Slot slot, int amount, ItemDefinition definition)
        {
            if (amount == slot.shownAmount) return;
            slot.shownAmount = amount;
            if (amount == int.MinValue)
            {
                slot.amount.text = string.Empty;
                return;
            }
            bool gun = definition != null && definition.weapon != null && definition.weapon.isGun;
            slot.amount.color = gun && amount <= 0 ? UiTheme.bad : UiTheme.text;
            slot.amount.SetText("{0}", amount);
        }

        void ShowHeldName(PlayerInventory inventory, int index)
        {
            if (index < 0 || index >= slots.Length)
            {
                nameTimer = 0f;
                return;
            }
            ItemDefinition definition = ItemOf(StackFor(inventory, index).item);
            if (definition == null)
            {
                nameTimer = 0f;
                return;
            }
            heldName.text = definition.displayName;
            heldName.color = definition.rarity == Rarity.Common ? UiTheme.text : ItemRules.RarityColor(definition.rarity);
            nameTimer = nameTime;
        }

        void Animate(float dt)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                Slot slot = slots[i];
                float target = i == selected ? 1f : 0f;
                if (Mathf.Approximately(slot.lift, target)) continue;
                slot.lift = Mathf.MoveTowards(slot.lift, target, dt * 9f);
                float eased = slot.lift * slot.lift * (3f - 2f * slot.lift);
                slot.rect.anchoredPosition = new Vector2(i * (slotSize + spacing), raise * eased);
                slot.background.color = Color.Lerp(UiTheme.slot, UiTheme.slotHover, eased);
                slot.frame.color = Color.Lerp(Color.clear, new Color(UiTheme.accent.r, UiTheme.accent.g, UiTheme.accent.b, 0.16f), eased);
                SetOutlineColor(slot.frame.rectTransform, Color.Lerp(UiTheme.border, UiTheme.accent, eased));
            }
            if (nameTimer > 0f) nameTimer -= dt;
            float alpha = Mathf.Clamp01(nameTimer / 0.4f);
            if (!Mathf.Approximately(heldGroup.alpha, alpha)) heldGroup.alpha = alpha;
        }

        static void SetOutlineColor(RectTransform frame, Color color)
        {
            for (int i = 0; i < frame.childCount; i++)
            {
                if (frame.GetChild(i).TryGetComponent(out Image edge)) edge.color = color;
            }
        }

        static string Initials(string name)
        {
            if (string.IsNullOrEmpty(name)) return "?";
            return name.Length <= 2 ? name.ToUpperInvariant() : name.Substring(0, 2).ToUpperInvariant();
        }
    }
}
