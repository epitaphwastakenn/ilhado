using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public class TraderScreen : UiScreen, IPointerMoveHandler
    {
        const float windowWidth = 1180f;
        const float windowHeight = 820f;
        const float rowHeight = 76f;
        const float rowGap = 5f;
        const float tabsHeight = 48f;
        const float fameHeight = 58f;
        const float sellRate = 0.4f;
        const float maxDistance = 8f;

        class Row
        {
            public RectTransform rect;
            public Image background;
            public InventoryUi.ItemIcon icon;
            public TextMeshProUGUI title;
            public TextMeshProUGUI detail;
            public TextMeshProUGUI amount;
            public TextMeshProUGUI price;
            public TextMeshProUGUI oldPrice;
            public Image coin;
            public Button primary;
            public Button secondary;
            public TextMeshProUGUI primaryLabel;
            public int index;
            public ItemDefinition definition;
            public ItemStack stack;
            public InventoryRef location;
            public int value;
            public bool waiting;
            public float waitingUntil;
            public float flash;
            public bool hovered;
        }

        readonly List<Row> buyRows = new List<Row>();
        readonly List<Row> sellRows = new List<Row>();
        readonly InventoryGridData scratch = new InventoryGridData();
        readonly Dictionary<ushort, float> unitPrices = new Dictionary<ushort, float>();
        RectTransform host;
        RectTransform window;
        TextMeshProUGUI titleLabel;
        UiCoins purse;
        TextMeshProUGUI statusLabel;
        TextMeshProUGUI emptyLabel;
        InventoryUi.TabButton buyTab;
        InventoryUi.TabButton sellTab;
        ScrollRect scroll;
        RectTransform content;
        ItemTooltip tooltip;
        Trader trader;
        ShopCatalog catalog;
        ShopCatalog builtCatalog;
        Vector2 pointer;
        bool selling;
        bool dirty;
        bool subscribed;
        ushort coinItem;
        int coins;
        int sellCount;
        float statusUntil;
        RectTransform famePanel;
        Image fameStripe;
        Image fameSkull;
        TextMeshProUGUI fameTitle;
        TextMeshProUGUI fameNote;
        int shownFame = int.MinValue;
        int shownBounty = int.MinValue;
        bool shownPvp;
        bool shownRest;

        public Trader currentTrader => trader;

        protected override void Build()
        {
            host = InventoryUi.PrepareHost(this);
            UiCoreStyle.Overlay(host, UiTheme.overlay);
            window = InventoryUi.Window(host, "Comerciante", new Vector2(windowWidth, windowHeight));
            titleLabel = UiCoreStyle.Header(window, "Comerciante");
            var header = (RectTransform)titleLabel.transform.parent;
            UiCoreStyle.CloseButton(header, Close);
            purse = UiCoins.Create(header);
            var right = new Vector2(1f, 0.5f);
            UiKit.Place(purse.rect, right, right, new Vector2(-66f, 1f), purse.rect.sizeDelta);
            Image bar = UiKit.Panel(window, "Abas", UiTheme.panelInset, false);
            RectTransform barRect = UiCoreStyle.Top(bar.rectTransform, tabsHeight);
            barRect.anchoredPosition = new Vector2(0f, -UiCoreStyle.headerHeight);
            barRect.sizeDelta = new Vector2(-4f, tabsHeight);
            buyTab = InventoryUi.Tab(barRect, "Comprar", () => SetSelling(false), UiTheme.bodySize);
            UiKit.Place(buyTab.rect, Vector2.zero, Vector2.zero, new Vector2(8f, 0f), new Vector2(150f, tabsHeight));
            sellTab = InventoryUi.Tab(barRect, "Vender", () => SetSelling(true), UiTheme.bodySize);
            UiKit.Place(sellTab.rect, Vector2.zero, Vector2.zero, new Vector2(162f, 0f), new Vector2(150f, tabsHeight));
            statusLabel = UiCoreStyle.HeaderNote(barRect, "", UiTheme.textDim);
            scroll = UiCoreStyle.ScrollArea(window, "Lista", out content);
            UiKit.Stretch((RectTransform)scroll.transform, UiTheme.gapLarge, UiTheme.gapSmall, UiCoreStyle.headerHeight + tabsHeight + UiTheme.gap, UiTheme.gapLarge);
            BuildFame();
            emptyLabel = UiKit.Label(window, "Vazio", "", UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(emptyLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(800f, 80f));
            emptyLabel.enabled = false;
            tooltip = ItemTooltip.Create(host);
            if (!subscribed)
            {
                subscribed = true;
                GameEvents.localInventoryChanged += HandleInventoryChanged;
            }
        }

        void BuildFame()
        {
            famePanel = UiKit.Panel(window, "Reputacao", UiTheme.row, false).rectTransform;
            UiCoreStyle.TopLeft(famePanel, UiTheme.gapLarge, UiCoreStyle.headerHeight + tabsHeight + UiTheme.gap, windowWidth - UiTheme.gapLarge * 2f, fameHeight);
            fameStripe = UiKit.Panel(famePanel, "Faixa", UiTheme.good, false);
            UiCoreStyle.LeftStripe(fameStripe.rectTransform, 4f);
            fameSkull = UiKit.Icon(famePanel, "Caveira", UiIcons.Get(UiIcon.Skull));
            fameSkull.color = UiTheme.bad;
            UiKit.Place(fameSkull.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(34f, 0f), new Vector2(36f, 36f));
            fameTitle = UiCoreStyle.Line(UiKit.Label(famePanel, "Titulo", string.Empty, UiTheme.smallSize, UiTheme.text));
            fameTitle.fontStyle = FontStyles.Bold;
            fameNote = UiCoreStyle.Line(UiKit.Label(famePanel, "Nota", string.Empty, UiTheme.tinySize, UiTheme.textSoft));
        }

        void ShowFame()
        {
            PlayerAgent player = Game.localPlayer;
            shownFame = player != null ? player.reputation.Value : 0;
            shownBounty = player != null ? player.bounty.Value : 0;
            shownPvp = DamageSystem.pvpEnabled;
            shownRest = Game.localPlayer != null && Game.localPlayer.bountyRests.Value;
            int discount = Reputation.Discount(shownFame);
            bool dressed = selling && MafiaRules.SellFactor(player) > 1f;
            bool visible = discount > 0 && !selling || dressed;
            bool risky = visible && !dressed && shownFame < 0 && shownPvp;
            UiKit.SetActive(famePanel, visible);
            UiKit.Stretch((RectTransform)scroll.transform, UiTheme.gapLarge, UiTheme.gapSmall, UiCoreStyle.headerHeight + tabsHeight + UiTheme.gap + (visible ? fameHeight + UiTheme.gapSmall : 0f), UiTheme.gapLarge);
            if (!visible) return;
            fameStripe.color = Reputation.ColorOf(shownFame);
            fameSkull.enabled = risky;
            float left = risky ? 66f : 20f;
            UiKit.Stretch(fameTitle.rectTransform, left, 14f, 8f, 26f);
            UiKit.Stretch(fameNote.rectTransform, left, 14f, 32f, 6f);
            if (dressed)
            {
                fameStripe.color = UiTheme.good;
                fameTitle.text = UiKit.Colored("Vendas " + Mathf.RoundToInt(MafiaRules.sellBonus * 100f) + "% mais caras", UiTheme.good) + "   Família Bellacorte";
                fameNote.text = "Ninguém pechincha com esse chapéu.";
                return;
            }
            fameTitle.text = UiKit.Colored(discount + "% de desconto", UiTheme.good) + "   " + Reputation.TierName(shownFame) + " (" + Reputation.Signed(shownFame) + " de reputação)";
            if (!risky) fameNote.text = shownFame > 0 ? "Sua boa fama abre portas por aqui." : "O preço do medo.";
            else if (shownBounty > 0) fameNote.text = "Já há uma recompensa de " + InventoryUi.Thousands(shownBounty) + " moedas pela sua cabeça.";
            else if (shownRest) fameNote.text = "Acabaram de cobrar a sua cabeça. Por enquanto ninguém anuncia outra recompensa.";
            else fameNote.text = "Risco: " + UiKit.Colored(Mathf.RoundToInt(Reputation.BountyRisk(shownFame) * 100f) + "% de chance por compra", UiTheme.bad) + " de anunciarem " + UiKit.Colored(InventoryUi.Thousands(Reputation.BountyValue(shownFame)) + " moedas", InventoryUi.coinColor) + " pela sua cabeça.";
        }

        bool FameChanged()
        {
            PlayerAgent player = Game.localPlayer;
            return player != null && (player.reputation.Value != shownFame || player.bounty.Value != shownBounty || DamageSystem.pvpEnabled != shownPvp || player.bountyRests.Value != shownRest);
        }

        int CostOf(Row row, int quantity) => trader != null ? trader.PriceFor(Game.localPlayer, row.index, quantity) : row.value * quantity;

        protected override void OnDestroy()
        {
            if (subscribed)
            {
                subscribed = false;
                GameEvents.localInventoryChanged -= HandleInventoryChanged;
            }
            base.OnDestroy();
        }

        public void Open(Trader target)
        {
            trader = target;
            selling = false;
            if (isOpen)
            {
                Rebuild();
                return;
            }
            Open();
        }

        protected override void OnOpened()
        {
            coinItem = Game.items != null ? Game.items.IndexOf("coin") : (ushort)0;
            InventoryUi.FitWindow(window, host, new Vector2(windowWidth, windowHeight), 40f);
            statusUntil = 0f;
            statusLabel.text = "";
            Rebuild();
            scroll.verticalNormalizedPosition = 1f;
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            tooltip.Hide();
            trader = null;
            Sfx.Play(SfxId.UiClose, 0.45f);
        }

        void HandleInventoryChanged()
        {
            dirty = true;
        }

        void Update()
        {
            if (!isOpen) return;
            InventoryUi.FitWindow(window, host, new Vector2(windowWidth, windowHeight), 40f);
            if (trader == null || !trader.IsSpawned)
            {
                Close();
                return;
            }
            PlayerAgent player = Game.localPlayer;
            if (player == null || !player.isAlive || (player.transform.position - trader.transform.position).sqrMagnitude > maxDistance * maxDistance)
            {
                Close();
                return;
            }
            if (statusUntil > 0f && Time.unscaledTime > statusUntil)
            {
                statusUntil = 0f;
                statusLabel.text = "";
            }
            if (FameChanged()) dirty = true;
            AnimateRows(buyRows, buyRows.Count);
            AnimateRows(sellRows, sellCount);
        }

        void LateUpdate()
        {
            if (isOpen && dirty) RefreshAll();
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            pointer = eventData.position;
            if (tooltip.isVisible) tooltip.Move(pointer);
        }

        public void ShowTab(bool sell) => SetSelling(sell);

        public int OfferShown(ItemDefinition item)
        {
            for (int i = 0; i < sellCount; i++) if (sellRows[i].definition == item) return sellRows[i].value;
            return 0;
        }

        void SetSelling(bool value)
        {
            if (selling == value) return;
            selling = value;
            tooltip.Hide();
            RefreshAll();
            scroll.verticalNormalizedPosition = 1f;
            Sfx.Play(SfxId.UiMove, 0.4f);
        }

        void Rebuild()
        {
            catalog = InventoryBridge.CatalogOf(trader);
            string name = catalog != null && !string.IsNullOrEmpty(catalog.traderName) ? catalog.traderName : "Comerciante";
            titleLabel.text = name;
            if (builtCatalog != catalog || buyRows.Count == 0) BuildBuyRows();
            RefreshAll();
        }

        void BuildBuyRows()
        {
            builtCatalog = catalog;
            for (int i = 0; i < buyRows.Count; i++) Destroy(buyRows[i].rect.gameObject);
            buyRows.Clear();
            unitPrices.Clear();
            if (catalog == null || catalog.entries == null) return;
            var entries = catalog.entries;
            for (int i = 0; i < entries.Length; i++)
            {
                var entry = entries[i];
                if (InventoryBridge.Missing(entry) || entry.item == null) continue;
                Row row = CreateRow(true);
                row.index = i;
                row.definition = entry.item;
                row.value = Mathf.Max(0, entry.price);
                int bundle = Mathf.Max(1, entry.amount);
                row.stack = new ItemStack(InventoryBridge.ItemIndex(entry.item), bundle);
                row.icon.Set(entry.item);
                row.title.text = entry.item.displayName;
                row.title.color = ItemRules.RarityColor(entry.item.rarity);
                row.detail.text = Detail(entry.item);
                row.amount.text = bundle > 1 ? "×" + bundle : "";
                buyRows.Add(row);
                ushort item = InventoryBridge.ItemIndex(entry.item);
                if (item != 0 && !unitPrices.ContainsKey(item)) unitPrices.Add(item, entry.ResaleUnit(sellRate));
            }
            for (int i = 0; catalog.wanted != null && i < catalog.wanted.Length; i++)
            {
                ShopEntry offer = catalog.wanted[i];
                if (offer == null || offer.item == null) continue;
                ushort item = InventoryBridge.ItemIndex(offer.item);
                if (item != 0 && !unitPrices.ContainsKey(item)) unitPrices.Add(item, offer.ResaleUnit(sellRate));
            }
        }

        static string Detail(ItemDefinition definition)
        {
            string kind = definition.weapon != null ? InventoryText.WeaponName(definition.weapon) : definition.isClothing ? InventoryText.ClothingSlotName(definition.clothingSlot) : InventoryText.CategoryName(definition.category);
            return ItemRules.RarityName(definition.rarity) + " · " + kind + " · " + InventoryText.Size(Mathf.Max(1, definition.width), Mathf.Max(1, definition.height));
        }

        Row CreateRow(bool buying)
        {
            var row = new Row();
            row.background = UiKit.Panel(content, "Linha", UiTheme.row);
            row.rect = row.background.rectTransform;
            row.rect.anchorMin = new Vector2(0f, 1f);
            row.rect.anchorMax = new Vector2(1f, 1f);
            row.rect.pivot = new Vector2(0.5f, 1f);
            row.rect.sizeDelta = new Vector2(0f, rowHeight);
            row.icon = InventoryUi.ItemIcon.Create(row.rect, "Icone", 62f);
            UiKit.Place(row.icon.rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(104f, 62f));
            row.title = InventoryUi.Text(row.rect, "", UiTheme.bodySize, UiTheme.text, new Vector2(128f, -10f), new Vector2(380f, 30f));
            row.title.fontStyle = FontStyles.Bold;
            row.title.textWrappingMode = TextWrappingModes.NoWrap;
            row.title.overflowMode = TextOverflowModes.Ellipsis;
            row.detail = InventoryUi.Text(row.rect, "", UiTheme.smallSize, UiTheme.textDim, new Vector2(128f, -42f), new Vector2(380f, 26f));
            row.detail.textWrappingMode = TextWrappingModes.NoWrap;
            row.detail.overflowMode = TextOverflowModes.Ellipsis;
            row.amount = UiKit.Label(row.rect, "Quantidade", "", UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Right);
            row.amount.fontStyle = FontStyles.Bold;
            UiKit.Place(row.amount.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-470f, 0f), new Vector2(100f, 30f));
            row.price = UiKit.Label(row.rect, "Preco", "", UiTheme.bodySize, InventoryUi.coinColor, TextAlignmentOptions.Right);
            row.price.fontStyle = FontStyles.Bold;
            row.price.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(row.price.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-300f, 0f), new Vector2(130f, 30f));
            if (buying)
            {
                row.oldPrice = UiCoreStyle.Line(UiKit.Label(row.rect, "PrecoAntigo", "", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right));
                row.oldPrice.fontStyle = FontStyles.Strikethrough;
                UiKit.Place(row.oldPrice.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-300f, 0f), new Vector2(90f, 26f));
            }
            ItemDefinition money = Game.items != null ? Game.items.Find("coin") : null;
            row.coin = UiKit.Icon(row.rect, "Moeda", money != null ? money.icon : null);
            UiKit.Place(row.coin.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-300f, 0f), new Vector2(30f, 30f));
            row.primary = UiCoreStyle.Button(row.rect, "Principal", buying ? "Comprar" : "Vender", () => Press(row, 1), UiTheme.smallSize);
            row.primaryLabel = row.primary.GetComponentInChildren<TextMeshProUGUI>();
            if (buying)
            {
                UiKit.Place((RectTransform)row.primary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-86f, 0f), new Vector2(190f, 44f));
                row.secondary = UiCoreStyle.Button(row.rect, "Cinco", "×5", () => Press(row, 5), UiTheme.smallSize);
                UiKit.Place((RectTransform)row.secondary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(66f, 44f));
            }
            else
            {
                UiKit.Place((RectTransform)row.primary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(264f, 44f));
            }
            InventoryHover hover = InventoryHover.Attach(row.rect.gameObject, 0);
            hover.entered = (h, eventData) => PointAt(row, eventData.position);
            hover.exited = h => Leave(row);
            return row;
        }

        void Leave(Row row)
        {
            row.hovered = false;
            row.background.color = UiTheme.row;
            tooltip.HideFor(row);
        }

        void PointAt(Row row, Vector2 position)
        {
            row.hovered = true;
            row.background.color = UiTheme.rowHover;
            pointer = position;
            if (row.definition == null) return;
            tooltip.ShowItem(row, row.definition, row.stack, TooltipContext.Shop, position);
        }

        void RefreshAll()
        {
            dirty = false;
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            coins = coinItem != 0 ? InventoryBridge.Count(inventory, coinItem) : 0;
            purse.Refresh();
            buyTab.SetSelected(!selling);
            sellTab.SetSelected(selling);
            ShowFame();
            if (selling) BuildSellRows(inventory);
            else UpdateBuyRows();
            Layout();
        }

        void UpdateBuyRows()
        {
            for (int i = 0; i < buyRows.Count; i++)
            {
                Row row = buyRows[i];
                int full = trader != null ? trader.BuyPrice(row.index, 1) : row.value;
                row.value = CostOf(row, 1);
                bool one = coins >= row.value;
                bool five = coins >= CostOf(row, 5);
                ShowPrice(row);
                InventoryUi.SetText(row.oldPrice, full > row.value ? InventoryUi.Thousands(full) : string.Empty);
                row.oldPrice.rectTransform.anchoredPosition = new Vector2(row.coin.rectTransform.anchoredPosition.x - 36f, 0f);
                row.price.color = one ? InventoryUi.coinColor : UiTheme.bad;
                row.waiting = false;
                InventoryUi.SetInteractable(row.primary, one);
                InventoryUi.SetInteractable(row.secondary, five);
            }
        }

        void BuildSellRows(PlayerInventory inventory)
        {
            sellCount = 0;
            if (inventory != null && unitPrices.Count > 0)
            {
                for (int p = 0; p < InventoryRules.pageOrder.Length; p++)
                {
                    InventoryPage page = InventoryRules.pageOrder[p];
                    if (!InventoryBridge.ReadPage(inventory, page, scratch)) continue;
                    for (int i = 0; i < scratch.entries.Count; i++)
                    {
                        InventoryEntry entry = scratch.entries[i];
                        if (entry.isEmpty || !unitPrices.TryGetValue(entry.stack.item, out float unit)) continue;
                        ItemDefinition definition = entry.stack.definition;
                        if (definition == null || definition.category == ItemCategory.Currency) continue;
                        Row row = SellRow(sellCount);
                        sellCount++;
                        row.definition = definition;
                        row.stack = entry.stack;
                        row.location = InventoryRef.AtPage(page, entry.x, entry.y);
                        row.value = trader != null ? trader.SellOffer(Game.localPlayer, definition, entry.stack) : Mathf.FloorToInt(unit * entry.stack.amount);
                        row.waiting = false;
                        row.icon.Show(WeaponIcons.Of(entry.stack), definition.displayName, ItemRules.RarityColor(definition.rarity));
                        InventoryUi.SetText(row.title, definition.displayName);
                        row.title.color = ItemRules.RarityColor(definition.rarity);
                        int level = ItemLevels.Level(definition, entry.stack);
                        InventoryUi.SetText(row.detail, level > 1 ? "Nível " + level + " · Em: " + InventoryText.PageName(page) : "Em: " + InventoryText.PageName(page));
                        InventoryUi.SetText(row.amount, entry.stack.amount > 1 ? "×" + entry.stack.amount : "");
                        ShowPrice(row);
                        row.price.color = InventoryUi.coinColor;
                        InventoryUi.SetText(row.primaryLabel, entry.stack.amount > 1 ? "Vender tudo" : "Vender");
                        InventoryUi.SetInteractable(row.primary, true);
                    }
                }
            }
            for (int i = sellCount; i < sellRows.Count; i++)
            {
                if (sellRows[i].rect.gameObject.activeSelf) sellRows[i].rect.gameObject.SetActive(false);
            }
        }

        static void ShowPrice(Row row)
        {
            string text = InventoryUi.Thousands(row.value);
            if (row.price.text == text) return;
            row.price.text = text;
            row.coin.rectTransform.anchoredPosition = new Vector2(-306f - UiCoreStyle.Measure(row.price, text).x, 0f);
        }

        Row SellRow(int index)
        {
            while (sellRows.Count <= index) sellRows.Add(CreateRow(false));
            Row row = sellRows[index];
            if (!row.rect.gameObject.activeSelf) row.rect.gameObject.SetActive(true);
            return row;
        }

        void Layout()
        {
            float y = 0f;
            for (int i = 0; i < buyRows.Count; i++)
            {
                Row row = buyRows[i];
                if (row.rect.gameObject.activeSelf == selling) row.rect.gameObject.SetActive(!selling);
                if (selling) continue;
                row.rect.anchoredPosition = new Vector2(0f, -y);
                y += rowHeight + rowGap;
            }
            if (selling)
            {
                for (int i = 0; i < sellCount; i++)
                {
                    sellRows[i].rect.anchoredPosition = new Vector2(0f, -y);
                    y += rowHeight + rowGap;
                }
            }
            else
            {
                for (int i = 0; i < sellRows.Count; i++)
                {
                    if (sellRows[i].rect.gameObject.activeSelf) sellRows[i].rect.gameObject.SetActive(false);
                }
            }
            content.sizeDelta = new Vector2(0f, y + 4f);
            bool empty = selling ? sellCount == 0 : buyRows.Count == 0;
            emptyLabel.enabled = empty;
            if (empty) emptyLabel.text = selling ? "Você não tem nada que ele compre." : "Este comerciante não tem nada à venda agora.";
        }

        void Press(Row row, int quantity)
        {
            if (trader == null || row.waiting) return;
            if (!selling)
            {
                int cost = CostOf(row, quantity);
                if (coins < cost)
                {
                    Status("Moedas insuficientes: faltam " + InventoryUi.Coins(cost - coins), true);
                    return;
                }
                if (!InventoryBridge.Buy(trader, row.index, quantity)) return;
                row.waiting = true;
                row.waitingUntil = Time.unscaledTime + 1.5f;
                row.flash = 1f;
                InventoryUi.SetInteractable(row.primary, false);
                InventoryUi.SetInteractable(row.secondary, false);
                string name = row.definition != null ? row.definition.displayName : "item";
                Status("Comprando " + name + (quantity > 1 ? " ×" + quantity : "") + " por " + InventoryUi.Coins(cost) + "...", false);
                return;
            }
            if (!InventoryBridge.Sell(trader, row.location)) return;
            row.waiting = true;
            row.waitingUntil = Time.unscaledTime + 1.5f;
            row.flash = 1f;
            InventoryUi.SetInteractable(row.primary, false);
            Status("Vendendo " + (row.definition != null ? row.definition.displayName : "item") + " por " + InventoryUi.Coins(row.value) + "...", false);
        }

        void Status(string text, bool error)
        {
            statusLabel.text = text;
            statusLabel.color = error ? InventoryUi.dangerColor : UiTheme.accent;
            statusUntil = Time.unscaledTime + 3f;
            if (error) Sfx.Play(SfxId.UiError, 0.45f);
        }

        void AnimateRows(List<Row> rows, int count)
        {
            float delta = Time.unscaledDeltaTime * 2.5f;
            float now = Time.unscaledTime;
            for (int i = 0; i < count && i < rows.Count; i++)
            {
                Row row = rows[i];
                if (row.waiting && now > row.waitingUntil)
                {
                    row.waiting = false;
                    dirty = true;
                }
                if (row.flash <= 0f) continue;
                row.flash = Mathf.Max(0f, row.flash - delta);
                row.background.color = Color.Lerp(row.hovered ? UiTheme.rowHover : UiTheme.row, InventoryUi.WithAlpha(InventoryUi.coinColor, 0.45f), row.flash);
            }
        }
    }
}
