using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class MoleHoles
    {
        public const int capacity = 4;

        static readonly int holesId = Shader.PropertyToID("_MoleHoles");
        static readonly int axesId = Shader.PropertyToID("_MoleAxes");
        static readonly int countId = Shader.PropertyToID("_MoleHoleCount");
        static readonly int heatsId = Shader.PropertyToID("_MoleHeats");
        static readonly Vector4[] holes = new Vector4[capacity];
        static readonly Vector4[] axes = new Vector4[capacity];
        static int count;
        static Vector4 heats;

        public static void Clear() => count = 0;

        public static void Warm(Vector3 center, float heat)
        {
            for (int i = 0; i < count; i++)
            {
                if ((new Vector3(holes[i].x, holes[i].y, holes[i].z) - center).sqrMagnitude > 0.01f) continue;
                heats[i] = heat;
                Shader.SetGlobalVector(heatsId, heats);
            }
        }

        public static void Add(Vector3 center, Vector3 axis, float radius, float reach)
        {
            if (count >= capacity || radius <= 0.01f) return;
            holes[count] = new Vector4(center.x, center.y, center.z, radius);
            axes[count] = new Vector4(axis.x, axis.y, axis.z, reach);
            count++;
        }

        public static void Upload()
        {
            Shader.SetGlobalVectorArray(holesId, holes);
            Shader.SetGlobalVectorArray(axesId, axes);
            heats = Vector4.zero;
            Shader.SetGlobalVector(heatsId, heats);
            Shader.SetGlobalFloat(countId, count);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            count = 0;
            Upload();
        }
    }
}
