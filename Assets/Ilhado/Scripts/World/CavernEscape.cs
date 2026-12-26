using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Ilhado
{
    public static class CavernEscape
    {
        const float step = 1.5f;
        const int side = 808;
        const float origin = -side * step * 0.5f;
        const float reach = 603f;
        const float inner = 470f;
        const float outer = 560f;
        const float climb = 1.65f;
        const int most = 6;
        const float rise = 3.2f;

        static readonly int[] stepX = { 1, -1, 0, 0 };
        static readonly int[] stepZ = { 0, 0, 1, -1 };

        public static void Find(CavernGround ground, StoneKit[] crags, List<CavernDraft> escapes)
        {
            escapes.Clear();
            if (!ground.shape.TryCavernSite("vila", out CavernSite town)) return;
            var heights = new float[side * side];
            var home = new bool[side * side];
            Parallel.For(0, side, j =>
            {
                float z = origin + (j + 0.5f) * step;
                for (int i = 0; i < side; i++)
                {
                    float x = origin + (i + 0.5f) * step;
                    heights[j * side + i] = x * x + z * z > reach * reach ? float.MaxValue : Mathf.Max(ground.height(x, z), -0.6f);
                }
            });
            for (int k = 0; k < crags.Length; k++) Cover(crags[k], heights);
            var queue = new Queue<int>();
            int start = CellAt(town.center.y) * side + CellAt(town.center.x);
            home[start] = true;
            queue.Enqueue(start);
            Spread(heights, home, queue);
            IReadOnlyList<CavernDraft> drafts = ground.shape.cavernDrafts;
            for (int i = 0; i < drafts.Count; i++) Open(CellAt(drafts[i].center.y) * side + CellAt(drafts[i].center.x), heights, home, queue);
            var seen = new bool[side * side];
            var pocket = new List<int>();
            while (escapes.Count < most && Largest(heights, home, seen, queue, pocket) && Lead(heights, home, pocket, out int foot, out float top))
            {
                float x = origin + (foot % side + 0.5f) * step;
                float z = origin + (foot / side + 0.5f) * step;
                escapes.Add(new CavernDraft { center = new Vector2(x, z), radius = 2.8f, top = top + rise });
                Open(foot, heights, home, queue);
            }
        }

        static int CellAt(float value) => Mathf.Clamp(Mathf.FloorToInt((value - origin) / step), 1, side - 2);

        static void Open(int cell, float[] heights, bool[] home, Queue<int> queue)
        {
            if (home[cell] || heights[cell] == float.MaxValue) return;
            home[cell] = true;
            queue.Enqueue(cell);
            Spread(heights, home, queue);
        }

        static void Spread(float[] heights, bool[] home, Queue<int> queue)
        {
            while (queue.Count > 0)
            {
                int cell = queue.Dequeue();
                int i = cell % side;
                int j = cell / side;
                for (int k = 0; k < 4; k++)
                {
                    int ni = i + stepX[k];
                    int nj = j + stepZ[k];
                    if (ni < 0 || nj < 0 || ni >= side || nj >= side) continue;
                    int next = nj * side + ni;
                    if (home[next] || heights[next] == float.MaxValue || heights[cell] - heights[next] > climb) continue;
                    home[next] = true;
                    queue.Enqueue(next);
                }
            }
        }

        static bool Largest(float[] heights, bool[] home, bool[] seen, Queue<int> queue, List<int> pocket)
        {
            System.Array.Clear(seen, 0, seen.Length);
            pocket.Clear();
            var group = new List<int>();
            for (int first = 0; first < home.Length; first++)
            {
                if (home[first] || seen[first] || heights[first] == float.MaxValue) continue;
                group.Clear();
                float sumX = 0f;
                float sumZ = 0f;
                seen[first] = true;
                queue.Enqueue(first);
                while (queue.Count > 0)
                {
                    int cell = queue.Dequeue();
                    int i = cell % side;
                    int j = cell / side;
                    group.Add(cell);
                    sumX += origin + (i + 0.5f) * step;
                    sumZ += origin + (j + 0.5f) * step;
                    for (int k = 0; k < 4; k++)
                    {
                        int ni = i + stepX[k];
                        int nj = j + stepZ[k];
                        if (ni < 0 || nj < 0 || ni >= side || nj >= side) continue;
                        int next = nj * side + ni;
                        if (seen[next] || home[next] || heights[next] == float.MaxValue) continue;
                        seen[next] = true;
                        queue.Enqueue(next);
                    }
                }
                float x = sumX / group.Count;
                float z = sumZ / group.Count;
                if (group.Count <= pocket.Count || x * x + z * z > outer * outer || group.Count < (x * x + z * z < inner * inner ? 8 : 24)) continue;
                pocket.Clear();
                pocket.AddRange(group);
            }
            return pocket.Count > 0;
        }

        static bool Lead(float[] heights, bool[] home, List<int> pocket, out int foot, out float top)
        {
            foot = -1;
            top = 0f;
            int edge = -1;
            float least = float.MaxValue;
            for (int n = 0; n < pocket.Count; n++)
            {
                int cell = pocket[n];
                for (int k = 0; k < 4; k++)
                {
                    int next = cell + stepX[k] + stepZ[k] * side;
                    if (next < 0 || next >= home.Length || !home[next]) continue;
                    float cost = heights[cell] * 0.8f + heights[next] * 0.2f;
                    if (cost >= least) continue;
                    least = cost;
                    edge = cell;
                    top = heights[next];
                }
            }
            if (edge < 0) return false;
            int best = -1;
            for (int j = -1; j <= 1; j++)
            {
                for (int i = -1; i <= 1; i++)
                {
                    int cell = edge + i + j * side;
                    if (cell < 0 || cell >= home.Length || home[cell] || heights[cell] > heights[edge] + 0.6f) continue;
                    int room = 0;
                    for (int m = -1; m <= 1; m++)
                    {
                        for (int l = -1; l <= 1; l++)
                        {
                            int next = cell + l + m * side;
                            if (next >= 0 && next < home.Length && !home[next] && Mathf.Abs(heights[next] - heights[cell]) < climb) room++;
                        }
                    }
                    if (room <= best) continue;
                    best = room;
                    foot = cell;
                }
            }
            return foot >= 0;
        }

        static void Cover(StoneKit kit, float[] heights)
        {
            for (int t = 0; t < kit.hullIndices.Count; t += 3)
            {
                Vector3 a = kit.hullPoints[kit.hullIndices[t]];
                Vector3 b = kit.hullPoints[kit.hullIndices[t + 1]];
                Vector3 c = kit.hullPoints[kit.hullIndices[t + 2]];
                float area = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
                if (Mathf.Abs(area) < 0.0001f) continue;
                int fromI = CellAt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)));
                int toI = CellAt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)));
                int fromJ = CellAt(Mathf.Min(a.z, Mathf.Min(b.z, c.z)));
                int toJ = CellAt(Mathf.Max(a.z, Mathf.Max(b.z, c.z)));
                for (int j = fromJ; j <= toJ; j++)
                {
                    float z = origin + (j + 0.5f) * step;
                    for (int i = fromI; i <= toI; i++)
                    {
                        float x = origin + (i + 0.5f) * step;
                        float u = ((b.z - c.z) * (x - c.x) + (c.x - b.x) * (z - c.z)) / area;
                        float v = ((c.z - a.z) * (x - c.x) + (a.x - c.x) * (z - c.z)) / area;
                        float w = 1f - u - v;
                        if (u < -0.02f || v < -0.02f || w < -0.02f) continue;
                        float y = u * a.y + v * b.y + w * c.y;
                        int cell = j * side + i;
                        if (y > heights[cell] && heights[cell] != float.MaxValue) heights[cell] = y;
                    }
                }
            }
        }
    }
}
