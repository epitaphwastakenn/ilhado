using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class EnemyRig : MonoBehaviour
    {
        const float reachLimit = 0.985f;
        const float slopeInterval = 0.18f;
        const float slopeRange = 38f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        [System.Serializable]
        public struct Leg
        {
            public Transform hip;
            public Transform knee;
            public Transform foot;
            public Vector3 hipRest;
            public Vector3 kneeRest;
            public Vector3 footRest;
            public Vector3 sole;
            public float walk;
            public float run;
            public float lift;
            public float reach;
            public float roll;
        }

        [System.Serializable]
        public struct Limb
        {
            public Transform bone;
            public Vector3 rest;
            public float rate;
            public float offset;
            public Vector3 idle;
            public Vector3 walk;
            public Vector3 bob;
            public Vector3 windup;
            public Vector3 strike;
            public Vector3 dead;
            public Vector3 call;
            public Vector3 spring;
            public Vector3 swell;
            public Vector3 seat;
            public Vector3 slide;
            public float blink;
            public float hang;
        }

        public Leg[] legs = new Leg[0];
        public Limb[] limbs = new Limb[0];
        public float cycle = 2f;
        public float stiffness = 90f;
        public float damping = 7f;
        public float slopeFollow;
        public float fallAngle = 90f;
        public float fallLift;
        public float callSeconds = 1.1f;
        public bool fallsBack;
        public bool topples;
        public float variety = 0.06f;
        public Color[] coats = new Color[0];
        public Renderer shown;

        public float strain { get; private set; }
        public float size { get; private set; } = 1f;

        EnemyAnimator animator;
        Transform visual;
        Vector3 springOffset;
        Vector3 springSpeed;
        Vector3 lastVelocity;
        float lastYaw;
        float windup;
        float blinkTimer = 2f;
        float blinkAge = 1f;
        float slopeTimer;
        Vector3 slope = Vector3.up;
        Vector3 slopeGoal = Vector3.up;
        float seed;
        float clock;
        float deadAge;
        float callAge = 10f;
        float callLength = 1f;
        float duty = 0.5f;
        bool settled;

        void Awake()
        {
            animator = GetComponent<EnemyAnimator>();
            visual = animator != null ? animator.visual : transform.Find("Visual");
            seed = Random.Range(0f, 50f);
            if (legs.Length > 0 && animator != null) duty = Mathf.Clamp(legs[0].reach / (cycle * Mathf.Max(0.05f, animator.strideLength)), 0.16f, 0.72f);
        }

        public void Restart()
        {
            springOffset = springSpeed = Vector3.zero;
            lastVelocity = Vector3.zero;
            windup = 0f;
            deadAge = 0f;
            callAge = 10f;
            settled = false;
            slope = slopeGoal = Vector3.up;
        }

        public void Dress(int lookSeed)
        {
            var random = new System.Random(lookSeed);
            size = 1f + variety * ((float)random.NextDouble() * 2f - 1f);
            animator.poseScale = Vector3.one * size;
            if (shown == null || coats.Length == 0) return;
            var block = new MaterialPropertyBlock();
            shown.GetPropertyBlock(block);
            Color coat = coats[random.Next(coats.Length)];
            if (shown.sharedMaterial != null) coat.a = shown.sharedMaterial.GetColor(baseColorId).a;
            block.SetColor(baseColorId, coat);
            shown.SetPropertyBlock(block);
        }

        public void Kick(Vector3 direction, float strength)
        {
            springSpeed += transform.InverseTransformDirection(direction) * strength;
        }

        public void Call(float seconds)
        {
            callAge = 0f;
            callLength = Mathf.Max(0.2f, seconds);
        }

        public Quaternion Fallen(float eased, float side) => fallsBack ? Quaternion.Euler(-fallAngle * eased, 0f, 14f * side * eased) : Quaternion.Euler(0f, 0f, fallAngle * side * eased);

        public void Tick(float dt)
        {
            if (visual == null) return;
            clock += dt;
            callAge += dt;
            Spring(dt);
            if (settled && shown != null && !shown.isVisible) return;
            settled = true;
            float goal = animator.windup01;
            windup = Mathf.MoveTowards(windup, goal, dt * (goal > windup ? 9f : 14f));
            strain = windup;
            Blink(dt);
            PoseLimbs(dt, 0f);
            if (legs.Length == 0) return;
            FollowSlope(dt);
            float walk = animator.gaitBlend;
            float run = Mathf.InverseLerp(0.45f, 0.9f, animator.speed01);
            Vector3 heading = transform.InverseTransformDirection(animator.planarVelocity);
            heading.y = 0f;
            heading = heading.sqrMagnitude > 0.04f ? heading.normalized : Vector3.forward;
            float grounded = Mathf.InverseLerp(0.75f, 0.92f, Mathf.Abs(visual.localScale.y) / size);
            for (int i = 0; i < legs.Length; i++) StepLeg(legs[i], walk, run, heading, grounded);
        }

        public void TickDead(float dt)
        {
            if (visual == null) return;
            if (deadAge <= 0f) slopeGoal = GroundNormal();
            clock += dt;
            deadAge += dt;
            Spring(dt);
            float limp = Mathf.Clamp01(deadAge / 0.4f);
            limp = 1f - (1f - limp) * (1f - limp);
            LeanOnSlope(Mathf.Lerp(slopeFollow, 1f, limp), dt);
            windup = Mathf.MoveTowards(windup, 0f, dt * 8f);
            blinkAge = limp > 0.6f ? 0.06f : 1f;
            PoseLimbs(dt, limp);
            for (int i = 0; i < legs.Length; i++)
            {
                Leg leg = legs[i];
                Vector3 curled = leg.footRest + (leg.hipRest - leg.footRest) * (0.34f * limp) + Vector3.forward * (Mathf.Sin(i * 2.4f + seed) * 0.16f * limp * leg.reach);
                Solve(leg, curled, Quaternion.Euler(28f * limp, 0f, 0f));
            }
        }

        void Spring(float dt)
        {
            float step = Mathf.Min(dt, 0.034f);
            Vector3 velocity = animator.worldVelocity;
            Vector3 push = transform.InverseTransformDirection(lastVelocity - velocity);
            lastVelocity = velocity;
            float yaw = transform.eulerAngles.y;
            float turn = Mathf.DeltaAngle(lastYaw, yaw);
            lastYaw = yaw;
            springSpeed += Vector3.ClampMagnitude(push, 6f) * 2.2f;
            springSpeed.x -= Mathf.Clamp(turn, -25f, 25f) * 0.12f;
            springSpeed += (-springOffset * stiffness - springSpeed * damping) * step;
            springOffset += springSpeed * step;
            springOffset = Vector3.ClampMagnitude(springOffset, 1f);
        }

        void Blink(float dt)
        {
            blinkAge += dt;
            blinkTimer -= dt;
            if (blinkTimer > 0f) return;
            blinkTimer = Random.Range(1.6f, 5.2f);
            blinkAge = 0f;
        }

        void PoseLimbs(float dt, float limp)
        {
            float alive = 1f - limp;
            float strike = animator.strike * alive;
            float walk = animator.gaitBlend * alive;
            float gait = animator.gait * Mathf.PI;
            float voice = callAge < callLength ? Mathf.Min(1f, Mathf.Min(callAge * 5f, (callLength - callAge) * 4f)) * alive * (1f - windup) : 0f;
            for (int i = 0; i < limbs.Length; i++)
            {
                Limb limb = limbs[i];
                float slow = Mathf.Sin(clock * limb.rate + limb.offset + seed) * alive;
                float swing = Mathf.Sin(gait + limb.offset) * walk;
                float beat = Mathf.Sin(gait * 2f + limb.offset) * walk;
                Vector3 euler = limb.idle * slow + limb.walk * swing + limb.bob * beat + limb.windup * windup + limb.strike * strike + limb.dead * limp + limb.call * voice;
                euler.x += springOffset.z * limb.spring.x - springOffset.y * limb.spring.y;
                euler.z += springOffset.x * limb.spring.z;
                Quaternion turn = Quaternion.Euler(limb.rest + euler);
                limb.bone.localRotation = turn;
                if (limb.hang > 0f) limb.bone.rotation = Quaternion.Slerp(limb.bone.rotation, transform.rotation * turn, limb.hang);
                if (limb.slide != Vector3.zero) limb.bone.localPosition = limb.seat + limb.slide * strike;
                if (limb.blink <= 0f && limb.swell == Vector3.zero) continue;
                Vector3 scale = Vector3.one + limb.swell * Mathf.Max(voice * 0.7f, Mathf.Max(windup, strike));
                if (limb.blink > 0f && blinkAge < 0.16f) scale.y *= Mathf.Lerp(1f, 1f - limb.blink, Mathf.Sin(Mathf.Clamp01(blinkAge / 0.16f) * Mathf.PI));
                limb.bone.localScale = scale;
            }
        }

        void FollowSlope(float dt)
        {
            if (slopeFollow <= 0f) return;
            slopeTimer -= dt;
            if (slopeTimer <= 0f)
            {
                slopeTimer = slopeInterval;
                slopeGoal = GroundNormal();
            }
            LeanOnSlope(slopeFollow, dt);
        }

        Vector3 GroundNormal()
        {
            PlayerAgent local = Game.localPlayer;
            bool near = local != null && (local.transform.position - transform.position).sqrMagnitude < slopeRange * slopeRange;
            return near && Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 1.3f, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.6f ? hit.normal : Vector3.up;
        }

        void LeanOnSlope(float amount, float dt)
        {
            slope = Vector3.Slerp(slope, slopeGoal, 1f - Mathf.Exp(-9f * dt));
            Vector3 normal = transform.InverseTransformDirection(slope);
            visual.localRotation = Quaternion.FromToRotation(Vector3.up, Vector3.Slerp(Vector3.up, normal, amount)) * visual.localRotation;
        }

        float GroundLift(Vector3 planar)
        {
            if (slope.y > 0.9995f) return 0f;
            Vector3 normal = transform.InverseTransformDirection(slope);
            return -(normal.x * planar.x + normal.z * planar.z) / Mathf.Max(0.4f, normal.y);
        }

        void StepLeg(Leg leg, float walk, float run, Vector3 heading, float grounded)
        {
            float phase = Mathf.Repeat(animator.gait / cycle + Mathf.Lerp(leg.walk, leg.run, run), 1f);
            float effort = Mathf.Clamp01(walk * 2.2f);
            float stride = leg.reach * effort;
            float along;
            float raise = 0f;
            float pitch = 0f;
            if (phase < duty) along = 0.5f - phase / duty;
            else
            {
                float air = (phase - duty) / (1f - duty);
                along = Mathf.SmoothStep(0f, 1f, air) - 0.5f;
                raise = Mathf.Sin(Mathf.Pow(air, 0.8f) * Mathf.PI) * leg.lift * effort * Mathf.Lerp(0.6f, 1f, run);
                pitch = Mathf.Sin(air * Mathf.PI * 2f) * leg.roll * effort;
                if (air < 0.5f) pitch *= 1.4f;
            }
            Vector3 sole = leg.sole + heading * (along * stride);
            sole.y += raise + GroundLift(sole);
            Vector3 ankle = leg.footRest - leg.sole;
            Quaternion turn = Quaternion.Euler(pitch, 0f, 0f);
            Vector3 goal = sole + turn * ankle;
            Vector3 local = visual.InverseTransformPoint(transform.TransformPoint(goal));
            if (grounded < 1f) local = Vector3.Lerp(leg.footRest, local, grounded);
            Solve(leg, local, Quaternion.Inverse(visual.localRotation) * turn);
        }

        static void Solve(Leg leg, Vector3 goal, Quaternion sole)
        {
            Vector3 upper = leg.kneeRest - leg.hipRest;
            Vector3 lower = leg.footRest - leg.kneeRest;
            float a = upper.magnitude;
            float b = lower.magnitude;
            Vector3 line = goal - leg.hipRest;
            float distance = Mathf.Clamp(line.magnitude, Mathf.Abs(a - b) * 1.05f + 0.001f, (a + b) * reachLimit);
            Vector3 direction = line.sqrMagnitude > 1e-8f ? line.normalized : Vector3.down;
            Vector3 restLine = (leg.footRest - leg.hipRest).normalized;
            Vector3 pole = Quaternion.FromToRotation(restLine, direction) * (upper - restLine * Vector3.Dot(upper, restLine));
            if (pole.sqrMagnitude < 1e-8f) pole = Vector3.forward;
            pole = (pole - direction * Vector3.Dot(pole, direction)).normalized;
            float along = (a * a - b * b + distance * distance) / (2f * distance);
            float side = Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
            Vector3 knee = direction * along + pole * side;
            Quaternion first = Quaternion.FromToRotation(upper, knee);
            Quaternion second = Quaternion.FromToRotation(lower, direction * distance - knee);
            leg.hip.localRotation = first;
            leg.knee.localRotation = Quaternion.Inverse(first) * second;
            if (leg.foot != null) leg.foot.localRotation = Quaternion.Inverse(second) * sole;
        }
    }
}
