using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class GroundLean
    {
        public const float steepest = 0.9f;
        const float hubHeight = 0.69f;

        static readonly RaycastHit[] hits = new RaycastHit[12];

        public static Quaternion Of(Transform root)
        {
            int count = Physics.RaycastNonAlloc(root.position + Vector3.up * 0.4f, Vector3.down, hits, 1.2f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            float closest = float.MaxValue;
            Vector3 normal = Vector3.up;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].distance >= closest || hits[i].collider.transform.IsChildOf(root)) continue;
                closest = hits[i].distance;
                normal = hits[i].collider.GetComponentInParent<StructurePiece>() != null ? Vector3.up : hits[i].normal;
            }
            if (normal.y > 0.999f || normal.y < 0.6f) return Quaternion.identity;
            return Quaternion.FromToRotation(Vector3.up, Quaternion.Inverse(root.rotation) * normal);
        }

        public static void Level(Transform tripod, Quaternion lean)
        {
            Vector3 hub = Vector3.up * hubHeight;
            tripod.SetLocalPositionAndRotation(hub - lean * hub, lean);
        }

        public static void Fit(Transform root, string id)
        {
            Transform visual = root.Find("Visual");
            if (visual == null) return;
            Quaternion lean = Of(root);
            if (id != Defenses.sentryId) visual.localRotation = lean;
            else if (visual.Find("Tripe") is Transform tripod) Level(tripod, lean);
        }
    }
}
