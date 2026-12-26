using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public interface IGripHolder
    {
        Transform gripPoint { get; }
        string gripHint { get; }
        float struggle01 { get; }
        float patience01 { get; }
    }

    public partial class PlayerMotor
    {
        const float reelLimit = 46f;
        const float reelArrive = 0.8f;

        Component gripSource;
        IGripHolder gripHolder;
        float gripUntil;
        Vector3 reelGoal;
        float reelUntil = -1f;
        float reelStall;

        public bool isGripped => gripSource != null && gripHolder != null;
        public IGripHolder grip => gripHolder;
        public bool isReeled => Time.time < reelUntil;

        public void ServerGrip(NetworkObject holder, float seconds)
        {
            if (!IsServer || !IsSpawned || holder == null || !holder.IsSpawned || isSeated) return;
            ServerCloseCanopy();
            GripRpc(holder, Mathf.Clamp(seconds, 0.1f, 20f));
        }

        public void ServerLetGo()
        {
            if (IsServer && IsSpawned) LetGoRpc();
        }

        public void ServerReel(Vector3 goal, float seconds)
        {
            if (!IsServer || !IsSpawned || !IsFinite(goal) || isSeated) return;
            ServerCloseCanopy();
            ReelRpc(goal, Mathf.Clamp(seconds, 0.1f, 3f));
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        void GripRpc(NetworkObjectReference holder, float seconds)
        {
            if (isSeated || !holder.TryGet(out NetworkObject source) || !source.TryGetComponent(out IGripHolder found)) return;
            gripSource = source;
            gripHolder = found;
            gripUntil = Time.time + seconds;
            reelUntil = -1f;
            if (agent != null && agent.buildTool != null && agent.buildTool.isActive) agent.buildTool.Cancel();
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        void LetGoRpc()
        {
            EndGrip();
            reelUntil = -1f;
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        void ReelRpc(Vector3 goal, float seconds)
        {
            if (isSeated || isGripped) return;
            reelGoal = goal;
            reelUntil = Time.time + seconds;
            reelStall = 0f;
            EndGlide();
            ResetStance();
            softLanding = true;
        }

        bool GripStep(float dt, bool alive)
        {
            if (gripHolder == null) return ReelStep(dt, alive);
            Transform point = gripSource != null ? gripHolder.gripPoint : null;
            if (!alive || point == null || Time.time >= gripUntil)
            {
                EndGrip();
                return false;
            }
            if (body.enabled)
            {
                EndGlide();
                ResetStance();
                body.enabled = false;
                bodyParked = true;
            }
            Look(dt);
            ApplyRecoil(dt, true);
            StandStill();
            localGrounded = true;
            currentEyeHeight = eyeHeight;
            PoseGrip();
            WriteFlags();
            return true;
        }

        public void PoseGrip()
        {
            Transform point = gripSource != null && gripHolder != null ? gripHolder.gripPoint : null;
            if (point == null || body == null || body.enabled) return;
            transform.SetPositionAndRotation(point.position, Quaternion.Euler(0f, localYaw, 0f));
            fallPeak = transform.position.y;
        }

        void EndGrip()
        {
            if (gripHolder == null) return;
            gripHolder = null;
            gripSource = null;
            if (body.enabled) return;
            float pitch = localPitch;
            Teleport(transform.position, localYaw);
            localPitch = pitch;
            softLanding = true;
        }

        void StandStill()
        {
            horizontalVelocity = Vector3.zero;
            verticalVelocity = 0f;
            localVelocity = Vector3.zero;
            swimVelocity = Vector3.zero;
            speed01 = 0f;
            localSprinting = false;
            localSwimming = false;
            airTime = 0f;
            lastDownSpeed = 0f;
            fallPeak = transform.position.y;
        }

        bool ReelStep(float dt, bool alive)
        {
            if (Time.time >= reelUntil) return false;
            Vector3 way = reelGoal - transform.position;
            way.y = 0f;
            float distance = way.magnitude;
            if (!alive || isTossed || isSeated || distance < reelArrive || reelStall > 0.12f)
            {
                reelUntil = -1f;
                horizontalVelocity = Vector3.zero;
                return false;
            }
            ParkBody(false);
            Look(dt);
            ApplyRecoil(dt, true);
            float speed = Mathf.Min(reelLimit, distance / Mathf.Max(0.04f, reelUntil - Time.time));
            horizontalVelocity = way / distance * speed;
            verticalVelocity = localGrounded ? 1.6f : Mathf.Max(verticalVelocity + gravity * dt, -maxFallSpeed);
            Vector3 before = transform.position;
            CollisionFlags flags = body.Move((horizontalVelocity + Vector3.up * verticalVelocity) * dt);
            Vector3 moved = transform.position - before;
            reelStall = new Vector2(moved.x, moved.z).magnitude < speed * dt * 0.2f ? reelStall + dt : 0f;
            localGrounded = (flags & CollisionFlags.Below) != 0;
            localVelocity = moved / dt;
            speed01 = 1f;
            localSprinting = false;
            airTime = 0f;
            fallPeak = transform.position.y;
            lastDownSpeed = 0f;
            transform.rotation = Quaternion.Euler(0f, localYaw, 0f);
            currentEyeHeight = Mathf.Lerp(currentEyeHeight, eyeHeight, 1f - Mathf.Exp(-eyeSharpness * dt));
            UpdateBody(dt);
            KeepAboveTerrain();
            WriteFlags();
            return true;
        }
    }
}
