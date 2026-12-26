using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Ilhado
{
    public class MainMenu : UiScreen, IMenuFocus
    {
        public float columnLeft = 120f;
        public float titleHeight = 118f;
        public float buttonWidth = 400f;
        public float mainButton = 62f;
        public float sideButton = 54f;
        public float buttonSpacing = 7f;
        public float groupSpacing = 24f;
        public float panelLeft = 740f;
        public float panelWidth = 880f;
        public float hostHeight = 756f;
        public float joinHeight = 736f;
        public int maxWorldNameLength = 28;

        enum Section
        {
            None,
            Host,
            Join
        }

        const string remadeVersion = "0.7.1";
        static readonly string[] failureWords = { "falha", "perdida", "recus", "indisponível", "digite", "não foi possível", "desconectado pelo" };
        const float plateEdge = 22f;
        const float titleGap = 134f;
        const float footerRoom = 128f;
        static readonly Color plateRest = new Color(0.03f, 0.06f, 0.08f, 0f);
        static readonly Color plateHover = new Color(0.03f, 0.06f, 0.08f, 0.62f);
        static readonly Color platePressed = new Color(0.03f, 0.06f, 0.08f, 0.86f);
        static readonly Color seaShade = new Color(0.015f, 0.045f, 0.065f, 1f);
        static readonly Color cream = new Color(0.985f, 0.955f, 0.89f, 1f);

        readonly List<UiCoreTween> buttonTweens = new List<UiCoreTween>();
        readonly List<GameObject> worldRows = new List<GameObject>();
        readonly StringBuilder builder = new StringBuilder(256);

        UiCoreTween titleTween;
        RectTransform titleBlock;
        bool greeted;
        bool built;
        float columnTop;
        TextMeshProUGUI profileLabel;
        TextMeshProUGUI menuStatus;
        Button hostButton;
        Button joinButton;
        Button journalButton;
        bool titleCovered;
        MenuButtonFx hostFx;
        MenuButtonFx joinFx;
        RectTransform hostPanel;
        UiCoreTween hostTween;
        RectTransform worldList;
        TextMeshProUGUI emptyLabel;
        TMP_InputField worldNameField;
        MenuSelector mapSelector;
        TextMeshProUGUI mapDescription;
        TMP_InputField seedField;
        MenuToggle pvpToggle;
        MenuToggle coopToggle;
        TextMeshProUGUI rulesHint;
        int shownBindings;
        RectTransform quickPanel;
        UiCoreTween quickTween;
        ServerListView quickList;
        TextMeshProUGUI quickTitle;
        bool quickShown;
        Button createButton;
        TextMeshProUGUI hostStatus;
        RectTransform joinPanel;
        UiCoreTween joinTween;
        ServerListView joinList;
        TMP_InputField addressField;
        TMP_InputField portField;
        Button connectButton;
        TextMeshProUGUI joinStatus;
        Section section;
        int mapIndex;
        string lastStatus = string.Empty;
        TextMeshProUGUI updateNotice;
        Button updateButton;
        int shownUpdate = -1;

        public override bool closeOnEscape => false;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            Image shade = UiKit.Panel(rect, "Shade", new Color(seaShade.r, seaShade.g, seaShade.b, 0.74f), false);
            shade.sprite = UiCoreStyle.horizontalFadeSprite;
            RectTransform shadeRect = shade.rectTransform;
            shadeRect.anchorMin = new Vector2(0f, 0f);
            shadeRect.anchorMax = new Vector2(0f, 1f);
            shadeRect.pivot = new Vector2(0f, 0.5f);
            shadeRect.anchoredPosition = Vector2.zero;
            shadeRect.sizeDelta = new Vector2(1060f, 0f);
            Image bottomShade = UiKit.Panel(rect, "BottomShade", new Color(seaShade.r, seaShade.g, seaShade.b, 0.42f), false);
            bottomShade.sprite = UiCoreStyle.verticalFadeSprite;
            RectTransform bottomRect = bottomShade.rectTransform;
            bottomRect.anchorMin = new Vector2(0f, 0f);
            bottomRect.anchorMax = new Vector2(1f, 0f);
            bottomRect.pivot = new Vector2(0.5f, 0f);
            bottomRect.anchoredPosition = Vector2.zero;
            bottomRect.sizeDelta = new Vector2(0f, 190f);
            BuildTitle();
            BuildColumn();
            BuildFooter();
            BuildHostPanel();
            BuildJoinPanel();
            BuildQuickPanel();
            built = true;
            Arrange();
            GameEvents.connectionStatus += OnConnectionStatus;
        }

        protected override void OnDestroy()
        {
            GameEvents.connectionStatus -= OnConnectionStatus;
            base.OnDestroy();
        }

        void OnRectTransformDimensionsChange()
        {
            if (built) Arrange();
        }

        void BuildTitle()
        {
            titleBlock = UiKit.CreateRect("TitleBlock", rect);
            float width = MenuTitle.WidthFor(titleHeight);
            UiCoreStyle.TopLeft(titleBlock, columnLeft, 0f, width, titleHeight + 100f);
            RectTransform letters = UiKit.CreateRect("Title", titleBlock);
            letters.gameObject.AddComponent<Canvas>();
            var title = letters.gameObject.AddComponent<MenuTitle>();
            title.color = cream;
            title.raycastTarget = false;
            UiCoreStyle.TopLeft(letters, 0f, 0f, width, titleHeight);
            TextMeshProUGUI tagline = UiCoreStyle.Line(UiCoreStyle.Text(titleBlock, "Tagline", "sobreviva, construa, saqueie", 27f, cream, TextAlignmentOptions.TopLeft));
            UiCoreStyle.TopLeft(tagline.rectTransform, 0f, titleHeight + 48f, width, 40f);
            titleTween = UiCoreTween.Attach(titleBlock, 0.4f);
        }

        void BuildColumn()
        {
            hostButton = AddMenuButton("Host", "Hospedar", () => ToggleSection(Section.Host), true);
            joinButton = AddMenuButton("Join", "Entrar", () => ToggleSection(Section.Join), true);
            AddMenuButton("Character", "Personagem", OpenCreator, false);
            journalButton = AddMenuButton("Journal", "Arquivos", OpenJournal, false);
            AddMenuButton("Settings", "Configurações", OpenSettings, false);
            AddMenuButton("Quit", "Sair", Quit, false);
            hostFx = hostButton.GetComponent<MenuButtonFx>();
            joinFx = joinButton.GetComponent<MenuButtonFx>();
            profileLabel = UiCoreStyle.Line(UiCoreStyle.Text(rect, "Profile", string.Empty, UiTheme.bodySize, cream, TextAlignmentOptions.TopLeft));
            UiCoreStyle.TopLeft(profileLabel.rectTransform, columnLeft, 0f, buttonWidth + 60f, 30f);
            menuStatus = UiCoreStyle.Text(rect, "Status", string.Empty, UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.TopLeft);
            UiCoreStyle.TopLeft(menuStatus.rectTransform, columnLeft, 0f, buttonWidth + 40f, 60f);
        }

        void Arrange()
        {
            Rect room = rect.rect;
            if (room.width < 10f || room.height < 10f) return;
            bool hidden = SecretJournal.isEmpty;
            journalButton.gameObject.SetActive(!hidden);
            float top = Mathf.Clamp(room.height * 0.115f, 48f, 132f);
            titleTween.SetHome(new Vector2(columnLeft, -top));
            columnTop = top + titleHeight + titleGap;
            float wanted = mainButton * 2f + sideButton * (hidden ? 3f : 4f) + buttonSpacing * (hidden ? 4f : 5f) + groupSpacing;
            float squeeze = Mathf.Clamp((room.height - columnTop - footerRoom) / wanted, 0.68f, 1f);
            float y = columnTop;
            for (int i = 0; i < buttonTweens.Count; i++)
            {
                GameObject item = buttonTweens[i].gameObject;
                if (hidden && item == journalButton.gameObject) continue;
                float height = (i < 2 ? mainButton : sideButton) * squeeze;
                if (i == 2) y += groupSpacing * squeeze;
                var itemRect = (RectTransform)item.transform;
                itemRect.sizeDelta = new Vector2(buttonWidth, height);
                buttonTweens[i].SetHome(new Vector2(columnLeft - plateEdge, -y));
                y += height + buttonSpacing * squeeze;
            }
            profileLabel.rectTransform.anchoredPosition = new Vector2(columnLeft, -y - 16f * squeeze);
            menuStatus.rectTransform.anchoredPosition = new Vector2(columnLeft, -y - 16f * squeeze - 32f);
            float left = Mathf.Max(columnLeft + buttonWidth, Mathf.Min(panelLeft, room.width - panelWidth - 40f));
            titleCovered = left < columnLeft + titleBlock.sizeDelta.x + 16f;
            float drop = Mathf.Clamp((room.height - hostHeight) * 0.5f - 8f, 0f, 10f);
            hostTween.SetHome(new Vector2(left, -drop));
            joinTween.SetHome(new Vector2(left, -drop));
            quickTween.SetHome(new Vector2(left, -columnTop));
        }

        Button AddMenuButton(string name, string label, UnityAction action, bool main)
        {
            Button button = UiCoreStyle.MenuButton(rect, name, label, action, main ? 38f : 31f);
            ColorBlock colors = button.colors;
            colors.normalColor = plateRest;
            colors.highlightedColor = plateHover;
            colors.selectedColor = plateHover;
            colors.pressedColor = platePressed;
            colors.fadeDuration = 0.18f;
            button.colors = colors;
            TextMeshProUGUI caption = UiCoreStyle.Caption(button);
            if (UiCoreStyle.shadowText != null) caption.fontSharedMaterial = UiCoreStyle.shadowText;
            var fx = button.GetComponent<MenuButtonFx>();
            fx.animationTime = 0.2f;
            fx.SetColor(cream);
            var buttonRect = (RectTransform)button.transform;
            UiCoreStyle.TopLeft(buttonRect, columnLeft - plateEdge, 0f, buttonWidth, main ? mainButton : sideButton);
            buttonTweens.Add(UiCoreTween.Attach(buttonRect, 0.3f));
            return button;
        }

        void BuildFooter()
        {
            TextMeshProUGUI version = UiCoreStyle.Line(UiKit.Label(rect, "Version", "versão alfa " + Application.version, UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.BottomLeft));
            UiKit.Place(version.rectTransform, Vector2.zero, Vector2.zero, new Vector2(columnLeft, 26f), new Vector2(600f, 24f));
            updateNotice = UiCoreStyle.Line(UiKit.Label(rect, "UpdateNotice", string.Empty, UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.BottomLeft));
            UiKit.Place(updateNotice.rectTransform, Vector2.zero, Vector2.zero, new Vector2(columnLeft, 50f), new Vector2(600f, 24f));
            updateButton = UiCoreStyle.AccentButton(rect, "UpdateNow", string.Empty, StartUpdate, UiTheme.smallSize);
            UiKit.Place((RectTransform)updateButton.transform, Vector2.zero, Vector2.zero, new Vector2(columnLeft, 58f), new Vector2(320f, 44f));
            updateButton.gameObject.SetActive(false);
        }

        RectTransform Panel(string name, string title, float height, out RectTransform body)
        {
            RectTransform panel = UiCoreStyle.Window(rect, name, title, new Vector2(panelWidth, height), out body, out TextMeshProUGUI titleLabel);
            UiCoreStyle.CloseButton((RectTransform)titleLabel.transform.parent, Back);
            UiKit.Place(panel, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(panelLeft, -20f), new Vector2(panelWidth, height));
            return panel;
        }

        void BuildHostPanel()
        {
            hostPanel = Panel("HostPanel", "Hospedar", hostHeight, out RectTransform body);
            float width = panelWidth - 36f;
            UiCoreStyle.Section(body, "SavedSection", "Mundos salvos", 0f, width);
            worldList = UiKit.ScrollList(body, "Worlds", out ScrollRect scroll, 6f);
            scroll.scrollSensitivity = 40f;
            var frame = (RectTransform)scroll.transform;
            UiCoreStyle.TopLeft(frame, 0f, 32f, width, 220f);
            emptyLabel = UiKit.Label(frame, "Empty", "Nenhum mundo salvo ainda.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Stretch(emptyLabel.rectTransform, 20f, 20f, 20f, 20f);
            UiCoreStyle.Section(body, "NewSection", "Novo mundo", 270f, width);
            worldNameField = MenuWidgets.Field(body, "Nome do mundo", "Meu Mundo", new Vector2(0f, 304f), width);
            worldNameField.characterLimit = maxWorldNameLength;
            mapSelector = MenuWidgets.Selector(body, "Mapa", new Vector2(0f, 356f), width, OnMapStep);
            mapDescription = UiKit.Label(body, "MapDescription", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            UiCoreStyle.TopLeft(mapDescription.rectTransform, MenuWidgets.labelWidth, 404f, width - MenuWidgets.labelWidth, 64f);
            seedField = MenuWidgets.Field(body, "Semente", "aleatória", new Vector2(0f, 474f), width);
            seedField.characterLimit = 24;
            var seedRect = (RectTransform)seedField.transform;
            seedRect.anchorMin = new Vector2(0f, 0.5f);
            seedRect.anchorMax = new Vector2(1f, 0.5f);
            seedRect.pivot = new Vector2(0f, 0.5f);
            seedRect.offsetMin = new Vector2(0f, -MenuWidgets.controlHeight * 0.5f);
            seedRect.offsetMax = new Vector2(-142f, MenuWidgets.controlHeight * 0.5f);
            Button randomSeed = UiCoreStyle.Button(seedRect.parent, "RandomSeed", "Sortear", RandomizeSeed, UiTheme.smallSize);
            UiKit.Place((RectTransform)randomSeed.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(134f, MenuWidgets.controlHeight));
            float half = (width - 24f) * 0.5f;
            pvpToggle = MenuWidgets.Toggle(body, "PvP", new Vector2(0f, 526f), half, ShowRules);
            pvpToggle.Set(true);
            coopToggle = MenuWidgets.Toggle(body, "Co-op", new Vector2(half + 24f, 526f), half, ShowRules);
            rulesHint = UiCoreStyle.Line(UiKit.Label(body, "RulesHint", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft));
            UiCoreStyle.TopLeft(rulesHint.rectTransform, 0f, 578f, width, 26f);
            ShowRules(false);
            createButton = UiCoreStyle.AccentButton(body, "Create", "Criar e hospedar", Create);
            UiKit.Place((RectTransform)createButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(280f, UiTheme.buttonLarge));
            hostStatus = UiKit.Label(body, "Status", string.Empty, UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Left);
            UiKit.Place(hostStatus.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(width - 300f, UiTheme.buttonLarge));
            hostTween = UiCoreTween.Attach(hostPanel, 0.16f);
            hostTween.Hide();
        }

        void BuildJoinPanel()
        {
            joinPanel = Panel("JoinPanel", "Entrar", joinHeight, out RectTransform body);
            float width = panelWidth - 36f;
            UiCoreStyle.Section(body, "ServersSection", "Na sua rede", 0f, width - 48f);
            Button refresh = UiCoreStyle.IconButton(body, "Refresh", UiIcon.Reset, RefreshServers, 20f);
            UiCoreStyle.Paint(refresh, Color.clear, UiTheme.rowHover);
            UiCoreStyle.TopLeft((RectTransform)refresh.transform, width - UiTheme.buttonSmall, -6f, UiTheme.buttonSmall, UiTheme.buttonSmall);
            joinList = ServerListView.Create(body, "Servers", true);
            UiCoreStyle.TopLeft(joinList.rectTransform, 0f, 36f, width, 356f);
            UiCoreStyle.Section(body, "ManualSection", "Pelo IP", 410f, width);
            addressField = MenuWidgets.Field(body, "Endereço", "IP de quem está hospedando", new Vector2(0f, 446f), width);
            addressField.characterLimit = 64;
            addressField.onSubmit.AddListener(SubmitJoin);
            portField = MenuWidgets.Field(body, "Porta", GameSettings.defaultPort.ToString(), new Vector2(0f, 498f), width);
            portField.characterLimit = 5;
            portField.contentType = TMP_InputField.ContentType.IntegerNumber;
            portField.onSubmit.AddListener(SubmitJoin);
            connectButton = UiCoreStyle.AccentButton(body, "Connect", "Conectar", Connect);
            UiKit.Place((RectTransform)connectButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(240f, UiTheme.buttonLarge));
            joinStatus = UiKit.Label(body, "Status", string.Empty, UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Left);
            UiKit.Place(joinStatus.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(width - 260f, 72f));
            joinTween = UiCoreTween.Attach(joinPanel, 0.16f);
            joinTween.Hide();
        }

        void BuildQuickPanel()
        {
            quickPanel = UiKit.CreateRect("QuickServers", rect);
            UiCoreStyle.TopLeft(quickPanel, panelLeft, 0f, 760f, 300f);
            quickTitle = UiCoreStyle.Line(UiCoreStyle.Text(quickPanel, "Title", string.Empty, UiTheme.bodySize, UiTheme.accent, TextAlignmentOptions.TopLeft));
            quickTitle.fontStyle = FontStyles.Bold;
            UiCoreStyle.TopLeft(quickTitle.rectTransform, 2f, 0f, 740f, 32f);
            quickList = ServerListView.Create(quickPanel, "Servers", false);
            UiCoreStyle.TopLeft(quickList.rectTransform, 0f, 36f, 760f, 0f);
            quickTween = UiCoreTween.Attach(quickPanel, 0.2f);
            quickTween.Hide();
        }

        void Update()
        {
            if (GameInput.TakeRepairNotice()) GameEvents.Notify("Algumas teclas suas entravam em conflito e voltaram ao padrão. Confira em Configurações.", UiTheme.accent);
            if (shownBindings != GameInput.bindingsVersion) ShowRules(false);
            ShowUpdate();
            LanDiscovery discovery = ServerListView.discovery;
            int found = discovery != null ? discovery.servers.Count : 0;
            bool show = section == Section.None && found > 0;
            if (show) LayoutQuickPanel(found);
            if (show == quickShown) return;
            quickShown = show;
            if (show) quickTween.In(new Vector2(50f, 0f));
            else quickTween.Out(new Vector2(30f, 0f), true);
        }

        void ShowUpdate()
        {
            UpdateManager updates = UpdateManager.instance;
            if (updates == null || shownUpdate == updates.changes) return;
            shownUpdate = updates.changes;
            updateButton.gameObject.SetActive(updates.state == UpdateState.Postponed && updates.hasUpdate);
            if (updates.hasUpdate) UiCoreStyle.SetCaption(updateButton, "Atualizar para a " + updates.info.version);
            updateNotice.text = updates.state == UpdateState.Checking ? "Procurando atualizações..." : updates.state == UpdateState.Current ? "Você está na versão mais recente" : updates.state == UpdateState.Offline ? "Sem conexão para procurar atualizações: dá para jogar normalmente" : string.Empty;
        }

        void StartUpdate()
        {
            if (UpdateManager.instance != null) UpdateManager.instance.Begin();
        }

        void LayoutQuickPanel(int found)
        {
            float height = Mathf.Min(found, 4) * (ServerListView.rowHeight + ServerListView.rowSpacing) + 6f;
            RectTransform list = quickList.rectTransform;
            if (Mathf.Approximately(list.sizeDelta.y, height)) return;
            list.sizeDelta = new Vector2(list.sizeDelta.x, height);
            quickTitle.text = found == 1 ? "Tem um jogo aberto na sua rede" : found + " jogos abertos na sua rede";
        }

        void RefreshServers()
        {
            LanDiscovery discovery = ServerListView.discovery;
            if (discovery != null) discovery.Refresh();
        }

        void ShowRules(bool changed)
        {
            string text;
            if (coopToggle != null && coopToggle.value) text = "Todo mundo no mesmo grupo: sem dano entre vocês, dividindo base, portas e caixas.";
            else if (pvpToggle.value) text = "Jogadores podem se atacar e invadir bases. Quem é do mesmo grupo não se fere.";
            else text = "Jogadores não se ferem. Portas e caixas só abrem para o dono e o grupo dele.";
            rulesHint.text = text;
            shownBindings = GameInput.bindingsVersion;
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            RefreshProfile();
            Arrange();
            Section current = section;
            section = Section.None;
            hostTween.Hide();
            joinTween.Hide();
            quickTween.Hide();
            quickShown = false;
            titleTween.duration = greeted ? 0.4f : 1.3f;
            if (current == Section.None || !titleCovered) titleTween.In(new Vector2(0f, greeted ? 0f : -14f));
            else titleTween.Hide();
            for (int i = 0; i < buttonTweens.Count; i++)
            {
                if (buttonTweens[i].gameObject == journalButton.gameObject && SecretJournal.isEmpty) continue;
                buttonTweens[i].duration = greeted ? 0.24f : 0.7f;
                buttonTweens[i].In(new Vector2(-14f, 0f), greeted ? i * 0.02f : 0.35f + i * 0.09f);
            }
            greeted = true;
            if (current != Section.None) ShowSection(current);
            else FocusDefault();
            RefreshPins();
            if (root != null) root.Named(RefreshProfile);
        }

        public void FocusDefault()
        {
            if (section == Section.Host) UiCoreStyle.Select(createButton);
            else if (section == Section.Join) UiCoreStyle.Select(connectButton);
            else UiCoreStyle.Select(hostButton);
        }

        protected override void OnClosed()
        {
            UiCoreStyle.ClearSelection();
        }

        public void Back()
        {
            if (section == Section.None) return;
            Section previous = section;
            ShowSection(Section.None);
            UiCoreStyle.Select(previous == Section.Host ? hostButton : joinButton);
            Sfx.Play(SfxId.UiClose, 0.4f);
        }

        void ToggleSection(Section target)
        {
            ShowSection(section == target ? Section.None : target);
        }

        void ShowSection(Section target)
        {
            Section previous = section;
            section = target;
            if (titleCovered && previous == Section.None && target != Section.None) titleTween.Out(new Vector2(-20f, 0f), false);
            else if (previous != Section.None && target == Section.None && !titleTween.isShown) titleTween.In(new Vector2(-20f, 0f));
            if (previous == Section.Host && target != Section.Host) hostTween.Out(new Vector2(40f, 0f), true);
            if (previous == Section.Join && target != Section.Join) joinTween.Out(new Vector2(40f, 0f), true);
            if (target == Section.Host && previous != Section.Host)
            {
                RefreshHost();
                hostTween.In(new Vector2(70f, 0f));
                UiCoreStyle.Select(createButton);
                Sfx.Play(SfxId.UiOpen, 0.4f);
            }
            if (target == Section.Join && previous != Section.Join)
            {
                RefreshJoin();
                RefreshServers();
                joinTween.In(new Vector2(70f, 0f));
                UiCoreStyle.Select(connectButton);
                Sfx.Play(SfxId.UiOpen, 0.4f);
            }
            RefreshPins();
        }

        void RefreshPins()
        {
            if (hostFx != null) hostFx.pinned = section == Section.Host;
            if (joinFx != null) joinFx.pinned = section == Section.Join;
            SetStatus(menuStatus, section == Section.None ? lastStatus : string.Empty);
        }

        public void RefreshProfile()
        {
            profileLabel.text = "Jogando como " + UiKit.Colored("<b>" + UiCoreStyle.Escape(GameSettings.playerName) + "</b>", UiTheme.text);
        }

        void RefreshHost()
        {
            RefreshWorlds();
            if (string.IsNullOrWhiteSpace(worldNameField.text)) worldNameField.text = SuggestWorldName();
            if (string.IsNullOrWhiteSpace(seedField.text)) seedField.text = Random.Range(1, 1000000).ToString();
            int count = MapCount();
            mapIndex = count > 0 ? Mathf.Clamp(mapIndex, 0, count - 1) : 0;
            ShowMap();
            SetStatus(hostStatus, string.Empty);
            createButton.interactable = Game.session != null;
        }

        void RefreshWorlds()
        {
            for (int i = 0; i < worldRows.Count; i++)
            {
                if (worldRows[i] != null) Destroy(worldRows[i]);
            }
            worldRows.Clear();
            SaveSystem save = Game.save;
            WorldSummary[] worlds = save != null ? save.ListWorlds() : null;
            int count = worlds != null ? worlds.Length : 0;
            for (int i = 0; i < count; i++) worldRows.Add(CreateWorldRow(worlds[i]));
            emptyLabel.gameObject.SetActive(count == 0);
            emptyLabel.text = save != null ? "Nenhum mundo salvo ainda." : "Sistema de salvamento indisponível.";
        }

        GameObject CreateWorldRow(WorldSummary summary)
        {
            Image row = UiKit.Panel(worldList, "World", UiTheme.row, false);
            RectTransform rowRect = row.rectTransform;
            rowRect.sizeDelta = new Vector2(0f, 60f);
            TextMeshProUGUI nameLabel = UiCoreStyle.Line(UiKit.Label(rowRect, "Name", UiCoreStyle.Escape(summary.name), UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.TopLeft));
            nameLabel.fontStyle = FontStyles.Bold;
            UiKit.Stretch(nameLabel.rectTransform, 14f, 290f, 6f, 28f);
            builder.Clear();
            builder.Append(string.IsNullOrEmpty(summary.mapName) ? "Mapa ?" : summary.mapName).Append("  ·  Dia ").Append(summary.day);
            if (!string.IsNullOrEmpty(summary.lastPlayedText)) builder.Append("  ·  ").Append(summary.lastPlayedText);
            if (summary.playerCount > 0) builder.Append("  ·  ").Append(summary.playerCount).Append(summary.playerCount == 1 ? " jogador" : " jogadores");
            if (!string.IsNullOrEmpty(summary.gameVersion)) builder.Append("  ·  ").Append(summary.isNewer ? UiKit.Colored("v" + summary.gameVersion, UiTheme.bad) : "v" + summary.gameVersion);
            if (!string.IsNullOrEmpty(summary.importedFrom)) builder.Append("  ·  ").Append(UiKit.Colored("importado", UiTheme.info));
            if (summary.fromBackup) builder.Append("  ·  ").Append(UiKit.Colored("backup", UiTheme.accent));
            TextMeshProUGUI infoLabel = UiCoreStyle.Line(UiKit.Label(rowRect, "Info", builder.ToString(), UiTheme.tinySize, UiTheme.textDim, TextAlignmentOptions.BottomLeft));
            UiKit.Stretch(infoLabel.rectTransform, 14f, 290f, 30f, 7f);
            string worldName = summary.name;
            Button play = UiCoreStyle.AccentButton(rowRect, "Continue", "Continuar", () => Continue(worldName, summary.gameVersion), UiTheme.smallSize);
            UiKit.Place((RectTransform)play.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-126f, 0f), new Vector2(150f, 42f));
            Button remove = UiCoreStyle.Button(rowRect, "Delete", "Apagar", () => Delete(worldName), UiTheme.smallSize);
            UiKit.Place((RectTransform)remove.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-8f, 0f), new Vector2(110f, 42f));
            return row.gameObject;
        }

        void RefreshJoin()
        {
            string address = GameSettings.lastAddress;
            bool known = address.Length > 0 && !address.StartsWith("127.", System.StringComparison.Ordinal);
            addressField.text = known ? address : string.Empty;
            portField.text = (known ? GameSettings.lastPort : GameSettings.defaultPort).ToString();
            SetStatus(joinStatus, string.Empty);
            connectButton.interactable = Game.session != null;
        }

        static int MapCount() => Game.data != null && Game.data.maps != null ? Game.data.maps.Length : 0;

        void OnMapStep(int step)
        {
            int count = MapCount();
            if (count == 0) return;
            mapIndex = ((mapIndex + step) % count + count) % count;
            ShowMap();
        }

        void ShowMap()
        {
            MapDefinition map = Game.data != null ? Game.data.Map(mapIndex) : null;
            if (map == null)
            {
                mapSelector.SetValue("Nenhum mapa");
                mapDescription.text = string.Empty;
                return;
            }
            mapSelector.SetValue(map.displayName, BiomeColor(map.biome));
            mapDescription.text = map.description;
        }

        static Color BiomeColor(Biome biome)
        {
            switch (biome)
            {
                case Biome.Tundra: return new Color(0.82f, 0.9f, 1f, 1f);
                case Biome.Desert: return new Color(0.93f, 0.74f, 0.42f, 1f);
                case Biome.Cavern: return new Color(0.42f, 0.86f, 0.95f, 1f);
                default: return new Color(0.38f, 0.78f, 0.36f, 1f);
            }
        }

        static string SuggestWorldName()
        {
            string owner = GameSettings.playerName;
            string name = string.IsNullOrWhiteSpace(owner) ? "Meu Mundo" : "Mundo de " + owner;
            return name.Length > 28 ? name.Substring(0, 28) : name;
        }

        void RandomizeSeed()
        {
            seedField.text = Random.Range(1, 1000000).ToString();
        }

        static int ParseSeed(string text)
        {
            string value = text != null ? text.Trim() : string.Empty;
            if (value.Length == 0) return Random.Range(1, 1000000);
            if (int.TryParse(value, out int seed)) return seed;
            int hash = 17;
            for (int i = 0; i < value.Length; i++) hash = hash * 31 + char.ToLowerInvariant(value[i]);
            return hash & int.MaxValue;
        }

        void Create()
        {
            SessionManager session = Game.session;
            if (session == null)
            {
                SetStatus(hostStatus, "Rede indisponível: não dá para hospedar agora.");
                return;
            }
            WorldConfig config = WorldConfig.Default();
            string name = worldNameField.text != null ? worldNameField.text.Trim() : string.Empty;
            config.worldName = name.Length > 0 ? name : SuggestWorldName();
            config.mapIndex = mapIndex;
            config.seed = ParseSeed(seedField.text);
            config.pvp = pvpToggle.value;
            config.coop = coopToggle.value;
            GameSettings.Save();
            root.Named(() =>
            {
                if (!session.HostNew(config) && string.IsNullOrEmpty(hostStatus.text)) SetStatus(hostStatus, "Não foi possível hospedar o mundo.");
            });
        }

        void Continue(string worldName, string version)
        {
            if (!GameVersion.IsNewer(remadeVersion, string.IsNullOrEmpty(version) ? "0.1.0" : version)) Load(worldName);
            else root.Confirm("O mapa mudou", "Este mundo é de uma versão anterior. A Zona Morta foi refeita e outros lugares do mapa podem ter mudado de posição. Bases e itens continuam salvos, mas uma base pode ficar fora do lugar.", "Abrir assim mesmo", () => Load(worldName));
        }

        void Load(string worldName)
        {
            SessionManager session = Game.session;
            if (session == null)
            {
                SetStatus(hostStatus, "Rede indisponível: não dá para hospedar agora.");
                return;
            }
            GameSettings.Save();
            root.Named(() => session.HostLoad(worldName));
        }

        void Delete(string worldName)
        {
            if (root == null) return;
            root.Confirm("Apagar mundo?", "\"" + worldName + "\" será apagado para sempre, com todas as bases e inventários.", "Apagar", () => ConfirmDelete(worldName));
        }

        void ConfirmDelete(string worldName)
        {
            SaveSystem save = Game.save;
            if (save == null) return;
            save.Delete(worldName);
            GameEvents.Notify("Mundo \"" + worldName + "\" apagado.", UiTheme.textDim);
            RefreshWorlds();
        }

        void SubmitJoin(string value)
        {
            if (section == Section.Join && isOpen) Connect();
        }

        void Connect()
        {
            SessionManager session = Game.session;
            if (session == null)
            {
                SetStatus(joinStatus, "Rede indisponível: não dá para conectar agora.");
                return;
            }
            string address = addressField.text != null ? addressField.text.Trim() : string.Empty;
            if (address.Length == 0)
            {
                SetStatus(joinStatus, "Digite o IP de quem está hospedando.");
                return;
            }
            ushort port = ushort.TryParse(portField.text, out ushort parsed) && parsed > 0 ? parsed : GameSettings.defaultPort;
            GameSettings.lastAddress = address;
            GameSettings.lastPort = port;
            GameSettings.Save();
            root.Named(() => session.Join(address, port));
        }

        void OpenCreator()
        {
            if (root != null) root.OpenCreator();
        }

        void OpenJournal()
        {
            if (root != null) root.OpenJournal();
        }

        void OpenSettings()
        {
            if (root != null) root.OpenSettings();
        }

        void Quit()
        {
            if (root == null)
            {
                Application.Quit();
                return;
            }
            root.Confirm("Sair do jogo?", "Seus mundos já estão salvos.", "Sair", Application.Quit);
        }

        void OnConnectionStatus(string status)
        {
            lastStatus = status ?? string.Empty;
            SetStatus(menuStatus, section == Section.None ? lastStatus : string.Empty);
            if (section == Section.Host) SetStatus(hostStatus, lastStatus);
            else if (section == Section.Join) SetStatus(joinStatus, lastStatus);
        }

        static void SetStatus(TextMeshProUGUI label, string text)
        {
            if (label == null) return;
            label.color = IsFailure(text) ? UiTheme.bad : UiTheme.accent;
            label.text = text ?? string.Empty;
        }

        static bool IsFailure(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            for (int i = 0; i < failureWords.Length; i++)
            {
                if (text.IndexOf(failureWords[i], System.StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }

        public static bool CopyAddress(string[] addresses, ushort port)
        {
            string best = null;
            if (addresses != null)
            {
                for (int i = 0; i < addresses.Length; i++)
                {
                    string address = addresses[i];
                    if (string.IsNullOrEmpty(address)) continue;
                    if (address.StartsWith("26.", System.StringComparison.Ordinal))
                    {
                        best = address;
                        break;
                    }
                    if (best == null) best = address;
                }
            }
            if (best == null)
            {
                GameEvents.Notify("Nenhum IP encontrado para copiar.", UiTheme.bad);
                return false;
            }
            GUIUtility.systemCopyBuffer = best;
            GameEvents.Notify(port == GameSettings.defaultPort ? "IP copiado: " + best : "IP copiado: " + best + " (porta " + port + ")", UiTheme.good);
            return true;
        }
    }
}
