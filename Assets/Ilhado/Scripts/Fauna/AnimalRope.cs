using UnityEngine;

namespace Ilhado
{
    public class AnimalRope : MonoBehaviour
    {
        const int sides = 5;
        const int segments = 16;
        const float thickness = 0.012f;

        Mesh mesh;
        MeshRenderer shown;
        Vector3[] vertices;
        Vector3[] normals;
        float throwing;

        public static AnimalRope Make(Material material)
        {
            var thing = new GameObject("Corda");
            AnimalRope rope = thing.AddComponent<AnimalRope>();
            rope.Prepare(material);
            return rope;
        }

        void Prepare(Material material)
        {
            int count = (segments + 1) * sides;
            vertices = new Vector3[count];
            normals = new Vector3[count];
            var uvs = new Vector2[count];
            Vector2 tone = Palette.Uv(Swatch.Sand);
            for (int i = 0; i < count; i++) uvs[i] = tone;
            var triangles = new int[segments * sides * 6];
            int at = 0;
            for (int ring = 0; ring < segments; ring++)
            {
                for (int side = 0; side < sides; side++)
                {
                    int a = ring * sides + side;
                    int b = ring * sides + (side + 1) % sides;
                    triangles[at++] = a;
                    triangles[at++] = b;
                    triangles[at++] = a + sides;
                    triangles[at++] = b;
                    triangles[at++] = b + sides;
                    triangles[at++] = a + sides;
                }
            }
            mesh = new Mesh { name = "Corda" };
            mesh.MarkDynamic();
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            shown = gameObject.AddComponent<MeshRenderer>();
            shown.sharedMaterial = material;
            shown.enabled = false;
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        public void Hide()
        {
            throwing = 0f;
            if (shown.enabled) shown.enabled = false;
        }

        public void Lay(Vector3 from, Vector3 to, float slack, float dt)
        {
            throwing = Mathf.MoveTowards(throwing, 1f, dt * 4f);
            float reach = throwing * throwing * (3f - 2f * throwing);
            to = Vector3.Lerp(from, to, reach);
            transform.SetPositionAndRotation(from, Quaternion.identity);
            Vector3 span = to - from;
            float drop = Mathf.Max(0f, slack) * 0.5f + 0.04f;
            Vector3 arch = Vector3.up * (Mathf.Sin(reach * Mathf.PI) * 1.1f);
            for (int ring = 0; ring <= segments; ring++)
            {
                float t = ring / (float)segments;
                float sag = 4f * t * (1f - t);
                Vector3 center = span * t + Vector3.down * (sag * drop * reach) + arch * sag;
                Vector3 along = span + Vector3.down * (4f * (1f - 2f * t) * drop * reach);
                Vector3 side = Vector3.Cross(Vector3.up, along);
                side = side.sqrMagnitude > 0.0001f ? side.normalized : Vector3.right;
                Vector3 rise = Vector3.Cross(along, side).normalized;
                for (int i = 0; i < sides; i++)
                {
                    float angle = i * Mathf.PI * 2f / sides;
                    Vector3 way = side * Mathf.Cos(angle) + rise * Mathf.Sin(angle);
                    vertices[ring * sides + i] = center + way * thickness;
                    normals[ring * sides + i] = way;
                }
            }
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.RecalculateBounds();
            shown.enabled = true;
        }
    }
}
