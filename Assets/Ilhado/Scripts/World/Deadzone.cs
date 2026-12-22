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

        public static bool guestsAllowed = true;

        public static bool exists { get; private set; }
        public static Vector3 center { get; private set; }
        public static float radius { get; private set; }
        public static float yaw { get; private set; }
        public static Biome biome { get; private set; }
        public static DeadzoneSet set { get; set; }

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

        public static bool Contains(Vector3 point, float margin)
        {
            if (!exists) return false;
            float x = point.x - center.x;
            float z = point.z - center.z;
            float reach = radius + margin;
            return x * x + z * z < reach * reach;
        }

        public static float Distance(Vector3 point) => exists ? new Vector2(point.x - center.x, point.z - center.z).magnitude : float.MaxValue;

        public static float Exposure01(Vector3 point)
        {
            if (!exists) return 0f;
            return Mathf.Clamp01((radius - Distance(point)) / Mathf.Max(1f, radius * 0.35f)) * Height01(point);
        }

        public static float Height01(Vector3 point) => exists ? 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(ceiling * 0.5f, ceiling, point.y - center.y)) : 0f;

        public static bool Irradiates(Vector3 point) => Approaches(point, 0f);

        public static bool Approaches(Vector3 point, float margin) => Contains(point, margin) && point.y - center.y < ceiling + margin;

        public static Vector3 Local(Vector3 point) => Quaternion.Euler(0f, -yaw, 0f) * (point - center);

        public static Vector3 World(Vector3 local) => center + Quaternion.Euler(0f, yaw, 0f) * local;

        public static float DarknessAt(Vector3 point) => exists && set != null && Contains(point, 0f) ? set.DarknessAt(Local(point)) : 0f;

        public static bool Wearing(PlayerAgent player)
        {
            if (player == null || player.inventory == null || player.inventory.model == null || Game.items == null) return false;
            ItemStack mask = player.inventory.model.Equipped(EquipSlot.Mask);
            return !mask.isEmpty && mask.item == Game.items.IndexOf(maskId);
        }
    }
}
