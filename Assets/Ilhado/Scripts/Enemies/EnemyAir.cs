using UnityEngine;

namespace Ilhado
{
    public static class EnemyAir
    {
        const float probeUp = 90f;
        const float probeDown = 120f;

        public static float FloorBelow(Vector3 point)
        {
            if (Physics.Raycast(point, Vector3.down, out RaycastHit hit, probeDown, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) return hit.point.y;
            return Game.worldReady ? Game.terrain.GetHeight(point.x, point.z) : point.y;
        }

        public static float RoofAbove(Vector3 point)
        {
            if (Physics.Raycast(point, Vector3.up, out RaycastHit hit, probeUp, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) return hit.point.y;
            return Game.worldReady && Game.terrain.hasCeiling ? Game.terrain.CeilingAt(point.x, point.z) : float.MaxValue;
        }

        public static float Altitude(Vector3 point, float wanted, float headroom)
        {
            float floor = FloorBelow(point);
            float roof = RoofAbove(point);
            float height = floor + wanted;
            if (roof < float.MaxValue) height = Mathf.Min(height, roof - headroom);
            return Mathf.Max(height, floor + 0.4f);
        }

        public static bool TryPerch(Vector3 point, float reach, out Vector3 perch)
        {
            perch = point;
            if (!Physics.Raycast(point, Vector3.up, out RaycastHit hit, reach, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) || hit.normal.y > -0.5f) return false;
            perch = hit.point;
            return true;
        }
    }
}
