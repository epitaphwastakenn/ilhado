using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        public const byte flagDiving = 128;

        public float diveSpeed = 3.3f;
        public float diveSprintSpeed = 4.7f;
        public float diveHeight = 0.95f;
        public float diveEyeHeight = 0.62f;
        public float divePitch = 24f;
        public float diveVerticalSpeed = 2.6f;
        public float diveAcceleration = 9f;
        public float diveDeceleration = 5f;
        public float diveStandDepth = 1.2f;
        public float buoyantSpeed = 1.9f;
        public float plungeDrag = 0.85f;
        public float strokeLength = 2.3f;
        public float surfaceEyeDepth = 0.1f;
        public float floatEyeHeight = 0.2f;
        public float cameraClearance = 0.34f;
        public float leapHeight = 0.8f;
        public float standSharpness = 4.5f;

        public bool isDiving => simulating ? diving : (moveFlags.Value & flagDiving) != 0;
        public float strokePhase { get; private set; }
        public float swimEffort { get; private set; }
        public float eyeDepth { get; private set; }
        public float swimLift => isSwimming ? Mathf.Max(0f, eyeHeight - currentEyeHeight) * 0.35f : 0f;

        public event System.Action<float> plunged;
        public event System.Action surfaced;

        bool diving;
        bool diveIntent;
        bool plunging;
        float emergeUntil;
        float standUntil;
        Vector3 swimVelocity;
        float dryView;
        float surfaceHeight;
        float surfaceRise;

        float WaterHeight(Vector3 position) => WaterSurface.isReady ? WaterSurface.HeightAt(position) : Game.terrain != null ? Game.terrain.WaterLevelAt(position.x, position.z) : 0f;

        float FloorBelow(Vector3 position)
        {
            float ground = Game.terrain != null ? Game.terrain.GetHeight(position.x, position.z) : position.y - 10f;
            Vector3 from = position + Vector3.up * 0.4f;
            if (Physics.Raycast(from, Vector3.down, out RaycastHit hit, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) ground = Mathf.Max(ground, hit.point.y);
            return ground;
        }

        void UpdateWater()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated)
            {
                isInWater = false;
                localSwimming = false;
                diving = false;
                return;
            }
            Vector3 position = transform.position;
            if (isOnDeck)
            {
                isInWater = false;
                localSwimming = false;
                diving = false;
                eyeDepth = -1f;
                dryView = 0f;
                return;
            }
            float level = AirPockets.LevelAt(position, out float pool) ? pool : terrain.WaterLevelAt(position.x, position.z);
            float depth = level - position.y;
            float surface = WaterHeight(position);
            bool swam = localSwimming;
            surfaceRise = swam && Time.deltaTime > 0f ? Mathf.Clamp((surface - surfaceHeight) / Time.deltaTime, -1.5f, 1.5f) : 0f;
            surfaceHeight = surface;
            if (localSwimming) localSwimming = surface - position.y - currentEyeHeight > -leapHeight && level - FloorBelow(position) > (diving ? diveStandDepth : swimExitDepth * 0.8f);
            else localSwimming = depth > swimDepth;
            isInWater = depth > wadeDepth || localSwimming;
            if (localSwimming && !swam) EnterWater();
            if (!localSwimming && swam) LeaveWater();
            eyeDepth = surface - (position.y + currentEyeHeight);
            if (localSwimming) TrackDive();
            dryView = Mathf.MoveTowards(dryView, localSwimming && !diving ? 1f : 0f, Time.deltaTime * 3f);
        }

        public Vector3 DryView(Vector3 position)
        {
            if (dryView <= 0f || !WaterSurface.isReady) return position;
            position.y = Mathf.Lerp(position.y, Mathf.Max(position.y, WaterSurface.HeightAt(position) + cameraClearance), Smooth01(dryView));
            return position;
        }

        void EnterWater()
        {
            float impact = Mathf.Max(0f, -verticalVelocity);
            ReportPlunge(impact);
            swimVelocity = new Vector3(horizontalVelocity.x, verticalVelocity, horizontalVelocity.z);
            diveIntent = false;
            launched = false;
            plunging = impact > 3f;
            if (plunging) plunged?.Invoke(impact);
        }

        void LeaveWater()
        {
            if (diving)
            {
                diving = false;
                standUntil = Time.time + 0.8f;
                stance = Fits(standHeight) ? PlayerStance.Standing : PlayerStance.Crouching;
            }
            diveIntent = false;
            surfaced?.Invoke();
        }

        void TrackDive()
        {
            if (diving)
            {
                if (eyeDepth > 0.02f || verticalVelocity < -0.2f) return;
                diving = false;
                diveIntent = false;
                emergeUntil = Time.time + 0.35f;
                surfaced?.Invoke();
                return;
            }
            if (verticalVelocity > -0.8f) plunging = false;
            if (eyeDepth < surfaceEyeDepth || Time.time < emergeUntil && !diveIntent) return;
            if (diveIntent || plunging) diving = true;
        }

        void SwimStep(float dt, Vector2 input, Vector3 wishDirection, float wishSpeed, bool sprinting, bool control)
        {
            bool rise = control && GameInput.riseHeld;
            bool sink = control && GameInput.crouchHeld;
            float forward = Mathf.Max(0f, input.y);
            bool steep = localPitch > divePitch && forward > 0.3f;
            if (sink || steep) diveIntent = true;
            float speed = swimVelocity.magnitude;
            swimVelocity -= swimVelocity * Mathf.Clamp01(plungeDrag * Mathf.Max(0f, speed - diveSprintSpeed * 1.3f) * dt);
            float pull = 0.82f + 0.36f * StrokePush(strokePhase);
            Vector3 target;
            if (diving || diveIntent && eyeDepth > -0.4f)
            {
                float reach = wishSpeed / Mathf.Max(0.01f, swimSpeed) * diveSpeed;
                if (sprinting) reach = wishSpeed / Mathf.Max(0.01f, swimSprintSpeed) * diveSprintSpeed;
                Vector3 wish = Quaternion.Euler(localPitch, localYaw, 0f) * new Vector3(input.x, 0f, input.y);
                target = Vector3.ClampMagnitude(wish, 1f) * (reach * pull);
                if (rise) target.y = Mathf.Max(target.y, 0f) + diveVerticalSpeed;
                if (sink) target.y = Mathf.Min(target.y, 0f) - diveVerticalSpeed;
                target = Vector3.ClampMagnitude(target, Mathf.Max(reach, diveVerticalSpeed) * 1.15f);
                if (!diving && !sink && !steep) diveIntent = false;
                if (diving && !diveIntent)
                {
                    target.y = Mathf.Max(target.y, buoyantSpeed);
                    if (input.sqrMagnitude > 0.05f && localPitch > -20f && eyeDepth > 0.5f) diveIntent = true;
                }
                if (diving && target.y > 0f) target.y = Mathf.Min(target.y, Mathf.Max(0.35f, eyeDepth * 5f + 0.5f));
            }
            else
            {
                target = wishDirection * (wishSpeed * pull);
                float bob = eyeDepth + floatEyeHeight;
                target.y = Mathf.Clamp(bob * 5f + surfaceRise, -3f, 2.8f);
            }
            float rate = target.sqrMagnitude > swimVelocity.sqrMagnitude ? diveAcceleration : diveDeceleration;
            Vector3 planar = Vector3.MoveTowards(new Vector3(swimVelocity.x, 0f, swimVelocity.z), new Vector3(target.x, 0f, target.z), rate * dt);
            float vertical = Mathf.MoveTowards(swimVelocity.y, target.y, (diving ? rate * 1.2f : 14f) * dt);
            swimVelocity = new Vector3(planar.x, vertical, planar.z);
            horizontalVelocity = planar;
            verticalVelocity = vertical;
        }

        float EyeSharpness() => Time.time < standUntil && !localSwimming ? standSharpness : eyeSharpness;

        void AdvanceStroke(float distance, float dt, bool wet)
        {
            float speed = dt > 0f ? distance / dt : 0f;
            swimEffort = Mathf.MoveTowards(swimEffort, wet ? Mathf.Clamp01(speed / Mathf.Max(0.1f, swimSpeed)) : 0f, dt * 3f);
            if (wet) strokePhase = Mathf.Repeat(strokePhase + distance / Mathf.Max(0.5f, strokeLength) + dt * 0.12f, 1f);
        }

        public static float StrokePush(float phase) => Mathf.Clamp01(Mathf.Sin(Mathf.Clamp01((phase - 0.3f) / 0.45f) * Mathf.PI));

        void HoldEye(float before)
        {
            if (!localSwimming || body == null || !body.enabled) return;
            float shift = before - currentEyeHeight;
            if (Mathf.Abs(shift) > 0.0001f) body.Move(Vector3.up * shift);
        }
    }
}
