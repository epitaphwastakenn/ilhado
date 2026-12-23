using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        const float tossGravity = 25f;
        const float tossRest = 1.05f;
        const float tossLongest = 8f;

        Vector3 tossVelocity;
        float tossAge;
        float tossLying;
        int tossBounces;

        public bool isTossed { get; private set; }

        public bool ServerToss(Vector3 velocity)
        {
            if (!IsServer || !isAlive || leapStage != 0 || knockbackScale <= 0f || controller == null || !controller.enabled || !Vehicle.IsFinite(velocity)) return false;
            float size = Mathf.Max(radius, height * 0.28f);
            float share = Mathf.Clamp(0.52f / Mathf.Max(0.1f, size), 0.12f, 1.1f);
            velocity *= share;
            if (velocity.y < 3f)
            {
                Shove(velocity);
                return false;
            }
            isTossed = true;
            whirling = false;
            tossVelocity = velocity;
            tossAge = 0f;
            tossLying = 0f;
            tossBounces = 1;
            sleeping = false;
            Stagger();
            Halt();
            animState.Value = (byte)EnemyAnim.Idle;
            TossFxRpc(velocity);
            return true;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void TossFxRpc(Vector3 velocity)
        {
            if (animator != null) animator.BeginToss(velocity);
        }

        void TossTick(float dt)
        {
            tossAge += dt;
            if (controller == null || !controller.enabled || tossAge > tossLongest)
            {
                isTossed = false;
                return;
            }
            WhirlStep(dt);
            Vector3 position = transform.position;
            tossVelocity.y = Mathf.Max(tossVelocity.y - tossGravity * dt, -40f);
            Vector3 step = KeepOnLand(position, Flat(tossVelocity) * dt);
            if (!IsSafe(position) && IsSafe(position + step * 4f)) step = Vector3.zero;
            CollisionFlags flags = controller.Move(new Vector3(step.x, tossVelocity.y * dt, step.z));
            if ((flags & CollisionFlags.Sides) != 0 && (flags & CollisionFlags.Below) == 0) tossVelocity = new Vector3(tossVelocity.x * 0.5f, tossVelocity.y, tossVelocity.z * 0.5f);
            if ((flags & CollisionFlags.Above) != 0 && tossVelocity.y > 0f) tossVelocity.y = 0f;
            Recover(dt);
            if ((flags & CollisionFlags.Below) == 0 || tossVelocity.y > 0f) return;
            if (tossBounces > 0 && tossVelocity.y < -6f)
            {
                tossBounces--;
                tossVelocity = new Vector3(tossVelocity.x * 0.6f, Mathf.Min(-tossVelocity.y * 0.34f, 7f), tossVelocity.z * 0.6f);
                return;
            }
            Vector3 flat = Vector3.MoveTowards(Flat(tossVelocity), Vector3.zero, 16f * dt);
            tossVelocity = new Vector3(flat.x, -2f, flat.z);
            tossLying += dt;
            if (tossLying < tossRest) return;
            isTossed = false;
            verticalSpeed = 0f;
            staggerTimer = 0.2f;
        }
    }
}
