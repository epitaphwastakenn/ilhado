using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class Deadzone
    {
        public const string maskId = "mascara_gas";
        public const float buildMargin = 10f;
        public const float ceiling = 58f;
        const float doseDepth = 21.7f;

        public static bool guestsAllowed = true;

        public static bool exists { get; private set; }
        public static Vector3 center { get; private set; }
        public static float radius { get; private set; }
        public static float yaw { get; private set; }
        public static Biome biome { get; private set; }
        public static DeadzoneSet set { get; private set; }
        public static bool wide => radius > DeadzoneGround.radius + 1f;
        public static IReadOnlyList<Vector3> annexes => lobes;
        public static IReadOnlyList<Shelter> shelters => sets;

        public struct Shelter
        {
            public DeadzoneSet set;
            public Vector3 position;
            public float yaw;
            public float reach;

            public Vector3 Local(Vector3 point) => Quaternion.Euler(0f, -yaw, 0f) * (point - position);

            public Vector3 World(Vector3 local) => position + Quaternion.Euler(0f, yaw, 0f) * local;
        }

        static readonly List<Vector3> lobes = new List<Vector3>();
        static readonly List<Shelter> sets = new List<Shelter>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            guestsAllowed = true;
            Clear();
        }

        public static void Clear()
        {
            exists = false;
            center = Vector3.zero;
            radius = 0f;
            yaw = 0f;
            set = null;
            lobes.Clear();
            sets.Clear();
            SecretSpots.ClearPieces();
        }

        public static void Annex(Vector3 position, float size) => lobes.Add(new Vector3(position.x, position.z, size));

        public static void Adopt(DeadzoneSet place, Vector3 position, float facing, float reach)
        {
            if (place == null) return;
            if (set == null) set = place;
            sets.Add(new Shelter { set = place, position = position, yaw = facing, reach = reach });
        }

        public static void Place(Vector3 position, float size)
        {
            exists = true;
            center = position;
            radius = size;
        }

        public static void Place(Vector3 position, float size, float facing, Biome theme)
        {
            Place(position, size);
            yaw = facing;
            biome = theme;
        }

        public static float Depth(Vector3 point)
        {
            if (!exists) return float.MinValue;
            float depth = radius - Distance(point);
            for (int i = 0; i < lobes.Count; i++)
            {
                float x = point.x - lobes[i].x;
                float z = point.z - lobes[i].y;
                depth = Mathf.Max(depth, lobes[i].z - Mathf.Sqrt(x * x + z * z));
            }
            return depth;
        }

        public static bool Contains(Vector3 point, float margin) => exists && Depth(point) > -margin;

        public static float Distance(Vector3 point) => exists ? new Vector2(point.x - center.x, point.z - center.z).magnitude : float.MaxValue;

        public static float Exposure01(Vector3 point)
        {
            if (!exists || Clean(point)) return 0f;
            return Mathf.Clamp01(Depth(point) / doseDepth) * Height01(point);
        }

        public static float Height01(Vector3 point) => exists ? 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ceiling * 0.5f, ceiling, point.y - center.y)) : 0f;

        public static bool Irradiates(Vector3 point) => Approaches(point, 0f) && !Clean(point);

        public static bool Clean(Vector3 point)
        {
            for (int i = 0; i < sets.Count; i++)
            {
                Shelter shelter = sets[i];
                if (shelter.set != null && shelter.set.cleans.Length > 0 && shelter.set.CleanAt(shelter.Local(point))) return true;
            }
            return false;
        }

        public static bool Sealed(Vector3 point, float margin)
        {
            for (int i = 0; i < sets.Count; i++)
            {
                Shelter shelter = sets[i];
                if (shelter.set == null || shelter.set.cleans.Length + shelter.set.secrets.Length == 0) continue;
                float x = point.x - shelter.position.x;
                float z = point.z - shelter.position.z;
                if (x * x + z * z < shelter.reach * shelter.reach && shelter.set.SealedAt(shelter.Local(point), margin)) return true;
            }
            return false;
        }

        public static bool Approaches(Vector3 point, float margin) => Contains(point, margin) && point.y - center.y < ceiling + margin;

        public static Vector3 Local(Vector3 point) => Quaternion.Euler(0f, -yaw, 0f) * (point - center);

        public static Vector3 World(Vector3 local) => center + Quaternion.Euler(0f, yaw, 0f) * local;

        public static float DarknessAt(Vector3 point)
        {
            float dark = 0f;
            for (int i = 0; i < sets.Count; i++)
            {
                Shelter shelter = sets[i];
                if (shelter.set == null) continue;
                float x = point.x - shelter.position.x;
                float z = point.z - shelter.position.z;
                if (x * x + z * z < shelter.reach * shelter.reach) dark = Mathf.Max(dark, shelter.set.DarknessAt(shelter.Local(point)));
            }
            return dark;
        }

        public static bool Wearing(PlayerAgent player)
        {
            if (player == null || player.inventory == null || player.inventory.model == null || Game.items == null) return false;
            ItemStack mask = player.inventory.model.Equipped(EquipSlot.Mask);
            return !mask.isEmpty && mask.item == Game.items.IndexOf(maskId);
        }
    }
}
