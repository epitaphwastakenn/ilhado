using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public sealed class CropField : MonoBehaviour
    {
        const float stubble = 0.075f;
        const float regrowRange = 45f;

        static readonly List<CropField> fields = new List<CropField>();

        readonly List<Vector3> points = new List<Vector3>();
        readonly List<Vector3> normals = new List<Vector3>();
        readonly List<Vector2> paints = new List<Vector2>();
        PoiPatchPart[] plants = new PoiPatchPart[0];
        bool[] cut = new bool[0];
        Vector3[] fullPoints;
        Vector3[] fullNormals;
        Vector2[] fullPaints;
        Mesh mesh;
        Bounds area;
        float regrowAt;
        float checkAt;
        int cutCount;

        public static IReadOnlyList<CropField> all => fields;
        public int plantCount => plants.Length;
        public int cutPlants => cutCount;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => fields.Clear();

        public void Sow(Mesh source, List<PoiPatchPart> parts)
        {
            mesh = source;
            plants = parts.ToArray();
            cut = new bool[plants.Length];
            area = source.bounds;
            enabled = false;
            fields.Add(this);
        }

        void OnDestroy() => fields.Remove(this);

        public static int Reap(Vector3 center, Quaternion rotation, Vector3 half)
        {
            float reach = half.magnitude + 0.5f;
            int total = 0;
            for (int i = 0; i < fields.Count; i++)
            {
                CropField field = fields[i];
                if (field != null && field.area.SqrDistance(center) < reach * reach) total += field.Cut(center, rotation, half);
            }
            return total;
        }

        int Cut(Vector3 center, Quaternion rotation, Vector3 half)
        {
            if (cutCount == plants.Length) return 0;
            Quaternion back = Quaternion.Inverse(rotation);
            int taken = 0;
            for (int i = 0; i < plants.Length; i++)
            {
                if (cut[i]) continue;
                Vector3 local = back * (plants[i].foot + Vector3.up * 0.4f - center);
                if (Mathf.Abs(local.x) > half.x || Mathf.Abs(local.y) > half.y || Mathf.Abs(local.z) > half.z) continue;
                if (taken == 0) Open();
                cut[i] = true;
                taken++;
                Flatten(plants[i], i);
            }
            if (taken == 0) return 0;
            cutCount += taken;
            Upload();
            regrowAt = Time.time + (Game.world != null ? Game.world.cycleLength : 1800f);
            enabled = true;
            return taken;
        }

        void Open()
        {
            if (fullPoints != null) return;
            mesh.GetVertices(points);
            mesh.GetNormals(normals);
            mesh.GetUVs(0, paints);
            fullPoints = points.ToArray();
            fullNormals = normals.ToArray();
            fullPaints = paints.ToArray();
        }

        void Flatten(PoiPatchPart plant, int index)
        {
            Vector2 paint = Palette.Uv(index % 3 == 0 ? PoiTones.Dark(plant.tone) : plant.tone);
            int end = Mathf.Min(points.Count, plant.first + plant.count);
            for (int i = plant.first; i < end; i++)
            {
                Vector3 offset = points[i] - plant.foot;
                points[i] = plant.foot + new Vector3(offset.x * 1.12f, Mathf.Min(offset.y * stubble + 0.012f, 0.16f), offset.z * 1.12f);
                normals[i] = Vector3.up;
                paints[i] = paint;
            }
        }

        void Upload()
        {
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, paints);
        }

        void Update()
        {
            if (Time.time < checkAt) return;
            checkAt = Time.time + 5f;
            if (Time.time < regrowAt || fullPoints == null) return;
            PlayerAgent local = Game.localPlayer;
            if (local != null && area.SqrDistance(local.transform.position) < regrowRange * regrowRange) return;
            points.Clear();
            points.AddRange(fullPoints);
            normals.Clear();
            normals.AddRange(fullNormals);
            paints.Clear();
            paints.AddRange(fullPaints);
            Upload();
            System.Array.Clear(cut, 0, cut.Length);
            cutCount = 0;
            enabled = false;
        }
    }
}
