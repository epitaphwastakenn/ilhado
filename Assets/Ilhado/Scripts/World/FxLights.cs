using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FxLights
    {
        const int limit = 8;
        const int capacity = 48;

        static readonly int positionsId = Shader.PropertyToID("_FxLightPositions");
        static readonly int colorsId = Shader.PropertyToID("_FxLightColors");
        static readonly int countId = Shader.PropertyToID("_FxLightCount");
        static readonly Vector4[] pendingPositions = new Vector4[capacity];
        static readonly Vector4[] pendingColors = new Vector4[capacity];
        static readonly float[] weights = new float[capacity];
        static readonly Vector4[] positions = new Vector4[limit];
        static readonly Vector4[] colors = new Vector4[limit];
        static int pending;
        static int frame = -1;
        static bool dirty;

        public static void Submit(Vector3 position, float range, Color color, float strength)
        {
            if (strength <= 0.001f || range <= 0.01f) return;
            if (frame != Time.frameCount)
            {
                frame = Time.frameCount;
                pending = 0;
            }
            if (pending >= capacity) return;
            Vector3 eye = Eye(position);
            Color linear = color.linear * strength;
            pendingPositions[pending] = new Vector4(position.x, position.y, position.z, 1f / (range * range));
            pendingColors[pending] = new Vector4(linear.r, linear.g, linear.b, 1f);
            weights[pending] = strength * range / (8f + (position - eye).sqrMagnitude);
            pending++;
        }

        static Vector3 Eye(Vector3 fallback)
        {
            PlayerAgent player = Game.localPlayer;
            return player != null && player.cameraRig != null && player.cameraRig.worldCamera != null ? player.cameraRig.worldCamera.transform.position : fallback;
        }

        public static void Upload()
        {
            int available = frame == Time.frameCount ? pending : 0;
            if (available == 0 && !dirty) return;
            int count = Mathf.Min(limit, available);
            for (int k = 0; k < count; k++)
            {
                int best = k;
                for (int i = k + 1; i < available; i++)
                {
                    if (weights[i] > weights[best]) best = i;
                }
                if (best != k)
                {
                    (weights[k], weights[best]) = (weights[best], weights[k]);
                    (pendingPositions[k], pendingPositions[best]) = (pendingPositions[best], pendingPositions[k]);
                    (pendingColors[k], pendingColors[best]) = (pendingColors[best], pendingColors[k]);
                }
                positions[k] = pendingPositions[k];
                colors[k] = pendingColors[k];
            }
            Shader.SetGlobalVectorArray(positionsId, positions);
            Shader.SetGlobalVectorArray(colorsId, colors);
            Shader.SetGlobalFloat(countId, count);
            dirty = count > 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pending = 0;
            frame = -1;
            dirty = false;
        }
    }
}
