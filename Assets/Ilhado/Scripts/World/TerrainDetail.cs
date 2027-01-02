using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        struct CoverGroup
        {
            public LODGroup group;
            public float size;
        }

        struct LooseChunk
        {
            public GameObject holder;
            public Mesh mesh;
        }

        const float assumedLodBias = 2f;
        const float looseHeight = 0.5f;
        const float looseVolume = 0.1f;

        readonly List<CoverGroup> covers = new List<CoverGroup>();
        readonly List<LooseChunk> looseChunks = new List<LooseChunk>();
        readonly List<CombineInstance> chosen = new List<CombineInstance>();
        readonly Dictionary<Mesh, Mesh> swayMeshes = new Dictionary<Mesh, Mesh>();
        float looseShare = 1f;
        float coverBias = assumedLodBias;

        public int looseCount { get; private set; }
        public int coverCount => covers.Count;

        public double CoverReach()
        {
            double total = 0;
            for (int i = 0; i < covers.Count; i++)
            {
                LODGroup group = covers[i].group;
                if (group == null) continue;
                LOD[] steps = group.GetLODs();
                total += QualitySettings.lodBias * group.size / (referenceViewSpan * steps[steps.Length - 1].screenRelativeTransitionHeight);
            }
            return total;
        }

        public void RefreshDetail()
        {
            if (propsRoot == null) return;
            RefreshCover();
            if (Mathf.Approximately(looseShare, GraphicsOptions.grassShare)) return;
            looseShare = GraphicsOptions.grassShare;
            looseCount = 0;
            for (int i = 0; i < looseChunks.Count; i++)
            {
                ownedAssets.Remove(looseChunks[i].mesh);
                Destroy(looseChunks[i].holder);
                Destroy(looseChunks[i].mesh);
            }
            looseChunks.Clear();
            for (int b = 0; b < buckets.Count; b++)
            {
                for (int index = 0; index < buckets[b].loose.Length; index++)
                {
                    if (buckets[b].loose[index] != null) BuildCombined(buckets[b], buckets[b].loose[index], true);
                }
            }
        }

        Mesh SwayMesh(Mesh source, bool loose, float cull)
        {
            if (swayMeshes.TryGetValue(source, out Mesh found)) return found;
            Vector3[] points = source.vertices;
            var bounds = new Color32[points.Length];
            for (int i = 0; i < points.Length; i++)
            {
                byte held = loose ? (byte)Mathf.RoundToInt(255f * (1f - Mathf.Clamp01(points[i].y * 0.5f))) : byte.MaxValue;
                bounds[i] = cull > 0f ? new Color32(held, (byte)Mathf.RoundToInt(255f * Mathf.Clamp01(points[i].y / looseHeight)), (byte)Mathf.Clamp(Mathf.RoundToInt(cull * 0.5f), 1, 255), 0) : new Color32(held, held, held, 255);
            }
            Mesh copy = Instantiate(source);
            copy.name = source.name;
            copy.colors32 = bounds;
            ownedAssets.Add(copy);
            swayMeshes[source] = copy;
            return copy;
        }

        void ForgetDetail()
        {
            buckets.Clear();
            swayMeshes.Clear();
            covers.Clear();
            looseChunks.Clear();
            decorHolders.Clear();
            dugSpots.Clear();
            coverBias = assumedLodBias;
            looseCount = 0;
        }

        public void EachDecor(System.Action<Mesh, Matrix4x4> visit)
        {
            for (int b = 0; b < buckets.Count; b++)
            {
                for (int index = 0; index < buckets[b].chunks.Length; index++)
                {
                    foreach (List<CombineInstance> spots in new[] { buckets[b].chunks[index], buckets[b].loose[index] })
                    {
                        for (int k = 0; spots != null && k < spots.Count; k++) visit(spots[k].mesh, spots[k].transform);
                    }
                }
            }
        }

        static bool IsLoose(Mesh mesh)
        {
            Bounds bounds = mesh.bounds;
            return bounds.max.y < looseHeight && bounds.extents.x * bounds.extents.z * bounds.max.y < looseVolume;
        }

        void KeepCover(Transform instance)
        {
            if (instance.TryGetComponent(out LODGroup group)) covers.Add(new CoverGroup { group = group, size = group.size });
        }

        void RefreshCover()
        {
            float bias = GraphicsOptions.viewBias;
            if (Mathf.Approximately(bias, coverBias)) return;
            coverBias = bias;
            for (int i = 0; i < covers.Count; i++)
            {
                if (covers[i].group != null) covers[i].group.size = covers[i].size * assumedLodBias / bias;
            }
        }

        void BuildCombined(CombineBucket bucket, List<CombineInstance> instances, bool loose)
        {
            chosen.Clear();
            int vertexCount = 0;
            for (int k = 0; k < instances.Count; k++)
            {
                if (loose && LooseRank(instances[k].transform) >= looseShare || IsBuiltOver(instances[k].transform)) continue;
                chosen.Add(instances[k]);
                vertexCount += instances[k].mesh.vertexCount;
            }
            if (chosen.Count == 0) return;
            if (loose) looseCount += chosen.Count;
            var mesh = new Mesh { name = "Decoracao" };
            mesh.indexFormat = vertexCount > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.CombineMeshes(chosen.ToArray(), true, true, false);
            mesh.UploadMeshData(true);
            scatterDecorVertices += vertexCount;
            ownedAssets.Add(mesh);
            var chunk = new GameObject("Decoracao");
            chunk.transform.SetParent(propsRoot, false);
            decorHolders[instances] = chunk;
            chunk.AddComponent<MeshFilter>().sharedMesh = mesh;
            var chunkRenderer = chunk.AddComponent<MeshRenderer>();
            chunkRenderer.sharedMaterial = bucket.material;
            chunkRenderer.shadowCastingMode = bucket.shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            chunkRenderer.receiveShadows = true;
            var lodGroup = chunk.AddComponent<LODGroup>();
            lodGroup.SetLODs(new[] { new LOD(0.5f, new Renderer[] { chunkRenderer }) });
            lodGroup.RecalculateBounds();
            float threshold = Mathf.Clamp(assumedLodBias * lodGroup.size / (referenceViewSpan * bucket.cullDistance), 0.002f, 0.95f);
            lodGroup.SetLODs(new[] { new LOD(threshold, new Renderer[] { chunkRenderer }) });
            VistaFade.Soften(lodGroup);
            if (loose) looseChunks.Add(new LooseChunk { holder = chunk, mesh = mesh });
            else
            {
                covers.Add(new CoverGroup { group = lodGroup, size = lodGroup.size });
                lodGroup.size *= assumedLodBias / coverBias;
            }
        }

        public bool TryDecorPart(Renderer shown, Vector3 eye, out Bounds part)
        {
            part = default;
            if (farForest != null && farForest.TryPart(shown, eye, out part)) return true;
            foreach (KeyValuePair<List<CombineInstance>, GameObject> pair in decorHolders)
            {
                if (pair.Value != shown.gameObject) continue;
                float closest = float.MaxValue;
                foreach (CombineInstance one in pair.Key)
                {
                    Vector3 place = one.transform.MultiplyPoint3x4(one.mesh.bounds.center);
                    float away = (place - eye).sqrMagnitude;
                    if (away >= closest) continue;
                    closest = away;
                    part = new Bounds(place, one.mesh.bounds.size * one.transform.lossyScale.y);
                }
                return true;
            }
            return false;
        }

        static float LooseRank(Matrix4x4 matrix)
        {
            float roll = Mathf.Sin(matrix.m03 * 12.9898f + matrix.m23 * 78.233f) * 43758.547f;
            return roll - Mathf.Floor(roll);
        }
    }
}
