using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class HollowBoard : MonoBehaviour, IPoolable
    {
        const float openTime = 0.34f;
        const float closeTime = 0.2f;
        const float leaveTime = 0.8f;
        const float lift = 0.07f;

        static readonly int showId = Shader.PropertyToID("_Show");
        static readonly int evenId = Shader.PropertyToID("_Even");
        static readonly int oddId = Shader.PropertyToID("_Odd");
        static readonly int axisId = Shader.PropertyToID("_Axis");
        static readonly int tileId = Shader.PropertyToID("_Tile");
        static readonly int countId = Shader.PropertyToID("_Count");

        public MeshFilter filter;
        public Renderer board;
        public int fineness = 3;

        Mesh mesh;
        MaterialPropertyBlock paint;
        ReiOco king;
        double start;
        int falls;
        int parity;
        float first;
        float beat;
        float pit;
        int fallen;
        float local;
        double lastClock;
        bool active;
        Vector3 center;

        public void OnSpawned() => active = false;

        public void OnDespawned() => active = false;

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        public void Begin(ReiOco owner, Vector3 middle, float yaw, double at, int count, int firstParity, Vector2 pace)
        {
            king = owner;
            center = middle;
            start = at;
            falls = count;
            parity = firstParity;
            first = pace.x;
            beat = pace.y;
            pit = owner.pitSeconds;
            fallen = 0;
            active = true;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            transform.SetPositionAndRotation(middle, Quaternion.identity);
            transform.localScale = Vector3.one;
            Lay(middle, turn, owner.tileCount, owner.tileSize);
            if (paint == null) paint = new MaterialPropertyBlock();
            Vector3 right = turn * Vector3.right;
            Vector3 ahead = turn * Vector3.forward;
            paint.SetVector(axisId, new Vector4(right.x, right.z, ahead.x, ahead.z));
            paint.SetFloat(tileId, owner.tileSize);
            paint.SetFloat(countId, owner.tileCount);
            local = Mathf.Max(0f, (float)(owner.NetTime() - at));
            Apply();
        }

        void Lay(Vector3 middle, Quaternion turn, int count, float tile)
        {
            int cells = count * Mathf.Max(1, fineness);
            int side = cells + 1;
            float half = count * tile * 0.5f;
            var points = new Vector3[side * side];
            var uvs = new Vector2[side * side];
            for (int z = 0; z < side; z++)
            {
                for (int x = 0; x < side; x++)
                {
                    float u = x / (float)cells;
                    float v = z / (float)cells;
                    Vector3 spot = middle + turn * new Vector3(u * 2f * half - half, 0f, v * 2f * half - half);
                    points[z * side + x] = new Vector3(spot.x - middle.x, king.GroundHeight(spot) + lift - middle.y, spot.z - middle.z);
                    uvs[z * side + x] = new Vector2(u * count, v * count);
                }
            }
            if (mesh == null)
            {
                mesh = new Mesh { name = "TabuleiroOco" };
                mesh.MarkDynamic();
            }
            bool fresh = mesh.vertexCount != points.Length;
            if (fresh) mesh.Clear();
            mesh.SetVertices(points);
            mesh.SetUVs(0, uvs);
            if (fresh)
            {
                var triangles = new int[cells * cells * 6];
                int k = 0;
                for (int z = 0; z < cells; z++)
                {
                    for (int x = 0; x < cells; x++)
                    {
                        int a = z * side + x;
                        triangles[k++] = a;
                        triangles[k++] = a + side;
                        triangles[k++] = a + side + 1;
                        triangles[k++] = a;
                        triangles[k++] = a + side + 1;
                        triangles[k++] = a + 1;
                    }
                }
                mesh.SetTriangles(triangles, 0);
            }
            mesh.RecalculateBounds();
            filter.sharedMesh = mesh;
        }

        void Update()
        {
            if (!active) return;
            local += Time.deltaTime;
            float end = first + beat * (falls - 1) + pit + closeTime + leaveTime;
            bool orphan = king == null || !king.IsSpawned || !king.isAlive;
            if (orphan && local < end - leaveTime) local = Mathf.Max(local, end - leaveTime);
            if (!orphan) local = Mathf.Lerp(local, (float)(king.NetTime() - start), 0.1f);
            if (local > end)
            {
                active = false;
                Pools.Despawn(gameObject);
                return;
            }
            Apply();
        }

        void Apply()
        {
            float end = first + beat * (falls - 1) + pit + closeTime;
            float show = Mathf.Min(Mathf.SmoothStep(0f, 1f, local / 0.75f), Mathf.Clamp01(1f - (local - end) / leaveTime));
            Vector4 even = Vector4.zero;
            Vector4 odd = Vector4.zero;
            for (int k = 0; k < falls; k++)
            {
                float at = first + beat * k;
                float warnFrom = k == 0 ? 0.45f : at - beat;
                Vector4 state = Vector4.zero;
                if (local < at) state.x = Mathf.Clamp01((local - warnFrom) / Mathf.Max(0.05f, at - warnFrom));
                else
                {
                    float open = local - at;
                    float close = open - pit;
                    float down = Mathf.Clamp01(open / openTime);
                    state.y = close < 0f ? Mathf.Max(0.004f, down * down) : close < closeTime ? 0.16f * (1f - close / closeTime) * (1f - close / closeTime) : 0f;
                    state.z = Mathf.Max(Mathf.Clamp01(1f - open / 0.16f), close > closeTime * 0.7f ? Mathf.Clamp01(0.6f - (close - closeTime * 0.7f) / 0.3f) : 0f);
                    if (k >= fallen)
                    {
                        fallen = k + 1;
                        Fall(at);
                    }
                }
                bool isOdd = ((parity + k) & 1) == 1;
                if (isOdd) odd = Merge(odd, state);
                else even = Merge(even, state);
            }
            paint.SetFloat(showId, show);
            paint.SetVector(evenId, even);
            paint.SetVector(oddId, odd);
            board.SetPropertyBlock(paint);
        }

        static Vector4 Merge(Vector4 a, Vector4 b) => new Vector4(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y), Mathf.Max(a.z, b.z), 0f);

        void Fall(float at)
        {
            BossFx.Sound(SfxId.StalactiteFall, center, 0.9f, 0.85f, 90f);
            BossFx.Sound(SfxId.HollowFall, center, 0.7f, 0.55f, 90f);
            if (king != null) king.Jolt(0.4f);
        }
    }
}
