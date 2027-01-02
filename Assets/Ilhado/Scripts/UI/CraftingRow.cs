using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public enum CraftingState
    {
        Ready,
        NeedsStation,
        NeedsMaterials
    }

    public class CraftingRow : Selectable, ISubmitHandler
    {
        public const float height = 108f;
        const float iconSize = 60f;
        const float stationWidth = 112f;
        const float arrowWidth = 72f;
        const float resultIcon = 84f;

        public class Cell
        {
            public RectTransform rect;
            public InventoryUi.ItemIcon icon;
            public TextMeshProUGUI amount;
            public TextMeshProUGUI plus;
            public Ingredient ingredient;
            public ushort item;
            public int have;
        }

        static readonly Color normalColor = new Color(0.125f, 0.138f, 0.16f, 0.96f);
        static readonly Color readyColor = new Color(0.125f, 0.185f, 0.14f, 0.96f);

        public Action<CraftingRow> chosen;
        public Action<CraftingRow> submitted;

        public CraftingRecipe recipe { get; private set; }
        public int recipeIndex { get; private set; }
        public CraftingCategory category { get; private set; }
        public string searchText { get; private set; }
        public ushort resultItem { get; private set; }
        public Cell[] cells { get; private set; }
        public GameObject stationCell { get; private set; }
        public GameObject resultCell { get; private set; }
        public RectTransform rect { get; private set; }
        public CraftingState state { get; private set; }
        public int craftable { get; private set; }
        public bool reachable { get; private set; }

        Image background;
        Image stripe;
        Image frame;
        Image arrow;
        RectTransform stationRect;
        RectTransform resultRect;
        TextMeshProUGUI stationLabel;
        TextMeshProUGUI title;
        TextMeshProUGUI status;
        bool hovered;
        bool focused;
        bool current;
        float flash;

        public static CraftingRow Create(Transform parent, int index, CraftingRecipe recipe)
        {
            Image panel = UiKit.Panel(parent, "Receita", normalColor);
            var row = panel.gameObject.AddComponent<CraftingRow>();
            row.background = panel;
            row.targetGraphic = panel;
            row.transition = Transition.None;
            row.Setup(index, recipe);
            return row;
        }

        void Setup(int index, CraftingRecipe source)
        {
            recipe = source;
            recipeIndex = index;
            category = CraftingGuide.CategoryOf(source);
            resultItem = InventoryBridge.ItemIndex(source.result);
            rect = background.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(-8f, height);
            stripe = UiKit.Panel(rect, "Faixa", UiTheme.good, false);
            stripe.rectTransform.anchorMin = Vector2.zero;
            stripe.rectTransform.anchorMax = new Vector2(0f, 1f);
            stripe.rectTransform.pivot = new Vector2(0f, 0.5f);
            stripe.rectTransform.anchoredPosition = Vector2.zero;
            stripe.rectTransform.sizeDelta = new Vector2(6f, 0f);
            string search = source.result.displayName;
            Ingredient[] ingredients = source.ingredients ?? new Ingredient[0];
            cells = new Cell[ingredients.Length];
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = CreateCell(ingredients[i], i);
                if (ingredients[i].item != null) search += " " + ingredients[i].item.displayName;
            }
            searchText = CraftingGuide.Normalize(search);
            BuildStation();
            arrow = UiKit.Icon(rect, "Seta", CraftingGuide.arrowSprite);
            UiKit.Place(arrow.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(42f, 32f));
            BuildResult();
            frame = InventoryUi.Frame(rect, UiTheme.accent, 2f);
            Paint();
        }

        Cell CreateCell(Ingredient ingredient, int position)
        {
            var cell = new Cell { ingredient = ingredient, item = InventoryBridge.ItemIndex(ingredient.item) };
            cell.rect = Hitbox("Material", 80f);
            cell.icon = InventoryUi.ItemIcon.Create(cell.rect, "Icone", iconSize);
            UiKit.Place(cell.icon.rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -10f), new Vector2(iconSize, iconSize));
            cell.icon.Set(ingredient.item);
            cell.amount = Caption(cell.rect, "Quantidade", UiTheme.smallSize);
            cell.amount.fontStyle = FontStyles.Bold;
            if (position == 0) return cell;
            cell.plus = UiKit.Label(cell.rect, "Mais", "+", UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(cell.plus.rectTransform, new Vector2(0f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f - iconSize * 0.5f), new Vector2(24f, 30f));
            return cell;
        }

        RectTransform Hitbox(string name, float width)
        {
            RectTransform box = UiKit.Panel(rect, name, Color.clear).rectTransform;
            box.anchorMin = Vector2.zero;
            box.anchorMax = new Vector2(0f, 1f);
            box.pivot = new Vector2(0f, 0.5f);
            box.sizeDelta = new Vector2(width, 0f);
            return box;
        }

        static TextMeshProUGUI Caption(RectTransform parent, string name, float size)
        {
            TextMeshProUGUI label = UiKit.Label(parent, name, "", size, UiTheme.text, TextAlignmentOptions.Center);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            RectTransform box = label.rectTransform;
            box.anchorMin = Vector2.zero;
            box.anchorMax = new Vector2(1f, 0f);
            box.pivot = new Vector2(0.5f, 0f);
            box.anchoredPosition = new Vector2(0f, 7f);
            box.sizeDelta = new Vector2(0f, 26f);
            return label;
        }

        void BuildStation()
        {
            stationRect = Hitbox("Estacao", stationWidth);
            stationCell = stationRect.gameObject;
            stationLabel = Caption(stationRect, "Nome", UiTheme.smallSize);
            stationLabel.text = CraftingGuide.StationShort(recipe.station);
            Image divider = UiKit.Panel(stationRect, "Divisoria", UiTheme.border, false);
            UiKit.Place(divider.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(2f, height - 32f));
            ItemDefinition item = CraftingGuide.StationItem(recipe.station);
            if (item == null)
            {
                UiKit.Stretch(stationLabel.rectTransform, 4f, 0f, 0f, 0f);
                return;
            }
            InventoryUi.ItemIcon icon = InventoryUi.ItemIcon.Create(stationRect, "Icone", 52f);
            UiKit.Place(icon.rect, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -14f), new Vector2(52f, 52f));
            icon.Set(item);
        }

        TextMeshProUGUI fresh;

        public void PaintNew()
        {
            bool isNew = RecipeBook.IsNew(recipe);
            if (fresh != null && fresh.gameObject.activeSelf != isNew) fresh.gameObject.SetActive(isNew);
        }

        void BuildResult()
        {
            resultRect = Hitbox("Resultado", 200f);
            resultRect.anchorMax = Vector2.one;
            resultCell = resultRect.gameObject;
            InventoryUi.ItemIcon icon = InventoryUi.ItemIcon.Create(resultRect, "Icone", resultIcon);
            UiKit.Place(icon.rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(resultIcon, resultIcon));
            icon.Set(recipe.result);
            CraftingGuide.Tilt((RectTransform)icon.rect.Find("Imagem"), recipe.result, 1.24f);
            if (recipe.amount > 1)
            {
                TextMeshProUGUI badge = UiCoreStyle.OutlinedText(icon.rect, "Rende", "×" + recipe.amount, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.BottomRight);
                badge.fontStyle = FontStyles.Bold;
                UiKit.Stretch(badge.rectTransform, 0f, 5f, 0f, 1f);
            }
            fresh = UiCoreStyle.OutlinedText(icon.rect, "Nova", "NOVA", UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.TopLeft);
            fresh.fontStyle = FontStyles.Bold;
            UiKit.Stretch(fresh.rectTransform, 0f, 0f, 0f, 0f);
            PaintNew();
            title = UiKit.Label(resultRect, "Nome", recipe.result.displayName, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.BottomLeft);
            title.fontStyle = FontStyles.Bold;
            title.overflowMode = TextOverflowModes.Ellipsis;
            title.enableAutoSizing = true;
            title.fontSizeMin = UiTheme.smallSize;
            title.fontSizeMax = UiTheme.bodySize;
            UiKit.Stretch(title.rectTransform, resultIcon + 16f, 10f, 10f, 48f);
            status = UiKit.Label(resultRect, "Situacao", "", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            status.overflowMode = TextOverflowModes.Ellipsis;
            UiKit.Stretch(status.rectTransform, resultIcon + 16f, 10f, 62f, 2f);
        }

        public void Arrange(float width, int slots)
        {
            float room = Mathf.Clamp((width - 14f - stationWidth - arrowWidth - 300f) / Mathf.Max(1, slots), 66f, 92f);
            for (int i = 0; i < cells.Length; i++)
            {
                cells[i].rect.anchoredPosition = new Vector2(14f + (slots - cells.Length + i) * room, 0f);
                cells[i].rect.sizeDelta = new Vector2(room, 0f);
            }
            float x = 14f + slots * room + 6f;
            stationRect.anchoredPosition = new Vector2(x, 0f);
            x += stationWidth;
            arrow.rectTransform.anchoredPosition = new Vector2(x + arrowWidth * 0.5f, 0f);
            x += arrowWidth;
            resultRect.offsetMin = new Vector2(x, 0f);
            resultRect.offsetMax = Vector2.zero;
        }

        public void Evaluate(InventoryModel model, int reachMask)
        {
            craftable = recipe.MaxCraftable(model, Game.items);
            reachable = (reachMask & 1 << (int)recipe.station) != 0;
            for (int i = 0; i < cells.Length; i++)
            {
                Cell cell = cells[i];
                cell.have = model != null ? CraftingRecipe.Carried(model, cell.ingredient.item, cell.item) : 0;
                bool enough = cell.have >= cell.ingredient.amount;
                InventoryUi.SetText(cell.amount, (cell.have > 999 ? "999+" : cell.have.ToString()) + "/" + cell.ingredient.amount);
                InventoryUi.SetColor(cell.amount, enough ? UiTheme.good : UiTheme.bad);
            }
            state = craftable <= 0 ? CraftingState.NeedsMaterials : reachable ? CraftingState.Ready : CraftingState.NeedsStation;
            InventoryUi.SetColor(stationLabel, reachable ? UiTheme.good : UiTheme.bad);
            InventoryUi.SetText(status, StatusText());
            InventoryUi.SetColor(status, StateColor(state));
            InventoryUi.SetColor(stripe, StateColor(state));
            InventoryUi.SetColor(title, state == CraftingState.NeedsMaterials ? new Color(0.78f, 0.8f, 0.83f, 1f) : UiTheme.text);
            InventoryUi.SetColor(arrow, state == CraftingState.Ready ? UiTheme.good : new Color(1f, 1f, 1f, 0.32f));
            Paint();
        }

        public static Color StateColor(CraftingState value)
        {
            switch (value)
            {
                case CraftingState.Ready: return UiTheme.good;
                case CraftingState.NeedsStation: return UiTheme.accent;
                default: return UiTheme.textDim;
            }
        }

        string StatusText()
        {
            if (state == CraftingState.Ready) return craftable == 1 ? "Dá para fazer 1" : "Dá para fazer " + craftable;
            if (state == CraftingState.NeedsStation) return "Na " + CraftingStation.NameOf(recipe.station);
            return MissingText(1);
        }

        public string MissingText(int times)
        {
            string list = "";
            int count = 0;
            for (int i = 0; i < cells.Length; i++)
            {
                int lack = cells[i].ingredient.amount * times - cells[i].have;
                if (lack <= 0) continue;
                list += (count > 0 ? ", " : "") + lack + " " + cells[i].ingredient.item.displayName;
                count++;
            }
            return count == 0 ? "" : "Falta: " + list;
        }

        public void SetCurrent(bool value)
        {
            if (current == value) return;
            current = value;
            Paint();
        }

        public void Flash()
        {
            flash = 1f;
        }

        void Update()
        {
            if (flash <= 0f) return;
            flash = Mathf.Max(0f, flash - Time.unscaledDeltaTime * 2.4f);
            Paint();
        }

        void Paint()
        {
            if (frame == null) return;
            PaintNew();
            Color color = state == CraftingState.Ready ? readyColor : normalColor;
            if (current) color = Color.Lerp(color, UiTheme.accent, 0.16f);
            else if (hovered || focused) color = Color.Lerp(color, Color.white, 0.09f);
            if (flash > 0f) color = Color.Lerp(color, UiTheme.good, flash * 0.26f);
            InventoryUi.SetColor(background, color);
            InventoryUi.SetColor(frame, current ? UiTheme.accent : focused || hovered ? new Color(1f, 1f, 1f, 0.3f) : Color.clear);
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            hovered = true;
            Paint();
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            hovered = false;
            Paint();
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            focused = true;
            if (chosen != null) chosen(this);
            Paint();
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            focused = false;
            Paint();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            hovered = false;
            focused = false;
            flash = 0f;
            Paint();
        }

        public void OnSubmit(BaseEventData eventData)
        {
            if (submitted != null) submitted(this);
        }
    }
}
