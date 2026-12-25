using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        const float grudgeSeconds = 9f;
        const float grudgeReach = 16f;

        StructurePiece grudge;
        float grudgeUntil;

        void Resent(DamageInfo info)
        {
            DefenseDevice device = Defenses.DeviceOf(info);
            if (device == null || device.piece == null || isRanged || isPolice || isChampion || dismissed) return;
            grudgeUntil = Time.time + grudgeSeconds;
            if (bashTarget != null && bashTarget == grudge) return;
            grudge = device.piece;
        }

        void TakeGrudge(Vector3 position)
        {
            if (grudge == null || bashTarget != null) return;
            if (!grudge.IsSpawned || !grudge.isAlive || Time.time > grudgeUntil)
            {
                grudge = null;
                return;
            }
            Vector3 offset = grudge.center - position;
            if (Mathf.Abs(offset.y) > 2.6f) return;
            Vector3 flat = Flat(offset);
            float distance = flat.magnitude;
            if (distance > grudgeReach || target != null && Flat(target.transform.position - position).magnitude < distance + 1.5f) return;
            Vector3 contact = grudge.center - flat.normalized * Mathf.Min(0.3f, distance);
            if (BehindWall(grudge, contact, out StructurePiece cover, out Vector3 at))
            {
                if (!BuildingSystem.CommonEnemyCanBreak(cover)) return;
                grudge = cover;
                contact = at;
            }
            bashTarget = grudge;
            bashPoint = contact;
            bashContact = contact;
            bashTimer = 0f;
            windupTimer = 0f;
        }
    }
}
