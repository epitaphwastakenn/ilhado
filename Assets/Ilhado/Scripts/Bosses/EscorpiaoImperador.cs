using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EscorpiaoImperador : BossBase
    {
        public const int fxSand = 0;
        public const int fxPoison = 1;
        public const int fxEruption = 2;
        public const int fxImpact = 3;
        public const int fxFury = 4;
        public const int fxDeath = 5;
        public const int fxCount = 6;

        const byte stateTailWindup = 2;
        const byte stateTailStrike = 3;
        const byte stateClawWindup = 4;
        const byte stateClawSweep = 5;
        const byte stateBurrow = 6;
        const byte stateUnderground = 7;
        const byte stateEmerge = 8;
        const byte stateSummon = 9;
        const byte stateFury = 10;
        const string moveTail = "ferrao";
        const string moveClaw = "garra";
        const string moveBurrow = "toca";
        const string moveTornado = "tornados";

        struct TornadoView
        {
            public Transform view;
            public Vector3 start;
            public Vector3 end;
            public float duration;
            public float seed;
            public float age;
        }

        public Transform body;
        public Transform[] legs = new Transform[0];
        public Transform[] claws = new Transform[0];
        public Transform[] pincers = new Transform[0];
        public Transform[] tail = new Transform[0];
        public float[] tailLengths = new float[0];
        public float[] tailRest = { -25f, 5f, 38f, 72f, 108f, 140f, 168f };
        public float[] tailCocked = { -50f, -26f, 10f, 52f, 98f, 144f, 186f };
        public float[] tailLimp = { -84f, -96f, -104f, -110f, -116f, -120f, -124f };
        public Vector2 stingerTip = new Vector2(2.4f, 35f);
        public Transform dune;
        public GameObject furyGlow;
        public GameObject tornadoPrefab;
        public Color poisonColor = new Color(0.55f, 0.95f, 0.25f, 1f);
        public Color sandColor = new Color(0.95f, 0.72f, 0.35f, 1f);
        public float tailReach = 8.5f;
        public float strikeRadius = 4.5f;
        public float clawRange = 13f;
        public float clawAngle = 110f;
        public float burrowRadius = 6f;
        public float burrowDepth = 14f;
        public float burrowSpeed = 15f;
        public float poolRadius = 4.2f;
        public float poolSeconds = 6f;
        public float tornadoRadius = 3f;
        public float tornadoSpeed = 5f;
        public float strideLength = 5.5f;

        readonly List<PlayerAgent> marks = new List<PlayerAgent>();
        readonly List<TornadoView> tornadoes = new List<TornadoView>();
        float[] tailStrike;
        float[] tailPose;
        bool enraged;
        bool primed;
        float tailReady;
        float clawReady;
        float burrowReady;
        float tornadoReady;
        float gait;
        float walkBlend;
        float planted;
        bool tornadoesCut;

        bool fury => inPhaseTwo;

        protected override void OnBossSpawned()
        {
            PreparePoses();
        }

        void PreparePoses()
        {
            int count = tail.Length;
            if (tailPose != null && tailPose.Length == count) return;
            tailPose = new float[count];
            tailStrike = new float[count];
            for (int i = 0; i < count; i++)
            {
                tailPose[i] = i < tailRest.Length ? tailRest[i] : 0f;
                tailStrike[i] = tailPose[i];
            }
            if (count == 0 || tail[0] == null || tailLengths.Length < count) return;
            Vector3 root = tail[0].localPosition;
            DesertBossKit.SolveChain(tailStrike, tailLengths, new Vector2(root.z, root.y), new Vector2(tailReach, 1.2f), stingerTip, new Vector2(0f, 45f));
        }

        protected override RavagePose ravagePose => new RavagePose(stateTailWindup, stateTailStrike, fxImpact, 1.8f);

        protected override IEnumerator ServerBrain()
        {
            PreparePoses();
            if (!primed)
            {
                primed = true;
                float now = Time.time;
                tailReady = now + 1f;
                clawReady = now;
                burrowReady = now + 8f;
                tornadoReady = now + 12f;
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
            if (now >= tornadoReady && (enraged || distance > 15f) && CanRepeat(moveTornado)) return Tornadoes(prey);
            bool canBurrow = now >= burrowReady && standingOnTerrain && CanRepeat(moveBurrow);
            if (canBurrow && distance > 18f) return Burrow(prey);
            float clawWeight = now >= clawReady && distance < clawRange - 1f ? Fresh(moveClaw, 3f) : 0f;
            float tailWeight = now >= tailReady && distance < tailReach + 9f ? Fresh(moveTail, 3f) : 0f;
            float burrowWeight = canBurrow && distance > 12f ? 1f : 0f;
            float roll = Random.value * (clawWeight + tailWeight + burrowWeight);
            if ((roll -= clawWeight) < 0f) return ClawSweep(prey);
            if ((roll -= tailWeight) < 0f) return TailStrike(prey);
            if (burrowWeight > 0f) return Burrow(prey);
            return Chase(1.4f, tailReach);
        }

        IEnumerator Enrage()
        {
            Roar();
            SetAnimState(stateFury);
            PlayFx(fxFury, center, 2.5f);
            ShakePlayers(transform.position, 70f, 0.6f);
            yield return Wait(2.2f);
            SetAnimState(animIdle);
            tornadoReady = 0f;
            burrowReady = Time.time + 4f;
        }

        IEnumerator Settle(PlayerAgent prey, float wanted, float seconds)
        {
            float time = 0f;
            bool moved = false;
            while (time < seconds && isAlive && IsValidTarget(prey))
            {
                float dt = Time.deltaTime;
                time += dt;
                Vector3 goal = prey.transform.position;
                float error = PlanarDistance(transform.position, goal) - wanted;
                FaceDirection(goal - transform.position, dt, 1.4f);
                if (Mathf.Abs(error) < 1.2f) break;
                if (!moved)
                {
                    moved = true;
                    SetAnimState(animMove);
                }
                float pace = moveSpeed * Pace() * (error < 0f ? 0.6f : 1f) * dt;
                PlaceAt(transform.position + forward * (Mathf.Sign(error) * Mathf.Min(Mathf.Abs(error), pace)));
                yield return null;
            }
            if (moved) SetAnimState(animIdle);
        }

        IEnumerator TailStrike(PlayerAgent prey)
        {
            yield return Settle(prey, tailReach + 1f, 3f);
            BeginMove(moveTail);
            yield return TurnTowardsTarget(0.6f);
            Vector3 goal = IsValidTarget(prey) ? DesertBossKit.Predict(prey, 1f, 4f) : transform.position + forward * tailReach;
            Vector3 aim = DesertBossKit.PlanarDirection(transform.position, goal, forward);
            float reach = Mathf.Clamp(PlanarDistance(transform.position, goal), tailReach - 1.5f, tailReach + 2.5f);
            Vector3 point = Ground(transform.position + aim * reach);
            float windup = Mathf.Max(enraged ? 1.4f : 1.6f, CircleEscape(strikeRadius));
            SetAnimState(stateTailWindup);
            TelegraphCircle(point, strikeRadius, windup, poisonColor);
            PlaySound(SfxId.Sting, point, 1f, 0.55f);
            float timer = 0f;
            while (timer < windup && isAlive)
            {
                timer += Time.deltaTime;
                FaceDirection(aim, Time.deltaTime, 1.4f);
                yield return null;
            }
            if (!isAlive) yield break;
            SetAnimState(stateTailStrike);
            DamageCircle(point, strikeRadius, Hit(1.1f), false, 6f);
            PlayFx(fxImpact, point, strikeRadius / 4f);
            ShakePlayers(point, 32f, 0.45f);
            PlaySound(SfxId.BossSlam, point, 1f, 1.15f);
            HazardZone(point, poolRadius, poolSeconds, Hit(0.12f), 15f, poisonColor);
            PlayFx(fxPoison, point, poolRadius / 4f);
            yield return Wait(0.6f);
            SetAnimState(animIdle);
            yield return Recover(1.9f, 1.3f);
            tailReady = Time.time + (enraged ? 0.5f : 1.5f);
        }

        IEnumerator ClawSweep(PlayerAgent prey)
        {
            BeginMove(moveClaw);
            yield return TurnTowardsTarget(0.6f);
            Vector3 direction = forward;
            Vector3 origin = Ground(transform.position + direction * 1.5f);
            float windup = Mathf.Max(1.2f, ConeEscape(clawAngle, clawRange));
            SetAnimState(stateClawWindup);
            TelegraphCone(origin, direction, clawAngle, clawRange, windup, telegraphColor);
            PlaySound(SfxId.EnemyGrowl, origin, 1f, 0.45f);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(stateClawSweep);
            DamageCone(origin, direction, clawAngle, clawRange, Hit(1.05f), 9f);
            PlayFx(fxSand, origin + direction * (clawRange * 0.55f), 1.8f);
            PlaySound(SfxId.Whoosh, origin, 1f, 0.55f);
            ShakePlayers(origin, 26f, 0.3f);
            yield return Wait(0.55f);
            SetAnimState(animIdle);
            yield return Recover(1.8f, 1.2f);
            clawReady = Time.time + (enraged ? 0.3f : 1f);
        }

        IEnumerator Burrow(PlayerAgent prey)
        {
            BeginMove(moveBurrow);
            SetAnimState(stateBurrow);
            Vector3 start = transform.position;
            start.y = GroundHeight(start);
            burrowed = true;
            PlaySound(SfxId.Burrow, start, 1f, 0.8f);
            PlayFx(fxSand, start, 2.6f);
            ShakePlayers(start, 35f, 0.3f);
            float time = 0f;
            const float sink = 1.3f;
            while (time < sink && isAlive)
            {
                time += Time.deltaTime;
                transform.position = start + Vector3.down * (burrowDepth * DesertBossKit.Smooth(time / sink));
                yield return null;
            }
            if (!isAlive) yield break;
            SetAnimState(stateUnderground);
            time = 0f;
            float limit = enraged ? 2.6f : 3.2f;
            while (time < limit && isAlive)
            {
                if (!IsValidTarget(prey)) prey = target;
                if (prey == null) break;
                float dt = Time.deltaTime;
                time += dt;
                Vector3 here = transform.position;
                Vector3 offset = DesertBossKit.Planar(prey.transform.position - here);
                if (offset.magnitude < 1.5f) break;
                FaceDirection(offset, dt, 4f);
                Vector3 next = BurrowStep(here, ClampToLeash(here + offset.normalized * Mathf.Min(offset.magnitude, burrowSpeed * Pace() * dt)));
                transform.position = new Vector3(next.x, GroundHeight(next) - burrowDepth, next.z);
                yield return null;
            }
            if (!isAlive) yield break;
            bool near = IsValidTarget(prey) && PlanarDistance(transform.position, prey.transform.position) < 12f;
            Vector3 point = OpenGround(near ? DesertBossKit.Predict(prey, 0.8f, 4f) : transform.position, height);
            transform.position = new Vector3(point.x, point.y - burrowDepth, point.z);
            float warn = Mathf.Max(1.4f, CircleEscape(burrowRadius));
            TelegraphCircle(point, burrowRadius, warn, telegraphColor);
            ShakePlayers(point, 24f, 0.35f);
            PlaySound(SfxId.Burrow, point, 1f, 0.6f);
            yield return Wait(warn);
            if (!isAlive) yield break;
            SetAnimState(stateEmerge);
            ImpactWorld(point, burrowRadius * 0.7f, 1f);
            DamageCircle(point, burrowRadius, Hit(1.15f), true, 10f);
            PlayFx(fxEruption, point, burrowRadius / 4f);
            ShakePlayers(point, 45f, 0.75f);
            PlaySound(SfxId.BossSlam, point, 1f, 0.8f);
            time = 0f;
            const float rise = 0.45f;
            while (time < rise && isAlive)
            {
                time += Time.deltaTime;
                Vector3 here = transform.position;
                transform.position = new Vector3(here.x, GroundHeight(here) - burrowDepth * (1f - DesertBossKit.Smooth(time / rise)), here.z);
                yield return null;
            }
            burrowed = false;
            SnapToSurface();
            yield return Wait(0.5f);
            SetAnimState(animIdle);
            yield return Recover(2f, 1.4f);
            burrowReady = Time.time + (enraged ? 9f : 12f);
        }

        IEnumerator Tornadoes(PlayerAgent prey)
        {
            BeginMove(moveTornado);
            SetAnimState(stateSummon);
            PlaySound(SfxId.Whoosh, transform.position, 1f, 0.45f);
            yield return Wait(1f);
            if (!isAlive) yield break;
            int count = enraged ? 3 : 2;
            CollectTargets(marks);
            if (marks.Count == 0 && prey != null) marks.Add(prey);
            int offset = Random.Range(0, 8);
            for (int i = 0; i < count; i++)
            {
                float angle = (i - (count - 1) * 0.5f) * (300f / count);
                Vector3 start = Ground(transform.position + DesertBossKit.Rotate(forward, angle) * (radius + 4f));
                PlayerAgent mark = marks.Count > 0 ? marks[(i + offset) % marks.Count] : null;
                Vector3 through = mark != null ? mark.transform.position : arena;
                Vector3 direction = DesertBossKit.PlanarDirection(start, through, forward);
                float travel = Mathf.Clamp(PlanarDistance(start, through) + 14f, 18f, 55f);
                Vector3 end = Ground(ClampToLeash(start + direction * travel));
                float duration = Mathf.Clamp(PlanarDistance(start, end) / Mathf.Max(1f, tornadoSpeed), 5f, 12f);
                float seed = Random.Range(0f, 100f);
                TornadoRpc(start, end, duration, seed);
                StartCoroutine(TornadoRoutine(start, end, duration, seed));
            }
            PlayFx(fxSand, transform.position, 3f);
            ShakePlayers(transform.position, 40f, 0.35f);
            yield return Wait(0.6f);
            SetAnimState(animIdle);
            yield return Recover(1.7f, 1.2f);
            tornadoReady = Time.time + (enraged ? 16f : 20f);
        }

        IEnumerator TornadoRoutine(Vector3 start, Vector3 end, float duration, float seed)
        {
            float time = 0f;
            float tick = 1f;
            while (time < duration && isAlive)
            {
                float dt = Time.deltaTime;
                time += dt;
                tick -= dt;
                if (tick <= 0f)
                {
                    tick = 0.15f;
                    Vector3 point = Ground(TornadoPoint(start, end, duration, seed, time));
                    if (DamageCircle(point, tornadoRadius, Hit(0.35f), true, 7f) > 0) tick = 2.5f;
                }
                yield return null;
            }
        }

        static Vector3 TornadoPoint(Vector3 start, Vector3 end, float duration, float seed, float time)
        {
            float k = Mathf.Clamp01(time / Mathf.Max(0.1f, duration));
            Vector3 along = DesertBossKit.Planar(end - start);
            Vector3 side = along.sqrMagnitude > 0.0001f ? new Vector3(along.z, 0f, -along.x).normalized : Vector3.right;
            return Vector3.Lerp(start, end, k) + side * (Mathf.Sin(time * 1.3f + seed) * 3f);
        }

        float Pace() => enraged ? 1.25f : 1f;

        float Hit(float factor) => baseDamage * factor;

        protected override void OnIdle(bool returningHome)
        {
            SetAnimState(returningHome ? animMove : animIdle);
        }

        protected override void OnDied(string killerName)
        {
            if (transform.position.y >= GroundHeight(transform.position) - 0.5f) return;
            burrowed = false;
            SnapToSurface();
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void TornadoRpc(Vector3 start, Vector3 end, float duration, float seed)
        {
            if (tornadoPrefab == null || !DesertBossKit.canRender) return;
            GameObject instance = Pools.Spawn(tornadoPrefab, DesertBossKit.Ground(start), Quaternion.identity);
            if (instance == null) return;
            tornadoes.Add(new TornadoView { view = instance.transform, start = start, end = end, duration = duration, seed = seed, age = 0f });
            BossFx.Sound(SfxId.Whoosh, start, 1f, 0.5f, 120f);
        }

        protected override void ClientAnimate(float dt)
        {
            if (animState.Value == animDead) return;
            if (tailPose == null || tailPose.Length != tail.Length) PreparePoses();
            byte state = animState.Value;
            Vector3 planar = DesertBossKit.Planar(velocity);
            float moving = state == stateUnderground ? 0f : Mathf.Clamp01(planar.magnitude / Mathf.Max(0.1f, moveSpeed));
            gait += planar.magnitude * dt / Mathf.Max(0.5f, strideLength);
            walkBlend = Mathf.MoveTowards(walkBlend, moving, dt * 3f);
            AnimateBody(state);
            AnimateLegs(state);
            AnimateClaws(state, dt);
            AnimateTail(state, dt, false);
            AnimateDune(state);
            UpdateTornadoes(dt);
            bool glowing = fury;
            if (furyGlow != null && furyGlow.activeSelf != glowing) furyGlow.SetActive(glowing);
        }

        protected override void AnimateDeath(float progress)
        {
            base.AnimateDeath(progress);
            float dt = Time.deltaTime;
            float k = DesertBossKit.Smooth(progress * 3f);
            if (body != null)
            {
                body.localPosition = new Vector3(0f, -0.9f * k, 0f);
                body.localRotation = Quaternion.Euler(6f * k, 0f, 20f * k);
            }
            for (int i = 0; i < legs.Length; i++)
            {
                if (legs[i] == null) continue;
                float side = i < legs.Length / 2 ? -1f : 1f;
                float twitch = Mathf.Sin(clock * 14f + i) * 8f * (1f - k);
                legs[i].localRotation = Quaternion.Euler(0f, 0f, side * (48f * k + twitch));
            }
            AnimateClaws(animDead, dt);
            AnimateTail(animDead, dt, true);
            if (dune != null && dune.gameObject.activeSelf) dune.gameObject.SetActive(false);
            if (furyGlow != null && furyGlow.activeSelf) furyGlow.SetActive(false);
            if (!tornadoesCut)
            {
                tornadoesCut = true;
                for (int i = 0; i < tornadoes.Count; i++)
                {
                    TornadoView tornado = tornadoes[i];
                    tornado.duration = Mathf.Min(tornado.duration, tornado.age + 0.2f);
                    tornadoes[i] = tornado;
                }
            }
            UpdateTornadoes(dt);
        }

        void AnimateBody(byte state)
        {
            if (body == null) return;
            float bob = Mathf.Sin(clock * 1.4f) * 0.1f + Mathf.Abs(Mathf.Sin(gait * Mathf.PI * 2f)) * 0.18f * walkBlend;
            float pitch = -10f * roarBlend;
            float roll = Mathf.Sin(gait * Mathf.PI * 2f) * 1.5f * walkBlend;
            float time = animStateTime;
            switch (state)
            {
                case stateTailWindup:
                    pitch = -4f * DesertBossKit.Smooth(time / 0.6f);
                    break;
                case stateTailStrike:
                    pitch = 7f * DesertBossKit.Pulse(time, 0.08f, 0.6f);
                    break;
                case stateClawWindup:
                    pitch = -5f * DesertBossKit.Smooth(time / 0.5f);
                    break;
                case stateClawSweep:
                    pitch = 4f * DesertBossKit.Pulse(time, 0.1f, 0.5f);
                    roll = Mathf.Sin(time * 9f) * 2f;
                    break;
                case stateBurrow:
                case stateUnderground:
                    pitch = 9f;
                    roll = Mathf.Sin(clock * 22f) * 2.5f;
                    break;
                case stateEmerge:
                    pitch = -14f * DesertBossKit.Pulse(time, 0.2f, 0.8f);
                    break;
                case stateSummon:
                case stateFury:
                    pitch = -15f * DesertBossKit.Smooth(time / 0.5f) + Mathf.Sin(clock * 18f) * 1.2f;
                    break;
            }
            body.localPosition = new Vector3(0f, bob, 0f);
            body.localRotation = Quaternion.Euler(pitch, 0f, roll);
        }

        void AnimateLegs(byte state)
        {
            int half = Mathf.Max(1, legs.Length / 2);
            bool digging = state == stateBurrow || state == stateUnderground || isIntro;
            float dt = Time.deltaTime;
            planted = Mathf.MoveTowards(planted, digging ? 0f : 1f, dt * 4f);
            TrackSides(7.5f, strideLength, dt);
            for (int i = 0; i < legs.Length; i++)
            {
                Transform leg = legs[i];
                if (leg == null) continue;
                float side = i < half ? -1f : 1f;
                int index = i % half;
                float swing = LegStep(i / half, index, index * 0.06f, out float raise) * 15f;
                float lift = 0f;
                if (digging)
                {
                    lift = 12f + Mathf.Sin(clock * 16f + i * 1.3f) * 16f;
                    swing = Mathf.Cos(clock * 16f + i * 1.3f) * 14f;
                }
                leg.localRotation = Quaternion.Euler(0f, -side * swing, side * lift);
                PlantLeg(i, leg, new Vector3(side * 5.57f, -2.81f, 1.6f - index * 1.1f), raise * 1.5f, planted);
            }
        }

        void AnimateClaws(byte state, float dt)
        {
            float time = animStateTime;
            for (int i = 0; i < claws.Length; i++)
            {
                Transform claw = claws[i];
                if (claw == null) continue;
                float side = i == 0 ? -1f : 1f;
                float turn = side * Mathf.Sin(clock * 0.9f + i) * 4f;
                float pitch = Mathf.Sin(clock * 1.1f + i * 2f) * 3f - 20f * roarBlend;
                float open = 12f + Mathf.Sin(clock * 2f + i) * 8f + 30f * roarBlend;
                float rate = 10f;
                switch (state)
                {
                    case stateClawWindup:
                        turn = side * 38f;
                        pitch = -24f;
                        open = 46f;
                        rate = 7f;
                        break;
                    case stateClawSweep:
                        turn = -side * 34f;
                        pitch = 9f;
                        open = 0f;
                        rate = 26f;
                        break;
                    case stateTailWindup:
                        pitch = -8f;
                        open = 26f;
                        break;
                    case stateSummon:
                    case stateFury:
                        turn = side * (24f + Mathf.Sin(clock * 7f + i) * 8f);
                        pitch = -42f;
                        open = 30f + Mathf.Sin(clock * 14f + i * 1.7f) * 22f;
                        break;
                    case stateBurrow:
                    case stateUnderground:
                        turn = -side * 10f;
                        pitch = 18f;
                        open = 4f;
                        break;
                    case stateEmerge:
                        turn = side * 30f * DesertBossKit.Pulse(time, 0.2f, 0.8f);
                        pitch = -35f * DesertBossKit.Pulse(time, 0.2f, 0.8f);
                        open = 40f;
                        break;
                    case animDead:
                        turn = side * 30f;
                        pitch = 20f;
                        open = 35f;
                        rate = 3f;
                        break;
                }
                claw.localRotation = Quaternion.Slerp(claw.localRotation, Quaternion.Euler(pitch, turn, 0f), 1f - Mathf.Exp(-rate * dt));
                if (i < pincers.Length && pincers[i] != null) pincers[i].localRotation = Quaternion.Slerp(pincers[i].localRotation, Quaternion.Euler(0f, -side * open, 0f), 1f - Mathf.Exp(-18f * dt));
            }
        }

        void AnimateTail(byte state, float dt, bool dead)
        {
            if (tailPose == null || tail.Length == 0) return;
            float[] goal = tailRest;
            float rate = 5f;
            float tremble = 0f;
            if (dead)
            {
                goal = tailLimp;
                rate = 2.2f;
            }
            else
            {
                switch (state)
                {
                    case stateTailWindup:
                        goal = tailCocked;
                        rate = 4.5f;
                        tremble = 2f;
                        break;
                    case stateTailStrike:
                        bool striking = animStateTime < 0.45f;
                        goal = striking ? tailStrike : tailRest;
                        rate = striking ? 28f : 4f;
                        break;
                    case stateBurrow:
                    case stateUnderground:
                    case stateSummon:
                    case stateFury:
                        goal = tailCocked;
                        rate = 3.5f;
                        tremble = 4f;
                        break;
                }
                tremble += 3f * roarBlend;
            }
            float k = 1f - Mathf.Exp(-rate * dt);
            for (int i = 0; i < tailPose.Length; i++)
            {
                float wanted = i < goal.Length ? goal[i] : tailPose[i];
                if (!dead) wanted += Mathf.Sin(clock * 1.2f + i * 0.55f) * 2.5f + Mathf.Sin(clock * 31f + i * 1.9f) * tremble;
                tailPose[i] = Mathf.Lerp(tailPose[i], wanted, k);
            }
            DesertBossKit.ApplyChain(tail, tailPose);
        }

        void AnimateDune(byte state)
        {
            if (dune == null) return;
            bool show = state == stateBurrow || state == stateUnderground || (state == stateEmerge && animStateTime < 0.35f);
            if (dune.gameObject.activeSelf != show) dune.gameObject.SetActive(show);
            if (!show) return;
            dune.SetPositionAndRotation(Ground(transform.position), Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
            float grow = state == stateBurrow ? DesertBossKit.Smooth(animStateTime / 1.1f) : 1f;
            dune.localScale = Vector3.one * (Mathf.Max(0.05f, grow) * (1f + Mathf.Sin(clock * 9f) * 0.06f));
        }

        void UpdateTornadoes(float dt)
        {
            for (int i = tornadoes.Count - 1; i >= 0; i--)
            {
                TornadoView tornado = tornadoes[i];
                tornado.age += dt;
                if (tornado.view == null || !tornado.view.gameObject.activeInHierarchy || tornado.age >= tornado.duration + 0.6f)
                {
                    if (tornado.view != null) Pools.Despawn(tornado.view.gameObject);
                    tornadoes.RemoveAt(i);
                    continue;
                }
                tornadoes[i] = tornado;
                float time = Mathf.Min(tornado.age, tornado.duration);
                Vector3 point = DesertBossKit.Ground(TornadoPoint(tornado.start, tornado.end, tornado.duration, tornado.seed, time));
                float envelope = Mathf.Clamp01(tornado.age / 0.6f) * Mathf.Clamp01((tornado.duration + 0.6f - tornado.age) / 0.8f);
                tornado.view.SetPositionAndRotation(point, Quaternion.Euler(0f, tornado.age * 400f, 0f));
                tornado.view.localScale = tornadoPrefab != null ? tornadoPrefab.transform.localScale * Mathf.Max(0.05f, envelope) : Vector3.one * envelope;
            }
        }

        public override void OnDestroy()
        {
            for (int i = 0; i < tornadoes.Count; i++)
            {
                if (tornadoes[i].view != null) Pools.Despawn(tornadoes[i].view.gameObject);
            }
            tornadoes.Clear();
            base.OnDestroy();
        }
    }
}
