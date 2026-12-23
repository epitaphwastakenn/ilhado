using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum CanopyState : byte
    {
        Packed,
        Open,
        Torn
    }

    public partial class PlayerMotor
    {
        const float canopySpeed = 10.5f;
        const float canopyDiveSpeed = 17f;
        const float canopyBrakeSpeed = 3.6f;
        const float canopySink = 4.4f;
        const float canopyDiveSink = 8f;
        const float canopyBrakeSink = 3.3f;
        const float canopyTurnRate = 78f;
        const float canopyHealth = 90f;

        const float canopyFallSpeed = 7f;
        const float canopyRoom = 5f;
        const float canopyLeastDrop = 12f;
        const float canopyPause = 1.4f;
        const float canopyTornSink = 21f;
        const float canopyFlare = 0.4f;
        const float openSky = 1000f;

        public readonly NetworkVariable<byte> canopyState = new NetworkVariable<byte>((byte)CanopyState.Packed);

        bool gliding;
        bool canopyTorn;
        bool canopyConfirmed;
        bool canopyReady;
        float canopyAge;
        float canopyDelay;
        float canopyBrakeRate;
        bool canopyCaught;
        float canopyEntry;
        float canopyClosedAt = -10f;
        float canopyStuck;
        float canopyYaw;
        float canopyTurn;
        float canopyForward;
        Vector3 canopyDrift;
        float clearance = openSky;
        float serverCanopy;

        public ParachuteCanopy canopy { get; set; }
        public bool isGliding => simulating ? gliding : canopyState.Value != (byte)CanopyState.Packed;
        public PlayerCameraRig view => agent != null ? agent.cameraRig : null;
        public bool isCanopyTorn => simulating ? canopyTorn : canopyState.Value == (byte)CanopyState.Torn;
        public bool canOpenCanopy => canopyReady;
        public float canopyHeading => simulating ? canopyYaw : RemoteHeading();
        public float canopyTurn01 => simulating ? Mathf.Clamp(canopyTurn / Mathf.Max(1f, canopyTurnRate), -1f, 1f) : 0f;
        public float canopyBrake { get; private set; }
        public float groundClearance => clearance;

        public static bool WearsParachute(PlayerAgent player)
        {
            if (player == null || player.inventory == null || player.inventory.model == null || Game.items == null) return false;
            ItemStack worn = player.inventory.model.Equipped(EquipSlot.Backpack);
            if (worn.isEmpty) return false;
            ItemDefinition definition = Game.items.Get(worn.item);
            return definition != null && definition.hasParachute;
        }

        float RemoteHeading()
        {
            var planar = new Vector3(remoteVelocity.x, 0f, remoteVelocity.z);
            if (planar.sqrMagnitude > 2f) canopyYaw = Quaternion.LookRotation(planar).eulerAngles.y;
            else if (canopyYaw == 0f) canopyYaw = transform.eulerAngles.y;
            return canopyYaw;
        }

        float SenseClearance()
        {
            Vector3 position = transform.position;
            float floor = Game.terrain != null && Game.terrain.isGenerated ? Mathf.Max(Game.terrain.GetHeight(position.x, position.z), Game.terrain.seaLevel) : -1000f;
            if (Physics.Raycast(position + Vector3.up * 0.4f, Vector3.down, out RaycastHit hit, 400f, Layers.groundMask, QueryTriggerInteraction.Ignore)) floor = Mathf.Max(floor, hit.point.y);
            return Mathf.Max(0f, position.y - floor);
        }

        void TrackCanopy(float dt, bool control)
        {
            canopyReady = false;
            if (gliding)
            {
                WatchCanopy(control);
                return;
            }
            bool falling = control && !localGrounded && !localSwimming && verticalVelocity < -canopyFallSpeed;
            clearance = openSky;
            if (!falling || Time.time - canopyClosedAt < canopyPause || !WearsParachute(agent)) return;
            clearance = SenseClearance();
            canopyReady = clearance > canopyRoom && fallPeak - transform.position.y + clearance > canopyLeastDrop;
            if (!canopyReady || !GameInput.jumpPressed) return;
            OpenCanopy();
        }

        void WatchCanopy(bool control)
        {
            CanopyState known = (CanopyState)canopyState.Value;
            if (known != CanopyState.Packed) canopyConfirmed = true;
            bool refused = known == CanopyState.Packed && (canopyConfirmed || canopyAge > 2.5f);
            bool release = control && canopyAge > 1.2f && GameInput.interactPressed;
            if (refused || release || !control || localSwimming || canopyStuck > 1.2f)
            {
                EndGlide();
                return;
            }
            if (known == CanopyState.Torn && !canopyTorn)
            {
                canopyTorn = true;
                if (agent.cameraRig != null) agent.cameraRig.AddShake(0.5f);
            }
        }

        void OpenCanopy()
        {
            if (spin.active) spin.End();
            ResetStance();
            ForgetThrow();
            gliding = true;
            canopyReady = false;
            canopyTorn = false;
            canopyConfirmed = false;
            canopyCaught = false;
            canopyAge = 0f;
            canopyStuck = 0f;
            canopyTurn = 0f;
            canopyBrake = 0f;
            canopyDrift = Vector3.zero;
            canopyEntry = Mathf.Max(1f, -verticalVelocity);
            canopyDelay = Mathf.Min(0.16f, clearance * 0.2f / canopyEntry);
            canopyBrakeRate = Mathf.Max(45f, canopyEntry * canopyEntry / (2f * Mathf.Clamp(clearance * 0.5f, 2f, 9f)));
            float planar = horizontalVelocity.magnitude;
            canopyYaw = planar > 3f ? Quaternion.LookRotation(horizontalVelocity).eulerAngles.y : localYaw;
            canopyForward = Mathf.Min(planar, canopyDiveSpeed);
            jumpBufferTimer = 0f;
            jumpRequested = false;
            launched = false;
            if (agent.buildTool != null && agent.buildTool.isActive) agent.buildTool.Cancel();
            OpenCanopyRpc();
        }

        void EndGlide()
        {
            if (!gliding) return;
            if (!canopyTorn) fallPeak = transform.position.y;
            gliding = false;
            canopyTorn = false;
            canopyBrake = 0f;
            canopyClosedAt = Time.time;
            if (IsSpawned) CloseCanopyRpc();
        }

        void GlideStep(float dt, Vector2 input)
        {
            canopyAge += dt;
            clearance = SenseClearance();
            bool aiming = agent.weapon != null && agent.weapon.isAiming;
            float wishYaw = (aiming ? canopyYaw : localYaw) + input.x * 75f;
            float reachTurn = canopyTorn ? canopyTurnRate * 1.6f : Mathf.Clamp(Mathf.DeltaAngle(canopyYaw, wishYaw) * 2.2f, -canopyTurnRate, canopyTurnRate);
            canopyTurn = Mathf.MoveTowards(canopyTurn, reachTurn, 190f * dt);
            canopyYaw = Mathf.Repeat(canopyYaw + canopyTurn * dt, 360f);
            float dive = Mathf.Max(0f, input.y);
            canopyBrake = Mathf.MoveTowards(canopyBrake, Mathf.Max(0f, -input.y), 3.5f * dt);
            if (canopyAge < canopyDelay)
            {
                fallPeak = transform.position.y;
                horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, Vector3.zero, 4f * dt);
                return;
            }
            float wishForward = canopyTorn ? 4f : Mathf.Lerp(Mathf.Lerp(canopySpeed, canopyDiveSpeed, dive), canopyBrakeSpeed, canopyBrake);
            float before = canopyForward;
            canopyForward = Mathf.MoveTowards(canopyForward, wishForward, (wishForward > canopyForward ? 6f : 7f) * dt);
            float flare = canopyTorn ? 0f : Mathf.Max(0f, before - canopyForward) / dt * canopyFlare * canopyBrake;
            float sink = Mathf.Lerp(Mathf.Lerp(canopySink, canopyDiveSink, dive), canopyBrakeSink, canopyBrake) + Mathf.Abs(canopyTurn) / canopyTurnRate * 1.5f - flare;
            if (clearance < 6f) sink = Mathf.Min(sink, Mathf.Lerp(2.4f, 5f, clearance / 6f));
            if (canopyTorn) sink = canopyTornSink;
            if (!canopyCaught)
            {
                verticalVelocity = Mathf.MoveTowards(verticalVelocity, -0.6f, canopyBrakeRate * dt);
                if (verticalVelocity > -1f || canopyTorn) CatchCanopy();
            }
            else verticalVelocity = Mathf.MoveTowards(verticalVelocity, -sink, (canopyTorn ? 26f : 7f) * dt);
            canopyDrift = Vector3.MoveTowards(canopyDrift, Vector3.zero, 5f * dt);
            horizontalVelocity = Quaternion.Euler(0f, canopyYaw, 0f) * Vector3.forward * canopyForward + canopyDrift;
            if (!canopyTorn) fallPeak = transform.position.y;
        }

        void CatchCanopy()
        {
            canopyCaught = true;
            if (agent.cameraRig == null) return;
            agent.cameraRig.AddShake(Mathf.Clamp(canopyEntry * 0.016f, 0.2f, 0.7f));
            agent.cameraRig.AddLandingDip(canopyEntry * 0.5f);
        }

        void SettleGlide(float dt, Vector3 displacement, CollisionFlags flags)
        {
            if (!gliding) return;
            bool blocked = (flags & (CollisionFlags.Sides | CollisionFlags.Below)) != 0;
            canopyStuck = blocked && displacement.magnitude < 0.8f * dt ? canopyStuck + dt : 0f;
            if ((flags & CollisionFlags.Sides) != 0) canopyForward = Mathf.Min(canopyForward, new Vector2(displacement.x, displacement.z).magnitude / dt);
        }

        [Rpc(SendTo.Server)]
        void OpenCanopyRpc(RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || canopyState.Value != (byte)CanopyState.Packed) return;
            if (agent == null || !agent.isAlive || isSeated || !WearsParachute(agent)) return;
            serverCanopy = canopyHealth;
            canopyState.Value = (byte)CanopyState.Open;
        }

        [Rpc(SendTo.Server)]
        void CloseCanopyRpc(RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId == OwnerClientId) ServerCloseCanopy();
        }

        void ServerCloseCanopy()
        {
            if (IsServer && canopyState.Value != (byte)CanopyState.Packed) canopyState.Value = (byte)CanopyState.Packed;
        }

        void GuardCanopy()
        {
            if (!IsServer || canopyState.Value == (byte)CanopyState.Packed) return;
            if (!agent.isAlive || isSeated || !WearsParachute(agent)) ServerCloseCanopy();
        }

        public void ServerHitCanopy(float amount)
        {
            if (!IsServer || canopyState.Value != (byte)CanopyState.Open || amount <= 0f) return;
            serverCanopy -= amount;
            CanopyHitRpc();
            if (serverCanopy > 0f) return;
            canopyState.Value = (byte)CanopyState.Torn;
        }

        public event System.Action canopyStruck;

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void CanopyHitRpc()
        {
            canopyStruck?.Invoke();
        }
    }
}
