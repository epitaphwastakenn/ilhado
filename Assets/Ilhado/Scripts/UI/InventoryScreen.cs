using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public class InventoryScreen : UiScreen, IPointerMoveHandler
    {
        const float leftWidth = 400f;
        const float centerWidth = 540f;
        const float rightWidth = 616f;
        const float gap = 16f;
        const float columnHeight = 880f;
        const float pendingTimeout = 0.85f;
        const float pageTitleHeight = 30f;

        readonly InventoryGridData[] pageData = new InventoryGridData[5];
        readonly GridView[] pageViews = new GridView[5];
        readonly RectTransform[] pageBlocks = new RectTransform[5];
        readonly TextMeshProUGUI[] pageTitles = new TextMeshProUGUI[5];
        readonly TextMeshProUGUI[] pageInfos = new TextMeshProUGUI[5];
        readonly InventoryGridData containerData = new InventoryGridData();
        readonly ItemStack[] equipment = new ItemStack[13];
        readonly int[] bindings = new int[10];
        readonly List<InventoryEntry> takeBuffer = new List<InventoryEntry>();

        RectTransform host;
        RectTransform window;
        Image background;
        TextMeshProUGUI footerHint;
        EquipmentView equipmentView;
        ContainerView containerView;
        CraftingPanel craftingPanel;
        CraftingScreen craftingScreen;
        RectTransform craftingPage;
        ItemTooltip tooltip;
        ContextMenu contextMenu;
        DragController drag;
        ScrollRect pageScroll;
        RectTransform pageContent;
        TextMeshProUGUI coinsLabel;
        TextMeshProUGUI missingLabel;
        TextMeshProUGUI feedbackLabel;
        InventoryUi.TabButton containerTab;
        InventoryUi.TabButton craftingTab;
        ContainerBase attached;
        object containerToken;
        string shownContainerTitle;
        bool showContainer;
        bool dirty = true;
        bool pending;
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
        CraftingStation openingStation;
        float containerTabWidth = 160f;
        ushort coinItem;

        public ContainerBase container => attached;
        public CraftingScreen crafting => craftingScreen;
        public bool isDragging => drag != null && drag.isDragging;
        public Camera uiCamera => eventCamera;
        public GameObject groundTarget => background != null ? background.gameObject : null;
        public Vector2 pointerPosition => pointer;

        protected override void Build()
        {
            host = InventoryUi.PrepareHost(this);
            for (int i = 0; i < pageData.Length; i++) pageData[i] = new InventoryGridData();
            background = UiKit.Panel(host, "Fundo", UiTheme.overlay);
            UiKit.Stretch(background.rectTransform);
            window = UiKit.CreateRect("Janela", host);
            UiKit.Place(window, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 22f), WindowSize());
            RectTransform left = InventoryUi.Column(window, "Equipamento", 0f, leftWidth, columnHeight);
            equipmentView = EquipmentView.Create(left, this);
            BuildCenter(InventoryUi.Column(window, "Inventario", leftWidth + gap, centerWidth, columnHeight));
            BuildRight(InventoryUi.Column(window, "Lateral", leftWidth + centerWidth + gap * 2f, rightWidth, columnHeight));
            BuildFooter();
            BuildCraftingPage();
            tooltip = ItemTooltip.Create(host);
            contextMenu = ContextMenu.Create(host);
            RectTransform dragLayer = UiKit.CreateRect("Arraste", host);
            UiKit.Stretch(dragLayer);
            drag = dragLayer.gameObject.AddComponent<DragController>();
            drag.Initialize(this, dragLayer);
            Subscribe();
        }

        static Vector2 WindowSize() => new Vector2(leftWidth + centerWidth + rightWidth + gap * 2f, columnHeight);

        void BuildCenter(RectTransform column)
        {
            TextMeshProUGUI header = InventoryUi.Header(column, "Inventário");
            coinsLabel = InventoryUi.HeaderNote((RectTransform)header.transform.parent, "", InventoryUi.coinColor);
            coinsLabel.fontStyle = FontStyles.Bold;
            GroupScreen.AddShortcut(header.transform.parent, new Vector2(178f, 0f));
            pageScroll = InventoryUi.ScrollArea(column, "Paginas", out pageContent);
            UiKit.Stretch((RectTransform)pageScroll.transform, 8f, 6f, InventoryUi.headerHeight + 8f, 8f);
            for (int i = 0; i < InventoryRules.pageOrder.Length; i++)
            {
                InventoryPage page = InventoryRules.pageOrder[i];
                int index = (int)page;
                RectTransform block = UiKit.CreateRect("Pagina" + page, pageContent);
                block.anchorMin = new Vector2(0f, 1f);
                block.anchorMax = new Vector2(1f, 1f);
                block.pivot = new Vector2(0.5f, 1f);
                block.sizeDelta = new Vector2(0f, 100f);
                Image strip = UiKit.Panel(block, "Titulo", new Color(1f, 1f, 1f, 0.05f), false);
                strip.rectTransform.anchorMin = new Vector2(0f, 1f);
                strip.rectTransform.anchorMax = new Vector2(1f, 1f);
                strip.rectTransform.pivot = new Vector2(0.5f, 1f);
                strip.rectTransform.anchoredPosition = Vector2.zero;
                strip.rectTransform.sizeDelta = new Vector2(-12f, pageTitleHeight);
                pageTitles[index] = UiKit.Label(strip.rectTransform, "Nome", InventoryText.PageName(page), UiTheme.smallSize, UiTheme.text);
                pageTitles[index].fontStyle = FontStyles.Bold;
                pageTitles[index].textWrappingMode = TextWrappingModes.NoWrap;
                pageTitles[index].overflowMode = TextOverflowModes.Ellipsis;
                UiKit.Stretch(pageTitles[index].rectTransform, 10f, 130f, 0f, 0f);
                pageInfos[index] = UiKit.Label(strip.rectTransform, "Info", "", UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Right);
                pageInfos[index].textWrappingMode = TextWrappingModes.NoWrap;
                UiKit.Stretch(pageInfos[index].rectTransform, 10f, 10f, 0f, 0f);
                pageViews[index] = GridView.Create(block, "Grade", this, pageData[index], InventoryArea.Page, page);
                pageViews[index].rectTransform.anchoredPosition = new Vector2(6f, -pageTitleHeight - 6f);
                pageBlocks[index] = block;
            }
            missingLabel = UiKit.Label(pageContent, "Faltando", "", UiTheme.smallSize, UiTheme.textDim);
            RectTransform missingRect = missingLabel.rectTransform;
            missingRect.anchorMin = new Vector2(0f, 1f);
            missingRect.anchorMax = new Vector2(1f, 1f);
            missingRect.pivot = new Vector2(0.5f, 1f);
            missingRect.sizeDelta = new Vector2(-24f, 60f);
        }

        void BuildRight(RectTransform column)
        {
            Image bar = UiKit.Panel(column, "Abas", UiTheme.panelHeader, false);
            RectTransform barRect = bar.rectTransform;
            barRect.anchorMin = new Vector2(0f, 1f);
            barRect.anchorMax = new Vector2(1f, 1f);
            barRect.pivot = new Vector2(0.5f, 1f);
            barRect.anchoredPosition = Vector2.zero;
            barRect.sizeDelta = new Vector2(0f, InventoryUi.headerHeight);
            containerTab = InventoryUi.Tab(barRect, "Recipiente", () => SelectRight(true), UiTheme.bodySize);
            craftingTab = InventoryUi.Tab(barRect, "Fabricação", () => ShowCrafting(true, null), UiTheme.bodySize);
            RectTransform body = UiKit.CreateRect("Conteudo", column);
            UiKit.Stretch(body, 0f, 0f, InventoryUi.headerHeight, 0f);
            containerView = ContainerView.Create(body, this, containerData);
            craftingPanel = CraftingPanel.Create(body, this);
            LayoutTabs();
            containerView.gameObject.SetActive(false);
        }

        void BuildCraftingPage()
        {
            Image page = UiKit.Panel(host, "PaginaFabricacao", new Color(0.03f, 0.036f, 0.045f, 0.9f));
            craftingPage = page.rectTransform;
            UiKit.Stretch(craftingPage);
            Image bar = UiKit.Panel(craftingPage, "Abas", UiTheme.panelHeader, false);
            UiKit.Place(bar.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(4096f, 54f));
            InventoryUi.TabButton back = InventoryUi.Tab(craftingPage, "Inventário", () => ShowCrafting(false, null), UiTheme.bodySize);
            UiKit.Place(back.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -2f), new Vector2(160f, 50f));
            InventoryUi.TabButton here = InventoryUi.Tab(craftingPage, "Fabricação", null, UiTheme.bodySize);
            UiKit.Place(here.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(186f, -2f), new Vector2(160f, 50f));
            here.SetSelected(true);
            RectTransform body = UiKit.CreateRect("Corpo", craftingPage);
            UiKit.Stretch(body, 0f, 0f, 54f, 0f);
            craftingScreen = body.gameObject.AddComponent<CraftingScreen>();
            craftingScreen.Build(body);
            craftingPage.gameObject.SetActive(false);
        }

        public void ShowCrafting(bool visible, CraftingStation station)
        {
            craftingPage.gameObject.SetActive(visible);
            window.gameObject.SetActive(!visible);
            footerHint.enabled = !visible;
            if (tooltip != null) tooltip.Hide();
            if (visible) craftingScreen.Show(station);
            else craftingScreen.Hide();
        }

        void BuildFooter()
        {
            footerHint = UiKit.Label(host, "Dicas", "", UiTheme.tinySize + 1f, UiTheme.textDim, TextAlignmentOptions.Center);
            footerHint.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(footerHint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 14f), new Vector2(1880f, 26f));
            feedbackLabel = UiKit.Label(host, "Aviso", "", UiTheme.bodySize, UiTheme.accent, TextAlignmentOptions.Center);
            feedbackLabel.fontStyle = FontStyles.Bold;
            feedbackLabel.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(feedbackLabel.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 44f), new Vector2(1200f, 30f));
            feedbackLabel.enabled = false;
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
            showContainer = true;
            dirty = true;
            if (!isOpen)
            {
                Open();
                return;
            }
            Sfx.Play(SfxId.ChestOpen, 0.5f);
            SelectRight(true);
            Refresh();
        }

        public void OpenAtStation(CraftingStation station)
        {
            openingStation = station;
            Open();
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
            if (isOpen) SelectRight(false);
            dirty = true;
        }

        protected override void OnOpened()
        {
            footerHint.text = "<b>Arrastar</b> move  ·  <b>" + GameInput.KeyLabel(GameButton.Reload) +
                "</b> gira  ·  <b>Ctrl</b>+arrastar divide  ·  <b>Shift</b>+clique transfere/equipa  ·  <b>Duplo clique</b> usa  ·  <b>Botão direito</b> opções, e um <b>número</b> põe o item na tecla  ·  Soltar fora da janela larga no chão";
            eventCamera = InventoryUi.EventCamera(this);
            coinItem = Game.items != null ? Game.items.IndexOf("coin") : (ushort)0;
            InventoryUi.FitWindow(window, host, WindowSize(), 40f);
            feedbackUntil = 0f;
            feedbackLabel.enabled = false;
            ReadData();
            SelectRight(!ReferenceEquals(attached, null));
            RenderAll();
            ShowCrafting(openingStation != null, openingStation);
            openingStation = null;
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
            ShowCrafting(false, null);
            Detach(true);
            Sfx.Play(SfxId.UiClose, 0.45f);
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
            InventoryUi.FitWindow(window, host, WindowSize(), 40f);
            if (drag != null) drag.Tick();
            PollContainer();
            HandleNumberKeys();
            float now = Time.unscaledTime;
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
                    feedbackLabel.enabled = false;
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
            if (at.area == InventoryArea.Container)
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
            for (int key = 0; key < bindings.Length; key++) bindings[key] = InventoryBridge.Binding(inventory, key);
            heldValid = InventoryBridge.TryGetHeld(inventory, out heldRef);
        }

        void RenderAll()
        {
            if (batching) return;
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            LayoutPages();
            equipmentView.Render(equipment, bindings, inventory);
            if (!ReferenceEquals(attached, null)) containerView.Render(ContainerTitle());
            if (craftingPanel.gameObject.activeSelf) craftingPanel.Refresh(inventory);
            int coins = coinItem != 0 ? InventoryBridge.Count(inventory, coinItem) : 0;
            InventoryUi.SetText(coinsLabel, "● " + InventoryUi.Coins(coins));
            LayoutTabs();
            RefreshHoveredTooltip();
        }

        void LayoutPages()
        {
            float y = 6f;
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
                float height = pageTitleHeight + 6f + grid.size.y + 12f;
                block.anchoredPosition = new Vector2(0f, -y);
                block.sizeDelta = new Vector2(0f, height);
                y += height + 6f;
                InventoryUi.SetText(pageTitles[index], PageTitle(page));
                InventoryUi.SetText(pageInfos[index], InventoryText.Size(data.width, data.height) + "  ·  " + data.usedCells + "/" + data.width * data.height);
                pageInfos[index].color = data.usedCells >= data.width * data.height ? InventoryUi.dangerColor : UiTheme.textDim;
            }
            string missing = MissingText();
            InventoryUi.SetText(missingLabel, missing);
            missingLabel.rectTransform.anchoredPosition = new Vector2(0f, -y - 4f);
            pageContent.sizeDelta = new Vector2(0f, y + (missing.Length > 0 ? 70f : 10f));
        }

        string PageTitle(InventoryPage page)
        {
            string name = InventoryText.PageName(page);
            if (!ItemRules.PageFromSlot(SlotOfPage(page), out InventoryPage clothingPage) || clothingPage != page) return name;
            ItemDefinition definition = equipment[(int)SlotOfPage(page)].definition;
            return definition != null ? name + "  <color=" + InventoryUi.Hex(UiTheme.textDim) + ">" + definition.displayName + "</color>" : name;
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
            int count = 0;
            string list = "";
            for (int i = 1; i < InventoryRules.pageOrder.Length; i++)
            {
                InventoryPage page = InventoryRules.pageOrder[i];
                if (pageData[(int)page].exists) continue;
                list += (count > 0 ? ", " : "") + InventoryText.PageName(page).ToLowerInvariant();
                count++;
            }
            if (count == 0) return "";
            return "Sem " + list + ".\nVista roupas e mochilas para carregar mais coisas.";
        }

        string ContainerTitle() => InventoryBridge.ContainerTitle(attached);

        void SelectRight(bool wantContainer)
        {
            bool hasContainer = !ReferenceEquals(attached, null);
            showContainer = wantContainer && hasContainer;
            if (containerView.gameObject.activeSelf != showContainer) containerView.gameObject.SetActive(showContainer);
            if (craftingPanel.gameObject.activeSelf == showContainer) craftingPanel.gameObject.SetActive(!showContainer);
            LayoutTabs();
            if (showContainer) containerView.Render(ContainerTitle());
            else craftingPanel.Refresh(InventoryBridge.LocalInventory());
        }

        void LayoutTabs()
        {
            bool hasContainer = !ReferenceEquals(attached, null);
            containerTab.SetVisible(hasContainer);
            float x = 8f;
            if (hasContainer)
            {
                string title = ContainerTitle();
                if (shownContainerTitle != title)
                {
                    shownContainerTitle = title;
                    containerTab.label.text = title;
                    containerTabWidth = Mathf.Clamp(containerTab.label.GetPreferredValues(title).x + 36f, 120f, 340f);
                }
                UiKit.Place(containerTab.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, 0f), new Vector2(containerTabWidth, InventoryUi.headerHeight));
                x += containerTabWidth + 6f;
            }
            UiKit.Place(craftingTab.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, 0f), new Vector2(170f, InventoryUi.headerHeight));
            containerTab.SetSelected(showContainer);
            craftingTab.SetSelected(!showContainer);
        }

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
                default:
                    return null;
            }
        }

        static bool SameData(InventoryRef a, InventoryRef b)
        {
            if (a.area != b.area || a.area == InventoryArea.Equipment) return false;
            return a.area == InventoryArea.Container || a.page == b.page;
        }

        public bool CanRemove(InventoryRef at)
        {
            if (at.area != InventoryArea.Equipment) return true;
            if (!ItemRules.PageFromSlot(at.slot, out InventoryPage page)) return true;
            return pageData[(int)page].itemCount == 0;
        }

        public bool CanEquipTo(InventoryRef source, ItemStack stack, EquipSlot slot)
        {
            if (source.area == InventoryArea.Equipment && source.slot == slot) return false;
            if (!InventoryRules.CanEquip(stack.definition, slot)) return false;
            if (!CanRemove(source)) return false;
            if (ItemRules.PageFromSlot(slot, out InventoryPage page) && !equipment[(int)slot].isEmpty && pageData[(int)page].itemCount > 0) return false;
            return true;
        }

        public bool CanPlaceInto(InventoryRef source, GridView grid)
        {
            if (!CanRemove(source)) return false;
            if (source.area == InventoryArea.Equipment && grid.area == InventoryArea.Page && ItemRules.PageFromSlot(source.slot, out InventoryPage page) && page == grid.page) return false;
            return true;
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
            drag.Begin(view, eventData, InventoryInput.ctrlHeld);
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
                case EquipSlot.Primary: return "Qualquer arma: fuzis, escopetas, rifles, submetralhadoras, metralhadoras, bestas, pistolas ou armas brancas.";
                case EquipSlot.Secondary: return "Pistolas, armas brancas e ferramentas.";
                case EquipSlot.Mod1:
                case EquipSlot.Mod2:
                case EquipSlot.Mod3: return "Melhorias achadas em caixas ou compradas no comerciante.";
                case EquipSlot.Relic: return "Relíquias saem dos baús dos chefes. A cada 2 minutos, a posição de quem carrega uma aparece no mapa de todos por alguns segundos.";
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
            bool equipped = at.area == InventoryArea.Equipment;
            tooltip.Hide();
            menuRef = at;
            menuItem = stack.item;
            contextMenu.Begin(definition.displayName, ItemRules.RarityColor(definition.rarity));
            if (!inContainer) contextMenu.SetHint(KeyHint(definition));
            if (equipped) contextMenu.Add("Desequipar", () => Use(at));
            else if (!inContainer && definition.isConsumable) contextMenu.Add("Usar", () => Use(at));
            else if (!inContainer && InventoryRules.IsEquippable(definition)) contextMenu.Add("Equipar", () => Use(at));
            if (!ReferenceEquals(attached, null)) contextMenu.Add(inContainer ? "Pegar" : "Guardar em " + ContainerTitle(), () => QuickMove(at));
            if (!equipped && stack.amount > 1) contextMenu.Add("Dividir ao meio", () => Split(at));
            if (!inContainer)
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
                if (stack.amount > 1) contextMenu.Add("Largar 1", () => RequestDrop(at, 1));
                contextMenu.Add(stack.amount > 1 ? "Largar tudo (" + stack.amount + ")" : "Largar no chão", () => RequestDrop(at, stack.amount));
            }
            contextMenu.Show(position);
            Sfx.Play(SfxId.UiMove, 0.35f);
        }

        void Activate(InventoryRef at, ItemStack stack)
        {
            if (at.area == InventoryArea.Container)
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
            Feedback("Esse item não pode ser usado assim", false);
        }

        void Use(InventoryRef at)
        {
            if (at.area == InventoryArea.Equipment && !CanRemove(at))
            {
                Feedback("Esvazie a roupa antes de tirá-la", true);
                return;
            }
            InventoryBridge.Use(at, attached);
        }

        void QuickMove(InventoryRef at)
        {
            if (!TryGetStack(at, out ItemStack stack, out bool stackRotated, out int stackIndex)) return;
            if (at.area == InventoryArea.Container)
            {
                if (!MoveToInventory(at, stack)) Feedback("Sem espaço no inventário", true);
                return;
            }
            if (!ReferenceEquals(attached, null))
            {
                if (!CanRemove(at))
                {
                    Feedback("Esvazie a roupa antes de tirá-la", true);
                    return;
                }
                if (!MoveToContainer(at, stack)) Feedback("Não cabe em " + ContainerTitle(), true);
                return;
            }
            if (at.area == InventoryArea.Equipment || InventoryRules.IsEquippable(stack.definition)) Use(at);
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
            if (at.area != InventoryArea.Container)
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
            int before = changeCount;
            if (!InventoryBridge.Move(from, to, rotated, amount, attached))
            {
                Feedback("Não foi possível mover o item", true);
                return false;
            }
            if (changeCount != before) ReadData();
            else
            {
                Predict(from, fromIndex, stack, to, rotated, amount);
                BeginPending();
            }
            if (!batching)
            {
                Sfx.Play(SfxId.InventoryMove, 0.6f);
                RenderAll();
            }
            return true;
        }

        void Predict(InventoryRef from, int fromIndex, ItemStack stack, InventoryRef to, bool rotated, int amount)
        {
            if (to.area == InventoryArea.Equipment)
            {
                int slot = (int)to.slot;
                if (slot < 0 || slot >= equipment.Length || !equipment[slot].isEmpty) return;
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
                if (!target.TryGet(existing, out InventoryEntry entry) || !InventoryRules.CanMerge(entry.stack, stack)) return;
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
            if (from.area == InventoryArea.Container)
            {
                Feedback("Pegue o item antes de largar", true);
                return;
            }
            if (!CanRemove(from))
            {
                Feedback("Esvazie a roupa antes de largá-la", true);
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

        public void ShowNotice(string text, Color color)
        {
            if (feedbackLabel == null) return;
            feedbackLabel.text = text;
            feedbackLabel.color = color;
            feedbackLabel.enabled = true;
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
            if (showContainer && containerView != null) ScrollNear(containerView.scroll, screenPosition);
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
