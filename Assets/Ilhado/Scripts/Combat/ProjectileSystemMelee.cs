using UnityEngine;

namespace Ilhado
{
    public partial class ProjectileSystem
    {
        readonly Collider[] meleeBurst = new Collider[32];

        public void ServerMeleeHit(Component target, Vector3 point, float amount, ProjectileSpec spec, bool bursts)
        {
            if (!IsServer || target == null || target is Vehicle || target is StructurePiece || target is WorldDoor) return;
            ApplyStatuses(target, spec);
            ReleaseJelly(target, point, amount, spec);
            if (spec.burnDps > 0f) Ignite(target, spec);
            int links = Mathf.Max(spec.electric, spec.chain);
            if (links > 0)
            {
                spec.electric = (byte)links;
                Electrify(target, point, amount * 0.7f, spec);
            }
            if (bursts && spec.explosionRadius > 0f) MeleeBurst(target, point, amount, spec);
        }

        public void ServerPoison(Component target, float dps, float seconds, ulong owner)
        {
            if (!IsServer || target == null) return;
            Enemy enemy = target.GetComponentInParent<Enemy>();
            if (enemy != null) enemy.ApplyPoison(dps, seconds);
            else PoisonBoss(target, new ProjectileSpec { poisonDps = dps, ownerClientId = owner, attackerKind = AttackerKind.Player });
        }

        void MeleeBurst(Component target, Vector3 point, float amount, ProjectileSpec spec)
        {
            float share = StatShare(spec);
            if (share <= 0f) return;
            PlayerAgent shooter = Game.FindPlayer(spec.ownerClientId);
            int count = Physics.OverlapSphereNonAlloc(point, spec.explosionRadius, meleeBurst, targetMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider collider = meleeBurst[i];
                meleeBurst[i] = null;
                if (collider == null || !IsTarget(collider, spec, shooter, target)) continue;
                var damageable = collider.GetComponentInParent<IDamageable>();
                var info = new DamageInfo(amount * share, collider.bounds.center, (collider.bounds.center - point).normalized, DamageSource.Explosion).WithAttacker(AttackerKind.Player, spec.ownerClientId, spec.weaponItem);
                DamageSystem.Apply(damageable, info, 0f);
            }
            BroadcastExplosion(point, spec.explosionRadius);
        }

        static float StatShare(ProjectileSpec spec) => spec.damage > 0f ? Mathf.Clamp01(spec.explosionDamage / spec.damage) : 0f;
    }
}
