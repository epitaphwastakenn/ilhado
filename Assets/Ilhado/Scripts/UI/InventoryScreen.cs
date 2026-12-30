using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public class InventoryScreen : UiScreen, IPointerMoveHandler
    {
        const float rightWidth = 660f;
        const float gap = 14f;
        const float margin = 24f;
        const float topSpace = ScreenTabs.height + 14f;
        const float bottomSpace = 52f;
        const float widest = 2200f;
        const float designWidth = 1880f;
        const float designHeight = 1080f;
        const float pendingTimeout = 0.85f;
        const float pageTitleHeight = 34f;
        const float pageGap = 12f;
        const float scanInterval = 0.15f;

        readonly InventoryGridData[] pageData = new InventoryGridData[5];
        readonly GridView[] pageViews = new GridView[5];
        readonly RectTransform[] pageBlocks = new RectTransform[5];
        readonly TextMeshProUGUI[] pageTitles = new TextMeshProUGUI[5];
        readonly TextMeshProUGUI[] pageInfos = new TextMeshProUGUI[5];
        readonly InventoryGridData containerData = new InventoryGridData();
        readonly InventoryGridData groundData = new InventoryGridData();
        readonly NearbyItems nearby = new NearbyItems();
        readonly ItemStack[] equipment = new ItemStack[13];
        readonly int[] bindings = new int[10];
        readonly List<InventoryEntry> takeBuffer = new List<InventoryEntry>();

        RectTransform host;
        RectTransform window;
        RectTransform inventoryBody;
        RectTransform craftingBody;
        RectTransform rightColumn;
        ScreenTabs tabs;
        NearbyView nearbyView;
        Image background;
        UiHints footerHints;
        EquipmentView equipmentView;
        ContainerView containerView;
        CraftingScreen craftingScreen;
        ItemTooltip tooltip;
        ContextMenu contextMenu;
        DragController drag;
        ScrollRect pageScroll;
        RectTransform pageContent;
        TextMeshProUGUI missingLabel;
        TextMeshProUGUI roomLabel;
        TextMeshProUGUI feedbackLabel;
        RectTransform noticeBack;
        ContainerBase attached;
        object containerToken;
        bool dirty = true;
        bool pending;
        public bool awaitsServer => pending;
        bool batching;
        bool subscribed;
        bool heldValid;
        float pendingUntil;
        float feedbackUntil;
        int changeCount;
        ItemView hovered;
        Vector2 pointer;
        Camera eventCamera;
        InventoryRef heldRef;
        InventoryRef menuRef;
        ushort menuItem;
        CraftingStation station;
        ScreenTab tab;
        float nextScan;
        Vector2 fittedSize;

        public ContainerBase container => attached;
        public CraftingScreen crafting => craftingScreen;
        public ScreenTab selectedTab => tab;
        public NearbyItems nearbyItems => nearby;
        public bool isDragging => drag != null && drag.isDragging;
        public Camera uiCamera => eventCamera;
        public GameObject groundTarget => background != null ? background.gameObject : null;
        public Vector2 pointerPosition => pointer;

        protected override void Build()
        {
            host = InventoryUi.PrepareHost(this);
            for (int i = 0; i < pageData.Length; i++) pageData[i] = new InventoryGridData();
            background = UiKit.Panel(host, "Fundo", ScreenTabs.backdrop);
            UiKit.Stretch(background.rectTransform);
            window = UiKit.CreateRect("Janela", host);
            tabs = ScreenTabs.Create(window, root, ScreenTab.Inventory);
            inventoryBody = UiKit.CreateRect("Inventario", window);
            craftingBody = UiKit.CreateRect("Fabricacao", window);
            RectTransform left = InventoryUi.Panel(inventoryBody, "Personagem");
            left.anchorMin = Vector2.zero;
            left.anchorMax = new Vector2(0f, 1f);
            left.pivot = new Vector2(0f, 0.5f);
            left.anchoredPosition = Vector2.zero;
            left.sizeDelta = new Vector2(EquipmentView.width, 0f);
            equipmentView = EquipmentView.Create(left, this);
            RectTransform center = InventoryUi.Panel(inventoryBody, "Bolsos");
            UiKit.Stretch(center, EquipmentView.width + gap, rightWidth + gap, 0f, 0f);
            BuildCenter(center);
            rightColumn = UiKit.CreateRect("Lateral", inventoryBody);
            rightColumn.anchorMin = new Vector2(1f, 0f);
            rightColumn.anchorMax = Vector2.one;
            rightColumn.pivot = new Vector2(1f, 0.5f);
            rightColumn.anchoredPosition = Vector2.zero;
            rightColumn.sizeDelta = new Vector2(rightWidth, 0f);
            containerView = ContainerView.Create(InventoryUi.Panel(rightColumn, "Recipiente"), this, containerData);
            nearbyView = NearbyView.Create(InventoryUi.Panel(rightColumn, "PorPerto"), this, groundData);
            containerView.gameObject.SetActive(false);
            BuildCrafting();
            BuildFooter();
            tooltip = ItemTooltip.Create(window);
            contextMenu = ContextMenu.Create(window);
            RectTransform dragLayer = UiKit.CreateRect("Arraste", window);
            UiKit.Stretch(dragLayer);
            drag = dragLayer.gameObject.AddComponent<DragController>();
            drag.Initialize(this, dragLayer);
            Subscribe();
        }

        void BuildCrafting()
        {
            craftingScreen = craftingBody.gameObject.AddComponent<CraftingScreen>();
            craftingScreen.Build(craftingBody);
            craftingBody.gameObject.SetActive(false);
        }

        public void ShowCrafting(bool visible, CraftingStation target)
        {
            station = target;
            SelectTab(visible ? ScreenTab.Crafting : ScreenTab.Inventory);
        }

        void Fit()
        {
            Vector2 size = host.rect.size;
            if (size.x <= 1f || size.y <= 1f || size == fittedSize) return;
            fittedSize = size;
            float scale = Mathf.Min(1f, size.x / designWidth, size.y / designHeight);
            UiKit.Place(window, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size / scale);
            window.localScale = new Vector3(scale, scale, 1f);
            float side = Mathf.Max(margin, (size.x / scale - widest) * 0.5f);
            UiKit.Stretch(inventoryBody, side, side, topSpace, bottomSpace);
            UiKit.Stretch(craftingBody, 0f, 0f, ScreenTabs.height, 0f);
            dirty = true;
        }

        void BuildCenter(RectTransform column)
        {
            TextMeshProUGUI header = InventoryUi.Header(column, "Bolsos");
            roomLabel = InventoryUi.HeaderNote((RectTransform)header.transform.parent, "", UiTheme.textDim);
            pageScroll = InventoryUi.ScrollArea(column, "Paginas", out pageContent);
            UiKit.Stretch((RectTransform)pageScroll.transform, 4f, 4f, InventoryUi.headerHeight + 10f, 8f);
            for (int i = 0; i < InventoryRules.pageOrder.Length; i++)
            {
                InventoryPage page = InventoryRules.pageOrder[i];
                int index = (int)page;
                RectTransform block = UiKit.CreateRect("Pagina" + page, pageContent);
                block.anchorMin = new Vector2(0f, 1f);
                block.anchorMax = new Vector2(0f, 1f);
                block.pivot = new Vector2(0f, 1f);
                block.sizeDelta = new Vector2(0f, 100f);
                Image strip = UiKit.Panel(block, "Titulo", UiTheme.panelHeader, false);
                strip.rectTransform.anchorMin = new Vector2(0f, 1f);
                strip.rectTransform.anchorMax = new Vector2(1f, 1f);
                strip.rectTransform.pivot = new Vector2(0.5f, 1f);
                strip.rectTransform.anchoredPosition = Vector2.zero;
                strip.rectTransform.sizeDelta = new Vector2(0f, pageTitleHeight);
                pageTitles[index] = UiKit.Label(strip.rectTransform, "Nome", InventoryText.PageName(page), UiTheme.smallSize, UiTheme.text);
                pageTitles[index].fontStyle = FontStyles.Bold;
                pageTitles[index].textWrappingMode = TextWrappingModes.NoWrap;
                pageTitles[index].overflowMode = TextOverflowModes.Ellipsis;
                UiKit.Stretch(pageTitles[index].rectTransform, 10f, 62f, 0f, 0f);
                pageInfos[index] = UiKit.Label(strip.rectTransform, "Info", "", UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Right);
                pageInfos[index].textWrappingMode = TextWrappingModes.NoWrap;
                UiKit.Stretch(pageInfos[index].rectTransform, 10f, 10f, 0f, 0f);
                pageViews[index] = GridView.Create(block, "Grade", this, pageData[index], InventoryArea.Page, page);
                pageViews[index].rectTransform.anchoredPosition = new Vector2(0f, -pageTitleHeight - 4f);
                pageBlocks[index] = block;
            }
            missingLabel = UiKit.Label(pageContent, "Faltando", "", UiTheme.smallSize, UiTheme.textDim);
            RectTransform missingRect = missingLabel.rectTransform;
            missingRect.anchorMin = new Vector2(0f, 1f);
            missingRect.anchorMax = new Vector2(1f, 1f);
            missingRect.pivot = new Vector2(0.5f, 1f);
            missingRect.sizeDelta = new Vector2(-24f, 60f);
        }

        void BuildFooter()
        {
            footerHints = UiHints.Create(window);
            footerHints.rectTransform.anchoredPosition = new Vector2(0f, 13f);
            feedbackLabel = UiKit.Label(NoticeBack(), "Aviso", "", UiTheme.bodySize, UiTheme.accent, TextAlignmentOptions.Center);
            feedbackLabel.fontStyle = FontStyles.Bold;
            feedbackLabel.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(feedbackLabel.rectTransform, 16f, 16f, 0f, 0f);
            noticeBack.gameObject.SetActive(false);
        }

        RectTransform NoticeBack()
        {
            Image image = UiKit.Panel(window, "FundoAviso", new Color(0.03f, 0.035f, 0.045f, 0.96f), false);
            noticeBack = image.rectTransform;
            UiKit.Place(noticeBack, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, bottomSpace + 12f), new Vector2(420f, 40f));
            InventoryUi.Frame(noticeBack, UiTheme.border, 1f);
            return noticeBack;
        }

        void Subscribe()
        {
            if (subscribed) return;
            subscribed = true;
            GameEvents.localInventoryChanged += HandleInventoryChanged;
            GameEvents.containerClosed += HandleContainerClosed;
            GameEvents.sessionEnded += HandleSessionEnded;
            GameEvents.localDied += HandleLocalDied;
        }

        protected override void OnDestroy()
        {
            if (subscribed)
            {
                subscribed = false;
                GameEvents.localInventoryChanged -= HandleInventoryChanged;
                GameEvents.containerClosed -= HandleContainerClosed;
                GameEvents.sessionEnded -= HandleSessionEnded;
                GameEvents.localDied -= HandleLocalDied;
            }
            base.OnDestroy();
        }

        public void OpenWithContainer(ContainerBase target)
        {
            if (target == null)
            {
                Open();
                return;
            }
            if (isOpen && attached == target)
            {
                dirty = true;
                return;
            }
            if (attached != null && attached != target) InventoryBridge.CloseContainer(attached);
            attached = target;
            containerToken = null;
            tab = ScreenTab.Inventory;
            dirty = true;
            if (!isOpen)
            {
                Open();
                return;
            }
            Sfx.Play(SfxId.ChestOpen, 0.5f);
            SelectTab(ScreenTab.Inventory);
        }

        public void OpenCrafting(CraftingStation target)
        {
            station = target;
            if (isOpen)
            {
                SelectTab(ScreenTab.Crafting);
                return;
            }
            tab = ScreenTab.Crafting;
            Open();
        }

        public void SelectTab(ScreenTab wanted)
        {
            tab = wanted == ScreenTab.Crafting ? ScreenTab.Crafting : ScreenTab.Inventory;
            bool selectedCrafting = tab == ScreenTab.Crafting;
            if (drag != null) drag.Cancel();
            contextMenu.Close();
            tooltip.Hide();
            tabs.Select(tab);
            if (inventoryBody.gameObject.activeSelf == selectedCrafting) inventoryBody.gameObject.SetActive(!selectedCrafting);
            if (craftingBody.gameObject.activeSelf != selectedCrafting) craftingBody.gameObject.SetActive(selectedCrafting);
            UiKit.SetActive(footerHints.rectTransform, !selectedCrafting);
            HideNotice();
            if (selectedCrafting) craftingScreen.Show(station);
            else craftingScreen.Hide();
            Refresh();
        }

        public void DetachContainer()
        {
            Detach(true);
        }

        void Detach(bool notifyServer)
        {
            if (ReferenceEquals(attached, null)) return;
            ContainerBase previous = attached;
            attached = null;
            containerToken = null;
            if (notifyServer) InventoryBridge.CloseContainer(previous);
            if (drag != null && drag.isDragging && drag.source.area == InventoryArea.Container) drag.Cancel();
            containerData.Reset(0, 0);
            if (containerView != null) containerView.Release();
            dirty = true;
        }

        protected override void OnOpened()
        {
            footerHints.Set("Shift + clique", "pega, guarda ou veste", "Ctrl + clique", "larga no chão", "Alt + arrastar", "divide", GameInput.KeyLabel(GameButton.Reload), "gira");
            eventCamera = InventoryUi.EventCamera(this);
            nearby.Clear();
            Fit();
            tabs.Refresh();
            SelectTab(tab);
            if (root.switchingTab) return;
            Sfx.Play(ReferenceEquals(attached, null) ? SfxId.UiOpen : SfxId.ChestOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            if (drag != null) drag.Cancel();
            if (contextMenu != null) contextMenu.Close();
            if (tooltip != null) tooltip.Hide();
            if (equipmentView != null) equipmentView.ClearDropStates();
            hovered = null;
            pending = false;
            craftingScreen.Hide();
            Detach(true);
            station = null;
            tab = ScreenTab.Inventory;
            if (!root.switchingTab) Sfx.Play(SfxId.UiClose, 0.45f);
        }

        void HandleInventoryChanged()
        {
            changeCount++;
            dirty = true;
            pending = false;
        }

        void HandleContainerClosed()
        {
            if (ReferenceEquals(attached, null)) return;
            bool hadItems = containerData.itemCount > 0;
            string title = ContainerTitle();
            Detach(false);
            if (isOpen && hadItems) Feedback("Recipiente fechado: " + title, false);
        }

        void HandleSessionEnded()
        {
            Detach(false);
            if (isOpen) Close();
        }

        void HandleLocalDied(string killer)
        {
            if (isOpen) Close();
        }

        void Update()
        {
            if (!isOpen) return;
            Fit();
            if (drag != null) drag.Tick();
            PollContainer();
            HandleNumberKeys();
            float now = Time.unscaledTime;
            if (tab == ScreenTab.Inventory && !isDragging && now >= nextScan)
            {
                nextScan = now + scanInterval;
                if (nearby.Scan(Game.localPlayer)) dirty = true;
            }
            if (pending && now > pendingUntil)
            {
                pending = false;
                dirty = true;
            }
            if (feedbackUntil > 0f)
            {
                float left = feedbackUntil - now;
                if (left <= 0f)
                {
                    feedbackUntil = 0f;
                    noticeBack.gameObject.SetActive(false);
                }
                else
                {
                    Color color = feedbackLabel.color;
                    color.a = Mathf.Clamp01(left / 0.5f);
                    feedbackLabel.color = color;
                }
            }
        }

        void LateUpdate()
        {
            if (isOpen && dirty && !isDragging && !pending) Refresh();
        }

        void PollContainer()
        {
            if (ReferenceEquals(attached, null)) return;
            if (attached == null || !attached.IsSpawned)
            {
                bool hadItems = containerData.itemCount > 0;
                Detach(false);
                if (hadItems) Feedback("O recipiente não está mais disponível", false);
                return;
            }
            object token = InventoryBridge.ContainerToken(attached);
            if (ReferenceEquals(token, containerToken)) return;
            containerToken = token;
            changeCount++;
            dirty = true;
            pending = false;
        }

        void HandleNumberKeys()
        {
            if (isDragging || !TryGetKeyTarget(out InventoryRef at, out ItemStack stack)) return;
            for (int key = 1; key <= InventoryRules.lastBindableKey; key++)
            {
                if (!GameInput.RawPressed(GameButton.Hotbar1 + (key - 1))) continue;
                contextMenu.Close();
                AssignKey(key, at, stack);
                return;
            }
        }

        bool TryGetKeyTarget(out InventoryRef at, out ItemStack stack)
        {
            if (contextMenu.isOpen)
            {
                at = menuRef;
                return TryGetStack(at, out stack, out bool rotated, out int index) && stack.item == menuItem;
            }
            at = default;
            stack = ItemStack.empty;
            if (hovered == null || !hovered.isActiveAndEnabled || hovered.stack.isEmpty) return false;
            at = hovered.location;
            stack = hovered.stack;
            return true;
        }

        void AssignKey(int key, InventoryRef at, ItemStack stack)
        {
            ItemDefinition definition = stack.definition;
            if ((at.area == InventoryArea.Container || at.area == InventoryArea.Ground) && key >= InventoryRules.firstBindableKey)
            {
                Feedback("Pegue o item antes de criar o atalho", true);
                return;
            }
            if (!InventoryModel.CanUseKey(definition, key, out string reason))
            {
                Feedback(reason, true);
                return;
            }
            if (key >= InventoryRules.firstBindableKey)
            {
                RequestBind(key, bindings[key] == stack.item ? (ushort)0 : stack.item);
                return;
            }
            EquipSlot slot = key == 1 ? EquipSlot.Primary : EquipSlot.Secondary;
            if (at.area == InventoryArea.Equipment && at.slot == slot)
            {
                Feedback(definition.displayName + " já está na tecla " + key, false);
                return;
            }
            if (RequestMove(at, InventoryRef.AtEquip(slot), false, 1)) Feedback("Tecla " + key + ": " + definition.displayName, false);
        }

        static string KeyHint(ItemDefinition definition)
        {
            string dim = "<color=" + InventoryUi.Hex(UiTheme.accent) + ">";
            if (InventoryModel.CanUseKey(definition, 1, out string first)) return "Aperte " + dim + "<b>1</b></color>: arma primária";
            bool second = InventoryModel.CanUseKey(definition, 2, out string sidearm);
            bool quick = InventoryModel.CanUseKey(definition, InventoryRules.firstBindableKey, out string rest);
            if (second && quick) return "Aperte " + dim + "<b>2</b></color> para a secundária ou " + dim + "<b>3 a 9</b></color> para um atalho";
            if (second) return "Aperte " + dim + "<b>2</b></color>: arma secundária";
            return quick ? "Aperte " + dim + "<b>3 a 9</b></color> para pôr nessa tecla" : "";
        }

        void Refresh()
        {
            ReadData();
            RenderAll();
        }

        void ReadData()
        {
            dirty = false;
            pending = false;
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            InventoryBridge.ReadEquipment(inventory, equipment);
            for (int i = 0; i < pageData.Length; i++) InventoryBridge.ReadPage(inventory, (InventoryPage)i, pageData[i]);
            if (!ReferenceEquals(attached, null))
            {
                InventoryBridge.ReadContainer(attached, containerData);
                containerToken = InventoryBridge.ContainerToken(attached);
            }
            else
            {
                containerData.Reset(0, 0);
            }
            if (tab == ScreenTab.Inventory)
            {
                LayoutRight();
                nearby.Scan(Game.localPlayer);
                nearby.Fill(groundData, nearbyView.VisibleRows());
            }
            for (int key = 0; key < bindings.Length; key++) bindings[key] = InventoryBridge.Binding(inventory, key);
            heldValid = InventoryBridge.TryGetHeld(inventory, out heldRef);
        }

        void RenderAll()
        {
            if (batching) return;
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            tabs.RefreshCoins();
            if (tab == ScreenTab.Crafting) return;
            LayoutPages();
            equipmentView.Render(equipment, bindings, inventory);
            if (!ReferenceEquals(attached, null)) containerView.Render(ContainerTitle());
            nearbyView.Render();
            RefreshHoveredTooltip();
        }

        void LayoutRight()
        {
            bool hasContainer = !ReferenceEquals(attached, null);
            if (containerView.gameObject.activeSelf != hasContainer) containerView.gameObject.SetActive(hasContainer);
            float height = rightColumn.rect.height;
            float top = 0f;
            if (hasContainer)
            {
                PlaceSection(containerView.rectTransform, 0f, height * 0.64f);
                containerView.Measure();
                top = Mathf.Min(containerView.preferredHeight, height * 0.64f);
                PlaceSection(containerView.rectTransform, 0f, top);
                top += gap;
            }
            PlaceSection(nearbyView.rectTransform, top, height - top);
        }

        static void PlaceSection(RectTransform section, float top, float height)
        {
            section.anchorMin = new Vector2(0f, 1f);
            section.anchorMax = Vector2.one;
            section.pivot = new Vector2(0.5f, 1f);
            section.anchoredPosition = new Vector2(0f, -top);
            section.sizeDelta = new Vector2(0f, height);
        }

        void LayoutPages()
        {
            float room = pageScroll.viewport.rect.width;
            float x = 8f;
            float y = 4f;
            float rowHeight = 0f;
            int usedTotal = 0;
            int cellTotal = 0;
            for (int i = 0; i < InventoryRules.pageOrder.Length; i++)
            {
                InventoryPage page = InventoryRules.pageOrder[i];
                int index = (int)page;
                InventoryGridData data = pageData[index];
                RectTransform block = pageBlocks[index];
                bool show = data.exists;
                if (block.gameObject.activeSelf != show) block.gameObject.SetActive(show);
                if (!show) continue;
                GridView grid = pageViews[index];
                grid.Render();
                var size = new Vector2(Mathf.Max(grid.size.x, GridView.Extent(4)), pageTitleHeight + 4f + grid.size.y);
                if (x > 8f && x + size.x > room)
                {
                    x = 8f;
                    y += rowHeight + pageGap;
                    rowHeight = 0f;
                }
                block.anchoredPosition = new Vector2(x, -y);
                block.sizeDelta = size;
                x += size.x + pageGap;
                rowHeight = Mathf.Max(rowHeight, size.y);
                InventoryUi.SetText(pageTitles[index], PageTitle(page));
                int cells = data.capacity;
                int used = data.usedCells;
                usedTotal += used;
                cellTotal += cells;
                InventoryUi.SetText(pageInfos[index], used + "/" + cells);
                pageInfos[index].color = used >= cells ? InventoryUi.dangerColor : UiTheme.textDim;
            }
            InventoryUi.SetText(roomLabel, usedTotal + "/" + cellTotal);
            y += rowHeight + pageGap;
            string missing = MissingText();
            InventoryUi.SetText(missingLabel, missing);
            missingLabel.rectTransform.anchoredPosition = new Vector2(0f, -y);
            pageContent.sizeDelta = new Vector2(0f, y - pageGap + (missing.Length > 0 ? 62f : 0f));
        }

        string PageTitle(InventoryPage page)
        {
            string name = InventoryText.PageName(page);
            if (!ItemRules.PageFromSlot(SlotOfPage(page), out InventoryPage clothingPage) || clothingPage != page) return name;
            ItemDefinition definition = equipment[(int)SlotOfPage(page)].definition;
            return definition != null ? definition.displayName : name;
        }

        static EquipSlot SlotOfPage(InventoryPage page)
        {
            switch (page)
            {
                case InventoryPage.Shirt: return EquipSlot.Shirt;
                case InventoryPage.Pants: return EquipSlot.Pants;
                case InventoryPage.Vest: return EquipSlot.Vest;
                case InventoryPage.Backpack: return EquipSlot.Backpack;
                default: return EquipSlot.Hat;
            }
        }

        string MissingText()
        {
            for (int i = 1; i < InventoryRules.pageOrder.Length; i++)
            {
                if (pageData[(int)InventoryRules.pageOrder[i]].exists) return "";
            }
            return "Vista roupas e mochilas para carregar mais.";
        }

        string ContainerTitle() => InventoryBridge.ContainerTitle(attached);

        public bool TryGetStack(InventoryRef at, out ItemStack stack, out bool rotated, out int index)
        {
            stack = ItemStack.empty;
            rotated = false;
            index = -1;
            if (at.area == InventoryArea.Equipment)
            {
                int slot = (int)at.slot;
                if (slot < 0 || slot >= equipment.Length || equipment[slot].isEmpty) return false;
                stack = equipment[slot];
                return true;
            }
            InventoryGridData data = DataFor(at);
            if (data == null) return false;
            index = data.EntryAt(at.x, at.y);
            if (!data.TryGet(index, out InventoryEntry entry)) return false;
            stack = entry.stack;
            rotated = entry.rotated;
            return true;
        }

        InventoryGridData DataFor(InventoryRef at)
        {
            switch (at.area)
            {
                case InventoryArea.Page:
                    int page = (int)at.page;
                    return page >= 0 && page < pageData.Length ? pageData[page] : null;
                case InventoryArea.Container:
                    return ReferenceEquals(attached, null) ? null : containerData;
                case InventoryArea.Ground:
                    return groundData;
                default:
                    return null;
            }
        }

        static bool SameData(InventoryRef a, InventoryRef b)
        {
            if (a.area != b.area || a.area == InventoryArea.Equipment) return false;
            return a.area != InventoryArea.Page || a.page == b.page;
        }

        public bool HasContents(InventoryRef at) => at.area == InventoryArea.Equipment && ItemRules.PageFromSlot(at.slot, out InventoryPage page) && pageData[(int)page].itemCount > 0;

        public bool CanEquipTo(InventoryRef source, ItemStack stack, EquipSlot slot)
        {
            if (source.area == InventoryArea.Equipment && source.slot == slot) return false;
            return InventoryRules.CanEquip(stack.definition, slot);
        }

        public bool CanPlaceInto(InventoryRef source, GridView grid)
        {
            return source.area != InventoryArea.Equipment || grid.area != InventoryArea.Page || !ItemRules.PageFromSlot(source.slot, out InventoryPage page) || page != grid.page;
        }

        public void DecorateView(ItemView view)
        {
            int key = 0;
            InventoryRef at = view.location;
            if (at.area == InventoryArea.Page) key = KeyFor(view.stack.item);
            else if (at.area == InventoryArea.Equipment && at.slot == EquipSlot.Primary) key = 1;
            else if (at.area == InventoryArea.Equipment && at.slot == EquipSlot.Secondary) key = 2;
            view.SetHotkey(key);
            view.SetHeld(heldValid && at.Equals(heldRef));
        }

        int KeyFor(ushort item)
        {
            if (item == 0) return 0;
            for (int key = InventoryRules.firstBindableKey; key <= InventoryRules.lastBindableKey; key++)
            {
                if (bindings[key] == item) return key;
            }
            return 0;
        }

        int FreeKey()
        {
            for (int key = InventoryRules.firstBindableKey; key <= InventoryRules.lastBindableKey; key++)
            {
                if (bindings[key] == 0) return key;
            }
            return 0;
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            pointer = eventData.position;
            if (tooltip != null && tooltip.isVisible) tooltip.Move(pointer);
        }

        public void OnItemEnter(ItemView view, PointerEventData eventData)
        {
            hovered = view;
            pointer = eventData.position;
            view.SetHovered(true);
            if (isDragging || contextMenu.isOpen || view.stack.isEmpty) return;
            tooltip.ShowItem(view, view.stack.definition, view.stack, ContextOf(view.location), pointer);
        }

        public void OnItemExit(ItemView view)
        {
            view.SetHovered(false);
            if (hovered == view) hovered = null;
            if (tooltip != null) tooltip.HideFor(view);
        }

        static TooltipContext ContextOf(InventoryRef at)
        {
            if (at.area == InventoryArea.Container) return TooltipContext.Container;
            if (at.area == InventoryArea.Ground) return TooltipContext.Ground;
            return at.area == InventoryArea.Equipment ? TooltipContext.Equipped : TooltipContext.Inventory;
        }

        void RefreshHoveredTooltip()
        {
            if (tooltip == null || !tooltip.isVisible) return;
            if (!(tooltip.owner is ItemView view)) return;
            if (view == null || !view.isActiveAndEnabled || view.stack.isEmpty)
            {
                tooltip.Hide();
                return;
            }
            tooltip.ShowItem(view, view.stack.definition, view.stack, ContextOf(view.location), pointer);
        }

        public void OnItemClick(ItemView view, PointerEventData eventData)
        {
            if (isDragging || view.stack.isEmpty) return;
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                OpenContextMenu(view, eventData.position);
                return;
            }
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (InventoryInput.ctrlHeld)
            {
                RequestDrop(view.location, view.stack.amount);
                return;
            }
            if (InventoryInput.shiftHeld)
            {
                QuickMove(view.location);
                return;
            }
            if (eventData.clickCount == 2) Activate(view.location, view.stack);
        }

        public void OnItemBeginDrag(ItemView view, PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            tooltip.Hide();
            contextMenu.Close();
            drag.Begin(view, eventData, InventoryInput.altHeld);
        }

        public void OnItemDrag(PointerEventData eventData)
        {
            pointer = eventData.position;
            drag.Drag(eventData);
        }

        public void OnItemEndDrag(PointerEventData eventData)
        {
            drag.End(eventData);
        }

        public void OnSlotEnter(InventorySlot slot, PointerEventData eventData)
        {
            pointer = eventData.position;
            if (isDragging || contextMenu.isOpen) return;
            if (slot.isHotbar)
            {
                ItemDefinition definition = Game.items != null ? Game.items.Get(slot.boundItem) : null;
                if (definition != null)
                {
                    tooltip.ShowItem(slot, definition, ItemStack.empty, TooltipContext.Plain, pointer);
                    return;
                }
                tooltip.ShowText(slot, "<b>" + slot.caption + "</b>\n<color=" + InventoryUi.Hex(UiTheme.textDim) + ">Clique com o botão direito num item e aperte " + slot.hotkey + ", ou arraste-o para cá.</color>", UiTheme.accent, pointer);
                return;
            }
            if (!slot.stack.isEmpty) return;
            tooltip.ShowText(slot, "<b>" + slot.caption + "</b>\n<color=" + InventoryUi.Hex(UiTheme.textDim) + ">" + SlotHint(slot.slot) + "</color>", UiTheme.border, pointer);
        }

        public void ShowTip(object source, string text, Color color, Vector2 position)
        {
            pointer = position;
            if (!isDragging && !contextMenu.isOpen) tooltip.ShowText(source, text, color, position);
        }

        public void OnSlotExit(InventorySlot slot)
        {
            if (tooltip != null) tooltip.HideFor(slot);
        }

        public void OnSlotClick(InventorySlot slot, PointerEventData eventData)
        {
            if (!slot.isHotbar || slot.boundItem == 0) return;
            if (eventData.button == PointerEventData.InputButton.Right) RequestBind(slot.hotkey, 0);
        }

        static string SlotHint(EquipSlot slot)
        {
            switch (slot)
            {
                case EquipSlot.Primary: return "Fuzis, escopetas, rifles, metralhadoras e bestas. Secundárias também cabem.";
                case EquipSlot.Secondary: return "Submetralhadoras, pistolas, armas brancas e ferramentas.";
                case EquipSlot.Mod1:
                case EquipSlot.Mod2:
                case EquipSlot.Mod3: return "Melhorias achadas em caixas ou compradas no comerciante.";
                case EquipSlot.Relic: return "Relíquias saem dos baús dos chefes. Só uma pode ser usada por vez. Junte todas as do mapa na bancada para criar uma super relíquia.";
                default: return "Arraste uma peça de roupa deste tipo para cá.";
            }
        }

        void OpenContextMenu(ItemView view, Vector2 position)
        {
            ItemStack stack = view.stack;
            ItemDefinition definition = stack.definition;
            if (definition == null) return;
            InventoryRef at = view.location;
            bool inContainer = at.area == InventoryArea.Container;
            bool onGround = at.area == InventoryArea.Ground;
            bool outside = inContainer || onGround;
            bool equipped = at.area == InventoryArea.Equipment;
            tooltip.Hide();
            menuRef = at;
            menuItem = stack.item;
            contextMenu.Begin(definition.displayName, ItemRules.RarityColor(definition.rarity));
            if (!outside) contextMenu.SetHint(KeyHint(definition));
            if (outside) contextMenu.Add("Pegar", () => QuickMove(at));
            if (equipped) contextMenu.Add(InventoryRules.IsClothingSlot(at.slot) ? "Tirar" : "Desequipar", () => Use(at));
            else if (!outside && definition.isConsumable) contextMenu.Add("Usar", () => Use(at));
            else if (!outside && TreasureSystem.IsMap(definition)) contextMenu.Add("Abrir o mapa", () => Game.ui.OpenTreasure(stack.data));
            else if (InventoryRules.IsEquippable(definition)) contextMenu.Add("Equipar", () => EquipFrom(at, definition));
            if (!onGround && FindFusePair(at, stack, out InventoryRef fuseFrom, out InventoryRef fuseTo)) contextMenu.Add("Juntar com outra igual: nível " + (ItemLevels.Level(definition, stack) + 1), () => RequestMove(fuseFrom, fuseTo, false, 1));
            if (!ReferenceEquals(attached, null) && !inContainer) contextMenu.Add("Guardar em " + ContainerTitle(), () => MoveToContainer(at, stack));
            if (!equipped && !onGround && stack.amount > 1) contextMenu.Add("Dividir ao meio", () => Split(at));
            if (!outside)
            {
                int key = KeyFor(stack.item);
                if (key > 0)
                {
                    contextMenu.Add("Remover atalho (" + key + ")", () => RequestBind(key, 0));
                }
                else if (!equipped && InventoryModel.CanUseKey(definition, InventoryRules.firstBindableKey, out string refusal))
                {
                    int free = FreeKey();
                    if (free > 0) contextMenu.Add("Atalho na tecla " + free, () => RequestBind(free, stack.item));
                }
            }
            if (!onGround)
            {
                if (stack.amount > 1) contextMenu.Add("Largar 1", () => RequestDrop(at, 1));
                contextMenu.Add(stack.amount > 1 ? "Largar tudo (" + stack.amount + ")" : "Largar no chão", () => RequestDrop(at, stack.amount));
            }
            contextMenu.Show(position);
            Sfx.Play(SfxId.UiMove, 0.35f);
        }

        bool FindFusePair(InventoryRef at, ItemStack stack, out InventoryRef from, out InventoryRef to)
        {
            from = at;
            to = at;
            for (int i = 0; i < InventoryRules.modSlots.Length; i++)
            {
                InventoryRef slot = InventoryRef.AtEquip(InventoryRules.modSlots[i]);
                if (slot.Equals(at) || !ItemLevels.CanFuse(equipment[(int)slot.slot], stack)) continue;
                to = slot;
                return true;
            }
            for (int i = 0; i < InventoryRules.pageOrder.Length; i++)
            {
                InventoryPage page = InventoryRules.pageOrder[i];
                if (!FindFuseEntry(pageData[(int)page], stack, at.area == InventoryArea.Page && at.page == page ? at : default, at.area == InventoryArea.Page && at.page == page, out InventoryEntry entry)) continue;
                from = InventoryRef.AtPage(page, entry.x, entry.y);
                return true;
            }
            if (ReferenceEquals(attached, null) || !FindFuseEntry(containerData, stack, at, at.area == InventoryArea.Container, out InventoryEntry stored)) return false;
            from = InventoryRef.AtContainer(stored.x, stored.y);
            return true;
        }

        static bool FindFuseEntry(InventoryGridData data, ItemStack stack, InventoryRef at, bool sameGrid, out InventoryEntry found)
        {
            found = default;
            int skip = sameGrid ? data.EntryAt(at.x, at.y) : -1;
            for (int i = 0; i < data.entries.Count; i++)
            {
                if (i == skip || data.entries[i].isEmpty || !ItemLevels.CanFuse(data.entries[i].stack, stack)) continue;
                found = data.entries[i];
                return true;
            }
            return false;
        }

        void Activate(InventoryRef at, ItemStack stack)
        {
            if (at.area == InventoryArea.Container || at.area == InventoryArea.Ground)
            {
                QuickMove(at);
                return;
            }
            ItemDefinition definition = stack.definition;
            if (at.area == InventoryArea.Equipment || (definition != null && (definition.isConsumable || InventoryRules.IsEquippable(definition))))
            {
                Use(at);
                return;
            }
            if (TreasureSystem.IsMap(definition))
            {
                Game.ui.OpenTreasure(stack.data);
                return;
            }
            Feedback("Esse item não pode ser usado assim", false);
        }

        void Use(InventoryRef at) => InventoryBridge.Use(at, attached);

        void EquipFrom(InventoryRef at, ItemDefinition definition)
        {
            if (at.area == InventoryArea.Page)
            {
                Use(at);
                return;
            }
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            if (inventory != null && inventory.model.TryChooseSlot(definition, out EquipSlot slot)) RequestMove(at, InventoryRef.AtEquip(slot), false, 1);
        }

        void QuickMove(InventoryRef at)
        {
            if (!TryGetStack(at, out ItemStack stack, out bool stackRotated, out int stackIndex)) return;
            if (at.area == InventoryArea.Ground)
            {
                TakeFromGround(at, stack);
                return;
            }
            if (at.area == InventoryArea.Container)
            {
                if (!MoveToInventory(at, stack)) Feedback("Sem espaço no inventário", true);
                return;
            }
            if (!ReferenceEquals(attached, null))
            {
                if (!MoveToContainer(at, stack)) Feedback("Não cabe em " + ContainerTitle(), true);
                return;
            }
            if (at.area == InventoryArea.Equipment || InventoryRules.IsEquippable(stack.definition)) Use(at);
        }

        void TakeFromGround(InventoryRef at, ItemStack stack)
        {
            if (!nearby.TryGet(at.x, at.y, out GroundItemRef source, out ulong key)) return;
            if (!InventoryBridge.TakeGround(source, ItemLocation.AnyInInventory(), stack.amount)) return;
            BeginPending();
        }

        bool MoveToInventory(InventoryRef from, ItemStack stack)
        {
            var inventory = InventoryBridge.LocalInventory();
            if (inventory == null || !InventoryBridge.TryLocation(from, false, attached, out ItemLocation source)) return false;
            // Only the server sees all the slots opened by a previous pickup in the same batch.
            inventory.RequestMoveRpc(source, ItemLocation.AnyInInventory(), (ushort)stack.amount);
            BeginPending();
            return true;
        }

        bool MoveToContainer(InventoryRef from, ItemStack stack)
        {
            int remaining = stack.amount;
            bool moved = false;
            for (int guard = 0; guard < 12 && remaining > 0; guard++)
            {
                InventoryRef to;
                bool rotated;
                int room;
                int target = containerData.FindMergeTarget(stack, -1);
                if (target >= 0)
                {
                    InventoryEntry entry = containerData.entries[target];
                    to = InventoryRef.AtContainer(entry.x, entry.y);
                    rotated = entry.rotated;
                    room = InventoryRules.MaxStack(entry.stack) - entry.stack.amount;
                }
                else
                {
                    Vector2Int size = InventoryRules.Footprint(stack, false);
                    if (!containerData.TryFindSpot(size.x, size.y, out int x, out int y, out rotated)) break;
                    to = InventoryRef.AtContainer(x, y);
                    room = int.MaxValue;
                }
                int amount = Mathf.Min(remaining, room);
                if (!RequestMove(from, to, rotated, amount)) break;
                remaining -= amount;
                moved = true;
            }
            return moved;
        }

        public void TakeAll()
        {
            if (ReferenceEquals(attached, null)) return;
            takeBuffer.Clear();
            for (int i = 0; i < containerData.entries.Count; i++)
            {
                if (!containerData.entries[i].isEmpty) takeBuffer.Add(containerData.entries[i]);
            }
            batching = true;
            for (int i = 0; i < takeBuffer.Count; i++)
            {
                InventoryEntry entry = takeBuffer[i];
                MoveToInventory(InventoryRef.AtContainer(entry.x, entry.y), entry.stack);
            }
            batching = false;
            takeBuffer.Clear();
            RenderAll();
        }

        void Split(InventoryRef at)
        {
            if (!TryGetStack(at, out ItemStack stack, out bool stackRotated, out int stackIndex) || stack.amount < 2) return;
            int half = stack.amount / 2;
            Vector2Int size = InventoryRules.Footprint(stack, false);
            InventoryGridData own = DataFor(at);
            if (own != null && own.TryFindSpot(size.x, size.y, out int x, out int y, out bool rotated))
            {
                RequestMove(at, at.area == InventoryArea.Container ? InventoryRef.AtContainer(x, y) : InventoryRef.AtPage(at.page, x, y), rotated, half);
                return;
            }
            if (at.area == InventoryArea.Page)
            {
                for (int i = 0; i < InventoryRules.pageOrder.Length; i++)
                {
                    InventoryPage page = InventoryRules.pageOrder[i];
                    InventoryGridData data = pageData[(int)page];
                    if (!data.exists || !data.TryFindSpot(size.x, size.y, out int px, out int py, out bool pageRotated)) continue;
                    RequestMove(at, InventoryRef.AtPage(page, px, py), pageRotated, half);
                    return;
                }
            }
            Feedback("Sem espaço para dividir", true);
        }

        public bool RequestMove(InventoryRef from, InventoryRef to, bool rotated, int amount)
        {
            if (!TryGetStack(from, out ItemStack stack, out bool fromRotated, out int fromIndex)) return false;
            amount = Mathf.Clamp(amount, 1, stack.amount);
            if (to.area == InventoryArea.Ground) return MoveToGround(from, to, stack, rotated, amount);
            int before = changeCount;
            GroundItemRef ground = default;
            ulong key = 0;
            if (from.area == InventoryArea.Ground && !nearby.TryGet(from.x, from.y, out ground, out key)) return false;
            bool sent = from.area == InventoryArea.Ground ? InventoryBridge.TakeGround(ground, to, rotated, amount, attached) : InventoryBridge.Move(from, to, rotated, amount, attached);
            if (!sent)
            {
                Feedback("Não foi possível mover o item", true);
                return false;
            }
            if (changeCount != before) ReadData();
            else
            {
                Predict(from, fromIndex, stack, to, rotated, amount);
                if (from.area == InventoryArea.Ground && amount >= stack.amount) nearby.Hide(key);
                BeginPending();
            }
            if (!batching)
            {
                Sfx.Play(SfxId.InventoryMove, 0.6f);
                RenderAll();
            }
            return true;
        }

        bool MoveToGround(InventoryRef from, InventoryRef to, ItemStack stack, bool rotated, int amount)
        {
            if (from.area == InventoryArea.Ground)
            {
                if (!nearby.TryGet(from.x, from.y, out GroundItemRef source, out ulong key)) return false;
                nearby.Arrange(key, to.x, to.y, rotated);
                Sfx.Play(SfxId.InventoryMove, 0.5f);
                Refresh();
                return true;
            }
            nearby.WishFor(stack.item, to.x, to.y, rotated);
            RequestDrop(from, amount);
            return true;
        }

        void Predict(InventoryRef from, int fromIndex, ItemStack stack, InventoryRef to, bool rotated, int amount)
        {
            if (to.area == InventoryArea.Equipment)
            {
                int slot = (int)to.slot;
                if (slot < 0 || slot >= equipment.Length) return;
                if (ItemLevels.CanFuse(equipment[slot], stack))
                {
                    RemoveFromSource(from, fromIndex, stack, 1);
                    equipment[slot] = ItemLevels.Fused(equipment[slot]);
                    return;
                }
                if (!equipment[slot].isEmpty) return;
                RemoveFromSource(from, fromIndex, stack, amount);
                equipment[slot] = stack.WithAmount(amount);
                return;
            }
            InventoryGridData target = DataFor(to);
            if (target == null) return;
            int existing = target.EntryAt(to.x, to.y);
            bool sameEntry = existing >= 0 && existing == fromIndex && SameData(from, to);
            if (existing >= 0 && !sameEntry)
            {
                if (!target.TryGet(existing, out InventoryEntry entry) || !InventoryRules.CanCombine(entry.stack, stack)) return;
                if (ItemLevels.CanFuse(entry.stack, stack))
                {
                    RemoveFromSource(from, fromIndex, stack, 1);
                    target.SetStack(existing, ItemLevels.Fused(entry.stack));
                    return;
                }
                int moved = Mathf.Min(amount, InventoryRules.MaxStack(entry.stack) - entry.stack.amount);
                if (moved <= 0) return;
                RemoveFromSource(from, fromIndex, stack, moved);
                target.SetAmount(existing, entry.stack.amount + moved);
                return;
            }
            RemoveFromSource(from, fromIndex, stack, amount);
            Vector2Int size = InventoryRules.Footprint(stack, rotated);
            if (target.CanPlace(to.x, to.y, size.x, size.y, -1)) target.Add(to.x, to.y, rotated, stack.WithAmount(amount));
        }

        void RemoveFromSource(InventoryRef from, int index, ItemStack stack, int amount)
        {
            int remainder = stack.amount - amount;
            if (from.area == InventoryArea.Equipment)
            {
                int slot = (int)from.slot;
                if (slot >= 0 && slot < equipment.Length) equipment[slot] = remainder > 0 ? stack.WithAmount(remainder) : ItemStack.empty;
                return;
            }
            InventoryGridData source = DataFor(from);
            if (source != null) source.SetAmount(index, remainder);
        }

        public void RequestDrop(InventoryRef from, int amount)
        {
            if (!TryGetStack(from, out ItemStack stack, out bool fromRotated, out int index)) return;
            if (from.area == InventoryArea.Ground)
            {
                Feedback("Esse item já está no chão", false);
                return;
            }
            amount = Mathf.Clamp(amount, 1, stack.amount);
            int before = changeCount;
            if (!InventoryBridge.Drop(from, amount, attached)) return;
            if (changeCount != before) ReadData();
            else
            {
                RemoveFromSource(from, index, stack, amount);
                BeginPending();
            }
            ItemDefinition definition = stack.definition;
            if (definition != null) Feedback("Largou " + definition.displayName + (amount > 1 ? " ×" + amount : ""), false);
            RenderAll();
        }

        public void RequestBind(int key, ushort item)
        {
            if (!InventoryRules.IsBindableKey(key)) return;
            ItemDefinition definition = item != 0 && Game.items != null ? Game.items.Get(item) : null;
            if (item != 0 && !InventoryModel.CanUseKey(definition, key, out string reason))
            {
                Feedback(reason, true);
                return;
            }
            if (!InventoryBridge.BindHotbar(key, item)) return;
            for (int k = InventoryRules.firstBindableKey; k <= InventoryRules.lastBindableKey; k++)
            {
                if (item != 0 && bindings[k] == item) bindings[k] = 0;
            }
            bindings[key] = item;
            Feedback(definition == null ? "Atalho " + key + " liberado" : "Atalho " + key + ": " + definition.displayName, false);
            RenderAll();
        }

        void BeginPending()
        {
            pending = true;
            pendingUntil = Time.unscaledTime + pendingTimeout;
        }

        public void Feedback(string text, bool error)
        {
            ShowNotice(text, error ? InventoryUi.dangerColor : UiTheme.accent);
            if (error) Sfx.Play(SfxId.UiError, 0.45f);
        }

        void HideNotice()
        {
            feedbackUntil = 0f;
            noticeBack.gameObject.SetActive(false);
        }

        public void ShowNotice(string text, Color color)
        {
            if (feedbackLabel == null) return;
            if (tab == ScreenTab.Crafting && isOpen)
            {
                craftingScreen.ShowNotice(text, color);
                return;
            }
            feedbackLabel.text = text;
            feedbackLabel.color = color;
            noticeBack.gameObject.SetActive(true);
            noticeBack.sizeDelta = new Vector2(Mathf.Clamp(UiCoreStyle.Measure(feedbackLabel, text).x + 48f, 240f, 1200f), 40f);
            feedbackUntil = Time.unscaledTime + 2.6f;
        }

        public void ShowTooltip(object source, ItemDefinition definition, ItemStack stack, TooltipContext context, Vector2 screenPosition)
        {
            if (isDragging || contextMenu.isOpen) return;
            pointer = screenPosition;
            tooltip.ShowItem(source, definition, stack, context, screenPosition);
        }

        public void HideTooltip(object source)
        {
            if (tooltip != null) tooltip.HideFor(source);
        }

        public void AutoScroll(Vector2 screenPosition)
        {
            ScrollNear(pageScroll, screenPosition);
            if (!ReferenceEquals(attached, null)) ScrollNear(containerView.scroll, screenPosition);
            ScrollNear(nearbyView.scroll, screenPosition);
        }

        void ScrollNear(ScrollRect scroll, Vector2 screenPosition)
        {
            if (scroll == null || !scroll.isActiveAndEnabled) return;
            RectTransform viewport = scroll.viewport;
            if (!InventoryUi.ScreenToLocal(viewport, screenPosition, eventCamera, out Vector2 local)) return;
            Rect bounds = viewport.rect;
            if (local.x < bounds.xMin || local.x > bounds.xMax) return;
            float direction = 0f;
            if (local.y > bounds.yMax - 50f && local.y < bounds.yMax + 30f) direction = 1f;
            else if (local.y < bounds.yMin + 50f && local.y > bounds.yMin - 30f) direction = -1f;
            if (direction == 0f) return;
            float overflow = scroll.content.rect.height - bounds.height;
            if (overflow <= 1f) return;
            scroll.verticalNormalizedPosition = Mathf.Clamp01(scroll.verticalNormalizedPosition + direction * 700f * Time.unscaledDeltaTime / overflow);
        }
    }
}
