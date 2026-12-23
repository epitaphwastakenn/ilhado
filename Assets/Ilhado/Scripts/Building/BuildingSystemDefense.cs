using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class BuildingSystem
    {
        const float wireHalf = BarbedWire.length * 0.5f;
        const float wireMagnet = 0.95f;
        const float topReach = 0.55f;

        readonly List<StructurePiece> wireScratch = new List<StructurePiece>();

        bool SnapDefense(
            BuildPiece piece,
            Ray ray,
            float yaw,
            bool hasHit,
            RaycastHit hit,
            out Vector3 position,
            out Quaternion rotation
        )
        {
            if (piece.id == Defenses.wireId)
            {
                if (SnapWallTop(ray, hasHit ? hit.distance : snapRayLength, out position, out rotation)) return true;
                if (hasHit && SnapWire(hit.point, yaw, out position, out rotation)) return true;
            }
            return SnapFree(ray, yaw, hasHit, hit, out position, out rotation);
        }

        static float TopOf(StructurePiece wall) => wall.boundsCenter.y + wall.boundsSize.y * 0.5f;

        bool SnapWallTop(Ray ray, float limit, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            QueryNearby(ray.origin + ray.direction * 3f, 9f, wireScratch);
            float best = topReach;
            StructurePiece chosen = null;
            for (int i = 0; i < wireScratch.Count; i++)
            {
                StructurePiece wall = wireScratch[i];
                if (!BuildText.IsWallLike(wall.kind)) continue;
                Transform place = wall.transform;
                Vector3 line = place.position + Vector3.up * TopOf(wall);
                if (!RayPlane(ray, line, place.forward, out float distance) || distance > limit + 0.8f) continue;
                Vector3 local = place.InverseTransformPoint(ray.GetPoint(distance));
                float miss = Mathf.Abs(local.y - TopOf(wall)) + Mathf.Max(0f, Mathf.Abs(local.x) - wall.boundsSize.x * 0.5f) * 2f;
                if (miss >= best || !FreeTop(wall)) continue;
                best = miss;
                chosen = wall;
            }
            if (chosen == null || !TopSurface(chosen, out float height)) return false;
            position = chosen.transform.position;
            position.y = height;
            rotation = chosen.transform.rotation;
            return true;
        }

        bool FreeTop(StructurePiece wall)
        {
            Vector3 above = wall.transform.position + Vector3.up * TopOf(wall);
            if (FindWallAt(above, wall) != null) return false;
            return !Physics.CheckBox(above + Vector3.up * 0.45f, new Vector3(1f, 0.2f, 0.05f), wall.transform.rotation, Layers.structureMask, QueryTriggerInteraction.Ignore);
        }

        bool TopSurface(StructurePiece wall, out float height)
        {
            height = 0f;
            Vector3 from = wall.transform.position + Vector3.up * (TopOf(wall) + 0.5f);
            int count = Physics.RaycastNonAlloc(from, Vector3.down, rayBuffer, 1.4f, Layers.structureMask, QueryTriggerInteraction.Ignore);
            float closest = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (rayBuffer[i].distance >= closest || !wall.Owns(rayBuffer[i].collider)) continue;
                closest = rayBuffer[i].distance;
                height = rayBuffer[i].point.y;
            }
            return closest < float.MaxValue;
        }

        public bool WallTopAt(Vector3 position) => WallUnder(position) != null;

        float WireStretch(Vector3 position)
        {
            StructurePiece wall = WallUnder(position);
            return wall != null && wall.boundsSize.x > BarbedWire.length + 0.3f ? wall.boundsSize.x / BarbedWire.length : 1f;
        }

        StructurePiece WallUnder(Vector3 position)
        {
            SyncPhysics();
            int count = Physics.RaycastNonAlloc(position + Vector3.up * 0.2f, Vector3.down, rayBuffer, 0.5f, Layers.structureMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                StructurePiece wall = rayBuffer[i].collider.GetComponentInParent<StructurePiece>();
                if (wall != null && wall.isAlive && BuildText.IsWallLike(wall.kind)) return wall;
            }
            return null;
        }

        bool SnapWire(Vector3 cursor, float yaw, out Vector3 position, out Quaternion rotation)
        {
            position = Vector3.zero;
            rotation = Quaternion.identity;
            QueryNearby(cursor, BarbedWire.length + 1f, wireScratch);
            float best = wireMagnet;
            bool found = false;
            for (int i = 0; i < wireScratch.Count; i++)
            {
                StructurePiece wire = wireScratch[i];
                if (!(wire.device is BarbedWire line) || line.onWall.Value) continue;
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 along = wire.transform.right * side;
                    Vector3 end = wire.transform.position + along * wireHalf;
                    Vector3 way = Quaternion.Euler(0f, yaw, 0f) * along;
                    Vector3 middle = end + way * wireHalf;
                    float miss = Mathf.Min(HorizontalDistance(end, cursor), HorizontalDistance(middle, cursor));
                    if (miss >= best || Mathf.Abs(end.y - cursor.y) > 1.6f || !GroundUnder(middle, out float height)) continue;
                    best = miss;
                    found = true;
                    position = new Vector3(middle.x, height, middle.z);
                    rotation = Quaternion.LookRotation(Vector3.Cross(way * side, Vector3.up));
                }
            }
            return found;
        }

        bool GroundUnder(Vector3 point, out float height)
        {
            height = 0f;
            if (!Physics.Raycast(point + Vector3.up * 1.4f, Vector3.down, out RaycastHit hit, 3f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return false;
            height = hit.point.y;
            return true;
        }

        public bool TryAimWire(Ray ray, float reach, ref StructurePiece piece)
        {
            int count = Physics.RaycastNonAlloc(ray, rayBuffer, reach, Layers.cameraBlockMask, QueryTriggerInteraction.Collide);
            float solid = reach;
            float closest = float.MaxValue;
            StructurePiece wire = null;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = rayBuffer[i];
                if (!hit.collider.isTrigger)
                {
                    solid = Mathf.Min(solid, hit.distance);
                    continue;
                }
                StructurePiece found = hit.distance < closest ? hit.collider.GetComponentInParent<StructurePiece>() : null;
                if (found == null || !found.isAlive || !(found.device is BarbedWire)) continue;
                closest = hit.distance;
                wire = found;
            }
            if (wire == null || closest > solid) return false;
            piece = wire;
            return true;
        }

        bool WireInside(Vector3 middle, Vector3 half, Quaternion rotation)
        {
            half.y = Mathf.Max(0.02f, half.y - 0.05f);
            int found = Physics.OverlapBoxNonAlloc(middle, half, overlapBuffer, rotation, Layers.structureMask, QueryTriggerInteraction.Collide);
            for (int i = 0; i < found; i++)
            {
                if (overlapBuffer[i] == null || !overlapBuffer[i].isTrigger) continue;
                StructurePiece owner = overlapBuffer[i].GetComponentInParent<StructurePiece>();
                if (owner != null && owner.isAlive && owner.device is BarbedWire) return true;
            }
            return false;
        }

        bool CheckWire(Vector3 position, Quaternion rotation, out string reason)
        {
            reason = null;
            bool top = WallTopAt(position);
            Vector3 half = top ? new Vector3(1.2f, 0.18f, 0.12f) : new Vector3(1.15f, 0.22f, 0.2f);
            Vector3 middle = position + Vector3.up * (top ? 0.36f : 0.72f);
            int mask = Layers.structureMask | Layers.worldMask | Layers.defaultMask | bodyMask;
            int found = Physics.OverlapBoxNonAlloc(middle, half, overlapBuffer, rotation, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < found; i++)
            {
                Collider collider = overlapBuffer[i];
                if (collider == null || IsTerrainCollider(collider)) continue;
                StructurePiece owner = collider.GetComponentInParent<StructurePiece>();
                if (owner != null && !owner.isAlive || owner == null && IsNature(collider)) continue;
                reason = Obstacle(collider) ?? "Espaço ocupado";
                return false;
            }
            return true;
        }
    }
}
