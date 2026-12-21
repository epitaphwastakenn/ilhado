using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class EquipmentView : MonoBehaviour
    {
        public const float width = 560f;

        const float slotSize = 88f;
        const float slotStep = 112f;
        const float hotbarSize = 68f;
        const float edge = 16f;

        readonly InventorySlot[] slots = new InventorySlot[13];
        readonly InventorySlot[] hotbar = new InventorySlot[10];
        InventoryScreen screen;
        RectTransform body;
        TextMeshProUGUI nameLabel;
        TextMeshProUGUI armorValue;
        TextMeshProUGUI armorDetail;
        MenuPreview preview;
        RawImage portrait;

        public static EquipmentView Create(RectTransform column, InventoryScreen owner)
        {
            var view = column.gameObject.AddComponent<EquipmentView>();
            view.screen = owner;
            view.Build(column);
            return view;
        }

        void Build(RectTransform column)
        {
            TextMeshProUGUI header = InventoryUi.Header(column, "Personagem");
            nameLabel = InventoryUi.HeaderNote((RectTransform)header.transform.parent, "", UiTheme.textDim);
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
            TextMeshProUGUI armorTitle = UiKit.Label(armorBox.rectTransform, "Titulo", "Proteção", UiTheme.tinySize + 1f, UiTheme.textDim, TextAlignmentOptions.Top);
            UiKit.Stretch(armorTitle.rectTransform, 2f, 2f, 7f, 0f);
            armorValue = UiKit.Label(armorBox.rectTransform, "Valor", "0%", UiTheme.headerSize, UiTheme.armor, TextAlignmentOptions.Center);
            armorValue.fontStyle = FontStyles.Bold;
            UiKit.Stretch(armorValue.rectTransform, 2f, 2f, 10f, 4f);
            armorDetail = UiKit.Label(armorBox.rectTransform, "Detalhe", "", UiTheme.tinySize + 1f, UiTheme.textDim, TextAlignmentOptions.Bottom);
            UiKit.Stretch(armorDetail.rectTransform, 2f, 2f, 0f, 5f);
            float inner = width - edge * 2f;
            float weaponWidth = (inner - 14f) * 0.5f;
            InventoryUi.SectionLabel(body, "Armas", new Vector2(edge, -466f), inner);
            AddEquip(EquipSlot.Primary, edge, 488f, new Vector2(weaponWidth, 104f));
            AddEquip(EquipSlot.Secondary, edge + weaponWidth + 14f, 488f, new Vector2(weaponWidth, 104f));
            InventoryUi.SectionLabel(body, "Melhorias e relíquia", new Vector2(edge, -622f), inner);
            float modStep = (inner - slotSize) / 3f;
            AddEquip(EquipSlot.Mod1, edge, 644f);
            AddEquip(EquipSlot.Mod2, edge + modStep, 644f);
            AddEquip(EquipSlot.Mod3, edge + modStep * 2f, 644f);
            AddEquip(EquipSlot.Relic, right, 644f);
            InventoryUi.SectionLabel(body, "Atalhos", new Vector2(edge, -764f), inner);
            float keyStep = (inner - hotbarSize) / (InventoryRules.lastBindableKey - InventoryRules.firstBindableKey);
            for (int key = InventoryRules.firstBindableKey; key <= InventoryRules.lastBindableKey; key++)
            {
                float x = edge + (key - InventoryRules.firstBindableKey) * keyStep;
                hotbar[key] = InventorySlot.CreateHotbar(body, screen, key, new Vector2(x, -786f), new Vector2(hotbarSize, hotbarSize));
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
            UiKit.Place(frame, new Vector2(.5f, 1f), new Vector2(.5f, 1f), new Vector2(0, -14), new Vector2(width - (edge + slotSize + 14f) * 2f, 424f));
            InventoryUi.Frame(frame, UiTheme.border, 1f);
            var image = UiKit.CreateRect("Modelo", frame);
            UiKit.Stretch(image, 0, 0, 0, 22);
            portrait = image.gameObject.AddComponent<RawImage>();
            image.gameObject.AddComponent<MenuDragArea>().dragged += dx => preview?.Drag(dx);
            var hint = UiKit.Label(frame, "Girar", "Arraste para girar", UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Bottom);
            UiKit.Stretch(hint.rectTransform, 0, 0, 0, 6);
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
            preview.model.SetClothing(EquipSlot.Relic, equipment[(int)EquipSlot.Relic].definition);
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

        public InventorySlot SlotFor(EquipSlot slot) => slots[(int)slot];

        public void Render(ItemStack[] equipment, int[] bindings, PlayerInventory inventory)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null) slots[i].Bind(i < equipment.Length ? equipment[i] : ItemStack.empty);
            }
            CaptionWeapon(EquipSlot.Primary, 1, inventory);
            CaptionWeapon(EquipSlot.Secondary, 2, inventory);
            int heldKey = InventoryBridge.HeldKey(inventory);
            for (int key = InventoryRules.firstBindableKey; key <= InventoryRules.lastBindableKey; key++)
            {
                ushort item = key < bindings.Length ? (ushort)bindings[key] : (ushort)0;
                hotbar[key].BindHotkey(item, InventoryBridge.Count(inventory, item), heldKey == key);
            }
            PlayerAgent player = Game.localPlayer;
            InventoryUi.SetText(nameLabel, player != null ? player.displayName : "");
            PaintArmor(equipment);
            ShowModel(equipment);
        }

        void CaptionWeapon(EquipSlot slot, int key, PlayerInventory inventory)
        {
            InventorySlot target = slots[(int)slot];
            ItemDefinition definition = target.stack.definition;
            if (definition == null)
            {
                target.SetCaption(target.caption + " (tecla " + key + ")", UiTheme.textDim);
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

        void PaintArmor(ItemStack[] equipment)
        {
            float armor = 0f;
            int pieces = 0;
            for (int i = 0; i < InventoryRules.clothingSlots.Length; i++)
            {
                int index = (int)InventoryRules.clothingSlots[i];
                ItemDefinition definition = index < equipment.Length ? equipment[index].definition : null;
                if (definition == null) continue;
                pieces++;
                armor += Mathf.Max(0f, definition.armor);
            }
            InventoryUi.SetText(armorValue, Mathf.RoundToInt(armor) + "%");
            InventoryUi.SetText(armorDetail, pieces == 0 ? "pelado!" : pieces == 1 ? "1 peça" : pieces + " peças");
            armorValue.color = armor > 0f ? UiTheme.armor : UiTheme.textDim;
        }
    }
}
