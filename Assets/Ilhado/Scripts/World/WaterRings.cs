using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class WaterRings
    {
        const int capacity = 24;
        const float life = 2.6f;
        const float viewReach = 80f;

        static readonly int ringsId = Shader.PropertyToID("_SeaRings");
        static readonly int shapeId = Shader.PropertyToID("_SeaRingShape");
        static readonly Vector4[] rings = new Vector4[capacity];
        static int count;
        static bool still;

        public static int activeCount => count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            count = 0;
            still = false;
        }

        public static void Add(Vector3 position, float strength)
        {
            if (strength <= 0.02f || !Near(position)) return;
            int slot = count < capacity ? count++ : Oldest();
            rings[slot] = new Vector4(position.x, position.z, 0f, Mathf.Min(strength, 2f));
        }

        public static void Tick(float dt)
        {
            int kept = 0;
            for (int i = 0; i < count; i++)
            {
                Vector4 ring = rings[i];
                ring.z += dt;
                if (ring.z >= life) continue;
                rings[kept++] = ring;
            }
            count = kept;
            if (count == 0 && still) return;
            still = count == 0;
            Shader.SetGlobalVectorArray(ringsId, rings);
            Shader.SetGlobalVector(shapeId, new Vector4(count, 0f, 0f, 0f));
        }

        static int Oldest()
        {
            int best = 0;
            for (int i = 1; i < count; i++)
            {
                if (rings[i].z > rings[best].z) best = i;
            }
            return best;
        }

        static bool Near(Vector3 position)
        {
            PlayerAgent player = Game.localPlayer;
            return player == null || (player.transform.position - position).sqrMagnitude < viewReach * viewReach;
        }
    }
}
