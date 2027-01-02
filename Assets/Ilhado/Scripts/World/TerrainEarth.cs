using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const float earthSky = 14f;
        const float earthTurf = 0.3f;

        readonly Dictionary<int, float> undug = new Dictionary<int, float>();
        readonly List<MeshCollider> earths = new List<MeshCollider>();
        readonly HashSet<EntityId> soils = new HashSet<EntityId>();

        void ForgetEarth()
        {
            undug.Clear();
            earths.Clear();
        }

        void Dig(int index, float depth, bool covered)
        {
            if (depth == 0f) return;
            if (covered && !undug.ContainsKey(index)) undug[index] = heights[index];
            heights[index] += depth;
        }

        float Undug(int index) => undug.TryGetValue(index, out float height) ? height : heights[index];

        public bool IsDug(float x, float z)
        {
            if (undug.Count == 0) return false;
            Locate(x, z, out int index, out _, out _);
            return undug.ContainsKey(index) || undug.ContainsKey(index + 1) || undug.ContainsKey(index + verts) || undug.ContainsKey(index + verts + 1);
        }

        public void LayEarth(MeshFilter filter)
        {
            DressEarth(filter);
            if (hasCeiling || filter == null || filter.sharedMesh == null) return;
            SmoothEarth(filter.sharedMesh);
            if (!filter.TryGetComponent(out MeshCollider solid)) solid = filter.gameObject.AddComponent<MeshCollider>();
            solid.sharedMesh = filter.sharedMesh;
            earths.Add(solid);
        }

        static void SmoothEarth(Mesh mesh)
        {
            Vector3[] points = mesh.vertices;
            Vector3[] normals = mesh.normals;
            int[] corners = mesh.triangles;
            var sums = new Dictionary<Vector3Int, Vector3>();
            var faces = new Vector3[points.Length];
            for (int i = 0; i + 2 < corners.Length; i += 3)
            {
                Vector3 face = Vector3.Cross(points[corners[i + 1]] - points[corners[i]], points[corners[i + 2]] - points[corners[i]]);
                Vector3 way = face.normalized;
                for (int k = 0; k < 3; k++)
                {
                    int corner = corners[i + k];
                    faces[corner] = way;
                    if (way.y < earthTurf) continue;
                    Vector3Int spot = Vector3Int.RoundToInt(points[corner] * 100f);
                    sums.TryGetValue(spot, out Vector3 sum);
                    sums[spot] = sum + face;
                }
            }
            for (int i = 0; i < points.Length; i++)
            {
                if (faces[i].y < earthTurf || !sums.TryGetValue(Vector3Int.RoundToInt(points[i] * 100f), out Vector3 sum)) continue;
                normals[i] = Vector3.Lerp(sum.normalized, Vector3.up, Mathf.InverseLerp(0.9f, 0f, points[i].y)).normalized;
            }
            mesh.normals = normals;
        }

        public bool EarthNear(float x, float z, float span)
        {
            for (int i = 0; i < earths.Count; i++)
            {
                if (earths[i] == null) continue;
                Bounds bounds = earths[i].bounds;
                if (Mathf.Abs(x - bounds.center.x) < bounds.extents.x + span && Mathf.Abs(z - bounds.center.z) < bounds.extents.z + span) return true;
            }
            return false;
        }

        public bool IsSoil(EntityId part) => soils.Contains(part);

        public bool IsEarth(Collider part) => part is MeshCollider solid && earths.Contains(solid);

        public float EarthBase(float x, float z)
        {
            float height = GetHeight(x, z);
            for (int i = 0; i < earths.Count; i++) if (earths[i] != null && earths[i].bounds.SqrDistance(new Vector3(x, earths[i].bounds.center.y, z)) < 64f) height = Mathf.Max(height, earths[i].bounds.center.y);
            return height;
        }

        public bool EarthOver(float x, float z)
        {
            for (int i = 0; i < earths.Count; i++)
            {
                if (earths[i] == null) continue;
                Bounds bounds = earths[i].bounds;
                if (earths[i].Raycast(new Ray(new Vector3(x, bounds.max.y + 1f, z), Vector3.down), out _, bounds.size.y + 2f)) return true;
            }
            return false;
        }

        public bool EarthAt(float x, float z, out RaycastHit cover)
        {
            cover = default;
            for (int i = 0; i < earths.Count; i++)
            {
                if (earths[i] == null) continue;
                Bounds bounds = earths[i].bounds;
                if (!Physics.Raycast(new Vector3(x, bounds.max.y + earthSky, z), Vector3.down, out cover, bounds.size.y + earthSky + 2f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                if (cover.collider == earths[i]) return true;
            }
            return false;
        }
    }
}
