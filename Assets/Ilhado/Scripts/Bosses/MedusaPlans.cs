using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct MedusaDance : INetworkSerializable, IEquatable<MedusaDance>
    {
        public double start;
        public Vector3 center;
        public float turn;
        public float way;
        public float seconds;
        public float flip;
        public byte arms;
        public byte seed;

        public bool isSet => arms > 0;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref start);
            serializer.SerializeValue(ref center);
            serializer.SerializeValue(ref turn);
            serializer.SerializeValue(ref way);
            serializer.SerializeValue(ref seconds);
            serializer.SerializeValue(ref flip);
            serializer.SerializeValue(ref arms);
            serializer.SerializeValue(ref seed);
        }

        public bool Equals(MedusaDance other) => start == other.start && arms == other.arms && seed == other.seed;
    }

    public struct MedusaTide : INetworkSerializable, IEquatable<MedusaTide>
    {
        public double warn;
        public double pulse;
        public double strike;
        public Vector3 center;
        public float radius;
        public bool air;
        public byte serial;

        public bool isSet => serial > 0;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref warn);
            serializer.SerializeValue(ref pulse);
            serializer.SerializeValue(ref strike);
            serializer.SerializeValue(ref center);
            serializer.SerializeValue(ref radius);
            serializer.SerializeValue(ref air);
            serializer.SerializeValue(ref serial);
        }

        public bool Equals(MedusaTide other) => serial == other.serial && pulse == other.pulse;
    }

    public struct MedusaChoir : INetworkSerializable, IEquatable<MedusaChoir>
    {
        public double start;
        public double gather;
        public double blast;
        public Vector3 center;
        public float angle;
        public float way;
        public float radius;
        public float range;
        public byte broken;
        public byte serial;

        public bool isSet => serial > 0;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref start);
            serializer.SerializeValue(ref gather);
            serializer.SerializeValue(ref blast);
            serializer.SerializeValue(ref center);
            serializer.SerializeValue(ref angle);
            serializer.SerializeValue(ref way);
            serializer.SerializeValue(ref radius);
            serializer.SerializeValue(ref range);
            serializer.SerializeValue(ref broken);
            serializer.SerializeValue(ref serial);
        }

        public bool Equals(MedusaChoir other) => serial == other.serial && broken == other.broken && blast == other.blast;

        public Vector3 Spot(double now)
        {
            float total = Mathf.Max(0.1f, (float)(gather - start));
            float t = Mathf.Clamp01((float)(now - start) / total);
            float turned = angle + way * 560f * MedusaShape.Ease(0f, 1f, t);
            float away = radius * (1f - 0.42f * Mathf.Sin(t * Mathf.PI * 3f) * Mathf.Sin(t * Mathf.PI));
            float radians = turned * Mathf.Deg2Rad;
            return center + new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians)) * away;
        }
    }

    public sealed class MedusaCarousel
    {
        public const float hub = 6.2f;
        public const float reach = 27f;
        public const float thick = 0.5f;
        public const float archTop = 5.2f;
        public const float archHalf = 4.7f;
        public const float bed = 0.44f;
        const int samples = 220;
        const float speed = 25f;

        readonly float[] turned = new float[samples];
        MedusaDance plan;
        float step;

        public void Load(MedusaDance next)
        {
            if (next.Equals(plan)) return;
            plan = next;
            step = Mathf.Max(0.1f, plan.seconds) / (samples - 1);
            float sum = 0f;
            for (int i = 0; i < samples; i++)
            {
                turned[i] = sum;
                float at = (i + 0.5f) * step;
                float pace = MedusaShape.Ease(0f, 1f, at) * (1f - MedusaShape.Ease(plan.seconds - 0.7f, plan.seconds, at));
                if (plan.flip > 0f) pace *= 1f - 2f * MedusaShape.Ease(plan.flip - 0.65f, plan.flip + 0.65f, at);
                sum += pace * step;
            }
        }

        public float Turned(float elapsed)
        {
            if (elapsed <= 0f || step <= 0f) return 0f;
            float x = Mathf.Min(elapsed / step, samples - 1.001f);
            int i = (int)x;
            return Mathf.Lerp(turned[i], turned[i + 1], x - i) * plan.way * speed;
        }

        public float Heading(float elapsed)
        {
            if (plan.flip > 0f && elapsed > plan.flip) return -plan.way;
            return plan.way;
        }

        public float Angle(int arm, float elapsed) => plan.turn + arm * 360f / Mathf.Max(1, plan.arms) + Turned(elapsed);

        public float Gap(int arm, float elapsed)
        {
            float phase = arm * 2.4f + plan.seed * 0.37f;
            return Mathf.Lerp(hub + archHalf * 0.75f, reach - archHalf * 0.9f, 0.5f + 0.5f * Mathf.Sin(phase + Mathf.Max(0f, elapsed) * 0.42f));
        }

        public static float Arch(float radius, float gap)
        {
            float d = Mathf.Abs(radius - gap);
            if (d >= archHalf) return 0f;
            float c = Mathf.Cos(d / archHalf * Mathf.PI * 0.5f);
            return archTop * c * c;
        }

        public bool Touches(Vector3 feet, float ground, float elapsed, float slack)
        {
            Vector3 offset = feet - plan.center;
            float radius = Mathf.Sqrt(offset.x * offset.x + offset.z * offset.z);
            if (radius < hub - 0.5f || radius > reach) return false;
            float bearing = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
            for (int i = 0; i < plan.arms; i++)
            {
                float apart = Mathf.DeltaAngle(Angle(i, elapsed), bearing);
                if (Mathf.Abs(apart) > 60f) continue;
                float aside = Mathf.Abs(Mathf.Sin(apart * Mathf.Deg2Rad)) * radius;
                if (aside > thick + 0.35f - slack) continue;
                float middle = ground + bed + Arch(radius, Gap(i, elapsed));
                if (feet.y + 1.75f < middle - thick + slack || feet.y > middle + thick - slack) continue;
                return true;
            }
            return false;
        }
    }
}
