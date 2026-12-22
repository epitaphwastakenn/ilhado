using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const float caveSoundMargin = 0.6f;

        public int CaveIndexAt(Vector3 point)
        {
            int cell = CaveCell(point.x, point.z);
            if (cell < 0 || point.y > Interpolate(surfaceHeights, point.x, point.z) + 0.3f) return -1;
            int index = caveCellOwner[cell] - 1;
            CaveLayout layout = caveLayouts[index];
            return layout.Distance(point) < caveSoundMargin && layout.Depth(point.x, point.z) > 0.2f ? index : -1;
        }
    }
}
