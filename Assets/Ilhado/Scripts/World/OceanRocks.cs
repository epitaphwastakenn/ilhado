using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public static class OceanRocks
    {
        const float region = 400f;

        sealed class Heap
        {
            public readonly List<Vector3> points = new List<Vector3>();
            public readonly List<Vector3> normals = new List<Vector3>();
            public readonly List<Vector2> uvs = new List<Vector2>();
            public readonly List<int> indices = new List<int>();
        }

        public static IEnumerator<LoadPause> Build(TerrainGenerator terrain, Transform parent, List<Object> owned, List<Mesh> meshes, List<MeshCollider> colliders)
        {
            meshes.Clear();
            colliders.Clear();
            OceanShape ocean = terrain.ocean;
            var heaps = new Dictionary<Vector2Int, Heap>();
            yield return LoadPause.Work(() =>
            {
                Swatch[] stone = terrain.biome == Biome.Desert ? new[] { Swatch.RedRock, Swatch.RedRockDark, Swatch.Sandstone } : terrain.biome == Biome.Tundra ? new[] { Swatch.SlateRock, Swatch.SlateDark, Swatch.Snow } : new[] { Swatch.Basalt, Swatch.BasaltDark, Swatch.MossRock };
                var ice = new[] { Swatch.GlacierIce, Swatch.Ice, Swatch.Snow };
                foreach (OceanShape.Crag crag in ocean.rocks) Carve(HeapAt(heaps, crag.center), crag, terrain.seaLevel, stone, 11, 0.24f, 0.45f);
                foreach (OceanShape.Crag crag in ocean.bergs) Carve(HeapAt(heaps, crag.center), crag, terrain.seaLevel, ice, 15, 0.2f, crag.height > crag.radius * 1.2f ? 0.3f : 0.6f);
                foreach (OceanShape.Crag crag in ocean.floes) Slab(HeapAt(heaps, crag.center), crag, terrain.seaLevel);
            });
            foreach (KeyValuePair<Vector2Int, Heap> pair in heaps)
            {
                Heap heap = pair.Value;
                var mesh = new Mesh { name = "RochasDoMar", indexFormat = heap.points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.SetVertices(heap.points);
                mesh.SetNormals(heap.normals);
                mesh.SetUVs(0, heap.uvs);
                mesh.SetIndices(heap.indices, MeshTopology.Triangles, 0, true);
                owned.Add(mesh);
                var holder = new GameObject("RochasDoMar") { layer = Layers.world };
                holder.transform.SetParent(parent, false);
                holder.AddComponent<MeshFilter>().sharedMesh = mesh;
                holder.AddComponent<MeshRenderer>().sharedMaterial = terrain.terrainMaterial;
                meshes.Add(mesh);
                colliders.Add(holder.AddComponent<MeshCollider>());
                yield return LoadPause.slice;
            }
        }

        static Heap HeapAt(Dictionary<Vector2Int, Heap> heaps, Vector2 center)
        {
            var key = new Vector2Int(Mathf.FloorToInt(center.x / region), Mathf.FloorToInt(center.y / region));
            if (!heaps.TryGetValue(key, out Heap heap)) heaps.Add(key, heap = new Heap());
            return heap;
        }

        static float Roll(OceanShape.Crag crag, int index) => WorldNoise.Hash01(index, 3, crag.seed);

        static void Carve(Heap heap, OceanShape.Crag crag, float sea, Swatch[] tones, int around, float rough, float crown)
        {
            float[] levels = { -crag.depth, -crag.depth * 0.45f, -0.6f, crag.height * 0.16f, crag.height * 0.5f, crag.height * 0.84f, crag.height };
            float[] widths = { 0.82f, 1.12f, 1.02f, 0.9f, Mathf.Lerp(0.72f, 0.86f, crown), crown, crown * 0.5f };
            var lean = new Vector2(Roll(crag, 900) - 0.5f, Roll(crag, 901) - 0.5f) * crag.radius * 0.5f;
            var tilt = new Vector2(Roll(crag, 902) - 0.5f, Roll(crag, 903) - 0.5f) * 0.55f;
            var rings = new Vector3[levels.Length][];
            for (int r = 0; r < levels.Length; r++)
            {
                rings[r] = new Vector3[around];
                float lift = Mathf.Clamp01(levels[r] / crag.height);
                for (int i = 0; i < around; i++)
                {
                    float angle = (i + (Roll(crag, i) - 0.5f) * 0.5f) * Mathf.PI * 2f / around;
                    float bulge = 1f + (Roll(crag, 40 + i) - 0.5f) * 0.55f + (Roll(crag, 100 + r * around + i) - 0.5f) * rough * 2f;
                    float width = crag.radius * widths[r] * bulge;
                    float x = Mathf.Cos(angle) * width + lean.x * lift;
                    float z = Mathf.Sin(angle) * width * (0.72f + 0.28f * Roll(crag, 904)) + lean.y * lift;
                    float y = levels[r] + (Roll(crag, 400 + r * around + i) - 0.5f) * crag.height * (r < 3 ? 0.06f : 0.16f);
                    if (r >= 5) y += (x * tilt.x + z * tilt.y) * (r == 5 ? 0.8f : 1f);
                    rings[r][i] = new Vector3(crag.center.x + x, sea + y, crag.center.y + z);
                }
            }
            var middle = new Vector3(crag.center.x, sea, crag.center.y);
            for (int r = 0; r + 1 < levels.Length; r++)
            {
                for (int i = 0; i < around; i++)
                {
                    int next = (i + 1) % around;
                    Swatch tone = r < 2 ? tones[1] : r >= 4 ? tones[2] : Roll(crag, 700 + r * around + i) < 0.5f ? tones[0] : tones[1];
                    Vector3 core = middle + Vector3.up * ((rings[r][i].y + rings[r + 1][i].y) * 0.5f - sea);
                    Triangle(heap, rings[r][i], rings[r + 1][i], rings[r + 1][next], core, tones, tone);
                    Triangle(heap, rings[r][i], rings[r + 1][next], rings[r][next], core, tones, tone);
                }
            }
            Cap(heap, rings[^1], true, tones);
            Cap(heap, rings[0], false, tones);
        }

        static void Slab(Heap heap, OceanShape.Crag crag, float sea)
        {
            const int around = 9;
            var tones = new[] { Swatch.GlacierIce, Swatch.Ice, Swatch.Snow };
            float[] levels = { -crag.depth, -0.1f, crag.height * 0.72f, crag.height };
            float[] widths = { 0.8f, 1f, 1f, 0.93f };
            var rings = new Vector3[levels.Length][];
            for (int r = 0; r < levels.Length; r++)
            {
                rings[r] = new Vector3[around];
                for (int i = 0; i < around; i++)
                {
                    float angle = (i + (Roll(crag, i) - 0.5f) * 0.7f) * Mathf.PI * 2f / around;
                    float width = crag.radius * widths[r] * (0.8f + 0.2f * Roll(crag, 30 + i));
                    rings[r][i] = new Vector3(crag.center.x + Mathf.Cos(angle) * width, sea + levels[r] + (r == 3 ? (Roll(crag, 60 + i) - 0.5f) * 0.12f : 0f), crag.center.y + Mathf.Sin(angle) * width);
                }
            }
            for (int r = 0; r + 1 < levels.Length; r++)
            {
                for (int i = 0; i < around; i++)
                {
                    int next = (i + 1) % around;
                    var core = new Vector3(crag.center.x, (rings[r][i].y + rings[r + 1][i].y) * 0.5f, crag.center.y);
                    Triangle(heap, rings[r][i], rings[r + 1][i], rings[r + 1][next], core, tones, r == 2 ? Swatch.Snow : r == 1 ? Swatch.GlacierIce : Swatch.Ice);
                    Triangle(heap, rings[r][i], rings[r + 1][next], rings[r][next], core, tones, r == 2 ? Swatch.Snow : r == 1 ? Swatch.GlacierIce : Swatch.Ice);
                }
            }
            Cap(heap, rings[^1], true, tones);
            Cap(heap, rings[0], false, tones);
        }

        static void Cap(Heap heap, Vector3[] ring, bool top, Swatch[] tones)
        {
            Vector3 middle = Vector3.zero;
            for (int i = 0; i < ring.Length; i++) middle += ring[i] / ring.Length;
            Vector3 core = middle + (top ? Vector3.down : Vector3.up) * 20f;
            for (int i = 0; i < ring.Length; i++) Triangle(heap, ring[i], ring[(i + 1) % ring.Length], middle, core, tones, top ? tones[2] : tones[1]);
        }

        static void Triangle(Heap heap, Vector3 a, Vector3 b, Vector3 c, Vector3 core, Swatch[] tones, Swatch tone)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            if (Vector3.Dot(normal, (a + b + c) / 3f - core) < 0f)
            {
                (b, c) = (c, b);
                normal = -normal;
            }
            if (normal.y > 0.72f) tone = tones[2];
            int first = heap.points.Count;
            heap.points.Add(a);
            heap.points.Add(b);
            heap.points.Add(c);
            Vector2 uv = Palette.Uv(tone);
            for (int k = 0; k < 3; k++)
            {
                heap.normals.Add(normal);
                heap.uvs.Add(uv);
                heap.indices.Add(first + k);
            }
        }
    }
}
