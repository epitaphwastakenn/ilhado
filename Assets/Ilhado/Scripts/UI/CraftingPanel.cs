using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class CraftingPanel : MonoBehaviour
    {
        const float rowHeight = 80f;
        const float rowGap = 6f;
        const float groupHeight = 38f;
        const float groupGap = 10f;
        const float reachInterval = 0.25f;

        class Group
        {
            public CraftingStationKind station;
            public RectTransform rect;
            public TextMeshProUGUI title;
            public TextMeshProUGUI status;
            public Image stripe;
            public InventoryUi.TabButton tab;
            public readonly List<Row> rows = new List<Row>();
        }

        class Row
        {
            public RectTransform rect;
            public Image background;
            public InventoryUi.ItemIcon icon;
            public TextMeshProUGUI title;
            public TextMeshProUGUI ingredients;
            public TextMeshProUGUI place;
            public Button craftOne;
            public Button craftFive;
            public int recipe;
            public CraftingStationKind station;
            public ItemDefinition result;
            public int craftable;
            public bool reachable;
            public float flash;
        }

        readonly List<Group> groups = new List<Group>();
        readonly List<Row> rows = new List<Row>();
        readonly StringBuilder builder = new StringBuilder(256);
        InventoryScreen screen;
        RectTransform tabBar;
        RectTransform content;
        ScrollRect scroll;
        TextMeshProUGUI emptyLabel;
        InventoryUi.TabButton allTab;
        CraftingDatabase builtFor;
        bool built;
        CraftingStationKind? filter;
        int reachMask;
        float nextReachTime;
        string goodHex;
        string badHex;
        string dimHex;
        float tabBarHeight = 40f;

        public int stationMask => reachMask;

        public static CraftingPanel Create(RectTransform parent, InventoryScreen owner)
        {
            RectTransform rect = UiKit.CreateRect("Fabricacao", parent);
            UiKit.Stretch(rect);
            var panel = rect.gameObject.AddComponent<CraftingPanel>();
            panel.screen = owner;
            panel.Build(rect);
            return panel;
        }

        void Build(RectTransform rect)
        {
            goodHex = InventoryUi.Hex(UiTheme.good);
            badHex = InventoryUi.Hex(UiTheme.bad);
            dimHex = InventoryUi.Hex(UiTheme.textDim);
            tabBar = UiKit.CreateRect("Estacoes", rect);
            UiKit.Place(tabBar, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(UiTheme.padding, -8f), new Vector2(592f, tabBarHeight));
            scroll = InventoryUi.ScrollArea(rect, "Receitas", out content);
            emptyLabel = UiKit.Label(rect, "Vazio", "Nenhuma receita disponível.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(emptyLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400f, 40f));
            emptyLabel.enabled = false;
            LayoutScroll();
        }

        void LayoutScroll()
        {
            UiKit.Stretch((RectTransform)scroll.transform, UiTheme.padding, UiTheme.padding - 4f, 16f + tabBarHeight, UiTheme.padding);
        }

        void EnsureBuilt()
        {
            CraftingDatabase database = Game.data != null ? Game.data.crafting : null;
            if (built && database == builtFor) return;
            built = true;
            builtFor = database;
            for (int i = 0; i < rows.Count; i++) Destroy(rows[i].rect.gameObject);
            rows.Clear();
            for (int i = 0; i < groups.Count; i++)
            {
                Destroy(groups[i].rect.gameObject);
                Destroy(groups[i].tab.rect.gameObject);
            }
            groups.Clear();
            if (allTab != null) Destroy(allTab.rect.gameObject);
            allTab = null;
            if (database == null || database.recipes == null)
            {
                emptyLabel.enabled = true;
                return;
            }
            for (int kind = 0; kind < CraftingStation.kindCount; kind++) CreateGroup((CraftingStationKind)kind, database.recipes);
            emptyLabel.enabled = rows.Count == 0;
            BuildTabs();
        }

        void CreateGroup(CraftingStationKind station, CraftingRecipe[] recipes)
        {
            Group group = null;
            for (int i = 0; i < recipes.Length; i++)
            {
                CraftingRecipe recipe = recipes[i];
                if (InventoryBridge.Missing(recipe) || recipe.result == null || recipe.station != station) continue;
                if (group == null) group = CreateHeader(station);
                Row row = CreateRow(i, recipe.result, recipe.amount, station);
                group.rows.Add(row);
                rows.Add(row);
            }
            if (group != null) groups.Add(group);
        }

        Group CreateHeader(CraftingStationKind station)
        {
            var group = new Group { station = station };
            Image bar = UiKit.Panel(content, "Estacao" + station, UiTheme.panelHeader, false);
            group.rect = bar.rectTransform;
            group.rect.anchorMin = new Vector2(0f, 1f);
            group.rect.anchorMax = new Vector2(1f, 1f);
            group.rect.pivot = new Vector2(0.5f, 1f);
            group.rect.sizeDelta = new Vector2(-8f, groupHeight);
            group.stripe = UiKit.Panel(group.rect, "Faixa", UiTheme.good, false);
            UiKit.Place(group.stripe.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(4f, groupHeight));
            float left = 14f;
            string itemId = CraftingStation.ItemIdOf(station);
            ItemDefinition item = itemId != null && Game.items != null ? Game.items.Find(itemId) : null;
            if (item != null)
            {
                InventoryUi.ItemIcon icon = InventoryUi.ItemIcon.Create(group.rect, "Icone", 34f);
                UiKit.Place(icon.rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(34f, 34f));
                icon.Set(item);
                left = 54f;
            }
            group.title = UiKit.Label(group.rect, "Nome", CraftingStation.NameOf(station), UiTheme.smallSize + 1f, UiTheme.text);
            group.title.fontStyle = FontStyles.Bold;
            group.title.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(group.title.rectTransform, left, 300f, 0f, 0f);
            group.status = UiKit.Label(group.rect, "Alcance", "", UiTheme.tinySize + 1f, UiTheme.textDim, TextAlignmentOptions.Right);
            group.status.textWrappingMode = TextWrappingModes.NoWrap;
            UiKit.Stretch(group.status.rectTransform, 200f, 12f, 0f, 0f);
            return group;
        }

        void BuildTabs()
        {
            float x = 0f;
            float y = 0f;
            allTab = AddTab("Tudo", null, ref x, ref y);
            for (int i = 0; i < groups.Count; i++) groups[i].tab = AddTab(CraftingStation.TabName(groups[i].station), groups[i].station, ref x, ref y);
            tabBarHeight = y + 36f;
            tabBar.sizeDelta = new Vector2(592f, tabBarHeight);
            LayoutScroll();
            UpdateTabs();
        }

        InventoryUi.TabButton AddTab(string text, CraftingStationKind? value, ref float x, ref float y)
        {
            InventoryUi.TabButton tab = InventoryUi.Tab(tabBar, text, () => SelectFilter(value));
            float width = Mathf.Ceil(tab.label.GetPreferredValues(text).x) + 28f;
            if (x > 0f && x + width > 592f)
            {
                x = 0f;
                y += 36f;
            }
            UiKit.Place(tab.rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -y), new Vector2(width, 34f));
            x += width + 4f;
            return tab;
        }

        public void SelectStation(CraftingStationKind station)
        {
            EnsureBuilt();
            filter = station == CraftingStationKind.Hand ? null : station;
            UpdateTabs();
            Layout();
            scroll.verticalNormalizedPosition = 1f;
        }

        void SelectFilter(CraftingStationKind? value)
        {
            filter = value;
            UpdateTabs();
            Layout();
            scroll.verticalNormalizedPosition = 1f;
            Sfx.Play(SfxId.UiMove, 0.4f);
        }

        void UpdateTabs()
        {
            if (allTab != null) allTab.SetSelected(filter == null);
            for (int i = 0; i < groups.Count; i++) groups[i].tab.SetSelected(filter == groups[i].station);
        }

        Row CreateRow(int recipeIndex, ItemDefinition result, int amount, CraftingStationKind station)
        {
            var row = new Row { recipe = recipeIndex, result = result, station = station };
            row.background = UiKit.Panel(content, "Receita", UiTheme.panelLight);
            row.rect = row.background.rectTransform;
            row.rect.anchorMin = new Vector2(0f, 1f);
            row.rect.anchorMax = new Vector2(1f, 1f);
            row.rect.pivot = new Vector2(0.5f, 1f);
            row.rect.sizeDelta = new Vector2(-8f, rowHeight);
            row.icon = InventoryUi.ItemIcon.Create(row.rect, "Icone", 60f);
            UiKit.Place(row.icon.rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(10f, 0f), new Vector2(60f, 60f));
            row.icon.Set(result);
            string title = amount > 1 ? result.displayName + " <color=" + dimHex + ">×" + amount + "</color>" : result.displayName;
            row.title = InventoryUi.Text(row.rect, title, UiTheme.bodySize, UiTheme.text, new Vector2(82f, -8f), new Vector2(300f, 28f));
            row.title.fontStyle = FontStyles.Bold;
            row.title.textWrappingMode = TextWrappingModes.NoWrap;
            row.title.overflowMode = TextOverflowModes.Ellipsis;
            row.ingredients = InventoryUi.Text(row.rect, "", UiTheme.tinySize + 1f, UiTheme.text, new Vector2(82f, -38f), new Vector2(306f, 38f));
            row.ingredients.richText = true;
            row.craftOne = UiKit.Button(row.rect, "Fabricar", "Fabricar", () => Craft(row, 1), UiTheme.smallSize);
            UiKit.Place((RectTransform)row.craftOne.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-76f, 0f), new Vector2(104f, 40f));
            row.craftFive = UiKit.Button(row.rect, "Fabricar5", "×5", () => Craft(row, 5), UiTheme.smallSize);
            UiKit.Place((RectTransform)row.craftFive.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(60f, 40f));
            row.place = UiKit.Label(row.rect, "Onde", "Precisa de\n" + CraftingStation.NameOf(station), UiTheme.tinySize, UiTheme.bad, TextAlignmentOptions.Center);
            UiKit.Place(row.place.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-10f, 0f), new Vector2(170f, 44f));
            row.place.enabled = false;
            InventoryHover hover = InventoryHover.Attach(row.rect.gameObject, recipeIndex);
            hover.entered = (h, eventData) => screen.ShowTooltip(h, row.result, ItemStack.empty, TooltipContext.Plain, eventData.position);
            hover.exited = h => screen.HideTooltip(h);
            return row;
        }

        void Craft(Row row, int count)
        {
            if (!row.reachable)
            {
                screen.Feedback("Chegue perto de uma " + CraftingStation.NameOf(row.station), true);
                return;
            }
            if (row.craftable < count)
            {
                screen.Feedback("Faltam materiais para fabricar " + row.result.displayName, true);
                return;
            }
            if (!InventoryBridge.Craft(row.recipe, count)) return;
            row.flash = 1f;
        }

        public void Refresh(PlayerInventory inventory)
        {
            EnsureBuilt();
            reachMask = CraftingStation.ReachableMask(Game.localPlayer, 0f);
            for (int i = 0; i < groups.Count; i++) UpdateGroup(groups[i]);
            for (int i = 0; i < rows.Count; i++) UpdateRow(rows[i], inventory);
            Layout();
        }

        bool InReach(CraftingStationKind station) => (reachMask & 1 << (int)station) != 0;

        void UpdateGroup(Group group)
        {
            bool inReach = InReach(group.station);
            string text = group.station == CraftingStationKind.Hand ? "Em qualquer lugar" : inReach ? "Ao alcance" : group.station == CraftingStationKind.Bench || group.station == CraftingStationKind.Campfire ? "Longe  ·  dá para fazer uma à mão" : "Longe  ·  dá para fazer uma na bancada";
            InventoryUi.SetText(group.status, text);
            InventoryUi.SetColor(group.status, inReach ? UiTheme.good : UiTheme.textDim);
            InventoryUi.SetColor(group.title, inReach ? UiTheme.text : UiTheme.textDim);
            InventoryUi.SetColor(group.stripe, inReach ? UiTheme.good : UiTheme.bad);
        }

        void UpdateRow(Row row, PlayerInventory inventory)
        {
            CraftingDatabase database = builtFor;
            if (database == null || database.recipes == null || row.recipe >= database.recipes.Length) return;
            var recipe = database.recipes[row.recipe];
            if (InventoryBridge.Missing(recipe)) return;
            int craftable = int.MaxValue;
            builder.Clear();
            if (recipe.ingredients != null)
            {
                foreach (var ingredient in recipe.ingredients)
                {
                    if (InventoryBridge.Missing(ingredient) || ingredient.item == null) continue;
                    int need = Mathf.Max(1, ingredient.amount);
                    int have = InventoryBridge.Count(inventory, InventoryBridge.ItemIndex(ingredient.item));
                    craftable = Mathf.Min(craftable, have / need);
                    if (builder.Length > 0) builder.Append("    ");
                    builder.Append("<color=").Append(have >= need ? goodHex : badHex).Append('>').Append(need).Append(' ').Append(ingredient.item.displayName).Append("</color>");
                    builder.Append(" <color=").Append(dimHex).Append(">(").Append(have).Append(")</color>");
                }
            }
            if (craftable == int.MaxValue) craftable = 0;
            row.craftable = craftable;
            row.reachable = InReach(row.station);
            InventoryUi.SetText(row.ingredients, builder.ToString());
            SetVisible(row.craftOne, row.reachable);
            SetVisible(row.craftFive, row.reachable);
            if (row.place.enabled == row.reachable) row.place.enabled = !row.reachable;
            InventoryUi.SetInteractable(row.craftOne, craftable >= 1);
            InventoryUi.SetInteractable(row.craftFive, craftable >= 5);
            row.title.color = craftable > 0 && row.reachable ? UiTheme.text : UiTheme.textDim;
            if (row.flash <= 0f) row.background.color = RowColor(row);
        }

        static void SetVisible(Button button, bool visible)
        {
            if (button.gameObject.activeSelf != visible) button.gameObject.SetActive(visible);
        }

        Color RowColor(Row row) => row.craftable > 0 && row.reachable ? new Color(0.15f, 0.19f, 0.15f, 0.92f) : UiTheme.panelLight;

        void Layout()
        {
            float y = 4f;
            for (int i = 0; i < groups.Count; i++)
            {
                Group group = groups[i];
                bool visible = filter == null || filter == group.station;
                if (group.rect.gameObject.activeSelf != visible) group.rect.gameObject.SetActive(visible);
                if (visible)
                {
                    group.rect.anchoredPosition = new Vector2(0f, -y);
                    y += groupHeight + rowGap;
                }
                for (int j = 0; j < group.rows.Count; j++)
                {
                    Row row = group.rows[j];
                    if (row.rect.gameObject.activeSelf != visible) row.rect.gameObject.SetActive(visible);
                    if (!visible) continue;
                    row.rect.anchoredPosition = new Vector2(0f, -y);
                    y += rowHeight + rowGap;
                }
                if (visible) y += groupGap;
            }
            content.sizeDelta = new Vector2(0f, y + 4f);
        }

        void Update()
        {
            if (Time.unscaledTime >= nextReachTime)
            {
                nextReachTime = Time.unscaledTime + reachInterval;
                if (built && CraftingStation.ReachableMask(Game.localPlayer, 0f) != reachMask) Refresh(InventoryBridge.LocalInventory());
            }
            for (int i = 0; i < rows.Count; i++)
            {
                Row row = rows[i];
                if (row.flash <= 0f) continue;
                row.flash = Mathf.Max(0f, row.flash - Time.unscaledDeltaTime * 2.5f);
                row.background.color = Color.Lerp(RowColor(row), InventoryUi.WithAlpha(UiTheme.accent, 0.55f), row.flash);
            }
        }
    }
}
