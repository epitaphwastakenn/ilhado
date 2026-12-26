using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(BeastBody))]
    public class EnemyBehaviourCapBrute : EnemyBehaviour
    {
        const byte dormant = 1;
        const byte standing = 2;
        const byte slamming = 3;
        const byte sweeping = 4;
        const byte inhaling = 5;
        const byte puffing = 6;
        const byte throwing = 7;
        const byte reeling = 8;
        const int blockMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;
        const int arcSteps = 8;

        public float wakeRange = 6.5f;
        public float standTime = 1.6f;
        public float slamRange = 3f;
        public float slamTime = 1.7f;
        public float slamMark = 0.98f;
        public float slamReach = 1.35f;
        public float slamRadius = 2.35f;
        public float slamDamage = 30f;
        public float sweepRange = 2.9f;
        public float sweepTime = 1.25f;
        public float sweepMark = 0.68f;
        public float sweepDamage = 21f;
        public float inhaleTime = 1.2f;
        public float puffTime = 1.15f;
        public float puffRange = 5.2f;
        public Vector2 puffPause = new Vector2(12f, 17f);
        public float cloudRadius = 5f;
        public float cloudHeight = 2.7f;
        public float cloudSeconds = 8f;
        public float cloudDps = 5f;
        public float puffDamage = 8f;
        public float throwTime = 1.65f;
        public float throwMark = 1.08f;
        public Vector2 throwRange = new Vector2(6f, 20f);
        public Vector2 throwPause = new Vector2(5.5f, 8.5f);
        public float throwSpeed = 13f;
        public float throwArch = 2.2f;
        public float throwRadius = 2f;
        public float throwDamage = 13f;
        public float throwCloud = 2.5f;
        public float throwCloudSeconds = 5.5f;
        public float reelTime = 0.7f;
        public float reelShare = 0.24f;
        public Color dangerColor = new Color(1f, 0.38f, 0.74f, 1f);
        public Transform cap;
        public Transform sprout;
        public Transform hand;
        public GameObject sproutPrefab;
        public SporeCloud cloudPrefab;
        public GameObject puffVfx;
        public GameObject slamVfx;
        public GameObject wakeVfx;

        BeastBody body;
        float strikeWait = 0.6f;
        float puffWait = 3f;
        float throwWait = 2f;
        float reelLost;
        float reelWait;
        float calm;
        float cry;
        bool landed;
        bool panicked;
        float glow = 1f;
        float swell = 1f;
        float regrow = 1f;
        float slopeFollow;
        float size = 1f;
        Vector3 strikePoint;

        public override bool isBusy => phase.Value != 0;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<BeastBody>();
            slopeFollow = body.slopeFollow;
            Slim(0.6f, 1.9f);
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy.lookSeed);
            regrow = 1f;
        }

        public override void Enlarge(float scale)
        {
            size = scale;
            slamRange *= scale * 0.9f;
            slamReach *= scale;
            slamRadius *= scale * 0.8f;
            sweepRange *= scale * 0.9f;
            puffRange *= 1.5f;
            cloudRadius *= 1.45f;
            cloudHeight *= 1.5f;
            throwRadius *= 1.4f;
            throwCloud *= 1.4f;
            reelShare = 0.1f;
        }

        public override void ServerBegin()
        {
            panicked = false;
            puffWait = Random.Range(2.5f, 5f);
            if (!enemy.isChampion && enemy.lookSeed % 5 < 4) Enter(dormant);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (strikeWait > 0f) strikeWait -= dt;
            if (puffWait > 0f) puffWait -= dt;
            if (throwWait > 0f) throwWait -= dt;
            if (reelWait > 0f) reelWait -= dt;
            if (cry > 0f) cry -= dt;
            reelLost = Mathf.MoveTowards(reelLost, 0f, dt * enemy.healthMax.Value * 0.05f);
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case dormant:
                    if (enemy.isRoamer || enemy.isLeaving) Enter(0);
                    else if (target != null || NearestSeen(position, wakeRange, 3f) != null) Wake(target, position);
                    return true;
                case standing:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock >= standTime) Enter(0);
                    return true;
                case slamming:
                    if (target != null && phaseClock < slamMark - 0.42f) Aim(target, position);
                    else enemy.Face(strikePoint - position);
                    if (!landed && phaseClock >= slamMark) Slam();
                    if (phaseClock >= slamTime) Enter(0);
                    return true;
                case sweeping:
                    if (target != null && phaseClock < sweepMark - 0.26f) enemy.Face(target.transform.position - position);
                    if (phaseClock > sweepMark - 0.16f && phaseClock < sweepMark + 0.05f) desired = enemy.facing * 3f;
                    if (!landed && phaseClock >= sweepMark) Sweep(position);
                    if (phaseClock >= sweepTime) Enter(0);
                    return true;
                case inhaling:
                    if (phaseClock >= inhaleTime) Puff(position);
                    return true;
                case puffing:
                    if (phaseClock >= puffTime) Enter(0);
                    return true;
                case throwing:
                    if (target != null && phaseClock < throwMark) enemy.Face(target.transform.position - position);
                    if (!landed && phaseClock >= throwMark) Throw(target);
                    if (phaseClock >= throwTime) Enter(0);
                    return true;
                case reeling:
                    if (phaseClock >= reelTime) Enter(0);
                    return true;
            }
            if (target == null)
            {
                calm = enemy.isAlerted || enemy.isLeaving || enemy.isRoamer ? 0f : calm + dt;
                if (calm < 11f) return false;
                calm = 0f;
                Enter(dormant);
                return true;
            }
            calm = 0f;
            enemy.HoldAttack(0.5f);
            if (enemy.isStaggered) return false;
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            bool level = Mathf.Abs(offset.y) < 2.4f * size;
            bool sees = enemy.Reaches(target);
            if (!sees) return false;
            if (level && puffWait <= 0f && (distance < puffRange * 0.8f || !panicked && enemy.health01 < 0.45f && distance < puffRange))
            {
                if (enemy.health01 < 0.45f) panicked = true;
                puffWait = enemy.TrialRest(Random.Range(puffPause.x, puffPause.y), inhaleTime);
                Enter(inhaling);
                WarnRpc(GroundBelow(position) + Vector3.up * 0.05f, cloudRadius, inhaleTime + 0.1f, dangerColor);
                CryRpc(SfxId.FungusGrunt, 1f, 0.82f);
                return true;
            }
            float angle = Vector3.Angle(enemy.facing, Flat(offset));
            if (level && strikeWait <= 0f && distance < slamRange && (angle < 38f || distance < slamRange * 0.6f))
            {
                bool wide = angle > 38f || Random.value < 0.4f;
                landed = false;
                strikeWait = enemy.TrialRest((wide ? sweepTime : slamTime) + Random.Range(0.5f, 1.1f), wide ? sweepMark : slamMark);
                if (wide)
                {
                    Enter(sweeping);
                    CryRpc(SfxId.FungusGrunt, 0.9f, 1.12f);
                    return true;
                }
                Aim(target, position);
                Enter(slamming);
                WarnRpc(strikePoint + Vector3.up * 0.05f, slamRadius, slamMark, dangerColor);
                CryRpc(SfxId.FungusGrunt, 1f, 0.94f);
                return true;
            }
            if (throwWait > 0f || distance < throwRange.x && level || distance > throwRange.y || !TryAim(target, out _)) return false;
            landed = false;
            throwWait = enemy.TrialRest(Random.Range(throwPause.x, throwPause.y) + throwTime, throwMark);
            Enter(throwing);
            CryRpc(SfxId.FungusGrunt, 0.8f, 1.25f);
            return true;
        }

        void Wake(PlayerAgent target, Vector3 position)
        {
            if (target == null)
            {
                PlayerAgent near = NearestPlayer(position, wakeRange + 1f);
                enemy.ServerAlert(near);
                enemy.Pursue(near);
            }
            puffWait = Mathf.Max(puffWait, 2f);
            Enter(standing);
            WakeRpc(GroundBelow(position));
        }

        void Aim(PlayerAgent target, Vector3 position)
        {
            Vector3 offset = Flat(target.transform.position - position);
            strikePoint = GroundBelow(position + Vector3.ClampMagnitude(offset, slamReach));
            enemy.Face(offset);
        }

        void Slam()
        {
            landed = true;
            SlamRpc(strikePoint);
            Strike(strikePoint, slamRadius, slamDamage, 5.5f, 4f);
            if (Game.building == null || !Physics.Raycast(enemy.center, enemy.facing, out RaycastHit hit, slamReach + slamRadius * 0.7f, Layers.structureMask, QueryTriggerInteraction.Ignore)) return;
            StructurePiece piece = hit.collider.GetComponentInParent<StructurePiece>();
            if (piece == null || !piece.isAlive || !BuildingSystem.CommonEnemyCanBreak(piece) || !enemy.TargetOwns(piece)) return;
            piece.ApplyDamage(new DamageInfo(enemy.damage * enemy.structureDamageMultiplier, hit.point, enemy.facing, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, enemy.attackerId, 0));
        }

        void Strike(Vector3 point, float radius, float amount, float knock, float lift)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player) || Planar(player.transform.position, point) > radius || Mathf.Abs(player.transform.position.y - point.y) > 1.7f || !enemy.Reaches(player)) continue;
                Vector3 push = Flat(player.transform.position - transform.position);
                push = push.sqrMagnitude > 0.01f ? push.normalized : enemy.facing;
                if (enemy.Hurt(player, amount, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * knock + Vector3.up * lift);
            }
        }

        void Sweep(Vector3 position)
        {
            landed = true;
            CryRpc(SfxId.Whoosh, 1f, 0.62f);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 2.2f * size || Flat(offset).magnitude > sweepRange + 0.35f || Vector3.Angle(enemy.facing, Flat(offset)) > 82f || !enemy.Reaches(player)) continue;
                Vector3 push = (Flat(offset).normalized * 0.7f + Vector3.Cross(Vector3.up, enemy.facing) * -0.8f).normalized;
                if (enemy.Hurt(player, sweepDamage, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * 8f + Vector3.up * 2.2f);
                CryRpc(SfxId.MeleeHit, 1f, 0.7f);
            }
        }

        void Puff(Vector3 position)
        {
            Vector3 ground = GroundBelow(position);
            Enter(puffing);
            Cloud(ground, cloudRadius, cloudHeight, cloudSeconds, puffDamage, 5f);
        }

        void Cloud(Vector3 ground, float radius, float height, float seconds, float amount, float knock)
        {
            var impact = new EnemyLobImpact { radius = radius, damage = amount, knockback = knock, poolSeconds = seconds, poolRadius = radius * 0.94f, poolDps = cloudDps, poolHeight = height, airborne = true, source = DamageSource.Poison, attackerId = enemy.attackerId };
            EnemyLob.ServerQueue(ground, 0.02f, impact);
            CloudRpc(ground, radius, height, seconds);
        }

        void Throw(PlayerAgent target)
        {
            landed = true;
            if (target == null || !TryAim(target, out EnemyLobPath path)) return;
            var impact = new EnemyLobImpact { radius = throwRadius, damage = throwDamage, knockback = 3f, poolSeconds = throwCloudSeconds, poolRadius = throwCloud * 0.94f, poolDps = cloudDps, poolHeight = 2.1f, airborne = true, source = DamageSource.Poison, attackerId = enemy.attackerId };
            EnemyLob.ServerQueue(path.to, path.seconds, impact);
            ThrowRpc(path);
        }

        bool TryAim(PlayerAgent target, out EnemyLobPath path)
        {
            Vector3 start = transform.TransformPoint(new Vector3(0.7f, 2.05f, 0.4f));
            Vector3 feet = target.transform.position;
            float seconds = Mathf.Clamp(Planar(feet, start) / throwSpeed, 0.6f, 1.6f);
            Vector3 lead = Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * (seconds * 0.7f), 4.5f);
            path = new EnemyLobPath { from = start, to = GroundBelow(feet + lead), arch = throwArch * Mathf.Clamp(seconds, 0.6f, 1.3f), seconds = seconds };
            if (Clear(path)) return true;
            path.to = GroundBelow(feet);
            if (Clear(path)) return true;
            path.arch = 0.5f;
            return Clear(path);
        }

        static bool Clear(EnemyLobPath path)
        {
            Vector3 last = path.from;
            for (int i = 1; i <= arcSteps; i++)
            {
                Vector3 next = path.At(i / (float)arcSteps);
                if (i == arcSteps) next += Vector3.up * 0.4f;
                if (Physics.Linecast(last, next, blockMask, QueryTriggerInteraction.Ignore)) return false;
                last = next;
            }
            return true;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (info.source == DamageSource.Poison) return amount * 0.35f;
            if (info.source == DamageSource.Fire) amount *= 1.4f;
            byte now = phase.Value;
            if (now == dormant)
            {
                Wake(enemy.target, transform.position);
                return amount * 1.3f;
            }
            if (cry <= 0f && enemy.health.Value > amount)
            {
                cry = Random.Range(1.4f, 2.8f);
                CryRpc(SfxId.FungusGrunt, 0.8f, Random.Range(1.02f, 1.16f));
            }
            reelLost += amount;
            if (reelLost < enemy.healthMax.Value * reelShare || reelWait > 0f || enemy.health.Value <= amount || now != 0 && now != inhaling && now != throwing) return amount;
            reelLost = 0f;
            reelWait = 5f;
            if (now == inhaling) puffWait = Mathf.Min(puffWait, 5f);
            Enter(reeling);
            return amount;
        }

        public override void ServerDied(DamageInfo info)
        {
            if (phase.Value == dormant) return;
            Cloud(GroundBelow(transform.position), cloudRadius * 0.62f, 2f, 4.5f, 0f, 0f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void WakeRpc(Vector3 ground)
        {
            BossFx.Spawn(wakeVfx, ground + Vector3.up * 0.1f, Quaternion.identity, size);
            Sfx.PlayAt(SfxId.FungusGrunt, enemy.center, 1f, 0.72f);
            BossFx.Shake(ground, 12f, 0.22f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SlamRpc(Vector3 point)
        {
            BossFx.Spawn(slamVfx, point + Vector3.up * 0.06f, Quaternion.identity, size);
            Sfx.PlayAt(SfxId.BossSlam, point, 0.6f, 1.3f);
            BossFx.Shake(point, 15f, 0.4f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CloudRpc(Vector3 ground, float radius, float height, float seconds)
        {
            Sfx.PlayAt(SfxId.FungusPuff, ground + Vector3.up, 1f, Random.Range(0.9f, 1f));
            BossFx.Spawn(puffVfx, ground + Vector3.up * 0.5f, Quaternion.identity, radius / 5f);
            Billow(ground, radius, height, seconds);
        }

        void Billow(Vector3 ground, float radius, float height, float seconds)
        {
            if (!BossFx.canRender || cloudPrefab == null) return;
            SporeCloud cloud = Pools.Spawn(cloudPrefab, ground + Vector3.up * (height * 0.42f), Quaternion.identity);
            if (cloud != null) cloud.Show(radius, height, seconds);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ThrowRpc(EnemyLobPath path)
        {
            regrow = 0f;
            Telegraph(BossTelegraphShape.Circle, path.to, throwRadius, path.seconds, dangerColor);
            Sfx.PlayAt(SfxId.Whoosh, path.from, 0.8f, 0.8f);
            if (hand != null && (hand.position - path.from).sqrMagnitude < 4f * size * size) path.from = hand.position;
            StartCoroutine(Sprouts(path));
            if (!BossFx.canRender || sproutPrefab == null) return;
            GameObject ball = Pools.Spawn(sproutPrefab, path.from, Quaternion.identity);
            EnemyLobVisual visual = ball != null ? ball.GetComponent<EnemyLobVisual>() : null;
            if (visual != null) visual.Launch(path);
        }

        System.Collections.IEnumerator Sprouts(EnemyLobPath path)
        {
            yield return new WaitForSeconds(path.seconds);
            Sfx.PlayAt(SfxId.FungusPuff, path.to, 0.8f, 1.25f);
            BossFx.Spawn(puffVfx, path.to + Vector3.up * 0.4f, Quaternion.identity, throwCloud / 5f);
            Billow(path.to, throwCloud, 2.1f, throwCloudSeconds);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == 0 ? next : EnemyAnim.Idle;

        protected override void ShowPhase(byte value)
        {
            look.muted = value == dormant;
            switch (value)
            {
                case dormant:
                    body.Play("sentado", 0.9f);
                    break;
                case standing:
                    body.PlayFor("levantar", standTime, 0.08f);
                    break;
                case slamming:
                    body.PlayFor("golpe", slamTime, 0.1f);
                    break;
                case sweeping:
                    body.PlayFor("varrer", sweepTime, 0.1f);
                    break;
                case inhaling:
                    body.PlayFor("inchar", inhaleTime, 0.12f);
                    break;
                case puffing:
                    body.PlayFor("soprar", puffTime, 0.03f);
                    break;
                case throwing:
                    body.PlayFor("arremessar", throwTime, 0.12f);
                    break;
                case reeling:
                    body.PlayFor("cambalear", reelTime, 0.05f);
                    break;
                default:
                    body.Stop(0.25f);
                    break;
            }
        }

        protected override void Animate(float dt)
        {
            bool dead = look.isDead;
            Shine(dt, dead);
            if (dead) body.Fall(dt);
            else
            {
                byte now = phase.Value;
                body.gazeWeight = now == 0 ? 1f : 0f;
                body.Tick(dt);
            }
            float fill = 1f;
            float sharp = 9f;
            if (!dead && phase.Value == inhaling) fill = 1f + 0.2f * Mathf.SmoothStep(0f, 1f, phaseAge / inhaleTime) + Mathf.Sin(Time.time * 43f) * 0.012f * Mathf.Clamp01(phaseAge / inhaleTime);
            else if (!dead && phase.Value == puffing && phaseAge < 0.3f)
            {
                fill = 0.82f;
                sharp = 30f;
            }
            else if (dead) fill = Mathf.Lerp(1f, 0.86f, Mathf.Clamp01((look.deathSeconds - 1.4f) / 0.8f));
            swell = Mathf.Lerp(swell, fill, 1f - Mathf.Exp(-sharp * dt));
            float wide = swell >= 1f ? swell : 1f + (1f - swell) * 0.5f;
            if (cap != null) cap.localScale = new Vector3(wide, swell, wide);
            regrow = Mathf.MoveTowards(regrow, 1f, dt / 4f);
            if (sprout != null)
            {
                bool gone = phase.Value == throwing && phaseAge > 0.36f && phaseAge < throwMark;
                sprout.localScale = Vector3.one * (gone ? 0.0001f : Mathf.Max(0.0001f, regrow));
            }
        }

        void Shine(float dt, bool dead)
        {
            float goal = 0.55f + Mathf.Sin(Time.time * 1.5f + body.seed) * 0.12f;
            float rate = 2.5f;
            switch (phase.Value)
            {
                case dormant:
                    goal = 0.3f + Mathf.Sin(Time.time * 0.9f + body.seed) * 0.08f;
                    break;
                case standing:
                    goal = 1.1f;
                    break;
                case inhaling:
                    goal = 0.7f + 1.9f * Mathf.Clamp01(phaseAge / inhaleTime);
                    rate = 6f;
                    break;
                case puffing:
                    goal = phaseAge < 0.18f ? 3f : 0.25f;
                    rate = 14f;
                    break;
                case slamming:
                    goal = phaseAge < slamMark ? 0.6f + 1.1f * phaseAge / slamMark : 0.5f;
                    rate = 6f;
                    break;
            }
            if (dead) goal = 0f;
            glow = Mathf.MoveTowards(glow, goal, dt * (dead ? 0.8f : rate));
            body.Glow(0, glow);
            body.Glow(1, dead ? glow : Mathf.Lerp(0.8f, 1.25f, glow - 0.5f));
        }
    }
}
