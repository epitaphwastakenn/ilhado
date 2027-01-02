using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Ilhado
{
    public class CraftingDetail : MonoBehaviour
    {
        const float previewHeight = 194f;
        const float bottomHeight = 196f;
        const float materialHeight = 62f;
        const float stationHeight = 80f;
        const float pad = 18f;
        const float glowAlpha = 0.12f;
        const float scrollbarRoom = 12f;
        const float pendingTime = 1.2f;
        const float noticeTime = 2.6f;

        class MaterialLine
        {
            public RectTransform rect;
            public InventoryUi.ItemIcon icon;
            public TextMeshProUGUI title;
            public TextMeshProUGUI amount;
            public TextMeshProUGUI where;
            public Button open;
            public int recipe;
        }

        readonly List<MaterialLine> materials = new List<MaterialLine>();
        readonly Dictionary<ItemDefinition, string> sources = new Dictionary<ItemDefinition, string>();
        readonly Button[] amountButtons = new Button[3];
        readonly TextMeshProUGUI[] amountLabels = new TextMeshProUGUI[3];
        readonly StringBuilder builder = new StringBuilder(256);
        CraftingPreview preview;
        CraftingRow row;
        CraftingRow pendingRow;
        RectTransform column;
        RectTransform content;
        ScrollRect scroll;
        RectTransform previewBox;
        RectTransform emptyBox;
        RectTransform bottom;
        RectTransform stationRect;
        RawImage previewImage;
        Image previewGlow;
        Image stationStripe;
        InventoryUi.ItemIcon fallbackIcon;
        InventoryUi.ItemIcon stationIcon;
        TextMeshProUGUI ownedLabel;
        TextMeshProUGUI makesLabel;
        TextMeshProUGUI title;
        TextMeshProUGUI subtitle;
        TextMeshProUGUI description;
        TextMeshProUGUI stats;
        TextMeshProUGUI materialsTitle;
        TextMeshProUGUI stationTitle;
        TextMeshProUGUI stationName;
        TextMeshProUGUI stationStatus;
        TextMeshProUGUI craftTitle;
        TextMeshProUGUI craftNote;
        TextMeshProUGUI warning;
        Button stationOpen;
        Button craftButton;
        Vector2 craftHome;
        int stationRecipe = -1;
        int amountMode;
        int batchLimit = 20;
        int pendingCraftable;
        int pendingTimes;
        float pendingUntil;
        float success;
        float noticeUntil;
        float shake;
        float width;

        public Action<int> recipeRequested;
        public Button firstAmount => amountButtons[0];
        public Button craft => craftButton;
        public CraftingRow shown => row;
        public bool waiting => pendingRow != null;

        public static CraftingDetail Create(RectTransform column)
        {
            var detail = column.gameObject.AddComponent<CraftingDetail>();
            detail.Build(column);
            return detail;
        }

        void Build(RectTransform rect)
        {
            column = rect;
            scroll = InventoryUi.ScrollArea(rect, "Detalhe", out content);
            scroll.GetComponent<Image>().color = Color.clear;
            UiKit.Stretch((RectTransform)scroll.transform, 2f, 2f, 2f, bottomHeight);
            BuildPreview();
            title = Text("Nome", UiTheme.headerSize, UiTheme.text);
            title.fontStyle = FontStyles.Bold;
            subtitle = Text("Tipo", UiTheme.smallSize, UiTheme.textDim);
            description = Text("Descricao", UiTheme.smallSize, new Color(0.8f, 0.83f, 0.87f, 1f));
            stats = Text("Dados", UiTheme.smallSize, UiTheme.text);
            stats.lineSpacing = 6f;
            materialsTitle = Section("Materiais");
            stationTitle = Section("Onde fazer");
            BuildStation();
            BuildBottom();
            emptyBox = UiKit.CreateRect("Vazio", rect);
            UiKit.Stretch(emptyBox, 40f, 40f, 0f, 0f);
            TextMeshProUGUI hint = UiKit.Label(emptyBox, "Texto", "Nenhuma receita escolhida.", UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Stretch(hint.rectTransform);
        }

        void BuildPreview()
        {
            Image box = UiKit.Panel(content, "Vista", new Color(0f, 0f, 0f, 0.28f), false);
            previewBox = box.rectTransform;
            previewGlow = UiKit.Icon(previewBox, "Brilho", UiCoreStyle.verticalFadeSprite);
            previewGlow.preserveAspect = false;
            UiKit.Stretch(previewGlow.rectTransform);
            RectTransform imageRect = UiKit.CreateRect("Modelo", previewBox);
            previewImage = imageRect.gameObject.AddComponent<RawImage>();
            previewImage.raycastTarget = false;
            UiKit.Stretch(imageRect);
            fallbackIcon = InventoryUi.ItemIcon.Create(previewBox, "Icone", 150f);
            UiKit.Place(fallbackIcon.rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, 150f));
            makesLabel = UiCoreStyle.OutlinedText(previewBox, "Rende", "", UiTheme.headerSize, UiTheme.text, TextAlignmentOptions.TopRight);
            makesLabel.fontStyle = FontStyles.Bold;
            UiKit.Stretch(makesLabel.rectTransform, 14f, 14f, 8f, 8f);
            ownedLabel = UiCoreStyle.OutlinedText(previewBox, "Possui", "", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.BottomLeft);
            UiKit.Stretch(ownedLabel.rectTransform, 14f, 14f, 8f, 8f);
        }

        TextMeshProUGUI Text(string name, float size, Color color)
        {
            TextMeshProUGUI label = UiKit.Label(content, name, "", size, color, TextAlignmentOptions.TopLeft);
            UiKit.Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(100f, 30f));
            return label;
        }

        TextMeshProUGUI Section(string text)
        {
            TextMeshProUGUI label = UiCoreStyle.SectionText(content, "Secao", text);
            UiKit.Place(label.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(100f, 22f));
            return label;
        }

        MaterialLine CreateMaterial()
        {
            var line = new MaterialLine();
            Image panel = UiKit.Panel(content, "Material", UiTheme.row, false);
            line.rect = panel.rectTransform;
            line.icon = InventoryUi.ItemIcon.Create(line.rect, "Icone", 52f);
            UiKit.Place(line.icon.rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(7f, 0f), new Vector2(52f, 52f));
            line.title = Line(line.rect, "Nome", UiTheme.bodySize, 70f, 118f, 4f, 29f);
            line.title.fontStyle = FontStyles.Bold;
            line.where = Line(line.rect, "Onde", 17f, 70f, 8f, 32f, 4f);
            line.where.color = UiTheme.textDim;
            line.where.enableAutoSizing = true;
            line.where.fontSizeMin = 12f;
            line.where.fontSizeMax = 17f;
            line.amount = Line(line.rect, "Quantidade", 21f, 10f, 12f, 4f, 29f);
            line.amount.alignment = TextAlignmentOptions.Right;
            line.amount.fontStyle = FontStyles.Bold;
            line.open = LinkButton(line.rect, () => Request(line.recipe));
            return line;
        }

        static TextMeshProUGUI Line(
            RectTransform parent,
            string name,
            float size,
            float left,
            float right,
            float top,
            float bottomEdge)
        {
            TextMeshProUGUI label = UiCoreStyle.Line(UiKit.Label(parent, name, "", size, UiTheme.text));
            UiKit.Stretch(label.rectTransform, left, right, top, bottomEdge);
            return label;
        }

        static Button LinkButton(RectTransform parent, UnityAction onClick)
        {
            Button button = UiCoreStyle.Button(parent, "VerReceita", "", onClick, UiTheme.smallSize);
            ColorBlock colors = button.colors;
            colors.normalColor = Color.clear;
            colors.highlightedColor = UiTheme.rowHover;
            colors.selectedColor = UiTheme.rowHover;
            colors.pressedColor = new Color(1f, 1f, 1f, 0.16f);
            colors.disabledColor = Color.clear;
            button.colors = colors;
            UiKit.Stretch((RectTransform)button.transform);
            button.transform.SetAsFirstSibling();
            return button;
        }

        void Request(int index)
        {
            if (index >= 0 && recipeRequested != null) recipeRequested(index);
        }

        void BuildStation()
        {
            Image panel = UiKit.Panel(content, "Estacao", UiTheme.row, false);
            stationRect = panel.rectTransform;
            stationStripe = UiKit.Panel(stationRect, "Faixa", UiTheme.good, false);
            UiKit.Place(stationStripe.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(5f, stationHeight));
            stationIcon = InventoryUi.ItemIcon.Create(stationRect, "Icone", 60f);
            UiKit.Place(stationIcon.rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(60f, 60f));
            stationName = Line(stationRect, "Nome", UiTheme.bodySize, 86f, 12f, 6f, 48f);
            stationName.fontStyle = FontStyles.Bold;
            stationStatus = UiKit.Label(stationRect, "Situacao", "", 17f, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            stationStatus.overflowMode = TextOverflowModes.Ellipsis;
            stationStatus.enableAutoSizing = true;
            stationStatus.fontSizeMin = 12f;
            stationStatus.fontSizeMax = 17f;
            UiKit.Stretch(stationStatus.rectTransform, 86f, 12f, 33f, 2f);
            stationOpen = LinkButton(stationRect, () => Request(stationRecipe));
        }

        void BuildBottom()
        {
            Image panel = UiKit.Panel(column, "Rodape", UiTheme.panelInset);
            bottom = panel.rectTransform;
            bottom.anchorMin = Vector2.zero;
            bottom.anchorMax = new Vector2(1f, 0f);
            bottom.pivot = new Vector2(0.5f, 0f);
            bottom.anchoredPosition = new Vector2(0f, 2f);
            bottom.sizeDelta = new Vector2(-4f, bottomHeight - 2f);
            Image edge = UiKit.Panel(bottom, "Linha", UiTheme.border, false);
            edge.rectTransform.anchorMin = new Vector2(0f, 1f);
            edge.rectTransform.anchorMax = Vector2.one;
            edge.rectTransform.pivot = new Vector2(0.5f, 1f);
            edge.rectTransform.anchoredPosition = Vector2.zero;
            edge.rectTransform.sizeDelta = new Vector2(0f, 2f);
            TextMeshProUGUI amountTitle = UiCoreStyle.Line(UiKit.Label(bottom, "Titulo", "Quantidade", UiTheme.smallSize, UiTheme.textDim));
            UiKit.Place(amountTitle.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(pad, -14f), new Vector2(112f, 44f));
            for (int i = 0; i < amountButtons.Length; i++)
            {
                int mode = i;
                amountButtons[i] = UiCoreStyle.Button(bottom, "Quantidade" + i, "", () => PickAmount(mode), UiTheme.smallSize);
                amountButtons[i].GetComponent<MenuButtonFx>().accentWidth = 0f;
                amountLabels[i] = UiCoreStyle.Caption(amountButtons[i]);
                amountLabels[i].fontStyle = FontStyles.Bold;
            }
            craftButton = UiCoreStyle.Button(bottom, "Fabricar", "", Craft, UiTheme.headerSize);
            craftTitle = UiCoreStyle.Caption(craftButton);
            craftTitle.fontStyle = FontStyles.Bold;
            UiKit.Stretch(craftTitle.rectTransform, 10f, 10f, 6f, 32f);
            craftNote = UiCoreStyle.Line(UiKit.Label(craftButton.transform, "Nota", "", UiTheme.smallSize, UiTheme.text, TextAlignmentOptions.Center));
            UiKit.Stretch(craftNote.rectTransform, 10f, 10f, 46f, 6f);
            var craftRect = (RectTransform)craftButton.transform;
            craftRect.anchorMin = new Vector2(0f, 1f);
            craftRect.anchorMax = Vector2.one;
            craftRect.pivot = new Vector2(0.5f, 1f);
            craftHome = new Vector2(0f, -68f);
            craftRect.anchoredPosition = craftHome;
            craftRect.sizeDelta = new Vector2(-pad * 2f, 84f);
            warning = UiCoreStyle.Line(UiKit.Label(bottom, "Aviso", "", UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Center));
            UiKit.Place(warning.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(440f, 28f));
            warning.enableAutoSizing = true;
            warning.fontSizeMin = 13f;
            warning.fontSizeMax = UiTheme.smallSize;
        }

        public void Opened()
        {
            sources.Clear();
            pendingRow = null;
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            if (inventory != null) batchLimit = Mathf.Clamp(inventory.maxCraftBatch, 1, 255);
            Settle();
            ShowPreview();
        }

        public void Closed()
        {
            if (preview != null) preview.Hide();
            pendingRow = null;
            Settle();
        }

        void Settle()
        {
            success = 0f;
            noticeUntil = 0f;
            shake = 0f;
            previewImage.rectTransform.localScale = Vector3.one;
            craftButton.transform.localScale = Vector3.one;
            ((RectTransform)craftButton.transform).anchoredPosition = craftHome;
        }

        void OnDestroy()
        {
            if (preview != null) Destroy(preview.gameObject);
        }

        public void Show(CraftingRow target)
        {
            bool changed = row != target;
            if (row != null && changed) row.SetCurrent(false);
            row = target;
            if (row != null) row.SetCurrent(true);
            if (changed)
            {
                Settle();
                scroll.verticalNormalizedPosition = 1f;
                ShowPreview();
            }
            Refresh();
        }

        void ShowPreview()
        {
            if (row == null)
            {
                if (preview != null) preview.Hide();
                return;
            }
            if (preview == null) preview = CraftingPreview.Create();
            ItemDefinition result = row.recipe.result;
            bool solid = preview.Show(result);
            previewImage.texture = preview.target;
            previewImage.enabled = solid;
            fallbackIcon.SetVisible(!solid);
            fallbackIcon.Set(result);
            previewGlow.color = InventoryUi.WithAlpha(ItemRules.RarityColor(result.rarity), glowAlpha);
        }

        public void Refresh()
        {
            bool any = row != null;
            UiKit.SetActive(emptyBox, !any);
            UiKit.SetActive(scroll, any);
            UiKit.SetActive(bottom, any);
            if (!any) return;
            CheckPending();
            CraftingRecipe recipe = row.recipe;
            ItemDefinition result = recipe.result;
            InventoryUi.SetText(title, result.displayName);
            InventoryUi.SetText(subtitle, "<color=" + InventoryUi.Hex(ItemRules.RarityColor(result.rarity)) + ">" + ItemRules.RarityName(result.rarity) + "</color>  ·  " + InventoryText.CategoryName(result.category));
            InventoryUi.SetText(description, result.description ?? "");
            InventoryUi.SetText(stats, StatsText(result));
            InventoryUi.SetText(makesLabel, recipe.amount > 1 ? "×" + recipe.amount : "");
            int owned = InventoryBridge.Count(InventoryBridge.LocalInventory(), row.resultItem);
            InventoryUi.SetText(ownedLabel, owned > 0 ? "Você tem " + owned : "");
            RefreshMaterials();
            RefreshStation();
            RefreshBottom();
            Arrange();
        }

        string StatsText(ItemDefinition result)
        {
            string text = InventoryText.Stats(result);
            BuildPiece piece = CraftingGuide.PieceOf(result);
            if (piece == null) return text;
            builder.Clear();
            builder.Append(text);
            StorageBox storage = piece.prefab != null ? piece.prefab.GetComponent<StorageBox>() : null;
            if (storage != null) Stat("Espaço", InventoryText.Size(storage.width, storage.height) + " (" + storage.width * storage.height + " casas)");
            if (piece.maxHealth > 0f) Stat("Resistência", InventoryUi.Number(piece.maxHealth));
            return builder.ToString();
        }

        void Stat(string label, string value)
        {
            if (builder.Length > 0) builder.Append('\n');
            builder.Append("<color=").Append(InventoryUi.Hex(UiTheme.textDim)).Append('>').Append(label).Append("</color><indent=46%><b>").Append(value).Append("</b></indent>");
        }

        string SourceOf(ItemDefinition item)
        {
            if (sources.TryGetValue(item, out string text)) return text;
            text = CraftingGuide.Sources(item);
            sources.Add(item, text);
            return text;
        }

        void RefreshMaterials()
        {
            CraftingRow.Cell[] cells = row.cells;
            while (materials.Count < cells.Length) materials.Add(CreateMaterial());
            int times = Times();
            for (int i = 0; i < materials.Count; i++)
            {
                MaterialLine line = materials[i];
                bool used = i < cells.Length;
                UiKit.SetActive(line.rect, used);
                if (!used) continue;
                CraftingRow.Cell cell = cells[i];
                int need = cell.ingredient.amount * times;
                line.icon.Set(cell.ingredient.item);
                InventoryUi.SetText(line.title, cell.ingredient.item.displayName);
                InventoryUi.SetText(line.amount, cell.have + " / " + need);
                InventoryUi.SetColor(line.amount, cell.have >= need ? UiTheme.good : UiTheme.bad);
                InventoryUi.SetText(line.where, SourceOf(cell.ingredient.item));
                line.recipe = CraftingGuide.RecipeFor(cell.ingredient.item);
                InventoryUi.SetInteractable(line.open, line.recipe >= 0);
            }
        }

        public void RefreshStation()
        {
            if (row == null) return;
            CraftingStationKind station = row.recipe.station;
            bool byHand = station == CraftingStationKind.Hand;
            stationIcon.SetVisible(!byHand);
            float left = byHand ? 18f : 86f;
            stationName.rectTransform.offsetMin = new Vector2(left, 48f);
            stationStatus.rectTransform.offsetMin = new Vector2(left, 2f);
            stationRecipe = -1;
            InventoryUi.SetText(stationName, byHand ? "À mão" : CraftingStation.NameOf(station));
            if (!byHand) stationIcon.Set(CraftingGuide.StationItem(station));
            string status = StationText(station, out Color color);
            InventoryUi.SetText(stationStatus, status);
            InventoryUi.SetColor(stationStatus, color);
            InventoryUi.SetColor(stationStripe, color);
            InventoryUi.SetInteractable(stationOpen, stationRecipe >= 0);
        }

        string StationText(CraftingStationKind station, out Color color)
        {
            color = UiTheme.good;
            if (station == CraftingStationKind.Hand) return "Em qualquer lugar.";
            if (row.reachable) return "Ao alcance.";
            PlayerAgent player = Game.localPlayer;
            if (player != null && CraftingStation.TryNearest(station, player.transform.position, CraftingScreen.stationHintRange, out float distance))
            {
                color = UiTheme.accent;
                if (distance <= CraftingStation.useRange) return "Bem aqui, mas tem algo no caminho. Chegue mais perto.";
                return "A " + Mathf.CeilToInt(distance) + " m daqui. Chegue a menos de " + Mathf.RoundToInt(CraftingStation.useRange) + " m.";
            }
            color = UiTheme.bad;
            stationRecipe = CraftingGuide.RecipeFor(CraftingGuide.StationItem(station));
            return (CraftingStation.Article(station) == "um" ? "Nenhum" : "Nenhuma") + " por perto. " + (stationRecipe >= 0 ? HowToMake(stationRecipe) : HowToBuild(CraftingGuide.StationPiece(station)));
        }

        static string HowToBuild(BuildPiece piece)
        {
            if (piece == null || piece.cost == null || piece.cost.Length == 0) return "";
            string list = "";
            for (int i = 0; i < piece.cost.Length; i++) list += (i == 0 ? "" : i == piece.cost.Length - 1 ? " e " : ", ") + piece.cost[i].amount + " " + piece.cost[i].item.displayName;
            return "Construa com o martelo: " + list + ".";
        }

        static string HowToMake(int index)
        {
            CraftingRecipe recipe = index >= 0 ? Game.data.crafting.Get(index) : null;
            if (recipe == null) return "";
            string list = "";
            for (int i = 0; i < recipe.ingredients.Length; i++) list += (i == 0 ? "" : i == recipe.ingredients.Length - 1 ? " e " : ", ") + recipe.ingredients[i].amount + " " + recipe.ingredients[i].item.displayName;
            return "Faça uma " + CraftingGuide.OnStation(recipe.station) + ": " + list + ".";
        }

        int Times()
        {
            if (row == null) return 1;
            if (amountMode == 1 && row.craftable >= 5) return 5;
            return amountMode == 2 ? Mathf.Clamp(row.craftable, 1, batchLimit) : 1;
        }

        void RefreshBottom()
        {
            int most = Mathf.Min(row.craftable, batchLimit);
            int times = Times();
            InventoryUi.SetText(amountLabels[0], "1");
            InventoryUi.SetText(amountLabels[1], "5");
            InventoryUi.SetText(amountLabels[2], most > 0 ? "Máx. (" + most + ")" : "Máx.");
            InventoryUi.SetInteractable(amountButtons[1], row.craftable >= 5);
            InventoryUi.SetInteractable(amountButtons[2], most > 1);
            int lit = amountMode == 1 && row.craftable >= 5 ? 1 : amountMode == 2 && most > 1 ? 2 : 0;
            for (int i = 0; i < amountButtons.Length; i++) PaintAmount(i, i == lit);
            bool ready = row.state == CraftingState.Ready;
            PaintCraft(ready);
            int produced = Mathf.Max(1, row.recipe.amount) * times;
            if (pendingRow != null || ready)
            {
                InventoryUi.SetText(craftTitle, pendingRow != null ? "FABRICANDO..." : !CraftingGuide.Cooks(row.recipe) ? "FABRICAR" : row.recipe.burns ? "COZINHAR" : "PREPARAR");
                InventoryUi.SetText(craftNote, produced + "× " + row.recipe.result.displayName + (CraftingGuide.Cooks(row.recipe) ? "  ·  " + Mathf.CeilToInt(CookSpot.SecondsOf(row.recipe, Meals.Shares(row.recipe.result) ? 1 : times)) + " s" : ""));
            }
            else if (row.state == CraftingState.NeedsStation)
            {
                InventoryUi.SetText(craftTitle, "LONGE DA ESTAÇÃO");
                InventoryUi.SetText(craftNote, (CraftingStation.Article(row.recipe.station) == "um" ? "Chegue perto do " : "Chegue perto da ") + CraftingStation.NameOf(row.recipe.station));
            }
            else
            {
                InventoryUi.SetText(craftTitle, "FALTAM MATERIAIS");
                InventoryUi.SetText(craftNote, row.MissingText(1));
            }
            Warn(ready, produced);
        }

        void PaintAmount(int index, bool lit)
        {
            Button button = amountButtons[index];
            UiCoreStyle.Paint(button, lit ? UiTheme.accentFill : UiTheme.button, lit ? UiTheme.accentFillHover : UiTheme.buttonHover);
            button.GetComponent<MenuButtonFx>().SetColor(lit ? UiTheme.text : UiTheme.textDim);
        }

        void Warn(bool ready, int produced)
        {
            if (success > 0f || noticeUntil > 0f) return;
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            int probe = Mathf.Min(produced, Mathf.Max(1, row.recipe.result.maxStack));
            bool full = ready && inventory != null && inventory.model != null && !inventory.model.CanFit(new ItemStack(row.resultItem, probe));
            InventoryUi.SetText(warning, full ? "Mochila cheia: o que não couber cai no chão" : "");
            InventoryUi.SetColor(warning, UiTheme.accent);
        }

        public void Say(string text, Color color)
        {
            if (row == null) return;
            noticeUntil = Time.unscaledTime + noticeTime;
            InventoryUi.SetText(warning, text);
            InventoryUi.SetColor(warning, color);
        }

        void PaintCraft(bool ready)
        {
            ColorBlock colors = craftButton.colors;
            colors.normalColor = ready ? new Color(0.24f, 0.52f, 0.2f, 1f) : new Color(0.17f, 0.18f, 0.2f, 1f);
            colors.highlightedColor = ready ? new Color(0.31f, 0.65f, 0.26f, 1f) : new Color(0.21f, 0.22f, 0.25f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.pressedColor = ready ? new Color(0.18f, 0.4f, 0.15f, 1f) : colors.normalColor;
            craftButton.colors = colors;
            craftButton.GetComponent<MenuButtonFx>().SetColor(ready ? UiTheme.text : UiTheme.textDim);
            InventoryUi.SetColor(craftNote, ready ? new Color(0.88f, 0.97f, 0.86f, 1f) : row.state == CraftingState.NeedsStation ? UiTheme.accent : UiTheme.bad);
        }

        void PickAmount(int mode)
        {
            amountMode = mode;
            Sfx.Play(SfxId.UiMove, 0.4f);
            Refresh();
        }

        public void CycleAmount()
        {
            if (row == null) return;
            int most = Mathf.Min(row.craftable, batchLimit);
            int next = amountMode;
            for (int i = 0; i < 3; i++)
            {
                next = (next + 1) % 3;
                if (next == 0 || next == 1 && most >= 5 || next == 2 && most > 1) break;
            }
            PickAmount(next);
        }

        public void Craft()
        {
            if (row == null || pendingRow != null) return;
            if (row.state != CraftingState.Ready)
            {
                Refuse();
                return;
            }
            pendingRow = row;
            pendingCraftable = row.craftable;
            pendingTimes = Times();
            pendingUntil = Time.unscaledTime + pendingTime;
            RecipeBook.Seen(row.recipe);
            row.PaintNew();
            if (InventoryBridge.Craft(row.recipeIndex, pendingTimes))
            {
                Refresh();
                return;
            }
            pendingRow = null;
            Refuse();
        }

        void Refuse()
        {
            shake = 1f;
            Sfx.Play(SfxId.UiError, 0.5f);
        }

        void CheckPending()
        {
            if (pendingRow == null) return;
            CraftingRow done = pendingRow;
            int made = pendingCraftable - done.craftable;
            if (made <= 0)
            {
                if (Time.unscaledTime >= pendingUntil) pendingRow = null;
                return;
            }
            pendingRow = null;
            done.Flash();
            if (done != row) return;
            success = 1f;
            noticeUntil = 0f;
            int produced = Mathf.Max(1, done.recipe.amount) * Mathf.Min(made, pendingTimes);
            InventoryUi.SetText(warning, CraftingGuide.Cooks(done.recipe) ? done.recipe.result.displayName + ": pronto em " + Mathf.CeilToInt(CookSpot.SecondsOf(done.recipe, Meals.Shares(done.recipe.result) ? 1 : made)) + " s" : "+" + produced + " " + done.recipe.result.displayName);
            InventoryUi.SetColor(warning, UiTheme.good);
        }

        void Update()
        {
            if (row == null) return;
            if (pendingRow != null && Time.unscaledTime >= pendingUntil) Refresh();
            if (noticeUntil > 0f && Time.unscaledTime >= noticeUntil)
            {
                noticeUntil = 0f;
                Refresh();
            }
            float step = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            if (success > 0f) AnimateSuccess(step);
            if (shake <= 0f) return;
            shake = Mathf.Max(0f, shake - step * 3.2f);
            ((RectTransform)craftButton.transform).anchoredPosition = craftHome + new Vector2(Mathf.Sin(shake * 34f) * 9f * shake, 0f);
        }

        void AnimateSuccess(float step)
        {
            success = Mathf.Max(0f, success - step * 0.7f);
            float pop = Mathf.Sin(Mathf.Clamp01((1f - success) * 5f) * Mathf.PI) * 0.07f;
            previewImage.rectTransform.localScale = Vector3.one * (1f + pop * 1.6f);
            craftButton.transform.localScale = Vector3.one * (1f + pop * 0.5f);
            Color calm = InventoryUi.WithAlpha(ItemRules.RarityColor(row.recipe.result.rarity), glowAlpha);
            previewGlow.color = Color.Lerp(calm, InventoryUi.WithAlpha(UiTheme.good, 0.34f), Mathf.Clamp01(success * 2f - 1f));
            if (success <= 0f) Refresh();
        }

        public void SetWidth(float value)
        {
            if (Mathf.Approximately(width, value)) return;
            width = value;
            float unit = (value - pad * 2f - 118f - 20f) / 4f;
            float x = pad + 118f;
            for (int i = 0; i < amountButtons.Length; i++)
            {
                float size = i == 2 ? unit * 2f : unit;
                UiKit.Place((RectTransform)amountButtons[i].transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -14f), new Vector2(size, 44f));
                x += size + 8f;
            }
            Refresh();
        }

        void Arrange()
        {
            if (width <= 1f) return;
            float inner = width - pad * 2f - scrollbarRoom;
            UiKit.Place(previewBox, new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(width - scrollbarRoom - 4f, previewHeight));
            float y = previewHeight + 12f;
            y = Put(title, y, inner, 0f);
            y = Put(subtitle, y, inner, 10f);
            y = Put(description, y, inner, 10f);
            y = Put(stats, y, inner, 14f);
            y = Put(materialsTitle, y, inner, 6f);
            for (int i = 0; i < materials.Count; i++)
            {
                if (!materials[i].rect.gameObject.activeSelf) continue;
                UiKit.Place(materials[i].rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(pad, -y), new Vector2(inner, materialHeight));
                y += materialHeight + 6f;
            }
            y = Put(stationTitle, y + 8f, inner, 6f);
            UiKit.Place(stationRect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(pad, -y), new Vector2(inner, stationHeight));
            content.sizeDelta = new Vector2(0f, y + stationHeight + 12f);
        }

        static float Put(TextMeshProUGUI label, float y, float inner, float gap)
        {
            bool any = label.text.Length > 0;
            if (label.enabled != any) label.enabled = any;
            if (!any) return y;
            float tall = Mathf.Ceil(UiCoreStyle.Measure(label, label.text, inner).y);
            label.rectTransform.anchoredPosition = new Vector2(pad, -y);
            label.rectTransform.sizeDelta = new Vector2(inner, tall);
            return y + tall + gap;
        }
    }
}
