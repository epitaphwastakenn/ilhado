using UnityEngine;

namespace Ilhado
{
    public static class DeadzoneGround
    {
        public const float radius = 62f;
        public const float flat = 56f;
        public const float blend = 14f;
        public const float reach = flat + blend;
        public const float craterDepth = 7.5f;
        public const float wideRadius = 140f;
        public const float wideCalm = 118f;
        public const float wideReach = 166f;
        public const float wideRelief = 5.5f;

        public static float RadiusFor(int generation) => generation >= 3 ? wideRadius : radius;

        public static float Pit(DeadzoneSet.Spot pit, float x, float z)
        {
            float angle = pit.yaw * Mathf.Deg2Rad;
            float dx = x - pit.position.x;
            float dz = z - pit.position.z;
            float localX = dx * Mathf.Cos(angle) - dz * Mathf.Sin(angle);
            float localZ = dx * Mathf.Sin(angle) + dz * Mathf.Cos(angle);
            return pit.position.y * (1f - Block(localX, localZ, 0f, 0f, pit.size.x, pit.size.z, Mathf.Max(0.1f, pit.size.y)));
        }

        public static float MinimumLevel(Biome biome) => biome == Biome.Desert ? 9f : 4.2f;

        public static float Cover(float distance) => 1f - Step(flat, reach, distance);

        public static float Relief(Biome biome, float x, float z)
        {
            switch (biome)
            {
                case Biome.Tundra: return Plant(x, z);
                case Biome.Desert: return Crater(x, z, true);
                default: return Crash(x, z);
            }
        }

        static float Crash(float x, float z)
        {
            float mound = Length(x, z + 36f);
            float wave = 0.34f * Mathf.Sin(0.13f * x + 1.1f) * Mathf.Cos(0.11f * z - 0.6f) + 0.18f * Mathf.Sin(0.23f * x - 0.31f * z);
            float axis = 2.4f * Mathf.Sin(z * 0.06f);
            float along = Step(51f, 43f, z) * Step(-13f, -5f, z);
            float side = Mathf.Abs(x - axis);
            float trench = -1.7f * (1f - Step(2.4f, 5.6f, side)) + 1.05f * Bump(side, 7.2f, 3f);
            float pit = -2.6f * (1f - Step(8.5f, 16.5f, mound));
            float engine = Length(x - 33f, z - 22f);
            float scar = -1f * (1f - Step(2.5f, 6f, engine)) + 0.6f * Bump(engine, 6.6f, 2.6f);
            return wave * Step(17f, 25f, mound) * (1f - along * (1f - Step(7f, 11f, side))) + trench * along + pit + scar;
        }

        static float Plant(float x, float z)
        {
            float wave = 0.24f * Mathf.Sin(0.12f * x + 0.4f) * Mathf.Cos(0.1f * z + 1.9f) + 0.12f * Mathf.Sin(0.27f * x + 0.21f * z);
            float pads = Mathf.Min(Block(x, z, 3f, -24f, 21f, 17f), Mathf.Min(Block(x, z, 26f, 4f, 10f, 8f), Step(15f, 21f, Length(x + 35f, z + 16f))));
            float pond = Length(x - 37f, z - 27f);
            return wave * pads - 1.5f * (1f - Step(5f, 9.5f, pond)) + 0.5f * Bump(pond, 10.6f, 2.6f);
        }

        public static float Crater(float x, float z, bool notch)
        {
            float distance = Length(x, z + 4f);
            float angle = Mathf.Atan2(x, z + 4f);
            float edge = 33f + 1.6f * Mathf.Sin(3f * angle + 0.7f) + 1.1f * Mathf.Sin(5f * angle + 2.1f);
            float wave = 0.3f * Mathf.Sin(0.1f * x + 0.9f) * Mathf.Cos(0.12f * z) + 0.15f * Mathf.Sin(0.29f * x + 0.17f * z);
            float height = wave * Step(edge, edge + 10f, distance);
            height -= craterDepth * (1f - Step(13f, edge - 1f, distance));
            float gate = z > 0f ? Bump(x, 0f, 9f) : 0f;
            height += 2.6f * Bump(distance, edge + 2.5f, 8.5f) * (1f - gate);
            if (!notch) return height;
            return Mathf.Lerp(-craterDepth, height, Block(x, z, 0f, -31f, 20f, 16f, 2.4f));
        }

        static float Block(float x, float z, float centerX, float centerZ, float halfX, float halfZ) => Block(x, z, centerX, centerZ, halfX, halfZ, 6f);

        static float Block(float x, float z, float centerX, float centerZ, float halfX, float halfZ, float fade)
        {
            float outX = Mathf.Max(0f, Mathf.Abs(x - centerX) - halfX);
            float outZ = Mathf.Max(0f, Mathf.Abs(z - centerZ) - halfZ);
            return Step(0f, fade, Mathf.Sqrt(outX * outX + outZ * outZ));
        }

        static float Length(float x, float z) => Mathf.Sqrt(x * x + z * z);

