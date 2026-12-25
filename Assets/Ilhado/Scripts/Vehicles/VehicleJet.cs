using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class VehicleJet : Vehicle
    {
        const int groundLayers = Layers.worldMask | Layers.defaultMask | Layers.structureMask;
        const float probeLift = 1.1f;
        const float probeReach = 0.45f;
        const float approachHeight = 46f;
        const float warnRoom = 90f;
        const float freeAngle = 84f;
        const float hardTouch = 13f;
        const float guideReach = 330f;
        const float guideHeight = 75f;
        const float rollBrake = 9f;
        const float coastTime = 3f;
        const float restTime = 0.8f;

        public float cruiseSpeed = 50f;
        public float fastSpeed = 64f;
        public float boostSpeed = 84f;
        public float slowSpeed = 26f;
        public float stallSpeed = 19f;
        public float liftSpeed = 25f;
        public float gearSpeed = 38f;
        public float thrust = 15f;
        public float airBrake = 12f;
        public float wheelBrake = 15f;
        public float turnRate = 64f;
        public float climbRate = 48f;
        public float bankLimit = 68f;
        public float climbLimit = 58f;
        public float diveLimit = 62f;
        public float agility = 2.4f;
        public float ceiling = 300f;
        public float gentleTouch = 7.5f;
        public float outerRoom = 330f;
        public Vector3 inertia = new Vector3(9000f, 11000f, 4200f);
        public Vector3[] wheels = { new Vector3(0f, 0f, 1.4f), new Vector3(-1f, 0f, -1f), new Vector3(1f, 0f, -1f) };

        public bool isLanded { get; private set; } = true;
        public bool isLandedShown => IsSpawned && !motion.Value.Has(VehicleMotion.flagAir);
        public float altitude { get; private set; }
        public float pace { get; private set; }
        public float heading { get; private set; }
        public float climb { get; private set; }
        public float bank { get; private set; }
        public bool isStalling { get; private set; }
        public bool isBoosting { get; private set; }
        public bool isApproaching { get; private set; }
        public bool isLost { get; private set; }
        public bool isLeaving { get; private set; }
        public bool isGuided { get; private set; }
        public float danger { get; private set; }
        public Vector3 aim { get; private set; } = Vector3.forward;

        readonly float[] gaps = new float[3];
        readonly Vector3[] marks = new Vector3[3];
        static readonly float[] looks = { 0.3f, 0.65f, 1.05f, 1.55f, 2.15f };

        float headingRate;
        float climbNow;
        float sinking;
        float takeoff = -10f;
        float lastSimulated = -10f;
        float landedAt = -10f;
        float stuckTime;
        Vector3 course = Vector3.forward;
        Vector3 groundUp = Vector3.up;
        Vector3 shove;
        int touching;
        float gapMean;
        bool steerFree;
        bool wasWet;

        public override float spoolSeconds => 1.3f;
        public override bool isAircraft => true;
        public override bool canRun => isRunnable && fuel.Value > 0f && !wasWet;
        public override bool canBoard => isRunnable && !isTipped && speed < boardSpeed && isLandedShown;
        public override float roomNeeded => Mathf.Max(kind == "b2" ? 7.2f : 4f, base.roomNeeded);
        protected override bool canRest => isLanded || isTipped;
        protected override bool isQuiet => !lights.Value;
        protected override float boundsSlack => outerRoom + 60f;

        protected override void Awake()
        {
            base.Awake();
            body.automaticInertiaTensor = false;
            body.inertiaTensor = inertia;
            body.inertiaTensorRotation = Quaternion.identity;
            body.maxAngularVelocity = 9f;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        protected override VehicleMotion BuildMotion()
        {
            VehicleMotion next = base.BuildMotion();
            next.flags &= unchecked((byte)~(VehicleMotion.flagEngine | VehicleMotion.flagBrake));
            if (isDriven && canRun && !isTowed) next.flags |= VehicleMotion.flagEngine;
            if (!isLanded) next.flags |= VehicleMotion.flagAir;
            if (isBoosting) next.flags |= VehicleMotion.flagSlide;
            if (isStalling) next.flags |= VehicleMotion.flagStall;
            next.steer = (sbyte)Mathf.RoundToInt(Mathf.Clamp(headingRate / Mathf.Max(1f, turnRate), -1f, 1f) * 100f);
            next.power = (sbyte)Mathf.RoundToInt(Mathf.Clamp01(isDriven && canRun ? Mathf.Max(pace / boostSpeed, Mathf.Abs(input.move.y) * 0.4f) : 0f) * 100f);
            return next;
        }

        void Resync()
        {
            Vector3 linear = body.linearVelocity;
            Vector3 euler = body.rotation.eulerAngles;
            heading = euler.y;
            climb = -Mathf.DeltaAngle(0f, euler.x);
            bank = -Mathf.DeltaAngle(0f, euler.z);
            pace = isLanded ? Vector3.Dot(linear, body.rotation * Vector3.forward) : linear.magnitude;
            course = linear.sqrMagnitude > 4f ? linear.normalized : body.rotation * Vector3.forward;
            headingRate = 0f;
            climbNow = 0f;
            sinking = 0f;
            shove = Vector3.zero;
            steerFree = false;
        }

        protected override void Simulate()
        {
            Vector3 position = body.position;
            Quaternion turn = body.rotation;
            Vector3 linear = body.linearVelocity;
            bool fresh = Time.fixedTime - lastSimulated > 0.2f;
            lastSimulated = Time.fixedTime;
            Probe(position, turn);
            if (fresh)
            {
                isLanded = touching > 0 || altitude < 0.8f;
                Resync();
            }
            Wet(position, linear);
            if (!isRunnable || isTipped && isLanded)
            {
                isBoosting = false;
                isStalling = false;
                return;
            }
            bool stuck = !isLanded && !isDriven && altitude < 1.2f && linear.sqrMagnitude < 1f;
            stuckTime = stuck ? stuckTime + dt : 0f;
            if (stuckTime > restTime) isLanded = true;
            if (isLanded) Taxi(position, turn, linear);
            else Soar(position, turn, linear);
        }

        void Probe(Vector3 position, Quaternion turn)
        {
            touching = 0;
            gapMean = 0f;
            Vector3 up = turn * Vector3.up;
            Vector3 down = -up;
            int seen = 0;
            Vector3 normals = Vector3.zero;
            for (int i = 0; i < 3; i++)
            {
                Vector3 origin = position + turn * wheels[i] + up * probeLift;
                bool found = Physics.Raycast(origin, down, out RaycastHit hit, probeLift + probeReach, groundLayers, QueryTriggerInteraction.Ignore);
                gaps[i] = found ? hit.distance - probeLift : 9f;
                marks[i] = found ? hit.point : origin + down * (probeLift + probeReach);
                if (!found) continue;
                seen++;
                normals += hit.normal;
                gapMean += gaps[i];
                if (gaps[i] < 0.07f) touching++;
            }
            gapMean = seen > 0 ? gapMean / seen : 9f;
            groundUp = seen > 0 ? normals.normalized : Vector3.up;
            if (seen == 3)
            {
                Vector3 plane = Vector3.Cross(marks[2] - marks[0], marks[1] - marks[0]).normalized;
                if (plane.y < 0f) plane = -plane;
                if (plane.y > 0.6f) groundUp = plane;
            }
            altitude = Mathf.Max(0f, position.y - LandUnder(position));
        }

        float LandUnder(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return 0f;
            float ground = Mathf.Max(terrain.GetHeight(position.x, position.z), terrain.seaLevel);
            if (Physics.Raycast(position + Vector3.up * 0.8f, Vector3.down, out RaycastHit hit, 80f, groundLayers, QueryTriggerInteraction.Ignore)) ground = Mathf.Max(ground, hit.point.y);
            return ground;
        }

        void Wet(Vector3 position, Vector3 linear)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            float level = WaterSurface.isReady ? WaterSurface.HeightAt(position) : terrain.seaLevel;
            float depth = level - position.y;
            bool wet = depth > 0.1f && terrain.GetHeight(position.x, position.z) < terrain.seaLevel - 0.3f;
            if (wet && !wasWet && isRunnable && linear.magnitude > crashSpeed) ReportCrash(linear.magnitude, position, Vector3.up);
            wasWet = wet;
            if (!wet) return;
            isLanded = true;
            float sunk = Mathf.Clamp01(depth / 1.4f);
            body.AddForce(Vector3.up * (9.81f * 1.12f * sunk) - linear * (2.6f * sunk), ForceMode.Acceleration);
            body.AddTorque(Vector3.Cross(transform.up, Vector3.up) * (5f * sunk) - body.angularVelocity * (2f * sunk), ForceMode.Acceleration);
        }

        void Taxi(Vector3 position, Quaternion turn, Vector3 linear)
        {
            isLeaving = false;
            isStalling = false;
            isApproaching = false;
            isGuided = false;
            danger = 0f;
            sinking = 0f;
            climb = -Mathf.DeltaAngle(0f, turn.eulerAngles.x);
            bank = -Mathf.DeltaAngle(0f, turn.eulerAngles.z);
            if (touching == 0 && gapMean > 0.5f)
            {
                if (wasWet) return;
                if (linear.magnitude > stallSpeed * 0.8f) Lift(false);
                else isLanded = altitude < 1.2f;
                return;
            }
            Vector3 ahead = Vector3.ProjectOnPlane(turn * Vector3.forward, groundUp).normalized;
            Vector3 side = Vector3.Cross(groundUp, ahead);
            float along = Vector3.Dot(linear, ahead);
            float across = Vector3.Dot(linear, side);
            bool powered = canRun && isDriven && spool > 0.9f;
            float push = powered ? input.move.y : 0f;
            bool hurry = powered && input.boost && push > 0.1f;
            isBoosting = hurry;
            float change;
            if (push > 0.05f) change = Mathf.Min((hurry ? boostSpeed : fastSpeed) - along, thrust * (hurry ? 1.5f : 1f) * push * dt);
            else if (isDriven && input.move.y < -0.05f && along > 0.6f) change = -Mathf.Min(along, wheelBrake * dt);
            else if (push < -0.05f) change = Mathf.Max(-3.6f - along, -5f * dt);
            else change = -Mathf.Sign(along) * Mathf.Min(Mathf.Abs(along), (isDriven && !(GameSettings.safeFlight && landedAt > 0f) ? 3.2f : rollBrake) * dt);
            along += change;
            across = Mathf.MoveTowards(across, 0f, 26f * dt);
            pace = along;
            heading = turn.eulerAngles.y;
            float limit = Mathf.Lerp(64f, 20f, Mathf.InverseLerp(4f, liftSpeed, Mathf.Abs(along)));
            float wanted = 0f;
            if (isDriven && Mathf.Abs(input.move.x) > 0.08f) wanted = input.move.x * limit;
            else if (isDriven && !steerFree && push > 0.05f) wanted = Mathf.Clamp(Mathf.DeltaAngle(heading, input.yaw) * 1.8f, -limit, limit);
            wanted *= Mathf.Clamp(along / 3f, -1f, 1f);
            headingRate = Mathf.MoveTowards(headingRate, wanted, 240f * dt);
            course = ahead;
            aim = ahead;
            if (push > 0.05f && Time.fixedTime > landedAt + 0.6f) landedAt = -10f;
            bool leave = powered && along > liftSpeed && (push > 0.05f || input.lift > 0.05f) && Time.fixedTime - landedAt > 0.6f;
            if (leave)
            {
                Lift(true);
                return;
            }
            float settle = Mathf.Clamp(-gapMean / dt * 0.22f, -3.5f, 5f);
            body.linearVelocity = ahead * along + side * across + groundUp * settle + Vector3.up * (9.81f * dt);
            float nose = Mathf.InverseLerp(liftSpeed * 0.72f, liftSpeed, along) * (push > 0.05f ? 5f : 0f);
            Vector3 fix = Vector3.Cross(turn * Vector3.up, groundUp) * (7f / Mathf.Max(0.2f, 1f));
            Vector3 lift = -(turn * Vector3.right) * (Mathf.Clamp(nose - Vector3.SignedAngle(groundUp, turn * Vector3.up, -(turn * Vector3.right)), -8f, 8f) * 0.06f);
            body.angularVelocity = fix + groundUp * (headingRate * Mathf.Deg2Rad) + (nose > 0f ? lift : Vector3.zero);
        }

        void Lift(bool powered)
        {
            isLanded = false;
            takeoff = powered ? Time.fixedTime : -10f;
            Vector3 linear = body.linearVelocity;
            pace = Mathf.Max(Mathf.Abs(pace), linear.magnitude);
            course = linear.sqrMagnitude > 4f ? linear.normalized : body.rotation * Vector3.forward;
            heading = body.rotation.eulerAngles.y;
            climb = Mathf.Max(powered ? 5f : 0f, climb);
            climbNow = 0f;
            sinking = 0f;
        }

        void Touchdown(Vector3 position, float sink)
        {
            isLanded = true;
            landedAt = Time.fixedTime;
            isStalling = false;
            headingRate = 0f;
            TouchRpc(position, Mathf.Clamp01(sink / 6f));
        }

        void Soar(Vector3 position, Quaternion turn, Vector3 linear)
        {
            bool powered = canRun && isDriven && spool > 0.6f;
            float measured = Vector3.Dot(linear, course);
            if (measured < pace - 7f) pace = Mathf.Max(4f, measured);
            Vector2 move = isDriven ? input.move : Vector2.zero;
            float lift = isDriven ? Mathf.Clamp(input.lift, -1f, 1f) : 0f;
            isBoosting = powered && input.boost && move.y > -0.1f;
            bool slowing = isDriven && move.y < -0.1f;
            float goalYaw = heading;
            bool coasting = !isDriven && Time.time - pilotedAt < coastTime;
            float goalClimb = powered || coasting ? climb : isDriven || pace < stallSpeed ? -9f : -diveLimit;
            bool safe = isDriven && GameSettings.safeFlight;
            float highest = safe ? climbLimit : freeAngle;
            float lowest = safe ? diveLimit : freeAngle;
            if (isDriven && !steerFree)
            {
                goalYaw = input.yaw;
                goalClimb = -input.pitch;
            }
            aim = Quaternion.Euler(-goalClimb, goalYaw, 0f) * Vector3.forward;
            if (Mathf.Abs(move.x) > 0.08f) goalYaw = heading + move.x * 80f;
            if (lift > 0.05f) goalClimb = Mathf.Max(goalClimb, 12f) + 22f * lift;
            else if (lift < -0.05f) goalClimb = Mathf.Min(goalClimb, 0f) + 26f * lift;
            goalClimb = Mathf.Clamp(goalClimb, -lowest, highest);
            isGuided = safe && powered && !isBoosting && move.y < 0.1f && goalClimb < 1f && Time.fixedTime - takeoff > 8f && Lined(position);
            slowing |= isGuided;
            isApproaching = isDriven && altitude < approachHeight && (slowing || !powered || safe && pace < gearSpeed && Time.fixedTime - takeoff > 6f);
            bool leaving = powered && Time.fixedTime - takeoff < (safe ? 7f : 2.5f) && altitude < 24f;
            isLeaving = leaving;
            if (leaving) goalClimb = Mathf.Max(goalClimb, lift < -0.05f ? 2f : 13f);
            else if (isApproaching && slowing && goalClimb > -4f && lift < 0.05f) goalClimb = Mathf.Min(goalClimb, 1f) - 5f;
            if (isApproaching && !leaving) AlignRunway(position, ref goalYaw, move.x);
            KeepIn(position, ref goalYaw);
            float top = ceiling - position.y;
            goalClimb = Mathf.Min(goalClimb, top * 0.8f);
            goalClimb = AvoidGround(position, goalClimb, lift, leaving, safe);
            float steady = Mathf.Clamp01(pace / Mathf.Max(1f, stallSpeed));
            float hold = steady * steady;
            isStalling = pace < stallSpeed && !leaving;
            if (isStalling) goalClimb = Mathf.Min(goalClimb, Mathf.Lerp(-28f, 6f, hold));
            if (!powered && !coasting) goalClimb = Mathf.Min(goalClimb, Mathf.Lerp(-14f, 24f, Mathf.InverseLerp(stallSpeed, fastSpeed, pace)));

            float grip = Mathf.Lerp(0.45f, 1f, hold) * Mathf.Lerp(1f, 0.8f, Mathf.InverseLerp(fastSpeed, boostSpeed, pace));
            float most = turnRate * grip;
            float wantedRate = Mathf.Clamp(Mathf.DeltaAngle(heading, goalYaw) * agility, -most, most);
            headingRate = Mathf.MoveTowards(headingRate, wantedRate, 230f * dt);
            heading = Mathf.Repeat(heading + headingRate * dt, 360f);
            float rise = climbRate * grip * (danger > 0.5f ? 1.7f : 1f);
            float wantedClimb = Mathf.Clamp((goalClimb - climb) * agility, -rise, rise);
            climbNow = Mathf.MoveTowards(climbNow, wantedClimb, 260f * dt);
            climb = Mathf.Clamp(climb + climbNow * dt, -Mathf.Min(lowest + 10f, freeAngle), Mathf.Min(highest + 10f, freeAngle));

            float slope = Mathf.Sin(climb * Mathf.Deg2Rad);
            float goalPace = isBoosting ? boostSpeed : slowing ? slowSpeed : move.y > 0.1f ? fastSpeed : isApproaching && !leaving ? Mathf.Min(pace, cruiseSpeed) : cruiseSpeed;
            float change = powered ? Mathf.Clamp((goalPace - pace) * 1.1f, -airBrake * (slowing ? 1.25f : 0.8f), thrust * (isBoosting ? 1.6f : 1f)) - slope * 4.5f : -slope * 9.81f - 0.9f - (slowing ? 5f : 0f);
            pace = Mathf.Clamp(pace + change * dt, 3f, boostSpeed * 1.12f);
            sinking = isStalling ? Mathf.Min(sinking + (1f - hold) * 9.81f * dt, 26f) : Mathf.MoveTowards(sinking, 0f, 16f * dt);

            Vector3 nose = Quaternion.Euler(-climb, heading, 0f) * Vector3.forward;
            course = Vector3.Slerp(course, nose, 1f - Mathf.Exp(-5.5f * dt)).normalized;
            shove = Vector3.MoveTowards(shove, Vector3.zero, 14f * dt);
            Vector3 next = course * pace + Vector3.down * sinking + shove;
            if (isApproaching && !isStalling || leaving)
            {
                float most01 = 1.5f + altitude * 0.34f;
                if (next.y < -most01) next.y = Mathf.Lerp(next.y, -most01, Mathf.InverseLerp(0.7f, 0.9f, steady));
            }
            float room = isApproaching ? Mathf.InverseLerp(1f, 9f, altitude) : 1f;
            float wantedBank = Mathf.Clamp(headingRate / Mathf.Max(1f, turnRate), -1f, 1f) * bankLimit * Mathf.Lerp(0.12f, 1f, room);
            bank = Mathf.Lerp(bank, wantedBank, 1f - Mathf.Exp(-6.5f * dt));
            float flare = Mathf.InverseLerp(gearSpeed + 6f, slowSpeed, pace) * 6f;
            Quaternion target = Quaternion.Euler(-(climb + flare), heading, -bank);
            (target * Quaternion.Inverse(turn)).ToAngleAxis(out float angle, out Vector3 axis);
            if (angle > 180f) angle -= 360f;
            body.angularVelocity = IsFinite(axis) ? Vector3.ClampMagnitude(axis * (angle * Mathf.Deg2Rad / dt * 0.35f), 8f) : Vector3.zero;
            body.linearVelocity = next + Vector3.up * (9.81f * dt);
            if (touching == 0 || leaving && Time.fixedTime - takeoff < 1.2f || next.y > 0.6f) return;
            bool flat = groundUp.y > 0.86f && Mathf.Abs(bank) < 40f && !wasWet;
            if (!flat || !isDriven && pace > stallSpeed || -next.y > hardTouch) return;
            if (-next.y > gentleTouch) ReportCrash(gentleSpeed + (-next.y - gentleTouch) * 1.6f, position, groundUp);
            Touchdown(position, -next.y);
        }

        void KeepIn(Vector3 position, ref float goalYaw)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            float away = new Vector2(position.x, position.z).magnitude - terrain.boundaryRadius;
            Vector3 inward = new Vector3(-position.x, 0f, -position.z).normalized;
            float facing = Vector3.Dot(inward, Quaternion.Euler(0f, heading, 0f) * Vector3.forward);
            if (isLost) isLost = away > outerRoom - warnRoom * 1.8f && facing < 0.8f;
            else isLost = away > outerRoom - warnRoom && facing < 0.35f;
            if (isLost) goalYaw = Mathf.Atan2(inward.x, inward.z) * Mathf.Rad2Deg;
        }

        float AvoidGround(Vector3 position, float goal, float lift, bool leaving, bool safe)
        {
            TerrainGenerator terrain = Game.terrain;
            danger = 0f;
            if (terrain == null || !terrain.isGenerated) return goal;
            float flying = Mathf.Max(8f, pace);
            float margin = isApproaching && !leaving ? -0.8f : leaving ? 2.5f : lift < -0.05f ? 3.5f : 8f;
            float need = -90f;
            float under = Mathf.Max(terrain.GetHeight(position.x, position.z), terrain.seaLevel);
            for (int i = leaving ? 1 : 0; i < looks.Length; i++)
            {
                float away = flying * looks[i];
                Vector3 spot = position + Quaternion.Euler(0f, heading + headingRate * looks[i] * 0.5f, 0f) * Vector3.forward * away;
                bool settling = isApproaching && !leaving;
                float ground = Mathf.Max(terrain.GetHeight(spot.x, spot.z), terrain.seaLevel + (settling ? 1.6f : 0f));
                if (settling && i > 0 && ground < under + 2.5f) continue;
                ground += settling && i > 0 ? 3f : margin;
                need = Mathf.Max(need, Mathf.Atan2(ground - position.y, away) * Mathf.Rad2Deg);
            }
            if (!isApproaching || leaving || altitude > 7f)
            {
                Vector3 way = Quaternion.Euler(-Mathf.Min(climb, goal), heading, 0f) * Vector3.forward;
                float reach = flying * 1.5f + 6f;
                if (Physics.SphereCast(position + Vector3.up * 1.4f, 2.4f, way, out RaycastHit hit, reach, groundLayers, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.7f) need = Mathf.Max(need, climb + Mathf.Lerp(34f, 8f, hit.distance / reach));
            }
            if (need <= goal) return goal;
            if (isApproaching && !leaving && need < climb + 2f) return need;
            danger = Mathf.InverseLerp(0f, 22f, need - climb);
            if (!safe) return goal;
            return Mathf.Min(need + 3f, climbLimit);
        }

        bool Lined(Vector3 position)
        {
            if (altitude > guideHeight || !AirStrip.Nearest(position, heading, out AirStrip.Line line)) return false;
            Vector3 way = line.start - position;
            way.y = 0f;
            if (way.sqrMagnitude > guideReach * guideReach || Mathf.Abs(Mathf.DeltaAngle(heading, line.yaw)) > 32f) return false;
            Quaternion turn = Quaternion.Euler(0f, line.yaw, 0f);
            float ahead = Vector3.Dot(way, turn * Vector3.forward);
            float aside = Mathf.Abs(Vector3.Dot(way, turn * Vector3.right));
            return ahead > -line.length * 0.5f && aside < 14f + Mathf.Max(0f, ahead) * 0.3f;
        }

        void AlignRunway(Vector3 position, ref float goalYaw, float stick)
        {
            if (Mathf.Abs(stick) > 0.08f || !AirStrip.Nearest(position, heading, out AirStrip.Line line)) return;
            float turned = Mathf.DeltaAngle(goalYaw, line.yaw);
            if (Mathf.Abs(turned) > 40f) return;
            Vector3 side = Quaternion.Euler(0f, line.yaw, 0f) * Vector3.right;
            float aside = Vector3.Dot(position - line.start, side);
            float blend = Mathf.InverseLerp(45f, 12f, Mathf.Abs(aside)) * Mathf.InverseLerp(40f, 18f, Mathf.Abs(turned));
            float wanted = line.yaw - Mathf.Clamp(aside * 1.5f, -22f, 22f);
            goalYaw = Mathf.LerpAngle(goalYaw, wanted, blend * 0.9f);
        }
    }
}
