using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CosmeticFitter
    {
        sealed class Cut
        {
            public Mesh mesh;
            public int users;
        }

        const float liftStep = 0.003f;
        const int mostSteps = 24;
        const float headReach = 0.25f;
        const float chestReach = 0.24f;
        const float chestDepth = 0.19f;
        const float waistReach = 0.24f;
        const float waistHeight = 0.93f;

        static readonly Vector3 backContact = new Vector3(0f, 1.2f, -0.17f);
        static readonly Dictionary<int, Cut> cuts = new Dictionary<int, Cut>();
        static readonly List<Vector3> points = new List<Vector3>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => cuts.Clear();

        public static int KeyFor(CosmeticSlot slot, int variant, in CharacterProfile profile, float lift = 0f)
        {
            int face = slot == CosmeticSlot.Hat ? profile[Trait.FaceShape] : 0;
            return (int)slot | variant << 4 | profile[Trait.Body] << 12 | profile[Trait.Silhouette] << 16 | face << 20 | Steps(lift) << 24;
        }

        static int Steps(float lift) => Mathf.Clamp(Mathf.CeilToInt(lift / liftStep), 0, mostSteps);

        static bool Plain(int key) => key >> 12 == 0 && (key & 15) != (int)CosmeticSlot.Waist;

        public static Mesh Rent(int key, CosmeticSlot slot, Mesh source, in CharacterProfile profile, float lift = 0f)
        {
            if (Plain(key) || !source.isReadable) return source;
            if (!cuts.TryGetValue(key, out Cut cut)) cuts[key] = cut = new Cut { mesh = Shape(slot, source, CharacterMorph.For(profile), Steps(lift) * liftStep) };
            cut.users++;
            return cut.mesh;
        }

        public static void Return(int key)
        {
            if (!cuts.TryGetValue(key, out Cut cut) || --cut.users > 0) return;
            cuts.Remove(key);
            Object.Destroy(cut.mesh);
        }

        static Mesh Shape(CosmeticSlot slot, Mesh source, CharacterMorph morph, float lift)
        {
            Mesh copy = Object.Instantiate(source);
            copy.name = source.name + "Ajustado";
            copy.GetVertices(points);
            for (int i = 0; i < points.Count; i++) points[i] = Move(slot, lift > 0f ? Raise(points[i], lift) : points[i], morph);
            copy.SetVertices(points);
            copy.RecalculateBounds();
            copy.UploadMeshData(true);
            return copy;
        }

        static Vector3 Raise(Vector3 point, float lift)
        {
            float across = point.x / 0.232f;
            float ahead = (point.z - 0.01f) / 0.158f;
            Vector3 away = new Vector3(across * Mathf.Abs(across) / 0.232f, 0f, ahead * Mathf.Abs(ahead) / 0.158f).normalized;
            Vector3 crest = (Vector3.up * 1.3f + away * 0.5f).normalized;
            float high = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.31f, 1.36f, point.y)) * (1f - Mathf.InverseLerp(0.1f, 0.15f, Mathf.Abs(point.z)));
            return point + Vector3.Slerp(away, crest, high) * lift;
        }

        public static Vector3 Move(CosmeticSlot slot, Vector3 point, in CharacterMorph morph)
        {
            if (slot == CosmeticSlot.Hat) return point + Shift(new Vector3(Mathf.Clamp(point.x, -headReach, headReach), point.y, point.z), new PieceSkin { head = 1f }, morph);
            var torso = new PieceSkin { torso = 1f };
            if (slot == CosmeticSlot.Chest)
            {
                var on = new Vector3(Mathf.Clamp(point.x, -chestReach, chestReach), point.y, Mathf.Clamp(point.z, -chestDepth, chestDepth));
                return point + Shift(on, torso, morph);
            }
            if (slot == CosmeticSlot.Back)
            {
                Vector3 near = Shift(new Vector3(Mathf.Clamp(point.x, -chestReach, chestReach), point.y, point.z), torso, morph);
                return point + Vector3.Lerp(near, Shift(backContact, torso, morph), Mathf.InverseLerp(-0.16f, -0.21f, point.z));
            }
            float reach = Mathf.Sqrt(point.x * point.x + point.z * point.z);
            if (reach <= waistReach) return point + Shift(point, torso, morph);
            float pull = waistReach / reach;
            float height = Mathf.Lerp(point.y, waistHeight, Mathf.InverseLerp(waistReach, waistReach + 0.1f, reach));
            return point + Shift(new Vector3(point.x * pull, height, point.z * pull), torso, morph);
        }

        public static float CapeRoom(Mesh cape, Vector3 pivot, Mesh waist)
        {
            const float gap = 0.05f;
            const float most = 20f;
            const float nearBody = -0.12f;
            if (!cape.isReadable || !waist.isReadable) return 0f;
            float inner = -1f;
            cape.GetVertices(points);
            foreach (Vector3 p in points) if (p.y > 0.75f && p.y < 1f && Mathf.Abs(p.x) < 0.15f && p.z < nearBody) inner = Mathf.Max(inner, p.z);
            if (inner <= -1f) return 0f;
            float angle = 0f;
            waist.GetVertices(points);
            foreach (Vector3 p in points)
            {
                float over = inner - p.z + gap;
                if (over > 0f && p.y < pivot.y - 0.15f) angle = Mathf.Max(angle, Mathf.Atan2(over, pivot.y - p.y) * Mathf.Rad2Deg);
            }
            return Mathf.Min(angle, most);
        }

        static Vector3 Shift(Vector3 point, in PieceSkin skin, in CharacterMorph morph) => morph.Point(point, skin) - point;
    }
}
