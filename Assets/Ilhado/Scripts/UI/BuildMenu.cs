using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class BuildMenu : UiScreen
    {
        const float windowWidth = 1056f;
        const float cardWidth = 160f;
        const float cardHeight = 236f;
        const float cardGap = 12f;
        const float tabsHeight = 48f;
        const float noteHeight = 34f;
        const string metalNote = "O martelo sobe cada peça de metal até o nível 3.";
        const int columns = 6;

        class Card
        {
            public RectTransform rect;
            public Image background;
            public Image frame;
            public InventoryUi.ItemIcon icon;
            public TextMeshProUGUI title;
            public TextMeshProUGUI cost;
            public TextMeshProUGUI key;
            public TextMeshProUGUI life;
            public int pieceIndex;
            public BuildTier tier;
            public BuildGroup group;
            public string id;
            public string name;
            public float maxHealth;
            public bool affordable;
            public bool hovered;
        }

        readonly List<Card> cards = new List<Card>();
        readonly List<Card> shown = new List<Card>();
        readonly InventoryUi.TabButton[] tabs = new InventoryUi.TabButton[tabNames.Length];
        readonly StringBuilder builder = new StringBuilder(160);
        RectTransform host;
        RectTransform window;
        RectTransform grid;
        TextMeshProUGUI emptyLabel;
        TextMeshProUGUI noteLabel;
        BuildCatalog builtFor;
        BuildTier tier;
        BuildGroup group;
        bool built;
        bool dirty;
        bool subscribed;
        bool closeRequested;
        int openedFrame;
        float windowHeight = 600f;
        string selectedId;
        string goodHex;
        string badHex;
        string dimHex;

        protected override void Build()
        {
            goodHex = InventoryUi.Hex(UiTheme.good);
            badHex = InventoryUi.Hex(UiTheme.bad);
            dimHex = InventoryUi.Hex(UiTheme.textDim);
            host = InventoryUi.PrepareHost(this);
            UiCoreStyle.Overlay(host, UiTheme.overlay);
            window = InventoryUi.Window(host, "Construcao", new Vector2(windowWidth, windowHeight));
            TextMeshProUGUI title = UiCoreStyle.Header(window, "Construção");
            UiCoreStyle.CloseButton((RectTransform)title.transform.parent, Close);
            Image bar = UiKit.Panel(window, "Abas", UiTheme.panelInset, false);
            RectTransform barRect = UiCoreStyle.Top(bar.rectTransform, tabsHeight);
            barRect.anchoredPosition = new Vector2(0f, -UiCoreStyle.headerHeight);
            barRect.sizeDelta = new Vector2(-4f, tabsHeight);
            for (int i = 0; i < tabs.Length; i++)
            {
                int value = i;
                tabs[i] = InventoryUi.Tab(barRect, tabNames[i], () => SelectTab(value), UiTheme.bodySize);
                UiKit.Place(tabs[i].rect, Vector2.zero, Vector2.zero, new Vector2(8f + i * 154f, 0f), new Vector2(150f, tabsHeight));
            }
            grid = UiKit.CreateRect("Pecas", window);
            UiKit.Place(grid, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -UiCoreStyle.headerHeight - tabsHeight - UiTheme.gapLarge), new Vector2(columns * cardWidth + (columns - 1) * cardGap, cardHeight));
            emptyLabel = UiKit.Label(window, "Vazio", "Nenhuma peça disponível.", UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(emptyLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f, 40f));
            emptyLabel.enabled = false;
            noteLabel = UiCoreStyle.Line(UiKit.Label(window, "Nota", metalNote, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center));
            UiCoreStyle.Bottom(noteLabel.rectTransform, noteHeight).anchoredPosition = new Vector2(0f, UiTheme.gapSmall);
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

        void HandleInventoryChanged()
        {
            dirty = true;
        }

        protected override void OnOpened()
        {
            closeRequested = false;
            openedFrame = Time.frameCount;
            InventoryUi.FitWindow(window, host, new Vector2(windowWidth, windowHeight), 40f);
            EnsureCards();
            selectedId = SelectedPieceId();
            for (int i = 0; i < cards.Count; i++)
            {
                if (cards[i].id != selectedId || selectedId == null) continue;
                tier = cards[i].tier;
                group = cards[i].group;
            }
            Refresh();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            Sfx.Play(SfxId.UiClose, 0.45f);
        }

        void Update()
        {
            if (!isOpen) return;
            InventoryUi.FitWindow(window, host, new Vector2(windowWidth, windowHeight), 40f);
            if (Time.frameCount == openedFrame) return;
            if (GameInput.RawPressed(GameButton.Build)) closeRequested = true;
            for (int i = 0; i < GameInput.hotbarCount && i < shown.Count; i++)
            {
                if (!GameInput.RawPressed(GameButton.Hotbar1 + i)) continue;
                Choose(shown[i]);
                return;
            }
        }

        void LateUpdate()
        {
            if (!isOpen) return;
            if (closeRequested)
            {
                closeRequested = false;
                Close();
                return;
            }
            if (dirty) Refresh();
        }

        static string SelectedPieceId()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || player.buildTool == null) return null;
            var selected = player.buildTool.selected;
            if (InventoryBridge.Missing(selected)) return null;
            return selected.id;
        }

        void EnsureCards()
        {
            BuildCatalog catalog = Game.data != null ? Game.data.buildCatalog : null;
            if (built && catalog == builtFor) return;
            built = true;
            builtFor = catalog;
            for (int i = 0; i < cards.Count; i++) Destroy(cards[i].rect.gameObject);
            cards.Clear();
            if (catalog == null || catalog.pieces == null) return;
            var pieces = catalog.pieces;
            for (int i = 0; i < pieces.Length; i++)
            {
                var piece = pieces[i];
                if (InventoryBridge.Missing(piece)) continue;
                if (piece.group != BuildGroup.None)
                {
                    cards.Add(CreateGroupCard(i, piece));
                    continue;
                }
                if (piece.kind == PieceKind.Placeable || piece.kind == PieceKind.Lock || piece.prefab != null && piece.prefab.GetComponent<StructurePiece>().slanted) continue;
                cards.Add(CreateCard(i, piece.id, piece.displayName, piece.tier, piece.maxHealth, piece.icon));
            }
        }

        Card CreateCard(int index, string id, string displayName, BuildTier pieceTier, float maxHealth, Sprite sprite)
        {
            var card = new Card { pieceIndex = index, id = id, tier = pieceTier, maxHealth = maxHealth };
            card.name = string.IsNullOrEmpty(displayName) ? id : displayName;
            Button button = UiCoreStyle.Button(grid, "Peca", "", () => Choose(card), UiTheme.smallSize);
            button.GetComponent<MenuButtonFx>().accentWidth = 0f;
            card.rect = (RectTransform)button.transform;
            card.background = button.GetComponent<Image>();
            ColorBlock colors = button.colors;
            colors.normalColor = UiTheme.row;
            colors.highlightedColor = UiTheme.rowHover;
            colors.selectedColor = UiTheme.rowHover;
            button.colors = colors;
            var navigation = new Navigation { mode = Navigation.Mode.None };
            button.navigation = navigation;
            card.rect.sizeDelta = new Vector2(cardWidth, cardHeight);
            card.frame = InventoryUi.Frame(card.rect, UiTheme.border, 2f);
            card.icon = InventoryUi.ItemIcon.Create(card.rect, "Icone", 92f);
            UiKit.Place(card.icon.rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(92f, 92f));
            card.icon.Show(sprite, card.name, TierColor(pieceTier));
            card.life = UiKit.Label(card.rect, "Vida", InventoryUi.Thousands(Mathf.RoundToInt(maxHealth)) + " de vida", UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.Bottom);
            UiKit.Stretch(card.life.rectTransform, 6f, 6f, 0f, 10f);
            card.title = UiKit.Label(card.rect, "Nome", card.name, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Top);
            card.title.fontStyle = FontStyles.Bold;
            card.title.enableAutoSizing = true;
            card.title.fontSizeMin = UiTheme.tinySize * 0.9f;
            card.title.fontSizeMax = UiTheme.smallSize;
            UiKit.Place(card.title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(cardWidth - 12f, 44f));
            card.cost = UiKit.Label(card.rect, "Custo", "", UiTheme.tinySize, UiTheme.text, TextAlignmentOptions.Top);
            card.cost.richText = true;
            UiKit.Place(card.cost.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -156f), new Vector2(cardWidth - 10f, 56f));
            card.key = UiKit.Label(card.rect, "Tecla", "", UiTheme.tinySize, UiTheme.accent, TextAlignmentOptions.TopLeft);
            card.key.fontStyle = FontStyles.Bold;
            UiKit.Stretch(card.key.rectTransform, 8f, 8f, 6f, 6f);
            InventoryHover hover = InventoryHover.Attach(card.rect.gameObject, index);
            hover.entered = (h, eventData) => HoverCard(card, true);
            hover.exited = h => HoverCard(card, false);
            return card;
        }

        static Color TierColor(BuildTier value)
        {
            switch (value)
            {
                case BuildTier.Stone: return new Color(0.66f, 0.68f, 0.72f, 1f);
                case BuildTier.Metal: return new Color(0.52f, 0.66f, 0.8f, 1f);
                default: return new Color(0.78f, 0.56f, 0.32f, 1f);
            }
        }

        void Refresh()
        {
            dirty = false;
            RefreshTabs();
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            shown.Clear();
            for (int i = 0; i < cards.Count; i++)
            {
                Card card = cards[i];
                bool visible = card.group == group && (group != BuildGroup.None || card.tier == tier);
                if (card.rect.gameObject.activeSelf != visible) card.rect.gameObject.SetActive(visible);
                if (!visible) continue;
                int slot = shown.Count;
                shown.Add(card);
                card.rect.anchorMin = new Vector2(0f, 1f);
                card.rect.anchorMax = new Vector2(0f, 1f);
                card.rect.pivot = new Vector2(0f, 1f);
                card.rect.anchoredPosition = SlotPosition(slot);
                card.affordable = card.group != BuildGroup.None && card.group != BuildGroup.Farm ? UpdateStock(card, inventory) : UpdateCost(card, inventory);
                InventoryUi.SetText(card.key, slot < GameInput.hotbarCount ? GameInput.KeyLabel(GameButton.Hotbar1 + slot) : string.Empty);
                PaintCard(card);
            }
            emptyLabel.enabled = cards.Count == 0;
            bool noted = tier == BuildTier.Metal || group != BuildGroup.None;
            noteLabel.enabled = noted;
            noteLabel.text = NoteText(null);
            windowHeight = UiCoreStyle.headerHeight + tabsHeight + UiTheme.gapLarge * 2f + GridHeight() + (noted ? noteHeight - UiTheme.gapTiny : 0f);
            window.sizeDelta = new Vector2(windowWidth, windowHeight);
        }

        bool UpdateCost(Card card, PlayerInventory inventory)
        {
            builder.Clear();
            bool affordable = true;
            var cost = PieceCost(card.pieceIndex);
            if (cost != null)
            {
                foreach (var ingredient in cost)
                {
                    if (InventoryBridge.Missing(ingredient) || ingredient.item == null) continue;
                    int need = Mathf.Max(1, ingredient.amount);
                    int have = InventoryBridge.Count(inventory, InventoryBridge.ItemIndex(ingredient.item));
                    bool enough = have >= need;
                    affordable &= enough;
                    if (builder.Length > 0) builder.Append('\n');
                    builder.Append("<color=").Append(enough ? goodHex : badHex).Append('>').Append(need).Append(' ').Append(ingredient.item.displayName).Append("</color>");
                    if (card.group != BuildGroup.Farm) builder.Append(" <color=").Append(dimHex).Append(">(").Append(have).Append(")</color>");
                }
            }
            if (builder.Length == 0) builder.Append("<color=").Append(dimHex).Append(">Grátis</color>");
            InventoryUi.SetText(card.cost, builder.ToString());
            return affordable;
        }

        Ingredient[] PieceCost(int index)
        {
            BuildCatalog catalog = builtFor;
            if (catalog == null || catalog.pieces == null || index < 0 || index >= catalog.pieces.Length) return null;
            var piece = catalog.pieces[index];
            return InventoryBridge.Missing(piece) ? null : piece.cost;
        }

        void PaintCard(Card card)
        {
            bool selected = selectedId != null && card.id == selectedId;
            card.frame.color = selected ? UiTheme.accent : card.hovered ? new Color(1f, 1f, 1f, 0.5f) : UiTheme.border;
            card.title.color = card.affordable ? UiTheme.text : UiTheme.textDim;
        }

        void HoverCard(Card card, bool hovered)
        {
            card.hovered = hovered;
            PaintCard(card);
            noteLabel.text = NoteText(hovered ? card : null);
        }

        void Choose(Card card)
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || player.buildTool == null || !player.buildTool.IsSpawned) return;
            if (card.group != BuildGroup.None && card.group != BuildGroup.Farm)
            {
                ChooseStored(player, card);
                return;
            }
            player.buildTool.Select(card.pieceIndex);
            if (!card.affordable) GameEvents.Notify("Faltam materiais para " + card.name, UiTheme.bad);
            Sfx.Play(SfxId.UiConfirm, 0.6f);
            Close();
        }
    }
}
