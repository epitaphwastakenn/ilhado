using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        EnemyBehaviour behaviour;

        public EnemyBehaviour special => behaviour;
        public bool isStaggered => staggerTimer > 0f;
        public float staggerLeft => staggerTimer;
        public float planarSpeed => planarVelocity.magnitude;
        public static bool IsOuterFrame(RaycastHit[] hits, int index, int count)
        {
            if (!(hits[index].collider is CharacterController frame) || frame.gameObject.layer != Layers.enemy) return false;
            for (int i = index + 1; i < count; i++)
            {
                Collider next = hits[i].collider;
                if (next == null) continue;
                if (next.transform.IsChildOf(frame.transform)) return true;
                if (next.gameObject.layer != Layers.enemy) return false;
            }
            return false;
        }

        public bool isLeaving => returning || dismissed;
        public bool isGrounded => controller != null && controller.enabled && controller.isGrounded;
        public Vector3 facing => Forward();

        public void Face(Vector3 direction) => faceDirection = Flat(direction).normalized;

        public void FaceNow(Vector3 direction)
        {
            direction = Flat(direction);
            if (direction.sqrMagnitude < 0.0001f) return;
            faceDirection = direction.normalized;
            yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        public void Shove(Vector3 push) => knockback = Vector3.ClampMagnitude(knockback + push, 14f);

        public void Halt()
        {
            planarVelocity = Vector3.zero;
            knockback = Vector3.zero;
            verticalSpeed = 0f;
        }

        public void HoldAttack(float seconds) => cooldownTimer = Mathf.Max(cooldownTimer, seconds);

        public void Rehome(Vector3 point)
        {
            if (IsServer) home = point;
        }

        public void DropInterest()
        {
            if (IsServer && isAlerted) EndInterest();
        }

        public void Daze(float seconds)
        {
            Stagger();
            staggerTimer = Mathf.Max(staggerTimer, seconds);
        }

        public void SetSolid(bool solid)
        {
            if (controller != null && controller.enabled != solid) controller.enabled = solid;
        }

        public void Relocate(Vector3 position) => Place(position);

        public CollisionFlags Glide(Vector3 velocity, float dt)
        {
            planarVelocity = Flat(velocity);
            verticalSpeed = 0f;
            if (controller == null || !controller.enabled) return CollisionFlags.None;
            if (IsBarred(transform.position, planarVelocity * dt))
            {
                Vector3 slide = Skirt(transform.position, planarVelocity * dt, planarVelocity.magnitude * dt);
                planarVelocity = dt > 0f ? slide / dt : Vector3.zero;
                controller.Move(new Vector3(slide.x, velocity.y * dt, slide.z));
                return CollisionFlags.Sides;
            }
            return controller.Move(velocity * dt);
        }

        public Vector3 Guide(Vector3 position, Vector3 goal, float dt) => Travel(position, goal, dt);

        public Vector3 StayOnLand(Vector3 position, Vector3 step) => KeepOnLand(position, step);

        public float speedScale => SpeedMultiplier();

        public bool Reaches(PlayerAgent player) => player != null && player.isAlive && CanReach(player);

        public bool TargetOwns(StructurePiece piece) => OwnedByTarget(piece);

        public void Pursue(PlayerAgent player)
        {
            if (player == null || target == player || IsSafe(player.transform.position)) return;
            SetTarget(player, true);
        }

        public bool Hurt(PlayerAgent victim, float amount, Vector3 direction, DamageSource source)
        {
            if (!IsServer || victim == null || !victim.isAlive || victim.vitals == null) return false;
            Vector3 point = victim.transform.position + Vector3.up * 1.1f;
            var info = new DamageInfo(amount, point, direction, source).WithAttacker(AttackerKind.Enemy, attackerId, 0);
            return DamageSystem.Apply(victim.vitals, info);
        }

        public void ServerBurst()
        {
            if (!IsServer || !isAlive) return;
            LoseTarget();
            health.Value = 0f;
            animState.Value = (byte)EnemyAnim.Dead;
            statusFlags.Value = 0;
            deathTimer = despawnDelay;
            pendingHit = false;
            if (controller != null) controller.enabled = false;
            if (camp != null) camp.Forget(this);
        }
    }
}
