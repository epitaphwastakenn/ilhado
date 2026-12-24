using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class BuildingSystem
    {
        const float curtainRise = 2.22f;
        const float curtainSearch = 6f;
        const float wallMagnet = 0.34f;
        const float sideMagnet = 0.2f;
        const float decorGap = 0.008f;
        const float postReach = 0.2f;

        readonly List<StructurePiece> windowScratch = new List<StructurePiece>();
        readonly RaycastHit[] magnetHits = new RaycastHit[12];

        bool SnapDecor(BuildPiece piece, Ray ray, float yaw, bool hasHit, RaycastHit hit, out Vector3 position, out Quaternion rotation)
        {
            StructurePiece template = TemplateOf(piece);
            Furniture decor = template != null ? template.GetComponent<Furniture>() : null;
            if (piece.mount != MountKind.Floor)
            {
                if (decor != null && decor.overWindow && SnapWindow(ray, hasHit ? hit.distance : snapRayLength, out position, out rotation)) return true;
                if (!SnapMounted(piece.mount, ray, yaw, hasHit, hit, out position, out rotation)) return false;
                if (piece.mount == MountKind.Wall && template != null) position += rotation * Vector3.forward * TrimDepth(template, hit.collider, position);
                return true;
            }
            if (!SnapFree(ray, yaw, hasHit, hit, out position, out rotation)) return false;
            if (decor != null && decor.clings) Cling(template, !decor.compound, ref position, rotation);
            return true;
        }

        bool SnapWindow(Ray ray, float limit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            QueryNearby(ray.origin + ray.direction * 2.5f, curtainSearch, windowScratch);
            float closest = limit + 0.4f;
            bool found = false;
            for (int i = 0; i < windowScratch.Count; i++)
            {
                StructurePiece window = windowScratch[i];
                if (window == null || !window.isAlive || window.kind != PieceKind.Window) continue;
                Transform wall = window.transform;
                if (!RayPlane(ray, wall.position, wall.forward, out float distance) || distance >= closest) continue;
                Vector3 local = wall.InverseTransformPoint(ray.GetPoint(distance));
                if (Mathf.Abs(local.x) > 0.95f || local.y < 0.9f || local.y > 2.6f) continue;
                float side = Vector3.Dot(ray.origin - wall.position, wall.forward) >= 0f ? 1f : -1f;
                closest = distance;
                found = true;
                rotation = Quaternion.LookRotation(wall.forward * side, Vector3.up);
                position = wall.position + Vector3.up * curtainRise + wall.forward * (side * (wallThickness * 0.5f + mountGap));
            }
            return found;
        }

        static float TrimDepth(StructurePiece template, Collider surface, Vector3 position)
        {
            StructurePiece wall = surface != null ? surface.GetComponentInParent<StructurePiece>() : null;
            if (wall == null || !BuildText.IsWallLike(wall.kind)) return 0f;
            Vector3 local = wall.transform.InverseTransformPoint(position);
            if (Mathf.Abs(local.x) + template.boundsSize.x * 0.5f > EndOf(wall) - postReach) return wall.tier == BuildTier.Metal ? 0.052f : 0.036f;
            float low = local.y + template.boundsCenter.y - template.boundsSize.y * 0.5f;
            float high = low + template.boundsSize.y;
            bool batten = low < 0.8f && high > 0.64f || low < 2.36f && high > 2.2f;
            return batten ? 0.029f : 0f;
        }

        void Cling(StructurePiece template, bool lines, ref Vector3 position, Quaternion rotation)
        {
            Vector3 half = template.boundsSize * 0.5f;
            Vector3 middle = position + rotation * template.boundsCenter;
            float height = Mathf.Min(half.y, 0.35f);
            middle.y = position.y + height;
            float back = Magnet(middle, rotation * Vector3.back, half.z, wallMagnet, false);
            position += rotation * Vector3.back * back;
            middle += rotation * Vector3.back * back;
            float left = Magnet(middle, rotation * Vector3.left, half.x, sideMagnet, lines);
            float right = left != 0f ? 0f : Magnet(middle, rotation * Vector3.right, half.x, sideMagnet, lines);
            position += rotation * Vector3.left * left + rotation * Vector3.right * right;
        }

        float Magnet(Vector3 middle, Vector3 direction, float half, float reach, bool furnitureToo)
        {
            int count = Physics.RaycastNonAlloc(middle, direction, magnetHits, half + reach, Layers.groundMask, QueryTriggerInteraction.Ignore);
            float closest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = magnetHits[i];
                if (hit.collider == null || hit.distance >= closest || Mathf.Abs(hit.normal.y) > 0.1f || Vector3.Dot(hit.normal, direction) > -0.985f || IsTerrainCollider(hit.collider)) continue;
                StructurePiece owner = hit.collider.GetComponentInParent<StructurePiece>();
                if (owner != null && (!owner.isAlive || owner.kind == PieceKind.Placeable && !furnitureToo)) continue;
                closest = hit.distance;
            }
            if (closest == float.MaxValue || closest < half - 0.12f) return 0f;
            return closest - half - decorGap;
        }

        bool CheckDecor(StructurePiece template, Furniture decor, Vector3 position, Quaternion rotation, Vector3 normal, out string reason)
        {
            reason = null;
            if (decor.flat && normal.y < 0.985f)
            {
                reason = "Precisa de um piso plano";
                return false;
            }
            int mask = Layers.structureMask | Layers.worldMask | Layers.defaultMask | (decor.flat ? 0 : bodyMask);
            BoxCollider[] boxes = template.GetComponents<BoxCollider>();
            for (int b = 0; b < boxes.Length; b++)
            {
                BoxCollider box = boxes[b];
                if (box.isTrigger) continue;
                Vector3 half = Vector3.Max(box.size * 0.5f - Vector3.one * 0.04f, Vector3.one * 0.02f);
                Vector3 middle = position + rotation * box.center;
                float bottom = middle.y - half.y;
                if (bottom < position.y + 0.1f)
                {
                    float top = Mathf.Max(middle.y + half.y, position.y + 0.14f);
                    middle.y = (position.y + 0.1f + top) * 0.5f;
                    half.y = Mathf.Max(0.02f, (top - position.y - 0.1f) * 0.5f);
                }
                int found = Physics.OverlapBoxNonAlloc(middle, half, overlapBuffer, rotation, mask, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < found; i++)
                {
                    Collider collider = overlapBuffer[i];
                    if (collider == null || IsTerrainCollider(collider)) continue;
                    StructurePiece owner = collider.GetComponentInParent<StructurePiece>();
                    if (owner != null && (!owner.isAlive || decor.flat && owner.kind == PieceKind.Placeable)) continue;
                    if (owner == null && IsNature(collider)) continue;
                    reason = Obstacle(collider) ?? "Espaço ocupado";
                    return false;
                }
            }
            return true;
        }
    }
}
