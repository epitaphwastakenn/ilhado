using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float knockDecay = 2.6f;
        const float knockLimit = 14f;
        const float knockLift = 7f;
        const float knockReach = 5.5f;
        const float knockRecover = 14f;

        Vector3 knock;
        float knockTravel;
        bool knockLifted;

        public Vector3 knockVelocity => knock;

        public void ServerKnock(Vector3 velocityChange)
        {
            if (!IsServer || !IsSpawned || !IsFinite(velocityChange)) return;
            KnockRpc(velocityChange);
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        void KnockRpc(Vector3 velocityChange)
        {
            if (isSeated || detached || !IsFinite(velocityChange)) return;
            var flat = new Vector3(velocityChange.x, 0f, velocityChange.z);
            float strongest = Mathf.Min(knockLimit, Mathf.Max(knock.magnitude, flat.magnitude));
            knock = Vector3.ClampMagnitude(knock + flat, strongest);
            float lift = Mathf.Min(velocityChange.y, knockLift);
            if (lift <= 0.5f || gliding || knockLifted || localSwimming) return;
            if (localGrounded) MarkThrown();
            knockLifted = true;
            launched = true;
            localGrounded = false;
            coyoteTimer = 0f;
            verticalVelocity = Mathf.Max(verticalVelocity, lift);
        }

        Vector3 KnockStep(float dt)
        {
            if ((localGrounded || localSwimming) && !launched)
            {
                knockLifted = false;
                knockTravel = Mathf.Max(0f, knockTravel - knockRecover * dt);
            }
            if (knock.sqrMagnitude < 0.04f || isTossed)
            {
                knock = Vector3.zero;
                return Vector3.zero;
            }
            float kept = Mathf.Exp(-knockDecay * dt);
            Vector3 step = Vector3.ClampMagnitude(knock * ((1f - kept) / knockDecay), Mathf.Max(0f, knockReach - knockTravel));
            knock *= kept;
            knockTravel += step.magnitude;
            if (knockTravel >= knockReach) knock = Vector3.zero;
            return step;
        }

        void BlockKnock(Vector3 step, Vector3 displacement, Vector3 motion)
        {
            if (step.sqrMagnitude < 0.0000001f) return;
            Vector3 way = step.normalized;
            float wanted = Vector3.Dot(motion, way);
            if (wanted > 0f) knock *= Mathf.Clamp01(Vector3.Dot(displacement, way) / wanted);
        }

        void ForgetKnock()
        {
            knock = Vector3.zero;
            knockTravel = 0f;
            knockLifted = false;
        }
    }
}
