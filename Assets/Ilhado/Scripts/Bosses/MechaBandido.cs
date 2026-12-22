using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class MechaBandido : BossBase
    {
        public const int fxSteam = 0;
        public const int fxExplosion = 1;
        public const int fxDust = 2;
        public const int fxStep = 3;
        public const int fxFury = 4;
        public const int fxDeath = 5;
        public const int fxCount = 6;

        const byte stateMissileWindup = 2;
        const byte stateMissileFire = 3;
        const byte stateGunSpin = 4;
        const byte stateGunFire = 5;
        const byte stateStompWindup = 6;
        const byte stateStomp = 7;
        const byte stateDeploy = 8;
        const byte stateFury = 9;
        const float dropHeight = 45f;
        const float landAt = 0.72f;
        const float gunWindup = 1.7f;
        const float gunTurn = 23f;
        const float legLength = 5.84f;
        const float legSwing = 21f;
        const string moveMissiles = "misseis";
        const string moveGun = "metralhadora";
        const string moveStomp = "pisada";
        const string moveTurrets = "torretas";

        struct MissileView
        {
            public Transform view;
            public Vector3 from;
            public Vector3 control;
            public Vector3 to;
            public float flight;
            public float age;
        }

        public Transform pelvis;
        public Transform torso;
        public Transform[] thighs = new Transform[0];
        public Transform[] shins = new Transform[0];
        public Transform[] feet = new Transform[0];
        public Transform gunArm;
        public Transform barrels;
        public Transform clawArm;
        public Transform pod;
        public Transform podLid;
        public Transform pilot;
        public Transform hatch;
        public GameObject furyGlow;
        public GameObject missilePrefab;
        public string turretId = "torreta_mecha";
        public int maxTurrets = 2;
        public Vector3 muzzleOffset = new Vector3(-3.6f, 7.2f, 5.2f);
        public Vector3 podOffset = new Vector3(2.4f, 11.6f, -0.6f);
        public float barrelLength = 3.2f;
        public Color dangerColor = new Color(1f, 0.32f, 0.18f, 1f);
        public Color hazardColor = new Color(1f, 0.78f, 0.15f, 1f);
        public Color tracerColor = new Color(1f, 0.85f, 0.35f, 1f);
        public float missileRadius = 3.6f;
        public float gunRange = 30f;
        public float gunArc = 64f;
        public float stompRadius = 7f;
        public float shockwaveRadius = 24f;
        public float strideLength = 4.2f;
        public float preferredRange = 17f;

        readonly List<PlayerAgent> marks = new List<PlayerAgent>();
        readonly List<Vector3> points = new List<Vector3>(12);
        readonly List<MissileView> missiles = new List<MissileView>();
        bool enraged;
        bool primed;
        float missileReady;
        float gunReady;
        float stompReady;
        float turretReady;
        float gait;
        float walkBlend;
        float spin;
        float spinSpeed;
        float lastStep;
        bool landed;
        bool posed;
        Vector3 pelvisRest;
        float nextDeathBlast;

        bool fury => inPhaseTwo;

        protected override RavagePose ravagePose => new RavagePose(stateMissileWindup, stateMissileFire, fxExplosion, 2.4f, SfxId.Explosion, true);

        protected override IEnumerator ServerBrain()
        {
            if (!primed)
            {
                primed = true;
                float now = Time.time;
                missileReady = now + 2f;
                gunReady = now + 5f;
                stompReady = now + 1f;
                turretReady = now;
            }
            if (!enraged && inPhaseTwo)
            {
                enraged = true;
                yield return Enrage();
                yield break;
            }
            PlayerAgent prey = target;
            if (prey == null) yield break;
            yield return Decide(prey);
        }

        IEnumerator Decide(PlayerAgent prey)
        {
            float now = Time.time;
            float distance = PlanarDistance(transform.position, prey.transform.position);
            if (distance < stompRadius + 3f && now >= stompReady && CanRepeat(moveStomp)) return Stomp(prey);
            if (enraged && now >= turretReady && summonCount < maxTurrets && CanRepeat(moveTurrets)) return Deploy(prey);
            float missileWeight = now >= missileReady ? Fresh(moveMissiles, 3f) : 0f;
            float gunWeight = now >= gunReady && distance < gunRange - 3f ? Fresh(moveGun, 3f) : 0f;
            float roll = Random.value * (missileWeight + gunWeight);
            if ((roll -= missileWeight) < 0f) return Missiles(prey);
            if (gunWeight > 0f) return Minigun(prey);
            return Reposition(prey, 1.3f);
        }

        IEnumerator Enrage()
        {
            Roar();
            SetAnimState(stateFury);
            PlayFx(fxFury, transform.position + Vector3.up * 9f, 2.5f);
            ShakePlayers(transform.position, 70f, 0.6f);
            PlaySound(SfxId.BossWarning, transform.position, 1f, 0.8f);
            yield return Wait(2.2f);
            SetAnimState(animIdle);
            turretReady = 0f;
        }

        IEnumerator Reposition(PlayerAgent prey, float seconds)
        {
            float time = 0f;
            bool walking = false;
            while (time < seconds && isAlive && IsValidTarget(prey))
            {
                float dt = Time.deltaTime;
                time += dt;
                Vector3 goal = prey.transform.position;
                float distance = PlanarDistance(transform.position, goal);
                if (Mathf.Abs(distance - preferredRange) < 3f)
                {
                    FaceTowards(goal, dt);
                    if (walking)
                    {
                        walking = false;
                        SetAnimState(animIdle);
                    }
                    yield return null;
                    continue;
                }
                if (!walking)
                {
                    walking = true;
                    SetAnimState(animMove);
                }
                if (distance > preferredRange)
                {
                    MoveTowards(goal, Pace(), dt);
                }
                else
                {
                    FaceTowards(goal, dt);
                    PlaceAt(transform.position - forward * (moveSpeed * 0.6f * dt));
                }
                yield return null;
            }
            SetAnimState(animIdle);
        }

        IEnumerator Missiles(PlayerAgent prey)
        {
            BeginMove(moveMissiles);
            yield return TurnTowardsTarget(0.5f);
            SetAnimState(stateMissileWindup);
            PlaySound(SfxId.ReloadStart, PodPosition(), 1f, 0.6f);
            yield return Wait(0.7f);
            if (!isAlive) yield break;
            SetAnimState(stateMissileFire);
            CollectTargets(marks);
            if (marks.Count == 0 && prey != null) marks.Add(prey);
            points.Clear();
            for (int i = 0; i < marks.Count; i++) AddPoint(marks[i].transform.position);
            int count = points.Count + (enraged ? 6 : 4);
            for (int attempt = 0; attempt < 40 && points.Count < count; attempt++)
            {
                Vector2 scatter = Random.insideUnitCircle.normalized * Random.Range(missileRadius * 2.7f, missileRadius * 5f);
                AddPoint(marks[attempt % marks.Count].transform.position + new Vector3(scatter.x, 0f, scatter.y));
            }
            marks.Clear();
            float flight = Mathf.Max(1.5f, CircleEscape(missileRadius));
            for (int i = 0; i < points.Count && isAlive; i++)
            {
                TelegraphCircle(points[i], missileRadius, flight, dangerColor);
                MissileRpc(PodPosition(), points[i], flight);
                StartCoroutine(MissileImpact(points[i], flight));
                yield return Wait(0.13f);
            }
            yield return Wait(flight * 0.6f);
            SetAnimState(animIdle);
            yield return Recover(1.8f, 1.3f);
            missileReady = Time.time + (enraged ? 2f : 3.5f);
        }

        void AddPoint(Vector3 spot)
        {
            Vector3 point = Ground(ClampToLeash(spot));
            for (int i = 0; i < points.Count; i++)
            {
                if (PlanarDistance(points[i], point) < missileRadius * 2.6f) return;
            }
            points.Add(point);
        }

        IEnumerator MissileImpact(Vector3 point, float delay)
        {
            yield return Wait(delay);
            if (!isAlive) yield break;
            Explode(point, missileRadius, Hit(0.8f));
            ShakePlayers(point, 24f, 0.3f);
        }

        IEnumerator Minigun(PlayerAgent prey)
        {
            BeginMove(moveGun);
            yield return TurnTowardsTarget(0.5f);
            if (prey == null || !prey.isAlive) yield break;
            Vector3 toward = DesertBossKit.PlanarDirection(transform.position, prey.transform.position, forward);
            float arc = enraged ? gunArc + 16f : gunArc;
            float duration = arc / gunTurn;
            float sign = Random.value < 0.5f ? -1f : 1f;
            float middle = Quaternion.LookRotation(toward).eulerAngles.y;
            float startYaw = middle - arc * 0.5f * sign;
            float endYaw = middle + arc * 0.5f * sign;
            SetAnimState(stateGunSpin);
            TelegraphCone(transform.position, toward, arc + 6f, gunRange, gunWindup, hazardColor, duration);
            Vector3 first = DesertBossKit.Rotate(Vector3.forward, startYaw);
            TelegraphLine(transform.position + first * radius, transform.position + first * gunRange, 2f, gunWindup, dangerColor);
            PlaySound(SfxId.ReloadStart, Muzzle(), 1f, 0.4f);
            float time = 0f;
            float fromYaw = transform.eulerAngles.y;
            while (time < gunWindup && isAlive)
            {
                time += Time.deltaTime;
                TurnTo(Quaternion.Euler(0f, Mathf.LerpAngle(fromYaw, startYaw, DesertBossKit.Smooth(time / 0.8f)), 0f));
                yield return null;
            }
            if (!isAlive) yield break;
            SetAnimState(stateGunFire);
            time = 0f;
            float shot = 0f;
            float strike = 0f;
            while (time < duration && isAlive)
            {
                float dt = Time.deltaTime;
                time += dt;
                shot -= dt;
                TurnTo(Quaternion.Euler(0f, Mathf.LerpAngle(startYaw, endYaw, time / duration), 0f));
                strike -= dt;
                if (strike <= 0f)
                {
                    strike = 0.05f;
                    GunHits();
                }
                if (shot <= 0f)
                {
                    shot = enraged ? 0.065f : 0.08f;
                    PlayerAgent aimAt = IsValidTarget(prey) ? prey : target;
                    float reach = aimAt != null ? Mathf.Clamp(PlanarDistance(transform.position, aimAt.transform.position), 8f, gunRange) : gunRange * 0.6f;
                    Vector3 muzzle = Muzzle();
                    Vector3 aim = Ground(transform.position + forward * reach) + Vector3.up * 1.1f;
                    var volley = new BossVolley
                    {
                        origin = muzzle,
                        direction = (aim - muzzle).normalized,
                        count = 1,
                        spreadDegrees = 3.5f,
                        speed = 90f,
                        damage = 0f,
                        color = tracerColor,
                        lifetime = 1f
                    };
                    FireVolley(volley);
                }
                yield return null;
            }
            SetAnimState(animIdle);
            yield return Recover(1.9f, 1.4f);
            gunReady = Time.time + (enraged ? 2f : 3.5f);
        }

        void GunHits()
        {
            Vector3 origin = transform.position;
            Vector3 muzzle = Muzzle();
            DesertBossKit.CollectPlayers(origin, gunRange, marks);
            for (int i = 0; i < marks.Count; i++)
            {
                Vector3 offset = DesertBossKit.Planar(marks[i].transform.position - origin);
                float along = Vector3.Dot(offset, forward);
                if (along < 0f || (offset - forward * along).magnitude > 1.1f || !HasLineOfFire(muzzle, marks[i])) continue;
                HitPlayer(marks[i], Hit(0.55f), origin, 4f);
            }
            marks.Clear();
        }

        IEnumerator Stomp(PlayerAgent prey)
        {
            BeginMove(moveStomp);
            if (prey != null && prey.isAlive) yield return TurnTowardsTarget(0.3f);
            Vector3 point = Ground(transform.position + forward * 1.5f);
            float windup = Mathf.Max(enraged ? 1.4f : 1.6f, BodyCircleEscape(stompRadius, 1.5f));
            SetAnimState(stateStompWindup);
            TelegraphCircle(point, stompRadius, windup, hazardColor);
            PlaySound(SfxId.ReloadEnd, point, 1f, 0.5f);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(stateStomp);
            DamageCircle(point, stompRadius, Hit(1.1f), false, 8f);
            Shockwave(point, shockwaveRadius, enraged ? 11f : 10f, Hit(0.5f), hazardColor);
            PlayFx(fxDust, point, 2.4f);
            ShakePlayers(point, 50f, 0.6f);
            yield return Wait(0.6f);
            SetAnimState(animIdle);
            yield return Recover(2f, 1.4f);
            stompReady = Time.time + (enraged ? 2f : 3f);
        }

        IEnumerator Deploy(PlayerAgent prey)
        {
            BeginMove(moveTurrets);
            SetAnimState(stateDeploy);
            PlaySound(SfxId.ReloadStart, transform.position, 1f, 0.35f);
            yield return Wait(0.6f);
            if (!isAlive) yield break;
            int count = Mathf.Min(maxTurrets - summonCount, 2);
            float start = Random.Range(0f, 360f);
            Vector3 focus = prey != null ? prey.transform.position : arena;
            for (int i = 0; i < count && isAlive; i++)
            {
                Vector3 around = DesertBossKit.Rotate(Vector3.forward, start + i * (360f / Mathf.Max(1, count)));
                Vector3 spot = Ground(ClampToLeash((focus + arena) * 0.5f + around * Random.Range(9f, 16f)));
                TelegraphCircle(spot, 2.4f, 1.2f, hazardColor);
                MissileRpc(PodPosition(), spot, 1.2f);
                StartCoroutine(TurretDrop(spot, 1.2f));
                yield return Wait(0.2f);
            }
            yield return Wait(1.2f);
            SetAnimState(animIdle);
            yield return Recover(1.6f, 1.2f);
            turretReady = Time.time + 26f;
        }

        IEnumerator TurretDrop(Vector3 spot, float delay)
        {
            yield return Wait(delay);
            if (!isAlive) yield break;
            DamageCircle(spot, 2.4f, Hit(0.5f), false, 4f);
            PlayFx(fxDust, spot, 0.9f);
            PlayFx(fxExplosion, spot, 0.7f);
            Summon(turretId, spot);
        }

        Vector3 Muzzle()
        {
            if (barrels != null) return barrels.position + barrels.forward * barrelLength;
            return transform.TransformPoint(muzzleOffset);
        }

        Vector3 PodPosition() => pod != null ? pod.position + pod.up * 1.2f : transform.TransformPoint(podOffset);

        float Pace() => enraged ? 1.2f : 1f;

        float Hit(float factor) => baseDamage * factor;

        protected override void OnIdle(bool returningHome)
        {
            SetAnimState(returningHome ? animMove : animIdle);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void MissileRpc(Vector3 from, Vector3 to, float flight)
        {
            BossFx.Sound(SfxId.Missile, from, 1f, Random.Range(0.9f, 1.1f), 160f);
            if (missilePrefab == null || !DesertBossKit.canRender) return;
            GameObject instance = Pools.Spawn(missilePrefab, from, Quaternion.LookRotation(Vector3.up));
            if (instance == null) return;
            float distance = PlanarDistance(from, to);
            Vector3 control = (from + to) * 0.5f + Vector3.up * (10f + distance * 0.35f);
            missiles.Add(new MissileView { view = instance.transform, from = from, control = control, to = to, flight = Mathf.Max(0.2f, flight), age = 0f });
        }

        protected override void AnimateIntro(float progress)
        {
            if (rig == null) return;
            float fall = Mathf.Clamp01(progress / landAt);
            float lift = dropHeight * (1f - fall * fall);
            float squash = progress > landAt ? DesertBossKit.Pulse(progress - landAt, 0.06f, 0.22f) : 0f;
            rig.localPosition = new Vector3(0f, lift - squash * 1.2f, 0f);
            rig.localRotation = Quaternion.Euler(Mathf.Sin(clock * 9f) * 3f * (1f - fall), 0f, Mathf.Cos(clock * 7f) * 3f * (1f - fall));
            rig.localScale = Vector3.one;
            if (landed || progress < landAt) return;
            landed = true;
            Vector3 spot = transform.position;
            if (fx != null && fxDust < fx.Length) BossFx.Spawn(fx[fxDust], spot, Quaternion.identity, 3f);
            if (fx != null && fxSteam < fx.Length) BossFx.Spawn(fx[fxSteam], spot + Vector3.up * 9f, Quaternion.identity, 2f);
            BossFx.Sound(SfxId.BossSlam, spot, 1f, 0.55f, 200f);
            BossFx.Shake(spot, 90f, 0.8f);
        }

        protected override void ClientAnimate(float dt)
        {
            if (animState.Value == animDead) return;
            byte state = animState.Value;
            Vector3 planar = DesertBossKit.Planar(velocity);
            float along = Vector3.Dot(planar, transform.forward) >= 0f ? 1f : -1f;
            gait += (along * planar.magnitude + TurnPace(state == animIdle, 2.4f, dt)) * dt / Mathf.Max(0.5f, strideLength);
            float moving = state == stateGunSpin || state == stateGunFire ? 0f : Mathf.Clamp01(planar.magnitude / Mathf.Max(0.1f, moveSpeed * 0.6f));
            walkBlend = Mathf.MoveTowards(walkBlend, moving, dt * 3f);
            Footsteps();
            AnimateLegs(state, 0f);
            AnimateUpper(state, dt, 0f);
            UpdateMissiles(dt);
            bool glowing = fury;
            if (furyGlow != null && furyGlow.activeSelf != glowing) furyGlow.SetActive(glowing);
        }

        protected override void AnimateDeath(float progress)
        {
            float dt = Time.deltaTime;
            float k = DesertBossKit.Smooth(progress * 2.5f);
            if (rig != null)
            {
                rig.localPosition = Vector3.zero;
                rig.localRotation = Quaternion.Euler(10f * k, 0f, 6f * k);
                rig.localScale = Vector3.one;
            }
            walkBlend = 0f;
            AnimateLegs(animDead, k);
            AnimateUpper(animDead, dt, k);
            UpdateMissiles(dt);
            if (furyGlow != null && furyGlow.activeSelf) furyGlow.SetActive(false);
            float age = progress * Mathf.Max(0.1f, deathDuration);
            if (age < 2.6f && age >= nextDeathBlast && fx != null && fxExplosion < fx.Length)
            {
                nextDeathBlast = age + Random.Range(0.25f, 0.5f);
                Vector3 spot = transform.position + new Vector3(Random.Range(-3f, 3f), Random.Range(4f, 11f), Random.Range(-3f, 3f));
                BossFx.Spawn(fx[fxExplosion], spot, Quaternion.identity, 0.9f);
                BossFx.Sound(SfxId.Explosion, spot, 0.6f, Random.Range(0.8f, 1.1f), 160f);
            }
        }

        void Footsteps()
        {
            float step = Mathf.Floor(gait + 0.5f);
            if (step == lastStep) return;
            lastStep = step;
            if (walkBlend < 0.3f) return;
            int foot = ((int)step & 1) == 0 ? 1 : 0;
            Vector3 spot = foot < feet.Length && feet[foot] != null ? feet[foot].position : transform.position;
            BossFx.Sound(SfxId.BossSlam, spot, 0.45f, 1.5f, 120f);
            if (fx != null && fxStep < fx.Length) BossFx.Spawn(fx[fxStep], DesertBossKit.Ground(spot), Quaternion.identity, 1f);
            BossFx.Shake(spot, 35f, 0.14f);
        }

        void AnimateLegs(byte state, float dead)
        {
            float phase = gait * Mathf.PI;
            StepFeet(phase, out float stepLeft, out float stepRight);
            float stance = footPush > 0f ? stepRight : stepLeft;
            float dip = TundraBossKit.Dip(stance * legSwing * walkBlend, legLength);
            float crouch = 0.3f * roarBlend;
            float raise = 0f;
            const int raised = 1;
            float time = animStateTime;
            switch (state)
            {
                case stateStompWindup:
                    raise = DesertBossKit.Smooth(time / 0.6f);
                    crouch = 0.4f * raise;
                    break;
                case stateStomp:
                    raise = 1f - DesertBossKit.Smooth(time / 0.09f);
                    crouch = 0.9f * DesertBossKit.Pulse(time, 0.08f, 0.6f);
                    break;
                case stateDeploy:
                    crouch = 1.4f * DesertBossKit.Pulse(time, 0.4f, 1.6f);
                    break;
                case stateMissileFire:
                case stateGunFire:
                    crouch = 0.35f + Mathf.Sin(clock * 40f) * 0.04f;
                    break;
                case animDead:
                    crouch = 2.4f * dead;
                    break;
            }
            if (isIntro && introProgress > landAt) crouch = Mathf.Max(crouch, 1.6f * DesertBossKit.Pulse(introProgress - landAt, 0.05f, 0.25f));
            if (!posed && pelvis != null)
            {
                posed = true;
                pelvisRest = pelvis.localPosition;
            }
            float slopeLeft = feet.Length > 0 && feet[0] != null ? FootSlope(0, feet[0].position) : 0f;
            float slopeRight = feet.Length > 1 && feet[1] != null ? FootSlope(1, feet[1].position) : 0f;
            float low = Mathf.Min(slopeLeft, slopeRight);
            if (pelvis != null) pelvis.localPosition = pelvisRest - new Vector3(0f, crouch + dip - low, 0f);
            for (int i = 0; i < thighs.Length; i++)
            {
                float side = i == 0 ? -1f : 1f;
                float swing = (i == 0 ? stepLeft : stepRight) * legSwing * walkBlend;
                float lifted = Mathf.Max(0f, i == 0 ? footPush : -footPush);
                float knee = lifted * 16f * walkBlend;
                float bend = Mathf.Acos(Mathf.Clamp01(1f - (crouch + (i == 0 ? slopeLeft : slopeRight) - low) / legLength)) * Mathf.Rad2Deg;
                bend += lifted * 24f * Mathf.Max(walkBlend, turnStep);
                float thigh = -swing - bend;
                float kneeAngle = knee + bend * 2f;
                if (i == raised && raise > 0f)
                {
                    thigh -= 55f * raise;
                    kneeAngle += 65f * raise;
                }
                if (thighs[i] != null) thighs[i].localRotation = Quaternion.Euler(thigh, 0f, side * 6f * dead);
                if (i < shins.Length && shins[i] != null) shins[i].localRotation = Quaternion.Euler(kneeAngle, 0f, 0f);
                if (i < feet.Length && feet[i] != null) feet[i].localRotation = Quaternion.Euler(-(thigh + kneeAngle), 0f, 0f);
            }
        }

        void AnimateUpper(byte state, float dt, float dead)
        {
            float twist = Mathf.Sin(gait * Mathf.PI) * 4f * walkBlend;
            float lean = Mathf.Sin(clock * 1.3f) * 1f - 6f * roarBlend;
            float gunPitch = Mathf.Sin(clock * 1.1f) * 3f - 30f * roarBlend;
            float clawPitch = Mathf.Sin(clock * 1.2f + 1f) * 4f - 50f * roarBlend;
            float podPitch = 0f;
            float lid = 0f;
            float hatchOpen = 0f;
            float targetSpin = 0f;
            float time = animStateTime;
            switch (state)
            {
                case stateMissileWindup:
                    podPitch = 35f * DesertBossKit.Smooth(time / 0.5f);
                    lid = DesertBossKit.Smooth(time / 0.4f);
                    lean = -4f;
                    break;
                case stateMissileFire:
                    podPitch = 35f + Mathf.Sin(clock * 45f) * 2f;
                    lid = 1f;
                    lean = -5f + Mathf.Sin(clock * 38f) * 1.5f;
                    break;
                case stateGunSpin:
                    gunPitch = 6f;
                    targetSpin = 1440f;
                    lean = 2f;
                    break;
                case stateGunFire:
                    gunPitch = 7f + Mathf.Sin(clock * 55f) * 1.5f;
                    targetSpin = 2200f;
                    lean = 3f + Mathf.Sin(clock * 60f) * 0.8f;
                    break;
                case stateStompWindup:
                    clawPitch = -30f;
                    gunPitch = -15f;
                    lean = -6f;
                    break;
                case stateStomp:
                    lean = 8f * DesertBossKit.Pulse(time, 0.08f, 0.5f);
                    break;
                case stateDeploy:
                    hatchOpen = DesertBossKit.Pulse(time, 0.4f, 1.8f);
                    lean = 10f * hatchOpen;
                    break;
                case stateFury:
                    clawPitch = -70f + Mathf.Sin(clock * 12f) * 8f;
                    gunPitch = -50f;
                    targetSpin = 900f;
                    lean = -8f;
                    twist = Mathf.Sin(clock * 9f) * 6f;
                    break;
                case animDead:
                    lean = 22f * dead;
                    twist = 12f * dead;
                    gunPitch = 40f * dead;
                    clawPitch = 50f * dead;
                    lid = 1f;
                    break;
            }
            float k = 1f - Mathf.Exp(-10f * dt);
            if (torso != null) torso.localRotation = Quaternion.Slerp(torso.localRotation, Quaternion.Euler(lean, twist, 0f), k);
            if (gunArm != null) gunArm.localRotation = Quaternion.Slerp(gunArm.localRotation, Quaternion.Euler(gunPitch, 0f, 0f), k);
            if (clawArm != null) clawArm.localRotation = Quaternion.Slerp(clawArm.localRotation, Quaternion.Euler(clawPitch, 0f, 0f), k);
            if (pod != null) pod.localRotation = Quaternion.Slerp(pod.localRotation, Quaternion.Euler(podPitch, 0f, 0f), k);
            if (podLid != null) podLid.localRotation = Quaternion.Euler(-100f * lid, 0f, 0f);
            if (hatch != null) hatch.localRotation = Quaternion.Euler(-80f * hatchOpen, 0f, 0f);
            spinSpeed = Mathf.MoveTowards(spinSpeed, targetSpin, 2400f * dt);
            spin = Mathf.Repeat(spin + spinSpeed * dt, 360f);
            if (barrels != null) barrels.localRotation = Quaternion.Euler(0f, 0f, spin);
            if (pilot != null)
            {
                float look = state == animDead ? 0f : Mathf.Sin(clock * 0.7f) * 20f;
                float nod = state == animDead ? 35f * dead : Mathf.Sin(clock * 2.4f) * 4f - 18f * roarBlend;
                pilot.localRotation = Quaternion.Euler(nod, look, 0f);
            }
        }

        void UpdateMissiles(float dt)
        {
            for (int i = missiles.Count - 1; i >= 0; i--)
            {
                MissileView missile = missiles[i];
                missile.age += dt;
                if (missile.view == null || !missile.view.gameObject.activeInHierarchy || missile.age >= missile.flight)
                {
                    if (missile.view != null) Pools.Despawn(missile.view.gameObject);
                    missiles.RemoveAt(i);
                    continue;
                }
                missiles[i] = missile;
                float t = missile.age / missile.flight;
                Vector3 point = DesertBossKit.Bezier(missile.from, missile.control, missile.to, t);
                Vector3 next = DesertBossKit.Bezier(missile.from, missile.control, missile.to, Mathf.Min(1f, t + 0.02f));
                Vector3 direction = next - point;
                missile.view.SetPositionAndRotation(point, direction.sqrMagnitude > 0.000001f ? Quaternion.LookRotation(direction) : missile.view.rotation);
            }
        }

        public override void OnDestroy()
        {
            for (int i = 0; i < missiles.Count; i++)
            {
                if (missiles[i].view != null) Pools.Despawn(missiles[i].view.gameObject);
            }
            missiles.Clear();
            base.OnDestroy();
        }
    }
}
