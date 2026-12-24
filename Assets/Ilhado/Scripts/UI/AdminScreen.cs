using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Ilhado
{
    public enum AdminPage
    {
        Items,
        Creatures,
        Bosses,
        Vehicles,
        Places,
        Players,
        Server,
        Vulto
    }

    public partial class AdminScreen : UiScreen
    {
        const float windowWidth = 1280f;
        const float windowHeight = 800f;
        const float navWidth = 220f;
        const float toolHeight = 44f;
        const float footerHeight = 44f;
        const float tileHeight = 58f;
        const float tileGap = 6f;
        const int columns = 3;
        const string unlockEntry = "#destrancar";

        static readonly string[] pageNames = { "Itens", "Criaturas", "Chefes", "Veículos", "Lugares", "Jogadores", "Servidor" };
        static readonly string[] groupNames = { "Tudo", "Armas", "Munição", "Roupas", "Comida e cura", "Construção", "Explosivos", "Melhorias", "Outros" };
        static readonly int[] itemAmounts = { 1, 5, 20, 100 };
        static readonly int[] creatureAmounts = { 1, 3, 5, 10 };

        sealed class Entry
        {
            public string id;
            public string title;
            public string note;
            public Sprite icon;
            public Color color = UiTheme.text;
            public int number;
            public int group;
        }

        sealed class Tile
        {
            public RectTransform rect;
            public InventoryUi.ItemIcon icon;
            public TextMeshProUGUI title;
            public TextMeshProUGUI note;
            public Entry entry;
        }

        readonly List<UiListButton> nav = new List<UiListButton>();
        readonly List<Tile> tiles = new List<Tile>();
        readonly List<Entry> shown = new List<Entry>();
        readonly Dictionary<AdminPage, List<Entry>> catalog = new Dictionary<AdminPage, List<Entry>>();
        readonly List<ulong> targetIds = new List<ulong>();
        RectTransform host;
        RectTransform window;
        RectTransform tools;
        RectTransform groupsRow;
        RectTransform listArea;
        RectTransform tileContent;
        RectTransform playersArea;
        RectTransform serverArea;
        ScrollRect tileScroll;
        TextMeshProUGUI emptyLabel;
        TMP_InputField search;
        RectTransform searchBox;
        RectTransform itemAmountBox;
        RectTransform creatureAmountBox;
        RectTransform targetBox;
        RectTransform giantBox;
        MenuChoice itemAmount;
        MenuChoice creatureAmount;
        MenuChoice groupChoice;
        MenuSelector targetSelector;
        MenuToggle giantToggle;
        AdminPage page;
        ulong target = AdminSystem.everyone;
        bool targetChosen;
        float nextPoll;
        int playersSignature;
        bool stale = true;

        protected override void Build()
        {
            host = InventoryUi.PrepareHost(this);
            UiCoreStyle.Overlay(host, UiTheme.overlay);
            window = InventoryUi.Window(host, "Admin", new Vector2(windowWidth, windowHeight));
            TextMeshProUGUI title = UiCoreStyle.Header(window, "Painel de admin");
            UiCoreStyle.CloseButton((RectTransform)title.transform.parent, Close);
            RectTransform side = UiKit.CreateRect("Paginas", window);
            UiCoreStyle.TopLeft(side, UiTheme.gapLarge, UiCoreStyle.headerHeight + UiTheme.gapLarge, navWidth, 600f);
            for (int i = 0; i < pageNames.Length; i++)
            {
                AdminPage target = (AdminPage)i;
                UiListButton button = UiListButton.Create(side, pageNames[i], pageNames[i], () => ShowPage(target));
                button.icon.enabled = false;
                UiKit.Stretch(button.label.rectTransform, 20f, 14f, 0f, 0f);
                UiCoreStyle.TopLeft(button.rect, 0f, i * (UiTheme.buttonLarge + UiTheme.gapTiny), navWidth, UiTheme.buttonLarge);
                nav.Add(button);
            }
            RectTransform body = UiKit.CreateRect("Corpo", window);
            UiKit.Stretch(body, UiTheme.gapLarge * 2f + navWidth, UiTheme.gapLarge, UiCoreStyle.headerHeight + UiTheme.gapLarge, footerHeight + UiTheme.gapSmall);
            BuildTools(body);
            listArea = UiKit.CreateRect("Lista", body);
            tileScroll = UiCoreStyle.ScrollArea(listArea, "Rolagem", out tileContent);
            UiKit.Stretch((RectTransform)tileScroll.transform);
            emptyLabel = UiKit.Label(listArea, "Vazio", "Nada encontrado.", UiTheme.bodySize, UiTheme.textDim, TextAlignmentOptions.Top);
            UiKit.Stretch(emptyLabel.rectTransform, 0f, 0f, 60f, 0f);
            BuildPlayers(body);
            BuildServer(body);
            TextMeshProUGUI footer = UiKit.Label(window, "Aviso", "Tudo que é feito aqui aparece no chat para todos.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Left);
            UiCoreStyle.Bottom(footer.rectTransform, footerHeight);
            footer.rectTransform.offsetMin = new Vector2(UiTheme.gapLarge, 0f);
            BuildVulto(side, body, title, footer);
            AdminSystem.changed += MarkStale;
        }

        protected override void OnDestroy()
        {
            AdminSystem.changed -= MarkStale;
            VultoOrders.changed -= MarkStale;
            ListenKeys(false);
            base.OnDestroy();
        }

        void MarkStale() => stale = true;

        void BuildTools(RectTransform body)
        {
            float width = windowWidth - navWidth - UiTheme.gapLarge * 3f;
            tools = UiKit.CreateRect("Ferramentas", body);
            UiCoreStyle.Top(tools, toolHeight);
            searchBox = Box(tools, 0f, 300f);
            search = UiKit.InputField(searchBox, "Busca", "Procurar", UiTheme.smallSize);
            search.lineType = TMP_InputField.LineType.SingleLine;
            search.richText = false;
            UiKit.Stretch((RectTransform)search.transform);
            search.onValueChanged.AddListener(text => FillTiles());
            itemAmountBox = Box(tools, 316f, 260f);
            itemAmount = MenuWidgets.ChoiceIn(itemAmountBox, itemAmounts.Select(value => "×" + value).ToArray(), value => { });
            itemAmount.Set(0);
            creatureAmountBox = Box(tools, 0f, 300f);
            creatureAmount = MenuWidgets.ChoiceIn(creatureAmountBox, creatureAmounts.Select(value => "×" + value).ToArray(), value => { });
            creatureAmount.Set(0);
            giantBox = Box(tools, 316f, 300f);
            giantToggle = MenuWidgets.ToggleIn(giantBox, value => NameGiant());
            targetBox = Box(tools, 592f, width - 592f);
            targetSelector = MenuWidgets.SelectorIn(targetBox, StepTarget);
            groupsRow = UiKit.CreateRect("Categorias", body);
            UiCoreStyle.Top(groupsRow, toolHeight).anchoredPosition = new Vector2(0f, -(toolHeight + UiTheme.gapSmall));
            groupChoice = MenuWidgets.ChoiceIn(groupsRow, groupNames, value => FillTiles(), width);
            groupChoice.Set(0);
            NameGiant();
        }

        static RectTransform Box(RectTransform parent, float x, float width)
        {
            RectTransform box = UiKit.CreateRect("Campo", parent);
            box.anchorMin = Vector2.zero;
            box.anchorMax = new Vector2(0f, 1f);
            box.pivot = new Vector2(0f, 0.5f);
            box.anchoredPosition = new Vector2(x, 0f);
            box.sizeDelta = new Vector2(width, 0f);
            return box;
        }

        void NameGiant() => giantToggle.caption.text = "Gigante";

        protected override void OnOpened()
        {
            if (!canOpen)
            {
                Close();
                return;
            }
            InventoryUi.FitWindow(window, host, new Vector2(windowWidth, windowHeight), 40f);
            Collect();
            if (!targetChosen && Game.localPlayer != null) target = Game.localPlayer.OwnerClientId;
            ListenKeys(true);
            ShowPage(page);
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            ListenKeys(false);
            UiCoreStyle.ClearSelection();
            Sfx.Play(SfxId.UiClose, 0.45f);
        }

        void Update()
        {
            if (!isOpen) return;
            if (!canOpen)
            {
                Close();
                return;
            }
            InventoryUi.FitWindow(window, host, new Vector2(windowWidth, windowHeight), 40f);
            if (!stale && Time.unscaledTime < nextPoll) return;
            nextPoll = Time.unscaledTime + 0.25f;
            stale = false;
            RefreshTarget();
            RefreshPlayers();
            RefreshServer();
            RefreshVulto();
        }

        public void ShowPage(AdminPage next)
        {
            page = AllowedPage(next);
            for (int i = 0; i < nav.Count; i++) nav[i].Paint(i == (int)page);
            bool items = page == AdminPage.Items;
            bool creatures = page == AdminPage.Creatures;
            bool list = page < AdminPage.Players;
            bool hasTools = items || creatures || page == AdminPage.Places;
            tools.gameObject.SetActive(hasTools);
            searchBox.gameObject.SetActive(items || page == AdminPage.Places);
            itemAmountBox.gameObject.SetActive(items);
            targetBox.gameObject.SetActive(items);
            groupsRow.gameObject.SetActive(items);
            creatureAmountBox.gameObject.SetActive(creatures);
            giantBox.gameObject.SetActive(creatures);
            listArea.gameObject.SetActive(list);
            playersArea.gameObject.SetActive(page == AdminPage.Players);
            serverArea.gameObject.SetActive(page == AdminPage.Server);
            float top = (hasTools ? toolHeight + UiTheme.gap : 0f) + (items ? toolHeight + UiTheme.gapSmall : 0f);
            UiKit.Stretch(listArea, 0f, 0f, top, 0f);
            search.SetTextWithoutNotify(string.Empty);
            stale = true;
            ShowVulto();
            if (list) FillTiles();
        }

        void StepTarget(int step)
        {
            FindTargets();
            int index = Mathf.Max(0, targetIds.IndexOf(target));
            target = targetIds[(index + step + targetIds.Count) % targetIds.Count];
            targetChosen = true;
            RefreshTarget();
        }

        void FindTargets()
        {
            targetIds.Clear();
            if (Game.localPlayer != null) targetIds.Add(Game.localPlayer.OwnerClientId);
            foreach (PlayerAgent player in Players()) if (player != Game.localPlayer) targetIds.Add(player.OwnerClientId);
            targetIds.Add(AdminSystem.everyone);
        }

        void RefreshTarget()
        {
            FindTargets();
            if (!targetIds.Contains(target)) target = targetIds[0];
            PlayerAgent player = target == AdminSystem.everyone ? null : Game.FindPlayer(target);
            targetSelector.SetValue(target == AdminSystem.everyone ? "Para todos" : player == null || player == Game.localPlayer ? "Para mim" : "Para " + UiCoreStyle.Escape(player.displayName));
        }

        static IEnumerable<PlayerAgent> Players() => Game.players.Where(player => player != null && player.IsSpawned && !string.IsNullOrEmpty(player.displayName));

        void Use(Entry entry)
        {
            Sfx.Play(SfxId.UiConfirm, 0.6f);
            switch (page)
            {
                case AdminPage.Items: AdminSystem.Ask(AdminAction.Item, entry.id, itemAmounts[Mathf.Max(0, itemAmount.value)], target); break;
                case AdminPage.Creatures: AdminSystem.Ask(giantToggle.value ? AdminAction.Giant : AdminAction.Enemy, entry.id, creatureAmounts[Mathf.Max(0, creatureAmount.value)]); break;
                case AdminPage.Bosses: AdminSystem.Ask(AdminAction.Boss, entry.id); break;
                case AdminPage.Vehicles: AdminSystem.Ask(entry.id.Length == 0 ? AdminAction.Repair : entry.id == unlockEntry ? AdminAction.Unlock : AdminAction.Vehicle, entry.id == unlockEntry ? string.Empty : entry.id); break;
                case AdminPage.Places: AdminSystem.Ask(AdminAction.Place, string.Empty, entry.number); break;
            }
        }

        void Collect()
        {
            catalog.Clear();
            var items = new List<Entry>();
            if (Game.items != null && Game.items.items != null)
            {
                foreach (ItemDefinition definition in Game.items.items)
                {
                    if (definition == null || string.IsNullOrEmpty(definition.id)) continue;
                    string kind = definition.weapon != null ? InventoryText.WeaponName(definition.weapon) : InventoryText.CategoryName(definition.category);
                    items.Add(new Entry { id = definition.id, title = definition.displayName, note = kind, icon = definition.icon, color = ItemRules.RarityColor(definition.rarity), group = IsVehicleAmmo(definition.id) ? 2 : GroupOf(definition.category), number = (int)definition.category });
                }
            }
            catalog[AdminPage.Items] = items.OrderBy(entry => entry.group).ThenBy(entry => entry.number).ThenBy(entry => entry.title).ToList();
            var creatures = new List<Entry>();
            var bosses = new List<Entry>();
            if (Game.data != null)
            {
                foreach (GameObject prefab in Game.data.enemyPrefabs)
                {
                    Enemy enemy = prefab != null ? prefab.GetComponent<Enemy>() : null;
                    if (enemy != null) creatures.Add(new Entry { id = enemy.enemyId, title = enemy.displayName, note = Mathf.RoundToInt(enemy.maxHealth) + " de vida" });
                }
                foreach (GameObject prefab in Game.data.bossPrefabs)
                {
                    BossBase boss = prefab != null ? prefab.GetComponent<BossBase>() : null;
                    if (boss != null) bosses.Add(new Entry { id = boss.bossId, title = boss.displayName, note = Mathf.RoundToInt(boss.baseHealth) + " de vida", color = UiTheme.bad });
                }
            }
            catalog[AdminPage.Creatures] = creatures.OrderBy(entry => entry.title).ToList();
            catalog[AdminPage.Bosses] = bosses.OrderBy(entry => entry.title).ToList();
            var vehicles = new List<Entry> { new Entry { id = string.Empty, title = "Consertar e abastecer", note = "O veículo mais perto", color = UiTheme.good }, new Entry { id = unlockEntry, title = "Destrancar", note = "O veículo mais perto", color = UiTheme.good } };
            if (VehicleSystem.instance != null)
            {
                foreach (Vehicle vehicle in VehicleSystem.instance.prefabs)
                {
                    if (vehicle != null) vehicles.Add(new Entry { id = vehicle.kind, title = vehicle.displayName, note = vehicle.armament != null ? "Tanque cheio e com munição" : "Tanque cheio, na sua frente" });
                }
            }
            catalog[AdminPage.Vehicles] = vehicles;
            var places = new List<Entry>();
            if (Game.pois != null && Game.localPlayer != null)
            {
                for (int i = 0; i < Game.pois.pois.Count; i++)
                {
                    PoiInfo place = Game.pois.pois[i];
                    float distance = Vector3.Distance(place.position, Game.localPlayer.transform.position);
                    places.Add(new Entry { id = place.name, title = place.name, note = Mathf.RoundToInt(distance) + " m", number = i });
                }
            }
            catalog[AdminPage.Places] = places.OrderBy(entry => entry.title).ToList();
        }

        static bool IsVehicleAmmo(string id) => VehicleSystem.instance != null && VehicleSystem.instance.prefabs.Any(vehicle => vehicle != null && vehicle.armament != null && vehicle.armament.stations.Any(station => station.ammo == id));

        static int GroupOf(ItemCategory category)
        {
            switch (category)
            {
                case ItemCategory.Weapon:
                case ItemCategory.Melee: return 1;
                case ItemCategory.Ammo: return 2;
                case ItemCategory.Clothing: return 3;
                case ItemCategory.Food:
                case ItemCategory.Drink:
                case ItemCategory.Medical: return 4;
                case ItemCategory.Placeable:
                case ItemCategory.Material:
                case ItemCategory.Tool: return 5;
                case ItemCategory.Explosive: return 6;
                case ItemCategory.Attachment:
                case ItemCategory.Mod:
                case ItemCategory.Relic: return 7;
                default: return 8;
            }
        }

        void FillTiles()
        {
            shown.Clear();
            string wanted = search.text.Trim();
            int group = page == AdminPage.Items ? Mathf.Max(0, groupChoice.value) : 0;
            if (catalog.TryGetValue(page, out List<Entry> entries))
            {
                foreach (Entry entry in entries)
                {
                    if (group > 0 && entry.group != group) continue;
                    if (wanted.Length > 0 && !Matches(entry.title, wanted) && !Matches(entry.id, wanted)) continue;
                    shown.Add(entry);
                }
            }
            float width = (windowWidth - navWidth - UiTheme.gapLarge * 3f - UiCoreStyle.scrollbarSpace - tileGap * (columns - 1)) / columns;
            for (int i = 0; i < shown.Count; i++)
            {
                if (i >= tiles.Count) tiles.Add(CreateTile());
                Tile tile = tiles[i];
                Entry entry = shown[i];
                tile.entry = entry;
                tile.rect.gameObject.SetActive(true);
                UiCoreStyle.TopLeft(tile.rect, i % columns * (width + tileGap), i / columns * (tileHeight + tileGap), width, tileHeight);
                bool pictured = page == AdminPage.Items;
                tile.icon.rect.gameObject.SetActive(pictured);
                if (pictured) tile.icon.Show(entry.icon, entry.title, entry.color);
                UiKit.Stretch(tile.title.rectTransform, pictured ? 76f : 18f, 10f, 8f, 26f);
                UiKit.Stretch(tile.note.rectTransform, pictured ? 76f : 18f, 10f, 30f, 6f);
                tile.title.text = entry.title;
                tile.title.color = entry.color;
                tile.note.text = entry.note;
            }
            for (int i = shown.Count; i < tiles.Count; i++) tiles[i].rect.gameObject.SetActive(false);
            int rows = (shown.Count + columns - 1) / columns;
            tileContent.sizeDelta = new Vector2(0f, rows * (tileHeight + tileGap));
            tileContent.anchoredPosition = Vector2.zero;
            emptyLabel.gameObject.SetActive(shown.Count == 0);
        }

        static bool Matches(string text, string wanted) => System.Globalization.CultureInfo.InvariantCulture.CompareInfo.IndexOf(text, wanted, System.Globalization.CompareOptions.IgnoreCase | System.Globalization.CompareOptions.IgnoreNonSpace) >= 0;

        Tile CreateTile()
        {
            var tile = new Tile();
            Button button = Plain(tileContent, string.Empty, () => Use(tile.entry));
            tile.rect = (RectTransform)button.transform;
            tile.icon = InventoryUi.ItemIcon.Create(tile.rect, "Icone", 46f);
            UiKit.Place(tile.icon.rect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(6f, 0f), new Vector2(62f, 46f));
            tile.title = UiCoreStyle.Line(UiKit.Label(tile.rect, "Titulo", string.Empty, UiTheme.smallSize, UiTheme.text));
            tile.title.fontStyle = FontStyles.Bold;
            tile.note = UiCoreStyle.Line(UiKit.Label(tile.rect, "Nota", string.Empty, UiTheme.tinySize, UiTheme.textDim));
            return tile;
        }

        static Button Plain(Transform parent, string text, UnityAction onClick)
        {
            Button button = UiCoreStyle.Button(parent, "Botao", text, onClick, UiTheme.smallSize);
            UiCoreStyle.Paint(button, UiTheme.row, UiTheme.rowHover);
            return button;
        }
    }
}
