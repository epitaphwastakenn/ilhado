using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Ilhado
{
    public class PauseMenu : UiScreen, IMenuFocus
    {
        public float windowWidth = 580f;
        public float buttonHeight = 52f;
        public float buttonSpacing = 8f;

        readonly StringBuilder builder = new StringBuilder(256);
        RectTransform window;
        UiCoreTween tween;
        Button resumeButton;
        Button settingsButton;
        Button groupButton;
        Button saveButton;
        Button copyButton;
        Button leaveButton;
        TextMeshProUGUI infoLabel;
        Button[] buttons;
        string[] addresses;
        float refreshTimer;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, UiTheme.overlay);
            window = UiCoreStyle.Window(rect, "Window", "MENU", new Vector2(windowWidth, 720f), out RectTransform body, out TextMeshProUGUI title);
            title.characterSpacing = 4f;
            resumeButton = AddButton(body, "Resume", "Continuar", Close, true);
            settingsButton = AddButton(body, "Settings", "Configurações", OpenSettings, false);
            groupButton = AddButton(body, "Group", "Grupo: convidar amigos", OpenGroup, false);
            saveButton = AddButton(body, "Save", "Salvar mundo", SaveWorld, false);
            copyButton = AddButton(body, "CopyAddress", "Copiar IP para os amigos", CopyAddress, false);
            leaveButton = AddButton(body, "Leave", "Desconectar", Leave, false);
            buttons = new[] { resumeButton, settingsButton, groupButton, saveButton, copyButton, leaveButton };
            infoLabel = UiKit.Label(body, "Info", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.TopLeft);
            RectTransform infoRect = infoLabel.rectTransform;
            infoRect.anchorMin = new Vector2(0f, 0f);
            infoRect.anchorMax = new Vector2(1f, 1f);
            infoRect.pivot = new Vector2(0.5f, 1f);
            tween = UiCoreTween.Attach(window, 0.12f);
            Layout();
        }

        Button AddButton(RectTransform body, string name, string label, UnityAction action, bool accent)
        {
            Button button = accent ? UiCoreStyle.AccentButton(body, name, label, action, UiTheme.bodySize + 1f) : UiCoreStyle.Button(body, name, label, action, UiTheme.bodySize + 1f);
            var buttonRect = (RectTransform)button.transform;
            buttonRect.anchorMin = new Vector2(0f, 1f);
            buttonRect.anchorMax = new Vector2(1f, 1f);
            buttonRect.pivot = new Vector2(0.5f, 1f);
            buttonRect.sizeDelta = new Vector2(0f, buttonHeight);
            return button;
        }

        void Layout()
        {
            float y = 0f;
            for (int i = 0; i < buttons.Length; i++)
            {
                if (!buttons[i].gameObject.activeSelf) continue;
                ((RectTransform)buttons[i].transform).anchoredPosition = new Vector2(0f, -y);
                y += buttonHeight + buttonSpacing;
            }
            RectTransform infoRect = infoLabel.rectTransform;
            infoRect.offsetMin = Vector2.zero;
            infoRect.offsetMax = new Vector2(0f, -y - 8f);
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            bool host = Game.isHost || Game.isServer;
            saveButton.gameObject.SetActive(host && Game.save != null);
            copyButton.gameObject.SetActive(host && Game.session != null);
            Layout();
            UiCoreStyle.SetCaption(leaveButton, host ? "Salvar e sair" : "Desconectar");
            groupButton.interactable = Game.groups != null;
            tween.In(new Vector2(0f, -18f));
            addresses = host && Game.session != null ? Game.session.LocalAddresses() : null;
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
                builder.Append("<b>").Append(UiKit.Colored("Mundo", UiTheme.text)).Append(":</b> ").Append(UiCoreStyle.Escape(world.worldName.Value.ToString()));
                if (map != null) builder.Append("  ·  ").Append(map.displayName);
                builder.Append("  ·  Dia ").Append(world.day.Value);
                builder.Append(world.pvp.Value ? "  ·  PvP ligado" : "  ·  PvP desligado").Append('\n');
            }
            int count = 0;
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != null) count++;
            }
            builder.Append("<b>").Append(UiKit.Colored("Jogadores (" + count + ")", UiTheme.text)).Append(":</b> ");
            bool first = true;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null) continue;
                if (!first) builder.Append(", ");
                first = false;
                builder.Append(UiCoreStyle.Escape(player.displayName));
            }
            builder.Append('\n');
            SessionManager session = Game.session;
            if ((Game.isHost || Game.isServer) && session != null)
            {
                builder.Append('\n').Append(UiKit.Colored("Seu mundo aparece em \"Entrar\" para os amigos na mesma rede. Pelo IP:", UiTheme.text)).Append('\n');
                MainMenu.AppendAddresses(builder, addresses, session.port);
            }
            else if (Game.isClient)
            {
                builder.Append('\n').Append("Conectado a ").Append(GameSettings.lastAddress).Append(':').Append(GameSettings.lastPort);
            }
            infoLabel.text = builder.ToString();
        }

        void OpenSettings()
        {
            if (root != null) root.OpenSettings();
        }

        void OpenGroup()
        {
            Close();
            if (root != null) root.OpenGroup();
        }

        void CopyAddress()
        {
            SessionManager session = Game.session;
            if (session == null) return;
            if (addresses == null) addresses = session.LocalAddresses();
            MainMenu.CopyAddress(addresses, session.port);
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
            string message = host ? "O mundo será salvo e o servidor será fechado. Seus amigos serão desconectados." : "Você vai sair do servidor. Seu personagem fica salvo no mundo do anfitrião.";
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
