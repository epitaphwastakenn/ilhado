using UnityEngine;

namespace Ilhado
{
    public sealed partial class TerrainShape
    {
        public const float shaftReach = 13f;

        public float VaultRib(float x, float z)
        {
            float radius = Mathf.Sqrt(x * x + z * z);
            float turn = Mathf.Atan2(z, x) + noise.Sample(x * 0.0042f + ridgeOffset.x, z * 0.0042f + ridgeOffset.y) * 0.5f + planTurn * Mathf.Deg2Rad;
            float main = Mathf.Abs(Mathf.Cos(turn * 5.5f));
            float side = Mathf.Abs(Mathf.Cos(turn * 13f + radius * 0.004f));
            main = Mathf.Pow(main, 7f) * SmoothStep01((radius - 40f) / 120f);
            side = Mathf.Pow(side, 5f) * SmoothStep01((radius - 230f) / 130f) * 0.5f;
            return Mathf.Max(main, side);
        }

        public float CavernVault(float x, float z)
        {
            float radius = Mathf.Sqrt(x * x + z * z);
            float vault = 238f - 58f * SmoothStep01(radius / 570f);
            vault += noise.Fbm(x * 0.0066f + maskOffset.y, z * 0.0066f + maskOffset.x, 3, 0.5f, 2.2f) * 24f;
            float chip = Mathf.Abs(noise.Sample(x * 0.021f + ridgeOffset.y, z * 0.021f + ridgeOffset.x));
            vault += (chip - 0.3f) * 14f;
            vault -= VaultRib(x, z) * (17f + 9f * noise.Sample(x * 0.011f + 5f, z * 0.011f + 81f));
            vault += 20f * Closeness(castleHeart, x, z, 90f, 110f, 0f);
            vault -= 24f * Closeness(fungusHeart, x, z, 60f, 130f, 0f);
            vault += 46f * Closeness(nadirHeart, x, z, 16f, 34f, 0f);
            return seaLevel + Mathf.Max(128f, vault);
        }

        public float OpenBelow(float x, float z)
        {
            float least = float.MinValue;
            for (int i = 0; i < caverns.Count; i++)
            {
                CavernSite site = caverns[i];
                if (site.radius > 100f) continue;
                float reach = site.radius + 34f;
                float dx = x - site.center.x;
                float dz = z - site.center.y;
                if (dx * dx + dz * dz > reach * reach) continue;
                least = Mathf.Max(least, site.level + (site.id == "cidadela" ? 92f : 62f));
            }
            return least;
        }

        public bool NearStream(float x, float z, float margin)
        {
            for (int i = 0; i < streamBeds.Count; i++)
            {
                if (!streamBeds[i].Closest(x, z, margin + poolHalf, out float distance, out int index, out float t)) continue;
                float spare = i < rivers.Count && index >= rivers[i].first - 2 ? Mathf.Max(0f, rivers[i].HalfAt(index, t) - streamHalf) : 0f;
                if (distance < margin + spare) return true;
            }
            return false;
        }
    }
}
