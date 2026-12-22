using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class GameSettings
    {
        public const ushort defaultPort = 7777;
        public const int lookPresetCount = 3;
        const string lookKey = "characterLook";
        const string oldLookKey = "characterProfile";
        const string presetKey = "characterPreset";
        static Dictionary<string, string> sessionLooks;

        public static float mouseSensitivity
        {
            get => PlayerPrefs.GetFloat("mouseSensitivity", 1f);
            set => PlayerPrefs.SetFloat("mouseSensitivity", Mathf.Clamp(value, 0.1f, 5f));
        }

        public static float fieldOfView
        {
            get => PlayerPrefs.GetFloat("fieldOfView", 80f);
            set => PlayerPrefs.SetFloat("fieldOfView", Mathf.Clamp(value, 60f, 100f));
        }

        public static int pixelPreset
        {
            get => PlayerPrefs.GetInt("pixelPreset", -1);
            set => PlayerPrefs.SetInt("pixelPreset", value);
        }

        public static float masterVolume
        {
            get => PlayerPrefs.GetFloat("masterVolume", 0.8f);
            set => PlayerPrefs.SetFloat("masterVolume", Mathf.Clamp01(value));
        }

        public static float ambienceVolume
        {
            get => PlayerPrefs.GetFloat("ambienceVolume", 1f);
            set => PlayerPrefs.SetFloat("ambienceVolume", Mathf.Clamp01(value));
        }

        public static bool thirdPerson
        {
            get => PlayerPrefs.GetInt("thirdPerson", 0) == 1;
            set => PlayerPrefs.SetInt("thirdPerson", value ? 1 : 0);
        }

        public static bool? sessionLeftHanded { get; set; }

        public static bool leftHanded
        {
            get => sessionLeftHanded ?? PlayerPrefs.GetInt("leftHanded", 0) == 1;
            set
            {
                if (sessionLeftHanded.HasValue) sessionLeftHanded = value;
                else PlayerPrefs.SetInt("leftHanded", value ? 1 : 0);
            }
        }

        public static string sessionPlayerName { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            sessionPlayerName = null;
            sessionLeftHanded = null;
            sessionLooks = null;
        }

        public static void KeepLooksInSession() => sessionLooks = new Dictionary<string, string>();

        static string ReadLook(string key) => sessionLooks != null && sessionLooks.TryGetValue(key, out string text) ? text : PlayerPrefs.GetString(key, string.Empty);

        static void WriteLook(string key, string text)
        {
            if (sessionLooks != null) sessionLooks[key] = text;
            else PlayerPrefs.SetString(key, text);
        }

        public static string playerName
        {
            get => sessionPlayerName ?? PlayerPrefs.GetString("playerName", "Sobrevivente");
            set => PlayerPrefs.SetString("playerName", Clean(value, 20, "Sobrevivente"));
        }

        public static string lastAddress
        {
            get => PlayerPrefs.GetString("lastAddress", string.Empty);
            set => PlayerPrefs.SetString("lastAddress", Clean(value, 64, "127.0.0.1"));
        }

        public static ushort lastPort
        {
            get => (ushort)Mathf.Clamp(PlayerPrefs.GetInt("lastPort", defaultPort), 1024, 65535);
            set => PlayerPrefs.SetInt("lastPort", Mathf.Clamp(value, 1024, 65535));
        }

        public static CharacterProfile profile
        {
            get
            {
                if (CharacterProfile.TryDecode(ReadLook(lookKey), out CharacterProfile saved)) return saved;
                return PlayerPrefs.HasKey(oldLookKey) ? CharacterProfile.FromLegacy(PlayerPrefs.GetInt(oldLookKey)) : CharacterProfile.Default();
            }
            set => WriteLook(lookKey, value.Sanitized().Encode());
        }

        public static bool TryGetLookPreset(int slot, out CharacterProfile preset) => CharacterProfile.TryDecode(ReadLook(presetKey + slot), out preset);

        public static void SetLookPreset(int slot, CharacterProfile preset) => WriteLook(presetKey + slot, preset.Sanitized().Encode());

        public static void Save() => PlayerPrefs.Save();

        static string Clean(string value, int maxLength, string fallback)
        {
            if (string.IsNullOrWhiteSpace(value)) return fallback;
            string trimmed = value.Trim();
            return trimmed.Length > maxLength ? trimmed.Substring(0, maxLength) : trimmed;
        }
    }
}
