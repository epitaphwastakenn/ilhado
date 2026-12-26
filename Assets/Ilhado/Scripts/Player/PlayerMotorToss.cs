using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float tossFriction = 15f;
        const float tossBounce = 0.34f;
        const float tossSpeedLimit = 46f;

        TossSpin spin;
        int tossBounces;

        public bool isTossed => spin.active;
        public TossSpin toss => spin;

        public void ServerToss(Vector3 velocity)
        {
            if (!IsServer || !IsSpawned || !IsFinite(velocity) || isSeated) return;
            ServerCloseCanopy();
            TossRpc(Vector3.ClampMagnitude(velocity, tossSpeedLimit));
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void TossRpc(Vector3 velocity)
        {
            if (isSeated || IsOwner && detached && !pinned) return;
            detached = pinned = false;
            spin.Begin(velocity);
            if (!IsOwner) return;
            if (agent.buildTool != null && agent.buildTool.isActive) agent.buildTool.Cancel();
            EndGlide();
            canopyClosedAt = Time.time;
            ResetStance();
            softLanding = true;
            horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
            verticalVelocity = velocity.y;
            launched = true;
            localGrounded = false;
            coyoteTimer = 0f;
            tossBounces = 1;
        }

        void TickToss(float dt)
        {
            if (!spin.active) return;
            bool alive = agent == null || agent.vitals == null || agent.vitals.isAlive;
            if (!alive || isSeated || isSwimming || isGliding)
            {
                spin.End();
                return;
            }
            spin.Tick(dt, isGrounded);
        }

        bool TossLand(float fallSpeed)
        {
            if (!spin.active) return false;
            if (fallSpeed > 2f)
            {
                Sfx.Play(isInWater ? SfxId.Splash : SfxId.Land, Mathf.Clamp(fallSpeed / 12f, 0.4f, 1f), Random.Range(0.75f, 0.9f));
                if (agent != null && agent.cameraRig != null) agent.cameraRig.AddShake(Mathf.Clamp(fallSpeed * 0.02f, 0.1f, 0.45f));
            }
            if (tossBounces > 0 && fallSpeed > 6f && !spin.isDown)
            {
                tossBounces--;
                verticalVelocity = Mathf.Min(fallSpeed * tossBounce, 7f);
                horizontalVelocity *= 0.62f;
                launched = true;
                localGrounded = false;
            }
            return true;
        }
    }
}
