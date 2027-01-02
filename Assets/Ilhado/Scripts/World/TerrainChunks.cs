using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        struct ColliderBakeJob : IJobParallelFor
        {
            [ReadOnly] public NativeArray<EntityId> meshes;
            public MeshColliderCookingOptions options;

            public void Execute(int index) => Physics.BakeMesh(meshes[index], false, options);
        }

        sealed class ChunkData
        {
            public Vector3[] vertices;
            public Vector3[] normals;
            public Vector2[] uvs;
            public int[] indices;
            public Bounds bounds;
            public Vector3[] colliderVertices;
            public int[] colliderIndices;
            public Bounds colliderBounds;
        }

        public const int mapResolution = 2048;
        public const int chunkCells = 32;
        const MeshColliderCookingOptions colliderCooking = MeshColliderCookingOptions.CookForFasterSimulation | MeshColliderCookingOptions.UseFastMidphase;

        TerrainTraits[] vertexTraits;

        public int terrainChunkCount { get; private set; }
        public int terrainTriangleCount { get; private set; }

        void BuildHeights(int worldSeed)
        {
            float jitterFloor = seaLevel + beachHeight + 0.4f;
            int jitterSeed = WorldNoise.Combine(worldSeed, 101);
            vertexTraits = new TerrainTraits[verts * verts];
            Parallel.For(0, verts, j =>
            {
                float z = origin + j * step;
                int row = j * verts;
                for (int i = 0; i < verts; i++)
                {
                    float height = terrainShape.Sample(origin + i * step, z, out TerrainTraits traits);
                    if (height > jitterFloor) height += (WorldNoise.Hash01(i, j, jitterSeed) - 0.5f) * 0.3f;
                    heights[row + i] = height;
                    vertexTraits[row + i] = traits;
                }
            });
            terrainShape.Roughen(heights, verts, step, origin);
            BuildOceanHeights(worldSeed);
        }

        IEnumerator<LoadPause> BuildTerrain(int worldSeed)
        {
            var painter = new TerrainPainter(terrainShape, paintNoise, patches);
            float skipRadius = boundaryRadius + step * 4f;
            float skipSquared = skipRadius * skipRadius;
            int rollSeed = WorldNoise.Combine(worldSeed, 202);
            yield return LoadPause.Work(() =>
            {
                Parallel.For(0, cells, j =>
                {
                    for (int i = 0; i < cells; i++) PaintCell(painter, i, j, rollSeed, skipSquared);
                });
                BlendGround();
            });
            UploadGround();
            yield return LoadPause.slice;
            int chunksPerSide = (cells + chunkCells - 1) / chunkCells;
            var chunks = new ChunkData[chunksPerSide * chunksPerSide];
            float colliderRadius = boundaryRadius + 60f;
            yield return LoadPause.Work(() => Parallel.For(0, chunks.Length, index => chunks[index] = BuildChunk(index % chunksPerSide, index / chunksPerSide, colliderRadius)));
            plan.Begin(LoadStep.Ground, chunks.Length);
            terrainObject = new GameObject("Terreno");
            terrainObject.layer = Layers.world;
            terrainObject.transform.SetParent(transform, false);
            var colliderMeshes = new List<Mesh>();
            var colliders = new List<MeshCollider>();
            soils.Clear();
            terrainChunkCount = 0;
            terrainTriangleCount = 0;
            float side = chunkCells * step;
            for (int index = 0; index < chunks.Length; index++)
            {
                ChunkData data = chunks[index];
                chunks[index] = null;
                plan.Advance();
                if (data == null) continue;
                var chunk = new GameObject("Bloco " + (index % chunksPerSide) + "," + (index / chunksPerSide));
                chunk.layer = Layers.world;
                chunk.transform.SetParent(terrainObject.transform, false);
                if (data.vertices != null)
                {
                    var mesh = new Mesh { name = "Terreno" };
                    mesh.SetVertices(data.vertices);
                    mesh.SetNormals(data.normals);
                    mesh.SetUVs(0, data.uvs);
                    mesh.SetIndices(data.indices, MeshTopology.Triangles, 0, false);
                    mesh.bounds = data.bounds;
                    ownedAssets.Add(mesh);
                    chunk.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var meshRenderer = chunk.AddComponent<MeshRenderer>();
                    meshRenderer.sharedMaterial = groundMaterial;
                    meshRenderer.shadowCastingMode = ShadowCastingMode.On;
                    meshRenderer.receiveShadows = true;
                    terrainChunkCount++;
                    terrainTriangleCount += data.indices.Length / 3;
                }
                if (data.colliderVertices != null)
                {
                    var colliderMesh = new Mesh { name = "TerrenoColisao" };
                    colliderMesh.SetVertices(data.colliderVertices);
                    colliderMesh.SetIndices(data.colliderIndices, MeshTopology.Triangles, 0, false);
                    colliderMesh.bounds = data.colliderBounds;
                    ownedAssets.Add(colliderMesh);
                    var meshCollider = chunk.AddComponent<MeshCollider>();
                    meshCollider.cookingOptions = colliderCooking;
                    soils.Add(meshCollider.GetEntityId());
                    colliderMeshes.Add(colliderMesh);
                    colliders.Add(meshCollider);
                }
                plan.Paint(new Vector2(origin + (index % chunksPerSide + 0.5f) * side, origin + (index / chunksPerSide + 0.5f) * side), side * 0.5f, TileState.Ground);
                yield return LoadPause.slice;
            }
            yield return LoadPause.Run(BakeColliders(colliderMeshes, colliders));
            vertexTraits = null;
            groundNormals = null;
        }

        static IEnumerator<LoadPause> BakeColliders(List<Mesh> meshes, List<MeshCollider> colliders)
        {
            if (meshes.Count == 0) yield break;
            var ids = new NativeArray<EntityId>(meshes.Count, Allocator.Persistent);
            JobHandle job = default;
            try
            {
                for (int i = 0; i < meshes.Count; i++) ids[i] = meshes[i].GetEntityId();
                job = new ColliderBakeJob { meshes = ids, options = colliderCooking }.Schedule(ids.Length, 1);
                yield return LoadPause.Wait(job);
            }
            finally
            {
                job.Complete();
                ids.Dispose();
            }
            for (int i = 0; i < colliders.Count; i++)
            {
                colliders[i].sharedMesh = meshes[i];
                yield return LoadPause.slice;
            }
        }

        void PaintCell(TerrainPainter painter, int i, int j, int rollSeed, float skipSquared)
        {
            int cell = j * cells + i;
            Vector3 a = Vertex(i, j);
            Vector3 b = Vertex(i + 1, j);
            Vector3 c = Vertex(i + 1, j + 1);
            Vector3 d = Vertex(i, j + 1);
            if (Beyond(a, skipSquared) && Beyond(b, skipSquared) && Beyond(c, skipSquared) && Beyond(d, skipSquared))
            {
                triangleSwatches[cell * 2] = noSwatch;
                triangleSwatches[cell * 2 + 1] = noSwatch;
                return;
            }
            if (IsCaveCell(i, j))
            {
                PaintCaveCell(painter, i, j, cell, rollSeed);
                return;
            }
            int ia = j * verts + i;
            int column = i * 2;
            if (undug.Count > 0)
            {
                a.y = Undug(ia);
                b.y = Undug(ia + 1);
                c.y = Undug(ia + verts + 1);
                d.y = Undug(ia + verts);
            }
            triangleSwatches[cell * 2] = (ushort)PickSwatch(painter, cell, a, b, c, ia, ia + 1, ia + verts + 1, WorldNoise.Hash01(column, j, rollSeed), WorldNoise.Hash01(column, j, rollSeed + 1));
            triangleSwatches[cell * 2 + 1] = (ushort)PickSwatch(painter, cell, a, c, d, ia, ia + verts + 1, ia + verts, WorldNoise.Hash01(column + 1, j, rollSeed), WorldNoise.Hash01(column + 1, j, rollSeed + 1));
        }

        Swatch PickSwatch(TerrainPainter painter, int cell, Vector3 a, Vector3 b, Vector3 c, int ia, int ib, int ic, float roll, float shade)
        {
            float height = (a.y + b.y + c.y) / 3f - seaLevel;
            Vector3 normal = Vector3.Cross(b - a, c - a);
            if (normal.y < 0f) normal = -normal;
            normal.Normalize();
            float cx = (a.x + b.x + c.x) / 3f;
            float cz = (a.z + b.z + c.z) / 3f;
            var style = (GroundStyle)paint[cell];
            if (style != GroundStyle.None && height > 0.05f && normal.y > 0.743f) return StyleSwatch(style, cell, cx, cz, roll);
            if (caveLayouts.Count > 0 && CavePathPaint(cx, cz, roll, out Swatch trail)) return trail;
            if (caveLayouts.Count > 0 && CaveRockPaint(cx, cz, Mathf.Acos(Mathf.Clamp(normal.y, -1f, 1f)) * Mathf.Rad2Deg, roll, out Swatch outcrop)) return outcrop;
            return painter.Pick(height, normal, cx, cz, roll, shade, AverageTraits(ia, ib, ic));
        }

        TerrainTraits AverageTraits(int ia, int ib, int ic)
        {
            TerrainTraits a = vertexTraits[ia];
            TerrainTraits b = vertexTraits[ib];
            TerrainTraits c = vertexTraits[ic];
            const float third = 1f / 3f;
            return new TerrainTraits
            {
                mountain = (a.mountain + b.mountain + c.mountain) * third,
                bands = (a.bands + b.bands + c.bands) * third,
                glacier = (a.glacier + b.glacier + c.glacier) * third,
                volcanic = (a.volcanic + b.volcanic + c.volcanic) * third,
                canyon = (a.canyon + b.canyon + c.canyon) * third,
                dune = (a.dune + b.dune + c.dune) * third,
                valley = (a.valley + b.valley + c.valley) * third,
                plateau = (a.plateau + b.plateau + c.plateau) * third,
                coastCliff = (a.coastCliff + b.coastCliff + c.coastCliff) * third
            };
        }

        ChunkData BuildChunk(int chunkX, int chunkZ, float colliderRadius)
        {
            int minI = chunkX * chunkCells;
            int minJ = chunkZ * chunkCells;
            int maxI = Mathf.Min(cells, minI + chunkCells);
            int maxJ = Mathf.Min(cells, minJ + chunkCells);
            var data = new ChunkData();
            int visible = 0;
            List<Vector3> lidPoints = null;
            for (int j = minJ; j < maxJ; j++)
            {
                for (int i = minI; i < maxI; i++)
                {
                    if (IsCaveOpening(i, j)) continue;
                    if (IsCaveCell(i, j))
                    {
                        if (lidPoints == null) lidPoints = new List<Vector3>();
                        CollectLid(i, j, lidPoints);
                        continue;
                    }
                    if (RenderCell(i, j)) visible++;
                }
            }
            int lidCount = lidPoints != null ? lidPoints.Count : 0;
            if (visible > 0 || lidCount > 0)
            {
                int vertexCount = visible * 6 + lidCount;
                data.vertices = new Vector3[vertexCount];
                data.normals = new Vector3[vertexCount];
                data.uvs = new Vector2[vertexCount];
                data.indices = new int[vertexCount];
                var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
                var max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
                int v = 0;
                for (int j = minJ; j < maxJ; j++)
                {
                    for (int i = minI; i < maxI; i++)
                    {
                        if (IsCaveOpening(i, j) || IsCaveCell(i, j) || !RenderCell(i, j)) continue;
                        Vector3 a = Vertex(i, j);
                        Vector3 b = Vertex(i + 1, j);
                        Vector3 c = Vertex(i + 1, j + 1);
                        Vector3 d = Vertex(i, j + 1);
                        AddTriangle(data, ref v, a, c, b);
                        AddTriangle(data, ref v, a, d, c);
                        Encapsulate(ref min, ref max, a);
                        Encapsulate(ref min, ref max, b);
                        Encapsulate(ref min, ref max, c);
                        Encapsulate(ref min, ref max, d);
                    }
                }
                for (int t = 0; t < lidCount; t += 3)
                {
                    AddTriangle(data, ref v, lidPoints[t], lidPoints[t + 1], lidPoints[t + 2]);
                    Encapsulate(ref min, ref max, lidPoints[t]);
                    Encapsulate(ref min, ref max, lidPoints[t + 1]);
                    Encapsulate(ref min, ref max, lidPoints[t + 2]);
                }
                data.bounds = new Bounds((min + max) * 0.5f, max - min);
            }
            float nearX = Mathf.Clamp(0f, origin + minI * step, origin + maxI * step);
            float nearZ = Mathf.Clamp(0f, origin + minJ * step, origin + maxJ * step);
            if (nearX * nearX + nearZ * nearZ <= colliderRadius * colliderRadius)
            {
                int width = maxI - minI;
                int depth = maxJ - minJ;
                int gridVertices = (width + 1) * (depth + 1);
                data.colliderVertices = new Vector3[gridVertices + lidCount];
                data.colliderIndices = new int[width * depth * 6 + lidCount];
                var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
                var max = new Vector3(float.MinValue, float.MinValue, float.MinValue);
                for (int j = 0; j <= depth; j++)
                {
                    for (int i = 0; i <= width; i++)
                    {
                        Vector3 point = Vertex(minI + i, minJ + j);
                        data.colliderVertices[j * (width + 1) + i] = point;
                        Encapsulate(ref min, ref max, point);
                    }
                }
                int k = 0;
                for (int j = 0; j < depth; j++)
                {
                    for (int i = 0; i < width; i++)
                    {
                        int ia = j * (width + 1) + i;
                        int ib = ia + 1;
                        int ic = ia + width + 2;
                        int id = ia + width + 1;
                        data.colliderIndices[k++] = ia;
                        data.colliderIndices[k++] = ic;
                        data.colliderIndices[k++] = ib;
                        data.colliderIndices[k++] = ia;
                        data.colliderIndices[k++] = id;
                        data.colliderIndices[k++] = ic;
                    }
                }
                for (int t = 0; t < lidCount; t++)
                {
                    data.colliderVertices[gridVertices + t] = lidPoints[t];
                    data.colliderIndices[k++] = gridVertices + t;
                    Encapsulate(ref min, ref max, lidPoints[t]);
                }
                data.colliderBounds = new Bounds((min + max) * 0.5f, max - min);
            }
            return data.vertices != null || data.colliderVertices != null ? data : null;
        }

        bool RenderCell(int i, int j)
        {
            return triangleSwatches[(j * cells + i) * 2] != noSwatch || SeabedCell(i, j);
        }

        void AddTriangle(ChunkData data, ref int v, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            data.vertices[v] = a;
            data.vertices[v + 1] = b;
            data.vertices[v + 2] = c;
            data.normals[v] = GroundNormal(a, normal);
            data.normals[v + 1] = GroundNormal(b, normal);
            data.normals[v + 2] = GroundNormal(c, normal);
            data.uvs[v] = GroundUv(a);
            data.uvs[v + 1] = GroundUv(b);
            data.uvs[v + 2] = GroundUv(c);
            data.indices[v] = v;
            data.indices[v + 1] = v + 1;
            data.indices[v + 2] = v + 2;
            v += 3;
        }

        static void Encapsulate(ref Vector3 min, ref Vector3 max, Vector3 point)
        {
            if (point.x < min.x) min.x = point.x;
            if (point.y < min.y) min.y = point.y;
            if (point.z < min.z) min.z = point.z;
            if (point.x > max.x) max.x = point.x;
            if (point.y > max.y) max.y = point.y;
            if (point.z > max.z) max.z = point.z;
        }

        Vector3 Vertex(int i, int j) => new Vector3(origin + i * step, heights[j * verts + i], origin + j * step);

        static bool Beyond(Vector3 point, float radiusSquared) => point.x * point.x + point.z * point.z > radiusSquared;
    }
}
