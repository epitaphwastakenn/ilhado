using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum GolemAction : byte
    {
        Idle,
        Walk,
        PillarWindup,
        Pillar,
        BeamWindup,
        Beam,
        StompRightWindup,
        StompRight,
        StompLeftWindup,
        StompLeft,
        ShieldWindup,
        Shield,
        Stagger,
        Recover
    }

    public class GolemGelo : BossBase
    {
        struct Stance
        {
            public Vector3 hips;
            public Vector3 torso;
            public Vector3 head;
            public Vector3 armLeft;
            public Vector3 armRight;
            public Vector3 forearmLeft;
            public Vector3 forearmRight;
            public Vector3 legLeft;
            public Vector3 legRight;
            public float lift;
            public float sharpness;
        }

        const int fxStomp = 0;
        const int fxPillar = 1;
        const int fxShatter = 2;
        const int fxStep = 3;
        const string movePillars = "pilares";
        const string moveBeam = "raio";
        const string moveStomp = "pisada";
        const float ankleHeight = 0.4f;
        const float legRaise = 0.7f;

        public Transform hips;
        public Transform torso;
        public Transform head;
        public Transform armLeft;
        public Transform armRight;
        public Transform forearmLeft;
        public Transform forearmRight;
        public Transform legLeft;
        public Transform legRight;
        public Transform footLeft;
        public Transform footRight;
        public Transform emitter;
        public Transform core;
        public Transform beam;
        public Transform beamGround;
        public ParticleSystem beamSpray;
        public Transform shield;
        public Renderer shieldRenderer;
        public Renderer[] glowRenderers = new Renderer[0];
        public GameObject crystalPrefab;
        public Color pillarColor = new Color(1f, 0.55f, 0.15f, 1f);
        public Color shieldColor = new Color(0.55f, 0.92f, 1f, 0.28f);
        public Vector3 coreOffset = new Vector3(0f, 11.4f, 3.2f);
        public float enragedSpeed = 1.2f;
        public float strideLength = 7f;
        public float pillarWindup = 1.45f;
        public float pillarRadius = 3.2f;
        public float pillarGap = 0.85f;
        public float pillarDamage = 0.7f;
        public float pillarLaunch = 9f;
        public int pillarChain = 3;
        public int pillarChainEnraged = 4;
        public int pillarTargetsEnraged = 4;
        public float beamWindup = 2f;
        public float beamRange = 34f;
        public float beamStart = 5f;
        public float beamWidth = 1.6f;
        public float beamSweep = 100f;
        public float beamSweepEnraged = 140f;
        public float beamTime = 3.4f;
        public float beamTick = 0.05f;
        public float beamDamage = 0.8f;
        public float beamSlow = 25f;
        public float beamHeight = 0.9f;
        public float stompWindup = 1.6f;
        public float stompReach = 3.5f;
        public float stompSide = 2.7f;
        public float stompRadius = 7.5f;
        public float stompDamage = 1.05f;
        public float shockwaveRadius = 26f;
        public float shockwaveSpeed = 10.5f;
        public float shockwaveDamage = 0.45f;
        public int crystalCount = 3;
        public float crystalDistance = 17f;
        public float crystalHealthFraction = 0.05f;
        public float shieldSize = 13f;
        public float staggerTime = 3f;
        public float shieldTimeout = 45f;

        readonly List<PlayerAgent> nearby = new List<PlayerAgent>();
        readonly List<PlayerAgent> marked = new List<PlayerAgent>();
        readonly List<GolemCrystal> crystals = new List<GolemCrystal>();
        MaterialPropertyBlock glowBlock;
        MaterialPropertyBlock shieldBlock;
        bool introduced;
        bool enraged;
        bool staggerPending;
        float shieldUntil;
        GolemAction shownAction;
        bool hasShownAction;
        float actionClock;
        float stride;
        float gait;
        float glowLevel = -1f;
        float shieldScale;
        bool wasShielded;
        bool spraying;

        public Vector3 coreWorld => core != null ? core.position : transform.TransformPoint(coreOffset);
        float speedScale => enraged ? enragedSpeed : 1f;

        protected override void OnBossSpawned()
        {
            if (beam != null) beam.gameObject.SetActive(false);
            if (beamGround != null) beamGround.gameObject.SetActive(false);
            if (shield != null) shield.gameObject.SetActive(false);
        }

        protected override void OnDied(string killerName)
        {
            crystals.Clear();
        }

        protected override void OnBrainFault()
        {
            PruneCrystals();
            if (crystals.Count == 0 && invulnerable.Value) invulnerable.Value = false;
        }

        public void ServerCrystalBroken(GolemCrystal crystal)
        {
            if (!IsServer || !IsSpawned) return;
            crystals.Remove(crystal);
            if (crystal != null) PlayFx(fxShatter, crystal.transform.position + Vector3.up * 2f, 1.6f);
            PruneCrystals();
            if (crystals.Count > 0 || !invulnerable.Value || !isAlive) return;
            invulnerable.Value = false;
            staggerPending = true;
            PlayFx(fxShatter, coreWorld, 3.5f);
            PlaySharedFx(BossSharedFx.Shield, coreWorld, 3f);
            ShakePlayers(transform.position, 60f, 0.6f);
        }

        protected override RavagePose ravagePose => new RavagePose((byte)GolemAction.StompRightWindup, (byte)GolemAction.StompRight, fxStomp);

        protected override void OnMarchStart()
        {
            if (invulnerable.Value) ShatterShield();
        }

        protected override IEnumerator ServerBrain()
        {
            if (!introduced)
            {
                introduced = true;
                SetAction(GolemAction.Shield);
                Roar();
                yield return Wait(2f);
            }
            if (invulnerable.Value && Time.time >= shieldUntil) ShatterShield();
            if (staggerPending)
            {
                yield return Stagger();
                yield break;
            }
            if (inPhaseTwo && !enraged)
            {
                yield return Enrage();
                yield break;
            }
            PlayerAgent prey = target;
            if (prey == null || !prey.isAlive) yield break;
            GolemAction attack = Choose(DistanceToTarget());
            switch (attack)
            {
                case GolemAction.PillarWindup:
                    yield return Pillars(prey);
                    break;
                case GolemAction.BeamWindup:
                    yield return Beam(prey);
                    break;
                case GolemAction.StompRightWindup:
                    yield return Stomp(prey);
                    break;
                default:
                    yield return Pursue(prey, 14f, 3f);
                    yield break;
            }
            SetAction(GolemAction.Idle);
            yield return WaitFacingTarget(enraged ? Random.Range(0.1f, 0.3f) : Random.Range(0.3f, 0.6f), 0.7f);
        }

        GolemAction Choose(float distance)
        {
            float pillarWeight = distance >= 10f ? 3f : 1.2f;
            float beamWeight = distance >= 8f && distance <= beamRange - 4f ? 2.6f : 0f;
            float stompWeight = distance <= 16f ? 3.6f : distance <= 24f ? 0.8f : 0f;
            float walkWeight = distance > 30f ? 1.6f : 0f;
            pillarWeight = Fresh(movePillars, pillarWeight);
            beamWeight = Fresh(moveBeam, beamWeight);
            stompWeight = Fresh(moveStomp, stompWeight);
            float roll = Random.value * (pillarWeight + beamWeight + stompWeight + walkWeight);
            if ((roll -= pillarWeight) < 0f) return GolemAction.PillarWindup;
            if ((roll -= beamWeight) < 0f) return GolemAction.BeamWindup;
            if ((roll -= stompWeight) < 0f) return GolemAction.StompRightWindup;
            return GolemAction.Walk;
        }

        IEnumerator Enrage()
        {
            Roar();
            enraged = true;
            SetAction(GolemAction.ShieldWindup);
            yield return Wait(1.2f);
            if (!isAlive) yield break;
            SetAction(GolemAction.Shield);
            ShakePlayers(transform.position, 70f, 0.7f);
            RaiseCrystals();
            yield return Wait(1.8f);
        }

        void RaiseCrystals()
        {
            PruneCrystals();
            if (crystalPrefab == null) return;
            float start = Random.Range(0f, 360f);
            float health = Mathf.Max(60f, maxHealthValue.Value * crystalHealthFraction);
            for (int i = 0; i < crystalCount; i++)
            {
                Vector3 direction = TundraBossKit.Rotate(Vector3.forward, start + i * 360f / Mathf.Max(1, crystalCount));
                NetworkObject spawned = Summon(crystalPrefab, Keep(transform.position + direction * crystalDistance));
                GolemCrystal crystal = spawned != null ? spawned.GetComponent<GolemCrystal>() : null;
                if (crystal == null) continue;
                crystal.ServerSetup(this, health);
                crystals.Add(crystal);
            }
            if (crystals.Count == 0) return;
            invulnerable.Value = true;
            shieldUntil = Time.time + shieldTimeout;
        }

        void ShatterShield()
        {
            for (int i = 0; i < crystals.Count; i++)
            {
                GolemCrystal crystal = crystals[i];
                if (crystal == null || !crystal.IsSpawned) continue;
                PlayFx(fxShatter, crystal.transform.position + Vector3.up * 2f, 1.6f);
                crystal.NetworkObject.Despawn(true);
            }
            crystals.Clear();
            invulnerable.Value = false;
            staggerPending = true;
            PlayFx(fxShatter, coreWorld, 3.5f);
        }

        void PruneCrystals()
        {
            for (int i = crystals.Count - 1; i >= 0; i--)
            {
                GolemCrystal crystal = crystals[i];
                if (crystal == null || !crystal.IsSpawned || !crystal.isAlive) crystals.RemoveAt(i);
            }
        }

        IEnumerator Stagger()
        {
            staggerPending = false;
            SetAction(GolemAction.Stagger);
            yield return Recover(staggerTime, staggerTime);
            SetAction(GolemAction.Recover);
            yield return Wait(0.6f);
        }

        IEnumerator Pillars(PlayerAgent prey)
        {
            BeginMove(movePillars);
            SetAction(GolemAction.PillarWindup);
            marked.Clear();
            marked.Add(prey);
            if (enraged)
            {
                CollectTargets(nearby);
                for (int i = 0; i < nearby.Count && marked.Count < pillarTargetsEnraged; i++)
                {
                    if (!marked.Contains(nearby[i])) marked.Add(nearby[i]);
                }
            }
            yield return WaitFacingTarget(0.55f, 1.2f);
            if (!isAlive) yield break;
            SetAction(GolemAction.Pillar);
            Vector3 fist = Ground(transform.position + forward * 7f + transform.right * 3f);
            PlayFx(fxStomp, fist, 1.4f);
            ShakePlayers(fist, 40f, 0.4f);
            int chain = enraged ? pillarChainEnraged : pillarChain;
            for (int i = 0; i < marked.Count; i++) StartCoroutine(PillarChain(marked[i], chain));
            yield return Wait(pillarWindup + (chain - 1) * pillarGap - 0.6f);
            SetAction(GolemAction.Recover);
            yield return Recover(1.9f, 1.4f);
        }

        IEnumerator PillarChain(PlayerAgent player, int count)
        {
            for (int i = 0; i < count && isAlive; i++)
            {
                if (!IsValidTarget(player)) yield break;
                Vector3 point = Keep(player.transform.position);
                float windup = Mathf.Max(pillarWindup, CircleEscape(pillarRadius));
                TelegraphCircle(point, pillarRadius, windup, pillarColor);
                StartCoroutine(PillarStrike(point, windup));
                yield return new WaitForSeconds(pillarGap);
            }
        }

        IEnumerator PillarStrike(Vector3 point, float windup)
        {
            yield return new WaitForSeconds(windup);
            if (!IsSpawned || !isAlive) yield break;
            PlayFx(fxPillar, point, 1f);
            DamageCircle(point, pillarRadius, baseDamage * pillarDamage, true, pillarLaunch);
        }

        IEnumerator Beam(PlayerAgent prey)
        {
            BeginMove(moveBeam);
            SetAction(GolemAction.BeamWindup);
            Vector3 aim = TundraBossKit.PlanarDirection(transform.position, prey.transform.position, forward);
            float sweep = enraged ? beamSweepEnraged : beamSweep;
            float side = Random.value < 0.5f ? -1f : 1f;
            float duration = enraged ? beamTime * 1.3f : beamTime;
            Vector3 first = TundraBossKit.Rotate(aim, -side * sweep * 0.5f);
            TelegraphCone(transform.position, aim, sweep + 8f, beamRange, beamWindup, pillarColor, duration);
            TelegraphLine(transform.position + first * beamStart, transform.position + first * beamRange, beamWidth, beamWindup);
            yield return Turn(first, beamWindup, 2.5f);
            if (!isAlive) yield break;
            SetAction(GolemAction.Beam);
            float baseYaw = Quaternion.LookRotation(aim).eulerAngles.y;
            float elapsed = 0f;
            float tick = 0f;
            while (isAlive && elapsed < duration)
            {
                float dt = Time.deltaTime;
                elapsed += dt;
                float k = Mathf.Clamp01(elapsed / duration);
                TurnTo(Quaternion.Euler(0f, baseYaw + side * Mathf.Lerp(-sweep * 0.5f, sweep * 0.5f, k), 0f));
                tick -= dt;
                if (tick <= 0f)
                {
                    tick = beamTick;
                    Vector3 from = Ground(transform.position + forward * beamStart);
                    Vector3 to = Ground(transform.position + forward * beamRange);
                    DamageLine(from, to, beamWidth, baseDamage * beamDamage, false, 0f);
                    Freeze(from, to);
                }
                yield return null;
            }
            SetAction(GolemAction.Recover);
            yield return Recover(2f, 1.5f);
        }

        void Freeze(Vector3 from, Vector3 to)
        {
            TundraBossKit.CollectPlayers(transform.position, beamRange + 2f, nearby);
            for (int i = 0; i < nearby.Count; i++)
            {
                if (TundraBossKit.SegmentDistance(nearby[i].transform.position, from, to) <= beamWidth * 0.5f + 0.4f && !IsAirborne(nearby[i])) TundraBossKit.Slow(nearby[i], beamSlow, 1.2f);
            }
        }

        IEnumerator Stomp(PlayerAgent prey)
        {
            BeginMove(moveStomp);
            bool right = currentStreak % 2 == 1;
            SetAction(right ? GolemAction.StompRightWindup : GolemAction.StompLeftWindup);
            if (prey != null && prey.isAlive) yield return Turn(prey.transform.position - transform.position, 0.3f, 2f);
            Vector3 sideways = Vector3.Cross(Vector3.up, forward) * (right ? 1f : -1f);
            Vector3 impact = Keep(transform.position + forward * stompReach + sideways * stompSide);
            float windup = Mathf.Max(stompWindup, BodyCircleEscape(stompRadius, TundraBossKit.PlanarDistance(impact, transform.position)));
            TelegraphCircle(impact, stompRadius, windup);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAction(right ? GolemAction.StompRight : GolemAction.StompLeft);
            DamageCircle(impact, stompRadius, baseDamage * stompDamage, true, 9f);
            Shockwave(impact, shockwaveRadius, shockwaveSpeed, baseDamage * shockwaveDamage);
            ShakePlayers(impact, 60f, 0.8f);
            PlayFx(fxStomp, impact, 2.4f);
            yield return Wait(0.6f);
            SetAction(GolemAction.Recover);
            yield return Recover(2f, 1.4f);
        }

        IEnumerator Pursue(PlayerAgent prey, float range, float maxTime)
        {
            SetAction(GolemAction.Walk);
            float timer = 0f;
            while (isAlive && timer < maxTime && prey != null && prey.isAlive && target == prey && !staggerPending)
            {
                Vector3 goal = prey.transform.position;
                if (TundraBossKit.PlanarDistance(transform.position, goal) <= range) break;
                MoveTowards(goal, speedScale, Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
            SetAction(GolemAction.Idle);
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

        void SetAction(GolemAction value) => SetAnimState((byte)value);

        protected override void ClientAnimate(float dt)
        {
            if (animState.Value == animDead) return;
            GolemAction current = (GolemAction)animState.Value;
            if (!hasShownAction || current != shownAction)
            {
                if (hasShownAction) OnActionStarted(current);
                shownAction = current;
                hasShownAction = true;
                actionClock = 0f;
            }
            actionClock += dt;
            UpdateGlow(current);
            UpdateShield(dt);
            ShowBeam(current == GolemAction.Beam || current == GolemAction.BeamWindup, current == GolemAction.Beam ? 1f : 0.12f);
            Apply(Compose(current, dt), dt);
        }

        protected override void AnimateDeath(float progress)
        {
            base.AnimateDeath(progress);
            float dt = Time.deltaTime;
            UpdateGlow(GolemAction.Idle);
            UpdateShield(dt);
            ShowBeam(false, 0f);
            var pose = new Stance
            {
                torso = new Vector3(30f, 0f, 6f),
                head = new Vector3(30f, 0f, 0f),
                armLeft = new Vector3(-75f, 0f, -20f),
                armRight = new Vector3(-75f, 0f, 20f),
                forearmLeft = new Vector3(-10f, 0f, 0f),
                forearmRight = new Vector3(-10f, 0f, 0f),
                legLeft = new Vector3(-60f, 0f, 0f),
                legRight = new Vector3(-60f, 0f, 0f),
                lift = -3f * Mathf.Clamp01(progress * 2f),
                sharpness = 3f
            };
            Apply(pose, dt);
        }

        Stance Compose(GolemAction current, float dt)
        {
            float speed = TundraBossKit.Planar(velocity).magnitude;
            float moving = current == GolemAction.Walk || current == GolemAction.Idle ? Mathf.Clamp01(speed / Mathf.Max(0.3f, moveSpeed * 0.6f)) : 0f;
            gait = Mathf.MoveTowards(gait, moving, dt * 2.5f);
            int before = Mathf.FloorToInt(stride / Mathf.PI + 0.5f);
            float turning = TurnPace(current == GolemAction.Walk || current == GolemAction.Idle, 2.75f, dt);
            stride += (speed + turning) / Mathf.Max(1f, strideLength) * Mathf.PI * dt;
            int after = Mathf.FloorToInt(stride / Mathf.PI + 0.5f);
            if (Mathf.Max(gait, turnStep) > 0.2f && before != after) Footstep((after & 1) == 0 ? footRight : footLeft);
            if (stride > Mathf.PI * 64f) stride -= Mathf.PI * 64f;
            StepFeet(stride, out float stepLeft, out float stepRight);
            float s = Mathf.Sin(stride) * gait;
            float c = Mathf.Abs(Mathf.Cos(stride)) * gait;
            float hum = Mathf.Sin(clock * 0.9f);
            float tremble = Mathf.Sin(clock * 37f);
            Vector3 look = LookAngles();
            var pose = new Stance
            {
                hips = new Vector3(0f, s * 6f, -s),
                torso = new Vector3(4f + hum + gait * 3f, -s * 5f, s * 4f),
                head = new Vector3(look.x, look.y, 0f),
                armLeft = new Vector3(s * 14f - 4f, 0f, -6f - c * 2f),
                armRight = new Vector3(-s * 14f - 4f, 0f, 6f + c * 2f),
                forearmLeft = new Vector3(-14f, 0f, 0f),
                forearmRight = new Vector3(-14f, 0f, 0f),
                legLeft = new Vector3(-stepLeft * 24f * gait, 0f, 0f),
                legRight = new Vector3(-stepRight * 24f * gait, 0f, 0f),
                sharpness = 6f
            };
            switch (current)
            {
                case GolemAction.PillarWindup:
                    pose.torso = new Vector3(-10f, 24f, 0f);
                    pose.head = new Vector3(-6f, -14f, 0f);
                    pose.armRight = new Vector3(-165f, 0f, 14f);
                    pose.forearmRight = new Vector3(-30f, 0f, 0f);
                    pose.armLeft = new Vector3(-30f, 0f, -20f);
                    pose.lift = 0.4f;
                    break;
                case GolemAction.Pillar:
                    pose.hips = new Vector3(12f, -8f, 0f);
                    pose.torso = new Vector3(40f, -10f, 0f);
                    pose.head = new Vector3(4f, 10f, 0f);
                    pose.armRight = new Vector3(-55f, 0f, 4f);
                    pose.forearmRight = new Vector3(-6f, 0f, 0f);
                    pose.armLeft = new Vector3(10f, 0f, -24f);
                    pose.legLeft = new Vector3(-22f, 0f, 0f);
                    pose.legRight = new Vector3(-4f, 0f, 0f);
                    pose.lift = -1.6f;
                    pose.sharpness = 20f;
                    break;
                case GolemAction.BeamWindup:
                case GolemAction.Beam:
                    bool firing = current == GolemAction.Beam;
                    pose.torso = new Vector3(20f, firing ? tremble * 1.5f : 8f, 0f);
                    pose.head = new Vector3(14f, 0f, 0f);
                    pose.armRight = new Vector3(-52f, 0f, 8f + (firing ? tremble * 1.5f : 0f));
                    pose.forearmRight = new Vector3(-8f, 0f, 0f);
                    pose.armLeft = new Vector3(12f, 0f, -30f);
                    pose.forearmLeft = new Vector3(-30f, 0f, 0f);
                    pose.legLeft = new Vector3(-18f, 0f, 0f);
                    pose.legRight = new Vector3(14f, 0f, 0f);
                    pose.lift = -1.4f;
                    pose.sharpness = 9f;
                    break;
                case GolemAction.StompRightWindup:
                case GolemAction.StompLeftWindup:
                    float sign = current == GolemAction.StompRightWindup ? 1f : -1f;
                    pose.torso = new Vector3(-8f, 0f, sign * 7f);
                    pose.head = new Vector3(-6f, 0f, 0f);
                    pose.armLeft = new Vector3(-30f, 0f, -40f);
                    pose.armRight = new Vector3(-30f, 0f, 40f);
                    if (sign > 0f) pose.legRight = new Vector3(-58f, 0f, 6f);
                    else pose.legLeft = new Vector3(-58f, 0f, -6f);
                    pose.lift = 0.6f;
                    break;
                case GolemAction.StompRight:
                case GolemAction.StompLeft:
                    pose.torso = new Vector3(14f, 0f, 0f);
                    pose.head = new Vector3(8f, 0f, 0f);
                    pose.armLeft = new Vector3(-20f, 0f, -26f);
                    pose.armRight = new Vector3(-20f, 0f, 26f);
                    pose.legLeft = pose.legRight = new Vector3(-4f, 0f, 0f);
                    pose.lift = -1f;
                    pose.sharpness = 22f;
                    break;
                case GolemAction.ShieldWindup:
                    pose.torso = new Vector3(10f, 0f, 0f);
                    pose.head = new Vector3(12f, 0f, 0f);
                    pose.armLeft = new Vector3(-40f, 0f, -12f);
                    pose.armRight = new Vector3(-40f, 0f, 12f);
                    pose.forearmLeft = pose.forearmRight = new Vector3(-70f, 0f, 0f);
                    pose.lift = -0.8f;
                    break;
                case GolemAction.Shield:
                    pose = Raised(pose, tremble);
                    break;
                case GolemAction.Stagger:
                    pose.torso = new Vector3(38f, 0f, Mathf.Sin(clock * 2f) * 4f);
                    pose.head = new Vector3(22f, 0f, 8f);
                    pose.armLeft = new Vector3(-58f, 0f, -12f);
                    pose.armRight = new Vector3(-58f, 0f, 12f);
                    pose.forearmLeft = pose.forearmRight = new Vector3(-10f, 0f, 0f);
                    pose.legLeft = new Vector3(-40f, 0f, 0f);
                    pose.legRight = new Vector3(30f, 0f, 0f);
                    pose.lift = -3f;
                    pose.sharpness = 5f;
                    break;
            }
            float roaring = current == GolemAction.Shield ? 0f : roarBlend;
            if (roaring > 0.01f) pose = Mix(pose, Raised(pose, tremble), roaring);
            return pose;
        }

        static Stance Raised(Stance pose, float tremble)
        {
            pose.torso = new Vector3(-14f, 0f, tremble * 0.8f);
            pose.head = new Vector3(-24f, 0f, 0f);
            pose.armLeft = new Vector3(-150f, 0f, -34f);
            pose.armRight = new Vector3(-150f, 0f, 34f);
            pose.forearmLeft = pose.forearmRight = new Vector3(-20f, 0f, 0f);
            pose.lift = 0.5f;
            pose.sharpness = 10f;
            return pose;
        }

        static Stance Mix(Stance a, Stance b, float t)
        {
            return new Stance
            {
                hips = Vector3.Lerp(a.hips, b.hips, t),
                torso = Vector3.Lerp(a.torso, b.torso, t),
                head = Vector3.Lerp(a.head, b.head, t),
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
            float yaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -35f, 35f);
            float pitch = Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -10f, 30f);
            return new Vector3(pitch, yaw, 0f);
        }

        void OnActionStarted(GolemAction current)
        {
            Vector3 chest = coreWorld;
            switch (current)
            {
                case GolemAction.PillarWindup:
                    TundraBossKit.Sound(SfxId.IceCrack, chest, 0.8f, 0.5f);
                    break;
                case GolemAction.Pillar:
                    TundraBossKit.Sound(SfxId.BossSlam, transform.position + forward * 7f, 1f, 0.7f);
                    break;
                case GolemAction.BeamWindup:
                    TundraBossKit.Sound(SfxId.Zap, chest, 0.7f, 0.5f);
                    break;
                case GolemAction.Beam:
                    TundraBossKit.Sound(SfxId.Laser, chest, 1f, 0.45f);
                    break;
                case GolemAction.StompRightWindup:
                case GolemAction.StompLeftWindup:
                    TundraBossKit.Sound(SfxId.EnemyGrowl, chest, 1f, 0.3f);
                    break;
                case GolemAction.StompRight:
                case GolemAction.StompLeft:
                    TundraBossKit.Sound(SfxId.BossSlam, transform.position, 1f, 0.6f);
                    break;
                case GolemAction.ShieldWindup:
                    TundraBossKit.Sound(SfxId.IceCrack, chest, 1f, 0.4f);
                    break;
                case GolemAction.Stagger:
                    TundraBossKit.Sound(SfxId.BuildBreak, chest, 1f, 0.5f);
                    TundraBossKit.Sound(SfxId.IceCrack, chest, 1f, 0.6f);
                    break;
            }
        }

        void Footstep(Transform foot)
        {
            Vector3 point = Ground(foot != null ? foot.position : transform.position);
            if (fx != null && fx.Length > fxStep) BossFx.Spawn(fx[fxStep], point, Quaternion.identity, 1.6f);
            TundraBossKit.Sound(SfxId.BossSlam, point, 0.45f, 1.2f);
            BossFx.Shake(point, 40f, 0.16f);
        }

        void ShowBeam(bool on, float strength)
        {
            if (beam == null) return;
            if (beam.gameObject.activeSelf != on) beam.gameObject.SetActive(on);
            bool ground = on && strength > 0.5f;
            if (beamGround != null && beamGround.gameObject.activeSelf != ground) beamGround.gameObject.SetActive(ground);
            SetSpray(ground);
            if (!on) return;
            Vector3 origin = emitter != null ? emitter.position : coreWorld;
            Vector3 contact = Ground(transform.position + forward * (beamStart + 2f)) + Vector3.up * beamHeight;
            Vector3 far = Ground(transform.position + forward * beamRange) + Vector3.up * beamHeight;
            float pulse = 1f + Mathf.Sin(clock * 32f) * 0.12f;
            Stretch(beam, origin, ground ? contact : far, beamWidth * 0.55f * strength * pulse);
            if (ground) Stretch(beamGround, contact, far, beamWidth * 0.8f * pulse);
            if (ground && beamSpray != null) beamSpray.transform.position = contact;
        }

        static void Stretch(Transform part, Vector3 from, Vector3 to, float width)
        {
            if (part == null) return;
            Vector3 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.05f) return;
            part.SetPositionAndRotation(from, Quaternion.LookRotation(delta / length));
            part.localScale = new Vector3(width, width, length);
        }

        void SetSpray(bool on)
        {
            if (beamSpray == null || spraying == on) return;
            spraying = on;
            ParticleSystem.EmissionModule emission = beamSpray.emission;
            emission.enabled = on;
            if (on && !beamSpray.isPlaying) beamSpray.Play(true);
        }

        void UpdateShield(float dt)
        {
            if (shield == null) return;
            bool on = isAlive && invulnerable.Value;
            if (on && !wasShielded) TundraBossKit.Sound(SfxId.IceCrack, coreWorld, 1f, 0.35f);
            wasShielded = on;
            shieldScale = Mathf.MoveTowards(shieldScale, on ? 1f : 0f, dt * (on ? 1.5f : 3f));
            bool visible = shieldScale > 0.01f;
            if (shield.gameObject.activeSelf != visible) shield.gameObject.SetActive(visible);
            if (!visible) return;
            float wobble = 1f + Mathf.Sin(clock * 3f) * 0.02f;
            shield.localScale = Vector3.one * shieldSize * Mathf.SmoothStep(0f, 1f, shieldScale) * wobble;
            shield.localRotation = Quaternion.Euler(0f, clock * 12f, 0f);
            if (shieldRenderer == null) return;
            if (shieldBlock == null) shieldBlock = new MaterialPropertyBlock();
            float alpha = Mathf.Clamp01(shieldColor.a + Mathf.Sin(clock * 5f) * 0.05f);
            TundraBossKit.Tint(shieldRenderer, shieldBlock, new Color(shieldColor.r, shieldColor.g, shieldColor.b, alpha));
        }

        void UpdateGlow(GolemAction current)
        {
            if (glowRenderers == null || glowRenderers.Length == 0) return;
            bool charging = current == GolemAction.BeamWindup || current == GolemAction.ShieldWindup || current == GolemAction.PillarWindup;
            float charge = charging ? Mathf.Clamp01(actionClock) : 0f;
            float level;
            if (!isAlive) level = Mathf.Lerp(1.4f, 0f, deathProgress);
            else if (current == GolemAction.Stagger) level = 0.5f + Mathf.Abs(Mathf.Sin(clock * 9f)) * 0.8f;
            else level = (inPhaseTwo ? 2.2f : 1.5f) + Mathf.Sin(clock * 2.5f) * 0.3f + charge * 2.5f + (current == GolemAction.Beam ? 1.5f : 0f);
            if (Mathf.Abs(level - glowLevel) < 0.03f) return;
            glowLevel = level;
            if (glowBlock == null) glowBlock = new MaterialPropertyBlock();
            TundraBossKit.Glow(glowRenderers, glowBlock, new Color(level, level, level, 1f));
        }
    }
}
