using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerSeat
    {
        const float chairReach = 4.5f;
        const float chairPromptSeconds = 5f;

        readonly NetworkVariable<SeatLink> chairLink = new NetworkVariable<SeatLink>();

        Furniture chair;
        VehicleSeat chairPlace;
        Vector3 chairFrom;
        float chairSince;
        bool walkReleased;

        public bool isChaired => chairLink.Value.isTaken;
        public bool isSitting => chair != null && chairPlace != null && chairPlace.anchor != null;
        public bool isBusy => isLinked || isChaired || isMounting;
        public bool isPosed => isSeated || isSitting || isMounted;
        public VehicleSeat posture => isSeated ? place : isSitting ? chairPlace : isMounted ? steedShown.saddleSeat : null;
        public Vector3 rideVelocity => vehicle != null ? vehicle.velocity : isMounted && agent.motor != null ? agent.motor.velocity : Vector3.zero;
        public string standPrompt => isSitting && Time.time - chairSince < chairPromptSeconds ? "[E] Levantar" : null;

        void SpawnChair()
        {
            chairLink.OnValueChanged += OnChairChanged;
            ResolveChair();
        }

        void DespawnChair()
        {
            chairLink.OnValueChanged -= OnChairChanged;
            UnbindChair();
        }

        void OnChairChanged(SeatLink previous, SeatLink next)
        {
            if (previous.vehicle == next.vehicle && previous.seat == next.seat) return;
            UnbindChair();
            if (next.isTaken)
            {
                ResolveChair();
                return;
            }
            if (!previous.isTaken || !next.placed) return;
            Sfx.PlayAt(SfxId.GunFoley, next.exit, 0.3f, 0.9f, 10f);
            if (!IsOwner || agent.motor == null) return;
            float pitch = agent.motor.pitch;
            agent.motor.Teleport(next.exit, next.exitYaw);
            agent.motor.Face(next.exitYaw, pitch);
        }

        void ResolveChair()
        {
            SeatLink current = chairLink.Value;
            if (!current.isTaken || NetworkManager == null || NetworkManager.SpawnManager == null) return;
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(current.vehicle, out NetworkObject found) || found == null) return;
            Furniture target = found.GetComponent<Furniture>();
            if (target == null || current.seat >= target.seats.Length) return;
            chair = target;
            chairPlace = target.seats[current.seat];
            chairPlace.occupant = agent;
            chairSince = Time.time;
            walkReleased = false;
            Sfx.PlayAt(SfxId.GunFoley, chairPlace.anchor.position, 0.35f, 0.8f, 10f);
        }

        void UnbindChair()
        {
            if (chairPlace != null && chairPlace.occupant == agent) chairPlace.occupant = null;
            chair = null;
            chairPlace = null;
        }

        void TickChair()
        {
            if (!isChaired) return;
            if (!isSitting) ResolveChair();
            if (IsServer && (!isSitting || !chair.isUsable || !agent.isAlive))
            {
                ServerStand(transform.eulerAngles.y);
                return;
            }
            if (!IsOwner || !isSitting || !agent.isAlive || agent.motor == null) return;
            bool walking = GameInput.move.sqrMagnitude > 0.3f;
            if (!walking) walkReleased = true;
            if (Time.time - chairSince < exitDelay || Time.time - exitAsked < 0.3f) return;
            if (!GameInput.interactPressed && !GameInput.jumpPressed && !(walking && walkReleased)) return;
            exitAsked = Time.time;
            GameInput.SpendInteract();
            StandRpc(agent.motor.yaw);
        }

        void FollowChair()
        {
            PlayerMotor motor = agent.motor;
            float yaw = motor != null ? motor.yaw : transform.eulerAngles.y;
            transform.SetPositionAndRotation(chairPlace.anchor.position + Vector3.down * hipDrop, Quaternion.Euler(0f, yaw, 0f));
            if (motor != null) motor.PoseSeat(this);
        }

        public void AskSit(Furniture target)
        {
            if (IsOwner && !isBusy && target != null && target.IsSpawned) SitRpc(target.NetworkObjectId);
        }

        [Rpc(SendTo.Server)]
        void SitRpc(ulong target, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || isBusy || agent == null || !agent.isAlive) return;
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(target, out NetworkObject found) || found == null) return;
            Furniture wanted = found.GetComponent<Furniture>();
            if (wanted == null || !wanted.isUsable) return;
            int free = wanted.FreeSeat(agent.eyePosition);
            if (free < 0 || Vector3.Distance(agent.eyePosition, wanted.seats[free].anchor.position) > chairReach || wanted.IsWalledOff(free, transform.position)) return;
            chairFrom = transform.position;
            chairLink.Value = new SeatLink { vehicle = target, seat = (byte)free };
        }

        [Rpc(SendTo.Server)]
        void StandRpc(float yaw, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || !isChaired || float.IsNaN(yaw) || float.IsInfinity(yaw)) return;
            ServerStand(yaw);
        }

        void ServerStand(float yaw)
        {
            Vector3 point = isSitting ? chair.FindStand(chairLink.Value.seat, chairFrom) : transform.position + Vector3.up * 0.3f;
            ServerStandAt(point, yaw);
        }

        internal void ServerRise()
        {
            if (IsServer && isChaired) ServerStand(transform.eulerAngles.y);
        }

        void ServerStandAt(Vector3 point, float yaw) => chairLink.Value = new SeatLink { placed = true, exit = point, exitYaw = yaw };
    }
}
