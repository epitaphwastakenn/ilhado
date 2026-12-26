using UnityEngine;

namespace Ilhado
{
    public class HollowDisc : MonoBehaviour, IPoolable
    {
        const int spokes = 48;
        const int rings = 5;
        const float sweepTime = 0.24f;
        const float leaveTime = 0.45f;
        const float sweepFrom = 146f;
        const float sweepArc = 296f;

        static readonly int fillId = Shader.PropertyToID("_Fill");
        static readonly int sweepId = Shader.PropertyToID("_Sweep");
        static readonly int trailId = Shader.PropertyToID("_Trail");
        static readonly int showId = Shader.PropertyToID("_Show");

        public MeshFilter filter;
        public Renderer disc;

        Mesh mesh;
        MaterialPropertyBlock paint;
        Transform blade;
        float seconds;
        float age;
        bool active;
        bool cried;

        public void OnSpawned() => active = false;

        public void OnDespawned() => active = false;

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        public void Begin(Transform owner, Vector3 center, float radius, float height, float windup)
        {
            blade = owner;
            float yaw = owner.eulerAngles.y;
            seconds = Mathf.Max(0.1f, windup);
            age = 0f;
            cried = false;
            active = true;
            transform.SetPositionAndRotation(center, Quaternion.Euler(0f, yaw, 0f));
            transform.localScale = Vector3.one;
            Lay(center, yaw, radius, height);
            if (paint == null) paint = new MaterialPropertyBlock();
            Apply();
        }

        void Lay(Vector3 center, float yaw, float radius, float height)
        {
            var points = new Vector3[(rings + 1) * (spokes + 1)];
            var uvs = new Vector2[points.Length];
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            for (int r = 0; r <= rings; r++)
            {
                float reach = r / (float)rings;
                for (int s = 0; s <= spokes; s++)
                {
                    float share = s / (float)spokes;
                    float angle = share * Mathf.PI * 2f;
                    var local = new Vector3(Mathf.Sin(angle) * reach * radius, 0f, Mathf.Cos(angle) * reach * radius);
                    float floor = BossWorld.TerrainHeight(center + turn * local);
                    local.y = Mathf.Clamp(floor - center.y, -5f, 5f) + height;
                    points[r * (spokes + 1) + s] = local;
                    uvs[r * (spokes + 1) + s] = new Vector2(share, reach);
                }
            }
            if (mesh == null)
            {
                mesh = new Mesh { name = "PlanoOco" };
                mesh.MarkDynamic();
            }
            bool fresh = mesh.vertexCount != points.Length;
            mesh.SetVertices(points);
            mesh.SetUVs(0, uvs);
            if (fresh)
            {
                var triangles = new int[rings * spokes * 6];
                int k = 0;
                for (int r = 0; r < rings; r++)
                {
                    for (int s = 0; s < spokes; s++)
                    {
                        int a = r * (spokes + 1) + s;
                        int b = a + spokes + 1;
                        triangles[k++] = a;
                        triangles[k++] = b;
                        triangles[k++] = b + 1;
                        triangles[k++] = a;
                        triangles[k++] = b + 1;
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
            age += Time.deltaTime;
            if (!cried && age > seconds - 0.16f)
            {
                cried = true;
                BossFx.Sound(SfxId.KingBlade, transform.position + Vector3.up * 1.5f, 1f, 0.8f, 150f);
            }
            if (age > seconds + sweepTime + leaveTime)
            {
                active = false;
                Pools.Despawn(gameObject);
                return;
            }
            Apply();
        }

        void Apply()
        {
            float t = Mathf.Clamp01(age / seconds);
            float swing = Mathf.Clamp01((age - seconds) / sweepTime);
            float leave = Mathf.Clamp01((age - seconds - sweepTime * 0.6f) / leaveTime);
            paint.SetFloat(fillId, t * t * (3f - 2f * t));
            float turned = blade != null ? blade.eulerAngles.y - transform.eulerAngles.y : 0f;
            paint.SetFloat(sweepId, Mathf.Repeat(sweepFrom + turned - sweepArc * swing, 360f));
            paint.SetFloat(trailId, swing > 0f ? Mathf.Lerp(12f, 170f, swing) : 0f);
            paint.SetFloat(showId, Mathf.Clamp01(age / 0.18f) * (1f - leave) * (0.62f + 0.38f * t));
            disc.SetPropertyBlock(paint);
        }
    }
}
