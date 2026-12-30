using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class EquipmentView : MonoBehaviour
    {
        public const float width = 560f;

        const float slotSize = 88f;
        const float slotStep = 119f;
        const float hotbarSize = 68f;
        const float edge = 16f;
        const float portraitHeight = 445f;

        readonly InventorySlot[] slots = new InventorySlot[13];
        readonly InventorySlot[] hotbar = new InventorySlot[10];
        InventoryScreen screen;
        RectTransform body;
        TextMeshProUGUI armorValue;
        TextMeshProUGUI armorLimit;
        InventoryHover armorHover;
        PlayerVitals wearer;
        float clothingArmor;
        float paintedArmor = -1f;
        MenuPreview preview;
        RawImage portrait;
        CosmeticsPanel cosmetics;

        public CosmeticsPanel cosmeticsPanel => cosmetics;
        public MenuPreview portraitPreview => preview;

        public static EquipmentView Create(RectTransform column, InventoryScreen owner)
        {
            var view = column.gameObject.AddComponent<EquipmentView>();
            view.screen = owner;
            view.Build(column);
            return view;
        }

        void Build(RectTransform column)
        {
            InventoryUi.Header(column, "Personagem");
            body = UiKit.CreateRect("Corpo", column);
            UiKit.Stretch(body, 0f, 0f, InventoryUi.headerHeight, 0f);
            BuildPortrait();
            float right = width - edge - slotSize;
            AddEquip(EquipSlot.Hat, edge, 14f);
            AddEquip(EquipSlot.Shirt, edge, 14f + slotStep);
            AddEquip(EquipSlot.Vest, edge, 14f + slotStep * 2f);
            AddEquip(EquipSlot.Pants, edge, 14f + slotStep * 3f);
            AddEquip(EquipSlot.Glasses, right, 14f);
            AddEquip(EquipSlot.Mask, right, 14f + slotStep);
            AddEquip(EquipSlot.Backpack, right, 14f + slotStep * 2f);
            Image armorBox = UiKit.Panel(body, "Protecao", new Color(0f, 0f, 0f, 0.25f), false);
            UiKit.Place(armorBox.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(right, -14f - slotStep * 3f), new Vector2(slotSize, slotSize));
            InventoryUi.Frame(armorBox.rectTransform, UiTheme.border, 1f);
            TextMeshProUGUI armorTitle = UiKit.Label(armorBox.rectTransform, "Titulo", "Proteção", UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Top);
            UiKit.Stretch(armorTitle.rectTransform, 2f, 2f, 7f, 0f);
            armorValue = UiKit.Label(armorBox.rectTransform, "Valor", "0%", UiTheme.headerSize, UiTheme.armor, TextAlignmentOptions.Center);
            armorValue.fontStyle = FontStyles.Bold;
            UiKit.Stretch(armorValue.rectTransform, 2f, 2f, 20f, 0f);
            armorLimit = UiKit.Label(armorBox.rectTransform, "Limite", "máximo", UiTheme.tinySize, UiTheme.accent, TextAlignmentOptions.Bottom);
            UiKit.Stretch(armorLimit.rectTransform, 2f, 2f, 0f, 6f);
            armorLimit.gameObject.SetActive(false);
            armorBox.raycastTarget = true;
            armorHover = InventoryHover.Attach(armorBox.gameObject, 0);
            armorHover.entered = (source, eventData) => screen.ShowTip(source, ArmorTip(), UiTheme.armor, eventData.position);
            armorHover.exited = source => screen.HideTooltip(source);
            float inner = width - edge * 2f;
            float weaponWidth = (inner - 14f) * 0.5f;
            InventoryUi.SectionLabel(body, "Armas", new Vector2(edge, -492f), inner);
            AddEquip(EquipSlot.Primary, edge, 514f, new Vector2(weaponWidth, 104f));
            AddEquip(EquipSlot.Secondary, edge + weaponWidth + 14f, 514f, new Vector2(weaponWidth, 104f));
            InventoryUi.SectionLabel(body, "Melhorias e relíquia", new Vector2(edge, -650f), inner);
            float modStep = (inner - slotSize) / 3f;
            AddEquip(EquipSlot.Mod1, edge, 672f);
            AddEquip(EquipSlot.Mod2, edge + modStep, 672f);
            AddEquip(EquipSlot.Mod3, edge + modStep * 2f, 672f);
            AddEquip(EquipSlot.Relic, right, 672f);
            InventoryUi.SectionLabel(body, "Atalhos", new Vector2(edge, -793f), inner);
            float keyStep = (inner - hotbarSize) / (InventoryRules.lastBindableKey - InventoryRules.firstBindableKey);
            for (int key = InventoryRules.firstBindableKey; key <= InventoryRules.lastBindableKey; key++)
            {
                float x = edge + (key - InventoryRules.firstBindableKey) * keyStep;
                hotbar[key] = InventorySlot.CreateHotbar(body, screen, key, new Vector2(x, -815f), new Vector2(hotbarSize, hotbarSize));
            }
        }

        void AddEquip(EquipSlot slot, float x, float y)
        {
            AddEquip(slot, x, y, new Vector2(slotSize, slotSize));
        }

        void AddEquip(EquipSlot slot, float x, float y, Vector2 size)
        {
            slots[(int)slot] = InventorySlot.CreateEquipment(body, screen, slot, new Vector2(x, -y), size);
        }

        void BuildPortrait()
        {
            var frame = UiKit.Panel(body, "Personagem", new Color(.185f, .219f, .254f, .72f), false).rectTransform;
            UiKit.Place(frame, new Vector2(.5f, 1f), new Vector2(.5f, 1f), new Vector2(0, -14), new Vector2(width - (edge + slotSize + 14f) * 2f, portraitHeight));
            InventoryUi.Frame(frame, UiTheme.border, 1f);
            var image = UiKit.CreateRect("Modelo", frame);
            portrait = image.gameObject.AddComponent<RawImage>();
            image.gameObject.AddComponent<MenuDragArea>().dragged += dx => preview?.Drag(dx);
            BuildSetBadge(frame);
            cosmetics = CosmeticsPanel.Create(frame);
            cosmetics.changed += RefreshPortrait;
            cosmetics.resized += FitPortrait;
            FitPortrait();
        }

        void FitPortrait()
        {
            const float frameWidth = width - (edge + slotSize + 14f) * 2f;
            float room = portraitHeight - cosmetics.height;
            UiKit.Place(portrait.rectTransform, new Vector2(.5f, 1f), new Vector2(.5f, 1f), Vector2.zero, new Vector2(frameWidth * room / portraitHeight, room));
        }

        void RefreshPortrait()
        {
            if (preview != null && preview.target != null) preview.Apply(InventoryBridge.LocalProfile());
        }

        void ShowModel(ItemStack[] equipment)
        {
            if (!isActiveAndEnabled || screen.root.headless || screen.root.previewPrefab == null) return;
            if (preview == null)
            {
                preview = MenuPreview.Create(screen.root.previewPrefab, null, true);
                Rect frame = portrait.rectTransform.rect;
                preview.textureHeight = 804;
                preview.textureWidth = Mathf.RoundToInt(804f * frame.width / Mathf.Max(1f, frame.height));
            }
            if (preview.target == null) preview.Activate();
            portrait.texture = preview.target;
            preview.Apply(InventoryBridge.LocalProfile());
            foreach (EquipSlot slot in InventoryRules.clothingSlots)
                preview.model.SetClothing(slot, equipment[(int)slot].definition);
        }

        void OnDisable()
        {
            if (preview == null) return;
            portrait.texture = null;
            preview.Deactivate();
        }

        void OnDestroy()
        {
            if (preview != null) Destroy(preview.gameObject);
        }

        public string armorText => armorValue.text + (armorLimit.gameObject.activeSelf ? " " + armorLimit.text : string.Empty);

        public void HoverArmor() => screen.ShowTip(armorHover, ArmorTip(), UiTheme.armor, RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera(body), armorValue.rectTransform.position));

        public InventorySlot SlotFor(EquipSlot slot) => slots[(int)slot];

        public void Render(ItemStack[] equipment, int[] bindings, PlayerInventory inventory)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null) slots[i].Bind(i < equipment.Length ? equipment[i] : ItemStack.empty);
            }
            CaptionWeapon(EquipSlot.Primary, inventory);
            CaptionWeapon(EquipSlot.Secondary, inventory);
            int heldKey = InventoryBridge.HeldKey(inventory);
            for (int key = InventoryRules.firstBindableKey; key <= InventoryRules.lastBindableKey; key++)
            {
                ushort item = key < bindings.Length ? (ushort)bindings[key] : (ushort)0;
                hotbar[key].BindHotkey(item, InventoryBridge.Count(inventory, item), heldKey == key);
            }
            SumClothes(equipment);
            ShowSet(equipment);
            wearer = inventory != null ? inventory.GetComponent<PlayerVitals>() : null;
            paintedArmor = -1f;
            PaintArmor();
            ShowModel(equipment);
        }

        void CaptionWeapon(EquipSlot slot, PlayerInventory inventory)
        {
            InventorySlot target = slots[(int)slot];
            ItemDefinition definition = target.stack.definition;
            if (definition == null)
            {
                target.SetCaption(target.caption, UiTheme.textDim);
                return;
            }
            string text = definition.displayName;
            if (InventoryRules.IsGun(definition) && definition.weapon.ammoItem != null)
            {
                int reserve = InventoryBridge.Count(inventory, InventoryBridge.ItemIndex(definition.weapon.ammoItem));
                text += "  <color=" + InventoryUi.Hex(reserve > 0 ? UiTheme.accent : UiTheme.bad) + ">" + reserve + " na reserva</color>";
            }
            target.SetCaption(text, UiTheme.text);
        }

        public void Decorate()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null && slots[i].view.gameObject.activeSelf) screen.DecorateView(slots[i].view);
            }
        }

        public void ClearDropStates()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null) slots[i].SetDropState(0);
            }
            for (int i = 0; i < hotbar.Length; i++)
            {
                if (hotbar[i] != null) hotbar[i].SetDropState(0);
            }
        }

        void Update() => PaintArmor();

        void SumClothes(ItemStack[] equipment)
        {
            clothingArmor = 0f;
            for (int i = 0; i < InventoryRules.clothingSlots.Length; i++)
            {
                int index = (int)InventoryRules.clothingSlots[i];
                ItemDefinition definition = index < equipment.Length ? equipment[index].definition : null;
                if (definition == null) continue;
                clothingArmor += Mathf.Max(0f, definition.armor);
            }
        }

        void PaintArmor()
        {
            float total = wearer != null ? wearer.armorTotal : clothingArmor;
            if (Mathf.Approximately(total, paintedArmor)) return;
            paintedArmor = total;
            float armor = wearer != null ? wearer.shownArmor : total;
            InventoryUi.SetText(armorValue, Mathf.RoundToInt(armor) + "%");
            armorValue.color = armor > 0f ? UiTheme.armor : UiTheme.textDim;
            bool capped = wearer != null && total >= wearer.armorCap - 0.01f;
            armorLimit.gameObject.SetActive(capped);
            UiKit.Stretch(armorValue.rectTransform, 2f, 2f, 20f, capped ? 16f : 0f);
        }

        public string ArmorTip()
        {
            string dim = "<color=" + InventoryUi.Hex(UiTheme.textDim) + ">";
            float total = wearer != null ? wearer.armorTotal : clothingArmor;
            float limit = wearer != null ? wearer.armorCap : 100f;
            string text = "<b>Proteção: " + Mathf.RoundToInt(Mathf.Min(total, limit)) + "%</b>\n" + dim + "Roupas</color> " + InventoryUi.Number(clothingArmor) + "%";
            if (total > clothingArmor + 0.01f) text += "\n" + dim + "Relíquia e efeitos</color> " + InventoryUi.Number(total - clothingArmor) + "%";
            if (total > limit + 0.01f) text += "\n" + dim + "Soma</color> " + InventoryUi.Number(total) + "%" + dim + ", mas só " + InventoryUi.Number(limit) + "% contam</color>";
            text += "\n" + dim + (total >= limit - 0.01f ? "Você está no máximo de " + InventoryUi.Number(limit) + "%. Mais roupa com proteção não diminui mais o dano." : "Reduz o dano de tiros, golpes, explosões, fogo, gelo, chefes e veículos. O máximo é " + InventoryUi.Number(limit) + "%.") + "</color>";
            return text;
        }
    }
}
