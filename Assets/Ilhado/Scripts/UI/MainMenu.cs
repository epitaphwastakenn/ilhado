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
        public float columnTop = 410f;
        public float buttonWidth = 420f;
        public float buttonHeight = 60f;
        public float buttonSpacing = 10f;
        public float panelLeft = 620f;
        public float panelWidth = 880f;
        public float hostHeight = 820f;
        public float joinHeight = 780f;
        public int maxWorldNameLength = 28;

        enum Section
        {
            None,
            Host,
            Join
        }

        static readonly string[] failureWords = { "falha", "perdida", "recus", "indisponível", "digite", "não foi possível", "desconectado pelo" };
        static readonly Color buttonNormal = new Color(0.08f, 0.09f, 0.11f, 0.72f);
        static readonly Color buttonHover = new Color(0.2f, 0.22f, 0.26f, 0.92f);

        readonly List<UiCoreTween> buttonTweens = new List<UiCoreTween>();
        readonly List<GameObject> worldRows = new List<GameObject>();
        readonly StringBuilder builder = new StringBuilder(256);

        UiCoreTween titleTween;
        TextMeshProUGUI profileLabel;
        TextMeshProUGUI menuStatus;
        Button hostButton;
        Button joinButton;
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
        TextMeshProUGUI addressLabel;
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
            Image shade = UiKit.Panel(rect, "Shade", new Color(0f, 0f, 0f, 0.85f), false);
            shade.sprite = UiCoreStyle.horizontalFadeSprite;
            RectTransform shadeRect = shade.rectTransform;
            shadeRect.anchorMin = new Vector2(0f, 0f);
            shadeRect.anchorMax = new Vector2(0f, 1f);
            shadeRect.pivot = new Vector2(0f, 0.5f);
            shadeRect.anchoredPosition = Vector2.zero;
            shadeRect.sizeDelta = new Vector2(1300f, 0f);
            Image bottomShade = UiKit.Panel(rect, "BottomShade", new Color(0f, 0f, 0f, 0.6f), false);
            bottomShade.sprite = UiCoreStyle.verticalFadeSprite;
            RectTransform bottomRect = bottomShade.rectTransform;
            bottomRect.anchorMin = new Vector2(0f, 0f);
            bottomRect.anchorMax = new Vector2(1f, 0f);
            bottomRect.pivot = new Vector2(0.5f, 0f);
            bottomRect.anchoredPosition = Vector2.zero;
            bottomRect.sizeDelta = new Vector2(0f, 260f);
            BuildTitle();
            BuildColumn();
            BuildFooter();
            BuildHostPanel();
            BuildJoinPanel();
            BuildQuickPanel();
            GameEvents.connectionStatus += OnConnectionStatus;
        }

        protected override void OnDestroy()
        {
            GameEvents.connectionStatus -= OnConnectionStatus;
            base.OnDestroy();
        }

        void BuildTitle()
        {
            RectTransform block = UiKit.CreateRect("TitleBlock", rect);
            UiCoreStyle.TopLeft(block, columnLeft, 100f, 1100f, 250f);
            if (UiCoreStyle.shadowText == null)
            {
                TextMeshProUGUI shadow = UiCoreStyle.Line(UiKit.Label(block, "TitleShadow", "ILHADO", 160f, new Color(0f, 0f, 0f, 0.45f), TextAlignmentOptions.TopLeft));
                shadow.fontStyle = FontStyles.Bold;
                shadow.characterSpacing = 6f;
                UiCoreStyle.TopLeft(shadow.rectTransform, 6f, 7f, 1100f, 180f);
            }
            TextMeshProUGUI title = UiCoreStyle.Line(UiCoreStyle.Text(block, "Title", "ILHADO", 160f, Color.white, TextAlignmentOptions.TopLeft));
            title.fontStyle = FontStyles.Bold;
            title.characterSpacing = 6f;
            UiCoreStyle.TopLeft(title.rectTransform, 0f, 0f, 1100f, 180f);
            Image accent = UiKit.Panel(block, "Accent", UiTheme.accent, false);
            UiCoreStyle.TopLeft(accent.rectTransform, 10f, 184f, 150f, 6f);
            TextMeshProUGUI tagline = UiCoreStyle.Line(UiCoreStyle.Text(block, "Tagline", "sobreviva, construa, saqueie", 34f, new Color(0.88f, 0.9f, 0.94f, 1f), TextAlignmentOptions.TopLeft));
            UiCoreStyle.TopLeft(tagline.rectTransform, 8f, 198f, 1000f, 48f);
            titleTween = UiCoreTween.Attach(block, 0.45f);
        }

        void BuildColumn()
        {
            float y = columnTop;
            hostButton = AddMenuButton("Host", "Hospedar", () => ToggleSection(Section.Host), ref y);
            joinButton = AddMenuButton("Join", "Entrar", () => ToggleSection(Section.Join), ref y);
            AddMenuButton("Character", "Personagem", OpenCreator, ref y);
            AddMenuButton("Settings", "Configurações", OpenSettings, ref y);
            AddMenuButton("Quit", "Sair", Quit, ref y);
            hostFx = hostButton.GetComponent<MenuButtonFx>();
            joinFx = joinButton.GetComponent<MenuButtonFx>();
            profileLabel = UiCoreStyle.Line(UiCoreStyle.Text(rect, "Profile", string.Empty, UiTheme.bodySize - 1f, UiTheme.textDim, TextAlignmentOptions.TopLeft));
            UiCoreStyle.TopLeft(profileLabel.rectTransform, columnLeft + 4f, y + 10f, buttonWidth + 60f, 30f);
            menuStatus = UiCoreStyle.Text(rect, "Status", string.Empty, UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.TopLeft);
            UiCoreStyle.TopLeft(menuStatus.rectTransform, columnLeft + 4f, y + 44f, buttonWidth + 40f, 60f);
        }

        Button AddMenuButton(string name, string label, UnityAction action, ref float y)
        {
            Button button = UiCoreStyle.MenuButton(rect, name, label, action, 30f);
            ColorBlock colors = button.colors;
            colors.normalColor = buttonNormal;
            colors.highlightedColor = buttonHover;
            colors.selectedColor = buttonHover;
            button.colors = colors;
            var buttonRect = (RectTransform)button.transform;
            UiCoreStyle.TopLeft(buttonRect, columnLeft, y, buttonWidth, buttonHeight);
            buttonTweens.Add(UiCoreTween.Attach(buttonRect, 0.24f));
            y += buttonHeight + buttonSpacing;
            return button;
        }

        void BuildFooter()
        {
            TextMeshProUGUI version = UiCoreStyle.Line(UiKit.Label(rect, "Version", "Ilhado · versão alfa " + Application.version, UiTheme.tinySize + 1f, UiTheme.textDim, TextAlignmentOptions.BottomLeft));
            UiKit.Place(version.rectTransform, Vector2.zero, Vector2.zero, new Vector2(columnLeft, 26f), new Vector2(600f, 24f));
            updateNotice = UiCoreStyle.Line(UiKit.Label(rect, "UpdateNotice", string.Empty, UiTheme.tinySize + 1f, UiTheme.textDim, TextAlignmentOptions.BottomLeft));
            UiKit.Place(updateNotice.rectTransform, Vector2.zero, Vector2.zero, new Vector2(columnLeft, 50f), new Vector2(600f, 24f));
            updateButton = UiCoreStyle.AccentButton(rect, "UpdateNow", string.Empty, StartUpdate, UiTheme.smallSize + 1f);
            UiKit.Place((RectTransform)updateButton.transform, Vector2.zero, Vector2.zero, new Vector2(columnLeft, 58f), new Vector2(320f, 44f));
            updateButton.gameObject.SetActive(false);
            TextMeshProUGUI hint = UiCoreStyle.Line(UiKit.Label(rect, "Hint", "Jogue com os amigos pelo Radmin VPN ou na mesma rede · porta " + GameSettings.defaultPort, UiTheme.tinySize + 1f, UiTheme.textDim, TextAlignmentOptions.BottomRight));
            UiKit.Place(hint.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 26f), new Vector2(800f, 24f));
        }

        RectTransform Panel(string name, string title, float height, out RectTransform body)
        {
            RectTransform panel = UiCoreStyle.Window(rect, name, title, new Vector2(panelWidth, height), out body, out TextMeshProUGUI titleLabel);
            titleLabel.characterSpacing = 4f;
            UiKit.Place(panel, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(panelLeft, -20f), new Vector2(panelWidth, height));
            return panel;
        }

        void BuildHostPanel()
        {
            hostPanel = Panel("HostPanel", "HOSPEDAR", hostHeight, out RectTransform body);
            float width = panelWidth - 36f;
            UiCoreStyle.Section(body, "SavedSection", "Mundos salvos", 0f, width);
            worldList = UiKit.ScrollList(body, "Worlds", out ScrollRect scroll, 6f);
            scroll.scrollSensitivity = 40f;
            var frame = (RectTransform)scroll.transform;
            UiCoreStyle.TopLeft(frame, 0f, 32f, width, 220f);
            emptyLabel = UiKit.Label(frame, "Empty", "Nenhum mundo salvo ainda. Crie um novo logo abaixo!", UiTheme.bodySize - 1f, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Stretch(emptyLabel.rectTransform, 20f, 20f, 20f, 20f);
            UiCoreStyle.Section(body, "NewSection", "Novo mundo", 270f, width);
            worldNameField = MenuWidgets.Field(body, "Nome do mundo", "Meu Mundo", new Vector2(0f, 304f), width);
            worldNameField.characterLimit = maxWorldNameLength;
            mapSelector = MenuWidgets.Selector(body, "Mapa", new Vector2(0f, 356f), width, OnMapStep);
            mapDescription = UiKit.Label(body, "MapDescription", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            UiCoreStyle.TopLeft(mapDescription.rectTransform, MenuWidgets.labelWidth, 404f, width - MenuWidgets.labelWidth, 52f);
            seedField = MenuWidgets.Field(body, "Semente", "aleatória", new Vector2(0f, 460f), width);
            seedField.characterLimit = 24;
            var seedRect = (RectTransform)seedField.transform;
            seedRect.anchorMin = new Vector2(0f, 0.5f);
            seedRect.anchorMax = new Vector2(1f, 0.5f);
            seedRect.pivot = new Vector2(0f, 0.5f);
            seedRect.offsetMin = new Vector2(0f, -20f);
            seedRect.offsetMax = new Vector2(-170f, 20f);
            Button randomSeed = UiCoreStyle.Button(seedRect.parent, "RandomSeed", "Aleatória", RandomizeSeed, UiTheme.smallSize + 1f);
            UiKit.Place((RectTransform)randomSeed.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(160f, 40f));
            float half = (width - 24f) * 0.5f;
            pvpToggle = MenuWidgets.Toggle(body, "PvP", new Vector2(0f, 512f), half, ShowRules);
            pvpToggle.Set(true);
            coopToggle = MenuWidgets.Toggle(body, "Co-op (grupo único)", new Vector2(half + 24f, 512f), half, ShowRules);
            rulesHint = UiCoreStyle.Line(UiKit.Label(body, "RulesHint", string.Empty, UiTheme.smallSize - 1f, UiTheme.textDim, TextAlignmentOptions.TopLeft));
            UiCoreStyle.TopLeft(rulesHint.rectTransform, 0f, 562f, width, 24f);
            ShowRules(false);
            addressLabel = UiKit.Label(body, "Addresses", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            UiCoreStyle.TopLeft(addressLabel.rectTransform, 0f, 596f, width - 190f, 64f);
            Button copyButton = UiCoreStyle.Button(body, "CopyAddress", "Copiar IP", CopyHostAddress, UiTheme.smallSize + 1f);
            UiCoreStyle.TopLeft((RectTransform)copyButton.transform, width - 176f, 598f, 176f, 42f);
            createButton = UiCoreStyle.AccentButton(body, "Create", "Criar e hospedar", Create, UiTheme.bodySize + 2f);
            UiKit.Place((RectTransform)createButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(300f, 56f));
            hostStatus = UiKit.Label(body, "Status", string.Empty, UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Left);
            UiKit.Place(hostStatus.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(width - 320f, 56f));
            hostTween = UiCoreTween.Attach(hostPanel, 0.16f);
            hostTween.Hide();
        }

        void BuildJoinPanel()
        {
            joinPanel = Panel("JoinPanel", "ENTRAR", joinHeight, out RectTransform body);
            float width = panelWidth - 36f;
            UiCoreStyle.Section(body, "ServersSection", "Servidores na rede", 0f, width - 150f);
            Button refresh = UiCoreStyle.Button(body, "Refresh", "Atualizar", RefreshServers, UiTheme.smallSize);
            UiCoreStyle.TopLeft((RectTransform)refresh.transform, width - 130f, -6f, 130f, 34f);
            joinList = ServerListView.Create(body, "Servers", true);
            UiCoreStyle.TopLeft(joinList.rectTransform, 0f, 36f, width, 356f);
            UiCoreStyle.Section(body, "ManualSection", "Entrar pelo IP", 410f, width);
            TextMeshProUGUI help = UiKit.Label(body, "Help", "Não apareceu na lista? Peça o IP do Radmin VPN (começa com 26.) para quem está hospedando.", UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            UiCoreStyle.TopLeft(help.rectTransform, 0f, 444f, width, 28f);
            addressField = MenuWidgets.Field(body, "Endereço IP", "26.x.x.x", new Vector2(0f, 478f), width);
            addressField.characterLimit = 64;
            addressField.onSubmit.AddListener(SubmitJoin);
            portField = MenuWidgets.Field(body, "Porta", GameSettings.defaultPort.ToString(), new Vector2(0f, 530f), width);
            portField.characterLimit = 5;
            portField.contentType = TMP_InputField.ContentType.IntegerNumber;
            portField.onSubmit.AddListener(SubmitJoin);
            connectButton = UiCoreStyle.AccentButton(body, "Connect", "Conectar", Connect, UiTheme.bodySize + 2f);
            UiKit.Place((RectTransform)connectButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(260f, 56f));
            joinStatus = UiKit.Label(body, "Status", string.Empty, UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Left);
            UiKit.Place(joinStatus.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(width - 280f, 72f));
            joinTween = UiCoreTween.Attach(joinPanel, 0.16f);
            joinTween.Hide();
        }

        void BuildQuickPanel()
        {
            quickPanel = UiKit.CreateRect("QuickServers", rect);
            UiCoreStyle.TopLeft(quickPanel, panelLeft, columnTop, 760f, 300f);
            quickTitle = UiCoreStyle.Line(UiCoreStyle.Text(quickPanel, "Title", string.Empty, UiTheme.bodySize + 1f, UiTheme.accent, TextAlignmentOptions.TopLeft));
            quickTitle.fontStyle = FontStyles.Bold;
            UiCoreStyle.TopLeft(quickTitle.rectTransform, 2f, 0f, 740f, 32f);
            quickList = ServerListView.Create(quickPanel, "Servers", false);
            UiCoreStyle.TopLeft(quickList.rectTransform, 0f, 36f, 760f, 0f);
            quickTween = UiCoreTween.Attach(quickPanel, 0.2f);
            quickTween.Hide();
        }

        void Update()
        {
            if (GameInput.TakeRepairNotice()) GameEvents.Notify("Os controles padrão mudaram e algumas teclas suas entravam em conflito. Elas voltaram ao padrão: confira em Configurações.", UiTheme.accent);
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
            if (coopToggle != null && coopToggle.value) text = "Co-op: todo mundo que entrar já cai no mesmo grupo, sem dano entre vocês, dividindo base, portas e caixas.";
            else if (pvpToggle.value) text = "Com PvP, jogadores podem se atacar e raidar bases. Grupos podem ser criados dentro do jogo (tecla {Group}).";
            else text = "Sem PvP, jogadores não se ferem, mas portas e caixas só abrem para o dono e o grupo dele (tecla {Group}).";
            rulesHint.text = GameInput.FillKeys(text);
            shownBindings = GameInput.bindingsVersion;
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            RefreshProfile();
            Section current = section;
            section = Section.None;
            hostTween.Hide();
            joinTween.Hide();
            quickTween.Hide();
            quickShown = false;
            if (current == Section.None) titleTween.In(new Vector2(-40f, 0f));
            else titleTween.Hide();
            for (int i = 0; i < buttonTweens.Count; i++) buttonTweens[i].In(new Vector2(-60f, 0f), 0.08f + i * 0.045f);
            if (current != Section.None) ShowSection(current);
            else FocusDefault();
            RefreshPins();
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
            if (previous == Section.None && target != Section.None) titleTween.Out(new Vector2(-30f, 0f), false);
            else if (previous != Section.None && target == Section.None) titleTween.In(new Vector2(-30f, 0f));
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
            builder.Clear();
            builder.Append(UiKit.Colored("Seus IPs:", UiTheme.text)).Append(' ');
            SessionManager session = Game.session;
            if (session != null) AppendAddresses(builder, session.LocalAddresses(), session.port);
            else builder.Append("rede indisponível");
            builder.Append('\n').Append("Na mesma rede, seu mundo aparece sozinho em \"Entrar\". Pelo IP: porta ").Append(session != null ? session.port : GameSettings.defaultPort).Append('.');
            addressLabel.text = builder.ToString();
            SetStatus(hostStatus, string.Empty);
            createButton.interactable = session != null;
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
            emptyLabel.text = save != null ? "Nenhum mundo salvo ainda. Crie um novo logo abaixo!" : "Sistema de salvamento indisponível.";
        }

        GameObject CreateWorldRow(WorldSummary summary)
        {
            Image row = UiKit.Panel(worldList, "World", UiTheme.slot, false);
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
            TextMeshProUGUI infoLabel = UiCoreStyle.Line(UiKit.Label(rowRect, "Info", builder.ToString(), UiTheme.smallSize - 1f, UiTheme.textDim, TextAlignmentOptions.BottomLeft));
            UiKit.Stretch(infoLabel.rectTransform, 14f, 290f, 30f, 7f);
            string worldName = summary.name;
            Button play = UiCoreStyle.AccentButton(rowRect, "Continue", "Continuar", () => Continue(worldName), UiTheme.smallSize + 1f);
            UiKit.Place((RectTransform)play.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-126f, 0f), new Vector2(150f, 42f));
            Button remove = UiCoreStyle.Button(rowRect, "Delete", "Apagar", () => Delete(worldName), UiTheme.smallSize + 1f);
            UiKit.Place((RectTransform)remove.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-8f, 0f), new Vector2(110f, 42f));
            return row.gameObject;
        }

        void CopyHostAddress()
        {
            SessionManager session = Game.session;
            CopyAddress(session != null ? session.LocalAddresses() : null, session != null ? session.port : GameSettings.defaultPort);
        }

        void RefreshJoin()
        {
            addressField.text = GameSettings.lastAddress;
            portField.text = GameSettings.lastPort.ToString();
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
            if (!session.HostNew(config) && string.IsNullOrEmpty(hostStatus.text)) SetStatus(hostStatus, "Não foi possível hospedar o mundo.");
        }

        void Continue(string worldName)
        {
            SessionManager session = Game.session;
            if (session == null)
            {
                SetStatus(hostStatus, "Rede indisponível: não dá para hospedar agora.");
                return;
            }
            GameSettings.Save();
            session.HostLoad(worldName);
        }

        void Delete(string worldName)
        {
            if (root == null) return;
            root.Confirm("Apagar mundo?", "\"" + worldName + "\" será apagado para sempre, com todas as bases e inventários. Isso não pode ser desfeito.", "Apagar", () => ConfirmDelete(worldName));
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
            session.Join(address, port);
        }

        void OpenCreator()
        {
            if (root != null) root.OpenCreator();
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
            root.Confirm("Sair do jogo?", "Até a próxima, sobrevivente!", "Sair", Application.Quit);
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
                GameEvents.Notify("Nenhum IP encontrado para copiar. O Radmin VPN está ligado?", UiTheme.bad);
                return false;
            }
            GUIUtility.systemCopyBuffer = best;
            GameEvents.Notify("IP copiado: " + best + " (porta " + port + "). Mande para os seus amigos!", UiTheme.good);
            return true;
        }

        public static void AppendAddresses(StringBuilder target, string[] addresses, ushort port)
        {
            if (addresses == null || addresses.Length == 0)
            {
                target.Append("nenhum IP encontrado (ligue o Radmin VPN)");
                return;
            }
            for (int i = 0; i < addresses.Length; i++)
            {
                string address = addresses[i];
                if (string.IsNullOrEmpty(address)) continue;
                if (i > 0) target.Append("   ");
                bool radmin = address.StartsWith("26.", System.StringComparison.Ordinal);
                if (radmin) target.Append(UiKit.Colored(address, UiTheme.accent)).Append(" (Radmin)");
                else target.Append(address);
            }
            target.Append("   ·   porta ").Append(port);
        }
    }
}
