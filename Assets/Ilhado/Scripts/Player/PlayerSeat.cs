using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-60)]
    [DisallowMultipleComponent]
    public partial class PlayerSeat : NetworkBehaviour
    {
        public const float hipDrop = 0.45f;
        public const float eyeRise = 0.76f;
        public const float eyeForward = 0.13f;
        public const float eyeHeight = hipDrop + eyeRise;
        const float exitDelay = 0.45f;
        const float boardPause = 0.35f;
        const float safeExitSpeed = 6f;
        const float groundReach = 3.5f;

        public NetworkVariable<SeatLink> link = new NetworkVariable<SeatLink>();

        public Vehicle vehicle { get; private set; }
        public VehicleSeat place { get; private set; }
        public int index { get; private set; }
        public float since { get; private set; }

        PlayerAgent agent;
        float lastYaw;
        bool yawKnown;
        float exitAsked = -10f;
        float leftAt = -10f;

        public bool justLeft => Time.time - leftAt < boardPause;
        public bool isLinked => link.Value.isTaken;
        public bool isSeated => vehicle != null && place != null && place.anchor != null;
        public bool isDriver => isSeated && index == 0;
        public bool canShoot => isSeated ? index > 0 && place.armed : isSitting || isMounted;

        void Awake()
        {
            agent = GetComponent<PlayerAgent>();
        }

        public override void OnNetworkSpawn()
        {
            link.OnValueChanged += OnLinkChanged;
            Resolve();
            SpawnChair();
            SpawnMount();
        }

        public override void OnNetworkDespawn()
        {
            link.OnValueChanged -= OnLinkChanged;
            Unbind();
            DespawnChair();
            DespawnMount();
        }

        void OnLinkChanged(SeatLink previous, SeatLink next)
        {
            if (previous.vehicle == next.vehicle && previous.seat == next.seat) return;
            bool was = previous.isTaken;
            Vehicle ride = vehicle;
            Unbind();
            if (next.isTaken)
            {
                Resolve();
                return;
            }
            if (!was) return;
            leftAt = Time.time;
            Land(next, ride, previous.seat);
        }

        void Land(SeatLink next, Vehicle ride, int seat)
        {
            if (!IsOwner || agent.motor == null || !next.placed) return;
            bool settled = false;
            Vector3 spot = default;
            if (ride != null && ride.IsSpawned && !ride.isWreck) settled = ride.Settles(seat, out spot);
            agent.motor.Teleport(settled ? spot : next.exit, next.exitYaw);
            if (next.push.sqrMagnitude > 0.01f) agent.motor.AddImpulse(next.push);
            if (ride != null && !ride.isAircraft && NearGround(next.exit)) agent.motor.SoftenExit();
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
            TickChair();
            TickMount();
            if (isLinked && vehicle == null) Resolve();
            if (IsServer && isLinked && vehicle != null && !agent.isAlive) ServerLeave(vehicle.CurrentPose());
            if (!IsOwner || !isSeated) return;
            bool alive = agent.isAlive;
            if (index == 0) vehicle.input = alive ? VehicleInput.Read(agent.motor) : default;
            if (!alive) return;
            if (index == 0 && GameInput.flashlightPressed) vehicle.ToggleLights();
            if (vehicle.canSwitchSeats && Time.time - since > 0.3f && GameInput.rotatePressed)
            {
                if (vehicle.ConfirmSwitch(index)) SwitchRpc(vehicle.CurrentPose());
                return;
            }
            if (index == 0 && vehicle.pilotLocksWithReload && GameInput.reloadPressed) vehicle.AskLock();
            if (Time.time - since < exitDelay || !GameInput.interactPressed || Time.time - exitAsked < 0.3f) return;
            exitAsked = Time.time;
            GameInput.SpendInteract();
            if (vehicle.ConfirmExit()) RequestExitRpc(vehicle.CurrentPose());
        }

        void LateUpdate()
        {
            if (!IsSpawned || !isPosed) return;
            if (isSitting)
            {
                FollowChair();
                return;
            }
            if (isMounted)
            {
                FollowMount();
                return;
            }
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

        public Vector3 EyePoint() => isPosed ? posture.anchor.TransformPoint(new Vector3(0f, eyeRise, eyeForward) + Vector3.back * (Mathf.Sin(posture.recline * Mathf.Deg2Rad) * 0.45f)) : transform.position + Vector3.up * eyeHeight;

        [Rpc(SendTo.Server)]
        public void RequestEnterRpc(ulong vehicleId, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || isBusy || agent == null || !agent.isAlive) return;
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(vehicleId, out NetworkObject found) || found == null) return;
            Vehicle target = found.GetComponent<Vehicle>();
            if (target == null || !target.canBoard || !target.ServerInReach(agent)) return;
            if (!target.IsAllowed(agent))
            {
                target.TellLocked(agent);
                return;
            }
            ServerEnter(target, target.PickSeat(agent.eyePosition));
        }

        public bool ServerEnter(Vehicle target, int seat)
        {
            if (!IsServer || target == null || !target.IsSpawned || seat < 0 || seat >= target.seats.Length || !target.seats[seat].isFree || isBusy) return false;
            link.Value = new SeatLink { vehicle = target.NetworkObjectId, seat = (byte)seat };
            if (vehicle != target) return false;
            if (seat == 0 && target.OwnerClientId != OwnerClientId && !target.isTowed) target.NetworkObject.ChangeOwnership(OwnerClientId);
            target.OnServerBoarded(agent, seat);
            if (seat == 0 && target.isPatrol) PoliceWatch.ReportTheft(agent, target.transform.position);
            return true;
        }

        public void AskSwitch()
        {
            if (IsOwner && isSeated && vehicle.canSwitchSeats && vehicle.ConfirmSwitch(index)) SwitchRpc(vehicle.CurrentPose());
        }

        [Rpc(SendTo.Server)]
        void SwitchRpc(VehiclePose pose, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || !link.Value.isTaken || vehicle == null || !agent.isAlive || !vehicle.canSwitchSeats) return;
            int next = vehicle.NextSeat(index);
            if (next < 0 || next == index || !vehicle.seats[next].isFree) return;
            Vehicle ride = vehicle;
            bool drove = index == 0;
            link.Value = new SeatLink { vehicle = ride.NetworkObjectId, seat = (byte)next };
            if (drove) ride.ServerTakeBack(pose.isValid ? pose : ride.CurrentPose());
            if (next == 0 && ride.OwnerClientId != OwnerClientId && !ride.isTowed) ride.NetworkObject.ChangeOwnership(OwnerClientId);
            ride.OnServerBoarded(agent, next);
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
            bool ejected = left.Ejects(seat);
            Vector3 push = left.holdsCrew ? Vector3.zero : ejected ? new Vector3(moving.x, 0f, moving.z) * 0.4f + Vector3.up * 16f : fast > safeExitSpeed * 0.5f ? new Vector3(moving.x, 0f, moving.z) * 0.55f + Vector3.up * Mathf.Min(3f, fast * 0.18f) : Vector3.zero;
            link.Value = new SeatLink { placed = true, exit = point, exitYaw = left.transform.eulerAngles.y, push = push };
            if (seat == 0) left.ServerTakeBack(pose);
            if (left.isAircraft && agent.isAlive && !ejected && fast > safeExitSpeed && agent.vitals != null && NearGround(point)) agent.vitals.ApplyDamage(new DamageInfo(Mathf.Min(45f, (fast - safeExitSpeed) * 2.6f), point, Vector3.down, DamageSource.Fall));
            return point;
        }

        static bool NearGround(Vector3 point)
        {
            if (Game.terrain != null && Game.terrain.isGenerated && point.y < Game.terrain.seaLevel + groundReach) return true;
            return Physics.Raycast(point + Vector3.up * 0.5f, Vector3.down, groundReach + 0.5f, Layers.groundMask, QueryTriggerInteraction.Ignore);
        }

        public bool ServerLeaveTo(Vector3 position, float yaw)
        {
            if (IsServer && isChaired)
            {
                ServerStandAt(position, yaw);
                return true;
            }
            if (IsServer && isMounting)
            {
                ServerDismountAt(position, yaw, Vector3.zero);
                return true;
            }
            if (!IsServer || !link.Value.isTaken) return false;
            Vehicle left = vehicle;
            bool drove = index == 0;
            link.Value = new SeatLink { placed = true, exit = position, exitYaw = yaw };
            if (left != null && drove) left.ServerTakeBack(left.CurrentPose());
            return true;
        }

        public Vector3 StandingPlace()
        {
            if (isSitting && IsServer) return chair.FindStand(chairLink.Value.seat, chairFrom);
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
