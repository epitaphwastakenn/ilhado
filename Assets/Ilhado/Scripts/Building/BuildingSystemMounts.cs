using UnityEngine;

namespace Ilhado
{
    public partial class BuildingSystem
    {
        const float mountGap = 0.008f;
        const float mountProbe = 0.16f;
        const float mountClear = 0.03f;
        const float mountDepth = 0.34f;
        const float wallTilt = 0.34f;
        const float ceilingTilt = -0.7f;

        static MountKind MountOf(StructurePiece piece) => piece.definition != null ? piece.definition.mount : MountKind.Floor;

        static bool FitsMount(MountKind mount, Vector3 normal) => mount == MountKind.Wall ? Mathf.Abs(normal.y) <= wallTilt : normal.y <= ceilingTilt;

        static Vector3 MountDirection(MountKind mount, Quaternion rotation) => mount == MountKind.Wall ? rotation * Vector3.back : Vector3.up;

        bool SnapMounted(
            MountKind mount,
            Ray ray,
            float yaw,
            bool hasHit,
            RaycastHit hit,
            out Vector3 position,
            out Quaternion rotation
        )
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            if (!hasHit || !FitsMount(mount, hit.normal)) return false;
            position = hit.point + hit.normal * mountGap;
            if (mount == MountKind.Wall)
            {
                rotation = Quaternion.LookRotation(new Vector3(hit.normal.x, 0f, hit.normal.z).normalized, Vector3.up);
                return true;
            }
            float facing = YawOf(ray.direction) + 180f;
            StructurePiece surface = hit.collider != null ? hit.collider.GetComponentInParent<StructurePiece>() : null;
            if (surface != null)
            {
                float baseYaw = surface.facingYaw;
                float step = BuildText.IsTriangle(surface.kind) ? 45f : 90f;
                facing = baseYaw + Mathf.Round(Mathf.DeltaAngle(baseYaw, facing) / step) * step;
            }
            rotation = Quaternion.Euler(0f, facing + yaw, 0f);
            return true;
        }

        bool CheckMounted(MountKind mount, StructurePiece template, Vector3 position, Quaternion rotation, out string reason)
        {
            reason = null;
            Collider support = FindMount(mount, position, rotation, null);
            if (support == null)
            {
                reason = mount == MountKind.Wall ? "Sem suporte: precisa de uma parede" : "Sem suporte: precisa de um teto";
                return false;
            }
            StructurePiece holder = support.GetComponentInParent<StructurePiece>();
            if (support.GetComponentInParent<WorldDoor>() != null || (holder != null && holder.kind == PieceKind.Door))
            {
                reason = "Não dá para prender em uma porta";
                return false;
            }
            MountRoom(mount, template, out Vector3 center, out Vector3 half);
            Vector3 middle = position + rotation * center;
            int mask = Layers.structureMask | Layers.worldMask | Layers.defaultMask | bodyMask;
            int found = Physics.OverlapBoxNonAlloc(middle, half, overlapBuffer, rotation, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < found; i++)
            {
                Collider collider = overlapBuffer[i];
                if (collider == null || collider == support || IsTerrainCollider(collider)) continue;
                StructurePiece owner = collider.GetComponentInParent<StructurePiece>();
                if (owner != null && !owner.isAlive) continue;
                if (owner == null && IsNature(collider)) continue;
                reason = Obstacle(collider) ?? "Espaço ocupado";
                return false;
            }
            return true;
        }

        static bool IsGatePost(StructurePiece owner, Collider collider) => owner.farm is FenceSection fence && fence.isGate && collider.transform == owner.transform;

        static void MountRoom(MountKind mount, StructurePiece template, out Vector3 center, out Vector3 half)
        {
            center = template.boundsCenter;
            half = Vector3.Max(template.boundsSize * 0.5f - Vector3.one * 0.05f, Vector3.one * 0.04f);
            int axis = mount == MountKind.Wall ? 2 : 1;
            float side = mount == MountKind.Wall ? 1f : -1f;
            float reach = Mathf.Max(center[axis] * side + template.boundsSize[axis] * 0.5f, mountClear + 0.02f);
            center[axis] = side * (mountClear + reach) * 0.5f;
            half[axis] = (reach - mountClear) * 0.5f;
        }

        bool HasMount(StructurePiece piece) => FindMount(MountOf(piece), piece.place, piece.facing, piece) != null;

        Collider FindMount(MountKind mount, Vector3 position, Quaternion rotation, StructurePiece ignore)
        {
            Vector3 direction = MountDirection(mount, rotation);
            int count = Physics.RaycastNonAlloc(position - direction * mountProbe, direction, rayBuffer, mountDepth, Layers.groundMask, QueryTriggerInteraction.Ignore);
            Collider best = null;
            float closest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = rayBuffer[i];
                if (hit.collider == null || hit.distance >= closest || !FitsMount(mount, hit.normal)) continue;
                StructurePiece owner = hit.collider.GetComponentInParent<StructurePiece>();
                if (owner != null && (owner == ignore || !owner.isAlive || owner.kind == PieceKind.Placeable && !IsGatePost(owner, hit.collider))) continue;
                closest = hit.distance;
                best = hit.collider;
            }
            return best;
        }
    }
}
