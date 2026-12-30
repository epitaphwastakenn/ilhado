using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class AttachmentScreen : UiScreen
    {
        const float gunWidth = 268f;
        const float partWidth = 404f;
        const float stageHeight = 470f;
        const float gunHeight = 84f;
        const float partHeight = 92f;
        const float cardWidth = 246f;
        const float cardHeight = 72f;
        const float gap = 14f;
        const float reachInterval = 0.25f;
        const float fullBar = 0.7f;

        static readonly Vector2Int pictureSize = new Vector2Int(1240, 760);
        static readonly Vector2 windowSize = new Vector2(1500f, 850f);
        static readonly string[] slotNames = { "Mira", "Ponta do cano", "Embaixo do cano", "Lateral" };

        struct Carried
        {
            public ItemLocation at;
            public ItemStack stack;
        }

        sealed class GunRow
        {
            public UiListButton view;
            public Image picture;
        }

        sealed class SlotCard
        {
            public Button button;
            public RectTransform rect;
            public Image stripe;
            public InventoryUi.ItemIcon icon;
            public TextMeshProUGUI title;
            public TextMeshProUGUI name;
            public Button remove;
        }

        sealed class PartRow
        {
            public Image back;
            public RectTransform rect;
            public CanvasGroup group;
            public InventoryUi.ItemIcon icon;
            public TextMeshProUGUI title;
            public TextMeshProUGUI effect;
            public TextMeshProUGUI state;
            public AttachmentDrag drag;
            public AttachmentInfo info;
            public ItemDefinition item;
            public int owned;
            public bool installed;
        }

        sealed class TraitRow
        {
            public TextMeshProUGUI value;
            public Image bar;
            public RectTransform track;
        }

        readonly List<Carried> guns = new List<Carried>();
        readonly List<GunRow> gunRows = new List<GunRow>();
        readonly List<PartRow> partRows = new List<PartRow>();
        readonly SlotCard[] cards = new SlotCard[Attachments.slotCount];
        readonly TraitRow[] traits = new TraitRow[AttachmentStats.count];
        CraftingStation station;
        RectTransform window;
        RectTransform gunList;
        RectTransform partList;
        RectTransform stage;
        RawImage picture;
        TextMeshProUGUI gunName;
        TextMeshProUGUI partTitle;
        TextMeshProUGUI empty;
        TextMeshProUGUI verdict;
        ScrollRect partScroll;
        ScrollRect gunScroll;
        Image dropGlow;
        Image ghost;
        AttachmentPreview preview;
        PartRow hovered;
        PartRow dragged;
        AttachSlot slot;
        int chosen;
        float nextReach;
        bool dirty;

        public int gunCount => guns.Count;
        public AttachSlot shownSlot => slot;
        public ItemStack shownGun => chosen < guns.Count ? guns[chosen].stack : ItemStack.empty;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, UiTheme.overlay);
            window = UiCoreStyle.Window(rect, "Window", "Bancada de armas", windowSize, out RectTransform body, out TextMeshProUGUI title);
            var header = (RectTransform)title.transform.parent;
            UiCoreStyle.CloseButton(header, Close);
            Button craft = UiCoreStyle.Button(header, "Fabricar", "Fabricar na bancada", OpenCrafting, UiTheme.smallSize);
            UiCoreStyle.Paint(craft, UiTheme.row, UiTheme.buttonHover);
            UiKit.Place((RectTransform)craft.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-62f, 1f), new Vector2(230f, 38f));
            BuildGuns(body);
            BuildStage(body);
            BuildParts(body);
            ghost = UiKit.Icon(rect, "Arrastando", null);
            ghost.raycastTarget = false;
            ghost.rectTransform.sizeDelta = new Vector2(120f, 120f);
            ghost.preserveAspect = true;
            ghost.enabled = false;
        }

        void BuildGuns(RectTransform body)
        {
            RectTransform column = Column(body, "Armas", 0f, gunWidth, "Suas armas", out _);
            gunScroll = UiCoreStyle.ScrollArea(column, "Lista", out gunList);
            UiKit.Stretch((RectTransform)gunScroll.transform, 6f, 2f, 40f, 6f);
        }

        void BuildParts(RectTransform body)
        {
            RectTransform column = Column(body, "Pecas", windowSize.x - UiTheme.gapLarge * 2f - partWidth, partWidth, "Peças", out partTitle);
            partScroll = UiCoreStyle.ScrollArea(column, "Lista", out partList);
            UiKit.Stretch((RectTransform)partScroll.transform, 6f, 2f, 40f, 6f);
            empty = UiKit.Label(column, "Vazio", string.Empty, UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Stretch(empty.rectTransform, 28f, 28f, 80f, 80f);
        }

        RectTransform Column(RectTransform body, string name, float left, float width, string title, out TextMeshProUGUI label)
        {
            Image back = UiKit.Panel(body, name, UiTheme.panelInset, false);
            RectTransform column = back.rectTransform;
            column.anchorMin = Vector2.zero;
            column.anchorMax = new Vector2(0f, 1f);
            column.pivot = new Vector2(0f, 0.5f);
            column.anchoredPosition = new Vector2(left, 0f);
            column.sizeDelta = new Vector2(width, 0f);
            label = UiCoreStyle.SectionText(column, "Titulo", title);
            UiKit.Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -8f), new Vector2(width - 28f, 28f));
            return column;
        }

        void BuildStage(RectTransform body)
        {
            float width = windowSize.x - UiTheme.gapLarge * 2f - gunWidth - partWidth - gap * 2f;
            Image back = UiKit.Panel(body, "Palco", new Color(0.17f, 0.2f, 0.245f, 1f));
            stage = back.rectTransform;
            UiKit.Place(stage, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(gunWidth + gap, 0f), new Vector2(width, stageHeight));
            Image light = UiKit.Panel(stage, "Luz", new Color(0f, 0f, 0f, 0.42f), false);
            light.sprite = UiCoreStyle.radialSprite;
            UiKit.Stretch(light.rectTransform);
            light.rectTransform.SetAsFirstSibling();
            var frame = UiKit.CreateRect("Arma3D", stage);
            UiKit.Stretch(frame);
            picture = frame.gameObject.AddComponent<RawImage>();
            picture.raycastTarget = false;
            dropGlow = UiKit.Panel(stage, "Solte", InventoryUi.WithAlpha(UiTheme.good, 0.12f), false);
            UiKit.Stretch(dropGlow.rectTransform);
            dropGlow.enabled = false;
            gunName = UiCoreStyle.Line(UiKit.Label(stage, "Nome", string.Empty, UiTheme.headerSize, UiTheme.text, TextAlignmentOptions.Top));
            gunName.fontStyle = FontStyles.Bold;
            gunName.enableAutoSizing = true;
            gunName.fontSizeMin = 12f;
            gunName.fontSizeMax = UiTheme.headerSize;
            UiKit.Place(gunName.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 6f), new Vector2(width - 544f, 38f));
            AttachmentDrag spin = stage.gameObject.AddComponent<AttachmentDrag>();
            spin.moved = data => preview?.Drag(data.delta / Mathf.Max(0.01f, picture.canvas.scaleFactor));
            Card(AttachSlot.Muzzle, new Vector2(0f, 1f), new Vector2(14f, -14f));
            Card(AttachSlot.Sight, new Vector2(1f, 1f), new Vector2(-14f, -14f));
            Card(AttachSlot.Under, new Vector2(0f, 0f), new Vector2(14f, 14f));
            Card(AttachSlot.Side, new Vector2(1f, 0f), new Vector2(-14f, 14f));
            BuildCrystal();
            BuildTraits(body, width);
        }

        void Card(AttachSlot kind, Vector2 corner, Vector2 offset)
        {
            var card = new SlotCard();
            card.button = UiKit.Button(stage, "Encaixe" + kind, string.Empty, () => PickSlot(kind));
            card.rect = (RectTransform)card.button.transform;
            UiKit.Place(card.rect, corner, corner, offset, new Vector2(cardWidth, cardHeight));
            UiKit.Outline(card.rect, UiTheme.border);
            card.stripe = UiKit.Panel(card.rect, "Faixa", UiTheme.accent, false);
            UiCoreStyle.LeftStripe(card.stripe.rectTransform, 4f);
            card.icon = InventoryUi.ItemIcon.Create(card.rect, "Icone", 52f);
            UiKit.Place(card.icon.rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(52f, 52f));
            card.title = UiCoreStyle.Line(UiKit.Label(card.rect, "Titulo", slotNames[(int)kind], UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Left));
            UiKit.Place(card.title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(74f, -9f), new Vector2(140f, 20f));
            card.name = UiKit.Label(card.rect, "Peca", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.TopLeft);
            card.name.fontStyle = FontStyles.Bold;
            card.name.enableAutoSizing = true;
            card.name.fontSizeMin = 13f;
            card.name.fontSizeMax = UiTheme.smallSize;
            UiKit.Place(card.name.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(74f, -28f), new Vector2(134f, 38f));
            card.remove = UiCoreStyle.IconButton(card.rect, "Tirar", UiIcon.Close, () => Detach(kind), 13f);
            UiCoreStyle.Paint(card.remove, Color.clear, UiTheme.slotBlocked);
            UiKit.Place((RectTransform)card.remove.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-4f, 0f), new Vector2(32f, 52f));
            cards[(int)kind] = card;
        }

        void BuildTraits(RectTransform body, float width)
        {
            Image back = UiKit.Panel(body, "Numeros", UiTheme.panelInset, false);
            RectTransform area = back.rectTransform;
            area.anchorMin = Vector2.zero;
            area.anchorMax = new Vector2(0f, 1f);
            area.pivot = new Vector2(0f, 0f);
            area.offsetMin = new Vector2(gunWidth + gap, 0f);
            area.offsetMax = new Vector2(gunWidth + gap + width, -stageHeight - gap);
            TextMeshProUGUI title = UiCoreStyle.SectionText(area, "Titulo", "O que muda nesta arma");
            UiKit.Place(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -8f), new Vector2(300f, 28f));
            verdict = UiCoreStyle.Line(UiKit.Label(area, "Peca", string.Empty, UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Right));
            UiKit.Place(verdict.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-16f, -8f), new Vector2(width - 340f, 28f));
            float half = (width - 48f) * 0.5f;
            for (int i = 0; i < traits.Length; i++)
            {
                float x = 16f + i % 2 * (half + 16f);
                float y = -46f - i / 2 * 50f;
                var trait = new TraitRow();
                TextMeshProUGUI name = UiCoreStyle.Line(UiKit.Label(area, "Nome", AttachmentStats.NameOf((GunTrait)i), UiTheme.smallSize, UiTheme.textSoft, TextAlignmentOptions.Left));
                UiKit.Place(name.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, y), new Vector2(half - 110f, 26f));
                trait.value = UiCoreStyle.Line(UiKit.Label(area, "Valor", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Right));
                trait.value.fontStyle = FontStyles.Bold;
                UiKit.Place(trait.value.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x + half - 110f, y), new Vector2(110f, 26f));
                Image track = UiKit.Panel(area, "Trilho", UiTheme.barBackground, false);
                trait.track = UiKit.Place(track.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, y - 28f), new Vector2(half, 8f));
                trait.bar = UiKit.Panel(trait.track, "Barra", UiTheme.good, false);
                Image middle = UiKit.Panel(trait.track, "Meio", UiTheme.textDim, false);
                UiKit.Place(middle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(2f, 14f));
                traits[i] = trait;
            }
        }

        public static bool CarriesParts(PlayerAgent player)
        {
            var found = new List<Carried>();
            Collect(player, found);
            if (found.Exists(gun => gun.stack.extra != 0)) return true;
            for (int i = 0; i < Attachments.all.Length && found.Count > 0; i++)
            {
                if (InventoryBridge.LocalCount(Game.items.Find(Attachments.all[i].id)) > 0) return true;
            }
            return false;
        }

        static void Collect(PlayerAgent player, List<Carried> results)
        {
            results.Clear();
            InventoryModel model = player != null && player.inventory != null ? player.inventory.model : null;
            if (model == null) return;
            foreach (EquipSlot equip in new[] { EquipSlot.Primary, EquipSlot.Secondary })
            {
                ItemStack stack = model.Equipped(equip);
                if (WeaponMounts.TryGet(stack.definition, out _)) results.Add(new Carried { at = ItemLocation.AtEquip(equip), stack = stack });
            }
            for (int p = 0; p < InventoryModel.pageCount; p++)
            {
                List<GridItem> items = model.Page((InventoryPage)p).items;
                for (int i = 0; i < items.Count; i++)
                {
                    if (WeaponMounts.TryGet(items[i].stack.definition, out _)) results.Add(new Carried { at = ItemLocation.AtPage((InventoryPage)p, items[i].x, items[i].y, items[i].rotated), stack = items[i].stack });
                }
            }
        }

        public void Show(CraftingStation from)
        {
            station = from;
            chosen = 0;
            slot = AttachSlot.Sight;
            nextReach = 0f;
        }

        protected override void OnOpened()
        {
            if (preview == null) preview = AttachmentPreview.Create();
            GameEvents.localInventoryChanged += MarkDirty;
            WeaponIcons.drawn += OnIcon;
            PickHeld();
            Refresh(true);
            UiCoreStyle.ClearSelection();
            if (GameInput.usingPad && gunRows.Count > 0) UiCoreStyle.Select(gunRows[chosen].view.button);
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            GameEvents.localInventoryChanged -= MarkDirty;
            WeaponIcons.drawn -= OnIcon;
            EndDrag();
            hovered = null;
            station = null;
            if (preview != null) preview.Hide();
            Sfx.Play(SfxId.UiClose, 0.4f);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameEvents.localInventoryChanged -= MarkDirty;
            WeaponIcons.drawn -= OnIcon;
            if (preview != null) Destroy(preview.gameObject);
        }

        void MarkDirty() => dirty = true;

        void OnIcon(ushort item, uint extra) => dirty = true;

        void PickHeld()
        {
            PlayerAgent player = Game.localPlayer;
            Collect(player, guns);
            ItemStack held = player != null && player.inventory != null ? player.inventory.heldStack : ItemStack.empty;
            for (int i = 0; i < guns.Count; i++)
            {
                if (!held.isEmpty && guns[i].stack.Equals(held))
                {
                    chosen = i;
                    return;
                }
            }
        }

        void Update()
        {
            if (!isOpen) return;
            if (Time.unscaledTime >= nextReach)
            {
                nextReach = Time.unscaledTime + reachInterval;
                PlayerAgent player = Game.localPlayer;
                if (player == null || !player.isAlive || station == null || !station.CanReach(player, 0.5f))
                {
                    Close();
                    return;
                }
            }
            if (dirty) Refresh(false);
            if (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame) Close();
        }

        void OpenCrafting()
        {
            CraftingStation from = station;
            if (from != null && root != null) root.OpenCrafting(from);
        }

        public void PickGun(int index)
        {
            if (index < 0 || index >= guns.Count) return;
            chosen = index;
            hovered = null;
            Refresh(true);
            Sfx.Play(SfxId.UiMove, 0.5f);
        }

        public void PickSlot(AttachSlot kind)
        {
            slot = kind;
            hovered = null;
            Refresh(true);
            Sfx.Play(SfxId.UiMove, 0.5f);
        }

        public bool Install(string id)
        {
            ItemDefinition part = Game.items != null ? Game.items.Find(id) : null;
            AttachmentInfo info = Attachments.Find(part);
            PlayerAgent player = Game.localPlayer;
            if (info == null || chosen >= guns.Count || player == null) return false;
            Carried gun = guns[chosen];
            if (!Attachments.Fits(gun.stack.definition, info) || InventoryBridge.LocalCount(part) <= 0) return false;
            player.inventory.RequestAttachRpc(gun.at, gun.stack.item, Game.items.IndexOf(part));
            return true;
        }

        public void Detach(AttachSlot kind)
        {
            if (chosen >= guns.Count || Game.localPlayer == null) return;
            slot = kind;
            Carried gun = guns[chosen];
            Game.localPlayer.inventory.RequestDetachRpc(gun.at, gun.stack.item, (byte)kind);
        }

        void Refresh(bool rewind)
        {
            dirty = false;
            ItemStack before = shownGun;
            ItemLocation place = chosen < guns.Count ? guns[chosen].at : ItemLocation.none;
            Collect(Game.localPlayer, guns);
            if (!before.isEmpty && !rewind) chosen = Mathf.Max(0, guns.FindIndex(gun => gun.stack.item == before.item && gun.at.Equals(place)));
            chosen = Mathf.Clamp(chosen, 0, Mathf.Max(0, guns.Count - 1));
            DrawGuns();
            ItemStack stack = shownGun;
            ItemDefinition item = stack.definition;
            bool any = item != null;
            if (any && !Attachments.Accepts(item, slot)) slot = FirstSlot(item);
            gunName.text = any ? item.displayName : string.Empty;
            picture.enabled = any && preview.Show(item, stack.extra, pictureSize);
            picture.texture = preview.target;
            for (int i = 0; i < cards.Length; i++) DrawCard((AttachSlot)i, item, stack.extra);
            DrawCrystal(item, stack.extra);
            DrawParts(item, stack.extra);
            DrawTraits();
            if (rewind) partScroll.verticalNormalizedPosition = 1f;
        }

        static AttachSlot FirstSlot(ItemDefinition item)
        {
            for (int i = 0; i < Attachments.slotCount; i++)
            {
                if (Attachments.Accepts(item, (AttachSlot)i)) return (AttachSlot)i;
            }
            return AttachSlot.Under;
        }

        void DrawGuns()
        {
            while (gunRows.Count < guns.Count)
            {
                int index = gunRows.Count;
                var row = new GunRow { view = UiListButton.Create(gunList, "Arma", string.Empty, () => PickGun(index)) };
                row.view.icon.enabled = false;
                row.picture = UiKit.Icon(row.view.rect, "Figura", null);
                row.picture.preserveAspect = true;
                UiKit.Place(row.picture.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(2f, -5f), new Vector2(gunWidth - 60f, 50f));
                row.view.label.alignment = TextAlignmentOptions.Bottom;
                row.view.label.fontSize = UiTheme.smallSize;
                UiKit.Stretch(row.view.label.rectTransform, 10f, 10f, 50f, 4f);
                UiKit.Place(row.view.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -index * (gunHeight + 8f)), new Vector2(gunWidth - 24f, gunHeight));
                gunRows.Add(row);
            }
            for (int i = 0; i < gunRows.Count; i++)
            {
                bool used = i < guns.Count;
                if (gunRows[i].view.rect.gameObject.activeSelf != used) gunRows[i].view.rect.gameObject.SetActive(used);
                if (!used) continue;
                gunRows[i].view.label.text = guns[i].stack.definition.displayName;
                gunRows[i].picture.sprite = WeaponIcons.Of(guns[i].stack);
                gunRows[i].view.Paint(i == chosen);
            }
            gunList.sizeDelta = new Vector2(0f, guns.Count * (gunHeight + 8f));
        }

        void DrawCard(AttachSlot kind, ItemDefinition gun, uint extra)
        {
            SlotCard card = cards[(int)kind];
            bool open = gun != null && Attachments.Accepts(gun, kind);
            AttachmentInfo info = open ? Attachments.Installed(gun, extra, kind) : null;
            ItemDefinition item = info != null ? Game.items.Find(info.id) : null;
            card.button.interactable = open;
            card.stripe.enabled = open && kind == slot;
            card.icon.SetVisible(true);
            if (item != null) card.icon.Set(item);
            else card.icon.Show(UiIcons.Get(open ? UiIcon.Plus : UiIcon.Minus), string.Empty, open ? UiTheme.textDim : UiTheme.border);
            card.name.text = item != null ? item.displayName : open ? "Vazio" : "Não encaixa nada";
            card.name.color = item != null ? ItemRules.RarityColor(item.rarity) : open ? UiTheme.textSoft : UiTheme.textDim;
            card.title.color = open && kind == slot ? UiTheme.accent : UiTheme.textDim;
            UiCoreStyle.Paint(card.button, kind == slot && open ? UiTheme.rowSelected : UiTheme.row, kind == slot ? UiTheme.rowSelectedHover : UiTheme.rowHover);
            UiKit.SetActive(card.remove, item != null);
        }

        void DrawParts(ItemDefinition gun, uint extra)
        {
            partTitle.text = slotNames[(int)slot].ToUpperInvariant();
            int count = 0;
            for (int pass = 0; pass < 2 && gun != null; pass++)
            {
                for (int i = 0; i < Attachments.all.Length; i++)
                {
                    AttachmentInfo info = Attachments.all[i];
                    ItemDefinition item = info.slot == slot && Attachments.Fits(gun, info) ? Game.items.Find(info.id) : null;
                    if (item == null) continue;
                    int owned = InventoryBridge.LocalCount(item);
                    bool installed = Attachments.Installed(gun, extra, slot) == info;
                    if (pass == 0 != (owned > 0 || installed)) continue;
                    DrawPart(count++, info, item, owned, installed);
                }
            }
            for (int i = count; i < partRows.Count; i++) UiKit.SetActive(partRows[i].rect, false);
            partList.sizeDelta = new Vector2(0f, count * (partHeight + 8f));
            empty.text = guns.Count == 0 ? "Traga uma arma de fogo na mochila para montar aqui." : count == 0 ? "Nenhuma peça encaixa aqui." : string.Empty;
        }

        void DrawPart(int index, AttachmentInfo info, ItemDefinition item, int owned, bool installed)
        {
            while (partRows.Count <= index) partRows.Add(CreatePart(partRows.Count));
            PartRow row = partRows[index];
            UiKit.SetActive(row.rect, true);
            row.info = info;
            row.item = item;
            row.owned = owned;
            row.installed = installed;
            row.icon.Set(item);
            row.title.text = item.displayName;
            row.title.color = ItemRules.RarityColor(item.rarity);
            row.effect.text = info.effect;
            row.state.text = installed ? "NA ARMA" : owned > 1 ? "x" + owned : owned == 1 ? string.Empty : "VOCÊ NÃO TEM";
            if (OverCrystal.Is(item)) row.state.text = CrystalNote(row, shownGun);
            row.state.color = installed ? UiTheme.good : UiTheme.textDim;
            row.group.alpha = owned > 0 || installed ? 1f : 0.45f;
            PaintPart(row);
        }

        void PaintPart(PartRow row) => row.back.color = row.installed ? UiTheme.rowSelected : row == hovered && row.owned > 0 ? UiTheme.rowHover : UiTheme.row;

        PartRow CreatePart(int index)
        {
            var row = new PartRow();
            row.back = UiKit.Panel(partList, "Peca", UiTheme.row);
            row.rect = row.back.rectTransform;
            row.group = row.back.gameObject.AddComponent<CanvasGroup>();
            UiKit.Place(row.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -index * (partHeight + 8f)), new Vector2(partWidth - 24f, partHeight));
            row.icon = InventoryUi.ItemIcon.Create(row.rect, "Icone", 72f);
            UiKit.Place(row.icon.rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(72f, 72f));
            row.title = UiCoreStyle.Line(UiKit.Label(row.rect, "Nome", string.Empty, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Left));
            row.title.fontStyle = FontStyles.Bold;
            UiKit.Place(row.title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(94f, -9f), new Vector2(partWidth - 128f, 24f));
            row.effect = UiKit.Label(row.rect, "Efeito", string.Empty, UiTheme.tinySize, UiTheme.textSoft, TextAlignmentOptions.TopLeft);
            UiKit.Place(row.effect.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(94f, -34f), new Vector2(partWidth - 128f, 38f));
            row.state = UiCoreStyle.Line(UiKit.Label(row.rect, "Estado", string.Empty, 12f, UiTheme.textDim, TextAlignmentOptions.Right));
            row.state.fontStyle = FontStyles.Bold;
            UiKit.Place(row.state.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-10f, 4f), new Vector2(150f, 18f));
            row.drag = row.back.gameObject.AddComponent<AttachmentDrag>();
            row.drag.scroll = partScroll;
            row.drag.hovered = over => Hover(row, over);
            Button press = row.back.gameObject.AddComponent<Button>();
            press.targetGraphic = row.back;
            press.transition = Selectable.Transition.None;
            press.onClick.AddListener(() => Click(row));
            row.drag.began = data => BeginDrag(row, data);
            row.drag.moved = MoveDrag;
            row.drag.ended = DropPart;
            return row;
        }

        void Hover(PartRow row, bool over)
        {
            PartRow previous = hovered;
            if (over) hovered = row;
            else if (hovered == row) hovered = null;
            if (previous != null) PaintPart(previous);
            PaintPart(row);
            DrawTraits();
        }

        void Click(PartRow row)
        {
            if (row.installed) Detach(row.info.slot);
            else if (!Install(row.info.id)) Sfx.Play(SfxId.UiError, 0.5f);
        }

        void BeginDrag(PartRow row, PointerEventData data)
        {
            if (row.owned <= 0) return;
            dragged = row;
            ghost.sprite = row.item.icon;
            ghost.enabled = true;
            dropGlow.enabled = true;
            MoveDrag(data);
            Sfx.Play(SfxId.UiMove, 0.4f, 1.2f);
        }

        void MoveDrag(PointerEventData data)
        {
            if (dragged == null) return;
            if (InventoryUi.ScreenToLocal(rect, data.position, data.pressEventCamera, out Vector2 local)) ghost.rectTransform.localPosition = local;
        }

        void DropPart(PointerEventData data)
        {
            PartRow row = dragged;
            EndDrag();
            if (row == null || !RectTransformUtility.RectangleContainsScreenPoint(stage, data.position, data.pressEventCamera)) return;
            if (!row.installed) Install(row.info.id);
        }

        void EndDrag()
        {
            dragged = null;
            if (ghost != null) ghost.enabled = false;
            if (dropGlow != null) dropGlow.enabled = false;
        }

        void DrawTraits()
        {
            ItemStack stack = shownGun;
            ItemDefinition item = stack.definition;
            if (item == null)
            {
                verdict.text = string.Empty;
                for (int i = 0; i < traits.Length; i++) DrawTrait(traits[i], (GunTrait)i, 0f);
                return;
            }
            bool trying = hovered != null && hovered.info != null && !hovered.installed && hovered.info.slot == slot;
            uint extra = trying ? Attachments.Install(item, stack.extra, hovered.info) : stack.extra;
            WeaponDefinition fitted = WeaponFit.Of(item, extra);
            string rested = fitted.hasBipod ? "Apoiada: coice −" + Mathf.RoundToInt((1f - WeaponFit.bracedRecoil) * 100f) + "%" : string.Empty;
            verdict.text = !trying ? rested : fitted.hasBipod && hovered.info.slot == AttachSlot.Under ? rested : "Com " + hovered.item.displayName;
            if (OverCrystal.IsLit(fitted.fitted)) verdict.text = item.weapon.hitscan ? "Dano +12%" : "Tiro instantâneo, dano +12%";
            for (int i = 0; i < traits.Length; i++) DrawTrait(traits[i], (GunTrait)i, AttachmentStats.Change(item.weapon, fitted, (GunTrait)i));
        }

        static void DrawTrait(TraitRow row, GunTrait trait, float change)
        {
            int percent = Mathf.RoundToInt(change * 100f);
            bool good = change > 0f == AttachmentStats.MoreIsBetter(trait);
            Color color = percent == 0 ? UiTheme.textDim : good ? UiTheme.good : UiTheme.bad;
            row.value.text = percent == 0 ? "igual" : percent <= -99 ? "nenhum" : (percent > 0 ? "+" : "−") + Mathf.Abs(percent) + "%";
            row.value.color = color;
            row.bar.color = color;
            float half = row.track.sizeDelta.x * 0.5f;
            float length = Mathf.Clamp01(Mathf.Abs(change) / fullBar) * half * (percent == 0 ? 0f : 1f);
            UiKit.Place(row.bar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(change > 0f ? 0f : 1f, 0.5f), Vector2.zero, new Vector2(length, 8f));
        }
    }
}
