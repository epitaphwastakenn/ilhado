using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class GroundCircle : MonoBehaviour, IPoolable
    {
        static readonly int colorId = Shader.PropertyToID("_Color");
        static readonly int circleId = Shader.PropertyToID("_Circle");
        static readonly int growId = Shader.PropertyToID("_Grow");
        static readonly int fillId = Shader.PropertyToID("_Fill");
        static readonly int edgeId = Shader.PropertyToID("_Edge");
        static readonly int marksId = Shader.PropertyToID("_Marks");

        static readonly List<Vector3> points = new List<Vector3>(1200);
        static readonly List<Vector2> coordinates = new List<Vector2>(1200);
        static readonly List<int> indices = new List<int>(1200);

        public MeshFilter filter;
        public Renderer body;
        public float curtain = 1.4f;

        MaterialPropertyBlock block;
        Mesh mesh;
        Vector4 circle;
        bool sunken;

        public void OnSpawned()
        {
            circle = Vector4.zero;
            Paint(Color.clear, 0f, 0f, 0f, 0f);
        }

        public void OnDespawned()
        {
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        public void Place(Vector3 center, float radius, bool underground = false)
        {
            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            transform.localScale = Vector3.one;
            var next = new Vector4(center.x, center.y, center.z, radius);
            if ((next - circle).sqrMagnitude < 0.0004f && sunken == underground || Game.terrain == null) return;
            circle = next;
            sunken = underground;
            if (mesh == null)
            {
                mesh = new Mesh { name = "CirculoNoChao" };
                mesh.MarkDynamic();
                filter.sharedMesh = mesh;
            }
            if (underground) Game.terrain.FillCaveCircle(center, radius, curtain * 0.3f, points, coordinates, indices);
            else Game.terrain.FillCircle(center, radius, curtain, points, coordinates, indices);
            mesh.Clear();
            mesh.SetVertices(points);
            mesh.SetUVs(0, coordinates);
            mesh.SetTriangles(indices, 0, true);
        }

        public void Paint(Color color, float grow, float fill, float edge, float marks)
        {
            if (body == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetColor(colorId, color);
            block.SetVector(circleId, circle);
            block.SetFloat(growId, grow);
            block.SetFloat(fillId, fill);
            block.SetFloat(edgeId, edge);
            block.SetFloat(marksId, marks);
            body.SetPropertyBlock(block);
        }

        public void Warn(Color color, float age, float duration, float linger)
        {
            float t = Mathf.Clamp01(age / Mathf.Max(0.05f, duration));
            if (age < duration)
            {
                float pulse = Mathf.Sin(age * 11f * (1f + t)) * 0.5f + 0.5f;
                Paint(color, Mathf.Max(0.02f, t * t * (3f - 2f * t)), 0.3f * (0.55f + 0.45f * t) + pulse * 0.06f, 0.9f * (0.7f + 0.3f * pulse), 0f);
                return;
            }
            if (age < duration + linger)
            {
                float pulse = Mathf.Sin(age * 22f) * 0.5f + 0.5f;
                Paint(color, 1f, Mathf.Lerp(0.4f, 0.1f, (age - duration) * 4f) + pulse * 0.05f, 1f, 0f);
                return;
            }
            float fade = Mathf.Clamp01(1f - (age - duration - linger) / 0.45f);
            Paint(color, 1f, 0.12f * fade, fade, 0f);
        }
    }
}
