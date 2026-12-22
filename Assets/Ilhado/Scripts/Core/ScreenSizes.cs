using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class ScreenSizes
    {
        const int smallestWidth = 960;
        const int smallestHeight = 540;
        const float settleTime = 1f;

        static readonly List<Vector2Int> sizes = new List<Vector2Int>();
        static string[] names = new string[0];
        static Vector2Int asked;
        static bool askedFullscreen;
        static float askedUntil = -1f;

        static bool waiting => Time.realtimeSinceStartup < askedUntil;
        static Vector2Int size => waiting ? asked : new Vector2Int(Screen.width, Screen.height);

        public static bool fullscreen
        {
            get => waiting ? askedFullscreen : Screen.fullScreenMode != FullScreenMode.Windowed;
            set
            {
                if (value == fullscreen) return;
                Resolution native = Screen.currentResolution;
                if (value) Request(new Vector2Int(native.width, native.height), true);
                else Request(WindowSize(native), false);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            sizes.Clear();
            names = new string[0];
            askedUntil = -1f;
        }

        public static string[] Choices()
        {
            Collect();
            return names;
        }

        public static int Read()
        {
            Collect();
            return Mathf.Max(0, sizes.IndexOf(size));
        }

        public static void Write(int index)
        {
            Collect();
            if (index >= 0 && index < sizes.Count) Request(sizes[index], fullscreen);
        }

        static void Request(Vector2Int next, bool full)
        {
            asked = next;
            askedFullscreen = full;
            askedUntil = Time.realtimeSinceStartup + settleTime;
            Screen.SetResolution(next.x, next.y, full ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        }

        static Vector2Int WindowSize(Resolution native) => native.width > 1600 && native.height > 900 ? new Vector2Int(1600, 900) : new Vector2Int(1280, 720);

        static void Collect()
        {
            Vector2Int now = size;
            if (sizes.Count > 0 && sizes.Contains(now)) return;
            sizes.Clear();
            foreach (Resolution entry in Screen.resolutions) Insert(new Vector2Int(entry.width, entry.height));
            Insert(now);
            names = new string[sizes.Count];
            for (int i = 0; i < names.Length; i++) names[i] = sizes[i].x + " x " + sizes[i].y;
        }

        static void Insert(Vector2Int entry)
        {
            bool current = entry == size;
            if (!current && (entry.x < smallestWidth || entry.y < smallestHeight) || sizes.Contains(entry)) return;
            int index = 0;
            while (index < sizes.Count && (sizes[index].x < entry.x || sizes[index].x == entry.x && sizes[index].y < entry.y)) index++;
            sizes.Insert(index, entry);
        }
    }
}
