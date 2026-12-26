using UnityEngine;

namespace Ilhado
{
    public class StagFence : MonoBehaviour
    {
        const int columns = 14;
        const int rows = 5;
        const float lasts = 0.62f;

        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int flareId = Shader.PropertyToID("_Flare");
        static readonly int seedId = Shader.PropertyToID("_Seed");
        static readonly int lowId = Shader.PropertyToID("_Low");
        static readonly int midId = Shader.PropertyToID("_Mid");
        static readonly int highId = Shader.PropertyToID("_High");
        static readonly int riseId = Shader.PropertyToID("_Rise");
        static readonly int nearId = Shader.PropertyToID("_Near");

        readonly Vector3[] points = new Vector3[(columns + 1) * (rows + 1)];
        readonly Vector3[] normals = new Vector3[(columns + 1) * (rows + 1)];
        readonly Vector2[] uv = new Vector2[(columns + 1) * (rows + 1)];
        MeshRenderer body;
        Mesh mesh;
        MaterialPropertyBlock block;
        float age;
        float seed;

        public static StagFence Create(Material material)
        {
            var host = new GameObject("CervoCerca");
            var fence = host.AddComponent<StagFence>();
            fence.Build(material);
            return fence;
        }

        void Build(Material material)
        {
            var more = new Vector2[points.Length];
            var triangles = new int[columns * rows * 6];
            int t = 0;
            for (int c = 0; c <= columns; c++)
            {
                for (int r = 0; r <= rows; r++)
                {
                    int i = c * (rows + 1) + r;
                    more[i] = new Vector2(c / (float)columns, 0f);
                    if (c == columns || r == rows) continue;
                    triangles[t++] = i;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + rows + 1;
                    triangles[t++] = i + 1;
                    triangles[t++] = i + rows + 2;
                    triangles[t++] = i + rows + 1;
                }
            }
            mesh = new Mesh { name = "Cerca" };
            mesh.MarkDynamic();
            mesh.vertices = points;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.uv2 = more;
            mesh.triangles = triangles;
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            body = gameObject.AddComponent<MeshRenderer>();
            body.sharedMaterial = material;
            body.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            body.receiveShadows = false;
            block = new MaterialPropertyBlock();
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        public void Flash(Vector3 from, Vector3 to, float tall, float delay)
        {
            Vector3 along = TundraBossKit.Planar(to - from);
            float length = along.magnitude;
            Vector3 side = Vector3.Cross(Vector3.up, along.normalized);
            for (int c = 0; c <= columns; c++)
            {
                Vector3 foot = Vector3.Lerp(from, to, c / (float)columns);
                foot.y = BossWorld.TerrainHeight(foot);
                for (int r = 0; r <= rows; r++)
                {
                    int i = c * (rows + 1) + r;
                    points[i] = foot + Vector3.up * (tall * r / rows);
                    normals[i] = side;
                    uv[i] = new Vector2(length * c / columns, r / (float)rows);
                }
            }
            mesh.vertices = points;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.RecalculateBounds();
            seed = Random.value * 9f;
            age = -delay;
            gameObject.SetActive(true);
            Paint();
        }

        void Update()
        {
            age += Time.deltaTime;
            Paint();
            if (age >= lasts) gameObject.SetActive(false);
        }

        void Paint()
        {
            float t = Mathf.Clamp01(age / lasts);
            float power = age < 0f ? 0f : (1f - t) * (1f - t) * 1.05f * (0.78f + 0.22f * Mathf.Sin(age * 70f));
            block.SetFloat(powerId, Mathf.Clamp01(power));
            block.SetFloat(flareId, 0.6f * (1f - t));
            block.SetFloat(seedId, seed);
            block.SetVector(lowId, new Vector4(0.35f, 1.7f, 1.25f, 1f));
            block.SetVector(midId, new Vector4(0.25f, 1.3f, 1.2f, 1f));
            block.SetVector(highId, new Vector4(0.8f, 0.35f, 1.7f, 1f));
            block.SetVector(riseId, new Vector4(0.02f, 0.7f, 1.1f, 1f));
            block.SetVector(nearId, new Vector4(-1f, 7f, 0f, 0f));
            body.SetPropertyBlock(block);
        }
    }
}
