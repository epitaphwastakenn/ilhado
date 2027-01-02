using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class SeaPulse
    {
        const int capacity = 8;
        const float speed = 7.5f;
        const float wavelength = 9f;
        const float life = 7f;

        struct Pulse
        {
            public Vector2 center;
            public float height;
            public float born;
        }

        static readonly Pulse[] pulses = new Pulse[capacity];
        static int next;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            next = 0;
            System.Array.Clear(pulses, 0, capacity);
        }

        public static void Add(Vector3 position, float height)
        {
            pulses[next] = new Pulse { center = new Vector2(position.x, position.z), height = height, born = Time.time };
            next = (next + 1) % capacity;
        }

        public static float HeightAt(float x, float z)
        {
            float sum = 0f;
            for (int i = 0; i < capacity; i++)
            {
                Pulse pulse = pulses[i];
                if (pulse.height <= 0f) continue;
                float age = Time.time - pulse.born;
                if (age >= life) continue;
                float front = age * speed;
                float gap = (new Vector2(x, z) - pulse.center).magnitude - front;
                if (gap > 0f || gap < -wavelength * 2f) continue;
                float envelope = Mathf.Sin(Mathf.PI * -gap / (wavelength * 2f));
                sum += Mathf.Sin(-gap * Mathf.PI * 2f / wavelength) * envelope * pulse.height * (1f - age / life) * 14f / (14f + front * 0.6f);
            }
            return sum;
        }
    }
}
