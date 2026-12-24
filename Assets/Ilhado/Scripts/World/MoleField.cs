using UnityEngine;

namespace Ilhado
{
    public sealed class MoleField
    {
        const float unknown = float.MaxValue;
        const float deep = 40f;

        public readonly CaveLayout layout;
        readonly TerrainGenerator terrain;
        readonly CaveColumn column;
        readonly float[] gaps;
        readonly float[] levels;
        readonly float[] tops;
        readonly int width;
        readonly int depth;

        public MoleField(TerrainGenerator terrain, CaveLayout layout)
        {
            this.terrain = terrain;
            this.layout = layout;
            column = new CaveColumn(layout.capacity);
            width = Mathf.CeilToInt(layout.maxX - layout.minX) + 2;
            depth = Mathf.CeilToInt(layout.maxZ - layout.minZ) + 2;
            gaps = new float[width * depth];
            levels = new float[width * depth];
            tops = new float[width * depth];
            for (int i = 0; i < gaps.Length; i++) gaps[i] = unknown;
        }

        int Cell(int i, int k)
        {
            int index = k * width + i;
            if (gaps[index] != unknown) return index;
            float x = layout.minX + i;
            float z = layout.minZ + k;
            layout.Column(x, z, column);
            tops[index] = terrain.SurfaceHeight(x, z);
            if (column.count == 0)
            {
                gaps[index] = deep;
                levels[index] = float.NaN;
                return index;
            }
            float level = Mathf.Max(layout.Floor(column, x, z), terrain.seaLevel + 1.5f);
            levels[index] = level;
            gaps[index] = layout.Distance(column, x, level + MoleRig.radius, z);
            return index;
        }

        public float Gap(float x, float z)
        {
            float fx = x - layout.minX;
            float fz = z - layout.minZ;
            if (!(fx >= 0f) || !(fz >= 0f) || fx >= width - 1 || fz >= depth - 1) return deep;
            int i = (int)fx;
            int k = (int)fz;
            fx -= i;
            fz -= k;
            float near = Mathf.Lerp(gaps[Cell(i, k)], gaps[Cell(i + 1, k)], fx);
            float far = Mathf.Lerp(gaps[Cell(i, k + 1)], gaps[Cell(i + 1, k + 1)], fx);
            return Mathf.Lerp(near, far, fz);
        }

        public float Cover(float x, float z, float height)
        {
            int i = Mathf.RoundToInt(x - layout.minX);
            int k = Mathf.RoundToInt(z - layout.minZ);
            if (i < 0 || k < 0 || i >= width || k >= depth) return terrain.SurfaceHeight(x, z) - height;
            return tops[Cell(i, k)] - height;
        }

        public Vector2 Outward(float x, float z)
        {
            const float reach = 0.9f;
            var slope = new Vector2(Gap(x + reach, z) - Gap(x - reach, z), Gap(x, z + reach) - Gap(x, z - reach));
            return slope.sqrMagnitude > 0.0001f ? slope.normalized : Vector2.zero;
        }
    }
}
