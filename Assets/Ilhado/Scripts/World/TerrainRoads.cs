using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        RoadNetwork roadNetwork;
        float[] roadHeights;

        public RoadNetwork roadMap => roadNetwork;

        void GradeRoads(PoiGenerator pois)
        {
            roadHeights = null;
            ForgetRamp();
            roadNetwork = worldGeneration >= 2 && pois != null ? pois.roadNetwork : null;
            if (roadNetwork == null || roadNetwork.lines.Count == 0) return;
            var guards = new List<RoadGuard>();
            for (int i = 0; i < pois.pois.Count; i++) guards.Add(new RoadGuard { site = i, center = new Vector2(pois.pois[i].position.x, pois.pois[i].position.z), radius = pois.pois[i].radius * 0.94f });
            var bed = new RoadBed(roadNetwork, guards, worldGeneration >= leveledRoads);
            float floor = seaLevel + beachHeight * 0.7f + 0.7f;
            if (biome == Biome.Cavern) bed.Solve((x, z) => Mathf.Max(GetHeight(x, z), terrainShape.StreamDeck(x, z)), floor);
            else bed.Solve(GetHeight, floor);
            float[] bare = PrepareRoads(pois, floor);
            roadHeights = bed.Stamp(heights, verts, step, origin);
            PlanRoadLift(bare, guards, floor);
        }

        public float RoadHeight(float x, float z) => roadHeights != null ? Interpolate(roadHeights, x, z) : GetHeight(x, z);

        public void ForgetRoadHeights() => roadHeights = null;

        public IEnumerator<LoadPause> AddRoadColliders(Transform parent, List<Vector3> points, List<int> triangles)
        {
            const float cell = 96f;
            var groups = new SortedDictionary<int, List<int>>();
            for (int i = 0; i < triangles.Count; i += 3)
            {
                Vector3 point = points[triangles[i]];
                int key = Mathf.FloorToInt((point.z - origin) / cell) * 64 + Mathf.FloorToInt((point.x - origin) / cell);
                if (!groups.TryGetValue(key, out List<int> list)) groups.Add(key, list = new List<int>());
                list.Add(triangles[i]);
                list.Add(triangles[i + 1]);
                list.Add(triangles[i + 2]);
            }
            var meshes = new List<Mesh>();
            var colliders = new List<MeshCollider>();
            var remap = new Dictionary<int, int>();
            foreach (KeyValuePair<int, List<int>> group in groups)
            {
                remap.Clear();
                var vertices = new List<Vector3>();
                List<int> indices = group.Value;
                for (int i = 0; i < indices.Count; i++)
                {
                    if (!remap.TryGetValue(indices[i], out int index))
                    {
                        index = vertices.Count;
                        remap.Add(indices[i], index);
                        vertices.Add(points[indices[i]]);
                    }
                    indices[i] = index;
                }
                var mesh = new Mesh { name = "PistaColisao" };
                mesh.SetVertices(vertices);
                mesh.SetIndices(indices, MeshTopology.Triangles, 0, true);
                ownedAssets.Add(mesh);
                var holder = new GameObject("PistaColisor");
                holder.layer = Layers.world;
                holder.transform.SetParent(parent, false);
                var meshCollider = holder.AddComponent<MeshCollider>();
                meshCollider.cookingOptions = colliderCooking;
                meshes.Add(mesh);
                colliders.Add(meshCollider);
                yield return LoadPause.slice;
            }
            yield return LoadPause.Run(BakeColliders(meshes, colliders));
        }

        bool RoadWithin(Vector2 point, float margin)
        {
            for (int i = 0; i < roads.Count; i++)
            {
                Vector2 segment = roads[i].end - roads[i].start;
                float t = Mathf.Clamp01(Vector2.Dot(point - roads[i].start, segment) / Mathf.Max(0.0001f, segment.sqrMagnitude));
                float limit = margin + roads[i].width * 0.5f;
                if ((roads[i].start + segment * t - point).sqrMagnitude < limit * limit) return true;
            }
            return false;
        }

        bool NearRoad(float x, float z, float margin) => roadNetwork != null && roadNetwork.Near(x, z, margin);
    }
}
