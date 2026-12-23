using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class VehicleCar : Vehicle
    {
        const int groundLayers = Layers.worldMask | Layers.defaultMask | Layers.structureMask;
        const float probeRadius = 0.2f;

        public VehicleWheel[] wheels = new VehicleWheel[0];
        public Transform steeringWheel;
        public float steeringTurns = 1.2f;
        public float acceleration = 8.2f;
        public float reverseSpeed = 8f;
        public float brakePower = 17f;
        public float offroad = 0.72f;
        public float steerAngle = 34f;
        public float steerSpeed = 5f;
        public float turnRate = 9f;
        public float lateralGrip = 13f;
        public float rideFrequency = 1.9f;
        public float rideDamping = 0.5f;
        public float bump = 0.18f;
        public float leanHeight = 0.4f;
        public float downforce = 6f;
        public float wheelBase = 2.64f;
        public float pivotRate;
        public float fellKeep;
        public bool crushesRock;
        public float climb;
        public Vector2 steep = new Vector2(0.6f, 0.76f);
        public float fellSpeed = 7.5f;
        public float fellWidth;
        public float noseReach;
        public float fenceSpeed = 99f;
        public float wallSpeed = 99f;

        public float steer { get; private set; }
        public float slide { get; private set; }
        public int groundedWheels { get; private set; }
        public float engineLoad { get; private set; }
        public bool isStalled { get; private set; }
        public float airTime { get; private set; }

        const float fellMemory = 2.5f;
        const float shoveSpeed = 1.6f;

        struct Felled
        {
            public int node;
            public Collider trunk;
            public float time;
        }

        static readonly RaycastHit[] treeHits = new RaycastHit[12];
        readonly System.Collections.Generic.List<Felled> felled = new System.Collections.Generic.List<Felled>();
        readonly System.Collections.Generic.List<int> touchedPanels = new System.Collections.Generic.List<int>();

        float droop;
        float throttle;
        float tippedTime;
        float steerShown;
        Transform speedNeedle;
        Transform fuelNeedle;
        float speedDial;
        float fuelDial;
        Vector3 groundUp = Vector3.up;

        protected override void Awake()
        {
            base.Awake();
            speedNeedle = transform.Find("Visual/PonteiroV");
            fuelNeedle = transform.Find("Visual/PonteiroG");
            float omega = 2f * Mathf.PI * rideFrequency;
            droop = (Mathf.Abs(Physics.gravity.y) + downforce) / (omega * omega);
            for (int i = 0; i < wheels.Length; i++)
            {
                VehicleWheel wheel = wheels[i];
                if (wheel.pivot != null) wheel.rest = transform.InverseTransformPoint(wheel.pivot.position);
                wheel.normal = Vector3.up;
                wheel.grip = 1f;
            }
        }

        public override bool canRun => isRunnable && fuel.Value > 0f && !isStalled;
        protected override bool simulatesTowed => true;

        public override string hudStatus
        {
            get
            {
                VehicleMotion state = motion.Value;
                if (isBurning) return "Pegando fogo!";
                if (state.Has(VehicleMotion.flagStall)) return "Afogado: dê ré";
                if (fuel.Value <= 0f) return "Sem gasolina";
                return state.Has(VehicleMotion.flagReverse) ? "Ré" : string.Empty;
            }
        }

        protected override bool canRest => groundedWheels >= 3 || airTime < 0.2f && groundedWheels > 0 || isTipped;

        protected override VehicleMotion BuildMotion()
        {
            VehicleMotion next = base.BuildMotion();
            next.steer = (sbyte)Mathf.RoundToInt(steer * 100f);
            if (forwardSpeed < -0.6f) next.flags |= VehicleMotion.flagReverse;
            if (slide > 0.35f && groundedWheels > 1) next.flags |= VehicleMotion.flagSlide;
            if (groundedWheels == 0) next.flags |= VehicleMotion.flagAir;
            if (isStalled) next.flags |= VehicleMotion.flagStall;
            return next;
        }

        protected override void Simulate()
        {
            Quaternion turn = body.rotation;
            Vector3 top = turn * Vector3.up;
            Vector3 linear = body.linearVelocity;
            CheckWater();
            ClearTrees(turn, ref linear);
            ClearFences(turn, linear);
            ClearPlants(linear.magnitude);
            float grip = Suspend(turn, top, linear);
            float touch = wheels.Length > 0 ? groundedWheels / (float)wheels.Length : 0f;
            bool backing = isStalled && isRunnable && fuel.Value > 0f && input.move.y < 0f;
            bool driving = isDriven && (canRun || backing);
            Vector2 move = driving ? input.move : Vector2.zero;
            bool parked = !isDriven;
            bool handbrake = parked || input.brake;
            float before = Vector3.Dot(linear, turn * Vector3.forward);
            float wanted = isDriven ? Mathf.Clamp(input.move.x, -1f, 1f) : 0f;
            float rate = Mathf.Abs(wanted) > Mathf.Abs(steer) && wanted * steer >= 0f ? steerSpeed : steerSpeed * 1.7f;
            steer = Mathf.MoveTowards(steer, wanted, rate * dt);
            throttle = Mathf.MoveTowards(throttle, move.y, dt * 9f);
            engineLoad = Mathf.Abs(throttle);
            airTime = groundedWheels > 0 ? 0f : airTime + dt;
            if (touch > 0f) Roll(turn, linear, touch, grip, handbrake, parked, before);
            else Fly(turn, top);
            Settle(top, touch);
        }

        float Suspend(Quaternion turn, Vector3 top, Vector3 linear)
        {
            groundedWheels = 0;
            if (wheels.Length == 0) return 1f;
            float omega = 2f * Mathf.PI * rideFrequency;
            float share = body.mass / wheels.Length;
            Vector3 origin = body.position;
            Vector3 normals = Vector3.zero;
            float grip = 0f;
            for (int i = 0; i < wheels.Length; i++)
            {
                VehicleWheel wheel = wheels[i];
                Vector3 hub = origin + turn * (wheel.rest + Vector3.up * bump);
                float reach = bump + droop + wheel.radius;
                float last = wheel.compression;
                bool was = wheel.grounded;
                wheel.grounded = Physics.SphereCast(hub, probeRadius, -top, out RaycastHit hit, reach - probeRadius, groundLayers, QueryTriggerInteraction.Ignore) && Vector3.Dot(hit.normal, top) > 0.25f;
                if (!wheel.grounded)
                {
                    wheel.compression = 0f;
                    continue;
                }
                wheel.compression = Mathf.Clamp(reach - (hit.distance + probeRadius), 0f, bump + droop);
                wheel.point = hit.point;
                wheel.normal = hit.normal;
                wheel.grip = SurfaceGrip(hit, out wheel.onTerrain);
                float pace = Mathf.Clamp((wheel.compression - (was ? last : 0f)) / dt, -4f, 4f);
                float press = omega * omega * wheel.compression + 2f * rideDamping * omega * pace;
                float over = wheel.compression - (bump + droop) * 0.82f;
                if (over > 0f) press += over * omega * omega * 6f;
                press = Mathf.Clamp(press, 0f, 75f);
                body.AddForceAtPosition(top * (press * share), origin + turn * new Vector3(wheel.rest.x, centerOfMass.y, wheel.rest.z), ForceMode.Force);
                normals += hit.normal;
                grip += wheel.grip;
                groundedWheels++;
            }
            if (groundedWheels == 0)
            {
                groundUp = Vector3.up;
                return 1f;
            }
            groundUp = normals.normalized;
            return grip / groundedWheels;
        }

        void Roll(
            Quaternion turn,
            Vector3 linear,
            float touch,
            float grip,
            bool handbrake,
            bool parked,
            float before
        )
        {
            Vector3 ahead = Vector3.ProjectOnPlane(turn * Vector3.forward, groundUp).normalized;
            Vector3 right = Vector3.Cross(groundUp, ahead);
            float along = Vector3.Dot(linear, ahead);
            float across = Vector3.Dot(linear, right);
            float rough = Mathf.InverseLerp(0.98f, 0.8f, grip);
            float limit = topSpeed * Mathf.Lerp(1f, offroad, rough);
            float hold = lateralGrip * Mathf.Lerp(0.42f, 1f, Mathf.InverseLerp(0.35f, 0.95f, grip)) * touch;
            float traction = Mathf.InverseLerp(steep.x, steep.y, groundUp.y);
            float change = 0f;
            float pull = -Mathf.Abs(Physics.gravity.y) * Vector3.Dot(Vector3.up, ahead);
            if (parked || handbrake && Mathf.Abs(throttle) < 0.05f && Mathf.Abs(along) < 1.5f)
            {
                change = Mathf.Clamp(-along - pull * dt, -hold * dt, hold * dt);
            }
            else if (throttle > 0.02f && along > -0.6f)
            {
                float ratio = Mathf.Clamp01(along / Mathf.Max(1f, limit));
                float push = acceleration * throttle * (1f - ratio * ratio * ratio) * Mathf.Lerp(0.78f, 1f, grip) * traction * (handbrake ? 0.45f : 1f);
                if (along > limit) push = -2.5f;
                change = (push + Mathf.Max(0f, -pull) * climb * traction) * dt * touch;
            }
            else if (throttle < -0.02f && along > 0.8f || throttle > 0.02f && along < -0.6f)
            {
                float stop = Mathf.Min(brakePower * Mathf.Lerp(0.45f, 1f, grip), hold * 1.35f) * Mathf.Abs(throttle) * touch;
                change = -Mathf.Sign(along) * Mathf.Min(Mathf.Abs(along), stop * dt);
            }
            else if (throttle < -0.02f)
            {
                float ratio = Mathf.Clamp01(-along / Mathf.Max(1f, isStalled ? 3f : reverseSpeed));
                change = (acceleration * 0.75f * throttle * (1f - ratio * ratio) - Mathf.Max(0f, pull) * climb) * traction * dt * touch;
            }
            else
            {
                float ease = Mathf.Abs(along) < 1.6f && Mathf.Abs(pull) < 4f ? 6f : 2.4f + Mathf.Abs(along) * 0.04f;
                change = -Mathf.Sign(along) * Mathf.Min(Mathf.Abs(along), ease * dt * touch);
                if (Mathf.Abs(along) < 0.6f && Mathf.Abs(pull) < 5f) change -= pull * dt;
            }
            if (handbrake && !parked && Mathf.Abs(along) > 1.5f) change -= Mathf.Sign(along) * Mathf.Min(Mathf.Abs(along), 6.5f * grip * dt * touch);
            float sideHold = handbrake && !parked ? hold * 0.38f : hold;
            float slip = -across;
            float fix = Mathf.Clamp(slip, -sideHold * dt, sideHold * dt);
            slide = Mathf.Lerp(slide, Mathf.Clamp01((Mathf.Abs(across) - 1.1f) / 5f), 1f - Mathf.Exp(-12f * dt));
            Vector3 force = (ahead * change + right * fix) * body.mass / dt;
            body.AddForceAtPosition(force, body.worldCenterOfMass - groundUp * leanHeight, ForceMode.Force);
            body.AddForce(-groundUp * (downforce * touch), ForceMode.Acceleration);

            float pace = Mathf.Abs(along);
            float widest = steerAngle * Mathf.Deg2Rad;
            float tight = pace > 1f ? Mathf.Atan(wheelBase * hold * 1.08f / (pace * pace)) : widest;
            float angle = steer * Mathf.Min(widest, tight);
            float rate = along * Mathf.Tan(angle) / wheelBase;
            if (handbrake && !parked && pace > 4f) rate *= 1.75f;
            if (pivotRate > 0f) rate = TrackTurn(along, pace);
            float around = Vector3.Dot(body.angularVelocity, groundUp);
            float response = turnRate * touch * Mathf.Lerp(0.45f, 1f, grip) * (handbrake && !parked ? 0.55f : 1f);
            float kick = (rate - around) * (1f - Mathf.Exp(-response * dt));
            body.AddTorque(groundUp * kick, ForceMode.VelocityChange);
        }

        float TrackTurn(float along, float pace)
        {
            float side = throttle < -0.05f && along < 1f ? -1f : 1f;
            return steer * side * pivotRate * Mathf.Deg2Rad * Mathf.Lerp(1f, 0.62f, Mathf.Clamp01(pace / Mathf.Max(1f, topSpeed)));
        }

        void Fly(Quaternion turn, Vector3 top)
        {
            slide = Mathf.MoveTowards(slide, 0f, dt * 3f);
            body.AddForce(Vector3.down * downforce, ForceMode.Acceleration);
            if (isTipped) return;
            Vector3 fix = Vector3.Cross(top, Vector3.up);
            Vector3 around = body.angularVelocity;
            body.AddTorque(fix * 5f - new Vector3(around.x, 0f, around.z) * 1.6f, ForceMode.Acceleration);
            if (isDriven) body.AddTorque(turn * new Vector3(input.move.y * 0.9f, input.move.x * 1.4f, 0f), ForceMode.Acceleration);
        }

        void Settle(Vector3 top, float touch)
        {
            if (isDriven && isTipped && body.linearVelocity.sqrMagnitude < 9f)
            {
                tippedTime += dt;
                if (tippedTime > 1.4f)
                {
                    tippedTime = 0f;
                    RightSelf();
                }
                return;
            }
            tippedTime = 0f;
            if (touch <= 0f) return;
            Vector3 around = body.angularVelocity;
            Vector3 sway = around - groundUp * Vector3.Dot(around, groundUp);
            body.AddTorque(-sway * 2.2f, ForceMode.Acceleration);
        }

        void CheckWater()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            Vector3 position = body.position;
            float level = WaterSurface.isReady ? WaterSurface.HeightAt(position) : terrain.seaLevel;
            float depth = level - position.y;
            if (depth > 0.95f) isStalled = true;
            else if (depth < 0.7f) isStalled = false;
            if (depth <= 0.25f) return;
            float wet = Mathf.Clamp01((depth - 0.25f) / 1.1f);
            body.AddForce(-body.linearVelocity * (wet * 2.2f), ForceMode.Acceleration);
            if (depth > 1.1f) body.AddForce(Vector3.up * Mathf.Min(7f, (depth - 1.1f) * 7f), ForceMode.Acceleration);
        }

        void ClearTrees(Quaternion turn, ref Vector3 linear)
        {
            for (int i = felled.Count - 1; i >= 0; i--)
            {
                if (Time.time - felled[i].time < fellMemory) continue;
                IgnoreTrunk(felled[i].trunk, false);
                felled.RemoveAt(i);
            }
            float pace = linear.magnitude;
            bool shoving = fellSpeed <= shoveSpeed && pace < fellSpeed && isDriven && Mathf.Abs(throttle) > 0.4f;
            if (pace < fellSpeed && !shoving) return;
            Vector3 ahead = shoving ? turn * Vector3.forward * Mathf.Sign(throttle) : linear / pace;
            Vector3 from = body.position + turn * shape.center;
            float reach = (noseReach > 0f ? noseReach - shape.center.z : shape.extents.z) + pace * dt * 3f + 0.25f;
            int count = fellWidth > 0f ? Physics.BoxCastNonAlloc(from, new Vector3(fellWidth * 0.5f, 0.6f, 0.4f), ahead, treeHits, turn, reach, Layers.worldMask, QueryTriggerInteraction.Ignore) : Physics.SphereCastNonAlloc(from, shape.extents.x * 0.9f, ahead, treeHits, reach, Layers.worldMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider trunk = treeHits[i].collider;
                ResourceNode node = trunk != null ? trunk.GetComponentInParent<ResourceNode>() : null;
                if (node == null || node.kind != ResourceKind.Wood && !(crushesRock && IsRock(node)) || node.isDepleted || Knows(node.nodeId)) continue;
                felled.Add(new Felled { node = node.nodeId, trunk = trunk, time = Time.time });
                IgnoreTrunk(trunk, true);
                float keep = fellKeep > 0f ? fellKeep : Mathf.Lerp(0.72f, 0.86f, Mathf.InverseLerp(1000f, 4000f, body.mass));
                body.linearVelocity *= keep;
                linear = body.linearVelocity;
                Rattle(0.45f);
                FellRpc(node.nodeId, ahead);
            }
        }

        protected virtual void ClearPlants(float pace)
        {
        }

        void ClearFences(Quaternion turn, Vector3 linear)
        {
            if (FarmFence.count == 0) return;
            float pace = linear.magnitude;
            bool shoving = fenceSpeed <= shoveSpeed && pace < shoveSpeed && isDriven && Mathf.Abs(throttle) > 0.4f;
            if (pace < fenceSpeed && !shoving) return;
            Vector3 ahead = shoving ? turn * Vector3.forward * Mathf.Sign(throttle) : linear / pace;
            if (shoving) pace = shoveSpeed;
            bool forward = Vector3.Dot(ahead, turn * Vector3.forward) > -0.2f;
            float nose = forward ? noseReach > 0f ? noseReach : shape.max.z : shape.min.z;
            var half = new Vector3(forward ? Mathf.Max(fellWidth * 0.5f, shape.extents.x) : shape.extents.x, 0.7f, 0.5f + pace * dt * 2f);
            Vector3 middle = body.position + turn * new Vector3(0f, 0.85f, nose) + ahead * (pace * dt * 2f);
            FarmFence.Touching(middle, half, turn, touchedPanels, pace >= wallSpeed);
            for (int i = 0; i < touchedPanels.Count; i++)
            {
                int packed = FarmFence.Pack(touchedPanels[i], ahead);
                if (!FarmFence.Smash(packed, true)) continue;
                Rattle(0.3f);
                body.linearVelocity *= 0.985f;
                SmashRpc(packed);
            }
        }

        [Rpc(SendTo.Server)]
        void SmashRpc(int packed, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || VehicleSystem.instance == null || !FarmFence.TryPlace(packed, out Vector3 place)) return;
            if ((place - transform.position).sqrMagnitude > 14f * 14f) return;
            if (VehicleSystem.instance.ServerSmash(packed)) ServerWear(3f);
        }

        static bool IsRock(ResourceNode node) => node.kind == ResourceKind.Stone || node.kind == ResourceKind.Metal;

        bool Knows(int nodeId)
        {
            for (int i = 0; i < felled.Count; i++)
            {
                if (felled[i].node == nodeId) return true;
            }
            return false;
        }

        void IgnoreTrunk(Collider trunk, bool ignore)
        {
            if (trunk == null) return;
            for (int i = 0; i < chassis.Length; i++)
            {
                if (chassis[i] != null) Physics.IgnoreCollision(chassis[i], trunk, ignore);
            }
        }

        [Rpc(SendTo.Server)]
        void FellRpc(int nodeId, Vector3 direction, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || Game.resources == null || !IsFinite(direction)) return;
            ResourceNode node = Game.resources.GetNode(nodeId);
            if (node == null || (node.transform.position - transform.position).sqrMagnitude > 14f * 14f || fellSpeed > shoveSpeed && speed < fellSpeed * 0.6f) return;
            if (crushesRock && Game.resources.ServerCrush(nodeId)) return;
            if (Game.resources.ServerFell(nodeId, direction)) ServerWear(9f * (1f - armor));
        }

        protected override float DustAmount()
        {
            if (speed < 4f || motion.Value.Has(VehicleMotion.flagAir)) return 0f;
            bool loose = simulates && !body.isKinematic ? LooseWheels() : LooseGround();
            if (!loose) return motion.Value.Has(VehicleMotion.flagSlide) ? 0.3f : 0f;
            return Mathf.Clamp01((speed - 4f) / 16f) + (motion.Value.Has(VehicleMotion.flagSlide) ? 0.5f : 0f);
        }

        bool LooseWheels()
        {
            for (int i = 0; i < wheels.Length; i++)
            {
                if (wheels[i].grounded && wheels[i].onTerrain && wheels[i].grip < 0.95f) return true;
            }
            return false;
        }

        bool LooseGround()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            Vector3 position = transform.position;
            if (position.y > terrain.GetHeight(position.x, position.z) + 0.5f) return false;
            GroundStyle style = terrain.PaintAt(position.x, position.z);
            return style != GroundStyle.Road && style != GroundStyle.Plaza && style != GroundStyle.Concrete;
        }

        public static float SurfaceGrip(RaycastHit hit, out bool onTerrain)
        {
            onTerrain = false;
            TerrainGenerator terrain = Game.terrain;
            float scale = Weather.gripScale;
            if (terrain == null || !terrain.isGenerated) return scale;
            Vector3 point = hit.point;
            if (point.y > terrain.GetHeight(point.x, point.z) + 0.12f) return scale;
            onTerrain = true;
            switch (terrain.PaintAt(point.x, point.z))
            {
                case GroundStyle.Road:
                case GroundStyle.Plaza:
                case GroundStyle.Concrete: return scale;
                case GroundStyle.Camp:
                case GroundStyle.Arena:
                case GroundStyle.Yard: return 0.92f * scale;
            }
            if (point.y < terrain.seaLevel) return 0.6f * scale;
            if (!terrain.TrySwatchAt(point.x, point.z, out Swatch ground)) return 0.85f * scale;
            switch (ground)
            {
                case Swatch.Ice:
                case Swatch.IceDark: return 0.45f * scale;
                case Swatch.Snow:
                case Swatch.SnowShadow: return 0.7f * scale;
                case Swatch.Sand:
                case Swatch.SandWet:
                case Swatch.DesertSand:
                case Swatch.DesertSandDark: return 0.76f * scale;
                case Swatch.RockLight:
                case Swatch.RockMid:
                case Swatch.RockDark:
                case Swatch.TundraRock: return 0.92f * scale;
                default: return 0.86f * scale;
            }
        }

        protected override void Animate(float step)
        {
            VehicleMotion state = motion.Value;
            float wantedSteer = simulates ? steer : state.steer01;
            steerShown = Mathf.Lerp(steerShown, wantedSteer, 1f - Mathf.Exp(-(simulates ? 30f : 14f) * step));
            bool near = Near(70f);
            float travel = forwardSpeed;
            bool locked = state.Has(VehicleMotion.flagBrake) && Mathf.Abs(travel) > 1f && !state.Has(VehicleMotion.flagAir) && isDriven;
            float pace = Mathf.Abs(travel);
            float angle = steerShown * Mathf.Lerp(steerAngle, steerAngle * 0.42f, Mathf.Clamp01(pace / Mathf.Max(1f, topSpeed)));
            for (int i = 0; i < wheels.Length; i++)
            {
                VehicleWheel wheel = wheels[i];
                if (wheel.pivot == null) continue;
                float lift = near ? WheelLift(wheel) : 0f;
                wheel.shown = Mathf.Lerp(wheel.shown, lift, 1f - Mathf.Exp(-28f * step));
                wheel.pivot.localPosition = wheel.rest + Vector3.up * wheel.shown;
                wheel.pivot.localRotation = wheel.steers ? Quaternion.Euler(0f, wheel.trails ? -angle : angle, 0f) : Quaternion.identity;
                float roll = travel;
                if (locked && !wheel.steers) roll = 0f;
                else if (simulates && wheel.drives && isDriven && engineLoad > 0.3f && slide > 0.3f) roll = travel + Mathf.Sign(throttle) * 5f * slide;
                wheel.angle = Mathf.Repeat(wheel.angle + roll / Mathf.Max(0.1f, wheel.radius) * Mathf.Rad2Deg * step, 360f);
                if (wheel.spinner != null) wheel.spinner.localRotation = Quaternion.Euler(wheel.angle, 0f, 0f);
            }
            if (steeringWheel != null) steeringWheel.localRotation = Quaternion.Euler(0f, 0f, -steerShown * 62f * steeringTurns);
            if (!hasPassengers) return;
            speedDial = Mathf.Lerp(speedDial, engineOn ? Mathf.Clamp01(speed / (topSpeed * 1.15f)) : 0f, 1f - Mathf.Exp(-6f * step));
            fuelDial = Mathf.Lerp(fuelDial, engineOn ? fuel01 : 0f, 1f - Mathf.Exp(-3f * step));
            Turn(speedNeedle, speedDial);
            Turn(fuelNeedle, fuelDial);
        }

        static void Turn(Transform needle, float value)
        {
            if (needle != null) needle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(118f, -118f, value));
        }

        float WheelLift(VehicleWheel wheel)
        {
            if (simulates && !body.isKinematic && !isTowed) return wheel.grounded ? wheel.compression - droop : -droop;
            Vector3 hub = transform.TransformPoint(wheel.rest + Vector3.up * bump);
            float reach = bump + droop + wheel.radius;
            if (!Physics.SphereCast(hub, probeRadius, -transform.up, out RaycastHit hit, reach - probeRadius, groundLayers, QueryTriggerInteraction.Ignore)) return -droop;
            return Mathf.Clamp(reach - (hit.distance + probeRadius), 0f, bump + droop) - droop;
        }

        protected bool Near(float range)
        {
            PlayerAgent local = Game.localPlayer;
            return local != null && (local.transform.position - transform.position).sqrMagnitude < range * range;
        }
    }
}
