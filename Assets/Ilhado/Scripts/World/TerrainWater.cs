using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const float seabedMargin = 60f;
        const float wetTop = 0.95f;
        const float wetBottom = -1.15f;
        const float wetReach = 45f;

        WaterSystem waterSystem;

        public float waterMilliseconds { get; private set; }

        IEnumerator<LoadPause> BuildWater()
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            EnsureWater();
            var harbours = new List<Vector3>();
            PoiGenerator pois = ResolvePois();
            if (pois != null)
            {
                foreach (PoiInfo info in pois.pois)
                {
                    if (info.kind == PoiKind.FishingCamp) harbours.Add(info.position);
                }
            }
            plan.Begin(LoadStep.Water, 4f);
            WaterMap map = null;
            yield return LoadPause.Work(() => map = WaterMap.Build(LandHeights(), verts, step, origin, seaLevel, terrainShape, harbours));
            if (ocean != null) yield return LoadPause.Work(() => map.Widen(this, harbours));
            plan.Advance();
            if (waterSystem != null)
            {
                waterSystem.Rebuild(map, seaLevel, biome);
                yield return LoadPause.slice;
                if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null) yield return LoadPause.Run(BuildWetSand(map, waterSystem.sandMaterial));
            }
            else WaterSurface.Assign(map, seaLevel);
            plan.Advance();
            waterMilliseconds = (float)watch.Elapsed.TotalMilliseconds;
        }

        bool SeabedCell(int i, int j)
        {
            float x = origin + (i + 0.5f) * step;
            float z = origin + (j + 0.5f) * step;
            if (ocean != null) return true;
            float reach = boundaryRadius + seabedMargin;
            return x * x + z * z <= reach * reach;
        }

        IEnumerator<LoadPause> BuildWetSand(WaterMap map, Material material)
        {
            if (material == null || terrainObject == null) yield break;
            var points = new List<Vector3>();
            var indices = new List<int>();
            int chunksPerSide = (cells + chunkCells - 1) / chunkCells;
            for (int cz = 0; cz < chunksPerSide; cz++)
            {
                for (int cx = 0; cx < chunksPerSide; cx++)
                {
                    points.Clear();
                    indices.Clear();
                    for (int j = cz * chunkCells; j < Mathf.Min(cells, (cz + 1) * chunkCells); j++)
                    {
                        for (int i = cx * chunkCells; i < Mathf.Min(cells, (cx + 1) * chunkCells); i++) AddWetCell(map, i, j, points, indices);
                    }
                    if (indices.Count > 0) AddWetChunk(points, indices, material);
                    yield return LoadPause.slice;
                }
            }
        }

        void AddWetCell(WaterMap map, int i, int j, List<Vector3> points, List<int> indices)
        {
            Vector3 a = Vertex(i, j);
            Vector3 b = Vertex(i + 1, j);
            Vector3 c = Vertex(i + 1, j + 1);
            Vector3 d = Vertex(i, j + 1);
            float low = Mathf.Min(Mathf.Min(a.y, b.y), Mathf.Min(c.y, d.y)) - seaLevel;
            float high = Mathf.Max(Mathf.Max(a.y, b.y), Mathf.Max(c.y, d.y)) - seaLevel;
            if (low > wetTop || high < wetBottom || IsCaveCell(i, j) || DryAt(a.x, a.z)) return;
            if (Mathf.Abs(map.Sample(a.x + step * 0.5f, a.z + step * 0.5f).shore) > wetReach) return;
            int first = points.Count;
            points.Add(a);
            points.Add(b);
            points.Add(c);
            points.Add(d);
            indices.Add(first);
            indices.Add(first + 2);
            indices.Add(first + 1);
            indices.Add(first);
            indices.Add(first + 3);
            indices.Add(first + 2);
        }

        void AddWetChunk(List<Vector3> points, List<int> indices, Material material)
        {
            var mesh = new Mesh { name = "AreiaMolhada", indexFormat = points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
            ownedAssets.Add(mesh);
            var holder = new GameObject("AreiaMolhada");
            holder.layer = Layers.world;
            holder.transform.SetParent(terrainObject.transform, false);
            holder.AddComponent<MeshFilter>().sharedMesh = mesh;
            var meshRenderer = holder.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = material;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;
        }
    }
}
