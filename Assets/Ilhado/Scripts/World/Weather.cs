using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum WeatherKind : byte
    {
        Clear,
        Rain,
        Storm,
        Snow,
        Blizzard,
        Sandstorm,
        Heat,
        Fog,
        Tornado,
        Eruption
    }

    [NoAutoStaticsCleanup]
    public static class Weather
    {
        public static WeatherKind kind;
        public static float intensity01;
        public static float visionScale = 1f;
        public static float noiseScale = 1f;
        public static float fireSpreadScale = 1f;
        public static float gripScale = 1f;
        public static float flightShake;
        public static float gloom;
        public static float growthScale = 1f;
        public static float strideScale = 1f;
        public static float exposure01 = 1f;
        public static Vector3 wind;
        public static float windShare;

        public static bool isRaining => (kind == WeatherKind.Rain || kind == WeatherKind.Storm) && intensity01 > 0.2f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            kind = WeatherKind.Clear;
            intensity01 = 0f;
            visionScale = 1f;
            noiseScale = 1f;
            fireSpreadScale = 1f;
            gripScale = 1f;
            flightShake = 0f;
            gloom = 0f;
            growthScale = 1f;
            strideScale = 1f;
            exposure01 = 1f;
            wind = Vector3.zero;
            windShare = 0f;
        }
    }
}