        public static float Step(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        static float Bump(float value, float middle, float width)
        {
            float t = 1f - Mathf.Abs(value - middle) / width;
            return t <= 0f ? 0f : t * t * (3f - 2f * t);
        }

        public static Color Tint(Biome biome, float x, float z, Color natural, float noise, float detail)
        {
            float distance = Length(x, z);
            float edge = distance + (noise - 0.5f) * 16f;
            float weight = 1f - Step(50f, 67f, edge);
            if (weight <= 0f) return natural;
            Color dead = biome == Biome.Tundra ? PlantTint(x, z, noise, detail) : biome == Biome.Desert ? CraterTint(x, z, noise, detail) : CrashTint(x, z, noise, detail);
            return Color.Lerp(natural, dead, weight);
        }

        public static Color WideTint(Biome biome, Color natural, float noise, float detail, float weight, float path)
        {
            Color dead;
            Color worn;
            if (biome == Biome.Tundra)
            {
                dead = Color.Lerp(new Color(0.7f, 0.72f, 0.74f), new Color(0.5f, 0.52f, 0.53f), Mathf.Clamp01(noise * 1.5f - 0.2f));
                worn = Color.Lerp(new Color(0.36f, 0.37f, 0.38f), new Color(0.44f, 0.44f, 0.44f), detail);
            }
            else if (biome == Biome.Desert)
            {
                dead = Color.Lerp(new Color(0.62f, 0.51f, 0.36f), new Color(0.4f, 0.33f, 0.26f), Mathf.Clamp01(noise * 1.5f - 0.25f));
                worn = Color.Lerp(new Color(0.34f, 0.28f, 0.22f), new Color(0.42f, 0.35f, 0.27f), detail);
            }
            else
            {
                dead = Color.Lerp(new Color(0.5f, 0.47f, 0.29f), new Color(0.31f, 0.31f, 0.21f), Mathf.Clamp01(noise * 1.5f - 0.25f));
                worn = Color.Lerp(new Color(0.27f, 0.21f, 0.16f), new Color(0.34f, 0.28f, 0.21f), detail);
            }
            dead = Color.Lerp(dead, biome == Biome.Desert ? new Color(0.23f, 0.21f, 0.15f) : new Color(0.28f, 0.33f, 0.18f), Step(0.72f, 0.88f, detail) * 0.55f);
            return Color.Lerp(Color.Lerp(natural, dead, weight), worn, path);
        }

        static Color CrashTint(float x, float z, float noise, float detail)
        {
            Color color = Color.Lerp(new Color(0.41f, 0.38f, 0.27f), new Color(0.31f, 0.29f, 0.23f), noise);
            color = Color.Lerp(color, new Color(0.52f, 0.49f, 0.3f), Step(34f, 56f, Length(x, z)) * (1f - noise * 0.6f));
            float axis = 2.4f * Mathf.Sin(z * 0.06f);
            float along = Step(54f, 44f, z) * Step(-20f, -12f, z);
            float side = Mathf.Abs(x - axis) + (detail - 0.5f) * 2.4f;
            color = Color.Lerp(color, new Color(0.23f, 0.17f, 0.13f), along * (1f - Step(4.5f, 9.5f, side)));
            float burn = Mathf.Max(1f - Step(4f, 12f, Length(x - 33f, z - 22f)), Mathf.Max(1f - Step(5f, 13f, Length(x + 25f, z - 14f)), 1f - Step(3f, 9f, Length(x - 24f, z + 2f))));
            color = Color.Lerp(color, new Color(0.13f, 0.12f, 0.11f), burn * 0.85f);
            float sick = 1f - Step(14f, 30f, Length(x, z + 36f) + (detail - 0.5f) * 9f);
            return Color.Lerp(color, new Color(0.27f, 0.36f, 0.15f), sick * 0.72f);
        }

        static Color PlantTint(float x, float z, float noise, float detail)
        {
            Color color = Color.Lerp(new Color(0.67f, 0.68f, 0.7f), new Color(0.47f, 0.48f, 0.5f), Mathf.Clamp01(noise * 1.3f - 0.1f));
            float paved = 1f - Step(0f, 5f, OutOf(x, z, 4f, -12f, 34f, 34f) + (detail - 0.5f) * 5f);
            color = Color.Lerp(color, new Color(0.34f, 0.35f, 0.37f), paved * 0.8f);
            float track = (1f - Step(3f, 6f, Mathf.Abs(x) + (detail - 0.5f) * 1.6f)) * Step(-6f, 2f, z);
            color = Color.Lerp(color, new Color(0.27f, 0.28f, 0.3f), track * 0.85f);
            float soot = 1f - Step(8f, 22f, Length(x - 12f, z + 26f) + (detail - 0.5f) * 8f);
            color = Color.Lerp(color, new Color(0.17f, 0.17f, 0.18f), soot * 0.8f);
            float sick = 1f - Step(7f, 14f, Length(x - 37f, z - 27f) + (detail - 0.5f) * 4f);
            return Color.Lerp(color, new Color(0.3f, 0.42f, 0.26f), sick * 0.8f);
        }

        static Color CraterTint(float x, float z, float noise, float detail)
        {
            float distance = Length(x, z + 4f);
            float angle = Mathf.Atan2(x, z + 4f);
            float streak = Mathf.Sin(angle * 23f) * 0.5f + Mathf.Sin(angle * 41f + 1.7f) * 0.5f;
            Color color = Color.Lerp(new Color(0.63f, 0.52f, 0.37f), new Color(0.5f, 0.42f, 0.32f), noise);
            float burnt = 1f - Step(34f, 58f, distance + streak * 9f);
            color = Color.Lerp(color, new Color(0.24f, 0.2f, 0.17f), burnt * 0.86f);
            float glass = 1f - Step(20f, 33f, distance + streak * 3f);
            color = Color.Lerp(color, Color.Lerp(new Color(0.18f, 0.29f, 0.22f), new Color(0.1f, 0.16f, 0.13f), detail), glass);
            return color;
        }

        static float OutOf(float x, float z, float centerX, float centerZ, float halfX, float halfZ)
        {
            float outX = Mathf.Max(0f, Mathf.Abs(x - centerX) - halfX);
            float outZ = Mathf.Max(0f, Mathf.Abs(z - centerZ) - halfZ);
            return Mathf.Sqrt(outX * outX + outZ * outZ);
        }
    }
}
