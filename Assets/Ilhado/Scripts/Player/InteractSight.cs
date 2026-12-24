using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class InteractSight
    {
        const int blockMask = Layers.worldMask | Layers.defaultMask | Layers.structureMask | (1 << Layers.pane);
        const float skin = 0.02f;
        const float inset = 0.12f;
        const float standingEye = 1.6f;
        const float lagStep = 0.6f;
        const int rayBudget = 72;

        static readonly RaycastHit[] hits = new RaycastHit[24];
        static readonly List<Collider> parts = new List<Collider>(32);

        static readonly Vector3[] probes =
        {
            Vector3.zero,
            new Vector3(0f, 0.7f, 0f),
            new Vector3(0f, 0f, 0.7f),
            new Vector3(0f, 0f, -0.7f),
            new Vector3(0.7f, 0f, 0f),
            new Vector3(-0.7f, 0f, 0f),
            new Vector3(0.75f, 0.7f, 0.75f),
            new Vector3(-0.75f, 0.7f, 0.75f),
            new Vector3(0.75f, 0.7f, -0.75f),
            new Vector3(-0.75f, 0.7f, -0.75f),
            new Vector3(0f, -0.6f, 0f)
        };

        public static bool Reaches(Vector3 eye, IInteractable target)
        {
            var component = target as Component;
            if (component == null) return false;
            if (target is ContainerBase container) return ContainerSight.Sees(eye, container);
            if (target is GroundLootView || target is SecretPaper) return !GroundLoot.Blocked(eye, component.transform.position);
            if (target is WorldItem && !GroundLoot.Blocked(eye, component.transform.position)) return true;
            Transform self = component.transform;
            Bounds zone = default;
            if (target is SecretDoorUse use && use.door != null) self = use.door.transform;
            if (target is Vehicle vehicle) return ReachesBox(eye, self, vehicle.shape, self, zone);
            if (target is Door && Clear(eye, self.position + Vector3.up * (BuildingSystem.doorHeight * 0.5f), self, zone)) return true;
            if (target is WorldDoor door && Clear(eye, door.center, self, zone)) return true;
            if (target is CraftingStation station && Clear(eye, station.workPosition, self, zone)) return true;
            component.GetComponentsInChildren(false, parts);
            int budget = rayBudget;
            bool any = false;
            for (int i = 0; i < parts.Count && budget > 0; i++)
            {
                Collider part = parts[i];
                if (!part.enabled) continue;
                any = true;
                budget -= probes.Length;
                if (target is FuelPump || target is SecretDoorUse)
                {
                    zone = part.bounds;
                    zone.Expand(0.1f);
                }
                var box = part as BoxCollider;
                if (box != null ? ReachesBox(eye, box.transform, new Bounds(box.center, box.size), self, zone) : ReachesBox(eye, null, part.bounds, self, zone)) return true;
            }
            return !any && Clear(eye, self.position, self, zone);
        }

        public static bool ReachesPoint(Vector3 eye, IInteractable target, Vector3 point, Vector3 center)
        {
            var component = target as Component;
            return component != null && Clear(eye, Vector3.MoveTowards(point, center, inset), component.transform, default);
        }

        public static bool ServerReaches(PlayerAgent player, IInteractable target)
        {
            if (player == null) return false;
            Vector3 eye = player.eyePosition;
            if (Reaches(eye, target)) return true;
            for (int i = 0; i < 5; i++)
            {
                if (TryShift(player, eye, i, out Vector3 other) && Reaches(other, target)) return true;
            }
            return false;
        }

        public static bool ServerReaches(PlayerAgent player, Vector3 point, float slack)
        {
            if (player == null) return false;
            Vector3 eye = player.eyePosition;
            if (Open(eye, point, slack)) return true;
            for (int i = 0; i < 5; i++)
            {
                if (TryShift(player, eye, i, out Vector3 other) && Open(other, point, slack)) return true;
            }
            return false;
        }

        static bool TryShift(PlayerAgent player, Vector3 eye, int index, out Vector3 shifted)
        {
            shifted = index == 4 ? player.transform.position + Vector3.up * standingEye : eye + Quaternion.Euler(0f, index * 90f, 0f) * Vector3.forward * lagStep;
            return !Physics.Linecast(eye, shifted, blockMask, QueryTriggerInteraction.Ignore);
        }

        static bool ReachesBox(Vector3 eye, Transform space, Bounds box, Transform self, Bounds zone)
        {
            for (int i = 0; i < probes.Length; i++)
            {
                Vector3 point = box.center + Vector3.Scale(box.extents, probes[i]);
                if (Clear(eye, space != null ? space.TransformPoint(point) : point, self, zone)) return true;
            }
            return false;
        }

        static bool Open(Vector3 eye, Vector3 point, float slack)
        {
            Vector3 delta = point - eye;
            float length = delta.magnitude - slack;
            return length <= 0f || !Physics.Raycast(eye, delta.normalized, length, blockMask, QueryTriggerInteraction.Ignore);
        }

        static bool Clear(Vector3 eye, Vector3 point, Transform self, Bounds zone)
        {
            Vector3 delta = point - eye;
            float length = delta.magnitude;
            if (length < 0.05f) return true;
            int count = Physics.RaycastNonAlloc(eye, delta / length, hits, length - skin, blockMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider hit = hits[i].collider;
                if (!hit.transform.IsChildOf(self) && !(zone.extents.x > 0f && zone.Contains(hits[i].point)) && Blocks(hit)) return false;
            }
            return true;
        }

        static bool Blocks(Collider hit)
        {
            if (hit.gameObject.layer == Layers.pane) return true;
            StructurePiece piece = hit.GetComponentInParent<StructurePiece>();
            if (piece != null) return piece.isAlive && piece.kind != PieceKind.Placeable;
            return hit.GetComponentInParent<ResourceNode>() == null;
        }
    }
}
