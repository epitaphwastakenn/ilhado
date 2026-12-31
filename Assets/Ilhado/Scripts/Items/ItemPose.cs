using UnityEngine;

namespace Ilhado
{
    public static class ItemPose
    {
        const float smallest = 0.2f;
        const float largestBoost = 1.6f;

        public static Bounds Rest(ItemDefinition item, Mesh mesh, out Quaternion rotation)
        {
            Bounds bounds = mesh.bounds;
            rotation = Quaternion.identity;
            WeaponDefinition weapon = item != null ? item.weapon : null;
            if (weapon != null && weapon.weaponClass != WeaponClass.Throwable || FishingRod.Holds(item))
            {
                Vector3 size = bounds.size;
                if (size.x < size.y && size.x <= size.z) rotation = Quaternion.Euler(0f, 0f, 90f);
                else if (size.z < size.y) rotation = Quaternion.Euler(90f, 0f, 0f);
            }
            Bounds turned = Turn(bounds, rotation);
            if (turned.size.x <= turned.size.z * 1.05f) return turned;
            rotation = Quaternion.Euler(0f, 90f, 0f) * rotation;
            return Turn(bounds, rotation);
        }

        public static Bounds Place(Transform target, ItemDefinition item, Mesh mesh)
        {
            Bounds bounds = Rest(item, mesh, out Quaternion rotation);
            float boost = Mathf.Clamp(smallest / Mathf.Max(0.01f, Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z)), 1f, largestBoost);
            bounds = new Bounds(bounds.center * boost, bounds.size * boost);
            target.localScale = Vector3.one * boost;
            target.localRotation = rotation;
            target.localPosition = new Vector3(-bounds.center.x, -bounds.min.y, -bounds.center.z);
            return bounds;
        }

        static Bounds Turn(Bounds bounds, Quaternion rotation)
        {
            Vector3 center = rotation * bounds.center;
            Vector3 x = rotation * new Vector3(bounds.extents.x, 0f, 0f);
            Vector3 y = rotation * new Vector3(0f, bounds.extents.y, 0f);
            Vector3 z = rotation * new Vector3(0f, 0f, bounds.extents.z);
            var extents = new Vector3(Mathf.Abs(x.x) + Mathf.Abs(y.x) + Mathf.Abs(z.x), Mathf.Abs(x.y) + Mathf.Abs(y.y) + Mathf.Abs(z.y), Mathf.Abs(x.z) + Mathf.Abs(y.z) + Mathf.Abs(z.z));
            return new Bounds(center, extents * 2f);
        }
    }
}
