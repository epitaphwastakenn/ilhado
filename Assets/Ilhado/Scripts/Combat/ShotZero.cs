using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class ShotZero
    {
        const float nearest = 6f;

        static readonly RaycastHit[] hits = new RaycastHit[24];

        public static float Distance(WeaponDefinition weapon)
        {
            if (weapon == null || weapon.hitscan) return 0f;
            switch (weapon.weaponClass)
            {
                case WeaponClass.Bow:
                case WeaponClass.Cannon: return 0f;
                case WeaponClass.Shotgun: return 40f;
                case WeaponClass.Pistol:
                case WeaponClass.Smg: return 100f;
                default: return 150f;
            }
        }

        public static Vector3 Correct(WeaponDefinition weapon, ProjectileSpec spec, Transform shooter)
        {
            float limit = Distance(weapon);
            float gravity = (Game.projectiles != null ? Game.projectiles.gravityAcceleration : 9.81f) * spec.gravity;
            float speed = spec.velocity.magnitude;
            if (limit <= 0f || gravity <= 0f || speed < 1f) return spec.velocity;
            Vector3 direction = spec.velocity / speed;
            float distance = Mathf.Max(nearest, FirstHit(spec.origin, direction, limit, shooter));
            return Launch(direction * distance, speed, gravity);
        }

        static float FirstHit(Vector3 origin, Vector3 direction, float limit, Transform shooter)
        {
            int count = Physics.RaycastNonAlloc(origin, direction, hits, limit, Layers.shootMask, QueryTriggerInteraction.Ignore);
            float best = limit;
            for (int i = 0; i < count; i++)
            {
                Collider collider = hits[i].collider;
                if (collider == null || hits[i].distance >= best || shooter != null && collider.transform.IsChildOf(shooter)) continue;
                best = hits[i].distance;
            }
            return best;
        }

        public static Vector3 Launch(Vector3 offset, float speed, float gravity)
        {
            var flat = new Vector3(offset.x, 0f, offset.z);
            float run = flat.magnitude;
            Vector3 straight = offset.normalized * speed;
            if (run < 0.5f) return straight;
            float square = speed * speed;
            float root = square * square - gravity * (gravity * run * run + 2f * offset.y * square);
            if (root <= 0f) return straight;
            float slope = (square - Mathf.Sqrt(root)) / (gravity * run);
            return new Vector3(flat.x / run, slope, flat.z / run).normalized * speed;
        }
    }
}
