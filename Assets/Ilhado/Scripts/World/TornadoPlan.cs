using System;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct TornadoNow : INetworkSerializable, IEquatable<TornadoNow>
    {
        public double start;
        public float speed;
        public float phase;
        public Matrix4x4 first;
        public Matrix4x4 last;

        public Vector2 this[int index]
        {
            get => index < 8 ? new Vector2(first[index * 2], first[index * 2 + 1]) : new Vector2(last[index * 2 - 16], last[index * 2 - 15]);
            set
            {
                if (index < 8)
                {
                    first[index * 2] = value.x;
                    first[index * 2 + 1] = value.y;
                    return;
                }
                last[index * 2 - 16] = value.x;
                last[index * 2 - 15] = value.y;
            }
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref start);
            serializer.SerializeValue(ref speed);
            serializer.SerializeValue(ref phase);
            for (int i = 0; i < TornadoPlan.stops; i++)
            {
                Vector2 stop = this[i];
                serializer.SerializeValue(ref stop);
                this[i] = stop;
            }
        }

        public bool Equals(TornadoNow other) => start == other.start && speed == other.speed && phase == other.phase && first == other.first && last == other.last;
    }

    [NoAutoStaticsCleanup]
    public static class TornadoPlan
    {
        public const int stops = 16;
        public const float stride = 100f;
        public const float height = 270f;
        public const float dropStart = 13f;
        public const float dropSeconds = 19f;
        public const float walkStart = 22f;
        public const float ropeSeconds = 15f;
        public const float slowest = 6f;
        public const float fastest = 7.4f;

        public static float Grow(float age) => WeatherPlan.Smooth((age - dropStart) / dropSeconds);

        public static float Rope(float age, float duration) => WeatherPlan.Smooth((age - duration + 4f) / ropeSeconds);

        public static float Power(float age, float duration) => 1f - WeatherPlan.Smooth((age - duration - 7f) / 9f);

        public static float Force(float age, float duration) => WeatherPlan.Smooth((Grow(age) - 0.82f) / 0.18f) * (1f - WeatherPlan.Smooth((age - duration) / 10f));

        public static float Travel(float age, float speed)
        {
            float walked = Mathf.Max(0f, age - walkStart);
            float easing = 9f;
            return speed * (walked < easing ? walked * walked / (2f * easing) : walked - easing * 0.5f);
        }

        public static Vector2 At(TornadoNow plan, float age)
        {
            float along = Mathf.Clamp(1f + Travel(age, plan.speed) / stride, 1f, stops - 2.001f);
            int index = (int)along;
            float t = along - index;
            Vector2 a = plan[index - 1];
            Vector2 b = plan[index];
            Vector2 c = plan[index + 1];
            Vector2 d = plan[index + 2];
            return 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
        }

        public static float LongestFor(float speed) => walkStart + 4.5f + stride * (stops - 3.05f) / speed;
    }
}
