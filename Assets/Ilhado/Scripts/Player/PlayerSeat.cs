using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-60)]
    [DisallowMultipleComponent]
    public class PlayerSeat : NetworkBehaviour
    {
        public const float hipDrop = 0.45f;
        public const float eyeRise = 0.76f;
        public const float eyeForward = 0.13f;
        public const float eyeHeight = hipDrop + eyeRise;
        const float exitDelay = 0.45f;
        const float safeExitSpeed = 6f;

        public NetworkVariable<SeatLink> link = new NetworkVariable<SeatLink>();

        public Vehicle vehicle { get; private set; }
        public VehicleSeat place { get; private set; }
        public int index { get; private set; }
        public float since { get; private set; }

        PlayerAgent agent;
        float lastYaw;
        bool yawKnown;
        float exitAsked = -10f;

        public bool isLinked => link.Value.isTaken;
        public bool isSeated => vehicle != null && place != null && place.anchor != null;
        public bool isDriver => isSeated && index == 0;
        public bool canShoot => isSeated && index > 0 && place.armed;

        void Awake()
        {
            agent = GetComponent<PlayerAgent>();
        }

        public override void OnNetworkSpawn()
        {
            link.OnValueChanged += OnLinkChanged;
            Resolve();
        }

        public override void OnNetworkDespawn()
        {
            link.OnValueChanged -= OnLinkChanged;
            Unbind();
        }

        void OnLinkChanged(SeatLink previous, SeatLink next)
        {
            if (previous.vehicle == next.vehicle && previous.seat == next.seat) return;
            bool was = previous.isTaken;
            Unbind();
            if (next.isTaken)
            {
                Resolve();
                return;
            }
            if (was) Land(next);
        }

        void Land(SeatLink next)
        {
            if (!IsOwner || agent.motor == null || !next.placed) return;
            agent.motor.Teleport(next.exit, next.exitYaw);
            if (next.push.sqrMagnitude > 0.01f) agent.motor.AddImpulse(next.push);
        }

        void Resolve()
        {
            SeatLink current = link.Value;
            if (!current.isTaken || NetworkManager == null || NetworkManager.SpawnManager == null) return;
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(current.vehicle, out NetworkObject found) || found == null) return;
            Vehicle target = found.GetComponent<Vehicle>();
            if (target == null || current.seat >= target.seats.Length) return;
            vehicle = target;
            index = current.seat;
            place = target.seats[index];
            since = Time.time;
            yawKnown = false;
            target.Bind(index, agent);
        }

        void Unbind()
        {
            if (vehicle != null) vehicle.Release(index, agent);
            vehicle = null;
            place = null;
            index = 0;
            yawKnown = false;
        }

        internal void VehicleGone(Vehicle gone)
        {
            if (vehicle != gone) return;
            Vector3 point = gone.center + Vector3.up * 0.4f;
            vehicle = null;
            place = null;
            if (IsServer && IsSpawned && link.Value.isTaken) link.Value = new SeatLink { placed = true, exit = point, exitYaw = transform.eulerAngles.y };
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (isLinked && vehicle == null) Resolve();
            if (IsServer && isLinked && vehicle != null && !agent.isAlive) ServerLeave(vehicle.CurrentPose());
            if (!IsOwner || !isSeated) return;
            bool alive = agent.isAlive;
            if (index == 0) vehicle.input = alive ? VehicleInput.Read(agent.motor) : default;
            if (!alive) return;
            if (index == 0 && GameInput.flashlightPressed) vehicle.ToggleLights();
            if (Time.time - since < exitDelay || !GameInput.interactPressed || Time.time - exitAsked < 0.3f) return;
            exitAsked = Time.time;
            if (vehicle.ConfirmExit()) RequestExitRpc(vehicle.CurrentPose());
        }

        void LateUpdate()
        {
            if (!IsSpawned || !isSeated) return;
            Follow();
        }

        void Follow()
        {
            Vector3 hips = place.anchor.position;
            PlayerMotor motor = agent.motor;
            if (IsOwner && motor != null)
            {
                float heading = vehicle.transform.eulerAngles.y;
                float turn = yawKnown ? Mathf.DeltaAngle(lastYaw, heading) : 0f;
                lastYaw = heading;
                yawKnown = true;
                motor.FollowSeat(this, turn, Time.deltaTime);
            }
            float yaw = motor != null ? motor.yaw : transform.eulerAngles.y;
            transform.SetPositionAndRotation(hips + Vector3.down * hipDrop, Quaternion.Euler(0f, yaw, 0f));
            if (motor != null) motor.PoseSeat(this);
        }

        public Vector3 EyePoint() => isSeated ? place.anchor.TransformPoint(new Vector3(0f, eyeRise, eyeForward) + Vector3.back * (Mathf.Sin(place.recline * Mathf.Deg2Rad) * 0.45f)) : transform.position + Vector3.up * eyeHeight;

        [Rpc(SendTo.Server)]
        public void RequestEnterRpc(ulong vehicleId, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || link.Value.isTaken || agent == null || !agent.isAlive) return;
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(vehicleId, out NetworkObject found) || found == null) return;
            Vehicle target = found.GetComponent<Vehicle>();
            if (target == null || !target.canBoard || !target.InReach(agent, Vehicle.boardRange)) return;
            ServerEnter(target, target.PickSeat(agent.eyePosition));
        }

        public bool ServerEnter(Vehicle target, int seat)
        {
            if (!IsServer || target == null || !target.IsSpawned || seat < 0 || seat >= target.seats.Length || !target.seats[seat].isFree || link.Value.isTaken) return false;
            link.Value = new SeatLink { vehicle = target.NetworkObjectId, seat = (byte)seat };
            if (vehicle != target) return false;
            if (seat == 0 && target.OwnerClientId != OwnerClientId) target.NetworkObject.ChangeOwnership(OwnerClientId);
            target.OnServerBoarded(agent, seat);
            return true;
        }

        [Rpc(SendTo.Server)]
        void RequestExitRpc(VehiclePose pose, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || !link.Value.isTaken || vehicle == null) return;
            ServerLeave(pose.isValid ? pose : vehicle.CurrentPose());
        }

        public Vector3 ServerLeave(VehiclePose pose)
        {
            if (!IsServer || !link.Value.isTaken) return transform.position;
            Vehicle left = vehicle;
            int seat = index;
            if (left == null)
            {
                link.Value = new SeatLink { placed = true, exit = transform.position + Vector3.up * 0.3f, exitYaw = transform.eulerAngles.y };
                return transform.position;
            }
            left.FindExit(seat, out Vector3 point);
            Vector3 moving = seat == 0 ? pose.velocity : left.velocity;
            float fast = moving.magnitude;
            Vector3 push = fast > safeExitSpeed * 0.5f ? new Vector3(moving.x, 0f, moving.z) * 0.55f + Vector3.up * Mathf.Min(3f, fast * 0.18f) : Vector3.zero;
            link.Value = new SeatLink { placed = true, exit = point, exitYaw = left.transform.eulerAngles.y, push = push };
            if (seat == 0) left.ServerTakeBack(pose);
            if (agent.isAlive && fast > safeExitSpeed && agent.vitals != null) agent.vitals.ApplyDamage(new DamageInfo(Mathf.Min(45f, (fast - safeExitSpeed) * 2.6f), point, Vector3.down, DamageSource.Fall));
            return point;
        }

        public bool ServerLeaveTo(Vector3 position, float yaw)
        {
            if (!IsServer || !link.Value.isTaken) return false;
            Vehicle left = vehicle;
            bool drove = index == 0;
            link.Value = new SeatLink { placed = true, exit = position, exitYaw = yaw };
            if (left != null && drove) left.ServerTakeBack(left.CurrentPose());
            return true;
        }

        public Vector3 StandingPlace()
        {
            if (!isSeated) return transform.position;
            vehicle.FindExit(index, out Vector3 point);
            return point;
        }

        public Vector3 ServerRestingPlace()
        {
            if (!IsServer || !link.Value.isTaken || vehicle == null) return transform.position;
            return ServerLeave(vehicle.CurrentPose());
        }
    }
}
