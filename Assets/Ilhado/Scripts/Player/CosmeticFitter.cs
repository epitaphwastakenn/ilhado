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

        const float headReach = 0.25f;
        const float chestReach = 0.24f;
        const float waistReach = 0.24f;
        const float waistHeight = 0.93f;

        static readonly Vector3 backContact = new Vector3(0f, 1.2f, -0.17f);
        static readonly Dictionary<int, Cut> cuts = new Dictionary<int, Cut>();
        static readonly List<Vector3> points = new List<Vector3>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => cuts.Clear();

        public static int KeyFor(CosmeticSlot slot, int variant, in CharacterProfile profile)
        {
            int face = slot == CosmeticSlot.Hat ? profile[Trait.FaceShape] : 0;
            return (int)slot | variant << 4 | profile[Trait.Body] << 12 | face << 20;
        }

        static bool Plain(int key) => key >> 12 == 0;

        public static Mesh Rent(int key, CosmeticSlot slot, Mesh source, in CharacterProfile profile)
        {
            if (Plain(key) || !source.isReadable) return source;
            if (!cuts.TryGetValue(key, out Cut cut)) cuts[key] = cut = new Cut { mesh = Shape(slot, source, CharacterMorph.For(profile)) };
            cut.users++;
            return cut.mesh;
        }

        public static void Return(int key)
        {
            if (!cuts.TryGetValue(key, out Cut cut) || --cut.users > 0) return;
            cuts.Remove(key);
            Object.Destroy(cut.mesh);
        }

        static Mesh Shape(CosmeticSlot slot, Mesh source, CharacterMorph morph)
        {
            Mesh copy = Object.Instantiate(source);
            copy.name = source.name + "Ajustado";
            copy.GetVertices(points);
            for (int i = 0; i < points.Count; i++) points[i] = Move(slot, points[i], morph);
            copy.SetVertices(points);
            copy.RecalculateBounds();
            copy.UploadMeshData(true);
            return copy;
        }

        public static Vector3 Move(CosmeticSlot slot, Vector3 point, in CharacterMorph morph)
        {
            if (slot == CosmeticSlot.Hat) return point + Shift(new Vector3(Mathf.Clamp(point.x, -headReach, headReach), point.y, point.z), new PieceSkin { head = 1f }, morph);
            var torso = new PieceSkin { torso = 1f };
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

        static Vector3 Shift(Vector3 point, in PieceSkin skin, in CharacterMorph morph) => morph.Point(point, skin) - point;
    }
}
