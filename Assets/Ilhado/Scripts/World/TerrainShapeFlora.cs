using UnityEngine;

namespace Ilhado
{
    public sealed partial class TerrainShape
    {
        public float CavernWallAt(float x, float z)
        {
            if (biome != Biome.Cavern) return 0f;
            float radius = Mathf.Sqrt(x * x + z * z);
            if (radius > wallStart + 58f) return 1f;
            return radius > wallStart - wallReach - 30f ? SmoothStep01((radius - wallStart - Bulge(x, z)) / 22f) : 0f;
        }
    }
}
