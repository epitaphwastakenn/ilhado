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
        const float rowHeight = 78f;
        const float rowGap = 6f;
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
        }

        readonly List<Row> buyRows = new List<Row>();
        readonly List<Row> sellRows = new List<Row>();
        readonly InventoryGridData scratch = new InventoryGridData();
        readonly Dictionary<ushort, float> unitPrices = new Dictionary<ushort, float>();
        RectTransform host;
        RectTransform window;
        TextMeshProUGUI titleLabel;
        TextMeshProUGUI coinsLabel;
        TextMeshProUGUI statusLabel;
        TextMeshProUGUI emptyLabel;
        TextMeshProUGUI noteLabel;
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

        public Trader currentTrader => trader;

        protected override void Build()
        {
            host = InventoryUi.PrepareHost(this);
            Image background = UiKit.Panel(host, "Fundo", UiTheme.overlay);
            UiKit.Stretch(background.rectTransform);
            window = InventoryUi.Window(host, "Comerciante", new Vector2(windowWidth, windowHeight));
            titleLabel = InventoryUi.Header(window, "Comerciante", 52f);
            titleLabel.fontSize = UiTheme.headerSize;
            coinsLabel = InventoryUi.HeaderNote((RectTransform)titleLabel.transform.parent, "", InventoryUi.coinColor);
            coinsLabel.fontSize = UiTheme.bodySize;
            coinsLabel.fontStyle = FontStyles.Bold;
            Image bar = UiKit.Panel(window, "Abas", new Color(0f, 0f, 0f, 0.2f), false);
            UiKit.Place(bar.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, -52f), new Vector2(windowWidth, 46f));
            buyTab = InventoryUi.Tab(bar.rectTransform, "Comprar", () => SetSelling(false), UiTheme.bodySize);
            UiKit.Place(buyTab.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, 0f), new Vector2(150f, 46f));
            sellTab = InventoryUi.Tab(bar.rectTransform, "Vender", () => SetSelling(true), UiTheme.bodySize);
            UiKit.Place(sellTab.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(168f, 0f), new Vector2(150f, 46f));
            noteLabel = UiKit.Label(bar.rectTransform, "Nota", "Zona segura: não há PvP perto do comerciante.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right);
            noteLabel.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(noteLabel.rectTransform, 340f, 16f, 0f, 0f);
            scroll = InventoryUi.ScrollArea(window, "Lista", out content);
            UiKit.Stretch((RectTransform)scroll.transform, 12f, 8f, 108f, 58f);
            emptyLabel = UiKit.Label(window, "Vazio", "", UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(emptyLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(800f, 80f));
            emptyLabel.enabled = false;
            statusLabel = UiKit.Label(window, "Status", "", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Left);
            statusLabel.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(statusLabel.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(16f, 14f), new Vector2(900f, 30f));
            TextMeshProUGUI closeHint = UiKit.Label(window, "Fechar", "Esc fecha", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Right);
            UiKit.Place(closeHint.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-16f, 14f), new Vector2(200f, 30f));
            tooltip = ItemTooltip.Create(host);
            if (!subscribed)
            {
                subscribed = true;
                GameEvents.localInventoryChanged += HandleInventoryChanged;
            }
        }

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
                if (item != 0 && !unitPrices.ContainsKey(item)) unitPrices.Add(item, row.value / (float)bundle);
            }
        }

        static string Detail(ItemDefinition definition)
        {
            string kind = definition.weapon != null ? InventoryText.WeaponClassName(definition.weapon.weaponClass) : definition.isClothing ? InventoryText.ClothingSlotName(definition.clothingSlot) : InventoryText.CategoryName(definition.category);
            return ItemRules.RarityName(definition.rarity) + " · " + kind + " · " + InventoryText.Size(Mathf.Max(1, definition.width), Mathf.Max(1, definition.height));
        }

        Row CreateRow(bool buying)
        {
            var row = new Row();
            row.background = UiKit.Panel(content, "Linha", UiTheme.panelLight);
            row.rect = row.background.rectTransform;
            row.rect.anchorMin = new Vector2(0f, 1f);
            row.rect.anchorMax = new Vector2(1f, 1f);
            row.rect.pivot = new Vector2(0.5f, 1f);
            row.rect.sizeDelta = new Vector2(-8f, rowHeight);
            row.icon = InventoryUi.ItemIcon.Create(row.rect, "Icone", 62f);
            UiKit.Place(row.icon.rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(62f, 62f));
            row.title = InventoryUi.Text(row.rect, "", UiTheme.bodySize, UiTheme.text, new Vector2(86f, -10f), new Vector2(380f, 30f));
            row.title.fontStyle = FontStyles.Bold;
            row.title.textWrappingMode = TextWrappingModes.NoWrap;
            row.title.overflowMode = TextOverflowModes.Ellipsis;
            row.detail = InventoryUi.Text(row.rect, "", UiTheme.smallSize, UiTheme.textDim, new Vector2(86f, -42f), new Vector2(380f, 26f));
            row.detail.textWrappingMode = TextWrappingModes.NoWrap;
            row.detail.overflowMode = TextOverflowModes.Ellipsis;
            row.amount = UiKit.Label(row.rect, "Quantidade", "", UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.Right);
            row.amount.fontStyle = FontStyles.Bold;
            UiKit.Place(row.amount.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-560f, 0f), new Vector2(100f, 30f));
            row.price = UiKit.Label(row.rect, "Preco", "", UiTheme.bodySize, InventoryUi.coinColor, TextAlignmentOptions.Right);
            row.price.fontStyle = FontStyles.Bold;
            row.price.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Place(row.price.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-300f, 0f), new Vector2(240f, 30f));
            row.primary = UiKit.Button(row.rect, "Principal", buying ? "Comprar" : "Vender", () => Press(row, 1), UiTheme.smallSize);
            row.primaryLabel = row.primary.GetComponentInChildren<TextMeshProUGUI>();
            if (buying)
            {
                UiKit.Place((RectTransform)row.primary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-86f, 0f), new Vector2(190f, 44f));
                row.secondary = UiKit.Button(row.rect, "Cinco", "×5", () => Press(row, 5), UiTheme.smallSize);
                UiKit.Place((RectTransform)row.secondary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(66f, 44f));
            }
            else
            {
                UiKit.Place((RectTransform)row.primary.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(264f, 44f));
            }
            InventoryHover hover = InventoryHover.Attach(row.rect.gameObject, 0);
            hover.entered = (h, eventData) => ShowRowTooltip(row, eventData.position);
            hover.exited = h => tooltip.HideFor(row);
            return row;
        }

        void ShowRowTooltip(Row row, Vector2 position)
        {
            pointer = position;
            if (row.definition == null) return;
            tooltip.ShowItem(row, row.definition, row.stack, TooltipContext.Shop, position);
        }

        void RefreshAll()
        {
            dirty = false;
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            coins = coinItem != 0 ? InventoryBridge.Count(inventory, coinItem) : 0;
            coinsLabel.text = "● " + InventoryUi.Coins(coins);
            buyTab.SetSelected(!selling);
            sellTab.SetSelected(selling);
            if (selling) BuildSellRows(inventory);
            else UpdateBuyRows();
            Layout();
        }

        void UpdateBuyRows()
        {
            for (int i = 0; i < buyRows.Count; i++)
            {
                Row row = buyRows[i];
                bool one = coins >= row.value;
                bool five = coins >= row.value * 5;
                InventoryUi.SetText(row.price, InventoryUi.Coins(row.value));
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
                        row.value = Mathf.FloorToInt(unit * sellRate * entry.stack.amount);
                        row.waiting = false;
                        row.icon.Set(definition);
                        InventoryUi.SetText(row.title, definition.displayName);
                        row.title.color = ItemRules.RarityColor(definition.rarity);
                        InventoryUi.SetText(row.detail, "Em: " + InventoryText.PageName(page));
                        InventoryUi.SetText(row.amount, entry.stack.amount > 1 ? "×" + entry.stack.amount : "");
                        InventoryUi.SetText(row.price, InventoryUi.Coins(row.value));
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

        Row SellRow(int index)
        {
            while (sellRows.Count <= index) sellRows.Add(CreateRow(false));
            Row row = sellRows[index];
            if (!row.rect.gameObject.activeSelf) row.rect.gameObject.SetActive(true);
            return row;
        }

        void Layout()
        {
            float y = 4f;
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
            if (empty) emptyLabel.text = selling ? "Você não tem nada que este comerciante compre.\nEle compra os itens que vende, por 40% do preço." : "Este comerciante não tem nada à venda agora.";
            noteLabel.text = selling ? "O comerciante paga 40% do preço de tabela." : "Zona segura: não há PvP perto do comerciante.";
        }

        void Press(Row row, int quantity)
        {
            if (trader == null || row.waiting) return;
            if (!selling)
            {
                int cost = row.value * quantity;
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
                row.background.color = Color.Lerp(UiTheme.panelLight, InventoryUi.WithAlpha(InventoryUi.coinColor, 0.45f), row.flash);
            }
        }
    }
}
