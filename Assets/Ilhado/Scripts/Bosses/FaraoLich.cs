using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Ilhado
{
    public class FaraoLich : BossBase
    {
        public const int fxTeleport = 0;
        public const int fxCast = 1;
        public const int fxRise = 2;
        public const int fxFury = 3;
        public const int fxDeath = 4;
        public const int fxCount = 5;

        const byte stateVanish = 2;
        const byte stateAppear = 3;
        const byte stateCast = 4;
        const byte stateSummon = 5;
        const byte stateBeamWindup = 6;
        const byte stateBeam = 7;
        const byte stateDarkness = 8;
        const byte stateFury = 9;
        const string moveBlink = "piscada";
        const string moveOrbs = "orbes";
        const string moveMummies = "mumias";
        const string moveCurse = "maldicao";
        const string moveDarkness = "escuridao";

        public Transform body;
        public Transform head;
        public Transform[] arms = new Transform[0];
        public Transform staff;
        public Transform orb;
        public Transform robe;
        public Transform[] wraps = new Transform[0];
        public GameObject furyGlow;
        public GameObject beamPrefab;
        public GameObject darknessPrefab;
        public string minionId = "mumia";
        public int maxMinions = 2;
        public Color curseColor = new Color(0.62f, 0.3f, 1f, 1f);
        public Color glowColor = new Color(0.45f, 1f, 0.75f, 1f);
        public NetworkVariable<double> darknessStart = new NetworkVariable<double>(-1d);
        public NetworkVariable<Vector2> darknessSpin = new NetworkVariable<Vector2>();
        public float orbSpeed = 9f;
        public float beamLength = 42f;
        public float beamWidth = 3f;
        public float blinkRadius = 3.5f;
        public float darkSafeRadius = 10f;
        public float darkOrbit = 10f;
        public float darkSpinSpeed = 14f;
        public float darkDuration = 10f;
        public float darkWarning = 4.5f;
        public float darkRange = 32f;
        public float wallHeight = 14f;
        public float preferredRange = 16f;

        readonly List<PlayerAgent> marks = new List<PlayerAgent>();
        readonly List<Vector3> spots = new List<Vector3>();
        NetworkTransform mover;
        bool enraged;
        bool primed;
        float blinkReady;
        float orbReady;
        float summonReady;
        float beamReady;
        float darknessReady;
        float orbitSign = 1f;
        bool darkActive;
        bool darkNoticed;
        Vector3 darkMiddle;
        float darkAngle;
        float darkSpin;
        double darkStart;
        Transform darkView;
        Quaternion[] wrapRest;

        bool fury => inPhaseTwo;

        protected override void OnBossSpawned()
        {
            if (IsServer) SnapToSurface();
        }

        protected override RavagePose ravagePose => new RavagePose(stateSummon, stateCast, fxRise, 2.4f, SfxId.Thunder);

        protected override IEnumerator ServerBrain()
        {
            if (invulnerable.Value) invulnerable.Value = false;
            if (!primed)
            {
                primed = true;
                float now = Time.time;
                blinkReady = now + 5f;
                orbReady = now;
                summonReady = now + 4f;
                beamReady = now + 7f;
                darknessReady = now;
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
            if (now >= blinkReady && (distance < 8f || Random.value < 0.3f) && CanRepeat(moveBlink)) return Blink(prey);
            if (enraged && now >= darknessReady && CanRepeat(moveDarkness)) return Darkness();
            if (now >= summonReady && summonCount < 1 && CanRepeat(moveMummies)) return Raise(prey);
            float beamWeight = now >= beamReady && distance < beamLength - 4f ? Fresh(moveCurse, 3f) : 0f;
            float orbWeight = now >= orbReady ? Fresh(moveOrbs, 3f) : 0f;
            float roll = Random.value * (beamWeight + orbWeight);
            if ((roll -= beamWeight) < 0f) return Curse(prey);
            if (orbWeight > 0f) return Orbs(prey);
            return Drift(prey, 1.2f);
        }

        IEnumerator Enrage()
        {
            Roar();
            SetAnimState(stateFury);
            PlayFx(fxFury, center, 2.5f);
            ShakePlayers(transform.position, 70f, 0.6f);
            PlaySound(SfxId.Thunder, center, 1f, 0.7f);
            yield return Wait(2.2f);
            SetAnimState(animIdle);
            darknessReady = 0f;
        }

        IEnumerator Drift(PlayerAgent prey, float seconds)
        {
            SetAnimState(animMove);
            if (Random.value < 0.25f) orbitSign = -orbitSign;
            float time = 0f;
            while (time < seconds && isAlive && prey != null && prey.isAlive)
            {
                float dt = Time.deltaTime;
                time += dt;
                Vector3 hub = prey.transform.position;
                Vector3 away = DesertBossKit.PlanarDirection(hub, transform.position, -forward);
                Vector3 goal = hub + DesertBossKit.Rotate(away, 25f * orbitSign) * preferredRange;
                MoveTowards(goal, 0.85f, dt);
                FaceTowards(hub, dt);
                yield return null;
            }
            SetAnimState(animIdle);
        }

        IEnumerator Blink(PlayerAgent prey)
        {
            BeginMove(moveBlink);
            float windup = Mathf.Max(1.2f, CircleEscape(blinkRadius));
            Vector3 destination = PickBlink(prey);
            SetAnimState(stateVanish);
            PlayFx(fxTeleport, center, 2f);
            PlaySound(SfxId.Zap, center, 1f, 0.5f);
            TelegraphCircle(destination, blinkRadius, windup, curseColor);
            yield return Wait(windup - 0.45f);
            if (!isAlive) yield break;
            invulnerable.Value = true;
            yield return Wait(0.2f);
            Place(destination + Vector3.up * hoverHeight);
            yield return Wait(0.25f);
            if (!isAlive) yield break;
            invulnerable.Value = false;
            SetAnimState(stateAppear);
            if (prey != null) SnapFace(prey.transform.position);
            DamageCircle(destination, blinkRadius, Hit(0.6f), false, 6f);
            PlayFx(fxTeleport, destination + Vector3.up * 5f, 2.2f);
            PlaySound(SfxId.Zap, destination, 1f, 0.7f);
            ShakePlayers(destination, 25f, 0.3f);
            yield return Wait(0.55f);
            SetAnimState(animIdle);
            yield return Recover(1.6f, 1.1f);
            blinkReady = Time.time + (enraged ? 6f : 9f);
        }

        Vector3 PickBlink(PlayerAgent prey)
        {
            Vector3 avoid = prey != null ? prey.transform.position : transform.position;
            Vector3 best = Ground(arena);
            float bestScore = float.MinValue;
            for (int i = 0; i < 10; i++)
            {
                Vector3 candidate = Ground(ClampToLeash(arena + DesertBossKit.Rotate(Vector3.forward, Random.Range(0f, 360f)) * Random.Range(8f, 22f)));
                float fromPrey = PlanarDistance(candidate, avoid);
                float fromSelf = PlanarDistance(candidate, transform.position);
                float score = -Mathf.Abs(fromPrey - preferredRange) + Mathf.Min(fromSelf, 15f) * 0.3f;
                if (score <= bestScore) continue;
                bestScore = score;
                best = candidate;
            }
            return FindStandSpot(best, arena, 10f, false, true);
        }

        IEnumerator Orbs(PlayerAgent prey)
        {
            yield return TurnTowardsTarget(0.4f);
            if (prey == null || !prey.isAlive) yield break;
            BeginMove(moveOrbs);
            SetAnimState(stateCast);
            PlayFx(fxCast, OrbPosition(), 1f);
            PlaySound(SfxId.Zap, OrbPosition(), 1f, 0.6f);
            yield return WaitFacingTarget(1f, 1f);
            if (!isAlive || prey == null) yield break;
            Vector3 origin = OrbPosition();
            Vector3 aim = prey.transform.position + Vector3.up * 1.1f - origin;
            var volley = new BossVolley
            {
                origin = origin,
                direction = aim.sqrMagnitude > 0.01f ? aim.normalized : forward,
                count = enraged ? 6 : 4,
                spreadDegrees = 70f,
                speed = orbSpeed,
                damage = Hit(0.45f),
                color = glowColor,
                homing = 0.7f,
                size = 1.5f,
                lifetime = 6f,
                knockback = 3f,
                forceOrbs = true
            };
            FireVolley(volley);
            PlayFx(fxCast, origin, 1.5f);
            PlaySound(SfxId.Laser, origin, 1f, 0.5f);
            yield return Wait(0.5f);
            SetAnimState(animIdle);
            yield return Recover(1.7f, 1.2f);
            orbReady = Time.time + (enraged ? 0.5f : 1.5f);
        }

        IEnumerator Raise(PlayerAgent prey)
        {
            BeginMove(moveMummies);
            SetAnimState(stateSummon);
            int count = Mathf.Min(2, maxMinions - summonCount);
            float windup = CircleEscape(2f);
            Vector3 focus = prey != null ? Vector3.Lerp(transform.position, prey.transform.position, 0.5f) : arena;
            spots.Clear();
            for (int i = 0; i < count; i++)
            {
                Vector3 spot = Ground(ClampToLeash(focus + DesertBossKit.Rotate(Vector3.forward, Random.Range(0f, 360f)) * Random.Range(3f, 8f)));
                spots.Add(spot);
                TelegraphCircle(spot, 2f, windup, curseColor);
            }
            PlaySound(SfxId.EnemyGrowl, center, 1f, 0.5f);
            yield return Wait(windup);
            if (!isAlive) yield break;
            for (int i = 0; i < spots.Count; i++)
            {
                PlayFx(fxRise, spots[i], 1.2f);
                DamageCircle(spots[i], 2f, Hit(0.4f), false, 6f);
                Summon(minionId, spots[i]);
            }
            yield return Wait(0.5f);
            SetAnimState(animIdle);
            yield return Recover(1.6f, 1.2f);
            summonReady = Time.time + (enraged ? 22f : 28f);
        }

        IEnumerator Curse(PlayerAgent prey)
        {
            yield return TurnTowardsTarget(0.4f);
            if (prey == null || !prey.isAlive) yield break;
            BeginMove(moveCurse);
            int beams = enraged && !darkActive ? 3 : 1;
            Vector3 from = Ground(transform.position);
            Vector3 direction = DesertBossKit.PlanarDirection(from, prey.transform.position, forward);
            float windup = Mathf.Max(enraged ? 1.2f : 1.35f, LineEscape(beamWidth));
            SetAnimState(stateBeamWindup);
            spots.Clear();
            for (int i = 0; i < beams; i++)
            {
                Vector3 line = DesertBossKit.Rotate(direction, (i - (beams - 1) * 0.5f) * 24f);
                Vector3 end = Ground(from + line * beamLength);
                spots.Add(end);
                TelegraphLine(from, end, beamWidth, windup, curseColor);
            }
            PlaySound(SfxId.Zap, OrbPosition(), 1f, 0.35f);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(stateBeam);
            Vector3 source = OrbPosition();
            for (int i = 0; i < spots.Count; i++)
            {
                DamageLine(from, spots[i], beamWidth, Hit(1.15f), true, 6f);
                BeamRpc(source, spots[i] + Vector3.up * 1.2f);
            }
            PlaySound(SfxId.Laser, source, 1f, 0.4f);
            ShakePlayers(from, 40f, 0.35f);
            yield return Wait(0.5f);
            SetAnimState(animIdle);
            yield return Recover(1.8f, 1.3f);
            beamReady = Time.time + (enraged ? 0.5f : 1.5f);
        }

        IEnumerator Darkness()
        {
            BeginMove(moveDarkness);
            SetAnimState(stateDarkness);
            PlaySound(SfxId.Thunder, center, 1f, 0.6f);
            float startAngle = Random.Range(0f, 360f);
            float spin = (Random.value < 0.5f ? -1f : 1f) * darkSpinSpeed;
            double start = NetTime() + darkWarning;
            darknessStart.Value = start;
            darknessSpin.Value = new Vector2(startAngle, spin);
            DarknessRpc(arena, startAngle, spin, start);
            StartCoroutine(DarknessRoutine(arena, startAngle, spin, start));
            yield return Wait(1.6f);
            SetAnimState(animIdle);
            yield return Recover(1.6f, 1.4f);
            darknessReady = Time.time + darkDuration + darkWarning + 16f;
        }

        IEnumerator DarknessRoutine(Vector3 middle, float startAngle, float spin, double start)
        {
            while (isAlive && NetTime() < start) yield return null;
            float tick = 0f;
            while (isAlive)
            {
                float elapsed = (float)(NetTime() - start);
                if (elapsed >= darkDuration) yield break;
                tick -= Time.deltaTime;
                if (tick <= 0f)
                {
                    tick = 0.5f;
                    Vector3 safe = SafeCenter(middle, startAngle, spin, elapsed);
                    CollectTargets(marks);
                    for (int i = 0; i < marks.Count; i++)
                    {
                        PlayerAgent player = marks[i];
                        if (PlanarDistance(player.transform.position, middle) > darkRange) continue;
                        if (PlanarDistance(player.transform.position, safe) <= darkSafeRadius) continue;
                        BurnPlayer(player, Hit(0.1f), safe);
                    }
                    marks.Clear();
                }
                yield return null;
            }
        }

        Vector3 SafeCenter(Vector3 middle, float startAngle, float spin, float elapsed)
        {
            float angle = (startAngle + spin * elapsed) * Mathf.Deg2Rad;
            return Ground(middle + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * darkOrbit);
        }

        double NetTime()
        {
            NetworkManager manager = NetworkManager;
            return manager != null && manager.IsListening ? manager.ServerTime.Time : Time.timeAsDouble;
        }

        Vector3 OrbPosition() => orb != null ? orb.position : center + Vector3.up * 2f;

        void Place(Vector3 position)
        {
            if (mover == null) mover = GetComponent<NetworkTransform>();
            if (mover != null && IsSpawned) mover.Teleport(position, transform.rotation, transform.localScale);
            else transform.position = position;
        }

        float Hit(float factor) => baseDamage * factor;

        protected override void OnIdle(bool returningHome)
        {
            SetAnimState(returningHome ? animMove : animIdle);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void BeamRpc(Vector3 from, Vector3 to)
        {
            if (beamPrefab == null || !DesertBossKit.canRender) return;
            Vector3 delta = to - from;
            if (delta.sqrMagnitude < 0.01f) return;
            GameObject instance = Vfx.Spawn(beamPrefab, from, Quaternion.LookRotation(delta.normalized));
            if (instance == null) return;
            Vector3 scale = beamPrefab.transform.localScale;
            instance.transform.localScale = new Vector3(scale.x, scale.y, delta.magnitude);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void DarknessRpc(Vector3 middle, float startAngle, float spin, double start)
        {
            BeginDarkness(middle, startAngle, spin, start);
        }

        void BeginDarkness(Vector3 middle, float startAngle, float spin, double start)
        {
            if (darkActive && darkStart == start) return;
            darkMiddle = middle;
            darkAngle = startAngle;
            darkSpin = spin;
            darkStart = start;
            darkActive = true;
            darkNoticed = false;
        }

        void UpdateDarkness(bool dead)
        {
            if (!darkActive) return;
            float elapsed = (float)(NetTime() - darkStart);
            if (dead || elapsed > darkDuration + 1.2f)
            {
                darkActive = false;
                if (darkView != null) Pools.Despawn(darkView.gameObject);
                darkView = null;
                return;
            }
            if (!darkNoticed)
            {
                darkNoticed = true;
                PlayerAgent local = Game.localPlayer;
                if (local != null && PlanarDistance(local.transform.position, darkMiddle) < darkRange) GameEvents.Notify("A escuridão do Faraó se aproxima! Fique dentro do círculo de luz!", curseColor);
            }
            if (darknessPrefab == null || !DesertBossKit.canRender) return;
            if (darkView == null || !darkView.gameObject.activeInHierarchy)
            {
                GameObject instance = Pools.Spawn(darknessPrefab, darkMiddle, Quaternion.identity);
                darkView = instance != null ? instance.transform : null;
                if (darkView == null) return;
            }
            Vector3 safe = SafeCenter(darkMiddle, darkAngle, darkSpin, Mathf.Clamp(elapsed, 0f, darkDuration));
            float closing = elapsed < 0f ? DesertBossKit.Smooth(1f + elapsed / Mathf.Max(0.1f, darkWarning)) : 1f;
            float opening = elapsed > darkDuration ? DesertBossKit.Smooth((elapsed - darkDuration) / 1.2f) : 0f;
            float size = Mathf.Lerp(darkRange * 0.6f, darkSafeRadius, closing) + opening * darkRange * 0.5f;
            float tall = wallHeight * (1f - opening);
            darkView.SetPositionAndRotation(safe, Quaternion.Euler(0f, clock * 12f, 0f));
            darkView.localScale = new Vector3(size, Mathf.Max(0.05f, tall), size);
        }

        protected override void ClientAnimate(float dt)
        {
            if (animState.Value == animDead) return;
            byte state = animState.Value;
            AnimateBody(state, dt, 0f);
            AnimateArms(state, dt, 0f);
            if (!darkActive && darknessStart.Value > 0d && NetTime() < darknessStart.Value + darkDuration) BeginDarkness(arena, darknessSpin.Value.x, darknessSpin.Value.y, darknessStart.Value);
            UpdateDarkness(false);
            bool glowing = fury;
            if (furyGlow != null && furyGlow.activeSelf != glowing) furyGlow.SetActive(glowing);
        }

        protected override void AnimateDeath(float progress)
        {
            base.AnimateDeath(progress);
            float dt = Time.deltaTime;
            float k = DesertBossKit.Smooth(progress * 2.5f);
            AnimateBody(animDead, dt, k);
            AnimateArms(animDead, dt, k);
            UpdateDarkness(true);
            if (furyGlow != null && furyGlow.activeSelf) furyGlow.SetActive(false);
        }

        void AnimateBody(byte state, float dt, float dead)
        {
            float time = animStateTime;
            float scale = 1f;
            float spinAngle = 0f;
            float lean = Mathf.Sin(clock * 0.8f) * 2f - 8f * roarBlend;
            float bob = Mathf.Sin(clock * 1.3f) * 0.35f;
            switch (state)
            {
                case stateVanish:
                    scale = 1f - DesertBossKit.Smooth(time / 0.55f);
                    spinAngle = time * 900f;
                    break;
                case stateAppear:
                    scale = DesertBossKit.Smooth(time / 0.35f);
                    spinAngle = (1f - scale) * 360f;
                    break;
                case animMove:
                    lean += 6f;
                    break;
                case stateCast:
                    lean -= 5f * DesertBossKit.Smooth(time / 0.5f);
                    break;
                case stateBeamWindup:
                    lean -= 8f;
                    bob -= 0.8f * DesertBossKit.Smooth(time / 0.6f);
                    break;
                case stateBeam:
                    lean += 6f * DesertBossKit.Pulse(time, 0.06f, 0.6f);
                    bob -= 0.8f;
                    break;
                case stateSummon:
                case stateDarkness:
                case stateFury:
                    lean -= 12f * DesertBossKit.Smooth(time / 0.6f);
                    bob += 0.8f * DesertBossKit.Smooth(time / 0.8f);
                    break;
                case animDead:
                    lean = -20f * dead;
                    bob = -0.5f * dead;
                    break;
            }
            if (body != null)
            {
                body.localPosition = new Vector3(0f, bob, 0f);
                body.localRotation = Quaternion.Euler(lean, spinAngle, 0f);
                body.localScale = Vector3.one * Mathf.Max(0.02f, scale);
            }
            if (robe != null) robe.localRotation = Quaternion.Euler(Mathf.Sin(clock * 1.1f) * 4f - lean * 0.4f, 0f, Mathf.Sin(clock * 0.9f) * 3f);
            if (wrapRest == null) wrapRest = System.Array.ConvertAll(wraps, wrap => wrap != null ? wrap.localRotation : Quaternion.identity);
            for (int i = 0; i < wraps.Length; i++)
            {
                if (wraps[i] == null) continue;
                float sway = Mathf.Sin(clock * (1.6f + i * 0.13f) + i * 1.7f);
                wraps[i].localRotation = wrapRest[i] * Quaternion.Euler(sway * 12f - lean * 0.6f + 10f * dead, 0f, Mathf.Cos(clock * 1.3f + i) * 8f);
            }
            if (head != null)
            {
                float tilt = state == stateFury || state == stateDarkness ? -25f * DesertBossKit.Smooth(time / 0.5f) : Mathf.Sin(clock * 0.6f) * 4f;
                if (state == animDead) tilt = -35f * dead;
                head.localRotation = Quaternion.Slerp(head.localRotation, Quaternion.Euler(tilt - 18f * roarBlend, Mathf.Sin(clock * 0.45f) * 10f, 0f), 1f - Mathf.Exp(-6f * dt));
            }
            if (orb != null)
            {
                float charge = state == stateCast || state == stateBeamWindup || state == stateBeam ? 0.5f : 0f;
                orb.localScale = Vector3.one * (1f + Mathf.Sin(clock * 4f) * 0.1f + charge + Mathf.Sin(clock * 30f) * 0.08f * charge);
            }
        }

        void AnimateArms(byte state, float dt, float dead)
        {
            float time = animStateTime;
            for (int i = 0; i < arms.Length; i++)
            {
                Transform arm = arms[i];
                if (arm == null) continue;
                float side = i == 0 ? -1f : 1f;
                bool staffArm = i == 0;
                float pitch = staffArm ? -22f : -8f + Mathf.Sin(clock * 1.4f) * 6f;
                float roll = side * (8f + Mathf.Sin(clock * 1.1f + i) * 3f);
                float rate = 6f;
                switch (state)
                {
                    case stateCast:
                        pitch = staffArm ? -60f : -88f;
                        roll = side * 6f;
                        rate = 9f;
                        break;
                    case stateSummon:
                        pitch = -150f + Mathf.Sin(clock * 6f + i) * 8f;
                        roll = side * 22f;
                        rate = 5f;
                        break;
                    case stateBeamWindup:
                        pitch = staffArm ? -92f : 18f;
                        roll = staffArm ? side * 4f : side * 20f;
                        rate = 7f;
                        break;
                    case stateBeam:
                        pitch = staffArm ? -80f : 22f;
                        rate = 14f;
                        break;
                    case stateVanish:
                        pitch = -45f;
                        roll = -side * 30f;
                        rate = 10f;
                        break;
                    case stateDarkness:
                    case stateFury:
                        pitch = -55f + Mathf.Sin(clock * 9f + i) * 6f;
                        roll = side * 72f;
                        rate = 5f;
                        break;
                    case animDead:
                        pitch = -30f * dead;
                        roll = side * 60f * dead;
                        rate = 3f;
                        break;
                }
                pitch -= 40f * roarBlend;
                roll += side * 30f * roarBlend;
                arm.localRotation = Quaternion.Slerp(arm.localRotation, Quaternion.Euler(pitch, 0f, roll), 1f - Mathf.Exp(-rate * dt));
            }
            if (staff != null) staff.localRotation = Quaternion.Euler(state == stateBeamWindup || state == stateBeam ? 70f : 0f, 0f, 0f);
        }

        public override void OnDestroy()
        {
            if (darkView != null) Pools.Despawn(darkView.gameObject);
            darkView = null;
            darkActive = false;
            base.OnDestroy();
        }
    }
}
