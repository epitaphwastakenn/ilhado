using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CavernSound
    {
        const float lowAir = 12f;
        const float highAir = 110f;

        public static float grove { get; private set; }
        public static float town { get; private set; }
        public static float castle { get; private set; }
        public static float throne { get; private set; }
        public static float blight { get; private set; }
        public static float loft { get; private set; }

        public static bool here => Game.worldReady && Game.terrain != null && Game.terrain.biome == Biome.Cavern;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => grove = town = castle = throne = blight = loft = 0f;

        public static void Sense(Vector3 ear)
        {
            if (!here)
            {
                ResetStatics();
                return;
            }
            grove = Share("bosque", ear, 70f);
            town = Share("vila", ear, 45f);
            throne = Share("cidadela", ear, 30f);
            castle = Mathf.Max(throne, Mathf.Max(Share("ponte", ear, 25f), Share("afundado", ear, 25f)));
            blight = Share("nadir", ear, 40f);
            loft = Mathf.InverseLerp(lowAir, highAir, ear.y - Game.terrain.seaLevel);
        }

        public static float BellAngle(Vector3 ear)
        {
            TerrainShape shape = Game.terrain.shape;
            bool found = shape.TryCavernSite("vila", out CavernSite near);
            if (shape.TryCavernSite("cidadela", out CavernSite far) && (!found || Flat(far.center, ear) < Flat(near.center, ear))) near = far;
            else if (!found) return Random.Range(0f, Mathf.PI * 2f);
            return Mathf.Atan2(near.center.x - ear.x, near.center.y - ear.z);
        }

        static float Share(string id, Vector3 ear, float fade)
        {
            if (!Game.terrain.shape.TryCavernSite(id, out CavernSite site)) return 0f;
            return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1f - (Flat(site.center, ear) - site.radius) / fade));
        }

        static float Flat(Vector2 center, Vector3 point) => new Vector2(center.x - point.x, center.y - point.z).magnitude;
    }
}
