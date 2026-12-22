using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum LoboAction : byte
    {
        Idle,
        Run,
        DashWindup,
        Dash,
        HowlWindup,
        Howl,
        VolleyWindup,
        Volley,
        SummonWindup,
        Summon,
        Recover
    }

    public class LoboAlfa : BossBase
    {
        struct Echo
        {
            public Transform transform;
            public Renderer renderer;
            public float start;
        }

        struct Stance
        {
            public Vector3 body;
            public Vector3 head;
            public Vector3 jaw;
            public Vector3 tail;
            public Vector3 tailTip;
            public Vector3 frontLeft;
            public Vector3 frontRight;
            public Vector3 backLeft;
            public Vector3 backRight;
            public Vector3 shinFrontLeft;
            public Vector3 shinFrontRight;
            public Vector3 shinBackLeft;
            public Vector3 shinBackRight;
            public float lift;
            public float sharpness;
        }

        const int fxGhostPuff = 0;
        const int fxHowlRing = 1;
        const int fxImpact = 2;
        const int fxStep = 3;
        const float playerRadius = 0.4f;
        const float frontShin = 3f;
        const float backShin = 2.4f;
        const string moveDash = "investida";
        const string moveVolley = "estilhacos";
        const string moveHowl = "uivo";
        const string movePack = "matilha";

        public Transform body;
        public Transform head;
        public Transform jaw;
        public Transform tail;
        public Transform tailTip;
        public Transform legFrontLeft;
        public Transform legFrontRight;
        public Transform legBackLeft;
        public Transform legBackRight;
        public Transform shinFrontLeft;
        public Transform shinFrontRight;
        public Transform shinBackLeft;
        public Transform shinBackRight;
        public ParticleSystem wisps;
        public Renderer[] glowRenderers = new Renderer[0];
        public GameObject afterimagePrefab;
        public Color ghostColor = new Color(0.6f, 0.85f, 1f, 1f);
        public Color shardColor = new Color(0.7f, 0.95f, 1f, 1f);
        public Vector3 mouthOffset = new Vector3(0f, 5.2f, 5.6f);
        public float enragedSpeed = 1.15f;
        public float orbitRange = 18f;
        public float strideLength = 9f;
        public float dashWindup = 1.4f;
        public float chainWindup = 1.3f;
        public float dashSpeed = 34f;
        public float dashOvershoot = 12f;
        public float dashMin = 20f;
        public float dashMax = 46f;
        public float dashWidth = 7f;
        public float dashDamage = 1.15f;
        public float dashPush = 9f;
        public float afterimageInterval = 0.06f;
        public float afterimageLife = 0.7f;
        public float afterimageAlpha = 0.45f;
        public string packEnemyId = "lobo";
        public int packSize = 2;
        public int packSizeEnraged = 2;
        public float packWindup = 1.1f;
        public float packCooldown = 34f;
        public float volleyWindup = 1.1f;
        public float volleySpread = 60f;
        public float volleySpeed = 26f;
        public float volleyRange = 34f;
        public float volleyDamage = 0.55f;
        public float volleySize = 1.1f;
        public int volleyCount = 5;
        public int volleyCountEnraged = 5;
        public float howlWindup = 1.8f;
        public float howlRadius = 13f;
        public float howlSlow = 25f;
        public float howlSeconds = 2.5f;
        public float howlCooldown = 24f;

        readonly List<PlayerAgent> nearby = new List<PlayerAgent>();
        readonly List<Vector3> shards = new List<Vector3>(8);
        readonly List<Echo> echoes = new List<Echo>();
        MaterialPropertyBlock glowBlock;
        MaterialPropertyBlock echoBlock;
        bool introduced;
        bool enraged;
        float nextHowl;
        float nextSummon;
        LoboAction shownAction;
        bool hasShownAction;
        float stride;
        float seated;
        float planted;
        float gait;
        float echoTimer;
        float glowLevel = -1f;
        float wispLevel = -1f;

        float speedScale => enraged ? enragedSpeed : 1f;

        public override void OnNetworkDespawn()
        {
            ClearEchoes();
            base.OnNetworkDespawn();
        }

        protected override RavagePose ravagePose => new RavagePose((byte)LoboAction.DashWindup, (byte)LoboAction.Dash, fxImpact, 1.9f);

        protected override IEnumerator ServerBrain()
        {
            if (!introduced)
            {
                introduced = true;
                nextSummon = Time.time + 6f;
                nextHowl = Time.time + 8f;
                SetAction(LoboAction.Howl);
                Roar();
                yield return Wait(2f);
            }
            if (inPhaseTwo && !enraged)
            {
                yield return Enrage();
                yield break;
            }
            PlayerAgent prey = target;
            if (prey == null || !prey.isAlive) yield break;
            LoboAction attack = Choose(DistanceToTarget());
            switch (attack)
            {
                case LoboAction.DashWindup:
                    yield return Dash(prey, enraged ? chainWindup : dashWindup);
                    break;
                case LoboAction.VolleyWindup:
                    yield return Volley(prey);
                    break;
                case LoboAction.HowlWindup:
                    yield return Howl();
                    break;
                case LoboAction.SummonWindup:
                    yield return Pack();
                    break;
                default:
                    yield return Prowl(prey, Random.Range(1.2f, 2.4f));
                    yield break;
            }
            yield return Prowl(prey, enraged ? Random.Range(0.3f, 0.7f) : Random.Range(0.5f, 1f));
        }

        LoboAction Choose(float distance)
        {
            float dashWeight = distance >= 8f && distance <= dashMax ? 3.2f : 0.4f;
            float volleyWeight = distance >= 10f ? 2.4f : 0.5f;
            float howlWeight = Time.time >= nextHowl && CountNear(howlRadius) > 0 ? 1.6f : 0f;
            float packWeight = Time.time >= nextSummon && summonCount < 2 ? 2.2f : 0f;
            float prowlWeight = 1.2f;
            dashWeight = Fresh(moveDash, dashWeight);
            volleyWeight = Fresh(moveVolley, volleyWeight);
            howlWeight = Fresh(moveHowl, howlWeight);
            packWeight = Fresh(movePack, packWeight);
            float roll = Random.value * (dashWeight + volleyWeight + howlWeight + packWeight + prowlWeight);
            if ((roll -= dashWeight) < 0f) return LoboAction.DashWindup;
            if ((roll -= volleyWeight) < 0f) return LoboAction.VolleyWindup;
            if ((roll -= howlWeight) < 0f) return LoboAction.HowlWindup;
            if ((roll -= packWeight) < 0f) return LoboAction.SummonWindup;
            return LoboAction.Run;
        }

        IEnumerator Enrage()
        {
            Roar();
            enraged = true;
            yield return Howl();
            if (!isAlive) yield break;
            nextSummon = 0f;
            yield return Pack();
        }

        IEnumerator Dash(PlayerAgent prey, float windup)
        {
            BeginMove(moveDash);
            windup = Mathf.Max(windup, LineEscape(dashWidth));
            SetAction(LoboAction.DashWindup);
            Vector3 start = transform.position;
            Vector3 goal = TundraBossKit.Predict(prey, 0.3f, 3f);
            Vector3 aim = TundraBossKit.PlanarDirection(start, goal, forward);
            float length = Mathf.Clamp(TundraBossKit.PlanarDistance(start, goal) + dashOvershoot, dashMin, dashMax);
            Vector3 end = Keep(start + aim * length);
            aim = TundraBossKit.PlanarDirection(start, end, aim);
            float duration = Mathf.Max(0.1f, TundraBossKit.PlanarDistance(start, end) / (dashSpeed * speedScale));
            TelegraphLine(start, end + aim * 5f, dashWidth, windup, telegraphColor, duration);
            yield return Turn(aim, windup, 3f);
            if (!isAlive) yield break;
            SetAction(LoboAction.Dash);
            SnapFace(transform.position + aim);
            PlayFx(fxGhostPuff, start, 1.6f, aim);
            var struck = new List<PlayerAgent>(4);
            float elapsed = 0f;
            bool crashed = false;
            BeginCharge();
            while (isAlive && elapsed < duration)
            {
                elapsed += Time.deltaTime;
                if (!ChargeTo(Vector3.Lerp(start, end, Mathf.Clamp01(elapsed / duration)), RamDamage(0.8f)))
                {
                    crashed = true;
                    break;
                }
                Vector3 nose = transform.position + aim * 5f;
                Vector3 rump = transform.position - aim * 5f;
                TundraBossKit.CollectPlayers(transform.position, 12f, nearby);
                for (int i = 0; i < nearby.Count; i++)
                {
                    PlayerAgent player = nearby[i];
                    Vector3 feet = player.transform.position;
                    if (struck.Contains(player) || TundraBossKit.SegmentDistance(feet, rump, nose) > dashWidth * 0.5f || Mathf.Abs(feet.y - transform.position.y) > 4f) continue;
                    struck.Add(player);
                    Vector3 along = rump + aim * Mathf.Clamp(Vector3.Dot(TundraBossKit.Planar(feet - rump), aim), 0f, 10f);
                    HitPlayer(player, baseDamage * dashDamage, new Vector3(along.x, feet.y, along.z), dashPush);
                }
                yield return null;
            }
            PlayFx(fxImpact, crashed ? transform.position + aim * radius : transform.position, crashed ? 1.9f : 1.4f, aim);
            ShakePlayers(transform.position, crashed ? 45f : 30f, crashed ? 0.6f : 0.35f);
            SetAction(LoboAction.Recover);
            yield return Recover(1.9f, 1.3f);
        }

        IEnumerator Volley(PlayerAgent prey)
        {
            BeginMove(moveVolley);
            int volleys = enraged ? 2 : 1;
            float side = Random.value < 0.5f ? -1f : 1f;
            for (int v = 0; v < volleys && isAlive; v++)
            {
                SetAction(LoboAction.VolleyWindup);
                bool valid = prey != null && prey.isAlive;
                Vector3 start = transform.position;
                Vector3 aim = valid ? TundraBossKit.PlanarDirection(start, prey.transform.position, forward) : forward;
                float distance = Mathf.Clamp(valid ? TundraBossKit.PlanarDistance(start, prey.transform.position) : 20f, 10f, volleyRange);
                int count = enraged ? volleyCountEnraged : volleyCount;
                float gap = volleySpread / Mathf.Max(1, count - 1);
                aim = TundraBossKit.Rotate(aim, v * side * gap * 0.5f);
                float width = volleySize + playerRadius;
                float windup = Mathf.Max(volleyWindup, LineEscape(width));
                shards.Clear();
                for (int i = 0; i < count; i++)
                {
                    Vector3 direction = TundraBossKit.Rotate(aim, (i - (count - 1) * 0.5f) * gap);
                    shards.Add(direction);
                    TelegraphLine(start + direction * radius, start + direction * Mathf.Min(volleyRange, distance + 8f), width, windup, telegraphColor, 0.4f);
                }
                yield return Turn(aim, windup, 2.5f);
                if (!isAlive) yield break;
                SetAction(LoboAction.Volley);
                Vector3 origin = transform.TransformPoint(mouthOffset);
                for (int i = 0; i < shards.Count; i++)
                {
                    Vector3 point = Ground(start + shards[i] * distance) + Vector3.up;
                    FireVolley(new BossVolley { origin = origin, direction = point - origin, count = 1, speed = volleySpeed, damage = baseDamage * volleyDamage, color = shardColor, size = volleySize, lifetime = volleyRange * 1.6f / Mathf.Max(1f, volleySpeed), knockback = 3f, forceOrbs = true });
                }
                PlaySound(SfxId.Spit, origin, 0.8f, 1.4f);
                yield return Wait(0.35f);
            }
            SetAction(LoboAction.Recover);
            yield return Recover(1.7f, 1.2f);
        }

        IEnumerator Howl()
        {
            BeginMove(moveHowl);
            float windup = Mathf.Max(howlWindup, BodyCircleEscape(howlRadius, 0f));
            SetAction(LoboAction.HowlWindup);
            TelegraphCircle(transform.position, howlRadius, windup, telegraphColor);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAction(LoboAction.Howl);
            HowlBlast();
            yield return Recover(1.8f, 1.4f);
        }

        void HowlBlast()
        {
            Vector3 origin = transform.position;
            ShakePlayers(origin, howlRadius + 10f, 0.35f);
            PlayFx(fxHowlRing, origin, howlRadius / 10f);
            TundraBossKit.CollectPlayers(origin, howlRadius, nearby);
            for (int i = 0; i < nearby.Count; i++) TundraBossKit.Slow(nearby[i], howlSlow, howlSeconds);
            nextHowl = Time.time + howlCooldown;
        }

        IEnumerator Pack()
        {
            BeginMove(movePack);
            SetAction(LoboAction.SummonWindup);
            yield return WaitFacingTarget(packWindup, 1f);
            if (!isAlive) yield break;
            SetAction(LoboAction.Summon);
            int count = Mathf.Min(enraged ? packSizeEnraged : packSize, maxSummons - summonCount);
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < count; i++)
            {
                Vector3 direction = TundraBossKit.Rotate(Vector3.forward, start + i * 360f / Mathf.Max(1, count));
                Vector3 point = Keep(transform.position + direction * Random.Range(8f, 12f));
                PlayFx(fxGhostPuff, point, 1.2f);
                Summon(packEnemyId, point);
            }
            nextSummon = Time.time + packCooldown;
            yield return Recover(1.6f, 1.2f);
        }

        int CountNear(float range)
        {
            TundraBossKit.CollectPlayers(transform.position, range, nearby);
            return nearby.Count;
        }

        IEnumerator Prowl(PlayerAgent prey, float seconds)
        {
            SetAction(LoboAction.Run);
            float side = Random.value < 0.5f ? -1f : 1f;
            float timer = 0f;
            while (isAlive && IsValidTarget(prey) && timer < seconds)
            {
                Vector3 offset = TundraBossKit.Planar(transform.position - prey.transform.position);
                Vector3 radial = offset.sqrMagnitude > 0.01f ? offset.normalized : forward;
                Vector3 tangent = Vector3.Cross(Vector3.up, radial) * side;
                float error = Mathf.Clamp((offset.magnitude - orbitRange) / 6f, -1f, 1f);
                Vector3 desired = (tangent - radial * error).normalized;
                MoveTowards(transform.position + desired * 10f, speedScale, Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
            SetAction(LoboAction.Idle);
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

        void SetAction(LoboAction value) => SetAnimState((byte)value);

        protected override void ClientAnimate(float dt)
        {
            if (animState.Value == animDead) return;
            LoboAction current = (LoboAction)animState.Value;
            if (!hasShownAction || current != shownAction)
            {
                if (hasShownAction) OnActionStarted(current);
                shownAction = current;
                hasShownAction = true;
            }
            TickEchoes();
            UpdateGlow();
            SetWisps(current == LoboAction.Dash ? 4f : current == LoboAction.Run ? 1.6f : 1f);
            if (current == LoboAction.Dash)
            {
                echoTimer -= dt;
                if (echoTimer <= 0f)
                {
                    echoTimer = afterimageInterval;
                    SpawnEcho();
                }
            }
            Apply(Compose(current, dt), dt);
        }

        protected override void AnimateDeath(float progress)
        {
            base.AnimateDeath(progress);
            TickEchoes();
            UpdateGlow();
            SetWisps(Mathf.Max(0f, 1f - progress));
            var pose = new Stance
            {
                body = new Vector3(6f, 0f, 0f),
                head = new Vector3(24f, 0f, 14f),
                jaw = new Vector3(22f, 0f, 0f),
                tail = new Vector3(10f, 25f, 0f),
                frontLeft = new Vector3(-30f, 0f, 0f),
                frontRight = new Vector3(-40f, 0f, 0f),
                backLeft = new Vector3(30f, 0f, 0f),
                backRight = new Vector3(42f, 0f, 0f),
                lift = -1.2f * progress,
                sharpness = 4f
            };
            Apply(pose, Time.deltaTime);
        }

        Stance Compose(LoboAction current, float dt)
        {
            float speed = TundraBossKit.Planar(velocity).magnitude;
            float moving = current == LoboAction.Run || current == LoboAction.Idle ? Mathf.Clamp01(speed / Mathf.Max(0.5f, moveSpeed * 0.5f)) : 0f;
            gait = Mathf.MoveTowards(gait, moving, dt * 4f);
            int before = Mathf.FloorToInt(stride / Mathf.PI);
            float turning = TurnPace(current == LoboAction.Run || current == LoboAction.Idle, 3f, dt);
            stride += (speed + turning) / Mathf.Max(1f, strideLength) * Mathf.PI * 2f * dt;
            int after = Mathf.FloorToInt(stride / Mathf.PI);
            if (gait > 0.3f && before != after) Footstep();
            if (stride > Mathf.PI * 64f) stride -= Mathf.PI * 64f;
            float g = gait;
            float s = Mathf.Sin(stride);
            float c = Mathf.Cos(stride);
            float sLate = Mathf.Sin(stride + 0.5f);
            float cLate = Mathf.Cos(stride + 0.5f);
            float breathe = Mathf.Sin(clock * 2f);
            float swish = Mathf.Sin(clock * 3.1f);
            Vector3 look = LookAngles();
            var pose = new Stance
            {
                body = new Vector3(Mathf.Sin(stride * 2f) * 4f * g + breathe * 0.8f, 0f, 0f),
                head = new Vector3(look.x - Mathf.Sin(stride * 2f) * 5f * g, look.y, 0f),
                jaw = new Vector3(4f + breathe * 2f + (inPhaseTwo ? 6f : 0f), 0f, 0f),
                tail = new Vector3(-12f - g * 18f, swish * (18f - g * 10f), 0f),
                tailTip = new Vector3(-6f * g, swish * 14f, 0f),
                frontLeft = new Vector3(-s * 38f * g, 0f, 0f),
                frontRight = new Vector3(-sLate * 38f * g, 0f, 0f),
                backLeft = new Vector3(s * 36f * g, 0f, 0f),
                backRight = new Vector3(sLate * 36f * g, 0f, 0f),
                shinFrontLeft = new Vector3(Mathf.Max(0f, c) * 55f * g, 0f, 0f),
                shinFrontRight = new Vector3(Mathf.Max(0f, cLate) * 55f * g, 0f, 0f),
                shinBackLeft = new Vector3(-Mathf.Max(0f, -c) * 45f * g, 0f, 0f),
                shinBackRight = new Vector3(-Mathf.Max(0f, -cLate) * 45f * g, 0f, 0f),
                lift = Mathf.Abs(s) * 0.7f * g + (Mathf.Sin(clock * 1.7f) * 0.1f - 0.12f) * (1f - g),
                sharpness = 9f
            };
            switch (current)
            {
                case LoboAction.DashWindup:
                    pose.body = new Vector3(9f, 0f, Mathf.Sin(clock * 30f) * 1.2f);
                    pose.head = new Vector3(16f, look.y * 0.3f, 0f);
                    pose.jaw = new Vector3(22f, 0f, 0f);
                    pose.tail = new Vector3(-28f, 0f, 0f);
                    pose.tailTip = Vector3.zero;
                    pose.frontLeft = pose.frontRight = new Vector3(-24f, 0f, 0f);
                    pose.backLeft = pose.backRight = new Vector3(30f, 0f, 0f);
                    pose.shinFrontLeft = pose.shinFrontRight = new Vector3(30f, 0f, 0f);
                    pose.shinBackLeft = pose.shinBackRight = new Vector3(-40f, 0f, 0f);
                    pose.lift = -0.85f;
                    break;
                case LoboAction.Dash:
                    pose.body = new Vector3(2f, 0f, 0f);
                    pose.head = new Vector3(6f, 0f, 0f);
                    pose.jaw = new Vector3(28f, 0f, 0f);
                    pose.tail = new Vector3(-40f, 0f, 0f);
                    pose.tailTip = new Vector3(-10f, 0f, 0f);
                    pose.frontLeft = pose.frontRight = new Vector3(-62f, 0f, 0f);
                    pose.backLeft = pose.backRight = new Vector3(62f, 0f, 0f);
                    pose.shinFrontLeft = pose.shinFrontRight = new Vector3(8f, 0f, 0f);
                    pose.shinBackLeft = pose.shinBackRight = new Vector3(-6f, 0f, 0f);
                    pose.lift = -0.3f;
                    pose.sharpness = 20f;
                    break;
                case LoboAction.HowlWindup:
                case LoboAction.SummonWindup:
                    pose = Sitting(pose, swish, false);
                    break;
                case LoboAction.Howl:
                case LoboAction.Summon:
                    pose = Sitting(pose, swish, true);
                    break;
                case LoboAction.VolleyWindup:
                    pose.body = new Vector3(8f, 0f, 0f);
                    pose.head = new Vector3(18f, look.y * 0.5f, 0f);
                    pose.jaw = new Vector3(16f + Mathf.Sin(clock * 25f) * 3f, 0f, 0f);
                    pose.frontLeft = new Vector3(-16f, 0f, -6f);
                    pose.frontRight = new Vector3(-16f, 0f, 6f);
                    pose.backLeft = pose.backRight = new Vector3(14f, 0f, 0f);
                    pose.shinFrontLeft = pose.shinFrontRight = new Vector3(20f, 0f, 0f);
                    pose.shinBackLeft = pose.shinBackRight = new Vector3(-24f, 0f, 0f);
                    pose.lift = -0.8f;
                    break;
                case LoboAction.Volley:
                    pose.body = new Vector3(-6f, 0f, 0f);
                    pose.head = new Vector3(-4f, look.y * 0.5f, 0f);
                    pose.jaw = new Vector3(42f, 0f, 0f);
                    pose.frontLeft = pose.frontRight = new Vector3(-8f, 0f, 0f);
                    pose.lift = -0.15f;
                    pose.sharpness = 18f;
                    break;
            }
            float roaring = current == LoboAction.Howl || current == LoboAction.Summon ? 0f : roarBlend;
            if (roaring > 0.01f) pose = Mix(pose, Sitting(pose, swish, true), roaring);
            return pose;
        }

        static Stance Sitting(Stance pose, float swish, bool howling)
        {
            pose.body = new Vector3(-26f, 0f, 0f);
            pose.head = new Vector3(howling ? -48f : -20f, 0f, howling ? swish * 3f : 0f);
            pose.jaw = new Vector3(howling ? 34f : 8f, 0f, 0f);
            pose.tail = new Vector3(10f, swish * 10f, 0f);
            pose.tailTip = new Vector3(8f, swish * 10f, 0f);
            pose.frontLeft = pose.frontRight = new Vector3(26f, 0f, 0f);
            pose.backLeft = pose.backRight = new Vector3(-34f, 0f, 0f);
            pose.shinFrontLeft = pose.shinFrontRight = Vector3.zero;
            pose.shinBackLeft = pose.shinBackRight = new Vector3(70f, 0f, 0f);
            pose.lift = -0.9f;
            pose.sharpness = 9f;
            return pose;
        }

        static Stance Mix(Stance a, Stance b, float t)
        {
            return new Stance
            {
                body = Vector3.Lerp(a.body, b.body, t),
                head = Vector3.Lerp(a.head, b.head, t),
                jaw = Vector3.Lerp(a.jaw, b.jaw, t),
                tail = Vector3.Lerp(a.tail, b.tail, t),
                tailTip = Vector3.Lerp(a.tailTip, b.tailTip, t),
                frontLeft = Vector3.Lerp(a.frontLeft, b.frontLeft, t),
                frontRight = Vector3.Lerp(a.frontRight, b.frontRight, t),
                backLeft = Vector3.Lerp(a.backLeft, b.backLeft, t),
                backRight = Vector3.Lerp(a.backRight, b.backRight, t),
                shinFrontLeft = Vector3.Lerp(a.shinFrontLeft, b.shinFrontLeft, t),
                shinFrontRight = Vector3.Lerp(a.shinFrontRight, b.shinFrontRight, t),
                shinBackLeft = Vector3.Lerp(a.shinBackLeft, b.shinBackLeft, t),
                shinBackRight = Vector3.Lerp(a.shinBackRight, b.shinBackRight, t),
                lift = Mathf.Lerp(a.lift, b.lift, t),
                sharpness = Mathf.Lerp(a.sharpness, b.sharpness, t)
            };
        }

        void Apply(Stance pose, float dt)
        {
            float blend = TundraBossKit.Blend(pose.sharpness, dt);
            TundraBossKit.Pose(body, pose.body, blend);
            TundraBossKit.Pose(head, pose.head, blend);
            TundraBossKit.Pose(jaw, pose.jaw, blend);
            TundraBossKit.Pose(tail, pose.tail, blend);
            TundraBossKit.Pose(tailTip, pose.tailTip, blend);
            TundraBossKit.Pose(legFrontLeft, pose.frontLeft, blend);
            TundraBossKit.Pose(legFrontRight, pose.frontRight, blend);
            TundraBossKit.Pose(legBackLeft, pose.backLeft, blend);
            TundraBossKit.Pose(legBackRight, pose.backRight, blend);
            TundraBossKit.Pose(shinFrontLeft, pose.shinFrontLeft, blend);
            TundraBossKit.Pose(shinFrontRight, pose.shinFrontRight, blend);
            TundraBossKit.Pose(shinBackLeft, pose.shinBackLeft, blend);
            TundraBossKit.Pose(shinBackRight, pose.shinBackRight, blend);
            if (visual == null) return;
            visual.localPosition = Vector3.Lerp(visual.localPosition, new Vector3(0f, pose.lift, 0f), blend);
            visual.localRotation = Quaternion.Slerp(visual.localRotation, Quaternion.Euler(Climb() * gait, 0f, 0f), blend);
            bool sitting = shownAction == LoboAction.HowlWindup || shownAction == LoboAction.Howl || shownAction == LoboAction.SummonWindup || shownAction == LoboAction.Summon || roarBlend > 0.35f;
            seated = Mathf.MoveTowards(seated, sitting ? 1f : 0f, dt * 6f);
            planted = Mathf.MoveTowards(planted, isAlive && shownAction != LoboAction.Dash ? 1f - gait : 0f, dt * 6f);
            if (planted < 0.001f) return;
            float back = Mathf.Lerp(1f, -1f, seated);
            Plant(0, legFrontLeft, shinFrontLeft, frontShin, -1f);
            Plant(1, legFrontRight, shinFrontRight, frontShin, -1f);
            Plant(2, legBackLeft, shinBackLeft, backShin, back);
            Plant(3, legBackRight, shinBackRight, backShin, back);
        }

        float Climb()
        {
            if (gait < 0.01f || isAirborne || !isAlive || !standingOnTerrain) return 0f;
            Vector3 reach = transform.forward * 3.5f;
            float rise = GroundHeight(transform.position + reach) - GroundHeight(transform.position - reach);
            return Mathf.Clamp(-Mathf.Atan2(rise, 7f) * Mathf.Rad2Deg, -28f, 28f);
        }

        void Plant(int index, Transform leg, Transform shin, float shinLength, float bend)
        {
            if (leg == null || shin == null || body == null) return;
            Vector3 link = shin.localPosition;
            float step = Mathf.Max(0f, (index == 0 || index == 3 ? 1f : -1f) * Mathf.Cos(stride)) * turnStep * 0.45f;
            float hip = visual.InverseTransformPoint(leg.position).y + (visual.localPosition.y - FootSlope(index, shin.position) - step) / visual.localScale.y;
            float rest = Mathf.Atan2(link.z, -link.y) * Mathf.Rad2Deg;
            float reach = Mathf.Sqrt(link.y * link.y + link.z * link.z);
            float angle = rest + bend * Mathf.Acos(Mathf.Clamp((hip - shinLength) / reach, -1f, 1f)) * Mathf.Rad2Deg;
            float pitch = Mathf.DeltaAngle(0f, body.localEulerAngles.x);
            leg.localRotation = Quaternion.Slerp(leg.localRotation, Quaternion.Euler(angle - pitch, 0f, 0f), planted);
            shin.localRotation = Quaternion.Slerp(shin.localRotation, Quaternion.Euler(-angle, 0f, 0f), planted);
        }

        Vector3 LookAngles()
        {
            PlayerAgent focus = target;
            if (head == null || focus == null) return Vector3.zero;
            Vector3 local = transform.InverseTransformDirection(focus.transform.position + Vector3.up - head.position);
            float yaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -45f, 45f);
            float pitch = Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -20f, 30f);
            return new Vector3(pitch, yaw, 0f);
        }

        void OnActionStarted(LoboAction current)
        {
            Vector3 mouth = transform.TransformPoint(mouthOffset);
            switch (current)
            {
                case LoboAction.DashWindup:
                    TundraBossKit.Sound(SfxId.EnemyGrowl, mouth, 1f, 0.55f);
                    break;
                case LoboAction.Dash:
                    TundraBossKit.Sound(SfxId.Whoosh, transform.position, 1f, 0.6f);
                    echoTimer = 0f;
                    break;
                case LoboAction.HowlWindup:
                case LoboAction.SummonWindup:
                    TundraBossKit.Sound(SfxId.EnemyGrowl, mouth, 0.8f, 0.7f);
                    break;
                case LoboAction.Howl:
                case LoboAction.Summon:
                    TundraBossKit.Sound(SfxId.WolfHowl, mouth, 1f, 0.55f);
                    TundraBossKit.Sound(SfxId.WolfHowl, mouth, 0.6f, 0.42f);
                    break;
                case LoboAction.VolleyWindup:
                    TundraBossKit.Sound(SfxId.EnemyGrowl, mouth, 0.9f, 0.8f);
                    TundraBossKit.Sound(SfxId.IceCrack, mouth, 0.6f, 1.3f);
                    break;
                case LoboAction.Volley:
                    TundraBossKit.Sound(SfxId.Spit, mouth, 1f, 0.6f);
                    break;
            }
        }

        void Footstep()
        {
            Vector3 point = Ground(transform.position + forward * 2f);
            if (fx != null && fx.Length > fxStep) BossFx.Spawn(fx[fxStep], point, Quaternion.identity, 1.1f);
            TundraBossKit.Sound(SfxId.Footstep, point, 0.6f, 0.45f);
            BossFx.Shake(point, 20f, 0.05f);
        }

        void SetWisps(float level)
        {
            if (wisps == null || Mathf.Abs(level - wispLevel) < 0.01f) return;
            wispLevel = level;
            ParticleSystem.EmissionModule emission = wisps.emission;
            emission.rateOverTimeMultiplier = 5f * level;
        }

        void UpdateGlow()
        {
            if (glowRenderers == null || glowRenderers.Length == 0) return;
            float flicker = Mathf.PerlinNoise(clock * 2.3f, 0.37f);
            float level = !isAlive ? Mathf.Lerp(1.2f, 0f, deathProgress) : inPhaseTwo ? 2.2f + flicker * 1.6f : 1.4f + flicker * 0.6f;
            if (Mathf.Abs(level - glowLevel) < 0.03f) return;
            glowLevel = level;
            if (glowBlock == null) glowBlock = new MaterialPropertyBlock();
            TundraBossKit.Glow(glowRenderers, glowBlock, new Color(level, level, level, 1f));
        }

        void SpawnEcho()
        {
            Transform source = visual != null ? visual : transform;
            GameObject echo = BossFx.Spawn(afterimagePrefab, source.position, source.rotation, 1f);
            if (echo == null) return;
            echo.transform.localScale = source.lossyScale;
            echoes.Add(new Echo { transform = echo.transform, renderer = echo.GetComponentInChildren<Renderer>(), start = Time.time });
        }

        void TickEchoes()
        {
            if (echoes.Count == 0) return;
            if (echoBlock == null) echoBlock = new MaterialPropertyBlock();
            float now = Time.time;
            for (int i = echoes.Count - 1; i >= 0; i--)
            {
                Echo echo = echoes[i];
                if (echo.transform == null || !echo.transform.gameObject.activeInHierarchy)
                {
                    echoes.RemoveAt(i);
                    continue;
                }
                float k = (now - echo.start) / Mathf.Max(0.05f, afterimageLife);
                if (k >= 1f)
                {
                    Pools.Despawn(echo.transform.gameObject);
                    echoes.RemoveAt(i);
                    continue;
                }
                TundraBossKit.Tint(echo.renderer, echoBlock, new Color(ghostColor.r, ghostColor.g, ghostColor.b, afterimageAlpha * (1f - k) * (1f - k)));
                echo.transform.position += Vector3.up * Time.deltaTime * 0.8f;
            }
        }

        void ClearEchoes()
        {
            for (int i = 0; i < echoes.Count; i++)
            {
                if (echoes[i].transform != null) Pools.Despawn(echoes[i].transform.gameObject);
            }
            echoes.Clear();
        }
    }
}
