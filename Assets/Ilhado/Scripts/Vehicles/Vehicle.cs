using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-70)]
    [RequireComponent(typeof(Rigidbody))]
    [NoAutoStaticsCleanup]
    public abstract partial class Vehicle : NetworkBehaviour, IDamageable, IInteractable
    {
        public const float restSpeed = 0.12f;
        public const float boardSpeed = 3f;
        public const float boardRange = 4.5f;
        const float quietDelay = 4f;
        const float quietGap = 0.25f;
        const float quietPace = 0.02f;

        public string kind = "carro";
        public string displayName = "Carro";
        public bool feminine;
        public VehicleSeat[] seats = new VehicleSeat[0];
        public Collider[] chassis = new Collider[0];
        public Rigidbody hull;
        public Vector3 centerOfMass = new Vector3(0f, 0.5f, 0f);
        public Bounds shape = new Bounds(new Vector3(0f, 0.9f, 0f), new Vector3(1.9f, 1.4f, 4.4f));
        public float topSpeed = 24f;
        public Transform chaseAnchor;
        public float chaseDistance = 6.4f;
        public float chaseHeight = 1.35f;
        public float chasePitch = 11f;
        public float engineSound = 1f;

        public NetworkVariable<VehicleMotion> motion = new NetworkVariable<VehicleMotion>(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        public NetworkVariable<bool> lights = new NetworkVariable<bool>(false);
        public NetworkVariable<byte> paint = new NetworkVariable<byte>(0);

        static readonly List<Vehicle> vehicles = new List<Vehicle>();
        public static IReadOnlyList<Vehicle> all => vehicles;

        public Rigidbody body { get; private set; }
        public Vector3 velocity { get; private set; }
        public Vector3 spin { get; private set; }
        public float forwardSpeed { get; private set; }
        public float speed { get; private set; }
        public bool isParked { get; private set; }
        public float spool { get; private set; }
        public VehicleInput input { get; set; }
        public float heldSince { get; private set; }

        protected NetworkTransform sync;
        protected float dt;
        Vector3 lastPosition;
        Quaternion lastRotation;
        bool tracked;
        float stillTime;
        float parkCheck;
        float motionSent;
        VehicleInput idle;
        float quietTime;
        float quietDebt;
        float quietHealth;
        bool quietLights;
        VehicleMotion quietMotion;

        public PlayerAgent driver => seats.Length > 0 ? seats[0].occupant : null;
        public bool isDriven => driver != null;
        public bool drivenHere => driver != null && driver.isLocal;
        public bool simulates => IsSpawned && IsOwner;
        public Vector3 up => transform.up;
        public Vector3 center => transform.TransformPoint(shape.center);
        public virtual float displaySpeed => speed < 0.4f ? 0f : speed * 4.4f;
        public virtual string hudStatus => null;
        public bool engineOn => IsSpawned && motion.Value.Has(VehicleMotion.flagEngine);
        public virtual float spoolSeconds => 0.45f;
        public virtual bool canRun => isRunnable;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => vehicles.Clear();

        protected virtual void Awake()
        {
            if (TryGetComponent(out LODGroup shapes) || (shapes = GetComponentInChildren<LODGroup>()) != null) VistaFade.Soften(shapes);
            body = GetComponent<Rigidbody>();
            sync = GetComponent<NetworkTransform>();
            body.centerOfMass = centerOfMass;
            body.maxAngularVelocity = 7f;
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.None;
            for (int i = 0; i < chassis.Length; i++)
            {
                if (chassis[i] != null) chassis[i].hasModifiableContacts = false;
            }
        }

        public override void OnNetworkSpawn()
        {
            if (!vehicles.Contains(this)) vehicles.Add(this);
            NetworkObject.DontDestroyWithOwner = true;
            tracked = false;
            impactLeft = 0;
            SpawnTow();
            SpawnDamage();
            SpawnLook();
            ApplyAuthority();
        }

        public override void OnNetworkDespawn()
        {
            vehicles.Remove(this);
            FreeSeats();
            DespawnTow();
            DespawnDamage();
            DespawnLook();
        }

        public override void OnDestroy()
        {
            vehicles.Remove(this);
            base.OnDestroy();
        }

        protected override void OnOwnershipChanged(ulong previous, ulong current)
        {
            base.OnOwnershipChanged(previous, current);
            ApplyAuthority();
        }

        public void ApplyAuthority()
        {
            if (body == null || !IsSpawned) return;
            bool mine = IsOwner;
            if (!mine) isParked = false;
            bool moving = mine && !isParked;
            bool started = moving && body.isKinematic;
            body.interpolation = moving ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None;
            if (body.isKinematic != !moving) body.isKinematic = !moving;
            if (!moving) return;
            if (started && tracked)
            {
                body.linearVelocity = velocity;
                body.angularVelocity = Vector3.ClampMagnitude(spin, 4f);
            }
            body.WakeUp();
            stillTime = 0f;
        }

        public void Wake()
        {
            if (!simulates) return;
            isParked = false;
            stillTime = 0f;
            ApplyAuthority();
        }

        protected void Park()
        {
            isParked = true;
            velocity = Vector3.zero;
            ApplyAuthority();
        }

        public void ServerPlace(Vector3 position, Quaternion rotation, Vector3 push)
        {
            if (!simulates) return;
            Wake();
            body.position = position;
            body.rotation = rotation;
            transform.SetPositionAndRotation(position, rotation);
            body.linearVelocity = push;
            body.angularVelocity = Vector3.zero;
            if (sync != null && sync.CanCommitToTransform) sync.Teleport(position, rotation, transform.localScale);
        }

        public void ServerResume(VehiclePose pose)
        {
            if (!simulates) return;
            Wake();
            if ((pose.position - transform.position).sqrMagnitude < 64f + pose.velocity.sqrMagnitude * 0.3f)
            {
                body.position = pose.position;
                body.rotation = pose.rotation;
                transform.SetPositionAndRotation(pose.position, pose.rotation);
            }
            body.linearVelocity = Vector3.ClampMagnitude(pose.velocity, topSpeed * 1.6f);
            body.angularVelocity = Vector3.ClampMagnitude(pose.spin, 6f);
        }

        public VehiclePose CurrentPose()
        {
            bool live = simulates && !body.isKinematic;
            return new VehiclePose { position = live ? body.position : transform.position, rotation = live ? body.rotation : transform.rotation, velocity = live ? body.linearVelocity : velocity, spin = live ? body.angularVelocity : Vector3.zero };
        }

        public void AddPush(Vector3 impulse, Vector3 point)
        {
            if (!IsSpawned || !IsFinite(impulse)) return;
            if (simulates)
            {
                Push(impulse, point);
                return;
            }
            if (IsServer) PushRpc(impulse, point);
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        void PushRpc(Vector3 impulse, Vector3 point) => Push(impulse, point);

        void Push(Vector3 impulse, Vector3 point)
        {
            if (!simulates) return;
            Wake();
            body.AddForceAtPosition(Vector3.ClampMagnitude(impulse, body.mass * 14f), point, ForceMode.Impulse);
        }

        void Update()
        {
            if (!IsSpawned) return;
            TickInput();
            TickLockHold();
            TickCrew(Time.deltaTime);
            if (!IsServer) return;
            ServerWork(Time.deltaTime);
            ServerTick(Time.deltaTime);
        }

        protected virtual void ServerWork(float step)
        {
        }

        protected virtual void TickCrew(float step)
        {
        }

        public virtual bool Settles(int seat, out Vector3 spot)
        {
            spot = default;
            return false;
        }

        public virtual bool holdsCrew => false;

        void TickInput()
        {
            if (!simulates) return;
            if (!isDriven) input = idle;
            SendMotion(false);
        }

        void SendMotion(bool force)
        {
            if (!force && Time.time - motionSent < 0.05f) return;
            VehicleMotion next = BuildMotion();
            if (next.Equals(motion.Value)) return;
            motionSent = Time.time;
            motion.Value = next;
        }

        protected virtual VehicleMotion BuildMotion()
        {
            var next = new VehicleMotion { steer = (sbyte)Mathf.RoundToInt(Mathf.Clamp(input.move.x, -1f, 1f) * 100f), power = (sbyte)Mathf.RoundToInt(Mathf.Clamp(input.move.y, -1f, 1f) * 100f) };
            if (isDriven && canRun && !isTowed) next.flags |= VehicleMotion.flagEngine;
            if (isDriven && input.horn && (armament == null || !armament.Mans(0))) next.flags |= VehicleMotion.flagHorn;
            if (input.brake || !isDriven) next.flags |= VehicleMotion.flagBrake;
            return next;
        }

        void FixedUpdate()
        {
            if (simulates) WhirlStep();
            if (!simulates || body.isKinematic) return;
            dt = Time.fixedDeltaTime;
            SendStream();
            if (isTowed)
            {
                Hang();
                KeepInside();
                KeepMomentum();
                stillTime = 0f;
                return;
            }
            Simulate();
            KeepInside();
            KeepMomentum();
            if (isDriven)
            {
                stillTime = 0f;
                return;
            }
            bool still = body.linearVelocity.sqrMagnitude < restSpeed * restSpeed && body.angularVelocity.sqrMagnitude < 0.02f && canRest;
            stillTime = still ? stillTime + dt : 0f;
            if (stillTime > 0.8f && IsServer) Park();
        }

        protected abstract void Simulate();

        protected virtual bool canRest => true;

        protected virtual float boundsSlack => 0f;

        void KeepInside()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            Vector3 position = body.position;
            Vector3 inside = terrain.ClampToBounds(position);
            if (boundsSlack > 0f)
            {
                float away = new Vector2(position.x, position.z).magnitude;
                float most = terrain.reachRadius + boundsSlack;
                inside = away <= most ? position : new Vector3(position.x * most / away, position.y, position.z * most / away);
            }
            if (terrain.hasOcean && position.y < terrain.seaLevel + 3f) body.AddForce(SeaMap.CurrentAt(position), ForceMode.Acceleration);
            Vector3 offset = inside - position;
            offset.y = 0f;
            if (offset.sqrMagnitude > 0.0001f)
            {
                Vector3 inward = offset.normalized;
                float outward = -Vector3.Dot(body.linearVelocity, inward);
                if (outward > 0f) body.AddForce(inward * outward, ForceMode.VelocityChange);
                body.AddForce(offset * 6f, ForceMode.Acceleration);
            }
            float ground = terrain.GetHeight(position.x, position.z);
            bool buried = terrain.IsBuriedInCave(position);
            if (!buried && position.y > ground - 1.5f) return;
            Vector3 lifted = new Vector3(position.x, (buried ? terrain.SurfaceHeight(position.x, position.z) : ground) + 0.8f, position.z);
            body.position = lifted;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }

        void LateUpdate()
        {
            if (!IsSpawned) return;
            float step = Time.deltaTime;
            if (Stirs()) quietTime = 0f;
            else if (Dozes(ref step)) return;
            PlayStream(step);
            Track(step);
            float target = engineOn ? 1f : 0f;
            spool = Mathf.MoveTowards(spool, target, step / Mathf.Max(0.05f, spoolSeconds));
            Animate(step);
            UpdateLamps();
            UpdateFx(step);
            if (!IsServer) return;
            if (blockade != null && blockade.enabled != isParked) blockade.enabled = isParked;
            if (isParked) CheckGround(step);
        }

        protected virtual bool isQuiet => true;

        bool Stirs()
        {
            if (simulates && !isParked || hasPassengers || isTowed) return true;
            if (streaming || Time.time - lastSnap < streamHold || spool > 0f || speed > quietPace || !tracked || !isQuiet) return true;
            VehicleMotion state = motion.Value;
            float left = health.Value;
            bool lit = lights.Value;
            bool same = left == quietHealth && lit == quietLights && state.Equals(quietMotion);
            quietHealth = left;
            quietLights = lit;
            quietMotion = state;
            if (!same || state.Has(VehicleMotion.flagEngine)) return true;
            transform.GetPositionAndRotation(out Vector3 position, out Quaternion rotation);
            return (position - lastPosition).sqrMagnitude > 0.000001f || Mathf.Abs(Quaternion.Dot(rotation, lastRotation)) < 0.999999f;
        }

        bool Dozes(ref float step)
        {
            if (quietTime < quietDelay + Mathf.Repeat(NetworkObjectId * 0.37f, 1f) * quietGap)
            {
                quietTime += step;
                quietDebt = 0f;
                return false;
            }
            quietDebt += step;
            if (quietDebt < quietGap) return true;
            step = quietDebt;
            quietDebt = 0f;
            return false;
        }

        void Track(float step)
        {
            if (step <= 0f) return;
            Vector3 position = transform.position;
            Quaternion rotation = transform.rotation;
            if (!tracked || (position - lastPosition).sqrMagnitude > 400f)
            {
                tracked = true;
                lastPosition = position;
                lastRotation = rotation;
            }
            if (simulates && !body.isKinematic)
            {
                velocity = body.linearVelocity;
                spin = body.angularVelocity;
            }
            else
            {
                float blend = 1f - Mathf.Exp(-14f * step);
                velocity = streaming ? streamVelocity : Vector3.Lerp(velocity, (position - lastPosition) / step, blend);
                (rotation * Quaternion.Inverse(lastRotation)).ToAngleAxis(out float angle, out Vector3 axis);
                if (angle > 180f) angle -= 360f;
                Vector3 turned = IsFinite(axis) ? axis * (angle * Mathf.Deg2Rad / step) : Vector3.zero;
                spin = Vector3.Lerp(spin, turned, blend);
            }
            lastPosition = position;
            lastRotation = rotation;
            forwardSpeed = Vector3.Dot(velocity, transform.forward);
            speed = velocity.magnitude;
        }

        protected virtual void CheckGround(float step)
        {
            parkCheck -= step;
            if (parkCheck > 0f) return;
            parkCheck = 2f + Mathf.Repeat(NetworkObjectId * 0.37f, 1f);
            Vector3 origin = transform.TransformPoint(new Vector3(0f, 0.6f, 0f));
            if (!Physics.Raycast(origin, Vector3.down, 1.6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) Wake();
        }

        protected virtual void Animate(float step)
        {
        }

        public static bool IsFinite(Vector3 value) => !float.IsNaN(value.x) && !float.IsNaN(value.y) && !float.IsNaN(value.z) && !float.IsInfinity(value.x) && !float.IsInfinity(value.y) && !float.IsInfinity(value.z);

        public static Vehicle Of(Component part) => part != null ? part.GetComponentInParent<Vehicle>() : null;

        public static bool Carries(Collider part, Transform rider)
        {
            if (part == null || rider == null) return false;
            if (part.gameObject.layer == Layers.enemy) return AnimalBehaviour.Carries(part, rider);
            if (part.gameObject.layer != Layers.vehicleHull) return false;
            Vehicle vehicle = part.GetComponentInParent<Vehicle>();
            if (vehicle == null) return false;
            for (int i = 0; i < vehicle.seats.Length; i++)
            {
                PlayerAgent occupant = vehicle.seats[i].occupant;
                if (occupant != null && occupant.transform == rider) return true;
            }
            return false;
        }
    }
}
