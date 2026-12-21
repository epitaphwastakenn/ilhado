using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    public class SettingsScreen : UiScreen, IMenuFocus
    {
        public float windowWidth = 820f;
        public float rowSpacing = 56f;

        static readonly string[] fallbackPresets = { "Suave", "Médio", "Forte", "Desligado" };

        RectTransform window;
        UiCoreTween tween;
        MenuSlider sensitivity;
        MenuSlider fieldOfView;
        MenuSlider volume;
        MenuSlider ambience;
        MenuSelector pixels;
        MenuToggle fullscreen;
        MenuSelector minimap;
        Button backButton;
        bool syncing;

        protected override void Build()
        {
            UiKit.Stretch(rect);
            UiCoreStyle.Overlay(rect, new Color(0f, 0f, 0f, 0.6f));
            window = UiCoreStyle.Window(rect, "Window", "CONFIGURAÇÕES", new Vector2(windowWidth, 616f), out RectTransform body, out TextMeshProUGUI title);
            title.characterSpacing = 4f;
            float width = windowWidth - 36f;
            UiCoreStyle.Section(body, "ControlsSection", "Controles", 0f, width);
            sensitivity = MenuWidgets.Slider(body, "Sensibilidade", new Vector2(0f, 34f), width, new Vector2(0.1f, 5f), OnSensitivity);
            fieldOfView = MenuWidgets.Slider(body, "Campo de visão", new Vector2(0f, 34f + rowSpacing), width, new Vector2(60f, 100f), OnFieldOfView);
            fieldOfView.slider.wholeNumbers = true;
            UiCoreStyle.Section(body, "VideoSection", "Vídeo e áudio", 34f + rowSpacing * 2f + 4f, width);
            float y = 34f + rowSpacing * 2f + 38f;
            volume = MenuWidgets.Slider(body, "Volume", new Vector2(0f, y), width, new Vector2(0f, 1f), OnVolume);
            ambience = MenuWidgets.Slider(body, "Volume do ambiente", new Vector2(0f, y + rowSpacing), width, new Vector2(0f, 1f), OnAmbience);
            pixels = MenuWidgets.Selector(body, "Filtro de pixels", new Vector2(0f, y + rowSpacing * 2f), width, OnPixelStep);
            fullscreen = MenuWidgets.Toggle(body, "Tela cheia", new Vector2(0f, y + rowSpacing * 3f), width, OnFullscreen);
            minimap = MenuWidgets.Selector(body, "Minimapa", new Vector2(0f, y + rowSpacing * 4f), width, OnMinimapStep);
            Button resetButton = UiCoreStyle.Button(body, "Reset", "Restaurar padrão", ResetDefaults);
            UiKit.Place((RectTransform)resetButton.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), Vector2.zero, new Vector2(240f, 50f));
            backButton = UiCoreStyle.AccentButton(body, "Back", "Voltar", Close);
            UiKit.Place((RectTransform)backButton.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(200f, 50f));
            var controls = UiCoreStyle.Button(body, "Bindings", "Alterar controles", () => ShowBindings(true));
            UiKit.Place((RectTransform)controls.transform, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(18, 0), new Vector2(250, 50));
            BuildBindings();
            tween = UiCoreTween.Attach(window, 0.12f);
        }

        protected override void OnOpened()
        {
            transform.SetAsLastSibling();
            Sync();
            tween.In(new Vector2(0f, -18f));
            FocusDefault();
            Sfx.Play(SfxId.UiOpen, 0.5f);
        }

        public void FocusDefault()
        {
            UiCoreStyle.Select(sensitivity.slider);
        }

        protected override void OnClosed()
        {
            ShowBindings(false);
            GameSettings.Save();
            Sfx.Play(SfxId.UiClose, 0.45f);
        }

        const int rows = 8;
        RectTransform keys;
        TextMeshProUGUI keyTitle, keyHelp;
        readonly List<GameInput.Binding> visible = new List<GameInput.Binding>();
        readonly Button[] keyButtons = new Button[rows];
        readonly TextMeshProUGUI[] actions = new TextMeshProUGUI[rows];
        GameInput.Binding listening;
        CanvasGroup keyGroup;
        int page, startFrame, capturedFrame = -1;
        bool gamepad;
        public bool editingBindings => isOpen && keys != null && (keys.gameObject.activeSelf || capturedFrame == Time.frameCount);

        void BuildBindings()
        {
            keys = UiCoreStyle.Window(rect, "Bindings", "CONTROLES", new Vector2(820, 744), out var body, out keyTitle);
            keys.GetComponent<Image>().color = new Color(.09f, .105f, .125f, .965f);
            Button Add(string label, float x, float y, float w, UnityEngine.Events.UnityAction click)
            {
                var button = UiCoreStyle.Button(body, label, label, click);
                UiKit.Place((RectTransform)button.transform, Vector2.up, Vector2.up, new Vector2(x, -y), new Vector2(w, 46));
                return button;
            }
            Add("Teclado e mouse", 0, 0, 220, () => SwitchDevice(false));
            Add("Controle", 230, 0, 160, () => SwitchDevice(true));
            Add("Anterior", 474, 0, 150, () => { page--; RefreshKeys(); });
            Add("Próxima", 634, 0, 150, () => { page++; RefreshKeys(); });
            for (int i = 0; i < rows; i++)
            {
                int row = i;
                float y = 66 + i * 57;
                actions[i] = UiCoreStyle.Text(body, "Action", "", UiTheme.bodySize, UiTheme.text);
                UiKit.Place(actions[i].rectTransform, Vector2.up, Vector2.up, new Vector2(14, -y), new Vector2(340, 46));
                keyButtons[i] = Add("Tecla", 380, y, 404, () => Capture(row));
            }
            keyHelp = UiCoreStyle.Text(body, "Hint", "", UiTheme.smallSize, UiTheme.accent, TextAlignmentOptions.Center);
            UiKit.Place(keyHelp.rectTransform, Vector2.up, Vector2.up, new Vector2(0, -525), new Vector2(784, 52));
            Add("Restaurar controles", 0, 594, 300, () => { GameInput.ResetBindings(); RefreshKeys(); });
            Add("Voltar", 584, 594, 200, () => ShowBindings(false));
            keyGroup = keys.gameObject.AddComponent<CanvasGroup>();
            keys.gameObject.SetActive(false);
        }

        public void ShowBindings(bool show)
        {
            keyGroup.interactable = true;
            listening = null;
            keys.gameObject.SetActive(show);
            window.gameObject.SetActive(!show);
            if (show) SwitchDevice(false);
            else if (isOpen) FocusDefault();
        }

        void SwitchDevice(bool pad)
        {
            gamepad = pad;
            visible.Clear();
            foreach (var binding in GameInput.Bindings) if (binding.pad == pad) visible.Add(binding);
            page = 0;
            RefreshKeys();
        }

        void RefreshKeys()
        {
            keyGroup.interactable = true;
            listening = null;
            int pages = (visible.Count + rows - 1) / rows;
            page = (page + pages) % pages;
            keyTitle.text = (gamepad ? "CONTROLE" : "TECLADO E MOUSE") + "    " + (page + 1) + " / " + pages;
            keyHelp.text = "Selecione uma ação. Se a tecla já estiver em uso, as duas trocam de lugar ou a outra vai para uma tecla livre.";
            for (int i = 0; i < rows; i++)
            {
                int index = page * rows + i;
                keyButtons[i].gameObject.SetActive(index < visible.Count);
                actions[i].text = index < visible.Count ? visible[index].label : "";
                if (index < visible.Count) keyButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = visible[index].display;
            }
        }

        void Capture(int row)
        {
            RefreshKeys();
            keyGroup.interactable = false;
            listening = visible[page * rows + row];
            startFrame = Time.frameCount;
            keyButtons[row].GetComponentInChildren<TextMeshProUGUI>().text = "…";
            keyHelp.text = "Pressione " + (gamepad ? "um botão do controle" : "uma tecla ou botão do mouse") + "  ·  Esc cancela";
        }

        void Update()
        {
            if (!editingBindings || !keys.gameObject.activeSelf || Time.frameCount == startFrame) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                capturedFrame = Time.frameCount;
                if (listening != null) RefreshKeys();
                else ShowBindings(false);
                return;
            }
            if (listening == null) return;
            if (gamepad)
            {
                var pad = Gamepad.current;
                if (pad == null) return;
                foreach (var control in pad.allControls)
                {
                    if (control is ButtonControl button && button.wasPressedThisFrame && (control.parent == pad || control.parent == pad.dpad) && control != pad.dpad)
                    {
                        Accept("<Gamepad>/" + (control.parent == pad.dpad ? "dpad/" : "") + control.name);
                        return;
                    }
                }
                return;
            }
            if (keyboard != null)
                foreach (var key in keyboard.allKeys)
                    if (key.wasPressedThisFrame) { Accept("<Keyboard>/" + key.name); return; }
            var mouse = Mouse.current;
            if (mouse == null) return;
            if (mouse.leftButton.wasPressedThisFrame) Accept("<Mouse>/leftButton");
            else if (mouse.rightButton.wasPressedThisFrame) Accept("<Mouse>/rightButton");
            else if (mouse.middleButton.wasPressedThisFrame) Accept("<Mouse>/middleButton");
            else if (mouse.forwardButton.wasPressedThisFrame) Accept("<Mouse>/forwardButton");
            else if (mouse.backButton.wasPressedThisFrame) Accept("<Mouse>/backButton");
        }

        void Accept(string path)
        {
            GameInput.Rebind(listening, path);
            capturedFrame = Time.frameCount;
            RefreshKeys();
        }

        void Sync()
        {
            syncing = true;
            sensitivity.slider.SetValueWithoutNotify(GameSettings.mouseSensitivity);
            fieldOfView.slider.SetValueWithoutNotify(GameSettings.fieldOfView);
            volume.slider.SetValueWithoutNotify(GameSettings.masterVolume);
            ambience.slider.SetValueWithoutNotify(GameSettings.ambienceVolume);
            fullscreen.Set(Screen.fullScreenMode != FullScreenMode.Windowed);
            syncing = false;
            ShowSensitivity(GameSettings.mouseSensitivity);
            ShowFieldOfView(GameSettings.fieldOfView);
            ShowVolume(GameSettings.masterVolume);
            ShowAmbience(GameSettings.ambienceVolume);
            ShowPixels();
            minimap.SetValue(HudMinimap.ModeName(HudMinimap.savedMode));
        }

        void OnSensitivity(float value)
        {
            if (syncing) return;
            GameSettings.mouseSensitivity = value;
            ShowSensitivity(GameSettings.mouseSensitivity);
        }

        void OnFieldOfView(float value)
        {
            if (syncing) return;
            GameSettings.fieldOfView = value;
            ShowFieldOfView(GameSettings.fieldOfView);
        }

        void OnVolume(float value)
        {
            if (syncing) return;
            GameSettings.masterVolume = value;
            AudioListener.volume = GameSettings.masterVolume;
            ShowVolume(GameSettings.masterVolume);
        }

        void OnAmbience(float value)
        {
            if (syncing) return;
            GameSettings.ambienceVolume = value;
            ShowAmbience(GameSettings.ambienceVolume);
        }

        void OnPixelStep(int step)
        {
            int count = PresetCount();
            if (count == 0) return;
            int next = ((CurrentPreset() + step) % count + count) % count;
            PixelRenderer pixelRenderer = Game.pixels;
            if (pixelRenderer != null) pixelRenderer.SetPreset(next);
            else GameSettings.pixelPreset = next;
            ShowPixels();
        }

        void OnMinimapStep(int step)
        {
            var next = (MinimapMode)(((int)HudMinimap.savedMode + step + 3) % 3);
            HudMinimap.savedMode = next;
            if (root != null && root.hud != null && root.hud.minimap != null) root.hud.minimap.SetMode(next);
            minimap.SetValue(HudMinimap.ModeName(next));
        }

        void OnFullscreen(bool value)
        {
            if (syncing) return;
            if (value)
            {
                Resolution native = Screen.currentResolution;
                Screen.SetResolution(native.width, native.height, FullScreenMode.FullScreenWindow);
            }
            else
            {
                Screen.SetResolution(1600, 900, FullScreenMode.Windowed);
            }
        }

        void ResetDefaults()
        {
            GameSettings.mouseSensitivity = 1f;
            GameSettings.fieldOfView = 80f;
            GameSettings.masterVolume = 0.8f;
            GameSettings.ambienceVolume = 1f;
            AudioListener.volume = GameSettings.masterVolume;
            PixelRenderer pixelRenderer = Game.pixels;
            if (pixelRenderer != null) pixelRenderer.SetPreset(0);
            else GameSettings.pixelPreset = 0;
            Sync();
            Sfx.Play(SfxId.UiConfirm, 0.5f);
        }

        static int PresetCount()
        {
            PixelRenderer pixelRenderer = Game.pixels;
            if (pixelRenderer != null && pixelRenderer.presetHeights != null) return pixelRenderer.presetHeights.Length;
            return fallbackPresets.Length;
        }

        static int CurrentPreset()
        {
            PixelRenderer pixelRenderer = Game.pixels;
            if (pixelRenderer != null) return Mathf.Clamp(pixelRenderer.presetIndex, 0, Mathf.Max(0, PresetCount() - 1));
            return Mathf.Clamp(GameSettings.pixelPreset, 0, fallbackPresets.Length - 1);
        }

        void ShowPixels()
        {
            PixelRenderer pixelRenderer = Game.pixels;
            string label = pixelRenderer != null ? pixelRenderer.presetLabel : fallbackPresets[CurrentPreset()];
            pixels.SetValue(label);
        }

        void ShowSensitivity(float value) => sensitivity.valueLabel.SetText("{0:0.00}", value);

        void ShowFieldOfView(float value) => fieldOfView.valueLabel.SetText("{0:0}°", value);

        void ShowVolume(float value) => volume.valueLabel.SetText("{0:0}%", value * 100f);

        void ShowAmbience(float value) => ambience.valueLabel.SetText("{0:0}%", value * 100f);
    }
}
