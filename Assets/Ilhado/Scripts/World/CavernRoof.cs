using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CavernRoof
    {
        const int limit = 4;

        static readonly int holesId = Shader.PropertyToID("_CavernHoles");
        static readonly int heatId = Shader.PropertyToID("_CavernHoleHeat");
        static readonly int countId = Shader.PropertyToID("_CavernHoleCount");

        static readonly int[] keys = new int[limit];
        static readonly int[] frames = new int[limit];
        static readonly Vector4[] places = new Vector4[limit];
        static readonly Vector4[] heats = new Vector4[limit];
        static bool shown;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            shown = false;
            for (int i = 0; i < limit; i++) frames[i] = -100;
            Shader.SetGlobalVector(countId, Vector4.zero);
        }

        public static void Mark(int key, Vector3 center, float radius, float heat, float cracks)
        {
            int slot = -1;
            for (int i = 0; i < limit; i++)
            {
                if (keys[i] == key && frames[i] > Time.frameCount - 3) slot = i;
            }
            for (int i = 0; i < limit && slot < 0; i++) if (frames[i] < Time.frameCount - 2) slot = i;
            if (slot < 0) return;
            keys[slot] = key;
            frames[slot] = Time.frameCount;
            places[slot] = new Vector4(center.x, center.y, center.z, radius);
            heats[slot] = new Vector4(heat, cracks, 0f, 0f);
        }

        public static void Push()
        {
            int count = 0;
            for (int i = 0; i < limit; i++)
            {
                bool alive = frames[i] >= Time.frameCount - 2;
                if (alive) count = i + 1;
                else
                {
                    places[i].w = 0f;
                    heats[i] = Vector4.zero;
                }
            }
            if (count == 0 && !shown) return;
            shown = count > 0;
            Shader.SetGlobalVectorArray(holesId, places);
            Shader.SetGlobalVectorArray(heatId, heats);
            Shader.SetGlobalVector(countId, new Vector4(count, 0f, 0f, 0f));
        }

        static float Smooth(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        public static void Burn(OrbitalData strike, float age)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null) return;
            var center = new Vector3(strike.target.x, terrain.CeilingAt(strike.target.x, strike.target.z), strike.target.z);
            float open = 3.6f * Smooth(OrbitalPlan.ignite - 0.15f, OrbitalPlan.ignite + 0.3f, age) + OrbitalPlan.SpiralRadius(age) * 1.05f;
            float healed = 1f - Smooth(OrbitalPlan.endTime - 18f, OrbitalPlan.endTime - 2f, age);
            float glow = Smooth(OrbitalPlan.ignite - 3.4f, OrbitalPlan.ignite, age) * 0.75f;
            float heat = age < OrbitalPlan.ignite ? glow : Mathf.Max(0.12f * healed, 1.15f * Mathf.Exp(-Mathf.Max(0f, age - OrbitalPlan.stop) / 15f));
            Mark(strike.seed, center, age < OrbitalPlan.ignite - 0.15f ? 0f : open * healed, heat, age < OrbitalPlan.ignite ? 9f : 3f);
        }
    }
}
