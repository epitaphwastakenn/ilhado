using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class Prefs
    {
        static Dictionary<string, object> session = Begin();

        public static bool inSession => session != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => session = Begin();

        static Dictionary<string, object> Begin() => Array.IndexOf(Environment.GetCommandLineArgs(), "-autopilot") >= 0 ? new Dictionary<string, object>() : null;

        static T Kept<T>(string key, T fallback) => session.TryGetValue(key, out object value) && value is T kept ? kept : fallback;

        public static bool HasKey(string key) => session != null ? session.ContainsKey(key) : PlayerPrefs.HasKey(key);

        public static int GetInt(string key, int fallback = 0) => session != null ? Kept(key, fallback) : PlayerPrefs.GetInt(key, fallback);

        public static float GetFloat(string key, float fallback = 0f) => session != null ? Kept(key, fallback) : PlayerPrefs.GetFloat(key, fallback);

        public static string GetString(string key, string fallback = "") => session != null ? Kept(key, fallback) : PlayerPrefs.GetString(key, fallback);

        public static void SetInt(string key, int value)
        {
            if (session != null) session[key] = value;
            else PlayerPrefs.SetInt(key, value);
        }

        public static void SetFloat(string key, float value)
        {
            if (session != null) session[key] = value;
            else PlayerPrefs.SetFloat(key, value);
        }

        public static void SetString(string key, string value)
        {
            if (session != null) session[key] = value;
            else PlayerPrefs.SetString(key, value);
        }

        public static void DeleteKey(string key)
        {
            if (session != null) session.Remove(key);
            else PlayerPrefs.DeleteKey(key);
        }

        public static void Save()
        {
            if (session == null) PlayerPrefs.Save();
        }
    }
}
