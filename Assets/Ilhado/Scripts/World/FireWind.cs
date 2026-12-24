using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FireWind
    {
        static readonly int windId = Shader.PropertyToID("_FxWind");

        const float strongest = 4.5f;

        static Vector3 felt;
        static int feltFrame = -1;
        static int sentFrame = -1;

        public static Vector3 At(double time) => Weather.windShare > 0.001f ? Vector3.Lerp(Calm(time), Vector3.ClampMagnitude(Weather.wind, strongest), Weather.windShare) : Calm(time);

        static Vector3 Calm(double time)
        {
            float slow = (float)(time * 0.0061 % 1000.0);
            float fast = (float)(time * 0.11 % 1000.0);
            float angle = Mathf.PerlinNoise(slow, 3.7f) * Mathf.PI * 4f;
            float strength = 0.9f + 1.5f * Mathf.PerlinNoise(slow * 1.7f + 40f, 8.1f) + 0.7f * (Mathf.PerlinNoise(fast, 19.3f) - 0.5f);
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * Mathf.Max(0.25f, strength);
        }

        public static Vector3 now
        {
            get
            {
                if (feltFrame == Time.frameCount) return felt;
                feltFrame = Time.frameCount;
                felt = At(Clock());
                return felt;
            }
        }

        public static double Clock()
        {
            Unity.Netcode.NetworkManager network = Game.network;
            return network != null && network.IsListening ? network.ServerTime.Time : Time.timeAsDouble;
        }

        public static void Upload()
        {
            if (sentFrame == Time.frameCount) return;
            sentFrame = Time.frameCount;
            Vector3 wind = now;
            Shader.SetGlobalVector(windId, new Vector4(wind.x, 0f, wind.z, wind.magnitude));
        }
    }
}
