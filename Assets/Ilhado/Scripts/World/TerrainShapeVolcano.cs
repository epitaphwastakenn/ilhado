using UnityEngine;

namespace Ilhado
{
    public sealed partial class TerrainShape
    {
        const float warpWidth = 26f;

        public bool TryVolcano(out Vector2 center, out float craterRadius)
        {
            center = Vector2.zero;
            craterRadius = 0f;
            for (int i = 0; i < massifs.Count; i++)
            {
                Massif massif = massifs[i];
                if (!massif.volcano) continue;
                craterRadius = massif.radius * massif.crater;
                Vector2 spot = massif.center;
                for (int k = 0; k < 14; k++) spot = Vector2.Lerp(spot, massif.center - Warp(spot), 0.7f);
                center = spot;
                return craterRadius > 5f;
            }
            return false;
        }

        Vector2 Warp(Vector2 at) => new Vector2(noise.Sample(at.x * 0.0075f + warpOffset.x + 7f, at.y * 0.0075f + warpOffset.y + 3f), noise.Sample(at.x * 0.0075f + warpOffset.y + 13f, at.y * 0.0075f + warpOffset.x + 29f)) * warpWidth;
    }
}
