using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    public enum SettingsPage
    {
        Game,
        Video,
        Sound,
        Keys,
        Pad
    }

    public partial class SettingsScreen : UiScreen, IMenuFocus
    {
        const float windowWidth = 1180f;
        const float windowHeight = 840f;
        const float sideWidth = 252f;
        const float footerHeight = 62f;
        const float helpHeight = 34f;
        const float categoryHeight = 50f;

        static readonly string[] pageNames = { "Jogo", "Vídeo", "Som", "Teclado e mouse", "Controle" };
        static readonly UiIcon[] pageIcons = { UiIcon.Player, UiIcon.Screen, UiIcon.Sound, UiIcon.Keyboard, UiIcon.Pad };

        readonly UiListButton[] categories = new UiListButton[pageNames.Length];
        readonly OptionPage[] pages = new OptionPage[pageNames.Length];
        RectTransform window;
        RectTransform pageHost;
        UiCoreTween tween;
        TextMeshProUGUI helpLabel;
        Button resetButton;
        Button backButton;
        SettingsKeys keys;
        SettingsPage page;
        OptionRow lit;
        OptionRow pointed;
        GameObject seenSelection;
        bool syncing;

        public bool editingBindings => isOpen && keys != null && keys.busy;
        public SettingsPage shownPage => page;
        public SettingsKeys keyEditor => keys;

        public OptionPage PageOf(SettingsPage wanted) => pages[(int)wanted];

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, UiTheme.overlay);
            window = UiCoreStyle.Frame(rect, "Window", new Vector2(windowWidth, windowHeight));
            TextMeshProUGUI title = UiCoreStyle.Header(window, "Configurações");
            UiCoreStyle.CloseButton((RectTransform)title.transform.parent, Close);
            BuildSide();
            BuildFooter();
            pageHost = UiKit.CreateRect("Pages", window);
            UiKit.Stretch(pageHost, sideWidth + UiTheme.gapLarge, UiTheme.gap, UiCoreStyle.headerHeight + UiTheme.gapLarge, footerHeight + helpHeight + UiTheme.gapSmall);
            for (int i = 0; i < pages.Length; i++)
            {
                pages[i] = OptionPage.Create(pageHost, pageNames[i]);
                pages[i].pointed = PointAt;
            }
            BuildGame(pages[(int)SettingsPage.Game]);
            BuildSound(pages[(int)SettingsPage.Sound]);
            keys = SettingsKeys.Create(this, window, pages[(int)SettingsPage.Keys], pages[(int)SettingsPage.Pad]);
            tween = UiCoreTween.Attach(window, 0.12f);
            ShowPage(SettingsPage.Game);
        }

        void BuildSide()
        {
            Image side = UiKit.Panel(window, "Categories", UiTheme.panelInset, false);
            RectTransform sideRect = UiCoreStyle.LeftStripe(side.rectTransform, sideWidth);
            sideRect.offsetMin = new Vector2(2f, 2f);
            sideRect.offsetMax = new Vector2(sideWidth, -UiCoreStyle.headerHeight);
            for (int i = 0; i < categories.Length; i++)
            {
                var target = (SettingsPage)i;
                categories[i] = UiListButton.Create(sideRect, pageNames[i], pageNames[i], () => ShowPage(target), 24f);
                categories[i].icon.sprite = UiIcons.Get(pageIcons[i]);
                UiCoreStyle.TopLeft(categories[i].rect, UiTheme.gap, UiTheme.gapLarge + i * (categoryHeight + UiTheme.gapTiny), sideWidth - UiTheme.gap * 2f, categoryHeight);
            }
        }

        void BuildFooter()
        {
            RectTransform footer = UiKit.CreateRect("Footer", window);
            UiCoreStyle.Bottom(footer, footerHeight);
            footer.offsetMin = new Vector2(sideWidth + UiTheme.gapLarge, 0f);
            footer.offsetMax = new Vector2(-UiTheme.gapLarge, footerHeight);
            resetButton = UiCoreStyle.Button(footer, "Reset", "Restaurar esta página", AskReset, UiTheme.smallSize);
            UiKit.Place((RectTransform)resetButton.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(230f, UiTheme.buttonHeight));
            backButton = UiCoreStyle.AccentButton(footer, "Back", "Voltar", Close);
            UiKit.Place((RectTransform)backButton.transform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(180f, UiTheme.buttonHeight));
            helpLabel = UiCoreStyle.Line(UiKit.Label(window, "Help", string.Empty, UiTheme.smallSize, UiTheme.textDim));
            UiCoreStyle.Bottom(helpLabel.rectTransform, helpHeight);
            helpLabel.rectTransform.offsetMin = new Vector2(sideWidth + UiTheme.gapLarge + 2f, footerHeight);
            helpLabel.rectTransform.offsetMax = new Vector2(-UiTheme.gapLarge, footerHeight + helpHeight);
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            InventoryUi.FitWindow(window, rect, new Vector2(windowWidth, windowHeight), 32f);
            Sync();
            ShowPage(page);
            tween.In(new Vector2(0f, -18f));
            FocusDefault();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        public void FocusDefault() => UiCoreStyle.Select(categories[(int)page].button);

        protected override void OnDestroy()
        {
            GraphicsOptions.changed -= SyncVideo;
            base.OnDestroy();
        }

        protected override void OnClosed()
        {
            keys.Abort();
            ApplyWaiting(true);
            GameSettings.Save();
            Sfx.Play(SfxId.UiClose, 0.45f);
        }

        public void ShowBindings(bool show)
        {
            if (show) ShowPage(SettingsPage.Keys);
            else if (page == SettingsPage.Keys || page == SettingsPage.Pad) ShowPage(SettingsPage.Game);
        }

        public void ShowPage(SettingsPage target)
        {
            page = target;
            if (keys != null) keys.Stop();
            Light(null);
            for (int i = 0; i < pages.Length; i++)
            {
                categories[i].Paint(i == (int)target);
                pages[i].Show(i == (int)target);
            }
            MoveSelection((int)target);
            if (target == SettingsPage.Video && presetChoice == null && gameObject.activeInHierarchy) BuildVideo(pages[(int)SettingsPage.Video]);
            if (keys != null && (target == SettingsPage.Keys || target == SettingsPage.Pad)) keys.Refresh();
        }

        void MoveSelection(int target)
        {
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (selected == null) return;
            for (int i = 0; i < categories.Length; i++) if (i != target && selected == categories[i].button.gameObject) UiCoreStyle.Select(categories[target].button);
        }

        void PointAt(OptionRow row, bool inside)
        {
            pointed = inside ? row : null;
            if (keys.busy) return;
            if (inside) Light(row);
            else if (lit == row) Light(null);
        }

        void Light(OptionRow row)
        {
            if (lit != null) lit.Light(false);
            lit = row;
            if (row != null) row.Light(true);
            Help(row != null ? row.help : string.Empty, UiTheme.textDim);
        }

        public void Help(string text, Color color)
        {
            if (helpLabel.text != text) helpLabel.text = text;
            helpLabel.color = color;
        }

        void Update()
        {
            InventoryUi.FitWindow(window, rect, new Vector2(windowWidth, windowHeight), 32f);
            keys.Tick();
            ApplyWaiting(false);
            FollowSelection();
        }

        void FollowSelection()
        {
            GameObject selection = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            if (selection == seenSelection || keys.busy) return;
            seenSelection = selection;
            OptionRow row = selection != null ? pages[(int)page].RowOf(selection.transform) : null;
            if (row == null) return;
            Light(row);
            if (row != pointed) UiCoreStyle.Reveal(pages[(int)page].scroll, row.rect, 24f);
        }

        void AskReset()
        {
            if (page != SettingsPage.Keys && page != SettingsPage.Pad)
            {
                ResetPage();
                return;
            }
            string message = page == SettingsPage.Keys ? "Todas as teclas e botões do mouse voltam ao padrão." : "Todos os botões do controle voltam ao padrão.";
            if (root == null) ResetPage();
            else root.Confirm("Restaurar controles?", message, "Restaurar", ResetPage);
        }
    }
}
