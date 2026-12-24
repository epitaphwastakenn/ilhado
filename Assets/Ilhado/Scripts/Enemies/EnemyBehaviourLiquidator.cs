using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [RequireComponent(typeof(BeastBody))]
    public class EnemyBehaviourLiquidator : EnemyBehaviour
    {
        const byte aiming = 1;
        const byte spraying = 2;
        const byte shoving = 3;
        const byte ruptured = 4;
        const byte rushing = 5;
        const byte bursting = 6;

        static readonly List<Enemy> nearby = new List<Enemy>(16);

        public Vector2 sprayRange = new Vector2(2.2f, 6.2f);
        public float aimTime = 0.95f;
        public float sprayTime = 1.65f;
        public float sprayAngle = 27f;
        public float sprayTick = 0.22f;
        public float sprayDamage = 4f;
        public Vector2 sprayPause = new Vector2(2.4f, 4f);
        public float shoveRange = 2f;
        public float shoveTime = 1.3f;
        public float shoveMark = 0.68f;
        public float shoveDamage = 16f;
        public float tankHealth = 55f;
        public Vector3 tankCenter = new Vector3(0f, 1.36f, -0.42f);
        public Vector3 tankSize = new Vector3(0.52f, 0.86f, 0.5f);
        public float leakedShare = 0.3f;
        public float ruptureTime = 0.8f;
        public float rushTime = 2.4f;
        public float rushSpeed = 4.7f;
        public float burstWarn = 0.9f;
        public float burstRadius = 4.2f;
        public float burstDamage = 48f;
        public float burstCreatureDamage = 150f;
        public float corpseFuse = 1.9f;
        public float corpseRadius = 3f;
        public float corpseDamage = 30f;
        public float poolSeconds = 5f;
        public float poolDps = 8f;
        public Color dangerColor = new Color(0.43f, 0.86f, 1f, 1f);
        public ParticleSystem spray;
        public ParticleSystem drip;
        public ParticleSystem steam;
        public GameObject burstVfx;
        public GameObject ruptureVfx;
        public Transform tank;

        BeastBody body;
        float tankLeft;
        float sprayWait = 1f;
        float shoveWait;
        float nextTick;
        float cry;
        bool landed;
        bool blown;
        bool precise;
        DamageInfo opener;
        float fuseLeft = -1f;
        Vector3 fusePoint;
        float fuseRadius;
        float glow = 1f;
        Transform tankBone;
        Vector3 tankOffset;

        bool primed => phase.Value >= ruptured;
        public override bool passesPlayers => phase.Value == rushing;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<BeastBody>();
            tankBone = body.Bone("tanque");
            if (tankBone == null) return;
            tankOffset = body.OffsetOf(tankBone, tankCenter);
            foreach (BoxCollider part in body.Parts<BoxCollider>()) body.Cling(part, "tanque");
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy.lookSeed);
            tank.localScale = Vector3.one;
            fuseLeft = -1f;
        }

        public override void Enlarge(float scale)
        {
            sprayRange *= 1.5f;
            shoveRange *= scale * 0.85f;
            tankHealth *= 4f;
            burstRadius *= 1.4f;
            corpseRadius *= 1.4f;
        }

        public override void ServerBegin()
        {
            tankLeft = tankHealth;
            blown = false;
            precise = false;
            opener = default;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (sprayWait > 0f) sprayWait -= dt;
            if (shoveWait > 0f) shoveWait -= dt;
            if (cry > 0f) cry -= dt;
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case aiming:
                    if (target == null || enemy.isStaggered)
                    {
                        Enter(0);
                        sprayWait = 1.2f;
                        return true;
                    }
                    enemy.Face(target.transform.position - position);
                    if (phaseClock < aimTime) return true;
                    nextTick = 0f;
                    Enter(spraying);
                    return true;
                case spraying:
                    if (target != null) enemy.Face(Vector3.RotateTowards(enemy.facing, Flat(target.transform.position - position).normalized, 0.9f * dt, 0f));
                    if (phaseClock >= nextTick)
                    {
                        nextTick += sprayTick;
                        Soak(position);
                    }
                    if (phaseClock < sprayTime) return true;
                    Enter(0);
                    sprayWait = Random.Range(sprayPause.x, sprayPause.y);
                    return true;
                case shoving:
                    if (target != null && phaseClock < shoveMark - 0.15f) enemy.Face(target.transform.position - position);
                    if (!landed && phaseClock >= shoveMark) Shove(position);
                    if (phaseClock >= shoveTime) Enter(0);
                    return true;
                case ruptured:
                    if (phaseClock >= ruptureTime) Enter(rushing);
                    return true;
                case rushing:
                    PlayerAgent prey = target != null ? target : NearestPlayer(position, 20f);
                    if (prey != null && !IsSheltered(prey))
                    {
                        desired = enemy.Guide(position, prey.transform.position, dt) * rushSpeed;
                        enemy.Face(desired);
                    }
                    if (phaseClock < rushTime && (prey == null || (prey.transform.position - position).sqrMagnitude > 1.9f * 1.9f)) return true;
                    Enter(bursting);
                    WarnRpc(GroundBelow(position) + Vector3.up * 0.05f, burstRadius, burstWarn, dangerColor);
                    return true;
                case bursting:
                    if (phaseClock >= burstWarn) enemy.ServerKill();
                    return true;
            }
            if (target == null || enemy.isStaggered) return false;
            enemy.HoldAttack(0.4f);
            float distance = Planar(target.transform.position, position);
            if (Mathf.Abs(target.transform.position.y - position.y) > 2.2f || !enemy.Reaches(target)) return false;
            if (shoveWait <= 0f && distance <= shoveRange)
            {
                landed = false;
                shoveWait = shoveTime + Random.Range(0.6f, 1.4f);
                Enter(shoving);
                CryRpc(SfxId.SuitBreath, 1f, 1.2f);
                return true;
            }
            if (sprayWait > 0f || distance < sprayRange.x || distance > sprayRange.y) return false;
            Enter(aiming);
            CryRpc(SfxId.TankHiss, 0.8f, 1.1f);
            return true;
        }

        void Soak(Vector3 position)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 2f || Flat(offset).magnitude > sprayRange.y + 0.4f || Vector3.Angle(enemy.facing, Flat(offset)) > sprayAngle || !enemy.Reaches(player)) continue;
                if (enemy.Hurt(player, sprayDamage, enemy.facing, DamageSource.Poison)) player.vitals.ApplySlow(25f, 0.6f);
            }
        }

        void Shove(Vector3 position)
        {
            landed = true;
            CryRpc(SfxId.Whoosh, 0.9f, 0.8f);
            PlayerAgent near = NearestPlayer(position, shoveRange + 0.5f);
            if (near == null || IsSheltered(near) || Vector3.Angle(enemy.facing, Flat(near.transform.position - position)) > 70f || !enemy.Reaches(near)) return;
            Vector3 push = Flat(near.transform.position - position).normalized;
            if (enemy.Hurt(near, shoveDamage, push, DamageSource.Melee) && near.motor != null) near.motor.ServerKnock(push * 6f + Vector3.up * 1.4f);
            CryRpc(SfxId.MeleeHit, 0.9f, 0.9f);
        }

        bool OnTank(Vector3 point)
        {
            Vector3 local = transform.InverseTransformPoint(point) - tankCenter;
            return Mathf.Abs(local.x) < tankSize.x * 0.5f + 0.06f && Mathf.Abs(local.y) < tankSize.y * 0.5f + 0.1f && Mathf.Abs(local.z) < tankSize.z * 0.5f + 0.06f;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            precise = info.critical;
            if (primed) return phase.Value == bursting ? 0f : amount * 0.25f;
            bool blast = info.source == DamageSource.Explosion || info.source == DamageSource.Fire;
            bool pierced = !blast && info.source != DamageSource.Poison && !info.critical && OnTank(info.point);
            if (pierced || blast) tankLeft -= pierced ? amount : amount * 0.5f;
            if (tankLeft <= 0f)
            {
                opener = info;
                Enter(ruptured);
                enemy.Halt();
                RuptureRpc();
                return Mathf.Min(amount * leakedShare, enemy.health.Value - 1f);
            }
            if (pierced)
            {
                CryRpc(SfxId.ImpactMetal, 1f, Random.Range(0.9f, 1.1f));
                return amount * leakedShare;
            }
            if (cry <= 0f && enemy.health.Value > amount)
            {
                cry = Random.Range(1.6f, 3f);
                CryRpc(SfxId.SuitBreath, 0.9f, Random.Range(1.3f, 1.45f));
            }
            return amount;
        }

        public override void ServerDied(DamageInfo info)
        {
            if (blown) return;
            Vector3 point = GroundBelow(transform.position) + Vector3.up * 0.05f;
            if (primed)
            {
                Blow(point, burstRadius, burstDamage, 0.02f);
                return;
            }
            if (precise) return;
            WarnRpc(point, corpseRadius, corpseFuse, dangerColor);
            Blow(point, corpseRadius, corpseDamage, corpseFuse);
        }

        void Blow(Vector3 point, float radius, float amount, float delay)
        {
            blown = true;
            var impact = new EnemyLobImpact { radius = radius, damage = amount, knockback = 7f, poolSeconds = poolSeconds, poolRadius = radius * 0.6f, poolDps = poolDps, source = DamageSource.Explosion, attackerId = enemy.attackerId };
            EnemyLob.ServerQueue(point, delay, impact);
            fuseLeft = delay;
            fusePoint = point;
            fuseRadius = radius;
            BlowRpc(point, radius, delay);
        }

        void Update()
        {
            if (!IsServer || fuseLeft < 0f) return;
            fuseLeft -= Time.deltaTime;
            if (fuseLeft >= 0f) return;
            fuseLeft = -1f;
            HurtCreatures(fusePoint + Vector3.up * 0.8f, fuseRadius);
        }

        void HurtCreatures(Vector3 center, float radius)
        {
            Game.enemies.QueryRadius(center, radius + 0.6f, nearby);
            Enemy[] caught = nearby.ToArray();
            nearby.Clear();
            for (int i = 0; i < caught.Length; i++)
            {
                Enemy other = caught[i];
                if (other == enemy || !other.isAlive || Physics.Linecast(center, other.center, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                Vector3 push = Flat(other.transform.position - center).normalized;
                float share = Mathf.Lerp(1f, 0.45f, Vector3.Distance(center, other.center) / radius);
                var blast = new DamageInfo(burstCreatureDamage * share * (radius / burstRadius), other.center, push, DamageSource.Explosion);
                if (opener.fromPlayer) blast = blast.WithAttacker(AttackerKind.Player, opener.attackerClientId, opener.weaponItem);
                other.ApplyDamage(blast);
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void RuptureRpc()
        {
            BossFx.Spawn(ruptureVfx, tank.position, Quaternion.LookRotation(-transform.forward), 1f);
            Sfx.PlayAt(SfxId.TankRupture, tank.position, 1f, 1f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BlowRpc(Vector3 point, float radius, float delay)
        {
            StartCoroutine(ShowBlow(point, radius, delay));
        }

        System.Collections.IEnumerator ShowBlow(Vector3 point, float radius, float delay)
        {
            if (delay > 0.1f) Sfx.PlayAt(SfxId.TankHiss, point, 1f, 1.35f);
            yield return new WaitForSeconds(delay);
            tank.localScale = Vector3.zero;
            Vector3 at = point + Vector3.up * 0.9f;
            BossFx.Spawn(burstVfx, at, Quaternion.identity, radius / burstRadius);
            Telegraph(BossTelegraphShape.Hazard, point, radius * 0.6f, poolSeconds, dangerColor);
            BossFx.Shake(point, 24f, 0.6f);
            Sfx.PlayAt(SfxId.TankBurst, at, 1f, 1f);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == 0 ? next : EnemyAnim.Idle;

        protected override void ShowPhase(byte value)
        {
            switch (value)
            {
                case aiming:
                    body.PlayFor("mirar", aimTime, 0.15f);
                    break;
                case spraying:
                    body.Play("jato", 0.12f);
                    Sfx.PlayAt(SfxId.TankSpray, transform.position + Vector3.up, 1f, 1f);
                    break;
                case shoving:
                    body.PlayFor("golpe", shoveTime, 0.12f);
                    break;
                case ruptured:
                    body.PlayFor("pane", ruptureTime, 0.06f);
                    break;
                case bursting:
                    body.Play("pane", 0.2f, 0.8f);
                    break;
                default:
                    body.Stop(value == rushing ? 0.15f : 0.25f);
                    break;
            }
            Flow(spray, value == spraying);
            Flow(steam, value >= ruptured);
        }

        static void Flow(ParticleSystem system, bool on)
        {
            if (system == null) return;
            if (on) system.Play();
            else system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        protected override void Animate(float dt)
        {
            float goal = 0.9f + Mathf.Sin(Time.time * 2.1f + body.seed) * 0.15f;
            if (primed) goal = 2.4f + Mathf.Sin(Time.time * (phase.Value == bursting ? 60f : 26f)) * 1.4f;
            else if (phase.Value == aiming || phase.Value == spraying) goal = 2f;
            glow = Mathf.MoveTowards(glow, goal, dt * (primed ? 60f : 5f));
            body.Glow(0, glow);
            if (look.isDead)
            {
                Flow(spray, false);
                if (tank.localScale.x < 0.5f)
                {
                    Flow(steam, false);
                    Flow(drip, false);
                }
                body.Fall(dt);
                return;
            }
            if (phase.Value == 0 && look.windup01 > 0f && body.action != "golpe") body.PlayFor("golpe", enemy.attackWindup + 0.7f, 0.12f);
            else if (phase.Value == 0 && body.action == "golpe" && body.actionAge01 >= 1f) body.Stop(0.2f);
            body.gazeWeight = phase.Value == 0 || phase.Value == rushing ? 0.8f : 0f;
            body.Tick(dt);
            if (tankBone != null) tankCenter = body.LocalOf(tankBone, tankOffset);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => nearby.Clear();
    }
}
