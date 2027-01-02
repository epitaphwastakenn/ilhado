using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Ilhado
{
    public enum UiMode
    {
        Menu,
        Loading,
        Game
    }

    [DefaultExecutionOrder(-50)]
    [DisallowMultipleComponent]
    public class UiRoot : MonoBehaviour
    {
        public const int hudOrder = 10;
        public const int screensOrder = 20;
        public const int popupsOrder = 30;
        public const int menuOrder = 40;
        public const int noticesOrder = 45;
        public const int loadingOrder = 50;

        public GameObject previewPrefab;
        public float minimumHudScale = 0.78f;
        public float hudMinimumWidth = 1440f;
        const float screenMinimumWidth = 1640f;
        const float screenMinimumHeight = 920f;

        readonly List<UiScreen> screens = new List<UiScreen>();
        readonly List<UiScreen> openOrder = new List<UiScreen>();
        Vector2Int appliedScreenSize;
        int escapeFrame = -1;
        int screenClosedFrame = -1;
        float deadTimer;
        bool started;

        public Canvas hudCanvas { get; private set; }
        public Canvas screensCanvas { get; private set; }
        public Canvas popupsCanvas { get; private set; }
        public Canvas menuCanvas { get; private set; }
        public Canvas noticesCanvas { get; private set; }
        public Canvas loadingCanvas { get; private set; }

        public MainMenu mainMenu { get; private set; }
        public CharacterCreator creator { get; private set; }
        public SettingsScreen settings { get; private set; }
        public PauseMenu pause { get; private set; }
        public DeathScreen death { get; private set; }
        public LoadingScreen loading { get; private set; }
        public MenuDialog dialog { get; private set; }
        public NameScreen naming { get; private set; }
        public Hud hud { get; private set; }
        public InventoryScreen inventory { get; private set; }
        public TraderScreen trader { get; private set; }
        public MapScreen map { get; private set; }
        public BuildMenu buildMenu { get; private set; }
        public GroupScreen group { get; private set; }
        public DoorLockScreen doorLock { get; private set; }
        public SignScreen signWriting { get; private set; }
        public AttachmentScreen attachments { get; private set; }
        public AdminScreen admin { get; private set; }
        public JournalScreen journal { get; private set; }
        public PaperScreen paper { get; private set; }
        public AnimalScreen animal { get; private set; }
        public TreasureScreen treasure { get; private set; }
        public AuroraScreen aurora { get; private set; }

        public UiMode mode { get; private set; } = UiMode.Menu;
        public bool headless { get; private set; }
        public bool inGame => mode == UiMode.Game;
        public bool switchingTab { get; private set; }
        public bool isTyping => hud != null && hud.chat != null && hud.chat.isOpen;

        public bool anyScreenOpen
        {
            get
            {
                for (int i = 0; i < screens.Count; i++)
                {
                    UiScreen screen = screens[i];
                    if (screen != null && screen.isOpen && screen.capturesFocus) return true;
                }
                return false;
            }
        }

        public SessionState sessionState
        {
            get
            {
                SessionManager session = Game.session;
                if (session != null) return session.state;
                return Game.localPlayer != null ? SessionState.InGame : SessionState.Menu;
            }
        }

        void Awake()
        {
            Game.ui = this;
            headless = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;
            if (UiKit.font == null) UiKit.font = TMP_Settings.defaultFontAsset;
            BuildCanvases();
            BuildScreens();
            GameEvents.containerOpened += OnContainerOpened;
            GameEvents.localDied += OnLocalDied;
            GameEvents.sessionEnded += OnSessionEnded;
            GameEvents.localPlayerReady += OnLocalPlayerReady;
        }

        void Start()
        {
            started = true;
            EnsureEventSystem();
            UpdateHudScale();
            ApplyMode(DesiredMode(), true);
        }

        void OnDestroy()
        {
            GameEvents.containerOpened -= OnContainerOpened;
            GameEvents.localDied -= OnLocalDied;
            GameEvents.sessionEnded -= OnSessionEnded;
            GameEvents.localPlayerReady -= OnLocalPlayerReady;
            if (Game.ui == this) Game.ui = null;
        }

        void BuildCanvases()
        {
            hudCanvas = UiKit.CreateCanvas("HudCanvas", hudOrder, transform);
            screensCanvas = UiKit.CreateCanvas("ScreensCanvas", screensOrder, transform);
            popupsCanvas = UiKit.CreateCanvas("PopupsCanvas", popupsOrder, transform);
            menuCanvas = UiKit.CreateCanvas("MenuCanvas", menuOrder, transform);
            noticesCanvas = UiKit.CreateCanvas("NoticesCanvas", noticesOrder, transform);
            loadingCanvas = UiKit.CreateCanvas("LoadingCanvas", loadingOrder, transform);
            DisableRaycasts(hudCanvas);
            DisableRaycasts(noticesCanvas);
            foreach (Canvas canvas in new[] { hudCanvas, noticesCanvas, screensCanvas, popupsCanvas, menuCanvas, loadingCanvas }) UseConstantScale(canvas);
            if (!headless) return;
            hudCanvas.enabled = false;
            screensCanvas.enabled = false;
            popupsCanvas.enabled = false;
            menuCanvas.enabled = false;
            noticesCanvas.enabled = false;
            loadingCanvas.enabled = false;
        }

        static void DisableRaycasts(Canvas canvas)
        {
            if (canvas.TryGetComponent(out GraphicRaycaster raycaster)) raycaster.enabled = false;
        }

        static void UseConstantScale(Canvas canvas)
        {
            if (!canvas.TryGetComponent(out CanvasScaler scaler)) return;
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;
        }

        void BuildScreens()
        {
            RectTransform hudRect = UiKit.CreateRect("Hud", hudCanvas.transform);
            UiKit.Stretch(hudRect);
            hud = hudRect.gameObject.AddComponent<Hud>();
            try
            {
                hud.Build(this);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            inventory = CreateScreen<InventoryScreen>(screensCanvas, "Inventory");
            trader = CreateScreen<TraderScreen>(screensCanvas, "Trader");
            map = CreateScreen<MapScreen>(screensCanvas, "Map");
            buildMenu = CreateScreen<BuildMenu>(screensCanvas, "BuildMenu");
            group = CreateScreen<GroupScreen>(screensCanvas, "Group");
            doorLock = CreateScreen<DoorLockScreen>(screensCanvas, "DoorLock");
            signWriting = CreateScreen<SignScreen>(screensCanvas, "SignWriting");
            attachments = CreateScreen<AttachmentScreen>(screensCanvas, "Attachments");
            admin = CreateScreen<AdminScreen>(screensCanvas, "Admin");
            death = CreateScreen<DeathScreen>(popupsCanvas, "Death");
            pause = CreateScreen<PauseMenu>(popupsCanvas, "Pause");
            mainMenu = CreateScreen<MainMenu>(menuCanvas, "MainMenu");
            creator = CreateScreen<CharacterCreator>(menuCanvas, "CharacterCreator");
            settings = CreateScreen<SettingsScreen>(menuCanvas, "Settings");
            journal = CreateScreen<JournalScreen>(menuCanvas, "Journal");
            paper = CreateScreen<PaperScreen>(menuCanvas, "Paper");
            animal = CreateScreen<AnimalScreen>(menuCanvas, "Animal");
            treasure = CreateScreen<TreasureScreen>(menuCanvas, "Treasure");
            aurora = CreateScreen<AuroraScreen>(menuCanvas, "Aurora");
            dialog = CreateScreen<MenuDialog>(menuCanvas, "Dialog");
            naming = CreateScreen<NameScreen>(menuCanvas, "Naming");
            loading = CreateScreen<LoadingScreen>(loadingCanvas, "Loading");
        }

        T CreateScreen<T>(Canvas canvas, string screenName) where T : UiScreen
        {
            RectTransform rect = UiKit.CreateRect(screenName, canvas.transform);
            UiKit.Stretch(rect);
            rect.gameObject.SetActive(false);
            T screen = rect.gameObject.AddComponent<T>();
            try
            {
                screen.Initialize(this, rect);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                rect.gameObject.SetActive(false);
            }
            screens.Add(screen);
            return screen;
        }

        void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            go.transform.SetParent(transform, false);
        }

        void Update()
        {
            GameInput.WatchDevice();
            TrackOpenScreens();
            UpdateHudScale();
            UiMode desired = DesiredMode();
            if (desired != mode) ApplyMode(desired, false);
            KeepFocusState();
            WatchDeath();
            HandleInput();
            if (GameInput.navigating) RestoreFocus();
        }

        UiMode DesiredMode()
        {
            SessionState state = sessionState;
            if (state == SessionState.Menu) return UiMode.Menu;
            bool ready = state == SessionState.InGame && Game.localPlayer != null && Game.worldReady && (Game.world != null || Game.session == null);
            return ready ? UiMode.Game : UiMode.Loading;
        }

        void ApplyMode(UiMode next, bool force)
        {
            UiMode previous = mode;
            mode = next;
            if (next == UiMode.Menu)
            {
                if (force || previous != UiMode.Menu) ShowMainMenu();
                Close(loading);
            }
            else if (next == UiMode.Loading)
            {
                if (previous == UiMode.Game) CloseAll();
                CloseChat();
                Open(loading);
            }
            else
            {
                CloseAll();
                Close(mainMenu);
                Close(loading);
                if (hud != null) hud.ResetTransient();
            }
            if (hud != null) hud.SetVisible(next == UiMode.Game && !headless);
        }

        void KeepFocusState()
        {
            if (mode == UiMode.Game && !UiFocus.inGame) UiFocus.SetInGame(true);
            else if (mode == UiMode.Menu && UiFocus.inGame) UiFocus.SetInGame(false);
        }

        void WatchDeath()
        {
            PlayerAgent player = Game.localPlayer;
            bool dead = mode == UiMode.Game && player != null && player.vitals != null && !player.isAlive;
            if (!dead || IsOpen(death))
            {
                deadTimer = 0f;
                return;
            }
            deadTimer += Time.unscaledDeltaTime;
            if (deadTimer > 1.2f) ShowDeath(null);
        }

        void TrackOpenScreens()
        {
            bool closedAny = false;
            for (int i = openOrder.Count - 1; i >= 0; i--)
            {
                UiScreen screen = openOrder[i];
                if (screen != null && screen.isOpen) continue;
                openOrder.RemoveAt(i);
                screenClosedFrame = Time.frameCount;
                closedAny = true;
            }
            if (closedAny) RestoreFocus();
            for (int i = 0; i < screens.Count; i++)
            {
                UiScreen screen = screens[i];
                if (screen == null || !screen.isOpen || openOrder.Contains(screen)) continue;
                openOrder.Add(screen);
                screen.transform.SetAsLastSibling();
                if (screen.capturesFocus) CloseChat();
            }
        }

        void UpdateHudScale()
        {
            Vector2 pixels = hudCanvas.pixelRect.size;
            var size = new Vector2Int(Mathf.RoundToInt(pixels.x), Mathf.RoundToInt(pixels.y));
            if (size == appliedScreenSize || size.x <= 0 || size.y <= 0) return;
            appliedScreenSize = size;
            float scale = Mathf.Max(size.y / UiTheme.referenceResolution.y, minimumHudScale);
            scale = Mathf.Min(scale, size.x / Mathf.Max(1f, hudMinimumWidth));
            scale = Mathf.Max(0.35f, scale);
            SetScale(hudCanvas, scale);
            SetScale(noticesCanvas, scale);
            float screen = Mathf.Sqrt(size.x / UiTheme.referenceResolution.x * size.y / UiTheme.referenceResolution.y);
            screen = Mathf.Max(screen, Mathf.Min(minimumHudScale, size.x / screenMinimumWidth, size.y / screenMinimumHeight));
            SetScale(screensCanvas, screen);
            SetScale(popupsCanvas, screen);
            SetScale(menuCanvas, screen);
            SetScale(loadingCanvas, screen);
        }

        static void SetScale(Canvas canvas, float scale)
        {
            if (canvas != null && canvas.TryGetComponent(out CanvasScaler scaler) && !Mathf.Approximately(scaler.scaleFactor, scale)) scaler.scaleFactor = scale;
        }

        void HandleInput()
        {
            if (UiFocus.captive) return;
            if (settings != null && settings.editingBindings) return;
            if (GameInput.pausePressed) HandleEscape();
            if (mode != UiMode.Game || isTyping || UiCoreStyle.IsEditingText()) return;
            bool inventoryKey = GameInput.inventoryPressed;
            bool mapKey = GameInput.mapPressed;
            bool groupKey = GameInput.groupPressed;
            bool chatKey = GameInput.chatPressed;
            if (chatKey && IsOpen(death) && !IsOpen(pause) && !IsOpen(settings) && !IsOpen(dialog) && hud != null && hud.chat != null && hud.chat.CanOpen())
            {
                hud.chat.Open();
                return;
            }
            if (ModalOpen()) return;
            PlayerAgent player = Game.localPlayer;
            bool alive = player != null && player.isAlive;
            if (inventoryKey)
            {
                if (AnyGameScreenOpen()) CloseGameScreens(null);
                else if (alive && screenClosedFrame != Time.frameCount) OpenInventory();
                return;
            }
            if (mapKey)
            {
                ToggleGameScreen(map);
                return;
            }
            if (groupKey)
            {
                ToggleGameScreen(group);
                return;
            }
            if (chatKey && !AnyGameScreenOpen() && hud != null && hud.chat != null && hud.chat.CanOpen()) hud.chat.Open();
        }

        public void HandleEscape()
        {
            if (escapeFrame == Time.frameCount || UiFocus.captive) return;
            escapeFrame = Time.frameCount;
            ChatBox chat = hud != null ? hud.chat : null;
            if (chat != null)
            {
                if (chat.isOpen)
                {
                    chat.Cancel();
                    return;
                }
                if (chat.closedRecently) return;
            }
            if (screenClosedFrame == Time.frameCount) return;
            if (mode == UiMode.Loading)
            {
                SessionManager session = Game.session;
                if (session != null && (session.state == SessionState.Connecting || session.state == SessionState.Starting && WorldLoader.instance != null && WorldLoader.instance.isOpening)) session.Leave();
                return;
            }
            UiScreen top = TopScreen();
            if (top != null)
            {
                if (top == mainMenu)
                {
                    mainMenu.Back();
                    return;
                }
                if (top.closeOnEscape)
                {
                    top.Close();
                    return;
                }
                if (top != death) return;
            }
            if (mode != UiMode.Game) return;
            PlayerAgent local = Game.localPlayer;
            if (top == null && local != null && local.buildTool != null && local.buildTool.isActive && !local.buildTool.isPlacingItem)
            {
                local.buildTool.Cancel();
                return;
            }
            OpenPause();
        }

        void RestoreFocus()
        {
            EventSystem system = EventSystem.current;
            if (system == null) return;
            GameObject selected = system.currentSelectedGameObject;
            if (selected != null && selected.activeInHierarchy) return;
            UiScreen top = TopScreen();
            if (top != null && top is IMenuFocus focus) focus.FocusDefault();
        }

        UiScreen TopScreen()
        {
            for (int i = openOrder.Count - 1; i >= 0; i--)
            {
                UiScreen screen = openOrder[i];
                if (screen != null && screen.isOpen && screen != loading) return screen;
            }
            return null;
        }

        bool ModalOpen() => IsOpen(pause) || IsOpen(settings) || IsOpen(creator) || IsOpen(dialog) || IsOpen(journal) || IsOpen(paper) || IsOpen(treasure) || IsOpen(aurora) || IsOpen(death) || IsOpen(mainMenu) || IsOpen(loading);

        bool AnyGameScreenOpen() => IsOpen(inventory) || IsOpen(trader) || IsOpen(map) || IsOpen(buildMenu) || IsOpen(group) || IsOpen(doorLock) || IsOpen(attachments) || IsOpen(admin);

        static bool IsOpen(UiScreen screen) => screen != null && screen.isOpen;

        static void Open(UiScreen screen)
        {
            if (screen != null && !screen.isOpen) screen.Open();
        }

        static void Close(UiScreen screen)
        {
            if (screen != null && screen.isOpen) screen.Close();
        }

        void CloseChat()
        {
            if (hud != null && hud.chat != null && hud.chat.isOpen) hud.chat.Cancel();
        }

        void CloseGameScreens(UiScreen keep)
        {
            if (inventory != keep) Close(inventory);
            if (trader != keep) Close(trader);
            if (map != keep) Close(map);
            if (buildMenu != keep) Close(buildMenu);
            if (group != keep) Close(group);
            if (doorLock != keep) Close(doorLock);
            if (attachments != keep) Close(attachments);
            if (admin != keep) Close(admin);
        }

        public void ToggleAdmin()
        {
            if (mode != UiMode.Game || isTyping || UiFocus.captive || ModalOpen()) return;
            if (!AdminScreen.canOpen)
            {
                Notify("Só admins abrem o painel. Quem hospeda pode te dar acesso.", UiTheme.textDim);
                return;
            }
            ToggleGameScreen(admin);
        }

        void ToggleGameScreen(UiScreen screen)
        {
            if (screen == null) return;
            if (screen.isOpen)
            {
                screen.Close();
                return;
            }
            CloseGameScreens(screen);
            screen.Open();
        }

        bool CanShowGameScreen()
        {
            if (mode != UiMode.Game || UiFocus.captive) return false;
            return !IsOpen(death) && !IsOpen(mainMenu);
        }

        void PrepareGameScreen(UiScreen keep)
        {
            CloseChat();
            Close(pause);
            Close(settings);
            Close(dialog);
            CloseGameScreens(keep);
        }

        public void Named(Action action)
        {
            if (naming == null || headless || !NameScreen.isNeeded) action?.Invoke();
            else naming.Ask(() =>
            {
                if (mainMenu != null) mainMenu.RefreshProfile();
                action?.Invoke();
            });
        }

        public void ShowMainMenu()
        {
            CloseAll();
            Open(mainMenu);
        }

        public void OpenInventory()
        {
            if (inventory == null || !CanShowGameScreen()) return;
            PrepareGameScreen(inventory);
            Open(inventory);
        }

        public void OpenCrafting(CraftingStation station)
        {
            if (inventory == null || station == null || !CanShowGameScreen()) return;
            PrepareGameScreen(inventory);
            inventory.OpenCrafting(station);
        }

        public void OpenRecipe(ItemDefinition item)
        {
            int recipe = CraftingGuide.RecipeFor(item);
            if (recipe < 0 || !CanShowGameScreen()) return;
            ShowTab(ScreenTab.Crafting);
            if (inventory != null && inventory.crafting != null) inventory.crafting.Reveal(recipe);
        }

        public void ShowTab(ScreenTab tab)
        {
            if (!CanShowGameScreen()) return;
            switchingTab = true;
            if (tab == ScreenTab.Map) OpenMap();
            else if (tab == ScreenTab.Group) OpenGroup();
            else if (inventory != null)
            {
                PrepareGameScreen(inventory);
                if (tab == ScreenTab.Crafting) inventory.OpenCrafting(null);
                else if (inventory.isOpen) inventory.SelectTab(tab);
                else Open(inventory);
            }
            switchingTab = false;
            Sfx.Play(SfxId.UiMove, 0.5f);
        }

        public void OpenContainer(ContainerBase container)
        {
            if (container == null) return;
            if (inventory == null || !CanShowGameScreen())
            {
                if (container.IsSpawned) container.RequestCloseRpc();
                return;
            }
            PrepareGameScreen(inventory);
            inventory.OpenWithContainer(container);
        }

        public void OpenTrader(Trader trader)
        {
            TraderScreen screen = this.trader;
            if (screen == null || trader == null || !CanShowGameScreen()) return;
            PrepareGameScreen(screen);
            screen.Open(trader);
            Open(screen);
        }

        public void OpenMap()
        {
            if (map == null || !CanShowGameScreen()) return;
            PrepareGameScreen(map);
            Open(map);
        }

        public void OpenBuildMenu()
        {
            if (buildMenu == null || !CanShowGameScreen()) return;
            PrepareGameScreen(buildMenu);
            Open(buildMenu);
        }

        public void OpenGroup()
        {
            if (group == null || !CanShowGameScreen()) return;
            PrepareGameScreen(group);
            Open(group);
        }

        public void OpenDoorLock(Door door)
        {
            if (doorLock == null || door == null || !door.isLocked || !CanShowGameScreen()) return;
            PrepareGameScreen(doorLock);
            doorLock.Show(door);
            Open(doorLock);
        }

        public void OpenAttachments(CraftingStation station)
        {
            if (attachments == null || station == null || !CanShowGameScreen()) return;
            PrepareGameScreen(attachments);
            attachments.Show(station);
            Open(attachments);
        }

        public void OpenPause()
        {
            if (pause == null || mode != UiMode.Game) return;
            CloseChat();
            CloseGameScreens(null);
            Open(pause);
        }

        public void OpenSettings()
        {
            Open(settings);
        }

        public void OpenJournal()
        {
            Open(journal);
        }

        public void OpenPaper(string id, bool fresh)
        {
            if (paper == null) return;
            CloseChat();
            CloseGameScreens(null);
            paper.Show(id, fresh);
        }

        public void OpenTreasure(ushort id)
        {
            if (treasure == null || mode != UiMode.Game) return;
            CloseChat();
            CloseGameScreens(null);
            treasure.Show(id);
        }

        public void OpenCreator()
        {
            if (mode == UiMode.Game) return;
            Open(creator);
        }

        public void Confirm(string title, string message, string confirmLabel, Action onConfirm)
        {
            if (dialog == null)
            {
                onConfirm?.Invoke();
                return;
            }
            dialog.Show(title, message, confirmLabel, onConfirm);
        }

        public void ShowDeath(string killer)
        {
            CloseChat();
            for (int i = screens.Count - 1; i >= 0; i--)
            {
                UiScreen screen = screens[i];
                if (screen == null || screen == mainMenu || screen == loading || screen == death) continue;
                if (screen.isOpen) screen.Close();
            }
            if (death != null) death.Show(killer);
        }

        public void CloseAll()
        {
            CloseChat();
            for (int i = screens.Count - 1; i >= 0; i--)
            {
                UiScreen screen = screens[i];
                if (screen == null || screen == mainMenu || screen == loading) continue;
                if (screen.isOpen) screen.Close();
            }
        }

        public void Notify(string text, Color color)
        {
            GameEvents.Notify(text, color);
        }

        void OnContainerOpened(ContainerBase container)
        {
            OpenContainer(container);
        }

        void OnLocalDied(string killer)
        {
            ShowDeath(killer);
        }

        void OnSessionEnded()
        {
            CloseChat();
            UiFocus.typing = false;
            if (hud != null) hud.ResetTransient();
            if (!started) return;
            mode = UiMode.Menu;
            ShowMainMenu();
            Close(loading);
            if (hud != null) hud.SetVisible(false);
        }

        void OnLocalPlayerReady(PlayerAgent player)
        {
            if (!started) return;
            UiMode desired = DesiredMode();
            if (desired != mode) ApplyMode(desired, false);
        }
    }
}
