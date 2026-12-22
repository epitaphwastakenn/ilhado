using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class CaranguejoColossal : BossBase
    {
        const byte animClawWindupRight = 2;
        const byte animClawSweepRight = 3;
        const byte animClawWindupLeft = 4;
        const byte animClawSweepLeft = 5;
        const byte animBubbles = 6;
        const byte animBurrow = 7;
        const byte animUnderground = 8;
        const byte animErupt = 9;
        const byte animSpinWindup = 10;
        const byte animSpin = 11;
        const byte animDizzy = 12;
        const string moveClaw = "garra";
        const string moveBubbles = "bolhas";
        const string moveBurrow = "toca";
        const string moveSpin = "giro";
        const float strideLength = 4.4f;

        public Transform body;
        public Transform eyes;
        public Transform clawLeft;
        public Transform clawRight;
        public Transform pincerLeft;
        public Transform pincerRight;
        public Transform[] legs = new Transform[0];
        public float clawRange = 13.5f;
        public float clawAngle = 110f;
        public float burrowRadius = 6.5f;
        public float burrowDepth = 11f;
        public float spinWidth = 8f;
        public float spinSpeed = 22f;
        public Color bubbleColor = new Color(0.62f, 0.9f, 1f, 0.6f);
        public Color sandColor = new Color(0.96f, 0.78f, 0.4f, 1f);
        public int fxSweep;
        public int fxErupt = 1;
        public int fxTrail = 2;
        public int fxFroth = 4;

        readonly List<PlayerAgent> struck = new List<PlayerAgent>(8);
        Quaternion[] legRest = new Quaternion[0];
        Quaternion clawLeftRest;
        Quaternion clawRightRest;
        Quaternion pincerLeftRest;
        Quaternion pincerRightRest;
        Quaternion eyesRest;
        Quaternion clawLeftPose = Quaternion.identity;
        Quaternion clawRightPose = Quaternion.identity;
        bool posed;
        bool hidden;
        float gait;
        float sink;
        float spinAngle;
        float spinRate;
        float snapLeft;
        float snapRight;

        protected override bool pushesPlayers => animState.Value != animUnderground && animState.Value != animBurrow;

        protected override void OnPhaseChanged(int newPhase)
        {
            if (newPhase <= 0) return;
            Roar();
            ShakePlayers(transform.position, 70f, 0.6f);
            PlayFx(fxErupt, transform.position, 2.4f);
        }

        protected override RavagePose ravagePose => new RavagePose(animClawWindupRight, animClawSweepRight, fxErupt, 1.8f);

        protected override IEnumerator ServerBrain()
        {
            if (target == null) yield break;
            if (DistanceToTarget() > clawRange * 0.9f && Random.value < 0.65f) yield return Chase(3f, clawRange * 0.75f);
            if (!isAlive || target == null) yield break;
            float distance = DistanceToTarget();
            float clawWeight = distance < clawRange * 1.05f ? Fresh(moveClaw, 4f) : 0f;
            float bubbleWeight = Fresh(moveBubbles, 2.4f);
            float burrowWeight = standingOnTerrain ? Fresh(moveBurrow, 2f) : 0f;
            float spinWeight = Fresh(moveSpin, 2.4f);
            float roll = Random.value * (clawWeight + bubbleWeight + burrowWeight + spinWeight);
            if ((roll -= clawWeight) < 0f) yield return ClawSweep();
            else if ((roll -= bubbleWeight) < 0f) yield return Bubbles();
            else if ((roll -= burrowWeight) < 0f) yield return Burrow();
            else yield return SpinCharge();
            SetAnimState(animIdle);
            yield return WaitFacingTarget(inPhaseTwo ? 0.2f : 0.5f, 1f);
        }

        IEnumerator ClawSweep()
        {
            BeginMove(moveClaw);
            bool right = currentStreak % 2 == 1;
            yield return TurnTowardsTarget(0.8f);
            float windup = Mathf.Max(1.2f, ConeEscape(clawAngle, clawRange));
            Vector3 origin = transform.position;
            Vector3 direction = forward;
            TelegraphCone(origin, direction, clawAngle, clawRange, windup);
            SetAnimState(right ? animClawWindupRight : animClawWindupLeft);
            PlaySound(SfxId.EnemyGrowl, center, 0.9f, 0.5f);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(right ? animClawSweepRight : animClawSweepLeft);
            DamageCone(origin, direction, clawAngle, clawRange, baseDamage * 1.1f, 10f);
            PlayFx(fxSweep, Ground(origin + direction * (clawRange * 0.55f)), 2.2f, direction);
            ShakePlayers(origin, 45f, 0.45f);
            PlaySound(SfxId.Whoosh, origin + direction * 8f, 1f, 0.6f);
            yield return Wait(0.35f);
            SetAnimState(animIdle);
            yield return Recover(1.7f, 1.2f);
        }

        IEnumerator Bubbles()
        {
            BeginMove(moveBubbles);
            SetAnimState(animBubbles);
            yield return WaitFacingTarget(0.9f, 1.5f);
            int waves = inPhaseTwo ? 2 : 1;
            for (int w = 0; w < waves && isAlive; w++)
            {
                Vector3 mouth = transform.position + forward * 5.2f + Vector3.up * 4.6f;
                Vector3 aim = TargetPosition() + Vector3.up * 1.2f - mouth;
                var volley = new BossVolley { origin = mouth, direction = aim, count = inPhaseTwo ? 6 : 5, spreadDegrees = 85f, speed = inPhaseTwo ? 8.5f : 7.5f, damage = baseDamage * 0.6f, gravity = 0f, color = bubbleColor, homing = 0.45f, size = 1.7f, lifetime = 5.5f, knockback = 4f, forceOrbs = true };
                FireVolley(volley);
                PlayFx(fxFroth, mouth, 1.5f, forward);
                PlaySound(SfxId.Splash, mouth, 1f, 0.6f);
                if (w + 1 < waves) yield return WaitFacingTarget(1.3f, 0.8f);
            }
            yield return Recover(1.9f, 1.4f);
        }

        IEnumerator Burrow()
        {
            BeginMove(moveBurrow);
            SetAnimState(animBurrow);
            PlayFx(fxErupt, transform.position, 1.6f);
            PlaySound(SfxId.Burrow, transform.position, 1f, 0.7f);
            ShakePlayers(transform.position, 40f, 0.4f);
            yield return Wait(1.1f);
            if (!isAlive) yield break;
            invulnerable.Value = true;
            burrowed = true;
            SetAnimState(animUnderground);
            float travel = 0f;
            float trail = 0f;
            while (travel < 2.2f && isAlive)
            {
                PlayerAgent prey = target;
                Vector3 goal = prey != null ? prey.transform.position : arena;
                MoveTowards(goal, 3.2f, Time.deltaTime);
                trail -= Time.deltaTime;
                if (trail <= 0f)
                {
                    trail = 0.3f;
                    Vector3 dirt = transform.position;
                    dirt.y = GroundHeight(dirt);
                    PlaySharedFx(BossSharedFx.Dust, dirt, 2.2f);
                }
                travel += Time.deltaTime;
                if (prey != null && PlanarDistance(prey.transform.position, transform.position) < 3f) break;
                yield return null;
            }
            if (!isAlive) yield break;
            Vector3 point = OpenGround(PredictTargetPosition(0.8f), height);
            float warning = Mathf.Max(1.4f, CircleEscape(burrowRadius));
            TelegraphCircle(point, burrowRadius, warning);
            ShakePlayers(point, 30f, 0.35f);
            float warn = 0f;
            while (warn < warning && isAlive)
            {
                MoveTowards(point, 3f, Time.deltaTime);
                warn += Time.deltaTime;
                yield return null;
            }
            if (!isAlive) yield break;
            PlaceAt(point);
            burrowed = false;
            SnapToSurface();
            invulnerable.Value = false;
            SetAnimState(animErupt);
            ImpactWorld(point, burrowRadius * 0.7f, 1f);
            DamageCircle(point, burrowRadius, baseDamage * 1.15f, true, 10f);
            if (inPhaseTwo) Shockwave(point, 20f, 10.5f, baseDamage * 0.5f, sandColor);
            PlayFx(fxErupt, point, burrowRadius / 4f);
            ShakePlayers(point, 60f, 0.8f);
            PlaySound(SfxId.BossSlam, point, 1f, 0.7f);
            yield return Wait(0.8f);
            SetAnimState(animDizzy);
            yield return Recover(1.9f, 1.3f);
        }

        IEnumerator SpinCharge()
        {
            BeginMove(moveSpin);
            yield return TurnTowardsTarget(0.7f);
            Vector3 start = transform.position;
            Vector3 goal = PredictTargetPosition(1f);
            Vector3 direction = goal - start;
            direction.y = 0f;
            if (direction.sqrMagnitude < 1f) direction = forward;
            direction.Normalize();
            float length = Mathf.Clamp(PlanarDistance(goal, start) + 12f, 20f, 44f);
            Vector3 end = Ground(ClampToLeash(start + direction * length));
            length = PlanarDistance(end, start);
            float windup = Mathf.Max(inPhaseTwo ? 1.3f : 1.5f, LineEscape(spinWidth));
            TelegraphLine(start, end + direction * (spinWidth * 0.5f), spinWidth, windup, telegraphColor, length / spinSpeed);
            SetAnimState(animSpinWindup);
            PlaySound(SfxId.Whoosh, center, 1f, 0.4f);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(animSpin);
            struck.Clear();
            BeginCharge(0.55f);
            float traveled = 0f;
            float trail = 0f;
            bool crashed = false;
            while (traveled < length && isAlive)
            {
                traveled += spinSpeed * Time.deltaTime;
                Vector3 position = start + direction * Mathf.Min(traveled, length);
                if (!ChargeTo(position, RamDamage(1f)))
                {
                    crashed = true;
                    break;
                }
                SpinHits(transform.position, direction, end);
                trail -= Time.deltaTime;
                if (trail <= 0f)
                {
                    trail = 0.15f;
                    PlayFx(fxTrail, Ground(position), 1.6f);
                }
                yield return null;
            }
            struck.Clear();
            ShakePlayers(transform.position, crashed ? 60f : 40f, crashed ? 0.7f : 0.4f);
            if (crashed)
            {
                Vector3 bump = Ground(transform.position + direction * radius);
                PlayFx(fxErupt, bump, 1.4f);
                PlaySound(SfxId.BossSlam, bump, 1f, 0.95f);
            }
            if (!isAlive) yield break;
            SetAnimState(animDizzy);
            yield return Recover(2.2f, 1.5f);
        }

        void SpinHits(Vector3 position, Vector3 direction, Vector3 end)
        {
            List<PlayerAgent> players = Game.players;
            Vector3 side = Vector3.Cross(Vector3.up, direction);
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || struck.Contains(player)) continue;
                Vector3 feet = player.transform.position;
                Vector3 offset = feet - position;
                offset.y = 0f;
                float along = Vector3.Dot(offset, direction);
                float reach = spinWidth * 0.5f + 0.4f;
                bool passed = along < -radius || along > radius + 0.8f || Vector3.Dot(feet - end, direction) > reach;
                if (passed || Mathf.Abs(feet.y - position.y) > 5f || Mathf.Abs(Vector3.Dot(offset, side)) > reach) continue;
                struck.Add(player);
                Vector3 away = Vector3.Dot(feet - position, side) < 0f ? -side : side;
                HitPlayer(player, baseDamage * 1.1f, position - away * 2f, 10f);
            }
        }

        void CachePose()
        {
            if (posed) return;
            posed = true;
            legRest = new Quaternion[legs.Length];
            for (int i = 0; i < legs.Length; i++) legRest[i] = legs[i] != null ? legs[i].localRotation : Quaternion.identity;
            if (clawLeft != null) clawLeftRest = clawLeft.localRotation;
            if (clawRight != null) clawRightRest = clawRight.localRotation;
            if (pincerLeft != null) pincerLeftRest = pincerLeft.localRotation;
            if (pincerRight != null) pincerRightRest = pincerRight.localRotation;
            if (eyes != null) eyesRest = eyes.localRotation;
        }

        protected override void ClientAnimate(float dt)
        {
            if (visual == null) return;
            CachePose();
            byte state = animState.Value;
            float t = animStateTime;
            bool dead = state == animDead;
            float blend = 1f - Mathf.Exp(-12f * dt);
            bool underground = state == animUnderground;
            if (underground != hidden)
            {
                hidden = underground;
                SetCollidersEnabled(!underground);
            }
            float moving = dead ? 0f : speed01;
            bool spinning = state == animSpin || state == animSpinWindup;
            gait += Vector3.Dot(velocity, transform.forward) * dt / strideLength;
            float tuck = dead ? Mathf.Clamp01(deathProgress * 2f) : spinning || state == animUnderground ? 1f : state == animBurrow ? Mathf.Clamp01(t / 0.8f) : 0f;
            float sinkGoal;
            switch (state)
            {
                case animBurrow:
                    sinkGoal = Smooth(t / 1.1f) * burrowDepth;
                    break;
                case animUnderground:
                    sinkGoal = burrowDepth;
                    break;
                case animErupt:
                    sinkGoal = (1f - Smooth(t / 0.45f)) * burrowDepth - Mathf.Sin(Mathf.Clamp01(t / 0.8f) * Mathf.PI) * 0.8f;
                    break;
                default:
                    sinkGoal = 0f;
                    break;
            }
            sink = state == animBurrow || state == animUnderground || state == animErupt ? sinkGoal : Mathf.MoveTowards(sink, 0f, dt * 18f);
            float spinGoal = state == animSpinWindup ? Mathf.Lerp(0f, 650f, Smooth(t / 1f)) : state == animSpin ? 950f : 0f;
            spinRate = Mathf.MoveTowards(spinRate, spinGoal, dt * (spinGoal > spinRate ? 900f : 500f));
            spinAngle = Mathf.Repeat(spinAngle + spinRate * dt, 360f);
            if (spinRate < 1f) spinAngle = Mathf.MoveTowardsAngle(spinAngle, 0f, dt * 120f);
            float rumble = state == animBurrow || state == animErupt ? Mathf.Sin(clock * 53f) * 0.18f : 0f;
            float bob = Mathf.Sin(gait * Mathf.PI * 4f) * 0.14f * moving + Mathf.Sin(clock * 1.6f) * 0.06f;
            float dizzy = state == animDizzy ? Mathf.Sin(clock * 6f) * 7f : 0f;
            float roar = roarBlend;
            visual.localPosition = new Vector3(rumble, bob - sink, 0f);
            visual.localRotation = Quaternion.Euler(-roar * 8f + (state == animBubbles ? -6f : 0f), spinAngle, dizzy + (dead ? deathProgress * 22f : 0f));
            AnimateLegs(tuck, dt);
            AnimateClaws(state, t, blend, dead, spinning);
            if (eyes != null)
            {
                float wobble = state == animDizzy ? 25f : 6f;
                eyes.localRotation = eyesRest * Quaternion.Euler(Mathf.Sin(clock * 3f) * wobble, Mathf.Sin(clock * 2.2f) * wobble * 1.6f, 0f);
            }
        }

        void AnimateLegs(float tuck, float dt)
        {
            int half = Mathf.Max(1, legs.Length / 2);
            TrackSides(8f, strideLength, dt);
            for (int i = 0; i < legs.Length; i++)
            {
                Transform leg = legs[i];
                if (leg == null || i >= legRest.Length) continue;
                float side = i < half ? -1f : 1f;
                int index = i % half;
                float swing = LegStep(i / half, index, index * 0.08f, out float raise) * 16f;
                leg.localRotation = legRest[i] * Quaternion.Euler(0f, -side * swing, side * tuck * 48f);
                PlantLeg(i, leg, new Vector3(side * 3.98f, -4.62f, 0.02f), raise * 1.4f, 1f - tuck);
            }
        }

        void AnimateClaws(byte state, float t, float blend, bool dead, bool spinning)
        {
            Vector3 left = new Vector3(Mathf.Sin(clock * 1.3f) * 4f, -Mathf.Sin(clock * 0.9f) * 5f, 0f);
            Vector3 right = new Vector3(Mathf.Sin(clock * 1.3f + 1f) * 4f, Mathf.Sin(clock * 0.9f + 1f) * 5f, 0f);
            float openLeft = Mathf.Sin(clock * 0.8f) > 0.9f ? 24f : 6f;
            float openRight = Mathf.Sin(clock * 0.8f + 2f) > 0.9f ? 24f : 6f;
            switch (state)
            {
                case animClawWindupRight:
                    right = new Vector3(-38f * Smooth(t / 0.7f), 30f * Smooth(t / 0.7f), 0f);
                    openRight = 42f;
                    break;
                case animClawSweepRight:
                    right = new Vector3(-8f, Mathf.Lerp(30f, -75f, Smooth(t / 0.22f)), 0f);
                    openRight = 0f;
                    break;
                case animClawWindupLeft:
                    left = new Vector3(-38f * Smooth(t / 0.6f), -30f * Smooth(t / 0.6f), 0f);
                    openLeft = 42f;
                    break;
                case animClawSweepLeft:
                    left = new Vector3(-8f, Mathf.Lerp(-30f, 75f, Smooth(t / 0.22f)), 0f);
                    openLeft = 0f;
                    break;
                case animBubbles:
                    left = new Vector3(-10f, -22f, 0f);
                    right = new Vector3(-10f, 22f, 0f);
                    openLeft = 30f;
                    openRight = 30f;
                    break;
                case animDizzy:
                    left = new Vector3(18f, -10f, 0f);
                    right = new Vector3(18f, 10f, 0f);
                    break;
            }
            if (spinning)
            {
                left = new Vector3(-5f, 25f, 0f);
                right = new Vector3(-5f, -25f, 0f);
                openLeft = 0f;
                openRight = 0f;
            }
            if (dead)
            {
                left = new Vector3(28f, -18f, 0f);
                right = new Vector3(28f, 18f, 0f);
            }
            float roar = roarBlend;
            if (roar > 0f)
            {
                left += new Vector3(-45f * roar, -15f * roar, 0f);
                right += new Vector3(-45f * roar, 15f * roar, 0f);
                openLeft = Mathf.Max(openLeft, 40f * roar);
                openRight = Mathf.Max(openRight, 40f * roar);
            }
            bool sweeping = state == animClawSweepLeft || state == animClawSweepRight;
            float clawBlend = sweeping ? 1f - Mathf.Exp(-30f * Time.deltaTime) : blend;
            clawLeftPose = Quaternion.Slerp(clawLeftPose, Quaternion.Euler(left), clawBlend);
            clawRightPose = Quaternion.Slerp(clawRightPose, Quaternion.Euler(right), clawBlend);
            if (clawLeft != null) clawLeft.localRotation = clawLeftRest * clawLeftPose;
            if (clawRight != null) clawRight.localRotation = clawRightRest * clawRightPose;
            snapLeft = Mathf.Lerp(snapLeft, openLeft, blend);
            snapRight = Mathf.Lerp(snapRight, openRight, blend);
            if (pincerLeft != null) pincerLeft.localRotation = pincerLeftRest * Quaternion.Euler(-snapLeft, 0f, 0f);
            if (pincerRight != null) pincerRight.localRotation = pincerRightRest * Quaternion.Euler(-snapRight, 0f, 0f);
        }

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }
    }
}
