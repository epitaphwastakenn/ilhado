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
        MenuSlider volume;
        MenuSlider ambience;

        void BuildGame(OptionPage target)
        {
            target.Section("Câmera");
            sensitivity = target.Slider("Sensibilidade do mouse", string.Empty, new Vector2(0.1f, 5f), OnSensitivity);
            fieldOfView = target.Slider("Campo de visão", string.Empty, new Vector2(60f, 100f), OnFieldOfView);
            fieldOfView.slider.wholeNumbers = true;
            target.Section("Personagem");
            hand = target.Choice("Mão dominante", string.Empty, new[] { "Esquerda", "Direita" }, value => GameSettings.leftHanded = value == 0);
            target.Section("Tela de jogo");
            minimap = target.Choice("Minimapa", string.Empty, new[] { HudMinimap.ModeName(MinimapMode.Rotating), HudMinimap.ModeName(MinimapMode.North), HudMinimap.ModeName(MinimapMode.Off) }, OnMinimap);
        }

        void BuildSound(OptionPage target)
        {
            target.Section("Volume");
            volume = target.Slider("Geral", string.Empty, new Vector2(0f, 1f), OnVolume);
            ambience = target.Slider("Ambiente", "Vento, mar, pássaros e grilos.", new Vector2(0f, 1f), OnAmbience);
        }

        void Sync()
        {
            syncing = true;
            sensitivity.slider.SetValueWithoutNotify(GameSettings.mouseSensitivity);
            fieldOfView.slider.SetValueWithoutNotify(GameSettings.fieldOfView);
            volume.slider.SetValueWithoutNotify(GameSettings.masterVolume);
            ambience.slider.SetValueWithoutNotify(GameSettings.ambienceVolume);
            hand.Set(GameSettings.leftHanded ? 0 : 1);
            minimap.Set((int)HudMinimap.savedMode);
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
            AudioListener.volume = GameSettings.masterVolume;
            ShowValues();
        }

        void OnAmbience(float value)
        {
            if (syncing) return;
            GameSettings.ambienceVolume = value;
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
                    OnMinimap((int)MinimapMode.Rotating);
                    break;
                case SettingsPage.Video:
                    ResetVideo();
                    break;
                case SettingsPage.Sound:
                    GameSettings.masterVolume = 0.8f;
                    GameSettings.ambienceVolume = 1f;
                    AudioListener.volume = GameSettings.masterVolume;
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
