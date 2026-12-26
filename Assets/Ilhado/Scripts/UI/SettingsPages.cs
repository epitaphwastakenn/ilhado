using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public partial class SettingsScreen
    {
        MenuSlider sensitivity;
        MenuSlider fieldOfView;
        MenuChoice hand;
        MenuChoice minimap;
        MenuChoice worldMarks;
        MenuToggle safeFlight;
        MenuChoice vehicleKeys;
        MenuSlider volume;
        MenuSlider ambience;
        MenuSlider music;

        void BuildGame(OptionPage target)
        {
            target.Section("Câmera");
            sensitivity = target.Slider("Sensibilidade do mouse", string.Empty, new Vector2(0.1f, 5f), OnSensitivity);
            fieldOfView = target.Slider("Campo de visão", string.Empty, new Vector2(60f, 100f), OnFieldOfView);
            fieldOfView.slider.wholeNumbers = true;
            target.Section("Personagem");
            hand = target.Choice("Mão dominante", string.Empty, new[] { "Esquerda", "Direita" }, value => GameSettings.leftHanded = value == 0);
            target.Section("Veículos");
            safeFlight = target.Toggle("Pilotagem segura", "O avião desvia do chão sozinho e ajuda no pouso. Desligada, dá para mergulhar em cima de um alvo. No ar também dá para trocar: a tecla aparece na lista do veículo.", value => GameSettings.safeFlight = value);
            vehicleKeys = target.Choice("Mostrar teclas do veículo", string.Empty, new[] { "Não", "Sim" }, value => GameSettings.vehicleKeys = value == 1);
            target.Section("Tela de jogo");
            minimap = target.Choice("Minimapa", string.Empty, new[] { HudMinimap.ModeName(MinimapMode.Rotating), HudMinimap.ModeName(MinimapMode.North), HudMinimap.ModeName(MinimapMode.Off) }, OnMinimap);
            worldMarks = target.Choice("Marcações no cenário", string.Empty, new[] { "Não", "Sim" }, value => GameSettings.worldMarks = value == 1);
        }

        void BuildSound(OptionPage target)
        {
            target.Section("Volume");
            volume = target.Slider("Geral", string.Empty, new Vector2(0f, 1f), OnVolume);
            ambience = target.Slider("Ambiente", "Vento, mar, pássaros e grilos.", new Vector2(0f, 1f), OnAmbience);
            music = target.Slider("Música", "A música do menu inicial.", new Vector2(0f, 1f), OnMusic);
        }

        void Sync()
        {
            syncing = true;
            sensitivity.slider.SetValueWithoutNotify(GameSettings.mouseSensitivity);
            fieldOfView.slider.SetValueWithoutNotify(GameSettings.fieldOfView);
            volume.slider.SetValueWithoutNotify(GameSettings.masterVolume);
            ambience.slider.SetValueWithoutNotify(GameSettings.ambienceVolume);
            music.slider.SetValueWithoutNotify(GameSettings.musicVolume);
            hand.Set(GameSettings.leftHanded ? 0 : 1);
            minimap.Set((int)HudMinimap.savedMode);
            worldMarks.Set(GameSettings.worldMarks ? 1 : 0);
            safeFlight.Set(GameSettings.safeFlight);
            vehicleKeys.Set(GameSettings.vehicleKeys ? 1 : 0);
            syncing = false;
            ShowValues();
            SyncVideo();
        }

        void ShowValues()
        {
            sensitivity.SetValueText(GameSettings.mouseSensitivity.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ','));
            fieldOfView.valueLabel.SetText("{0:0}°", GameSettings.fieldOfView);
            volume.valueLabel.SetText("{0:0}%", GameSettings.masterVolume * 100f);
            ambience.valueLabel.SetText("{0:0}%", GameSettings.ambienceVolume * 100f);
            music.valueLabel.SetText("{0:0}%", GameSettings.musicVolume * 100f);
        }

        void OnSensitivity(float value)
        {
            if (syncing) return;
            GameSettings.mouseSensitivity = value;
            ShowValues();
        }

        void OnFieldOfView(float value)
        {
            if (syncing) return;
            GameSettings.fieldOfView = value;
            ShowValues();
        }

        void OnMinimap(int value)
        {
            var mode = (MinimapMode)value;
            HudMinimap.savedMode = mode;
            if (root != null && root.hud != null && root.hud.minimap != null) root.hud.minimap.SetMode(mode);
        }

        void OnVolume(float value)
        {
            if (syncing) return;
            GameSettings.masterVolume = value;
            AudioListener.volume = GameSettings.masterVolume * EarVeil.gain;
            ShowValues();
        }

        void OnAmbience(float value)
        {
            if (syncing) return;
            GameSettings.ambienceVolume = value;
            ShowValues();
        }

        void OnMusic(float value)
        {
            if (syncing) return;
            GameSettings.musicVolume = value;
            ShowValues();
        }

        void ResetPage()
        {
            switch (page)
            {
                case SettingsPage.Game:
                    GameSettings.mouseSensitivity = 1f;
                    GameSettings.fieldOfView = 80f;
                    GameSettings.leftHanded = false;
                    GameSettings.vehicleKeys = true;
                    GameSettings.worldMarks = true;
                    OnMinimap((int)MinimapMode.Rotating);
                    break;
                case SettingsPage.Video:
                    ResetVideo();
                    break;
                case SettingsPage.Sound:
                    GameSettings.masterVolume = 0.8f;
                    GameSettings.ambienceVolume = 1f;
                    GameSettings.musicVolume = 0.5f;
                    AudioListener.volume = GameSettings.masterVolume * EarVeil.gain;
                    break;
                default:
                    GameInput.ResetBindings(page == SettingsPage.Pad);
                    keys.Refresh();
                    break;
            }
            Sync();
        }
    }
}
