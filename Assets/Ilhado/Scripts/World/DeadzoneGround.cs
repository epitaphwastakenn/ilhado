using UnityEngine;

namespace Ilhado
{
    public static class DeadzoneGround
    {
        public const float radius = 62f;
        public const float flat = 56f;
        public const float blend = 14f;
        public const float reach = flat + blend;
        public const float wideRadius = 94f;
        public const float wideCalm = 86f;
        public const float wideReach = 122f;
        public const float wideRelief = 2.2f;
        public const float placeFlat = 13f;
        public const float placeReach = 76f;
        public const float dryReach = 60f;
        public const float minimumLevel = 4.2f;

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

        static float Block(float x, float z, float centerX, float centerZ, float halfX, float halfZ, float fade)
        {
            float outX = Mathf.Max(0f, Mathf.Abs(x - centerX) - halfX);
            float outZ = Mathf.Max(0f, Mathf.Abs(z - centerZ) - halfZ);
            return Step(0f, fade, Mathf.Sqrt(outX * outX + outZ * outZ));
        }

        public static float Step(float from, float to, float value)
        {
            float t = Mathf.Clamp01((value - from) / (to - from));
            return t * t * (3f - 2f * t);
        }

        public static Color WideTint(Biome biome, Color natural, float noise, float detail, float weight, float path)
        {
            Color dead;
            Color worn;
            float blotch = noise * 0.66f + detail * 0.34f;
            Color soil = biome == Biome.Tundra ? new Color(0.25f, 0.24f, 0.23f) : biome == Biome.Desert ? new Color(0.24f, 0.19f, 0.15f) : new Color(0.2f, 0.17f, 0.12f);
            if (biome == Biome.Tundra)
            {
                dead = Color.Lerp(new Color(0.62f, 0.64f, 0.66f), new Color(0.4f, 0.41f, 0.42f), Mathf.Clamp01(noise * 1.5f - 0.2f));
                dead = Color.Lerp(dead, new Color(0.88f, 0.91f, 0.95f), (1f - Step(0.37f, 0.45f, blotch)) * 0.88f);
                worn = Color.Lerp(new Color(0.36f, 0.37f, 0.38f), new Color(0.44f, 0.44f, 0.44f), detail);
            }
            else if (biome == Biome.Cavern)
            {
                dead = Color.Lerp(new Color(0.27f, 0.2f, 0.25f), new Color(0.18f, 0.14f, 0.19f), Mathf.Clamp01(noise * 1.5f - 0.25f));
                dead = Color.Lerp(dead, new Color(0.5f, 0.08f, 0.14f), Step(0.63f, 0.75f, blotch) * 0.8f);
                worn = Color.Lerp(new Color(0.31f, 0.27f, 0.32f), new Color(0.39f, 0.34f, 0.39f), detail);
                return Color.Lerp(Color.Lerp(natural, dead, weight), worn, path);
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
            dead = Color.Lerp(dead, soil, Step(0.55f, 0.64f, blotch) * 0.72f);
            return Color.Lerp(Color.Lerp(natural, dead, weight), worn, path);
        }
    }
}
