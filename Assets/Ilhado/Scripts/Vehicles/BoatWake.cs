using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class BoatWake : MonoBehaviour
    {
        const int most = 34;
        const float gap = 0.9f;
        const float life = 6.5f;

        struct Mark
        {
            public Vector3 point;
            public Vector3 side;
            public float age;
            public float force;
        }

        public Material material;

        readonly Mark[] marks = new Mark[most];
        readonly Vector3[] points = new Vector3[most * 4];
        readonly Vector2[] uvs = new Vector2[most * 4];
        readonly Color[] colors = new Color[most * 4];
        int count;
        float run;
        Mesh mesh;
        GameObject holder;

        public int markCount => count;

        void OnDisable() => Drop();

        void OnDestroy()
        {
            Drop();
            if (mesh != null) Destroy(mesh);
        }

        void Drop()
        {
            count = 0;
            if (holder != null) Destroy(holder);
            holder = null;
        }

        public void Tick(VehicleBoat boat, bool live, float step)
        {
            if (material == null) return;
            for (int i = 0; i < count; i++) marks[i].age += step;
            while (count > 0 && marks[count - 1].age > life) count--;
            Vector3 stern = boat.stern != null ? boat.stern.position : boat.transform.TransformPoint(new Vector3(0f, 0f, -boat.spec.length * 0.45f));
            bool moving = live && boat.speed > 1.1f && !boat.motion.Value.Has(VehicleMotion.flagAir);
            if (moving && (count == 0 || (Flat(stern) - marks[0].point).sqrMagnitude > gap * gap))
            {
                if (count > 0 && (Flat(stern) - marks[0].point).sqrMagnitude > 400f) count = 0;
                for (int i = Mathf.Min(count, most - 1); i > 0; i--) marks[i] = marks[i - 1];
                Vector3 way = boat.velocity;
                way.y = 0f;
                way.Normalize();
                run += gap;
                marks[0] = new Mark { point = Flat(stern), side = new Vector3(way.z, 0f, -way.x), force = Mathf.Clamp01(boat.speed / 12f) };
                count = Mathf.Min(count + 1, most);
            }
            if (count < 2)
            {
                if (holder != null && holder.activeSelf) holder.SetActive(false);
                return;
            }
            Draw(boat.spec.beam);
        }

        static Vector3 Flat(Vector3 point) => new Vector3(point.x, 0f, point.z);

        void Draw(float beam)
        {
            if (holder == null) Prepare();
            if (!holder.activeSelf) holder.SetActive(true);
            for (int i = 0; i < most; i++)
            {
                Mark mark = marks[Mathf.Min(i, count - 1)];
                float old = Mathf.Clamp01(mark.age / life);
                float inner = beam * 0.16f + mark.age * 0.2f;
                float outer = beam * 0.55f + mark.age * (0.45f + mark.force * 0.75f);
                float fade = (1f - old) * (1f - old) * Mathf.Lerp(0.35f, 0.95f, mark.force) * (i >= count - 1 ? 0f : 1f);
                for (int s = 0; s < 4; s++)
                {
                    float away = s == 0 ? -outer : s == 1 ? -inner : s == 2 ? inner : outer;
                    Vector3 point = mark.point + mark.side * away;
                    point.y = VehicleBoat.SurfaceAt(point.x, point.z) + 0.045f;
                    points[i * 4 + s] = point;
                    uvs[i * 4 + s] = new Vector2(s / 3f * 2f, (run - i * gap) * 0.22f);
                    colors[i * 4 + s] = new Color(1f, 1f, 1f, s == 0 || s == 3 ? 0f : fade);
                }
            }
            mesh.vertices = points;
            mesh.uv = uvs;
            mesh.colors = colors;
            mesh.RecalculateBounds();
        }

        void Prepare()
        {
            holder = new GameObject("Esteira");
            if (mesh == null)
            {
                mesh = new Mesh { name = "Esteira" };
                mesh.MarkDynamic();
                mesh.vertices = points;
                var indices = new int[(most - 1) * 18];
                int at = 0;
                for (int i = 0; i + 1 < most; i++)
                {
                    for (int s = 0; s < 3; s++)
                    {
                        int a = i * 4 + s;
                        indices[at++] = a;
                        indices[at++] = a + 1;
                        indices[at++] = a + 4;
                        indices[at++] = a + 1;
                        indices[at++] = a + 5;
                        indices[at++] = a + 4;
                    }
                }
                mesh.triangles = indices;
            }
            holder.AddComponent<MeshFilter>().sharedMesh = mesh;
            var view = holder.AddComponent<MeshRenderer>();
            view.sharedMaterial = material;
            view.shadowCastingMode = ShadowCastingMode.Off;
            view.receiveShadows = false;
        }
    }
}
