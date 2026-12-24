using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class MoleTremor
    {
        const int capacity = 8;
        public const float reach = 70f;

        static readonly Vector4[] sources = new Vector4[capacity];
        static int count;
        static int frame = -10;

        public static bool active => count > 0 && frame >= Time.frameCount - 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            count = 0;
            frame = -10;
        }

        public static void Begin()
        {
            count = 0;
            frame = Time.frameCount;
        }

        public static void Add(Vector3 position, float strength)
        {
            if (count >= capacity || strength <= 0.001f) return;
            sources[count++] = new Vector4(position.x, position.y, position.z, strength);
        }

        public static float At(Vector3 position)
        {
            if (!active) return 0f;
            float best = 0f;
            for (int i = 0; i < count; i++)
            {
                float distance = Vector3.Distance(position, sources[i]);
                float near = 1f - Mathf.Clamp01((distance - 5f) / reach);
                best = Mathf.Max(best, sources[i].w * near * near);
            }
            return best;
        }
    }
}
