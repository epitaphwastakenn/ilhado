using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Ilhado
{
    public class DoorLockScreen : UiScreen
    {
        const float maxDistance = 5f;
        const float keySize = 88f;
        const float keyGap = 10f;

        static readonly Key[] digitKeys = { Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };
        static readonly Key[] padKeys = { Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9 };

        Door door;
        RectTransform managePanel;
        RectTransform keypadPanel;
        TextMeshProUGUI titleLabel;
        TextMeshProUGUI manageLabel;
        TextMeshProUGUI displayLabel;
        TextMeshProUGUI helpLabel;
        Button shareButton;
        Button codeButton;
        string typed = "";
        bool choosing;
        bool shownShared;
        float waitUntil;

        public string typedCode => typed;
        public bool isTypingCode => keypadPanel != null && keypadPanel.gameObject.activeSelf;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, UiTheme.overlay);
            UiCoreStyle.Window(rect, "Window", "Tranca", new Vector2(360f, 582f), out RectTransform body, out titleLabel);
            UiCoreStyle.CloseButton((RectTransform)titleLabel.transform.parent, Close);
            managePanel = UiKit.Stretch(UiKit.CreateRect("Dono", body));
            manageLabel = UiKit.Label(managePanel, "Texto", string.Empty, UiTheme.bodySize, UiTheme.text, TextAlignmentOptions.TopLeft);
            UiKit.Stretch(manageLabel.rectTransform, 0f, 0f, 0f, 220f);
            shareButton = UiCoreStyle.Button(managePanel, "Grupo", string.Empty, ToggleShare);
            PlaceButton(shareButton, 132f);
            codeButton = UiCoreStyle.Button(managePanel, "Codigo", "Trocar o código", StartChoosing);
            PlaceButton(codeButton, 132f);
            PlaceButton(UiCoreStyle.Button(managePanel, "Remover", "Retirar a tranca", RemoveLock), 66f);
            PlaceButton(UiCoreStyle.AccentButton(managePanel, "Fechar", "Pronto", Close), 0f);
            keypadPanel = UiKit.Stretch(UiKit.CreateRect("Teclas", body));
            Image display = UiKit.Panel(keypadPanel, "Visor", UiTheme.barBackground, false);
            UiKit.Place(display.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(keySize * 3f + keyGap * 2f, 62f));
            displayLabel = UiKit.Label(display.rectTransform, "Digitos", string.Empty, UiTheme.titleSize, UiTheme.good, TextAlignmentOptions.Center);
            UiKit.Stretch(displayLabel.rectTransform);
            helpLabel = UiKit.Label(keypadPanel, "Ajuda", string.Empty, UiTheme.smallSize, UiTheme.textDim, TextAlignmentOptions.Center);
            UiKit.Place(helpLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -66f), new Vector2(320f, 28f));
            for (int i = 1; i <= 9; i++) AddKey(i.ToString(), i, (i - 1) % 3, (i - 1) / 3);
            AddKey("Apagar", -1, 0, 3);
            AddKey("0", 0, 1, 3);
            AddKey("OK", -2, 2, 3);
        }

        static void PlaceButton(Button button, float bottom) => UiKit.Place((RectTransform)button.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, bottom), new Vector2(320f, 54f));

        void AddKey(string label, int value, int column, int row)
        {
            Button key = UiCoreStyle.Button(keypadPanel, "Tecla" + label, label, () => Press(value), value < 0 ? UiTheme.smallSize : UiTheme.headerSize);
            UiKit.Place((RectTransform)key.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2((column - 1) * (keySize + keyGap), -100f - row * (keySize + keyGap)), new Vector2(keySize, keySize));
            key.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        public void Show(Door target)
        {
            door = target;
            PlayerAgent player = Game.localPlayer;
            bool owner = target.IsLockOwner(player);
            bool keypad = target.lockKind.Value == DoorLockKind.Keypad;
            titleLabel.text = keypad ? "Tranca" : "Cadeado";
            choosing = owner && keypad && !target.lockHasCode.Value;
            typed = "";
            waitUntil = 0f;
            ShowPanel(owner && !choosing);
            Refresh();
        }

        public void ShowResult(Door target, bool right)
        {
            if (!isOpen || target != door) return;
            if (right)
            {
                Close();
                return;
            }
            typed = "";
            waitUntil = 0f;
            Refresh();
        }

        public void Press(int value)
        {
            if (!isTypingCode || Time.unscaledTime < waitUntil) return;
            if (value == -2)
            {
                Submit();
                return;
            }
            if (value == -1) typed = typed.Length > 0 ? typed.Substring(0, typed.Length - 1) : typed;
            else if (typed.Length < Door.codeLength) typed += (char)('0' + value);
            Sfx.Play(SfxId.UiMove, 0.6f, 1.25f);
            Refresh();
        }

        void Submit()
        {
            if (door == null || !Door.IsCode(typed))
            {
                Sfx.Play(SfxId.UiError, 0.5f);
                return;
            }
            waitUntil = Time.unscaledTime + 1f;
            if (choosing) door.RequestCodeRpc(BuildingSystem.ToFixed32(typed));
            else door.RequestEnterRpc(BuildingSystem.ToFixed32(typed));
        }

        void Update()
        {
            if (!isOpen) return;
            PlayerAgent player = Game.localPlayer;
            if (door == null || !door.IsSpawned || !door.isLocked || player == null || !player.isAlive || Vector3.Distance(player.eyePosition, door.structure.center) > maxDistance)
            {
                Close();
                return;
            }
            if (!isTypingCode)
            {
                if (shownShared != door.lockShared.Value) Refresh();
                return;
            }
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;
            for (int i = 0; i < digitKeys.Length; i++)
            {
                if (keyboard[digitKeys[i]].wasPressedThisFrame || keyboard[padKeys[i]].wasPressedThisFrame) Press(i);
            }
            if (keyboard[Key.Backspace].wasPressedThisFrame) Press(-1);
            if (keyboard[Key.Enter].wasPressedThisFrame || keyboard[Key.NumpadEnter].wasPressedThisFrame) Press(-2);
        }

        protected override void OnOpened()
        {
            UiCoreStyle.ClearSelection();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        protected override void OnClosed()
        {
            door = null;
            typed = "";
            Sfx.Play(SfxId.UiClose, 0.4f);
        }

        void ShowPanel(bool manage)
        {
            managePanel.gameObject.SetActive(manage);
            keypadPanel.gameObject.SetActive(!manage);
        }

        void StartChoosing()
        {
            choosing = true;
            typed = "";
            ShowPanel(false);
            Refresh();
        }

        void ToggleShare()
        {
            if (door != null) door.RequestShareRpc(!door.lockShared.Value);
        }

        void RemoveLock()
        {
            if (door == null) return;
            door.RequestRemoveRpc();
            Close();
        }

        void Refresh()
        {
            if (door == null) return;
            bool keypad = door.lockKind.Value == DoorLockKind.Keypad;
            shownShared = door.lockShared.Value;
            shareButton.gameObject.SetActive(!keypad);
            codeButton.gameObject.SetActive(keypad);
            UiCoreStyle.SetCaption(shareButton, shownShared ? "Grupo pode abrir: SIM" : "Grupo pode abrir: NÃO");
            if (keypad) manageLabel.text = "Você e seu grupo abrem direto. Quem acertar o código não precisa digitar de novo, até você trocar.";
            else manageLabel.text = shownShared ? "Você e seu grupo abrem esta porta." : "Só você abre esta porta.";
            helpLabel.text = choosing ? "Escolha um código de 4 números" : "Digite o código";
            string shown = "";
            for (int i = 0; i < Door.codeLength; i++) shown += (i > 0 ? " " : "") + (i >= typed.Length ? "_" : choosing ? typed[i].ToString() : "*");
            displayLabel.text = shown;
        }
    }
}
