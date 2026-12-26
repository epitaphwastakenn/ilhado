using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class SlashRibbon : MonoBehaviour
    {
        struct Sample
        {
            public Vector3 root;
            public Vector3 tip;
            public float age;
            public float way;
            public bool cut;
        }

        const int capacity = 72;
        const int columns = 4;
        const int maxSteps = 14;

        public MeshFilter filter;
        public MeshRenderer body;

        readonly Sample[] samples = new Sample[capacity];
        readonly Vector3[] points = new Vector3[capacity * columns];
        readonly Color[] colors = new Color[capacity * columns];
        readonly Vector4[] tracks = new Vector4[capacity * columns];
        readonly int[] triangles = new int[(capacity - 1) * (columns - 1) * 6];
        Mesh mesh;
        Material plain;
        Material worn;
        int count;
        bool feeding;

        void Awake()
        {
            mesh = new Mesh { name = "Rastro" };
            mesh.MarkDynamic();
            filter.sharedMesh = mesh;
            plain = body.sharedMaterial;
            worn = plain;
            body.enabled = false;
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
        }

        public void Wear(Material look)
        {
            if (look == null) look = plain;
            if (worn == look) return;
            worn = look;
            body.sharedMaterial = look;
            Clear();
        }

        public void Clear()
        {
            count = 0;
            feeding = false;
            if (body != null) body.enabled = false;
        }

        public void Step(Vector3 root, Vector3 tip, bool emit, float life, Color hot, Color cold, float dt)
        {
            for (int i = 0; i < count; i++) samples[i].age += dt;
            while (count > 0 && samples[count - 1].age > life) count--;
            if (emit) Feed(root, tip, dt);
            feeding = emit;
            Draw(life, hot, cold);
        }

        void Feed(Vector3 root, Vector3 tip, float dt)
        {
            if (!feeding || count == 0)
            {
                Push(root, tip, 0f, count > 0);
                return;
            }
            Sample last = samples[0];
            Vector3 before = last.tip - last.root;
            Vector3 after = tip - root;
            int steps = Mathf.Clamp(Mathf.CeilToInt(Mathf.Max(Vector3.Angle(before, after) / 9f, Vector3.Distance(last.tip, tip) / 0.14f)), 1, maxSteps);
            for (int i = 1; i <= steps; i++)
            {
                float k = i / (float)steps;
                Vector3 hand = Vector3.Lerp(last.root, root, k);
                Push(hand, hand + Vector3.Slerp(before, after, k), dt * (1f - k), false);
            }
        }

        void Push(Vector3 root, Vector3 tip, float age, bool cut)
        {
            int keep = Mathf.Min(count, capacity - 1);
            for (int i = keep; i > 0; i--) samples[i] = samples[i - 1];
            samples[0] = new Sample { root = root, tip = tip, age = age, way = keep > 0 ? samples[1].way + Vector3.Distance(samples[1].tip, tip) : 0f };
            if (cut && keep > 0) samples[1].cut = true;
            count = keep + 1;
        }

        void Draw(float life, Color hot, Color cold)
        {
            bool visible = count > 1;
            if (body.enabled != visible) body.enabled = visible;
            if (!visible) return;
            int index = 0;
            for (int i = 0; i < count; i++)
            {
                Sample sample = samples[i];
                float fade = Mathf.Clamp01(1f - sample.age / life);
                for (int c = 0; c < columns; c++)
                {
                    float k = c / (columns - 1f);
                    int at = i * columns + c;
                    points[at] = Vector3.LerpUnclamped(sample.root, sample.tip, k);
                    Color color = Color.Lerp(cold, hot, k * k * fade);
                    color.a = hot.a * fade * fade * Mathf.Lerp(0.05f, 1f, k * k);
                    if (worn == plain)
                    {
                        colors[at] = color;
                        continue;
                    }
                    colors[at] = new Color(color.r, color.g, color.b, hot.a);
                    tracks[at] = new Vector4(sample.age / life, k, sample.way, 0f);
                }
                if (i == 0 || sample.cut) continue;
                for (int c = 0; c < columns - 1; c++)
                {
                    int a = (i - 1) * columns + c;
                    int b = i * columns + c;
                    triangles[index++] = a;
                    triangles[index++] = b;
                    triangles[index++] = a + 1;
                    triangles[index++] = a + 1;
                    triangles[index++] = b;
                    triangles[index++] = b + 1;
                }
            }
            mesh.Clear();
            mesh.SetVertices(points, 0, count * columns);
            mesh.SetColors(colors, 0, count * columns);
            if (worn != plain) mesh.SetUVs(0, tracks, 0, count * columns);
            mesh.SetTriangles(triangles, 0, index, 0, false);
            mesh.bounds = new Bounds(points[0], Vector3.one * 24f);
        }

        public void Dress(int layer)
        {
            gameObject.layer = layer;
            body.shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}
