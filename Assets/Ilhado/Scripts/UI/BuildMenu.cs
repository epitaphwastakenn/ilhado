using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class BuildMenu : UiScreen
    {
        const float windowWidth = 1060f;
        const float windowHeight = 740f;
        const float cardWidth = 158f;
        const float cardHeight = 218f;
        const float cardGap = 12f;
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
            public int pieceIndex;
            public BuildTier tier;
            public string id;
            public string name;
            public float maxHealth;
            public bool affordable;
            public bool hovered;
        }

        readonly List<Card> cards = new List<Card>();
        readonly List<Card> shown = new List<Card>();
        readonly InventoryUi.TabButton[] tabs = new InventoryUi.TabButton[3];
        readonly StringBuilder builder = new StringBuilder(160);
        RectTransform host;
        RectTransform window;
        RectTransform grid;
        TextMeshProUGUI infoLabel;
        TextMeshProUGUI emptyLabel;
        BuildCatalog builtFor;
        BuildTier tier;
        bool built;
        bool dirty;
        bool subscribed;
        bool closeRequested;
        int openedFrame;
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
            Image background = UiKit.Panel(host, "Fundo", new Color(0f, 0f, 0f, 0.45f));
            UiKit.Stretch(background.rectTransform);
            window = InventoryUi.Window(host, "Construcao", new Vector2(windowWidth, windowHeight));
            TextMeshProUGUI header = InventoryUi.Header(window, "Construção", 50f);
            header.fontSize = UiTheme.headerSize;
            InventoryUi.HeaderNote((RectTransform)header.transform.parent, "B ou Esc fecha", UiTheme.textDim);
            string[] names = { "Madeira", "Pedra", "Metal" };
            for (int i = 0; i < tabs.Length; i++)
            {
                var value = (BuildTier)i;
                tabs[i] = InventoryUi.Tab(window, names[i], () => SelectTier(value), UiTheme.bodySize);
                UiKit.Place(tabs[i].rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f + i * 168f, -54f), new Vector2(160f, 44f));
            }
            grid = UiKit.CreateRect("Pecas", window);
            UiKit.Place(grid, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -112f), new Vector2(columns * cardWidth + (columns - 1) * cardGap, cardHeight * 2f + cardGap));
            emptyLabel = UiKit.Label(window, "Vazio", "Nenhuma peça de construção disponível.", UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(emptyLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700f, 40f));
            emptyLabel.enabled = false;
            Image infoBox = UiKit.Panel(window, "Info", new Color(0f, 0f, 0f, 0.3f), false);
            UiKit.Place(infoBox.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 16f), new Vector2(windowWidth - 32f, 110f));
            infoLabel = UiKit.Label(infoBox.rectTransform, "Texto", "", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.TopLeft);
            infoLabel.richText = true;
            UiKit.Stretch(infoLabel.rectTransform, 14f, 14f, 10f, 8f);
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
                if (cards[i].id == selectedId && selectedId != null) tier = cards[i].tier;
            }
            Refresh();
            ShowDefaultInfo();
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
                if (InventoryBridge.Missing(piece) || piece.kind == PieceKind.Placeable || piece.kind == PieceKind.Lock) continue;
                cards.Add(CreateCard(i, piece.id, piece.displayName, piece.tier, piece.maxHealth, piece.icon));
            }
        }

        Card CreateCard(int index, string id, string displayName, BuildTier pieceTier, float maxHealth, Sprite sprite)
        {
            var card = new Card { pieceIndex = index, id = id, tier = pieceTier, maxHealth = maxHealth };
            card.name = string.IsNullOrEmpty(displayName) ? id : displayName;
            Button button = UiKit.Button(grid, "Peca", "", () => Choose(card), UiTheme.smallSize);
            card.rect = (RectTransform)button.transform;
            card.background = button.GetComponent<Image>();
            ColorBlock colors = button.colors;
            colors.normalColor = UiTheme.panelLight;
            colors.highlightedColor = UiTheme.slotHover;
            colors.selectedColor = UiTheme.panelLight;
            button.colors = colors;
            var navigation = new Navigation { mode = Navigation.Mode.None };
            button.navigation = navigation;
            card.rect.sizeDelta = new Vector2(cardWidth, cardHeight);
            card.frame = InventoryUi.Frame(card.rect, UiTheme.border, 2f);
            card.icon = InventoryUi.ItemIcon.Create(card.rect, "Icone", 92f);
            UiKit.Place(card.icon.rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -12f), new Vector2(92f, 92f));
            card.icon.Show(sprite, card.name, TierColor(pieceTier));
            card.title = UiKit.Label(card.rect, "Nome", card.name, UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Top);
            card.title.fontStyle = FontStyles.Bold;
            UiKit.Place(card.title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(cardWidth - 12f, 44f));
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

        void SelectTier(BuildTier value)
        {
            if (tier == value) return;
            tier = value;
            Refresh();
            ShowDefaultInfo();
            Sfx.Play(SfxId.UiMove, 0.4f);
        }

        void Refresh()
        {
            dirty = false;
            for (int i = 0; i < tabs.Length; i++) tabs[i].SetSelected((int)tier == i);
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            shown.Clear();
            for (int i = 0; i < cards.Count; i++)
            {
                Card card = cards[i];
                bool visible = card.tier == tier;
                if (card.rect.gameObject.activeSelf != visible) card.rect.gameObject.SetActive(visible);
                if (!visible) continue;
                int slot = shown.Count;
                shown.Add(card);
                card.rect.anchorMin = new Vector2(0f, 1f);
                card.rect.anchorMax = new Vector2(0f, 1f);
                card.rect.pivot = new Vector2(0f, 1f);
                card.rect.anchoredPosition = new Vector2(slot % columns * (cardWidth + cardGap), -(slot / columns) * (cardHeight + cardGap));
                card.affordable = UpdateCost(card, inventory);
                InventoryUi.SetText(card.key, slot < GameInput.hotbarCount ? (slot + 1).ToString() : "");
                PaintCard(card);
            }
            emptyLabel.enabled = cards.Count == 0;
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
                    builder.Append("<color=").Append(enough ? goodHex : badHex).Append('>').Append(need).Append(' ').Append(ingredient.item.displayName).Append("</color> <color=").Append(dimHex).Append(">(").Append(have).Append(")</color>");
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
            if (!hovered)
            {
                ShowDefaultInfo();
                return;
            }
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            builder.Clear();
            builder.Append("<size=22><b>").Append(card.name).Append("</b></size>   <color=").Append(dimHex).Append(">Vida ").Append(Mathf.RoundToInt(card.maxHealth)).Append("</color>\n");
            var cost = PieceCost(card.pieceIndex);
            if (cost != null)
            {
                builder.Append("Custo: ");
                bool first = true;
                foreach (var ingredient in cost)
                {
                    if (InventoryBridge.Missing(ingredient) || ingredient.item == null) continue;
                    int need = Mathf.Max(1, ingredient.amount);
                    int have = InventoryBridge.Count(inventory, InventoryBridge.ItemIndex(ingredient.item));
                    if (!first) builder.Append(", ");
                    first = false;
                    builder.Append("<color=").Append(have >= need ? goodHex : badHex).Append('>').Append(need).Append(' ').Append(ingredient.item.displayName).Append("</color> (você tem ").Append(have).Append(')');
                }
                builder.Append('\n');
            }
            builder.Append("<color=").Append(dimHex).Append(">").Append(card.affordable ? "Clique para escolher e posicione com o mouse." : "Faltam materiais — junte mais recursos ou derrube árvores e pedras.").Append("</color>");
            infoLabel.text = builder.ToString();
        }

        void ShowDefaultInfo()
        {
            infoLabel.text = "<b>Escolha uma peça</b> (clique ou tecla 1–9).\n<color=" + dimHex + ">" + GameInput.KeyLabel(GameButton.Rotate) + " gira  ·  Clique esquerdo constrói  ·  Bandeira protege a área  ·  Martelo repara  ·  Pedra e metal aguentam muito mais que madeira.</color>";
        }

        void Choose(Card card)
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || player.buildTool == null || !player.buildTool.IsSpawned) return;
            player.buildTool.Select(card.pieceIndex);
            if (!card.affordable) GameEvents.Notify("Faltam materiais para " + card.name, UiTheme.bad);
            Sfx.Play(SfxId.UiConfirm, 0.6f);
            Close();
        }
    }
}
