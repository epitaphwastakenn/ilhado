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
            get => Prefs.GetFloat("mouseSensitivity", 1f);
            set => Prefs.SetFloat("mouseSensitivity", Mathf.Clamp(value, 0.1f, 5f));
        }

        public static float fieldOfView
        {
            get => Prefs.GetFloat("fieldOfView", 80f);
            set => Prefs.SetFloat("fieldOfView", Mathf.Clamp(value, 60f, 100f));
        }

        public static int pixelPreset
        {
            get => Prefs.GetInt("pixelPreset", -1);
            set => Prefs.SetInt("pixelPreset", value);
        }

        public static float masterVolume
        {
            get => Prefs.GetFloat("masterVolume", 0.8f);
            set => Prefs.SetFloat("masterVolume", Mathf.Clamp01(value));
        }

        public static float ambienceVolume
        {
            get => sessionAmbience ?? Prefs.GetFloat("ambienceVolume", 1f);
            set => Prefs.SetFloat("ambienceVolume", Mathf.Clamp01(value));
        }

        public static float musicVolume
        {
            get => Prefs.GetFloat("musicVolume", 0.5f);
            set => Prefs.SetFloat("musicVolume", Mathf.Clamp01(value));
        }

        public static bool worldMarks
        {
            get => Prefs.GetInt("worldMarks", 1) == 1;
            set => Prefs.SetInt("worldMarks", value ? 1 : 0);
        }

        public static bool vehicleKeys
        {
            get => Prefs.GetInt("vehicleKeys", 1) == 1;
            set => Prefs.SetInt("vehicleKeys", value ? 1 : 0);
        }

        public static bool thirdPerson
        {
            get => Prefs.GetInt("thirdPerson", 0) == 1;
            set => Prefs.SetInt("thirdPerson", value ? 1 : 0);
        }

        public static bool? sessionLeftHanded { get; set; }
        public static float? sessionAmbience { get; set; }

        public static bool leftHanded
        {
            get => sessionLeftHanded ?? Prefs.GetInt("leftHanded", 0) == 1;
            set
            {
                if (sessionLeftHanded.HasValue) sessionLeftHanded = value;
                else Prefs.SetInt("leftHanded", value ? 1 : 0);
            }
        }

        public static bool? sessionSafeFlight { get; set; }

        public static bool safeFlight
        {
            get => sessionSafeFlight ?? Prefs.GetInt("safeFlight", 1) == 1;
            set
            {
                if (sessionSafeFlight.HasValue) sessionSafeFlight = value;
                else Prefs.SetInt("safeFlight", value ? 1 : 0);
            }
        }

        public static string sessionPlayerName { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            sessionPlayerName = null;
            sessionLeftHanded = null;
            sessionAmbience = null;
            sessionSafeFlight = null;
            sessionLooks = null;
        }

        public static void KeepLooksInSession() => sessionLooks = new Dictionary<string, string>();

        static string ReadLook(string key) => sessionLooks != null && sessionLooks.TryGetValue(key, out string text) ? text : Prefs.GetString(key, string.Empty);

        static void WriteLook(string key, string text)
        {
            if (sessionLooks != null) sessionLooks[key] = text;
            else Prefs.SetString(key, text);
        }

        public static string playerName
        {
            get => sessionPlayerName ?? Prefs.GetString("playerName", "Sobrevivente");
            set
            {
                string clean = Clean(value, 20, "Sobrevivente");
                if (sessionPlayerName != null) sessionPlayerName = clean;
                else Prefs.SetString("playerName", clean);
            }
        }

        public static string lastAddress
        {
            get => Prefs.GetString("lastAddress", string.Empty);
            set => Prefs.SetString("lastAddress", Clean(value, 64, "127.0.0.1"));
        }

        public static ushort lastPort
        {
            get => (ushort)Mathf.Clamp(Prefs.GetInt("lastPort", defaultPort), 1024, 65535);
            set => Prefs.SetInt("lastPort", Mathf.Clamp(value, 1024, 65535));
        }

        public static CharacterProfile profile
        {
            get
            {
                if (CharacterProfile.TryDecode(ReadLook(lookKey), out CharacterProfile saved)) return saved;
                return Prefs.HasKey(oldLookKey) ? CharacterProfile.FromLegacy(Prefs.GetInt(oldLookKey)) : CharacterProfile.Default();
            }
            set => WriteLook(lookKey, value.Sanitized().Encode());
        }

        public static bool TryGetLookPreset(int slot, out CharacterProfile preset) => CharacterProfile.TryDecode(ReadLook(presetKey + slot), out preset);

        public static void SetLookPreset(int slot, CharacterProfile preset) => WriteLook(presetKey + slot, preset.Sanitized().Encode());

        public static void Save() => Prefs.Save();

        static string Clean(string value, int maxLength, string fallback)
        {
            if (string.IsNullOrWhiteSpace(value)) return fallback;
            string trimmed = value.Trim();
            return trimmed.Length > maxLength ? trimmed.Substring(0, maxLength) : trimmed;
        }
    }
}
