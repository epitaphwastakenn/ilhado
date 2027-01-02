using UnityEngine;

namespace Ilhado
{
    public partial class VehicleBoat
    {
        const float guardRise = 1.05f;
        const float sailRise = 1.5f;
        const float guardGirth = 0.06f;

        void RaiseGuards()
        {
            if (!spec.deck || hull == null) return;
            MeshCollider[] parts = hull.GetComponentsInChildren<MeshCollider>(true);
            for (int i = 0; i < parts.Length; i++)
            {
                Mesh mesh = parts[i].sharedMesh;
                if (mesh == null || !parts[i].name.StartsWith("Borda")) continue;
                Bounds edge = mesh.bounds;
                if (edge.max.y < spec.board - 0.05f) continue;
                bool cross = Mathf.Abs(edge.center.x) < 0.02f;
                float side = Mathf.Sign(edge.center.x);
                float outer = side > 0f ? edge.max.x : edge.min.x;
                Vector3 center = cross ? new Vector3(0f, edge.max.y, edge.min.z + guardGirth * 0.5f) : new Vector3(outer - side * guardGirth * 0.5f, edge.max.y, edge.center.z);
                Guard(center, cross ? new Vector3(edge.size.x, 0f, guardGirth) : new Vector3(guardGirth, 0f, edge.size.z));
            }
            if (!isSail || parts.Length == 0) return;
            for (int side = -1; side <= 1; side += 2)
            {
                Guard(new Vector3(side * 1.07f, 1.03f, -4.04f), new Vector3(guardGirth, 0f, 0.5f));
                Guard(new Vector3(side * 0.65f, 1.28f, 3.95f), new Vector3(guardGirth, 0f, 0.85f));
            }
            Guard(new Vector3(0f, 1.03f, -4.25f), new Vector3(2.2f, 0f, guardGirth));
            Guard(new Vector3(0f, 1.28f, 4.34f), new Vector3(1.3f, 0f, guardGirth));
        }

        static readonly Collider[] pressing = new Collider[24];

        void RideAlong()
        {
            rides.Follow(transform, rideRange, deckReach);
            PlayerAgent player = rides.riding ? Game.localPlayer : null;
            CharacterController frame = player != null && player.motor != null ? player.motor.frame : null;
            if (frame == null || !frame.enabled) return;
            Vector3 place = player.transform.position;
            Vector3 low = place + Vector3.up * (frame.radius + 0.02f);
            Vector3 high = place + Vector3.up * Mathf.Max(frame.radius + 0.03f, frame.height - frame.radius);
            int count = Physics.OverlapCapsuleNonAlloc(low, high, frame.radius, pressing, Layers.vehicleHullMask | 1 << Layers.stage, QueryTriggerInteraction.Ignore);
            Vector3 push = Vector3.zero;
            for (int i = 0; i < count; i++)
            {
                Collider part = pressing[i];
                pressing[i] = null;
                if (part == null || !part.transform.IsChildOf(transform)) continue;
                if (!Physics.ComputePenetration(frame, place, Quaternion.identity, part, part.transform.position, part.transform.rotation, out Vector3 way, out float deep) || Mathf.Abs(way.y) > 0.6f) continue;
                way.y = 0f;
                Vector3 shove = way.normalized * (deep + 0.005f);
                if (Vector3.Dot(push, way.normalized) < shove.magnitude) push += shove;
            }
            if (push.sqrMagnitude > 0.0000001f) player.motor.Carry(Vector3.ClampMagnitude(push, 0.05f), 0f);
        }

        void Guard(Vector3 foot, Vector3 size)
        {
            var holder = new GameObject("Guarda") { layer = Layers.stage };
            holder.transform.SetParent(hull.transform, false);
            var wall = holder.AddComponent<BoxCollider>();
            float rise = isSail && foot.z > -2.1f && foot.z < 2.5f ? sailRise : guardRise;
            wall.center = foot + Vector3.up * (rise * 0.5f - 0.05f);
            wall.size = new Vector3(size.x, rise, size.z);
        }
    }
}
