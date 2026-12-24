using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class MoleProjector : MonoBehaviour, IPoolable
    {
        static readonly int heatId = Shader.PropertyToID("_Heat");
        static readonly int openId = Shader.PropertyToID("_Open");
        static readonly int seedId = Shader.PropertyToID("_Seed");
        static readonly int fadeId = Shader.PropertyToID("_Fade");
        static readonly List<Vector3> points = new List<Vector3>(700);
        static readonly List<Vector3> normals = new List<Vector3>(700);
        static readonly List<Vector2> coordinates = new List<Vector2>(700);
        static readonly List<int> indices = new List<int>(3600);

        public MeshFilter filter;
        public Renderer body;
        public Vector2 half = Vector2.one;
        public int cells = 14;
        public float reach = 1.4f;
        public float lift = 0.014f;
        public bool wall;
        public bool round = true;
        public float heat;
        public float coolSeconds = 12f;
        public float open = 1f;
        public float openSeconds;

        MaterialPropertyBlock block;
        Mesh mesh;
        bool fitted;
        bool cold;
        bool driven;
        float age;
        float seed;
        float heatNow;
        float openNow;

        public void OnSpawned()
        {
            fitted = false;
            cold = false;
            driven = false;
            age = 0f;
            seed = Mathf.Repeat(transform.position.x * 3.7f + transform.position.z * 5.1f, 61f);
            if (body != null) body.enabled = false;
        }

        public void OnDespawned()
        {
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        public void Drive(float openShare, float heatShare)
        {
            driven = true;
            if (!fitted) Fit();
            openNow = openShare;
            heatNow = heatShare;
            Paint();
        }

        void LateUpdate()
        {
            if (!fitted) Fit();
            if (driven || cold) return;
            age += Time.deltaTime;
            heatNow = heat * Mathf.Exp(-age * 3f / Mathf.Max(0.1f, coolSeconds));
            openNow = openSeconds > 0f ? open * Mathf.Clamp01(age / openSeconds) : open;
            if (age > coolSeconds * 1.6f)
            {
                heatNow = 0f;
                cold = true;
            }
            Paint();
        }

        void Paint()
        {
            block ??= new MaterialPropertyBlock();
            block.SetFloat(heatId, heatNow);
            block.SetFloat(openId, openNow);
            block.SetFloat(seedId, seed);
            block.SetFloat(fadeId, 1f);
            body.enabled = mesh != null && mesh.vertexCount > 0 && (openNow > 0.004f || heatNow > 0.01f);
            body.SetPropertyBlock(block);
        }

        void Fit()
        {
            fitted = true;
            Transform place = transform;
            Vector3 normal = wall ? place.forward : place.up;
            points.Clear();
            normals.Clear();
            coordinates.Clear();
            indices.Clear();
            float size = Mathf.Max(0.01f, place.lossyScale.x);
            float jump = 2.2f * Mathf.Max(half.x, half.y) * size / cells + 0.2f;
            for (int j = 0; j <= cells; j++)
            {
                for (int i = 0; i <= cells; i++)
                {
                    var uv = new Vector2(i * 2f / cells - 1f, j * 2f / cells - 1f);
                    Vector3 local = wall ? new Vector3(uv.x * half.x, uv.y * half.y, 0f) : new Vector3(uv.x * half.x, 0f, uv.y * half.y);
                    Vector3 flat = place.TransformPoint(local);
                    RaycastHit hit = default;
                    bool found = (!round || uv.sqrMagnitude < 1.35f) && Physics.Raycast(flat + normal * reach, -normal, out hit, reach * 2f, Layers.worldMask, QueryTriggerInteraction.Ignore) && Vector3.Dot(hit.normal, normal) > 0.12f;
                    points.Add(found ? place.InverseTransformPoint(hit.point + hit.normal * lift) : Vector3.positiveInfinity);
                    normals.Add(found ? place.InverseTransformDirection(hit.normal) : Vector3.up);
                    coordinates.Add(uv);
                }
            }
            int row = cells + 1;
            for (int j = 0; j < cells; j++)
            {
                for (int i = 0; i < cells; i++)
                {
                    int a = j * row + i;
                    Join(a, a + row, a + row + 1, jump / size);
                    Join(a, a + row + 1, a + 1, jump / size);
                }
            }
            for (int i = 0; i < points.Count; i++)
            {
                if (float.IsInfinity(points[i].x)) points[i] = Vector3.zero;
            }
            if (mesh == null)
            {
                mesh = new Mesh { name = "Marca" };
                filter.sharedMesh = mesh;
            }
            mesh.Clear();
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, coordinates);
            mesh.SetTriangles(indices, 0, true);
        }

        void Join(int a, int b, int c, float jump)
        {
            if (float.IsInfinity(points[a].x) || float.IsInfinity(points[b].x) || float.IsInfinity(points[c].x)) return;
            float limit = jump * jump;
            if ((points[a] - points[b]).sqrMagnitude > limit * 2f || (points[b] - points[c]).sqrMagnitude > limit * 2f || (points[c] - points[a]).sqrMagnitude > limit * 2f) return;
            indices.Add(a);
            indices.Add(b);
            indices.Add(c);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            points.Clear();
            normals.Clear();
            coordinates.Clear();
            indices.Clear();
        }
    }
}
