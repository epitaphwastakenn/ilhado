using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class VehicleHeli : Vehicle
    {
        const int groundLayers = Layers.worldMask | Layers.defaultMask | Layers.structureMask;
        const float probeLift = 0.7f;
        const float touchGap = 0.09f;
        const float waterHover = 1.3f;
        const float tiltShare = 0.45f;
        const float hurriedSpool = 0.45f;
        const float hubRoom = 0.3f;
        const float pilotSpin = 7f;
        const float looseSpin = 2.4f;
        const float looseInertia = 6f;

        public float cruiseSpeed = 23f;
        public float boostSpeed = 32f;
        public float strafeSpeed = 13f;
        public float reverseSpeed = 10f;
        public float climbSpeed = 8f;
        public float sinkSpeed = 7f;
        public float glideSpeed = 14f;
        public float glideSink = 5.5f;
        public float speedGain = 1f;
        public float brakeGain = 1.4f;
        public float pushLimit = 7f;
        public float brakeLimit = 9f;
        public float dragRate = 0.1f;
        public float keelRate = 1.1f;
        public float maxTilt = 32f;
        public float attitudeRate = 6f;
        public float turnGain = 2.8f;
        public float turnLimit = 92f;
        public float ceiling = 120f;
        const float roofGap = 9f;
        public float rotorRadius = 4.15f;
        public float spoolTime = 3.2f;
        public Vector3 skids = new Vector3(1.04f, 1.55f, -1.4f);
        public Vector3 inertia = new Vector3(4300f, 4800f, 1700f);
        public Collider rotorShield;

        public float rotor { get; private set; }
        public float altitude { get; private set; }
        public bool isLanded { get; private set; } = true;
        public bool isGliding => IsSpawned && isDriven && !isTowed && !isLandedShown && !engineOn && rotor > 0.05f;
        public bool isLandedShown => IsSpawned && !motion.Value.Has(VehicleMotion.flagAir);
        public Vector3 groundPoint { get; private set; }
        public Vector3 groundNormal { get; private set; } = Vector3.up;
        public bool overWater { get; private set; }
        public float touchdown { get; private set; }

        readonly float[] gaps = new float[4];
        float heading;
        float headingRate;
        float goalHeading;
        float holdHeight;
        float climbRamp;
        float landTimer;
        float lastSimulated = -10f;
        float surface;
        float surfaceAhead;
        float assist;
        int touching;
        float lastFall;
        bool anchored;
        Vector3 anchor;
        Vector3 pushShown;
        float rotorTop;
        bool loose;

        public override float spoolSeconds => wasJustDropped ? spoolTime * hurriedSpool : spoolTime;
        public override float roofHeight => rotorTop;
        public override bool isAircraft => true;
        public override bool canRun => isRunnable && fuel.Value > 0f && !drowned && !isRotorGone;
        public override bool canBoard => isRunnable && !isTipped && speed < boardSpeed && altitude < 2.5f;
        protected override bool canRest => isLanded || isTipped;
        protected override bool isQuiet => rotor <= 0f && !lights.Value;

        bool drowned;

        protected virtual float hangDepth => 0f;
        protected virtual bool guidesLanding => true;

        protected override VehicleMotion BuildMotion()
        {
            VehicleMotion next = base.BuildMotion();
            next.flags &= unchecked((byte)~(VehicleMotion.flagEngine | VehicleMotion.flagBrake));
            if (canRun && isDriven && !isTowed) next.flags |= VehicleMotion.flagEngine;
            if (!isLanded) next.flags |= VehicleMotion.flagAir;
            return next;
        }

        protected override void Awake()
        {
            base.Awake();
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.automaticInertiaTensor = false;
            body.inertiaTensor = inertia;
            body.inertiaTensorRotation = Quaternion.identity;
            body.maxDepenetrationVelocity = 3f;
            rotorTop = Mathf.Max(shape.max.y, mast != null ? transform.InverseTransformPoint(mast.position).y + hubRoom : 0f);
        }

        void Resync()
        {
            heading = body.rotation.eulerAngles.y;
            goalHeading = heading;
            headingRate = 0f;
            holdHeight = body.position.y + body.linearVelocity.y * 0.4f;
            climbRamp = body.linearVelocity.sqrMagnitude > 1f ? 1f : 0f;
            landTimer = 0f;
            anchored = false;
            assist = 0f;
            pushShown = Vector3.zero;
            steerFree = false;
        }

        void Settle(bool wanted)
        {
            if (loose == wanted) return;
            loose = wanted;
            body.maxAngularVelocity = wanted ? looseSpin : pilotSpin;
            body.inertiaTensor = wanted ? inertia * looseInertia : inertia;
        }

        protected override void Simulate()
        {
            Vector3 position = body.position;
            Vector3 linear = body.linearVelocity;
            Quaternion turn = body.rotation;
            Vector3 top = turn * Vector3.up;
            bool fresh = Time.fixedTime - lastSimulated > 0.2f;
            lastSimulated = Time.fixedTime;
            if (fresh) Resync();
            Settle(!isDriven);
            Probe(position, turn, linear);
            if (fresh) isLanded = touching >= 2 || altitude < 0.15f;
            if (touching == 0) lastFall = linear.y;
            Float(position, linear);
            if (!isRunnable)
            {
                isLanded = touching >= 2;
                return;
            }
            if (isRotorGone)
            {
                if (isLanded) Rest(turn, linear, top);
                else Drop(linear, top);
                return;
            }
            if (!isDriven)
            {
                if (isLanded) Rest(turn, linear, top);
                else Fall(turn, linear, top);
                return;
            }
            bool powered = canRun && spool > 0.9f;
            bool glide = !isLanded && !canRun;
            Vector2 move = input.move;
            float lift = Mathf.Clamp(input.lift, -1f, 1f);
            bool boost = input.boost;
            if (!steerFree) goalHeading = input.yaw;
            if (isLanded)
            {
                if (!powered || lift < 0.05f)
                {
                    Rest(turn, linear, top);
                    return;
                }
                isLanded = false;
                climbRamp = 0f;
                holdHeight = position.y + 0.5f;
                heading = turn.eulerAngles.y;
                headingRate = 0f;
                anchored = false;
            }
            Vector3 flat = new Vector3(linear.x, 0f, linear.z);
            Vector3 desired = Wanted(move, lift < -0.05f || glide, boost, glide);
            float upward = Vertical(position, linear, flat, lift, boost, glide);
            desired = Restrain(position, flat, desired, glide, ref upward);
            Fly(position, linear, flat, turn, top, desired, upward, glide, dt);
            Touch(linear, lift, glide);
        }

        Vector3 Wanted(Vector2 move, bool sinking, bool boost, bool glide)
        {
            float ahead = move.y >= 0f ? move.y * (glide ? glideSpeed : boost ? boostSpeed : cruiseSpeed) : move.y * reverseSpeed;
            float near = Mathf.Lerp(0.3f, 1f, Mathf.InverseLerp(0.15f, 2.6f, altitude));
            Vector3 wish = Quaternion.Euler(0f, heading, 0f) * new Vector3(move.x * (glide ? strafeSpeed * 0.6f : strafeSpeed), 0f, ahead) * near;
            return sinking ? Vector3.ClampMagnitude(wish, 2.5f + altitude * 2.2f) : wish;
        }

        float SinkLimit(float room, bool boost) => Mathf.Clamp(0.85f + Mathf.Max(0f, room) * 0.6f, 0.85f, boost ? sinkSpeed * 1.5f : sinkSpeed);

        float Vertical(
            Vector3 position,
            Vector3 linear,
            Vector3 flat,
            float lift,
            bool boost,
            bool glide
        )
        {
            float room = position.y - surface - hangDepth;
            float ahead = Mathf.Min(room, position.y - surfaceAhead - hangDepth);
            if (glide)
            {
                holdHeight = position.y;
                return room < 6.5f ? -Mathf.Lerp(1.5f, glideSink, room / 6.5f) : -glideSink;
            }
            climbRamp = Mathf.MoveTowards(climbRamp, 1f, dt / 0.9f);
            float pace = flat.magnitude;
            float clear = 5.5f * Mathf.InverseLerp(6f, 16f, pace);
            float lowest = surfaceAhead + clear + hangDepth;
            float wanted;
            if (lift > 0.05f)
            {
                float thin = Mathf.Clamp01((TopHeight(position) - position.y) / 14f);
                wanted = climbSpeed * (boost ? 1.3f : 1f) * lift * climbRamp * thin;
                holdHeight = position.y + Mathf.Max(0f, linear.y) * 0.32f;
            }
            else if (lift < -0.05f)
            {
                wanted = SinkLimit(ahead, boost) * lift;
                holdHeight = position.y + Mathf.Min(0f, linear.y) * 0.25f;
                if (overWater) wanted = Mathf.Max(wanted, (surface - position.y) * 1.8f);
                if (pace > 5f) wanted = Mathf.Max(wanted, (surfaceAhead + 0.9f - position.y) * 1.6f);
            }
            else
            {
                if (holdHeight < lowest && pace > 6f) holdHeight = Mathf.Min(lowest, position.y + 6f);
                if (overWater) holdHeight = Mathf.Max(holdHeight, surface);
                wanted = Mathf.Clamp((holdHeight - position.y) * 1.7f, -3.5f, climbSpeed);
            }
            if (lift > -0.05f && pace > 6f) wanted = Mathf.Max(wanted, Mathf.Min((lowest - position.y) * 1.6f, climbSpeed * 1.15f));
            return wanted;
        }

        float TopHeight(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return ceiling;
            float top = Mathf.Max(terrain.seaLevel + ceiling, terrain.GetHeight(position.x, position.z) + ceiling * 0.45f);
            if (!terrain.hasCeiling) return top;
            float roof = terrain.CeilingAt(position.x, position.z);
            for (int i = 0; i < 4; i++) roof = Mathf.Min(roof, terrain.CeilingAt(position.x + (i < 2 ? i * 18f - 9f : 0f), position.z + (i < 2 ? 0f : i * 18f - 45f)));
            return Mathf.Min(top, roof - roofGap);
        }

        Vector3 Restrain(Vector3 position, Vector3 flat, Vector3 desired, bool glide, ref float upward)
        {
            float pace = flat.magnitude;
            Vector3 course = pace > 2f ? flat : desired;
            float blocked = 0f;
            if (course.sqrMagnitude > 0.5f)
            {
                Vector3 way = course.normalized;
                float reach = rotorRadius + 1.5f + pace * 1.7f;
                Vector3 origin = position + Vector3.up * 1.9f;
                if (Physics.SphereCast(origin, 1.25f, way, out RaycastHit hit, reach, groundLayers, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.7f)
                {
                    if (!glide && pace > 5f && Vector3.Dot(desired, way) > 0f && !Physics.SphereCast(origin + Vector3.up * 9f, 1.25f, way, out _, reach, groundLayers, QueryTriggerInteraction.Ignore)) blocked = 1f;
                }
            }
            assist = Mathf.MoveTowards(assist, blocked, dt * (blocked > assist ? 5f : 2f));
            if (assist > 0.01f)
            {
                upward = Mathf.Max(upward, climbSpeed * 0.9f * assist);
                holdHeight = Mathf.Max(holdHeight, position.y + 1.2f * assist);
            }
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return desired;
            float edge = terrain.boundaryRadius - new Vector2(position.x, position.z).magnitude;
            if (edge > 70f) return desired;
            Vector3 outward = new Vector3(position.x, 0f, position.z).normalized;
            float leaving = Vector3.Dot(desired, outward);
            float most = Mathf.Max(-4f, (edge - 8f) * 0.42f);
            return leaving > most ? desired - outward * (leaving - most) : desired;
        }

        void Fly(
            Vector3 position,
            Vector3 linear,
            Vector3 flat,
            Quaternion turn,
            Vector3 top,
            Vector3 desired,
            float upward,
            bool glide,
            float step
        )
        {
            float gravity = Mathf.Abs(Physics.gravity.y);
            float pace = flat.magnitude;
            float near = Mathf.InverseLerp(0.1f, 2f, altitude);
            float limit = Mathf.Lerp(turnLimit * 0.4f, Mathf.Lerp(turnLimit, turnLimit * 0.72f, Mathf.InverseLerp(6f, boostSpeed, pace)), near);
            float wantedRate = Mathf.Clamp(Mathf.DeltaAngle(heading, goalHeading) * turnGain, -limit, limit);
            headingRate = Mathf.MoveTowards(headingRate, wantedRate, 340f * step);
            heading = Mathf.Repeat(heading + headingRate * step, 360f);

            bool braking = desired.sqrMagnitude < flat.sqrMagnitude;
            Vector3 push = Vector3.ClampMagnitude((desired - flat) * (braking ? brakeGain : speedGain), (braking ? brakeLimit : pushLimit) * (glide ? 0.6f : 1f));
            push += Vector3.Cross(Vector3.up * (headingRate * Mathf.Deg2Rad), flat) * 0.75f;
            bool idle = desired.sqrMagnitude < 0.04f && pace < 1.2f;
            if (!idle) anchored = false;
            else if (!anchored)
            {
                anchored = true;
                anchor = position + flat * 0.6f;
            }
            if (anchored)
            {
                Vector3 back = new Vector3(anchor.x - position.x, 0f, anchor.z - position.z);
                push += Vector3.ClampMagnitude(back * 0.7f, 2.2f);
            }
            push += Gusts(out float lifted) * near;
            pushShown = Vector3.Lerp(pushShown, push, 1f - Mathf.Exp(-6.5f * step));

            Vector3 lean = pushShown * tiltShare + flat * dragRate;
            float widest = Mathf.Lerp(7f, glide ? maxTilt * 0.65f : maxTilt, near);
            lean = Vector3.ClampMagnitude(lean, gravity * Mathf.Tan(widest * Mathf.Deg2Rad));
            Vector3 wantedTop = (Vector3.up * gravity + lean).normalized;
            Quaternion target = Quaternion.FromToRotation(Vector3.up, wantedTop) * Quaternion.Euler(0f, heading, 0f);
            (target * Quaternion.Inverse(turn)).ToAngleAxis(out float angle, out Vector3 axis);
            if (angle > 180f) angle -= 360f;
            Vector3 error = IsFinite(axis) ? axis * (angle * Mathf.Deg2Rad) : Vector3.zero;
            Vector3 around = body.angularVelocity - Vector3.up * (headingRate * Mathf.Deg2Rad);
            body.AddTorque(error * (attitudeRate * attitudeRate) - around * (attitudeRate * 1.85f), ForceMode.Acceleration);

            float power = glide ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 0.92f, rotor));
            float rise = Mathf.Clamp((upward + lifted * near - linear.y) * 3.4f, -8.5f, 11f);
            float thrust = Mathf.Clamp((gravity + rise) / Mathf.Max(0.55f, top.y), 0f, gravity * 2.4f) * power;
            Vector3 side = Quaternion.Euler(0f, heading, 0f) * Vector3.right;
            float keel = Mathf.Clamp(Vector3.Dot(desired - flat, side) * keelRate, -12f, 12f) * Mathf.InverseLerp(5f, 14f, pace);
            body.AddForce(top * thrust - flat * dragRate + side * keel + pushShown * ((1f - tiltShare) * power), ForceMode.Acceleration);
        }

        Vector3 Gusts(out float lifted)
        {
            float rough = Mathf.Clamp01(Weather.flightShake);
            float clock = Time.fixedTime;
            float seed = NetworkObjectId % 97 * 3.1f;
            float strength = 0.12f + rough * 3.4f;
            lifted = (Mathf.PerlinNoise(seed + 40f, clock * 0.55f) * 2f - 1f) * (0.05f + rough * 1.5f);
            return new Vector3(Mathf.PerlinNoise(seed, clock * 0.6f) * 2f - 1f, 0f, Mathf.PerlinNoise(seed + 20f, clock * 0.5f) * 2f - 1f) * strength;
        }

        void Touch(Vector3 linear, float lift, bool glide)
        {
            bool down = touching >= 2 && linear.y < 0.4f && (lift <= 0.05f || glide);
            landTimer = down ? landTimer + dt : 0f;
            if (landTimer < (touching >= 3 ? 0.06f : 0.35f)) return;
            touchdown = Mathf.Max(0f, -lastFall);
            isLanded = true;
            landTimer = 0f;
            assist = 0f;
            anchored = false;
        }

        void Rest(Quaternion turn, Vector3 linear, Vector3 top)
        {
            heading = turn.eulerAngles.y;
            goalHeading = heading;
            headingRate = 0f;
            holdHeight = body.position.y;
            pushShown = Vector3.zero;
            if (touching == 0 && altitude > 0.6f && !drowned)
            {
                isLanded = false;
                climbRamp = 1f;
                return;
            }
            if (touching < 2) return;
            Vector3 flat = new Vector3(linear.x, 0f, linear.z);
            body.AddForce(-flat * 5f, ForceMode.Acceleration);
            body.AddTorque(-body.angularVelocity * 4f, ForceMode.Acceleration);
            if (top.y > 0.8f) body.AddTorque(Vector3.Cross(top, groundNormal) * 6f, ForceMode.Acceleration);
        }

        void Float(Vector3 position, Vector3 linear)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            float level = WaterSurface.isReady ? WaterSurface.HeightAt(position) : terrain.seaLevel;
            float depth = level - position.y;
            bool wet = depth > 0f && terrain.GetHeight(position.x, position.z) < terrain.seaLevel;
            HitWater(wet, linear);
            drowned = wet && (drowned ? depth > 1.05f : depth > 1.6f);
            if (!wet) return;
            float sunk = Mathf.Clamp01(depth / 0.9f);
            body.AddForce(Vector3.up * (Mathf.Abs(Physics.gravity.y) * 1.25f * sunk) - linear * (2.4f * sunk), ForceMode.Acceleration);
            body.AddTorque(Vector3.Cross(transform.up, Vector3.up) * (6f * sunk) - body.angularVelocity * (2f * sunk), ForceMode.Acceleration);
            if (depth > 0.25f && !isLanded && linear.y < 0.5f && (!isDriven || input.lift < 0.05f)) isLanded = true;
            if (isLanded) touching = Mathf.Max(touching, 3);
        }

        void Probe(Vector3 position, Quaternion turn, Vector3 linear)
        {
            touching = 0;
            Vector3 up = turn * Vector3.up;
            for (int i = 0; i < 4; i++)
            {
                Vector3 origin = position + turn * new Vector3((i & 1) == 0 ? -skids.x : skids.x, probeLift, (i & 2) == 0 ? skids.y : skids.z);
                gaps[i] = Physics.Raycast(origin, -up, out RaycastHit near, probeLift + 1.2f, groundLayers, QueryTriggerInteraction.Ignore) ? near.distance - probeLift : 9f;
                if (gaps[i] < touchGap) touching++;
            }
            Survey(position, 70f);
            float low = surface;
            float pace = new Vector2(linear.x, linear.z).magnitude;
            if (pace > 3f)
            {
                for (int i = 1; i <= 4; i++) low = Mathf.Max(low, LandHeight(position.x + linear.x * i * 0.5f, position.z + linear.z * i * 0.5f));
            }
            surfaceAhead = low;
        }

        float LandHeight(float x, float z)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return -1000f;
            float ground = terrain.GetHeight(x, z);
            return ground < terrain.seaLevel - 0.45f ? terrain.seaLevel + waterHover : ground;
        }

        public void Survey(Vector3 position, float range)
        {
            TerrainGenerator terrain = Game.terrain;
            bool ready = terrain != null && terrain.isGenerated;
            float base01 = ready ? terrain.GetHeight(position.x, position.z) : -1000f;
            bool hitSolid = Physics.SphereCast(position + Vector3.up * 1.6f, 0.75f, Vector3.down, out RaycastHit hit, range, groundLayers, QueryTriggerInteraction.Ignore);
            float top = hitSolid ? Mathf.Max(hit.point.y, base01) : base01;
            groundNormal = hitSolid ? hit.normal : Vector3.up;
            overWater = ready && top < terrain.seaLevel - 0.45f;
            surface = overWater ? terrain.seaLevel + waterHover : top;
            groundPoint = new Vector3(position.x, overWater ? terrain.seaLevel : top, position.z);
            altitude = Mathf.Max(0f, position.y - groundPoint.y);
        }
    }
}
