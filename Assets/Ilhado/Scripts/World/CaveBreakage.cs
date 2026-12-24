using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        struct CaveMark
        {
            public CavePropKind kind;
            public int decor;
            public int decorEnd;
            public int stone;
            public int stoneEnd;
            public int glow;
            public int glowEnd;
            public int boulder;
            public int boulderEnd;
            public int solid;
            public int child;
            public Collider[] solids;
            public GameObject[] parts;
            public bool wide;
            public Vector3 from;
            public Vector3 to;
        }

        struct CaveTileMesh
        {
            public Mesh mesh;
            public List<int> triangles;
        }

        readonly Dictionary<CaveLayout, List<CaveProp>> caveProps = new Dictionary<CaveLayout, List<CaveProp>>();

        public IReadOnlyList<CaveProp> CavePropsOf(CaveLayout layout) => layout != null && caveProps.TryGetValue(layout, out List<CaveProp> list) ? list : null;

        static CaveMark Open(CaveBuild build, CavePropKind kind) => new CaveMark { kind = kind, decor = build.decor.triangleCount, stone = build.stone.triangleCount, glow = build.glow.triangleCount, boulder = build.boulders.Count, solid = build.solids.Count, child = build.root.transform.childCount };

        static void Close(CaveBuild build, CaveMark mark, Vector3 from, Vector3 to)
        {
            mark.wide = true;
            mark.from = from;
            mark.to = to;
            Close(build, mark);
        }

        static void Close(CaveBuild build, CaveMark mark)
        {
            mark.decorEnd = build.decor.triangleCount;
            mark.stoneEnd = build.stone.triangleCount;
            mark.glowEnd = build.glow.triangleCount;
            mark.boulderEnd = build.boulders.Count;
            mark.solids = build.solids.GetRange(mark.solid, build.solids.Count - mark.solid).ToArray();
            mark.parts = new GameObject[build.root.transform.childCount - mark.child];
            for (int i = 0; i < mark.parts.Length; i++) mark.parts[i] = build.root.transform.GetChild(mark.child + i).gameObject;
            build.marks.Add(mark);
        }

        void RegisterCaveProps(CaveBuild build, CaveSurface surface, Mesh glow)
        {
            var list = new List<CaveProp>(build.marks.Count);
            caveProps[build.layout] = list;
            var boulders = new int[build.boulders.Count + 1];
            boulders[0] = build.boulderFirst;
            for (int i = 0; i < build.boulders.Count; i++) boulders[i + 1] = boulders[i] + build.boulders[i].shape.triangles.Length;
            Vector3[] points = glow != null ? glow.vertices : null;
            int[] order = glow != null ? glow.triangles : null;
            for (int m = 0; m < build.marks.Count; m++)
            {
                CaveMark mark = build.marks[m];
                var prop = new CaveProp { kind = mark.kind, solids = mark.solids, parts = mark.parts };
                bool started = false;
                Bounds bounds = default;
                void Grow(Vector3 point)
                {
                    if (started) bounds.Encapsulate(point);
                    else bounds = new Bounds(point, Vector3.zero);
                    started = true;
                }
                void Span(int first, int end)
                {
                    if (end <= first) return;
                    for (int t = first; t < end; t++) Grow(surface.vertices[surface.triangles[t]]);
                    for (int i = 0; i < build.tiles.Count; i++)
                    {
                        int low = Lower(build.tiles[i].triangles, first);
                        int high = Lower(build.tiles[i].triangles, end);
                        if (high > low) prop.spans.Add(new CavePropSpan { mesh = build.tiles[i].mesh, start = low * 3, count = (high - low) * 3 });
                    }
                }
                Span(boulders[mark.boulder], boulders[mark.boulderEnd]);
                Span(build.stoneFirst + mark.stone * 3, build.stoneFirst + mark.stoneEnd * 3);
                Span(build.decorFirst + mark.decor * 3, build.decorFirst + mark.decorEnd * 3);
                if (glow != null && mark.glowEnd > mark.glow)
                {
                    for (int t = mark.glow * 3; t < mark.glowEnd * 3; t++) Grow(points[order[t]]);
                    prop.spans.Add(new CavePropSpan { mesh = glow, start = mark.glow * 3, count = (mark.glowEnd - mark.glow) * 3 });
                }
                if (!started) continue;
                prop.bounds = bounds;
                prop.from = mark.wide ? mark.from : bounds.center;
                prop.to = mark.wide ? mark.to : bounds.center;
                list.Add(prop);
            }
        }

        static int Lower(List<int> sorted, int value)
        {
            int low = 0;
            int high = sorted.Count;
            while (low < high)
            {
                int middle = (low + high) / 2;
                if (sorted[middle] < value) low = middle + 1;
                else high = middle;
            }
            return low;
        }
    }
}
