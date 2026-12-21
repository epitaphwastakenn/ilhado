using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Ilhado
{
    public class CraftingScreen : MonoBehaviour
    {
        public const float stationHintRange = 60f;
        const float margin = 20f;
        const float gap = 14f;
        const float hintHeight = 34f;
        const float headerHeight = 58f;
        const float rowGap = 7f;
        const float sectionHeight = 38f;
        const float reachInterval = 0.25f;
        const string categoryKey = "craftingCategory";
        const string readyKey = "craftingOnlyReady";
        const string nearKey = "craftingOnlyNear";

        class FilterButton
        {
            public Button button;
            public RectTransform rect;
            public Image stripe;
            public TextMeshProUGUI label;
            public TextMeshProUGUI note;
            public int value;
            public int total;
            public int ready;
            public bool painted;
        }

        class Switch
        {
            public Button button;
            public RectTransform rect;
            public Image track;
            public RectTransform knob;
            public TextMeshProUGUI label;
        }

        readonly List<CraftingRow> rows = new List<CraftingRow>();
        readonly List<CraftingRow> visible = new List<CraftingRow>();
        readonly List<FilterButton> categories = new List<FilterButton>();
        readonly List<FilterButton> stations = new List<FilterButton>();
        readonly TextMeshProUGUI[] sections = new TextMeshProUGUI[3];
        RectTransform root;
        RectTransform leftColumn;
        RectTransform centerColumn;
        RectTransform rightColumn;
        RectTransform content;
        RectTransform clearRect;
        ScrollRect scroll;
        TMP_InputField search;
        Switch readySwitch;
        Switch nearSwitch;
        TextMeshProUGUI categoryTitle;
        TextMeshProUGUI stationTitle;
        TextMeshProUGUI headerTitle;
        TextMeshProUGUI headerNote;
        TextMeshProUGUI hintLabel;
        TextMeshProUGUI emptyLabel;
        Button clearButton;
        Button emptyButton;
        CraftingDetail detail;
        ItemTooltip tooltip;
        CraftingDatabase builtFor;
        CraftingCategory category;
        CraftingStationKind? station;
        CraftingRow selected;
        Vector2 laidOut;
        string searchText = "";
        bool onlyReady;
        bool onlyNear;
        bool shown;
        bool dirty;
        bool subscribed;
        bool padHints;
        bool focusSearch;
        int openedFrame = -1;
        int reachMask = 1;
        int slots = 3;
        float nextReach;

        public bool isShown => shown;
        public CraftingCategory shownCategory => category;
        public CraftingStationKind? shownStation => station;
        public CraftingRow selectedRow => selected;
        public IReadOnlyList<CraftingRow> visibleRows => visible;
        public CraftingDetail details => detail;
        public ScrollRect list => scroll;
        public string title => headerTitle.text;

        public void Build(RectTransform parent)
        {
            if (root != null) return;
            root = UiKit.CreateRect("TelaFabricacao", parent);
            UiKit.Stretch(root);
            root.gameObject.SetActive(false);
            Subscribe(true);
        }

        void Assemble()
        {
            if (detail != null) return;
            leftColumn = Column("Filtros");
            centerColumn = Column("Lista");
            rightColumn = Column("Receita");
            BuildFilters();
            BuildList();
            detail = CraftingDetail.Create(rightColumn);
            detail.recipeRequested = Reveal;
            hintLabel = UiCoreStyle.Line(UiKit.Label(root, "Dicas", "", 18f, UiTheme.textDim, TextAlignmentOptions.Center));
            hintLabel.rectTransform.anchorMin = Vector2.zero;
            hintLabel.rectTransform.anchorMax = new Vector2(1f, 0f);
            hintLabel.rectTransform.pivot = new Vector2(0.5f, 0f);
            hintLabel.rectTransform.anchoredPosition = new Vector2(0f, 6f);
            hintLabel.rectTransform.sizeDelta = new Vector2(-margin * 2f, 26f);
            tooltip = ItemTooltip.Create(root);
            category = (CraftingCategory)Mathf.Clamp(PlayerPrefs.GetInt(categoryKey, 0), 0, CraftingGuide.categoryCount - 1);
            onlyReady = PlayerPrefs.GetInt(readyKey, 0) == 1;
            onlyNear = PlayerPrefs.GetInt(nearKey, 0) == 1;
        }

        void OnDestroy()
        {
            Subscribe(false);
        }

        void Subscribe(bool value)
        {
            if (subscribed == value) return;
            subscribed = value;
            if (value)
            {
                GameEvents.localInventoryChanged += MarkDirty;
                GameEvents.localPlayerReady += Warm;
            }
            else
            {
                GameEvents.localInventoryChanged -= MarkDirty;
                GameEvents.localPlayerReady -= Warm;
            }
        }

        void Warm(PlayerAgent player)
        {
            Assemble();
            EnsureRows();
            if (shown || Game.ui == null || Game.ui.headless) return;
            Transform home = root.parent;
            root.SetParent(Game.ui.screensCanvas.transform, false);
            UiKit.Stretch(root, 0f, 0f, ScreenTabs.height, 0f);
            root.gameObject.SetActive(true);
            Refresh(true);
            root.gameObject.SetActive(false);
            root.SetParent(home, false);
            UiKit.Stretch(root);
            detail.Closed();
        }

        static void RaiseNotices(bool value)
        {
            if (Game.ui != null && Game.ui.hud != null && Game.ui.hud.notifications != null) Game.ui.hud.notifications.raised = value;
        }

        public void ShowNotice(string text, Color color)
        {
            if (detail != null && color != UiTheme.good) detail.Say(text, color);
        }

        void MarkDirty()
        {
            dirty = true;
        }

        RectTransform Column(string name)
        {
            RectTransform rect = UiKit.Panel(root, name, new Color(0.078f, 0.092f, 0.11f, 0.97f)).rectTransform;
            rect.pivot = new Vector2(0f, 1f);
            InventoryUi.Frame(rect, UiTheme.border);
            return rect;
        }

        void BuildFilters()
        {
            search = UiKit.InputField(leftColumn, "Busca", "Buscar item ou material", 20f);
            search.characterLimit = 24;
            search.onValueChanged.AddListener(SetSearch);
            search.onSubmit.AddListener(FocusResults);
            categoryTitle = Heading("CATEGORIAS");
            for (int i = 0; i < CraftingGuide.categoryCount; i++) categories.Add(CreateFilter(i, CraftingGuide.NameOf((CraftingCategory)i), Item(CraftingGuide.IconItemOf((CraftingCategory)i)), PickCategory));
            readySwitch = CreateSwitch("Só o que posso fazer", ToggleReady);
            nearSwitch = CreateSwitch("Só estações por perto", ToggleNear);
            stationTitle = Heading("ESTAÇÕES");
            for (int i = 1; i < CraftingStation.kindCount; i++) stations.Add(CreateFilter(i, CraftingStation.NameOf((CraftingStationKind)i), CraftingGuide.StationItem((CraftingStationKind)i), PickStation));
        }

        static ItemDefinition Item(string id) => Game.items != null ? Game.items.Find(id) : null;

        TextMeshProUGUI Heading(string text)
        {
            TextMeshProUGUI label = UiCoreStyle.Line(UiKit.Label(leftColumn, "Secao", text, 17f, UiTheme.accent, TextAlignmentOptions.BottomLeft));
            label.fontStyle = FontStyles.Bold;
            label.characterSpacing = 4f;
            return label;
        }

        FilterButton CreateFilter(int value, string text, ItemDefinition item, System.Action<int> picked)
        {
            var filter = new FilterButton { value = value };
            filter.button = UiKit.Button(leftColumn, "Filtro", text, () => picked(value), 20f);
            filter.rect = (RectTransform)filter.button.transform;
            filter.label = UiCoreStyle.Line(UiCoreStyle.Caption(filter.button));
            filter.label.alignment = TextAlignmentOptions.Left;
            UiKit.Stretch(filter.label.rectTransform, 52f, 58f, 0f, 0f);
            Shrink(filter.label, 20f);
            filter.stripe = UiKit.Panel(filter.rect, "Faixa", UiTheme.accent, false);
            filter.stripe.rectTransform.anchorMin = Vector2.zero;
            filter.stripe.rectTransform.anchorMax = new Vector2(0f, 1f);
            filter.stripe.rectTransform.pivot = new Vector2(0f, 0.5f);
            filter.stripe.rectTransform.anchoredPosition = Vector2.zero;
            filter.stripe.rectTransform.sizeDelta = new Vector2(4f, 0f);
            Image icon = UiKit.Icon(filter.rect, "Icone", item != null ? item.icon : null);
            icon.enabled = item != null && item.icon != null;
            CraftingGuide.Tilt(icon.rectTransform, item, 1.25f);
            UiKit.Place(icon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(29f, 0f), new Vector2(34f, 34f));
            filter.note = UiCoreStyle.Line(UiKit.Label(filter.rect, "Nota", "", 18f, UiTheme.textDim, TextAlignmentOptions.Right));
            UiKit.Stretch(filter.note.rectTransform, 100f, 12f, 0f, 0f);
            return filter;
        }

        static void Shrink(TextMeshProUGUI label, float size)
        {
            label.enableAutoSizing = true;
            label.fontSizeMin = 14f;
            label.fontSizeMax = size;
        }

        Switch CreateSwitch(string text, UnityEngine.Events.UnityAction onClick)
        {
            var toggle = new Switch();
            toggle.button = UiKit.Button(leftColumn, "Chave", text, onClick, 19f);
            toggle.rect = (RectTransform)toggle.button.transform;
            toggle.label = UiCoreStyle.Line(UiCoreStyle.Caption(toggle.button));
            toggle.label.alignment = TextAlignmentOptions.Left;
            UiKit.Stretch(toggle.label.rectTransform, 14f, 62f, 0f, 0f);
            Shrink(toggle.label, 19f);
            toggle.track = UiKit.Panel(toggle.rect, "Trilho", UiTheme.slot, false);
            UiKit.Place(toggle.track.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(46f, 22f));
            toggle.knob = UiKit.Panel(toggle.track.rectTransform, "Botao", UiTheme.text, false).rectTransform;
            return toggle;
        }

        void BuildList()
        {
            Image bar = UiKit.Panel(centerColumn, "Cabecalho", UiTheme.panelHeader, false);
            RectTransform header = bar.rectTransform;
            header.anchorMin = new Vector2(0f, 1f);
            header.anchorMax = Vector2.one;
            header.pivot = new Vector2(0.5f, 1f);
            header.anchoredPosition = Vector2.zero;
            header.sizeDelta = new Vector2(0f, headerHeight);
            headerTitle = UiCoreStyle.Line(UiKit.Label(header, "Titulo", "", 27f, UiTheme.text));
            headerTitle.fontStyle = FontStyles.Bold;
            UiKit.Stretch(headerTitle.rectTransform, 18f, 400f, 0f, 0f);
            headerNote = UiCoreStyle.Line(UiKit.Label(header, "Nota", "", 19f, UiTheme.textDim, TextAlignmentOptions.Right));
            UiKit.Stretch(headerNote.rectTransform, 200f, 18f, 0f, 0f);
            clearButton = UiKit.Button(header, "Limpar", "Ver todas", ClearStation, 18f);
            clearRect = (RectTransform)clearButton.transform;
            scroll = InventoryUi.ScrollArea(centerColumn, "Receitas", out content);
            scroll.scrollSensitivity = 60f;
            scroll.onValueChanged.AddListener(moved => Cull());
            UiKit.Stretch((RectTransform)scroll.transform, 8f, 4f, headerHeight + 6f, 8f);
            string[] names = { "DÁ PARA FAZER AGORA", "MATERIAIS PRONTOS, FALTA CHEGAR NA ESTAÇÃO", "FALTAM MATERIAIS" };
            for (int i = 0; i < sections.Length; i++)
            {
                sections[i] = UiCoreStyle.Line(UiKit.Label(content, "Secao", names[i], 18f, CraftingRow.StateColor((CraftingState)i), TextAlignmentOptions.BottomLeft));
                sections[i].fontStyle = FontStyles.Bold;
                sections[i].characterSpacing = 3f;
            }
            emptyLabel = UiKit.Label(centerColumn, "Vazio", "", 22f, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(emptyLabel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(560f, 120f));
            emptyButton = UiKit.Button(centerColumn, "MostrarTudo", "Mostrar todas as receitas", ClearFilters, 20f);
            UiKit.Place((RectTransform)emptyButton.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(320f, 50f));
        }

        void EnsureRows()
        {
            CraftingDatabase database = Game.data != null ? Game.data.crafting : null;
            if (database == builtFor) return;
            builtFor = database;
            selected = null;
            detail.Show(null);
            for (int i = 0; i < rows.Count; i++) Destroy(rows[i].gameObject);
            rows.Clear();
            visible.Clear();
            slots = 2;
            for (int i = 0; database != null && i < database.count; i++)
            {
                CraftingRecipe recipe = database.Get(i);
                if (!Complete(recipe)) continue;
                CraftingRow row = CraftingRow.Create(content, i, recipe);
                row.chosen = Select;
                row.submitted = Submit;
                AttachTooltips(row);
                rows.Add(row);
                slots = Mathf.Max(slots, row.cells.Length);
            }
            laidOut = Vector2.zero;
        }

        static bool Complete(CraftingRecipe recipe)
        {
            if (recipe == null || recipe.result == null || recipe.ingredients == null) return false;
            for (int i = 0; i < recipe.ingredients.Length; i++)
            {
                if (recipe.ingredients[i] == null || recipe.ingredients[i].item == null) return false;
            }
            return recipe.ingredients.Length > 0;
        }

        void AttachTooltips(CraftingRow row)
        {
            for (int i = 0; i < row.cells.Length; i++)
            {
                CraftingRow.Cell cell = row.cells[i];
                Hover(cell.rect.gameObject, (hover, eventData) => tooltip.ShowText(hover, MaterialTip(cell), cell.have >= cell.ingredient.amount ? UiTheme.good : UiTheme.bad, eventData.position));
            }
            Hover(row.stationCell, (hover, eventData) => tooltip.ShowText(hover, StationTip(row), row.reachable ? UiTheme.good : UiTheme.bad, eventData.position));
            Hover(row.resultCell, (hover, eventData) => tooltip.ShowItem(hover, row.recipe.result, ItemStack.empty, TooltipContext.Plain, eventData.position));
        }

        void Hover(GameObject target, System.Action<InventoryHover, PointerEventData> entered)
        {
            InventoryHover hover = InventoryHover.Attach(target, 0);
            hover.entered = entered;
            hover.exited = left => tooltip.HideFor(left);
        }

        static string MaterialTip(CraftingRow.Cell cell)
        {
            string dim = "<color=" + InventoryUi.Hex(UiTheme.textDim) + ">";
            return "<size=23><b>" + cell.ingredient.item.displayName + "</b></size>\n" + dim + "Você tem</color> <b>" + cell.have + "</b>" + dim + ", precisa de</color> <b>" + cell.ingredient.amount + "</b>\n" + dim + CraftingGuide.Sources(cell.ingredient.item) + "</color>";
        }

        static string StationTip(CraftingRow row)
        {
            string dim = "<color=" + InventoryUi.Hex(UiTheme.textDim) + ">";
            CraftingStationKind kind = row.recipe.station;
            if (kind == CraftingStationKind.Hand) return "<size=23><b>À mão</b></size>\n" + dim + "Dá para fazer em qualquer lugar.</color>";
            return "<size=23><b>" + CraftingStation.NameOf(kind) + "</b></size>\n" + dim + (row.reachable ? "Ao alcance." : "Fique a menos de " + Mathf.RoundToInt(CraftingStation.useRange) + " m dela para fabricar.") + "</color>";
        }

        public void Show(CraftingStation from)
        {
            if (root == null) return;
            shown = true;
            openedFrame = Time.frameCount;
            focusSearch = false;
            root.gameObject.SetActive(true);
            Assemble();
            EnsureRows();
            category = (CraftingCategory)Mathf.Clamp(PlayerPrefs.GetInt(categoryKey, 0), 0, CraftingGuide.categoryCount - 1);
            station = null;
            if (from != null && from.kind != CraftingStationKind.Hand)
            {
                station = from.kind;
                category = CraftingCategory.All;
            }
            RaiseNotices(true);
            detail.Opened();
            ReadReach();
            Refresh(true);
            FocusSelected();
            ShowHints();
        }

        public void Hide()
        {
            if (root == null) return;
            bool wasShown = shown;
            shown = false;
            if (detail == null) return;
            RaiseNotices(false);
            tooltip.Hide();
            detail.Closed();
            if (searchText.Length > 0)
            {
                searchText = "";
                search.SetTextWithoutNotify("");
            }
            EventSystem system = EventSystem.current;
            if (wasShown && system != null && system.currentSelectedGameObject != null && system.currentSelectedGameObject.transform.IsChildOf(root)) UiCoreStyle.ClearSelection();
            root.gameObject.SetActive(false);
        }

        void ReadReach()
        {
            nextReach = Time.unscaledTime + reachInterval;
            reachMask = CraftingStation.ReachableMask(Game.localPlayer, 0f);
        }

        void Update()
        {
            if (!shown) return;
            if (Time.unscaledTime >= nextReach)
            {
                int before = reachMask;
                ReadReach();
                if (before != reachMask) dirty = true;
                else
                {
                    RefreshStations();
                    detail.RefreshStation();
                }
            }
            Pointer pointer = Pointer.current;
            if (tooltip.isVisible && pointer != null) tooltip.Move(pointer.position.ReadValue());
            WatchDevice();
            if (focusSearch)
            {
                focusSearch = false;
                search.Select();
                search.ActivateInputField();
            }
            else if (Time.frameCount != openedFrame && !UiCoreStyle.IsEditingText()) HandleKeys();
        }

        void LateUpdate()
        {
            if (!shown) return;
            Vector2 size = root.rect.size;
            if (dirty) Refresh(false);
            else if ((size - laidOut).sqrMagnitude > 1f) Arrange();
        }

        void HandleKeys()
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad pad = Gamepad.current;
            if (keyboard != null && keyboard.qKey.wasPressedThisFrame || pad != null && pad.leftShoulder.wasPressedThisFrame) StepCategory(-1);
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame || pad != null && pad.rightShoulder.wasPressedThisFrame) StepCategory(1);
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame || pad != null && pad.buttonWest.wasPressedThisFrame) detail.CycleAmount();
            if (keyboard != null && keyboard.fKey.wasPressedThisFrame) focusSearch = true;
            if (pad != null && pad.buttonEast.wasPressedThisFrame) CloseOwner();
        }

        void WatchDevice()
        {
            Gamepad pad = Gamepad.current;
            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;
            bool usePad = padHints;
            if (mouse != null && mouse.delta.ReadValue().sqrMagnitude > 4f || keyboard != null && keyboard.anyKey.wasPressedThisFrame) usePad = false;
            else if (pad != null && (pad.leftStick.ReadValue().sqrMagnitude > 0.25f || pad.dpad.ReadValue().sqrMagnitude > 0f || pad.buttonSouth.isPressed)) usePad = true;
            if (usePad == padHints) return;
            padHints = usePad;
            ShowHints();
        }

        void ShowHints()
        {
            hintLabel.text = padHints ? "<b>Direcional</b> escolhe  ·  <b>A</b> fabrica  ·  <b>X</b> muda a quantidade  ·  <b>LB / RB</b> categoria  ·  <b>B</b> fecha" : "<b>Setas</b> ou clique escolhem  ·  <b>Enter</b> fabrica  ·  <b>R</b> muda a quantidade  ·  <b>Q / E</b> categoria  ·  <b>F</b> busca";
        }

        public void StepCategory(int step)
        {
            int next = (int)category;
            for (int i = 0; i < categories.Count; i++)
            {
                next = (next + step + categories.Count) % categories.Count;
                if (categories[next].total > 0) break;
            }
            PickCategory(next);
            FocusSelected();
        }

        public void PickCategory(int value)
        {
            category = (CraftingCategory)value;
            if (station == null) PlayerPrefs.SetInt(categoryKey, value);
            FiltersChanged();
        }

        public void PickStation(int value)
        {
            var kind = (CraftingStationKind)value;
            station = station == kind ? null : kind;
            FiltersChanged();
        }

        void ClearStation()
        {
            station = null;
            FiltersChanged();
        }

        public void ToggleReady()
        {
            onlyReady = !onlyReady;
            PlayerPrefs.SetInt(readyKey, onlyReady ? 1 : 0);
            FiltersChanged();
        }

        public void ToggleNear()
        {
            onlyNear = !onlyNear;
            PlayerPrefs.SetInt(nearKey, onlyNear ? 1 : 0);
            FiltersChanged();
        }

        public void SetSearch(string text)
        {
            string next = CraftingGuide.Normalize(text);
            if (search.text != text) search.SetTextWithoutNotify(text);
            if (next == searchText) return;
            searchText = next;
            Refresh(true);
        }

        public void ClearFilters()
        {
            category = CraftingCategory.All;
            station = null;
            onlyReady = false;
            onlyNear = false;
            searchText = "";
            search.SetTextWithoutNotify("");
            PlayerPrefs.SetInt(categoryKey, 0);
            PlayerPrefs.SetInt(readyKey, 0);
            PlayerPrefs.SetInt(nearKey, 0);
            FiltersChanged();
        }

        void FiltersChanged()
        {
            Sfx.Play(SfxId.UiMove, 0.4f);
            Refresh(true);
        }

        void FocusResults(string text)
        {
            FocusSelected();
        }

        void FocusSelected()
        {
            if (selected != null && selected.gameObject.activeInHierarchy) UiCoreStyle.Select(selected);
        }

        void Reveal(int recipeIndex)
        {
            CraftingRow target = null;
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].recipeIndex == recipeIndex) target = rows[i];
            }
            if (target == null) return;
            if (!visible.Contains(target))
            {
                category = CraftingCategory.All;
                station = null;
                searchText = "";
                search.SetTextWithoutNotify("");
                if (!Matches(target)) onlyReady = onlyNear = false;
            }
            selected = target;
            FiltersChanged();
            ScrollTo(target);
            FocusSelected();
        }

        void Select(CraftingRow row)
        {
            if (selected != row)
            {
                selected = row;
                Sfx.Play(SfxId.UiMove, 0.3f);
                detail.Show(row);
                LinkNavigation();
            }
            ScrollTo(row);
        }

        void Submit(CraftingRow row)
        {
            Select(row);
            detail.Craft();
        }

        void CloseOwner()
        {
            var owner = GetComponentInParent<UiScreen>();
            if (owner != null && owner.isOpen) owner.Close();
        }

        bool Matches(CraftingRow row)
        {
            if (onlyReady && row.craftable <= 0) return false;
            if (onlyNear && !row.reachable) return false;
            return searchText.Length == 0 || row.searchText.Contains(searchText);
        }

        bool Listed(CraftingRow row)
        {
            if (category != CraftingCategory.All && row.category != category) return false;
            return (station == null || row.recipe.station == station) && Matches(row);
        }

        void Refresh(bool refilter)
        {
            dirty = false;
            PlayerInventory inventory = InventoryBridge.LocalInventory();
            InventoryModel model = inventory != null ? inventory.model : null;
            visible.Clear();
            for (int i = 0; i < rows.Count; i++) rows[i].Evaluate(model, reachMask);
            for (int state = 0; state < sections.Length; state++)
            {
                for (int i = 0; i < rows.Count; i++)
                {
                    if ((int)rows[i].state == state && (Listed(rows[i]) || !refilter && rows[i] == selected)) visible.Add(rows[i]);
                }
            }
            if (!visible.Contains(selected)) selected = visible.Count > 0 ? visible[0] : null;
            RefreshFilters();
            RefreshHeader();
            Arrange();
            detail.Show(selected);
            if (refilter) ScrollToSelected();
        }

        void ScrollToSelected()
        {
            if (visible.Count == 0 || selected == visible[0]) scroll.verticalNormalizedPosition = 1f;
            else ScrollTo(selected);
            Cull();
        }

        void RefreshFilters()
        {
            for (int i = 0; i < categories.Count; i++)
            {
                categories[i].total = 0;
                categories[i].ready = 0;
            }
            for (int i = 0; i < rows.Count; i++)
            {
                CraftingRow row = rows[i];
                int ready = row.state == CraftingState.Ready ? 1 : 0;
                categories[0].total++;
                categories[0].ready += ready;
                categories[(int)row.category].total++;
                categories[(int)row.category].ready += ready;
            }
            for (int i = 0; i < categories.Count; i++)
            {
                FilterButton filter = categories[i];
                PaintFilter(filter, (int)category == filter.value);
                InventoryUi.SetText(filter.note, "<color=" + InventoryUi.Hex(filter.ready > 0 ? UiTheme.good : UiTheme.textDim) + ">" + filter.ready + "</color>/" + filter.total);
            }
            RefreshStations();
            PaintSwitch(readySwitch, onlyReady);
            PaintSwitch(nearSwitch, onlyNear);
        }

        void RefreshStations()
        {
            PlayerAgent player = Game.localPlayer;
            for (int i = 0; i < stations.Count; i++)
            {
                FilterButton filter = stations[i];
                var kind = (CraftingStationKind)filter.value;
                PaintFilter(filter, station == kind);
                bool near = (reachMask & 1 << filter.value) != 0;
                string note = "longe";
                Color color = UiTheme.textDim;
                if (near)
                {
                    note = "aqui";
                    color = UiTheme.good;
                }
                else if (player != null && CraftingStation.TryNearest(kind, player.transform.position, stationHintRange, out float distance))
                {
                    note = Mathf.CeilToInt(distance) + " m";
                    color = UiTheme.accent;
                }
                InventoryUi.SetText(filter.note, note);
                InventoryUi.SetColor(filter.note, color);
            }
        }

        static void PaintFilter(FilterButton filter, bool lit)
        {
            if (filter.painted && filter.stripe.enabled == lit) return;
            filter.painted = true;
            filter.stripe.enabled = lit;
            ColorBlock colors = filter.button.colors;
            colors.normalColor = lit ? new Color(0.27f, 0.23f, 0.14f, 1f) : new Color(1f, 1f, 1f, 0.035f);
            colors.highlightedColor = lit ? new Color(0.34f, 0.29f, 0.17f, 1f) : new Color(1f, 1f, 1f, 0.12f);
            colors.selectedColor = colors.highlightedColor;
            filter.button.colors = colors;
            filter.label.color = lit ? UiTheme.accent : UiTheme.text;
        }

        static void PaintSwitch(Switch toggle, bool on)
        {
            toggle.track.color = on ? new Color(0.28f, 0.6f, 0.24f, 1f) : new Color(0.24f, 0.26f, 0.29f, 1f);
            UiKit.Place(toggle.knob, new Vector2(on ? 1f : 0f, 0.5f), new Vector2(on ? 1f : 0f, 0.5f), new Vector2(on ? -3f : 3f, 0f), new Vector2(18f, 16f));
            toggle.label.color = on ? UiTheme.text : new Color(0.78f, 0.8f, 0.84f, 1f);
        }

        void RefreshHeader()
        {
            string text = station != null ? CraftingStation.NameOf(station.Value) : CraftingGuide.NameOf(category);
            if (station != null && category != CraftingCategory.All) text += "  ·  " + CraftingGuide.NameOf(category);
            if (searchText.Length > 0) text += "  ·  “" + search.text.Trim() + "”";
            InventoryUi.SetText(headerTitle, text);
            int ready = 0;
            for (int i = 0; i < visible.Count; i++)
            {
                if (visible[i].state == CraftingState.Ready) ready++;
            }
            string total = visible.Count == 1 ? "1 receita" : visible.Count + " receitas";
            InventoryUi.SetText(headerNote, total + "  ·  <color=" + InventoryUi.Hex(ready > 0 ? UiTheme.good : UiTheme.textDim) + ">" + ready + (ready == 1 ? " pronta" : " prontas") + "</color>");
            UiKit.SetActive(clearButton, station != null);
            if (station != null)
            {
                float left = 18f + headerTitle.GetPreferredValues(headerTitle.text).x + 18f;
                UiKit.Place(clearRect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(left, 0f), new Vector2(116f, 36f));
            }
            bool empty = visible.Count == 0;
            UiKit.SetActive(emptyLabel, empty);
            UiKit.SetActive(emptyButton, empty);
            if (empty) InventoryUi.SetText(emptyLabel, EmptyText());
        }

        string EmptyText()
        {
            if (searchText.Length > 0) return "Nenhuma receita com “" + search.text.Trim() + "” nestes filtros.";
            if (onlyReady) return "Com o que você carrega ainda não dá para fazer nada daqui.";
            if (onlyNear) return "Nenhuma estação destas receitas está por perto.";
            return "Nenhuma receita aqui.";
        }

        void Arrange()
        {
            Vector2 size = root.rect.size;
            if (size.x < 100f || size.y < 100f) return;
            bool resized = (size - laidOut).sqrMagnitude > 1f;
            laidOut = size;
            float leftWidth = Mathf.Clamp(size.x * 0.18f, 292f, 350f);
            float rightWidth = Mathf.Clamp(size.x * 0.27f, 450f, 540f);
            float centerWidth = size.x - margin * 2f - gap * 2f - leftWidth - rightWidth;
            float height = size.y - margin - hintHeight - 6f;
            if (resized)
            {
                PlaceColumn(leftColumn, margin, leftWidth, height);
                PlaceColumn(centerColumn, margin + leftWidth + gap, centerWidth, height);
                PlaceColumn(rightColumn, margin + leftWidth + centerWidth + gap * 2f, rightWidth, height);
                ArrangeFilters(leftWidth, height);
                detail.SetWidth(rightWidth);
                for (int i = 0; i < rows.Count; i++) rows[i].Arrange(centerWidth - 32f, slots);
            }
            ArrangeRows();
            LinkNavigation();
        }

        static void PlaceColumn(RectTransform rect, float x, float width, float height)
        {
            UiKit.Place(rect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -margin), new Vector2(width, height));
        }

        void ArrangeFilters(float width, float height)
        {
            const float side = 12f;
            const float spacing = 4f;
            const float heading = 30f;
            int lines = 0;
            for (int i = 0; i < categories.Count; i++) lines += Used(i) ? 1 : 0;
            lines += stations.Count + 2;
            float each = Mathf.Clamp((height - 48f - heading * 2f - 40f) / lines - spacing, 32f, 50f);
            float inner = width - side * 2f;
            float y = side;
            UiCoreStyle.TopLeft((RectTransform)search.transform, side, y, inner, 48f);
            y += 50f;
            UiCoreStyle.TopLeft(categoryTitle.rectTransform, side, y, inner, heading - 4f);
            y += heading;
            for (int i = 0; i < categories.Count; i++)
            {
                UiKit.SetActive(categories[i].button, Used(i));
                if (!Used(i)) continue;
                UiCoreStyle.TopLeft(categories[i].rect, side, y, inner, each);
                y += each + spacing;
            }
            y += 8f;
            UiCoreStyle.TopLeft(readySwitch.rect, side, y, inner, each);
            y += each + spacing;
            UiCoreStyle.TopLeft(nearSwitch.rect, side, y, inner, each);
            y += each + spacing;
            UiCoreStyle.TopLeft(stationTitle.rectTransform, side, y, inner, heading - 4f);
            y += heading;
            for (int i = 0; i < stations.Count; i++)
            {
                UiCoreStyle.TopLeft(stations[i].rect, side, y, inner, each);
                y += each + spacing;
            }
        }

        bool Used(int index)
        {
            if (index == 0) return true;
            for (int i = 0; i < rows.Count; i++)
            {
                if ((int)rows[i].category == index) return true;
            }
            return false;
        }

        void ArrangeRows()
        {
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].gameObject.activeSelf && !visible.Contains(rows[i])) rows[i].gameObject.SetActive(false);
            }
            for (int i = 0; i < sections.Length; i++) sections[i].enabled = false;
            float y = 2f;
            int section = -1;
            for (int i = 0; i < visible.Count; i++)
            {
                CraftingRow row = visible[i];
                if ((int)row.state != section)
                {
                    section = (int)row.state;
                    if (i > 0) y += 8f;
                    RectTransform heading = sections[section].rectTransform;
                    sections[section].enabled = true;
                    heading.anchorMin = new Vector2(0f, 1f);
                    heading.anchorMax = Vector2.one;
                    heading.pivot = new Vector2(0.5f, 1f);
                    heading.anchoredPosition = new Vector2(0f, -y);
                    heading.sizeDelta = new Vector2(-20f, sectionHeight - 8f);
                    y += sectionHeight;
                }
                row.rect.anchoredPosition = new Vector2(0f, -y);
                y += CraftingRow.height + rowGap;
            }
            content.sizeDelta = new Vector2(0f, y + 4f);
            Cull();
        }

        void Cull()
        {
            const float reserve = CraftingRow.height * 2f;
            float top = content.anchoredPosition.y - reserve;
            float bottom = content.anchoredPosition.y + scroll.viewport.rect.height + reserve;
            for (int i = 0; i < visible.Count; i++)
            {
                CraftingRow row = visible[i];
                float y = -row.rect.anchoredPosition.y;
                bool near = row == selected || y + CraftingRow.height > top && y < bottom;
                if (row.gameObject.activeSelf != near) row.gameObject.SetActive(near);
            }
        }

        void LinkNavigation()
        {
            Selectable middle = selected != null && visible.Contains(selected) ? selected : visible.Count > 0 ? visible[0] : null;
            Selectable aside = categories[(int)category].button;
            for (int i = 0; i < visible.Count; i++) Link(visible[i], i > 0 ? visible[i - 1] : null, i + 1 < visible.Count ? visible[i + 1] : null, aside, detail.craft);
            Selectable previous = search;
            Button first = null;
            Selectable last = search;
            for (int i = 0; i < categories.Count + 2 + stations.Count; i++)
            {
                Button button = LeftButton(i);
                if (!button.gameObject.activeSelf) continue;
                if (first == null) first = button;
                Link(button, previous, NextLeft(i), null, middle);
                previous = button;
                last = button;
            }
            Link(search, null, first, null, middle);
            Button one = detail.firstAmount;
            Link(detail.craft, one, null, middle, null);
            var amount = new Navigation { mode = Navigation.Mode.Automatic };
            if (one.navigation.mode != Navigation.Mode.Automatic) one.navigation = amount;
        }

        Button LeftButton(int index)
        {
            if (index < categories.Count) return categories[index].button;
            index -= categories.Count;
            if (index == 0) return readySwitch.button;
            return index == 1 ? nearSwitch.button : stations[index - 2].button;
        }

        Selectable NextLeft(int index)
        {
            for (int i = index + 1; i < categories.Count + 2 + stations.Count; i++)
            {
                if (LeftButton(i).gameObject.activeSelf) return LeftButton(i);
            }
            return null;
        }

        static void Link(Selectable target, Selectable up, Selectable down, Selectable left, Selectable right)
        {
            target.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = up, selectOnDown = down, selectOnLeft = left, selectOnRight = right };
        }

        void ScrollTo(CraftingRow row)
        {
            if (row == null) return;
            float overflow = content.rect.height - scroll.viewport.rect.height;
            if (overflow <= 1f) return;
            float top = -row.rect.anchoredPosition.y;
            if (visible.Count > 0 && row == visible[0]) top = 0f;
            else if (IsFirstOfSection(row)) top -= sectionHeight;
            float bottom = -row.rect.anchoredPosition.y + CraftingRow.height + rowGap;
            float offset = content.anchoredPosition.y;
            if (top < offset) offset = top;
            else if (bottom > offset + scroll.viewport.rect.height) offset = bottom - scroll.viewport.rect.height;
            else return;
            scroll.StopMovement();
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, Mathf.Clamp(offset, 0f, overflow));
            Cull();
        }

        bool IsFirstOfSection(CraftingRow row)
        {
            int index = visible.IndexOf(row);
            return index > 0 && visible[index - 1].state != row.state;
        }
    }
}
