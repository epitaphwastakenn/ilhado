using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum YetiAction : byte
    {
        Idle,
        Walk,
        BreathWindup,
        Breath,
        ThrowWindup,
        Throw,
        PoundWindup,
        Pound,
        RoarWindup,
        Roar,
        Recover
    }

    public class YetiTita : BossBase
    {
        struct Prop
        {
            public Transform transform;
            public bool icicle;
            public bool landed;
            public Vector3 origin;
            public Vector3 from;
            public Vector3 to;
            public float start;
            public float duration;
        }

        struct Stance
        {
            public Vector3 hips;
            public Vector3 torso;
            public Vector3 head;
            public Vector3 jaw;
            public Vector3 armLeft;
            public Vector3 armRight;
            public Vector3 forearmLeft;
            public Vector3 forearmRight;
            public Vector3 legLeft;
            public Vector3 legRight;
            public float lift;
            public float sharpness;
        }

        const int fxSnowBurst = 0;
        const int fxIceShatter = 1;
        const int fxFrostBlast = 2;
        const int fxStep = 3;
        const float rollGrowth = 1.15f;
        const float ankleHeight = 0.4f;
        const float legRaise = 0.6f;
        const string moveBreath = "sopro";
        const string moveThrow = "bola";
        const string movePound = "soco";
        const string moveStorm = "nevasca";

        public Transform hips;
        public Transform torso;
        public Transform head;
        public Transform jaw;
        public Transform armLeft;
        public Transform armRight;
        public Transform forearmLeft;
        public Transform forearmRight;
        public Transform legLeft;
        public Transform legRight;
        public Transform footLeft;
        public Transform footRight;
        public Transform handRight;
        public Transform heldSnowball;
        public ParticleSystem breath;
        public Renderer[] glowRenderers = new Renderer[0];
        public GameObject rollingSnowballPrefab;
        public GameObject iciclePrefab;
        public Color icicleColor = new Color(1f, 0.55f, 0.15f, 1f);
        public Color roarColor = new Color(0.55f, 0.88f, 1f, 1f);
        public float enragedSpeed = 1.2f;
        public float strideLength = 7f;
        public float breathRange = 17f;
        public float breathAngle = 30f;
        public float breathSweep = 66f;
        public float breathOffset = 3.5f;
        public float breathWindup = 1.5f;
        public float breathTime = 1.9f;
        public float breathTick = 0.2f;
        public float breathDamage = 0.65f;
        public float breathSlow = 25f;
        public float throwWindup = 1.2f;
        public float throwArc = 0.45f;
        public float throwLanding = 8f;
        public float throwFan = 40f;
        public float rollSpeed = 16f;
        public float rollLength = 36f;
        public float rollRadius = 2.3f;
        public float rollDamage = 1f;
        public float rollPush = 8f;
        public float poundWindup = 1.5f;
        public float poundReach = 6.5f;
        public float poundRadius = 6.5f;
        public float poundDamage = 1.1f;
        public float shockwaveRadius = 24f;
        public float shockwaveSpeed = 10.5f;
        public float shockwaveDamage = 0.5f;
        public float roarWindup = 1.8f;
        public float roarRadius = 12f;
        public float roarPush = 10f;
        public float roarDamage = 0.4f;
        public float stormCooldown = 22f;
        public int icicleCount = 6;
        public int icicleMax = 12;
        public float icicleRadius = 3f;
        public float icicleDelay = 1.6f;
        public float icicleSpread = 26f;
        public float icicleHeight = 26f;
        public float icicleFall = 0.45f;
        public float icicleDamage = 0.6f;

        readonly List<PlayerAgent> nearby = new List<PlayerAgent>();
        readonly List<Vector3> spots = new List<Vector3>();
        readonly List<Prop> props = new List<Prop>();
        MaterialPropertyBlock glowBlock;
        bool introduced;
        bool enraged;
        float nextStorm;
        YetiAction shownAction;
        bool hasShownAction;
        float actionClock;
        float stride;
        float gait;
        float glowLevel = -1f;
        bool breathing;

        float speedScale => enraged ? enragedSpeed : 1f;

        public override void OnNetworkDespawn()
        {
            ClearProps();
            base.OnNetworkDespawn();
        }

        protected override RavagePose ravagePose => new RavagePose((byte)YetiAction.PoundWindup, (byte)YetiAction.Pound, fxSnowBurst);

        protected override IEnumerator ServerBrain()
        {
            if (!introduced)
            {
                introduced = true;
                SetAction(YetiAction.Roar);
                Roar();
                yield return Wait(1.8f);
            }
            if (inPhaseTwo && !enraged)
            {
                enraged = true;
                nextStorm = 0f;
                yield return RoarStorm();
                yield break;
            }
            PlayerAgent prey = target;
            if (prey == null || !prey.isAlive) yield break;
            YetiAction attack = Choose(DistanceToTarget());
            switch (attack)
            {
                case YetiAction.BreathWindup:
                    yield return Breath(prey);
                    break;
                case YetiAction.ThrowWindup:
                    yield return Throw(prey);
                    break;
                case YetiAction.PoundWindup:
                    yield return Pound(prey);
                    break;
                case YetiAction.RoarWindup:
                    yield return RoarStorm();
                    break;
                default:
                    yield return Pursue(prey, 11f, 2.6f);
                    yield break;
            }
            SetAction(YetiAction.Idle);
            yield return WaitFacingTarget(enraged ? Random.Range(0.1f, 0.3f) : Random.Range(0.3f, 0.6f), 0.6f);
        }

        YetiAction Choose(float distance)
        {
            if (enraged && Time.time >= nextStorm && CanRepeat(moveStorm)) return YetiAction.RoarWindup;
            float breathWeight = distance <= breathRange + 2f ? 3f : 0f;
            float poundWeight = distance <= 14f ? 4f : distance <= 22f ? 1.2f : 0f;
            float throwWeight = distance >= 9f ? 3f : 0.6f;
            float walkWeight = distance > 30f ? 2.5f : distance > 18f ? 0.6f : 0f;
            breathWeight = Fresh(moveBreath, breathWeight);
            poundWeight = Fresh(movePound, poundWeight);
            throwWeight = Fresh(moveThrow, throwWeight);
            float roll = Random.value * (breathWeight + poundWeight + throwWeight + walkWeight);
            if ((roll -= breathWeight) < 0f) return YetiAction.BreathWindup;
            if ((roll -= poundWeight) < 0f) return YetiAction.PoundWindup;
            if ((roll -= throwWeight) < 0f) return YetiAction.ThrowWindup;
            return YetiAction.Walk;
        }

        IEnumerator Breath(PlayerAgent prey)
        {
            BeginMove(moveBreath);
            SetAction(YetiAction.BreathWindup);
            Vector3 aim = TundraBossKit.PlanarDirection(transform.position, prey.transform.position, forward);
            float sweep = enraged ? breathSweep * 1.2f : breathSweep;
            float windup = Mathf.Max(breathWindup, ConeEscape(sweep + breathAngle, breathRange + breathOffset));
            float duration = enraged ? breathTime * 0.85f : breathTime;
            float side = Random.value < 0.5f ? -1f : 1f;
            TelegraphCone(transform.position, aim, sweep + breathAngle, breathRange + breathOffset, windup, telegraphColor, duration);
            yield return Turn(TundraBossKit.Rotate(aim, -side * sweep * 0.5f), windup, 2f);
            if (!isAlive) yield break;
            SetAction(YetiAction.Breath);
            float baseYaw = Quaternion.LookRotation(aim).eulerAngles.y;
            float elapsed = 0f;
            float tick = 0f;
            while (isAlive && elapsed < duration)
            {
                float dt = Time.deltaTime;
                elapsed += dt;
                float k = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                TurnTo(Quaternion.Euler(0f, baseYaw + side * Mathf.Lerp(-sweep * 0.5f, sweep * 0.5f, k), 0f));
                tick -= dt;
                if (tick <= 0f)
                {
                    tick = breathTick;
                    Vector3 direction = forward;
                    Vector3 mouth = Ground(transform.position + direction * breathOffset);
                    DamageCone(mouth, direction, breathAngle, breathRange, baseDamage * breathDamage);
                    Chill(mouth, direction);
                }
                yield return null;
            }
            SetAction(YetiAction.Recover);
            yield return Recover(1.9f, 1.3f);
        }

        void Chill(Vector3 mouth, Vector3 direction)
        {
            TundraBossKit.CollectPlayers(mouth, breathRange, nearby);
            for (int i = 0; i < nearby.Count; i++)
            {
                if (TundraBossKit.InCone(mouth, direction, breathAngle, breathRange, nearby[i].transform.position)) TundraBossKit.Slow(nearby[i], breathSlow, 1.6f);
            }
        }

        IEnumerator Throw(PlayerAgent prey)
        {
            BeginMove(moveThrow);
            SetAction(YetiAction.ThrowWindup);
            int count = enraged ? 2 : 1;
            float width = (rollRadius * rollGrowth + 0.5f) * 2f;
            float windup = Mathf.Max(throwWindup, LineEscape(width) - throwArc);
            float side = Random.value < 0.5f ? -1f : 1f;
            Vector3 predicted = TundraBossKit.Predict(prey, 0.5f, 4f);
            Vector3 aim = TundraBossKit.PlanarDirection(transform.position, predicted, forward);
            spots.Clear();
            for (int i = 0; i < count; i++)
            {
                Vector3 direction = TundraBossKit.Rotate(aim, i * side * throwFan);
                Vector3 from = Keep(transform.position + direction * throwLanding);
                Vector3 to = Keep(from + direction * rollLength);
                spots.Add(from);
                spots.Add(to);
                TelegraphLine(from, to, width, windup + throwArc, telegraphColor, TundraBossKit.PlanarDistance(from, to) / rollSpeed);
            }
            yield return Turn(aim, windup, 1.6f);
            if (!isAlive) yield break;
            SetAction(YetiAction.Throw);
            for (int i = 0; i + 1 < spots.Count; i += 2)
            {
                SnowballFxRpc(spots[i], spots[i + 1]);
                StartCoroutine(Roll(spots[i], spots[i + 1]));
            }
            yield return Wait(0.75f);
            SetAction(YetiAction.Recover);
            yield return Recover(1.9f, 1.4f);
        }

        IEnumerator Roll(Vector3 from, Vector3 to)
        {
            yield return new WaitForSeconds(throwArc);
            if (!isAlive) yield break;
            ShakePlayers(from, 28f, 0.3f);
            var struck = new List<PlayerAgent>(4);
            float duration = Mathf.Max(0.1f, TundraBossKit.PlanarDistance(from, to) / rollSpeed);
            float elapsed = 0f;
            float smash = 0f;
            while (elapsed < duration && isAlive)
            {
                elapsed += Time.deltaTime;
                float k = Mathf.Clamp01(elapsed / duration);
                Vector3 position = Ground(Vector3.Lerp(from, to, k));
                float radius = rollRadius * Mathf.Lerp(1f, rollGrowth, k);
                smash -= Time.deltaTime;
                if (smash <= 0f)
                {
                    smash = 0.15f;
                    ImpactWorld(position, radius, 0.3f);
                }
                TundraBossKit.CollectPlayers(position, radius + 0.5f, nearby);
                for (int i = 0; i < nearby.Count; i++)
                {
                    PlayerAgent player = nearby[i];
                    if (player.transform.position.y > position.y + radius * 2.2f || struck.Contains(player)) continue;
                    struck.Add(player);
                    HitPlayer(player, baseDamage * rollDamage, position, rollPush);
                }
                yield return null;
            }
        }

        IEnumerator Pound(PlayerAgent prey)
        {
            BeginMove(movePound);
            SetAction(YetiAction.PoundWindup);
            Vector3 goal = prey != null && prey.isAlive ? prey.transform.position : transform.position + forward * poundReach;
            Vector3 aim = TundraBossKit.PlanarDirection(transform.position, goal, forward);
            Vector3 impact = Keep(transform.position + aim * poundReach);
            float windup = Mathf.Max(poundWindup, CircleEscape(poundRadius));
            TelegraphCircle(impact, poundRadius, windup);
            yield return Turn(aim, windup, 2.2f);
            if (!isAlive) yield break;
            SetAction(YetiAction.Pound);
            DamageCircle(impact, poundRadius, baseDamage * poundDamage, true, 8f);
            Shockwave(impact, shockwaveRadius, shockwaveSpeed, baseDamage * shockwaveDamage);
            ShakePlayers(impact, 55f, 0.75f);
            PlayFx(fxSnowBurst, impact, 2.2f);
            yield return Wait(0.6f);
            SetAction(YetiAction.Recover);
            yield return Recover(2f, 1.4f);
        }

        IEnumerator RoarStorm()
        {
            BeginMove(moveStorm);
            float windup = Mathf.Max(roarWindup, BodyCircleEscape(roarRadius, 0f));
            SetAction(YetiAction.RoarWindup);
            TelegraphCircle(transform.position, roarRadius, windup, telegraphColor);
            yield return WaitFacingTarget(windup, 1f);
            if (!isAlive) yield break;
            SetAction(YetiAction.Roar);
            Vector3 origin = transform.position;
            Roar();
            ShakePlayers(origin, 70f, 0.9f);
            PlayFx(fxFrostBlast, origin + Vector3.up * 2f, 2.5f);
            DamageCircle(origin, roarRadius, baseDamage * roarDamage, true, roarPush);
            RainIcicles(origin);
            nextStorm = Time.time + stormCooldown;
            yield return Wait(1.5f);
            SetAction(YetiAction.Recover);
            yield return Recover(1.8f, 1.8f);
        }

        void RainIcicles(Vector3 origin)
        {
            CollectTargets(nearby);
            int count = Mathf.Min(icicleMax, icicleCount + nearby.Count);
            spots.Clear();
            for (int i = 0; i < nearby.Count && spots.Count < count; i++) AddIcicle(Keep(nearby[i].transform.position));
            int attempts = 0;
            while (spots.Count < count && attempts++ < count * 8)
            {
                Vector2 offset = Random.insideUnitCircle * icicleSpread;
                Vector3 candidate = Keep(origin + new Vector3(offset.x, 0f, offset.y));
                AddIcicle(candidate);
            }
            for (int i = 0; i < spots.Count; i++)
            {
                float delay = icicleDelay + i * 0.09f;
                TelegraphCircle(spots[i], icicleRadius, delay, icicleColor);
                IcicleFxRpc(spots[i], delay);
                StartCoroutine(Icicle(spots[i], delay));
            }
        }

        void AddIcicle(Vector3 candidate)
        {
            if (Spaced(candidate, icicleRadius * 2.7f)) spots.Add(candidate);
        }

        bool Spaced(Vector3 candidate, float spacing)
        {
            for (int i = 0; i < spots.Count; i++)
            {
                if (TundraBossKit.PlanarDistance(spots[i], candidate) < spacing) return false;
            }
            return true;
        }

        IEnumerator Icicle(Vector3 point, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (!IsSpawned || !isAlive) yield break;
            DamageCircle(point, icicleRadius, baseDamage * icicleDamage, true, 4f);
        }

        IEnumerator Pursue(PlayerAgent prey, float range, float maxTime)
        {
            SetAction(YetiAction.Walk);
            float timer = 0f;
            while (isAlive && timer < maxTime && prey != null && prey.isAlive && target == prey)
            {
                Vector3 goal = prey.transform.position;
                if (TundraBossKit.PlanarDistance(transform.position, goal) <= range) break;
                MoveTowards(goal, speedScale, Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
            SetAction(YetiAction.Idle);
        }

        IEnumerator Turn(Vector3 direction, float seconds, float turnScale)
        {
            float timer = 0f;
            while (isAlive && timer < seconds)
            {
                FaceDirection(direction, Time.deltaTime, turnScale);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        Vector3 Keep(Vector3 position) => Ground(ClampToLeash(TundraBossKit.Bounded(position)));

        void SetAction(YetiAction value) => SetAnimState((byte)value);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SnowballFxRpc(Vector3 from, Vector3 to)
        {
            Vector3 origin = handRight != null ? handRight.position : transform.position + Vector3.up * 10f;
            TundraBossKit.Sound(SfxId.Throw, origin, 1f, 0.45f);
            GameObject ball = BossFx.Spawn(rollingSnowballPrefab, origin, Quaternion.identity, 1f);
            if (ball == null) return;
            float duration = Mathf.Max(0.1f, TundraBossKit.PlanarDistance(from, to) / rollSpeed);
            props.Add(new Prop { transform = ball.transform, origin = origin, from = from, to = to, start = Time.time, duration = duration });
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void IcicleFxRpc(Vector3 point, float delay)
        {
            Vector3 origin = point + Vector3.up * icicleHeight;
            GameObject icicle = BossFx.Spawn(iciclePrefab, origin, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), 1f);
            if (icicle == null) return;
            icicle.transform.localScale = Vector3.one * 0.05f;
            props.Add(new Prop { transform = icicle.transform, icicle = true, origin = origin, to = point, start = Time.time, duration = Mathf.Max(0.2f, delay) });
        }

        protected override void ClientAnimate(float dt)
        {
            if (animState.Value == animDead) return;
            YetiAction current = (YetiAction)animState.Value;
            if (!hasShownAction || current != shownAction)
            {
                if (hasShownAction) OnActionStarted(current);
                shownAction = current;
                hasShownAction = true;
                actionClock = 0f;
            }
            actionClock += dt;
            TickProps();
            UpdateGlow();
            SetBreathing(current == YetiAction.Breath);
            if (heldSnowball != null)
            {
                bool holding = current == YetiAction.ThrowWindup;
                if (heldSnowball.gameObject.activeSelf != holding) heldSnowball.gameObject.SetActive(holding);
                if (holding) heldSnowball.localScale = Vector3.one * Mathf.Clamp01(actionClock / 0.35f);
            }
            Apply(Compose(current, dt), dt);
        }

        protected override void AnimateDeath(float progress)
        {
            base.AnimateDeath(progress);
            TickProps();
            UpdateGlow();
            SetBreathing(false);
            if (heldSnowball != null && heldSnowball.gameObject.activeSelf) heldSnowball.gameObject.SetActive(false);
            var pose = new Stance
            {
                torso = new Vector3(20f, 0f, -12f),
                head = new Vector3(18f, 0f, -20f),
                jaw = new Vector3(30f, 0f, 0f),
                armLeft = new Vector3(-25f, 0f, -55f),
                armRight = new Vector3(-10f, 0f, 35f),
                forearmLeft = new Vector3(-30f, 0f, 0f),
                forearmRight = new Vector3(-10f, 0f, 0f),
                legLeft = new Vector3(-20f, 0f, 0f),
                legRight = new Vector3(10f, 0f, 0f),
                lift = -1.5f * progress,
                sharpness = 4f
            };
            Apply(pose, Time.deltaTime);
        }

        Stance Compose(YetiAction current, float dt)
        {
            float speed = TundraBossKit.Planar(velocity).magnitude;
            float moving = current == YetiAction.Walk || current == YetiAction.Idle ? Mathf.Clamp01(speed / Mathf.Max(0.5f, moveSpeed * 0.6f)) : 0f;
            gait = Mathf.MoveTowards(gait, moving, dt * 3f);
            int before = Mathf.FloorToInt(stride / Mathf.PI + 0.5f);
            float turning = TurnPace(current == YetiAction.Walk || current == YetiAction.Idle, 2.5f, dt);
            stride += (speed + turning) / Mathf.Max(1f, strideLength) * Mathf.PI * dt;
            int after = Mathf.FloorToInt(stride / Mathf.PI + 0.5f);
            if (Mathf.Max(gait, turnStep) > 0.2f && before != after) Footstep((after & 1) == 0 ? footRight : footLeft);
            if (stride > Mathf.PI * 64f) stride -= Mathf.PI * 64f;
            StepFeet(stride, out float stepLeft, out float stepRight);
            float s = Mathf.Sin(stride) * gait;
            float c = Mathf.Abs(Mathf.Cos(stride)) * gait;
            float breathe = Mathf.Sin(clock * 1.4f);
            float rage = inPhaseTwo ? 1f : 0f;
            float wobble = Mathf.Sin(clock * 40f);
            Vector3 look = LookAngles();
            var pose = new Stance
            {
                hips = new Vector3(0f, s * 5f, 0f),
                torso = new Vector3(3f + breathe * 1.2f + gait * 6f + rage * 3f, -s * 6f, s * 3f),
                head = new Vector3(look.x - gait * 3f, look.y, -s * 3f),
                jaw = new Vector3(3f + breathe * 2f + rage * 4f, 0f, 0f),
                armLeft = new Vector3(s * 24f - 8f, 0f, -9f - c * 3f),
                armRight = new Vector3(-s * 24f - 8f, 0f, 9f + c * 3f),
                forearmLeft = new Vector3(-20f - Mathf.Max(0f, s) * 15f, 0f, 0f),
                forearmRight = new Vector3(-20f - Mathf.Max(0f, -s) * 15f, 0f, 0f),
                legLeft = new Vector3(-stepLeft * 30f * gait, 0f, 0f),
                legRight = new Vector3(-stepRight * 30f * gait, 0f, 0f),
                sharpness = 7f
            };
            switch (current)
            {
                case YetiAction.BreathWindup:
                    pose.torso = new Vector3(-12f, 0f, 0f);
                    pose.head = new Vector3(-24f, 0f, 0f);
                    pose.jaw = new Vector3(14f, 0f, 0f);
                    pose.armLeft = new Vector3(-15f, 0f, -28f);
                    pose.armRight = new Vector3(-15f, 0f, 28f);
                    pose.forearmLeft = pose.forearmRight = new Vector3(-35f, 0f, 0f);
                    pose.lift = 0.3f;
                    break;
                case YetiAction.Breath:
                    pose.torso = new Vector3(12f, 0f, wobble * 0.6f);
                    pose.head = new Vector3(14f, 0f, 0f);
                    pose.jaw = new Vector3(38f + wobble * 2f, 0f, 0f);
                    pose.armLeft = new Vector3(-30f, 0f, -22f);
                    pose.armRight = new Vector3(-30f, 0f, 22f);
                    pose.forearmLeft = pose.forearmRight = new Vector3(-30f, 0f, 0f);
                    pose.legLeft = new Vector3(-8f, 0f, 0f);
                    pose.legRight = new Vector3(10f, 0f, 0f);
                    pose.lift = -0.3f;
                    pose.sharpness = 10f;
                    break;
                case YetiAction.ThrowWindup:
                    pose.torso = new Vector3(-10f, 22f, 0f);
                    pose.head = new Vector3(-6f, -18f, 0f);
                    pose.jaw = new Vector3(10f, 0f, 0f);
                    pose.armLeft = new Vector3(-62f, 0f, -12f);
                    pose.armRight = new Vector3(160f, 0f, 12f);
                    pose.forearmLeft = new Vector3(-10f, 0f, 0f);
                    pose.forearmRight = new Vector3(-40f, 0f, 0f);
                    pose.legLeft = new Vector3(-14f, 0f, 0f);
                    pose.legRight = new Vector3(12f, 0f, 0f);
                    pose.lift = 0.2f;
                    break;
                case YetiAction.Throw:
                    pose.torso = new Vector3(18f, -26f, 0f);
                    pose.head = new Vector3(6f, 16f, 0f);
                    pose.jaw = new Vector3(26f, 0f, 0f);
                    pose.armLeft = new Vector3(20f, 0f, -20f);
                    pose.armRight = new Vector3(-62f, 0f, 6f);
                    pose.forearmLeft = new Vector3(-25f, 0f, 0f);
                    pose.forearmRight = new Vector3(-8f, 0f, 0f);
                    pose.legLeft = new Vector3(-20f, 0f, 0f);
                    pose.legRight = new Vector3(16f, 0f, 0f);
                    pose.lift = -0.4f;
                    pose.sharpness = 18f;
                    break;
                case YetiAction.PoundWindup:
                    pose.torso = new Vector3(-14f, 0f, wobble * 0.4f);
                    pose.head = new Vector3(-18f, 0f, 0f);
                    pose.jaw = new Vector3(24f, 0f, 0f);
                    pose.armLeft = new Vector3(-170f, 0f, -12f);
                    pose.armRight = new Vector3(-170f, 0f, 12f);
                    pose.forearmLeft = pose.forearmRight = new Vector3(-12f, 0f, 0f);
                    pose.lift = 0.6f;
                    break;
                case YetiAction.Pound:
                    pose.hips = new Vector3(12f, 0f, 0f);
                    pose.torso = new Vector3(33f, 0f, 0f);
                    pose.head = new Vector3(-6f, 0f, 0f);
                    pose.jaw = new Vector3(30f, 0f, 0f);
                    pose.armLeft = new Vector3(-61f, 0f, -6f);
                    pose.armRight = new Vector3(-61f, 0f, 6f);
                    pose.forearmLeft = pose.forearmRight = new Vector3(-4f, 0f, 0f);
                    pose.legLeft = pose.legRight = new Vector3(-12f, 0f, 0f);
                    pose.lift = -1.1f;
                    pose.sharpness = 22f;
                    break;
                case YetiAction.RoarWindup:
                    pose.torso = new Vector3(14f, 0f, 0f);
                    pose.head = new Vector3(18f, 0f, 0f);
                    pose.jaw = new Vector3(12f, 0f, 0f);
                    pose.armLeft = new Vector3(-40f, 0f, -18f);
                    pose.armRight = new Vector3(-40f, 0f, 18f);
                    pose.forearmLeft = pose.forearmRight = new Vector3(-70f, 0f, 0f);
                    pose.lift = -0.5f;
                    break;
                case YetiAction.Roar:
                    pose = Roaring(pose, wobble);
                    break;
            }
            float roaring = current == YetiAction.Roar ? 0f : roarBlend;
            if (roaring > 0.01f) pose = Mix(pose, Roaring(pose, wobble), roaring);
            return pose;
        }

        static Stance Roaring(Stance pose, float wobble)
        {
            pose.torso = new Vector3(-14f, 0f, wobble * 1.2f);
            pose.head = new Vector3(-26f, wobble * 2f, 0f);
            pose.jaw = new Vector3(42f, 0f, 0f);
            pose.armLeft = new Vector3(-25f, 0f, -78f);
            pose.armRight = new Vector3(-25f, 0f, 78f);
            pose.forearmLeft = pose.forearmRight = new Vector3(-45f, 0f, 0f);
            pose.lift = 0.4f;
            pose.sharpness = 12f;
            return pose;
        }

        static Stance Mix(Stance a, Stance b, float t)
        {
            return new Stance
            {
                hips = Vector3.Lerp(a.hips, b.hips, t),
                torso = Vector3.Lerp(a.torso, b.torso, t),
                head = Vector3.Lerp(a.head, b.head, t),
                jaw = Vector3.Lerp(a.jaw, b.jaw, t),
                armLeft = Vector3.Lerp(a.armLeft, b.armLeft, t),
                armRight = Vector3.Lerp(a.armRight, b.armRight, t),
                forearmLeft = Vector3.Lerp(a.forearmLeft, b.forearmLeft, t),
                forearmRight = Vector3.Lerp(a.forearmRight, b.forearmRight, t),
                legLeft = Vector3.Lerp(a.legLeft, b.legLeft, t),
                legRight = Vector3.Lerp(a.legRight, b.legRight, t),
                lift = Mathf.Lerp(a.lift, b.lift, t),
                sharpness = Mathf.Lerp(a.sharpness, b.sharpness, t)
            };
        }

        void Apply(Stance pose, float dt)
        {
            float blend = TundraBossKit.Blend(pose.sharpness, dt);
            TundraBossKit.Pose(hips, pose.hips, blend);
            TundraBossKit.Pose(torso, pose.torso, blend);
            TundraBossKit.Pose(head, pose.head, blend);
            TundraBossKit.Pose(jaw, pose.jaw, blend);
            TundraBossKit.Pose(armLeft, pose.armLeft, blend);
            TundraBossKit.Pose(armRight, pose.armRight, blend);
            TundraBossKit.Pose(forearmLeft, pose.forearmLeft, blend);
            TundraBossKit.Pose(forearmRight, pose.forearmRight, blend);
            float legBlend = Mathf.Lerp(blend, 1f, gait);
            TundraBossKit.Pose(legLeft, pose.legLeft, legBlend);
            TundraBossKit.Pose(legRight, pose.legRight, legBlend);
            if (visual == null) return;
            visual.localRotation = Quaternion.Slerp(visual.localRotation, Quaternion.identity, blend);
            if (!isAlive)
            {
                visual.localPosition = Vector3.Lerp(visual.localPosition, new Vector3(0f, pose.lift, 0f), blend);
                return;
            }
            PlantFeet(legLeft, legRight, footLeft, footRight, ankleHeight, footPush * Mathf.Max(gait, turnStep) * legRaise);
        }

        Vector3 LookAngles()
        {
            PlayerAgent focus = target;
            if (head == null || focus == null) return Vector3.zero;
            Vector3 local = transform.InverseTransformDirection(focus.transform.position + Vector3.up - head.position);
            float yaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -40f, 40f);
            float pitch = Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -15f, 25f);
            return new Vector3(pitch, yaw, 0f);
        }

        void OnActionStarted(YetiAction current)
        {
            Vector3 mouth = head != null ? head.position : transform.position + Vector3.up * 11f;
            switch (current)
            {
                case YetiAction.BreathWindup:
                    TundraBossKit.Sound(SfxId.EnemyGrowl, mouth, 1f, 0.45f);
                    break;
                case YetiAction.Breath:
                    TundraBossKit.Sound(SfxId.Whoosh, mouth, 1f, 0.5f);
                    TundraBossKit.Sound(SfxId.IceCrack, mouth, 0.8f, 0.7f);
                    break;
                case YetiAction.ThrowWindup:
                    TundraBossKit.Sound(SfxId.EnemyGrowl, mouth, 0.9f, 0.55f);
                    break;
                case YetiAction.PoundWindup:
                    TundraBossKit.Sound(SfxId.EnemyGrowl, mouth, 1f, 0.4f);
                    break;
                case YetiAction.RoarWindup:
                    TundraBossKit.Sound(SfxId.EnemyGrowl, mouth, 1f, 0.35f);
                    break;
            }
        }

        void Footstep(Transform foot)
        {
            Vector3 point = Ground(foot != null ? foot.position : transform.position);
            if (fx != null && fx.Length > fxStep) BossFx.Spawn(fx[fxStep], point, Quaternion.identity, 1.4f);
            TundraBossKit.Sound(SfxId.BossSlam, point, 0.35f, 1.5f);
            BossFx.Shake(point, 32f, 0.12f);
        }

        void SetBreathing(bool on)
        {
            if (breath == null || breathing == on) return;
            breathing = on;
            ParticleSystem.EmissionModule emission = breath.emission;
            emission.enabled = on;
            if (on && !breath.isPlaying) breath.Play(true);
        }

        void UpdateGlow()
        {
            if (glowRenderers == null || glowRenderers.Length == 0) return;
            float level = !isAlive ? Mathf.Lerp(1.6f, 0.1f, deathProgress) : inPhaseTwo ? 2.4f + Mathf.Sin(clock * 6f) * 1.1f : 1.6f;
            if (Mathf.Abs(level - glowLevel) < 0.02f) return;
            glowLevel = level;
            if (glowBlock == null) glowBlock = new MaterialPropertyBlock();
            TundraBossKit.Glow(glowRenderers, glowBlock, new Color(level, level, level, 1f));
        }

        void TickProps()
        {
            float now = Time.time;
            for (int i = props.Count - 1; i >= 0; i--)
            {
                Prop prop = props[i];
                if (prop.transform == null || !prop.transform.gameObject.activeInHierarchy)
                {
                    props.RemoveAt(i);
                    continue;
                }
                bool done = prop.icicle ? TickIcicle(ref prop, now) : TickSnowball(ref prop, now);
                if (done)
                {
                    Pools.Despawn(prop.transform.gameObject);
                    props.RemoveAt(i);
                    continue;
                }
                props[i] = prop;
            }
        }

        bool TickSnowball(ref Prop prop, float now)
        {
            float elapsed = now - prop.start;
            Transform ball = prop.transform;
            if (elapsed < throwArc)
            {
                float k = elapsed / throwArc;
                Vector3 landing = prop.from + Vector3.up * rollRadius;
                ball.position = Vector3.Lerp(prop.origin, landing, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 4f;
                ball.localScale = Vector3.one * rollRadius;
                ball.Rotate(Vector3.right, 360f * Time.deltaTime, Space.Self);
                return false;
            }
            if (!prop.landed)
            {
                prop.landed = true;
                if (fx != null && fx.Length > fxSnowBurst) BossFx.Spawn(fx[fxSnowBurst], prop.from, Quaternion.identity, 1f);
                TundraBossKit.Sound(SfxId.BossSlam, prop.from, 0.7f, 1.2f);
                BossFx.Shake(prop.from, 26f, 0.25f);
            }
            float t = Mathf.Clamp01((elapsed - throwArc) / prop.duration);
            float radius = rollRadius * Mathf.Lerp(1f, 1.3f, t);
            Vector3 position = Ground(Vector3.Lerp(prop.from, prop.to, t)) + Vector3.up * radius;
            Vector3 travel = TundraBossKit.Planar(position - ball.position);
            float distance = travel.magnitude;
            if (distance > 0.0001f) ball.rotation = Quaternion.AngleAxis(distance / radius * Mathf.Rad2Deg, Vector3.Cross(Vector3.up, travel / distance)) * ball.rotation;
            ball.position = position;
            ball.localScale = Vector3.one * radius;
            if (t < 1f) return false;
            if (fx != null && fx.Length > fxSnowBurst) BossFx.Spawn(fx[fxSnowBurst], prop.to, Quaternion.identity, 1.6f);
            TundraBossKit.Sound(SfxId.BossSlam, prop.to, 0.8f, 1f);
            BossFx.Shake(prop.to, 24f, 0.2f);
            return true;
        }

        bool TickIcicle(ref Prop prop, float now)
        {
            float elapsed = now - prop.start;
            Transform icicle = prop.transform;
            float fallStart = prop.duration - icicleFall;
            icicle.localScale = Vector3.one * Mathf.Max(0.05f, Mathf.Clamp01(elapsed / 0.25f));
            if (elapsed < fallStart)
            {
                icicle.position = prop.origin + Vector3.up * Mathf.Sin(elapsed * 5f) * 0.25f;
                icicle.Rotate(Vector3.up, 40f * Time.deltaTime, Space.World);
                return false;
            }
            float k = Mathf.Clamp01((elapsed - fallStart) / Mathf.Max(0.05f, icicleFall));
            icicle.position = Vector3.Lerp(prop.origin, prop.to, k * k);
            if (k < 1f) return false;
            if (fx != null && fx.Length > fxIceShatter) BossFx.Spawn(fx[fxIceShatter], prop.to, Quaternion.identity, 1.2f);
            TundraBossKit.Sound(SfxId.IceCrack, prop.to, 1f, Random.Range(0.8f, 1.15f));
            BossFx.Shake(prop.to, 14f, 0.15f);
            return true;
        }

        void ClearProps()
        {
            for (int i = 0; i < props.Count; i++)
            {
                if (props[i].transform != null) Pools.Despawn(props[i].transform.gameObject);
            }
            props.Clear();
        }
    }
}
