using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Ilhado
{
    public class PauseMenu : UiScreen, IMenuFocus
    {
        const float windowWidth = 460f;
        const float buttonSpacing = 8f;
        const float infoHeight = 58f;

        readonly StringBuilder builder = new StringBuilder(256);
        RectTransform window;
        UiCoreTween tween;
        Button resumeButton;
        Button settingsButton;
        Button groupButton;
        Button journalButton;
        Button adminButton;
        Button saveButton;
        Button copyButton;
        Button leaveButton;
        TextMeshProUGUI infoLabel;
        Button[] buttons;
        float refreshTimer;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, UiTheme.overlay);
            window = UiCoreStyle.Window(rect, "Window", "Menu", new Vector2(windowWidth, 600f), out RectTransform body, out TextMeshProUGUI title);
            resumeButton = AddButton(body, "Resume", "Continuar", Close, true);
            settingsButton = AddButton(body, "Settings", "Configurações", OpenSettings, false);
            groupButton = AddButton(body, "Group", "Grupo", OpenGroup, false);
            journalButton = AddButton(body, "Journal", "Arquivos", OpenJournal, false);
            adminButton = AddButton(body, "Admin", "Painel de admin", OpenAdmin, false);
            saveButton = AddButton(body, "Save", "Salvar mundo", SaveWorld, false);
            copyButton = AddButton(body, "CopyAddress", "Copiar IP", CopyAddress, false);
            leaveButton = AddButton(body, "Leave", "Desconectar", Leave, false);
            buttons = new[] { resumeButton, settingsButton, groupButton, journalButton, adminButton, saveButton, copyButton, leaveButton };
            Image line = UiKit.Panel(body, "Line", UiTheme.border, false);
            UiCoreStyle.Bottom(line.rectTransform, 1f).anchoredPosition = new Vector2(0f, infoHeight);
            infoLabel = UiKit.Label(body, "Info", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.BottomLeft);
            infoLabel.lineSpacing = 12f;
            infoLabel.textWrappingMode = TextWrappingModes.NoWrap;
            infoLabel.overflowMode = TextOverflowModes.Ellipsis;
            UiCoreStyle.Bottom(infoLabel.rectTransform, infoHeight - 8f);
            tween = UiCoreTween.Attach(window, 0.12f);
            Layout();
        }

        Button AddButton(RectTransform body, string name, string label, UnityAction action, bool accent)
        {
            Button button = accent ? UiCoreStyle.AccentButton(body, name, label, action, UiTheme.bodySize) : UiCoreStyle.Button(body, name, label, action, UiTheme.bodySize);
            var buttonRect = (RectTransform)button.transform;
            buttonRect.anchorMin = new Vector2(0f, 1f);
            buttonRect.anchorMax = new Vector2(1f, 1f);
            buttonRect.pivot = new Vector2(0.5f, 1f);
            buttonRect.sizeDelta = new Vector2(0f, UiTheme.buttonLarge);
            return button;
        }

        void Layout()
        {
            float y = 0f;
            for (int i = 0; i < buttons.Length; i++)
            {
                if (!buttons[i].gameObject.activeSelf) continue;
                ((RectTransform)buttons[i].transform).anchoredPosition = new Vector2(0f, -y);
                y += UiTheme.buttonLarge + buttonSpacing;
            }
            window.sizeDelta = new Vector2(windowWidth, UiCoreStyle.headerHeight + UiTheme.gapLarge * 2f + y - buttonSpacing + UiTheme.gapLarge + infoHeight);
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            bool host = Game.isHost || Game.isServer;
            journalButton.gameObject.SetActive(!SecretJournal.isEmpty);
            saveButton.gameObject.SetActive(host && Game.save != null);
            adminButton.gameObject.SetActive(AdminSystem.localAdmin);
            copyButton.gameObject.SetActive(host && Game.session != null);
            Layout();
            UiCoreStyle.SetCaption(leaveButton, host ? "Salvar e sair" : "Desconectar");
            groupButton.interactable = Game.groups != null;
            tween.In(new Vector2(0f, -18f));
            RefreshInfo();
            FocusDefault();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        public void FocusDefault()
        {
            UiCoreStyle.Select(resumeButton);
        }

        protected override void OnClosed()
        {
            Sfx.Play(SfxId.UiClose, 0.45f);
        }

        void Update()
        {
            refreshTimer -= Time.unscaledDeltaTime;
            if (refreshTimer <= 0f) RefreshInfo();
        }

        void RefreshInfo()
        {
            refreshTimer = 1f;
            builder.Clear();
            WorldState world = Game.world;
            if (world != null)
            {
                MapDefinition map = world.map;
                builder.Append(UiKit.Colored(UiCoreStyle.Escape(world.worldName.Value.ToString()), UiTheme.text));
                if (map != null) builder.Append("   ·   ").Append(map.displayName);
                builder.Append("   ·   Dia ").Append(world.day.Value).Append('\n');
            }
            int count = 0;
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != null) count++;
            }
            builder.Append(count == 1 ? "1 jogador" : count + " jogadores");
            for (int i = 0; count > 1 && i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null) continue;
                builder.Append(i == 0 ? "   ·   " : ", ").Append(player.isIdentified ? UiCoreStyle.Escape(player.displayName) : "alguém chegando");
            }
            infoLabel.text = builder.ToString();
        }

        void OpenSettings()
        {
            if (root != null) root.OpenSettings();
        }

        void OpenJournal()
        {
            if (root != null) root.OpenJournal();
        }

        void OpenGroup()
        {
            Close();
            if (root != null) root.OpenGroup();
        }

        void OpenAdmin()
        {
            Close();
            if (root != null) root.ToggleAdmin();
        }

        void CopyAddress()
        {
            SessionManager session = Game.session;
            if (session != null) MainMenu.CopyAddress(session.LocalAddresses(), session.port);
        }

        void SaveWorld()
        {
            SaveSystem save = Game.save;
            if (save == null) return;
            save.SaveWorld();
        }

        void Leave()
        {
            bool host = Game.isHost || Game.isServer;
            string title = host ? "Salvar e sair?" : "Desconectar?";
            string message = host ? "O mundo é salvo e quem estiver jogando com você sai junto." : "Seu personagem fica salvo neste mundo.";
            if (root == null)
            {
                DoLeave();
                return;
            }
            root.Confirm(title, message, host ? "Salvar e sair" : "Desconectar", DoLeave);
        }

        static void DoLeave()
        {
            SessionManager session = Game.session;
            if (session != null) session.Leave();
        }
    }
}
