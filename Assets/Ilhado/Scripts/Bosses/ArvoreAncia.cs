using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class ArvoreAncia : BossBase
    {
        const byte animRootWindup = 2;
        const byte animRootErupt = 3;
        const byte animThrowWindup = 4;
        const byte animThrow = 5;
        const byte animSummon = 6;
        const byte animStompWindup = 7;
        const byte animStomp = 8;
        const byte animIgnite = 9;
        const byte tagLog = 1;
        const float rootStep = 2.4f;
        const string moveRoots = "raizes";
        const string moveLogs = "troncos";
        const string moveStomp = "pisada";
        const string moveSummon = "mudas";
        const string moveFire = "fogo";

        public Transform canopy;
        public Transform legLeft;
        public Transform legRight;
        public Transform footLeft;
        public Transform footRight;
        public Transform armLeft;
        public Transform armRight;
        public Transform forearmLeft;
        public Transform forearmRight;
        public Transform eyes;
        public Renderer[] canopyRenderers = new Renderer[0];
        public GameObject saplingPrefab;
        public string fallbackMinion = "pulga";
        public float rootWidth = 3.2f;
        public float rootDamage = 0.75f;
        public float stompRadius = 8.5f;
        public float thornRadius = 24f;
        public float firePatchRadius = 3.6f;
        public float firePatchInterval = 14f;
        public Color thornColor = new Color(0.45f, 0.85f, 0.3f, 1f);
        public Color fireColor = new Color(1f, 0.45f, 0.1f, 1f);
        public Color logColor = new Color(0.55f, 0.36f, 0.2f, 1f);
        public Color burningTint = new Color(1f, 0.6f, 0.4f, 1f);
        public int fxRoot;
        public int fxLog = 1;
        public int fxLeaves = 2;
        public int fxFire = 3;
        public int fxThorns = 4;

        readonly List<PlayerAgent> picks = new List<PlayerAgent>(8);
        readonly List<PlayerAgent> struck = new List<PlayerAgent>(8);
        readonly List<Vector3> starts = new List<Vector3>(4);
        readonly List<Vector3> directions = new List<Vector3>(4);
        readonly List<float> lengths = new List<float>(4);
        readonly List<Vector3> patches = new List<Vector3>(8);
        Quaternion legLeftRest;
        Quaternion legRightRest;
        Quaternion armLeftRest;
        Quaternion armRightRest;
        Quaternion forearmLeftRest;
        Quaternion forearmRightRest;
        Quaternion canopyRest;
        Vector3 eyesRest = Vector3.one;
        Vector3 armLeftPose;
        Vector3 armRightPose;
        Vector3 legLeftPose;
        Vector3 legRightPose;
        float lean;
        bool posed;
        bool burning;
        bool ignitePending;
        bool felled;
        float stride;
        float lastStep;
        float emberTimer;
        float nextSummon;
        float nextFire;

        protected override void OnPhaseChanged(int newPhase)
        {
            if (newPhase > 0) ignitePending = true;
        }

        protected override RavagePose ravagePose => new RavagePose(animStompWindup, animStomp, fxThorns, 2.2f, SfxId.BossSlam, inPhaseTwo);

        protected override IEnumerator ServerBrain()
        {
            if (ignitePending)
            {
                yield return Ignite();
                yield break;
            }
            if (target == null) yield break;
            if (DistanceToTarget() > 26f && Random.value < 0.5f) yield return Chase(3f, 18f);
            if (!isAlive || target == null) yield break;
            float distance = DistanceToTarget();
            float fireWeight = inPhaseTwo && Time.time >= nextFire ? Fresh(moveFire, 2.5f) : 0f;
            float summonWeight = Time.time >= nextSummon && summonCount < 2 ? Fresh(moveSummon, 1.4f) : 0f;
            float stompWeight = distance < 14f ? Fresh(moveStomp, 4f) : 0f;
            float rootWeight = Fresh(moveRoots, 2.6f);
            float logWeight = Fresh(moveLogs, 2.6f);
            float roll = Random.value * (fireWeight + summonWeight + stompWeight + rootWeight + logWeight);
            if ((roll -= fireWeight) < 0f) yield return FirePatches();
            else if ((roll -= summonWeight) < 0f) yield return SummonSaplings();
            else if ((roll -= stompWeight) < 0f) yield return Stomp();
            else if ((roll -= rootWeight) < 0f) yield return RootLines();
            else yield return ThrowLogs();
            SetAnimState(animIdle);
            yield return WaitFacingTarget(inPhaseTwo ? 0.25f : 0.5f, 1f);
        }

        IEnumerator RootLines()
        {
            BeginMove(moveRoots);
            float windup = Mathf.Max(1.3f, LineEscape(rootWidth));
            yield return TurnTowardsTarget(0.6f);
            if (!isAlive) yield break;
            CollectTargets(picks);
            PlayerAgent main = target;
            if (main != null)
            {
                picks.Remove(main);
                picks.Insert(0, main);
            }
            int lines = Mathf.Min(picks.Count, inPhaseTwo ? 4 : 3);
            if (lines == 0) yield break;
            starts.Clear();
            directions.Clear();
            lengths.Clear();
            Vector3 origin = Ground(transform.position + forward * 3f);
            float longest = 0f;
            for (int i = 0; i < lines; i++)
            {
                Vector3 goal = picks[i].transform.position;
                Vector3 direction = goal - origin;
                direction.y = 0f;
                if (direction.sqrMagnitude < 1f) direction = forward;
                direction.Normalize();
                float length = Mathf.Clamp(PlanarDistance(goal, origin) + 6f, 12f, 45f);
                Vector3 end = Ground(ClampToLeash(origin + direction * length));
                length = PlanarDistance(end, origin);
                starts.Add(origin);
                directions.Add(direction);
                lengths.Add(length);
                longest = Mathf.Max(longest, length);
                TelegraphLine(origin, end, rootWidth, windup, telegraphColor, length / rootStep * 0.06f);
            }
            SetAnimState(animRootWindup);
            PlaySound(SfxId.Burrow, origin, 1f, 0.55f);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(animRootErupt);
            ShakePlayers(origin, 50f, 0.5f);
            struck.Clear();
            for (int i = 0; i < starts.Count; i++) RootLineRpc(starts[i], directions[i], lengths[i]);
            for (float d = rootStep; d <= longest + 0.01f && isAlive; d += rootStep)
            {
                for (int i = 0; i < starts.Count; i++)
                {
                    if (d > lengths[i]) continue;
                    RootHits(Ground(starts[i] + directions[i] * d));
                }
                yield return Wait(0.055f);
            }
            struck.Clear();
            yield return Recover(1.7f, 1.2f);
        }

        void RootHits(Vector3 point)
        {
            List<PlayerAgent> players = Game.players;
            float reach = rootWidth * 0.5f + 0.4f;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || struck.Contains(player)) continue;
                Vector3 feet = player.transform.position;
                if (Mathf.Abs(feet.y - point.y) > 3f || PlanarDistance(feet, point) > reach) continue;
                struck.Add(player);
                HitPlayer(player, baseDamage * rootDamage, point - Vector3.up, 7f);
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void RootLineRpc(Vector3 start, Vector3 direction, float length)
        {
            if (fx == null || fxRoot < 0 || fxRoot >= fx.Length || fx[fxRoot] == null) return;
            StartCoroutine(RootLineFx(start, direction, length));
        }

        IEnumerator RootLineFx(Vector3 start, Vector3 direction, float length)
        {
            var step = new WaitForSeconds(0.055f);
            for (float d = rootStep; d <= length + 0.01f && isAlive; d += rootStep)
            {
                BossFx.Spawn(fx[fxRoot], Ground(start + direction * d), Quaternion.identity, 1f);
                yield return step;
            }
        }

        IEnumerator ThrowLogs()
        {
            BeginMove(moveLogs);
            yield return TurnTowardsTarget(0.6f);
            int throws = inPhaseTwo ? 2 : 1;
            for (int i = 0; i < throws && isAlive; i++)
            {
                SetAnimState(animThrowWindup);
                yield return WaitFacingTarget(i == 0 ? 0.9f : 1.2f, 1.5f);
                if (!isAlive) yield break;
                SetAnimState(animThrow);
                Vector3 hand = transform.position + transform.rotation * new Vector3(3.5f, 15f, 2f);
                PlayerAgent mark = i == 0 ? target : RandomTarget();
                Vector3 aim = i == 0 || mark == null ? PredictTargetPosition(0.6f) : Ground(mark.transform.position);
                var volley = new BossVolley { damage = baseDamage * 1.05f, gravity = 1.3f, color = logColor, size = 2.2f, splashRadius = 4.2f, lifetime = 12f, knockback = 8f, tag = tagLog };
                Lob(hand, aim, 8f, volley, true);
                PlaySound(SfxId.Throw, hand, 1f, 0.5f);
                yield return Wait(0.4f);
            }
            SetAnimState(animIdle);
            yield return Recover(1.8f, 1.5f);
        }

        protected override void OnOrbImpact(byte tag, Vector3 point, bool onGround)
        {
            if (tag != tagLog) return;
            PlayFx(fxLog, point, 1.6f);
            ShakePlayers(point, 30f, 0.35f);
            PlaySound(SfxId.ChopWood, point, 1f, 0.55f);
            if (inPhaseTwo && onGround)
            {
                HazardZone(point, 3.2f, 5f, baseDamage * 0.14f, 0f, fireColor);
                FireSystem.ServerBlaze(point, 2.8f, 5f);
            }
        }

        IEnumerator SummonSaplings()
        {
            BeginMove(moveSummon);
            nextSummon = Time.time + (inPhaseTwo ? 26f : 32f);
            SetAnimState(animSummon);
            PlaySound(SfxId.EnemyGrowl, center, 1f, 0.45f);
            yield return Wait(1.2f);
            if (!isAlive) yield break;
            int count = inPhaseTwo ? 3 : 2;
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < count; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, start + i * 360f / count, 0f) * Vector3.forward;
                Vector3 point = Ground(transform.position + direction * (radius + Random.Range(4f, 9f)));
                PlayFx(fxLeaves, point, 1.3f);
                if (saplingPrefab != null) Summon(saplingPrefab, point);
                else Summon(fallbackMinion, point);
            }
            yield return Recover(1.6f, 1.2f);
        }

        IEnumerator Stomp()
        {
            BeginMove(moveStomp);
            Vector3 origin = transform.position;
            float windup = Mathf.Max(1.4f, BodyCircleEscape(stompRadius, 0f));
            TelegraphCircle(origin, stompRadius, windup);
            SetAnimState(animStompWindup);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(animStomp);
            DamageCircle(origin, stompRadius, baseDamage * 1.1f, false, 9f);
            Shockwave(origin, thornRadius, inPhaseTwo ? 11f : 10f, baseDamage * 0.5f, thornColor);
            PlayFx(fxThorns, origin, 2.5f);
            ShakePlayers(origin, 70f, 0.85f);
            PlaySound(SfxId.BossSlam, origin, 1f, 0.65f);
            yield return Wait(0.3f);
            SetAnimState(animIdle);
            yield return Recover(2f, 1.4f);
        }

        IEnumerator Ignite()
        {
            ignitePending = false;
            SetAnimState(animIgnite);
            Roar();
            PlayFx(fxFire, center + Vector3.up * 6f, 3f);
            ShakePlayers(transform.position, 80f, 0.7f);
            yield return Wait(1.6f);
            SetAnimState(animIdle);
            if (isAlive) yield return FirePatches();
        }

        IEnumerator FirePatches()
        {
            BeginMove(moveFire);
            nextFire = Time.time + firePatchInterval;
            SetAnimState(animSummon);
            CollectTargets(picks);
            patches.Clear();
            float windup = Mathf.Max(1.5f, CircleEscape(firePatchRadius));
            for (int i = 0; i < picks.Count && i < 3; i++) TryPatch(picks[i].transform.position, windup);
            for (int attempt = 0; attempt < 24 && patches.Count < 4; attempt++) TryPatch(RandomPointNear(TargetPosition(), 20f), windup);
            yield return Wait(windup);
            if (!isAlive) yield break;
            for (int i = 0; i < patches.Count; i++)
            {
                Vector3 point = patches[i];
                DamageCircle(point, firePatchRadius, baseDamage * 0.4f, true, 3f);
                HazardZone(point, firePatchRadius, 7f, baseDamage * 0.14f, 0f, fireColor);
                FireSystem.ServerBlaze(point, firePatchRadius * 0.9f, 7f);
                PlayFx(fxFire, point, 1.4f);
            }
            PlaySound(SfxId.Explosion, patches.Count > 0 ? patches[0] : center, 0.6f, 0.7f);
            patches.Clear();
            SetAnimState(animIdle);
            yield return Recover(1.6f, 1.2f);
        }

        void TryPatch(Vector3 spot, float windup)
        {
            Vector3 point = Ground(ClampToLeash(spot));
            for (int i = 0; i < patches.Count; i++)
            {
                if (PlanarDistance(patches[i], point) < firePatchRadius * 2.8f) return;
            }
            patches.Add(point);
            TelegraphCircle(point, firePatchRadius, windup, fireColor);
        }

        void CachePose()
        {
            if (posed) return;
            posed = true;
            if (legLeft != null) legLeftRest = legLeft.localRotation;
            if (legRight != null) legRightRest = legRight.localRotation;
            if (armLeft != null) armLeftRest = armLeft.localRotation;
            if (armRight != null) armRightRest = armRight.localRotation;
            if (forearmLeft != null) forearmLeftRest = forearmLeft.localRotation;
            if (forearmRight != null) forearmRightRest = forearmRight.localRotation;
            if (canopy != null) canopyRest = canopy.localRotation;
            if (eyes != null) eyesRest = eyes.localScale;
        }

        protected override void ClientAnimate(float dt)
        {
            if (visual == null) return;
            CachePose();
            byte state = animState.Value;
            float t = animStateTime;
            bool dead = state == animDead;
            float blend = 1f - Mathf.Exp(-10f * dt);
            float moving = dead ? 0f : speed01;
            Vector3 planar = velocity;
            planar.y = 0f;
            stride += (planar.magnitude + TurnPace(!dead && state == animIdle, 2f, dt)) * dt * 0.69f;
            StepFeet(stride + Mathf.PI, out float stepLeft, out float stepRight);
            float cycle = Mathf.Sin(stride);
            float swing = cycle * 26f * moving;
            float push = Mathf.Cos(stride);
            if (Mathf.Max(moving, turnStep) > 0.2f && Mathf.Sign(push) != Mathf.Sign(lastStep) && BossFx.canRender) Footstep(cycle > 0f ? legRight : legLeft);
            lastStep = push;
            var armL = new Vector3(-swing * 0.6f, 0f, -6f);
            var armR = new Vector3(swing * 0.6f, 0f, 6f);
            var legL = new Vector3(-stepLeft * 26f * moving, 0f, 0f);
            var legR = new Vector3(-stepRight * 26f * moving, 0f, 0f);
            float leanGoal = 4f * moving;
            float k;
            switch (state)
            {
                case animRootWindup:
                    k = Smooth(t / 1f);
                    armL = new Vector3(-160f * k, 0f, -25f * k);
                    armR = new Vector3(-160f * k, 0f, 25f * k);
                    leanGoal = -6f * k;
                    break;
                case animRootErupt:
                    k = 1f - Smooth(t / 0.9f);
                    armL = new Vector3(-30f - 20f * k, 0f, -10f);
                    armR = new Vector3(-30f - 20f * k, 0f, 10f);
                    leanGoal = 12f * k;
                    break;
                case animThrowWindup:
                    k = Smooth(t / 0.8f);
                    armR = new Vector3(-200f * k, 0f, 20f * k);
                    leanGoal = -7f * k;
                    break;
                case animThrow:
                    armR = new Vector3(Mathf.Lerp(-200f, -50f, Smooth(t / 0.18f)), 0f, 10f);
                    leanGoal = 9f;
                    break;
                case animSummon:
                    k = Smooth(t / 0.6f);
                    armL = new Vector3(-125f * k, 0f, -40f * k);
                    armR = new Vector3(-125f * k, 0f, 40f * k);
                    leanGoal = -5f * k + Mathf.Sin(clock * 9f) * 2f;
                    break;
                case animStompWindup:
                    k = Smooth(t / 0.9f);
                    legL = new Vector3(-55f * k, 0f, -6f * k);
                    armL = new Vector3(-40f * k, 0f, -30f * k);
                    armR = new Vector3(-40f * k, 0f, 30f * k);
                    leanGoal = -6f * k;
                    break;
                case animStomp:
                    legL = new Vector3(Mathf.Lerp(-55f, 0f, Smooth(t / 0.12f)), 0f, 0f);
                    leanGoal = 6f;
                    break;
                case animIgnite:
                    k = Smooth(t / 0.7f);
                    armL = new Vector3(-145f * k, 0f, -55f * k);
                    armR = new Vector3(-145f * k, 0f, 55f * k);
                    leanGoal = -12f * k;
                    break;
            }
            float roar = roarBlend;
            if (roar > 0f)
            {
                armL += new Vector3(-90f * roar, 0f, -30f * roar);
                armR += new Vector3(-90f * roar, 0f, 30f * roar);
                leanGoal -= 10f * roar;
            }
            if (dead)
            {
                armL = new Vector3(-20f, 0f, -35f);
                armR = new Vector3(-20f, 0f, 35f);
                legL = Vector3.zero;
                legR = Vector3.zero;
            }
            float fast = state == animThrow || state == animStomp || state == animRootErupt ? 1f - Mathf.Exp(-28f * dt) : blend;
            armLeftPose = Vector3.Lerp(armLeftPose, armL, fast);
            armRightPose = Vector3.Lerp(armRightPose, armR, fast);
            legLeftPose = Vector3.Lerp(legLeftPose, legL, Mathf.Lerp(fast, 1f, moving));
            legRightPose = Vector3.Lerp(legRightPose, legR, Mathf.Lerp(blend, 1f, moving));
            lean = Mathf.Lerp(lean, leanGoal, blend);
            if (armLeft != null) armLeft.localRotation = armLeftRest * Quaternion.Euler(armLeftPose);
            if (armRight != null) armRight.localRotation = armRightRest * Quaternion.Euler(armRightPose);
            if (legLeft != null) legLeft.localRotation = legLeftRest * Quaternion.Euler(legLeftPose);
            if (legRight != null) legRight.localRotation = legRightRest * Quaternion.Euler(legRightPose);
            float bend = -18f - Mathf.Abs(Mathf.Sin(clock * 0.8f)) * 6f;
            if (forearmLeft != null) forearmLeft.localRotation = forearmLeftRest * Quaternion.Euler(bend, 0f, 0f);
            if (forearmRight != null) forearmRight.localRotation = forearmRightRest * Quaternion.Euler(bend, 0f, 0f);
            visual.localRotation = Quaternion.Euler(lean, 0f, cycle * 2f * moving);
            if (!dead) PlantFeet(legLeft, legRight, footLeft, footRight, 1.2f, footPush * Mathf.Max(moving, turnStep) * 0.6f);
            if (canopy != null) canopy.localRotation = canopyRest * Quaternion.Euler(Mathf.Sin(clock * 0.9f) * 2f + Mathf.Sin(stride * 2f) * 2.5f * moving, 0f, Mathf.Sin(clock * 0.7f) * 2.5f);
            if (eyes != null)
            {
                float glow = dead ? Mathf.Max(0.05f, 1f - deathProgress * 1.5f) : 1f + Mathf.Sin(clock * 5f) * 0.08f + roar * 0.4f;
                eyes.localScale = new Vector3(eyesRest.x * glow, eyesRest.y * glow, eyesRest.z);
            }
            UpdateBurning(dt, dead);
        }

        void UpdateBurning(float dt, bool dead)
        {
            bool shouldBurn = inPhaseTwo && !dead;
            if (shouldBurn != burning)
            {
                burning = shouldBurn;
                for (int i = 0; i < canopyRenderers.Length; i++)
                {
                    if (canopyRenderers[i] != null) SetTint(canopyRenderers[i], burning ? burningTint : Color.white);
                }
            }
            if (!burning || !BossFx.canRender || canopy == null || fx == null || fxFire < 0 || fxFire >= fx.Length) return;
            emberTimer -= dt;
            if (emberTimer > 0f) return;
            emberTimer = Random.Range(0.35f, 0.7f);
            Vector3 point = canopy.position + new Vector3(Random.Range(-5f, 5f), Random.Range(2f, 6f), Random.Range(-5f, 5f));
            BossFx.Spawn(fx[fxFire], point, Quaternion.identity, 0.8f);
        }

        void Footstep(Transform foot)
        {
            Vector3 point = Ground(foot != null ? foot.position : transform.position);
            BossFx.Shake(point, 35f, 0.14f);
            BossFx.Sound(SfxId.BossSlam, point, 0.35f, 1.5f, 70f);
            BossFx library = BossFx.instance;
            if (library != null) BossFx.Spawn(library.dust, point, Quaternion.identity, 1.8f);
        }

        protected override void AnimateDeath(float progress)
        {
            if (rig == null) return;
            float fall = Mathf.Clamp01(progress * 2.4f);
            float eased = fall * fall;
            rig.localRotation = Quaternion.Euler(eased * 84f, 0f, eased * 6f);
            rig.localPosition = new Vector3(0f, -Mathf.Clamp01((progress - 0.75f) / 0.25f) * 3f, 0f);
            if (fall < 1f || felled) return;
            felled = true;
            Vector3 impact = transform.position + forward * (height * 0.7f);
            BossFx.Shake(impact, 90f, 0.9f);
            BossFx.Sound(SfxId.BossSlam, impact, 1f, 0.5f, 200f);
            BossFx library = BossFx.instance;
            if (library != null) BossFx.Spawn(library.arrival, Ground(impact), Quaternion.identity, 3f);
        }

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }
    }
}
