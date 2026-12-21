using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum MoveStyle : byte
    {
        Hop,
        Skitter,
        Stomp,
        Walk,
        Slither,
        Fly
    }

    public enum EnemyAnim : byte
    {
        Idle,
        Move,
        Windup,
        Attack,
        Dead
    }

    [System.Serializable]
    public class EnemyDrop
    {
        public string itemId;
        public int min = 1;
        public int max = 1;
        public float chance = 1f;
    }

    [System.Serializable]
    public class EnemyGun
    {
        public ItemDefinition item;
        public int pellets = 1;
        public float damage = 9f;
        public float spread = 3f;
        public int burst = 3;
        public float burstInterval = 0.15f;
        public float range = 24f;
        public float speed = 160f;
        public float windup = 0.65f;
        public float cooldown = 2f;
        public SfxId aimSound = SfxId.ReloadEnd;
        public Vector3 muzzleOffset = new Vector3(0.2f, 1.38f, 0.6f);
        public EnemyDrop ammoDrop = new EnemyDrop();
        public float gunDropChance = 0.05f;
    }

    [NoAutoStaticsCleanup]
    [RequireComponent(typeof(CharacterController))]
    public partial class Enemy : NetworkBehaviour, IDamageable
    {
        const float gravity = -24f;
        const float knockbackDecay = 9f;
        const float thinkInterval = 0.3f;
        const float sleepDistance = 110f;
        const float despawnDelay = 1.5f;
        const float vanishDelay = 0.7f;
        const float attackHoldTime = 0.3f;
        const float provokeMemory = 12f;
        const float huntRange = 170f;
        const float bulletGravity = 9.81f;
        const int blockMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;
        const float giveUpSeconds = 24f;
        const float weakSpotRange = 9f;

        static readonly List<Enemy> neighbours = new List<Enemy>(32);
        static readonly List<Obstacle> obstacles = new List<Obstacle>(16);
        static readonly List<ItemStack> lootBuffer = new List<ItemStack>(16);
        static readonly Collider[] overlapBuffer = new Collider[24];
        static readonly RaycastHit[] coverHits = new RaycastHit[16];
        static readonly List<StructurePiece> weakSpots = new List<StructurePiece>();

        public string enemyId = "gosma";
        public string displayName = "Gosma";
        public float maxHealth = 45f;
        public float moveSpeed = 3.6f;
        public float damage = 9f;
        public float attackRange = 1.45f;
        public float attackWindup = 0.35f;
        public float attackCooldown = 1.1f;
        public float radius = 0.55f;
        public float height = 1.1f;
        public float headFraction = 0.62f;
        public Vector3 headCenter;
        public float headRadius;
        public float aggroRange = 28f;
        public float leashRange = 55f;
        public bool isRanged;
        public float projectileSpeed = 160f;
        public float projectileDamage = 9f;
        public int burstCount = 3;
        public int coinMin = 1;
        public int coinMax = 3;
        public string lootTableId;
        public MoveStyle moveStyle = MoveStyle.Hop;
        public float acceleration = 25f;
        public float turnSharpness = 10f;
        public float knockbackScale = 1f;
        public float lungeSpeed = 2.5f;
        public float jumpSpeed = 6.5f;
        public float dartCycle;
        public float patrolRadius = 7f;
        public float hitKnockback = 1.5f;
        public float slowOnHit;
        public float slowSeconds;
        public float poisonDps;
        public float poisonSeconds;
        public float structureDamageMultiplier = 1f;
        public int pellets = 1;
        public float spreadAngle = 3f;
        public float burstInterval = 0.15f;
        public Vector3 muzzleOffset = new Vector3(0.2f, 1.38f, 0.6f);
        public Color tracerColor = new Color(1f, 0.45f, 0.3f, 1f);
        public EnemyGun[] guns = new EnemyGun[0];
        public EnemyDrop[] drops = new EnemyDrop[0];

        public NetworkVariable<float> health = new NetworkVariable<float>(45f);
        public NetworkVariable<float> healthMax = new NetworkVariable<float>(45f);
        public NetworkVariable<byte> animState = new NetworkVariable<byte>(0);
        public NetworkVariable<byte> statusFlags = new NetworkVariable<byte>(0);

        CharacterController controller;
        EnemyAnimator animator;
        Vector3 planarVelocity;
        Vector3 knockback;
        Vector3 faceDirection;
        Vector3 nearestPlayerPosition;
        float verticalSpeed;
        float yaw;
        float windupTimer;
        float cooldownTimer;
        float attackHold;
        float staggerTimer;
        float thinkTimer;
        float recoverTimer;
        float nearestPlayerDistance = float.MaxValue;
        bool sleeping;
        bool returning;
        bool prepared;
        float preparedHealth;
        bool moving;
        bool wantsJump;
        PlayerAgent hunted;
        ulong lastAttackerClientId = DamageInfo.noClient;
        float lastAttackedTime = -100f;
        Vector3 patrolPoint;
        bool hasPatrolPoint;
        float patrolTimer;
        float strafeSign = 1f;
        float strafeTimer;
        int shotsLeft;
        float shotTimer;
        bool hasSight;
        bool targetReachable;
        float sightTimer;
        float stuckTime;
        float progressTimer;
        Vector3 progressAnchor;
        float frustration;
        float bestApproach = float.MaxValue;
        StructurePiece bashTarget;
        Vector3 bashPoint;
        Vector3 bashContact;
        float bashTimer;
        float blockedTime;
        float ignoreUntil;
        Vector3 blockedAnchor;
        float followSide = 1f;
        float followTimer;
        float probeTimer;
        bool wallAhead;
        bool ledgeAhead;
        bool doorAhead;
        Vector3 doorPoint;
        Vector3 wallNormal;
        float slowTimer;
        float slowFraction;
        float frostTimer;
        float frostFraction;
        float poisonTimer;
        float poisonRate;
        float poisonTick;
        ulong poisonSource = DamageInfo.noClient;
        float deathTimer;
        bool dismissed;
        float dismissTimer;
        float rewardMultiplier = 1f;
        float dartClock;
        bool pendingHit;
        bool pendingCritical;
        bool pendingMelee;
        Vector3 pendingPoint;
        Vector3 pendingDirection;
        ushort weaponItem;

        public bool isAlive => health.Value > 0f && animState.Value != (byte)EnemyAnim.Dead;
        public float health01 => healthMax.Value > 0f ? Mathf.Clamp01(health.Value / healthMax.Value) : 0f;
        public Vector3 center => transform.position + Vector3.up * (height * 0.5f);
        public EnemyAnim state => (EnemyAnim)animState.Value;
        public Vector3 velocity => planarVelocity + knockback;
        public Vector3 home { get; private set; }
        public PlayerAgent target { get; private set; }
        public EnemyCamp camp { get; private set; }
        public bool isRoamer { get; private set; }
        public bool isDismissed => dismissed;
        public int variant { get; private set; } = -1;
        public EnemyGun gun => guns != null && variant >= 0 && variant < guns.Length ? guns[variant] : null;
        public int lookSeed => (int)(Scramble(NetworkObjectId + 7919UL) & 0x7fffffffUL);
        public ulong attackerId => NetworkObjectId;
        public bool isSlowed => (statusFlags.Value & 1) != 0;
        public bool isPoisoned => (statusFlags.Value & 2) != 0;
        public bool isFrozen => (statusFlags.Value & 4) != 0;

        public static Enemy FromAttacker(DamageInfo info)
        {
            if (info.attackerKind != AttackerKind.Enemy || info.attackerClientId == DamageInfo.noClient) return null;
            NetworkManager network = NetworkManager.Singleton;
            if (network == null || network.SpawnManager == null) return null;
            if (!network.SpawnManager.SpawnedObjects.TryGetValue(info.attackerClientId, out NetworkObject networkObject) || networkObject == null) return null;
            return networkObject.GetComponent<Enemy>();
        }

        public static string NameFromDamage(DamageInfo info)
        {
            Enemy enemy = FromAttacker(info);
            return enemy != null ? enemy.displayName : null;
        }

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            animator = GetComponent<EnemyAnimator>();
            behaviour = GetComponent<EnemyBehaviour>();
            yaw = transform.eulerAngles.y;
        }

        public override void OnNetworkSpawn()
        {
            variant = guns != null && guns.Length > 0 ? (int)(Scramble(NetworkObjectId) % (ulong)guns.Length) : -1;
            ApplyGun();
            if (Game.enemies != null) Game.enemies.Register(this);
            if (IsServer)
            {
                if (!prepared) ServerPrepare(1f, transform.position);
                healthMax.Value = preparedHealth;
                health.Value = preparedHealth;
                yaw = transform.eulerAngles.y;
                cooldownTimer = Random.Range(0.3f, Mathf.Max(0.4f, attackCooldown));
                thinkTimer = Random.Range(0f, thinkInterval);
                patrolTimer = Random.Range(0.5f, 4f);
                progressAnchor = transform.position;
                EnemyGun current = gun;
                weaponItem = current != null && current.item != null && Game.items != null ? Game.items.IndexOf(current.item) : (ushort)0;
                if (behaviour != null) behaviour.ServerBegin();
            }
            if (animator != null) animator.OnSpawned();
        }

        public override void OnNetworkDespawn()
        {
            if (Game.enemies != null) Game.enemies.Unregister(this);
            if (IsServer && camp != null) camp.Forget(this);
        }

        public override void OnDestroy()
        {
            if (Game.enemies != null) Game.enemies.Unregister(this);
            base.OnDestroy();
        }

        public void ServerPrepare(float healthMultiplier, Vector3 homePosition)
        {
            prepared = true;
            preparedHealth = Mathf.Max(1f, maxHealth * Mathf.Max(0.05f, healthMultiplier));
            rewardMultiplier = Mathf.Clamp(healthMultiplier, 1f, 3f);
            home = homePosition;
        }

        public void ServerAssignCamp(EnemyCamp owner, Vector3 center, float area)
        {
            camp = owner;
            home = center;
            patrolRadius = Mathf.Max(2f, area * 0.8f);
        }

        public void ServerMakeRoamer(PlayerAgent prey)
        {
            isRoamer = true;
            hunted = prey;
            leashRange = 0f;
            sleeping = false;
            thinkTimer = 0f;
        }

        public void ServerHunt(PlayerAgent player)
        {
            if (!IsServer || player == null) return;
            hunted = player;
            sleeping = false;
            returning = false;
            thinkTimer = 0f;
        }

        public void ServerAlert(PlayerAgent player)
        {
            if (!IsServer || !isAlive || player == null || !player.isAlive || target != null || returning || dismissed) return;
            if (IsSafe(player.transform.position)) return;
            SetTarget(player, false);
        }

        public void ServerDismiss()
        {
            if (!IsServer || dismissed) return;
            dismissed = true;
            dismissTimer = 25f;
            hunted = null;
            LoseTarget();
        }

        public void ServerKill()
        {
            if (!IsServer || !isAlive) return;
            ApplyDamage(new DamageInfo(health.Value + 1f, center, Vector3.up, DamageSource.Debug));
        }

        public void ServerVanish()
        {
            if (!IsServer || !isAlive) return;
            LoseTarget();
            health.Value = 0f;
            animState.Value = (byte)EnemyAnim.Dead;
            statusFlags.Value = 0;
            deathTimer = vanishDelay;
            if (controller != null) controller.enabled = false;
            VanishFxRpc();
            if (camp != null) camp.Forget(this);
        }

        public bool IsHeadshot(Vector3 point)
        {
            if (headRadius > 0f) return (transform.InverseTransformPoint(point) - headCenter).sqrMagnitude <= headRadius * headRadius;
            return point.y >= transform.position.y + height * headFraction;
        }

        public void ApplyDamage(DamageInfo info)
        {
            if (!IsServer || !isAlive) return;
            float amount = info.amount;
            if (info.source == DamageSource.Debug) amount = Mathf.Max(amount, health.Value + 1f);
            if (amount <= 0f) return;
            sleeping = false;
            if (info.fromPlayer) Provoke(info.attackerClientId);
            if (behaviour != null && info.source != DamageSource.Debug)
            {
                amount = behaviour.ServerFilterDamage(info, amount);
                if (amount <= 0f || !isAlive) return;
            }
            ApplyKnockback(info);
            if (amount >= healthMax.Value * 0.3f || info.source == DamageSource.Explosion) Stagger();
            float remaining = health.Value - amount;
            if (remaining <= 0f)
            {
                health.Value = 0f;
                Die(info);
                return;
            }
            health.Value = remaining;
            if (info.source == DamageSource.Poison || info.source == DamageSource.Fire) return;
            if (behaviour != null && behaviour.TakeQuiet()) return;
            pendingHit = true;
            pendingMelee = info.source == DamageSource.Melee;
            pendingPoint = info.point;
            pendingDirection = info.direction;
            pendingCritical |= info.critical;
        }

        public void ApplySlow(float percent, float seconds)
        {
            if (!IsServer || !isAlive || seconds <= 0f) return;
            float fraction = Fraction(percent);
            if (fraction <= 0f) return;
            slowFraction = Mathf.Max(slowTimer > 0f ? slowFraction : 0f, fraction);
            slowTimer = Mathf.Max(slowTimer, seconds);
            RefreshStatus();
        }

        public void ApplyFrost(float percent, float seconds)
        {
            if (!IsServer || !isAlive || seconds <= 0f) return;
            float fraction = Fraction(percent);
            if (fraction <= 0f) return;
            frostFraction = Mathf.Max(frostTimer > 0f ? frostFraction : 0f, fraction);
            frostTimer = Mathf.Max(frostTimer, seconds);
            RefreshStatus();
        }

        public void ApplyPoison(float dps, float seconds)
        {
            if (!IsServer || !isAlive || dps <= 0f || seconds <= 0f) return;
            poisonRate = Mathf.Max(poisonTimer > 0f ? poisonRate : 0f, dps);
            if (poisonTimer <= 0f) poisonTick = 0.5f;
            poisonTimer = Mathf.Max(poisonTimer, seconds);
            if (lastAttackerClientId != DamageInfo.noClient && Time.time - lastAttackedTime < 1f) poisonSource = lastAttackerClientId;
            RefreshStatus();
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (controller != null && controller.enabled && animState.Value == (byte)EnemyAnim.Dead) controller.enabled = false;
            if (IsServer) ServerTick(Time.deltaTime);
        }

        void ServerTick(float dt)
        {
            if (dt <= 0f) return;
            if (!isAlive)
            {
                deathTimer -= dt;
                if (deathTimer <= 0f && NetworkObject != null && NetworkObject.IsSpawned) NetworkObject.Despawn(true);
                return;
            }
            TickStatuses(dt);
            if (!isAlive) return;
            thinkTimer -= dt;
            if (thinkTimer <= 0f)
            {
                thinkTimer = sleeping ? 1f : thinkInterval + Random.Range(0f, 0.12f);
                Think();
            }
            if (dismissed)
            {
                dismissTimer -= dt;
                if (dismissTimer <= 0f || nearestPlayerDistance > 45f)
                {
                    ServerVanish();
                    return;
                }
            }
            if (!sleeping)
            {
                if (staggerTimer > 0f) staggerTimer -= dt;
                if (attackHold > 0f) attackHold -= dt;
                Vector3 position = transform.position;
                faceDirection = Vector3.zero;
                Vector3 desired = Vector3.zero;
                bool special = behaviour != null && behaviour.ServerSteer(dt, position, out desired);
                if (!isAlive) return;
                if (special) DropBash();
                else if (bashTarget != null) desired = Bash(dt, position);
                else if (target != null) desired = isRanged ? Shoot(dt, position) : Chase(dt, position);
                else desired = Wander(dt, position);
                if (desired.sqrMagnitude > 0.0001f) desired = AvoidWalls(position, desired, dt);
                desired += Separation(position) * moveSpeed;
                desired = AvoidObstacles(position, desired);
                Locomote(position, desired, dt);
                Turn(dt);
                if (!special) TrackProgress(dt, desired);
                Recover(dt);
                UpdateAnimState();
            }
            FlushHitFx();
        }

        void Think()
        {
            Vector3 position = transform.position;
            float now = Time.time;
            if (hunted != null && (!hunted.IsSpawned || !hunted.isAlive)) hunted = null;
            if (target != null && (!target.IsSpawned || !target.isAlive || IsSafe(target.transform.position))) LoseTarget();
            nearestPlayerDistance = float.MaxValue;
            PlayerAgent best = null;
            float bestScore = float.MaxValue;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive) continue;
                Vector3 playerPosition = player.transform.position;
                float distance = Vector3.Distance(position, playerPosition);
                if (distance < nearestPlayerDistance)
                {
                    nearestPlayerDistance = distance;
                    nearestPlayerPosition = playerPosition;
                }
                if (returning || dismissed || IsSafe(playerPosition)) continue;
                bool provoked = player.OwnerClientId == lastAttackerClientId && now - lastAttackedTime < provokeMemory;
                if (now < ignoreUntil && !provoked) continue;
                float range = aggroRange * Stealth(player);
                if (player == target) range = Mathf.Max(range * 1.6f, attackRange + 8f);
                if (provoked) range = Mathf.Max(range, Mathf.Max(leashRange + 25f, 60f));
                if (player == hunted) range = huntRange;
                if (distance > range) continue;
                if (!provoked && player != hunted && leashRange > 0f && Flat(playerPosition - home).magnitude > leashRange + 5f) continue;
                float score = distance;
                if (player == target) score -= 5f;
                if (provoked) score -= 8f;
                if (player == hunted) score -= 12f;
                if (score >= bestScore) continue;
                bestScore = score;
                best = player;
            }
            if (best != target) SetTarget(best, true);
            if (leashRange > 0f && hunted == null && !returning && Flat(position - home).magnitude > leashRange)
            {
                returning = true;
                LoseTarget();
            }
            if (returning && Flat(position - home).magnitude < Mathf.Max(3f, patrolRadius * 0.5f)) returning = false;
            targetReachable = target != null && !isRanged && CanReach(target);
            if (target == null || isRanged || targetReachable || Flat(target.transform.position - blockedAnchor).sqrMagnitude > 9f)
            {
                blockedTime = 0f;
                if (target != null) blockedAnchor = target.transform.position;
            }
            bool wasSleeping = sleeping;
            sleeping = target == null && hunted == null && !returning && !dismissed && nearestPlayerDistance > sleepDistance;
            if (!sleeping || wasSleeping) return;
            planarVelocity = Vector3.zero;
            knockback = Vector3.zero;
            hasPatrolPoint = false;
            moving = false;
            if (animState.Value != (byte)EnemyAnim.Idle) animState.Value = (byte)EnemyAnim.Idle;
        }

        void SetTarget(PlayerAgent player, bool alertCamp)
        {
            bool fresh = target == null && player != null;
            target = player;
            targetReachable = false;
            bashTarget = null;
            frustration = 0f;
            bestApproach = float.MaxValue;
            if (player == null)
            {
                windupTimer = 0f;
                shotsLeft = 0;
                return;
            }
            sleeping = false;
            if (!fresh) return;
            AggroFxRpc();
            if (alertCamp && camp != null) camp.Alert(player, transform.position);
        }

        void LoseTarget() => SetTarget(null, false);

        void Provoke(ulong clientId)
        {
            lastAttackerClientId = clientId;
            lastAttackedTime = Time.time;
            ignoreUntil = 0f;
            thinkTimer = Mathf.Min(thinkTimer, 0.05f);
            if (dismissed) return;
            PlayerAgent attacker = Game.FindPlayer(clientId);
            if (attacker == null || !attacker.isAlive || IsSafe(attacker.transform.position)) return;
            if (returning && (leashRange <= 0f || Flat(attacker.transform.position - home).magnitude <= leashRange + 20f)) returning = false;
            if (target == null && !returning) SetTarget(attacker, true);
        }

        float Stealth(PlayerAgent player)
        {
            float scale = 1f;
            PlayerMotor motor = player.motor;
            if (motor != null)
            {
                byte flags = motor.moveFlags.Value;
                if ((flags & PlayerMotor.flagCrouching) != 0) scale *= 0.55f;
                if ((flags & PlayerMotor.flagProne) != 0) scale *= 0.2f;
                if ((flags & PlayerMotor.flagSprinting) != 0) scale *= 1.3f;
            }
            if (!isRoamer && Game.world != null && Game.world.isNight) scale *= 0.8f;
            return scale;
        }

        Vector3 Chase(float dt, Vector3 position)
        {
            Vector3 offset = target.transform.position - position;
            float vertical = offset.y;
            offset.y = 0f;
            float distance = offset.magnitude;
            Vector3 direction = distance > 0.001f ? offset / distance : Forward();
            faceDirection = direction;
            TrackFrustration(dt, distance, targetReachable);
            blockedTime += dt;
            if (blockedTime > giveUpSeconds && distance < 25f)
            {
                GiveUp(position);
                return Vector3.zero;
            }
            if (bashTarget != null) return Vector3.zero;
            if (windupTimer > 0f)
            {
                windupTimer -= dt * AttackSpeed();
                if (windupTimer > 0f) return Vector3.zero;
                windupTimer = 0f;
                cooldownTimer = attackCooldown;
                attackHold = attackHoldTime;
                Strike(distance, vertical, direction);
                return Vector3.zero;
            }
            if (cooldownTimer > 0f) cooldownTimer -= dt * AttackSpeed();
            else if (targetReachable && distance <= attackRange && Mathf.Abs(vertical) <= height + 1.5f && staggerTimer <= 0f)
            {
                windupTimer = Mathf.Max(0.05f, attackWindup);
                return Vector3.zero;
            }
            if (targetReachable && distance <= attackRange * 0.7f) return Vector3.zero;
            return direction * (moveSpeed * Dart(dt));
        }

        void GiveUp(Vector3 position)
        {
            blockedTime = 0f;
            ignoreUntil = Time.time + Random.Range(12f, 20f);
            lastAttackerClientId = DamageInfo.noClient;
            if (isRoamer || leashRange <= 0f) home = position;
            LoseTarget();
        }

        void Strike(float distance, float vertical, Vector3 direction)
        {
            knockback += direction * lungeSpeed;
            PlayerAgent victim = target;
            if (victim == null || !victim.isAlive || victim.vitals == null) return;
            if (distance > attackRange + 0.6f + lungeSpeed * 0.12f || Mathf.Abs(vertical) > height + 1.8f) return;
            if (!CanReach(victim) || !BossBase.AllowSummonHit(this, victim)) return;
            Vector3 point = victim.transform.position + Vector3.up * 1.1f;
            var info = new DamageInfo(damage, point, direction, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, attackerId, 0);
            DamageSystem.Apply(victim.vitals, info);
            AfterHit(victim, direction);
        }

        bool CanReach(PlayerAgent victim)
        {
            Vector3 from = transform.position + Vector3.up * Mathf.Clamp(height * 0.6f, 0.3f, 1.5f);
            Vector3 feet = victim.transform.position;
            if (!Physics.Linecast(from, feet + Vector3.up * 1.1f, blockMask, QueryTriggerInteraction.Ignore)) return true;
            return !Physics.Linecast(from, feet + Vector3.up * 1.6f, blockMask, QueryTriggerInteraction.Ignore);
        }

        void AfterHit(PlayerAgent victim, Vector3 direction)
        {
            PlayerVitals vitals = victim.vitals;
            if (vitals == null || !vitals.isAlive) return;
            if (behaviour != null) behaviour.ServerStruck(victim, direction);
            byte effect = 0;
            if (poisonDps > 0f && poisonSeconds > 0f)
            {
                vitals.ApplyPoison(poisonDps, poisonSeconds);
                effect = 1;
            }
            if (slowOnHit > 0f && slowSeconds > 0f)
            {
                vitals.ApplySlow(Fraction(slowOnHit) * 100f, slowSeconds);
                effect = 2;
            }
            if (hitKnockback > 0f && victim.motor != null) victim.motor.AddImpulse(direction * hitKnockback + Vector3.up * (hitKnockback * 0.3f));
            if (effect != 0) StatusNoticeRpc(effect, RpcTarget.Single(victim.OwnerClientId, RpcTargetUse.Temp));
        }

        Vector3 Shoot(float dt, Vector3 position)
        {
            Vector3 aim = AimPoint(target);
            Vector3 offset = Flat(target.transform.position - position);
            float distance = offset.magnitude;
            Vector3 direction = distance > 0.001f ? offset / distance : Forward();
            faceDirection = direction;
            if (shotsLeft > 0)
            {
                shotTimer -= dt;
                if (shotTimer <= 0f)
                {
                    shotTimer = burstInterval;
                    attackHold = attackHoldTime;
                    if (FireShot(aim)) shotsLeft--;
                    else shotsLeft = 0;
                    if (shotsLeft <= 0) cooldownTimer = attackCooldown * Random.Range(0.85f, 1.25f);
                }
                return Vector3.zero;
            }
            if (windupTimer > 0f)
            {
                windupTimer -= dt * AttackSpeed();
                if (windupTimer > 0f) return Vector3.zero;
                windupTimer = 0f;
                if (HasSight(aim))
                {
                    shotsLeft = Mathf.Max(1, burstCount);
                    shotTimer = 0f;
                }
                else
                {
                    cooldownTimer = 0.5f;
                }
                return Vector3.zero;
            }
            if (cooldownTimer > 0f) cooldownTimer -= dt * AttackSpeed();
            sightTimer -= dt;
            if (sightTimer <= 0f)
            {
                sightTimer = 0.25f;
                hasSight = distance <= attackRange * 1.4f && HasSight(aim);
            }
            if (cooldownTimer <= 0f && hasSight && distance <= attackRange && staggerTimer <= 0f)
            {
                windupTimer = Mathf.Max(0.1f, attackWindup);
                return Vector3.zero;
            }
            if (!hasSight || distance > attackRange * 0.85f) return direction * moveSpeed;
            if (distance < attackRange * 0.3f) return -direction * (moveSpeed * 0.8f);
            strafeTimer -= dt;
            if (strafeTimer <= 0f)
            {
                strafeTimer = Random.Range(1.1f, 2.6f);
                strafeSign = Random.value < 0.5f ? -1f : 1f;
            }
            return new Vector3(direction.z, 0f, -direction.x) * (strafeSign * moveSpeed * 0.55f);
        }

        bool FireShot(Vector3 aim)
        {
            ProjectileSystem projectiles = Game.projectiles;
            if (target == null || projectiles == null) return false;
            Vector3 eye = EyePoint();
            Vector3 muzzle = transform.TransformPoint(muzzleOffset);
            if (Physics.Linecast(eye, muzzle, blockMask, QueryTriggerInteraction.Ignore)) muzzle = eye;
            if (Physics.Linecast(muzzle, aim, blockMask, QueryTriggerInteraction.Ignore)) return false;
            float flight = Vector3.Distance(muzzle, aim) / Mathf.Max(20f, projectileSpeed);
            Vector3 forward = (aim + Vector3.up * (0.5f * bulletGravity * flight * flight) - muzzle).normalized;
            int count = Mathf.Max(1, pellets);
            for (int i = 0; i < count; i++)
            {
                var spec = new ProjectileSpec
                {
                    origin = muzzle,
                    velocity = Spread(forward, spreadAngle) * projectileSpeed,
                    gravity = 1f,
                    range = Mathf.Max(40f, attackRange * 2.5f),
                    damage = projectileDamage,
                    headshotMultiplier = 1.5f,
                    structureMultiplier = 0.05f,
                    ownerClientId = NetworkObjectId,
                    attackerKind = AttackerKind.Enemy,
                    weaponItem = weaponItem,
                    tracerColor = tracerColor
                };
                projectiles.SpawnServer(spec);
                projectiles.BroadcastShot(spec, DamageInfo.noClient);
            }
            MuzzleFxRpc();
            return true;
        }

        bool HasSight(Vector3 aim) => !Physics.Linecast(EyePoint(), aim, blockMask, QueryTriggerInteraction.Ignore);

        Vector3 EyePoint() => transform.position + Vector3.up * Mathf.Min(muzzleOffset.y, height * 0.9f);

        static Vector3 AimPoint(PlayerAgent player)
        {
            float chest = 1.15f;
            PlayerMotor motor = player.motor;
            if (motor != null && (motor.moveFlags.Value & PlayerMotor.flagCrouching) != 0) chest = 0.75f;
            if (motor != null && (motor.moveFlags.Value & PlayerMotor.flagProne) != 0) chest = 0.3f;
            if (motor != null && (motor.moveFlags.Value & PlayerMotor.flagSliding) != 0) chest = 0.5f;
            return player.transform.position + Vector3.up * chest;
        }

        Vector3 Bash(float dt, Vector3 position)
        {
            bashTimer += dt;
            blockedTime += dt;
            if (bashTarget == null || !bashTarget.IsSpawned || !bashTarget.isAlive || target == null || bashTimer > 15f)
            {
                DropBash();
                return Vector3.zero;
            }
            Vector3 offset = Flat(bashPoint - position);
            float distance = offset.magnitude;
            Vector3 direction = distance > 0.001f ? offset / distance : Forward();
            faceDirection = direction;
            float reach = radius + attackRange * 0.6f + 0.3f;
            if (windupTimer > 0f)
            {
                windupTimer -= dt * AttackSpeed();
                if (windupTimer > 0f) return Vector3.zero;
                windupTimer = 0f;
                cooldownTimer = attackCooldown;
                attackHold = attackHoldTime;
                HitStructure(direction);
                return Vector3.zero;
            }
            if (cooldownTimer > 0f) cooldownTimer -= dt * AttackSpeed();
            else if (distance <= reach && staggerTimer <= 0f)
            {
                if (BehindWall(bashTarget, bashContact))
                {
                    DropBash();
                    return Vector3.zero;
                }
                windupTimer = Mathf.Max(0.05f, attackWindup);
                return Vector3.zero;
            }
            return distance > reach * 0.8f ? direction * (moveSpeed * 0.6f) : Vector3.zero;
        }

        void HitStructure(Vector3 direction)
        {
            StructurePiece piece = bashTarget;
            if (piece == null || !piece.IsSpawned || !piece.isAlive) return;
            if (BehindWall(piece, bashContact))
            {
                DropBash();
                return;
            }
            var info = new DamageInfo(damage * structureDamageMultiplier, bashPoint, direction, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, attackerId, 0);
            piece.ApplyDamage(info);
            blockedTime = 0f;
            if (!piece.isAlive) DropBash();
        }

        void DropBash()
        {
            bashTarget = null;
            frustration = 0f;
            bestApproach = float.MaxValue;
        }

        bool BehindWall(StructurePiece piece, Vector3 contact)
        {
            if (piece.kind == PieceKind.Foundation) return false;
            Vector3 from = transform.position + Vector3.up * Mathf.Clamp(height * 0.6f, 0.3f, 1.5f);
            Vector3 offset = contact - from;
            float distance = offset.magnitude - 0.05f;
            if (distance <= 0f) return false;
            int count = Physics.RaycastNonAlloc(from, offset.normalized, coverHits, distance, Layers.structureMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                StructurePiece cover = coverHits[i].collider.GetComponentInParent<StructurePiece>();
                if (cover == null || cover == piece || !cover.isAlive || BuildingSystem.CommonEnemyCanBreak(cover)) continue;
                if (cover.kind == PieceKind.Door || BuildText.IsWallLike(cover.kind)) return true;
            }
            return false;
        }

        bool FindBashTarget()
        {
            if (target == null) return false;
            Vector3 origin = transform.position + Vector3.up * (height * 0.5f);
            int count = Physics.OverlapSphereNonAlloc(origin, radius + attackRange + 0.8f, overlapBuffer, Layers.structureMask, QueryTriggerInteraction.Ignore);
            StructurePiece choice = null;
            Vector3 choicePoint = origin;
            Vector3 choiceContact = origin;
            float best = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Collider hit = overlapBuffer[i];
                overlapBuffer[i] = null;
                if (hit == null) continue;
                StructurePiece piece = hit.GetComponentInParent<StructurePiece>();
                if (piece == null || !piece.IsSpawned || !piece.isAlive || !BuildingSystem.CommonEnemyCanBreak(piece) || !OwnedByTarget(piece)) continue;
                Vector3 point = hit.bounds.ClosestPoint(origin);
                float distance = (point - origin).sqrMagnitude;
                if (distance >= best) continue;
                Vector3 contact = hit.ClosestPoint(origin);
                if (BehindWall(piece, contact)) continue;
                best = distance;
                choice = piece;
                choicePoint = point;
                choiceContact = contact;
            }
            if (choice == null)
            {
                choice = FindWeakSpot(origin, out choicePoint);
                choiceContact = choicePoint;
            }
            if (choice == null) return false;
            bashTarget = choice;
            bashPoint = choicePoint;
            bashContact = choiceContact;
            bashTimer = 0f;
            windupTimer = 0f;
            return true;
        }

        StructurePiece FindWeakSpot(Vector3 origin, out Vector3 point)
        {
            point = origin;
            if (Game.building == null) return null;
            Game.building.QueryNearby(origin, weakSpotRange, weakSpots);
            StructurePiece choice = null;
            float best = float.MaxValue;
            for (int i = 0; i < weakSpots.Count; i++)
            {
                StructurePiece piece = weakSpots[i];
                if (piece.kind != PieceKind.Door && !BuildText.IsWallLike(piece.kind)) continue;
                if (!BuildingSystem.CommonEnemyCanBreak(piece) || Mathf.Abs(piece.center.y - origin.y) > 2f || !OwnedByTarget(piece)) continue;
                float distance = (piece.center - origin).sqrMagnitude * (piece.kind == PieceKind.Door ? 0.5f : 1f);
                if (distance >= best) continue;
                best = distance;
                choice = piece;
            }
            if (choice != null) point = choice.center;
            return choice;
        }

        bool OwnedByTarget(StructurePiece piece)
        {
            if (target == null) return false;
            string owner = piece.ownerName.Value.ToString();
            if (Game.groups != null) return Game.groups.IsAllyOf(owner, piece.groupId.Value, target);
            return owner == target.displayName;
        }

        Vector3 Wander(float dt, Vector3 position)
        {
            windupTimer = 0f;
            shotsLeft = 0;
            if (returning)
            {
                Vector3 back = Flat(home - position);
                float remaining = back.magnitude;
                if (remaining < 0.5f) return Vector3.zero;
                faceDirection = back / remaining;
                Regenerate(dt);
                return faceDirection * moveSpeed;
            }
            if (dismissed)
            {
                Vector3 away = Flat(position - nearestPlayerPosition);
                if (away.sqrMagnitude < 0.01f) away = Forward();
                faceDirection = away.normalized;
                return faceDirection * moveSpeed;
            }
            if (hunted != null && Time.time >= ignoreUntil && !IsSafe(hunted.transform.position))
            {
                Vector3 toPrey = Flat(hunted.transform.position - position);
                float gap = toPrey.magnitude;
                if (gap > 2f)
                {
                    faceDirection = toPrey / gap;
                    return faceDirection * (moveSpeed * 0.85f);
                }
            }
            if (!hasPatrolPoint)
            {
                patrolTimer -= dt;
                if (patrolTimer > 0f) return Vector3.zero;
                Vector2 offset = Random.insideUnitCircle * patrolRadius;
                patrolPoint = home + new Vector3(offset.x, 0f, offset.y);
                hasPatrolPoint = true;
            }
            Vector3 toPoint = Flat(patrolPoint - position);
            float distance = toPoint.magnitude;
            if (distance < 0.8f)
            {
                hasPatrolPoint = false;
                patrolTimer = Random.Range(2.5f, 7.5f);
                return Vector3.zero;
            }
            faceDirection = toPoint / distance;
            return faceDirection * (moveSpeed * 0.4f);
        }

        void Regenerate(float dt)
        {
            float top = healthMax.Value;
            float current = health.Value;
            if (current >= top) return;
            health.Value = Mathf.Min(top, current + top * 0.2f * dt);
        }

        Vector3 AvoidWalls(Vector3 position, Vector3 desired, float dt)
        {
            float speed = desired.magnitude;
            Vector3 direction = desired / speed;
            if (followTimer > 0f) followTimer -= dt;
            probeTimer -= dt;
            if (probeTimer <= 0f)
            {
                probeTimer = 0.12f;
                float castRadius = Mathf.Clamp(radius * 0.8f, 0.15f, 0.6f);
                float probe = Mathf.Max(1.1f, radius + speed * 0.4f);
                float stepHeight = controller != null ? controller.stepOffset : 0.3f;
                Vector3 low = position + Vector3.up * (castRadius + Mathf.Max(0.12f, stepHeight + 0.04f));
                wallAhead = Physics.SphereCast(low, castRadius, direction, out RaycastHit hit, probe, blockMask, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.6f && hit.point.y - position.y > stepHeight;
                ledgeAhead = false;
                doorAhead = wallAhead && target != null && FindDoor(hit.collider, position, direction);
                if (wallAhead)
                {
                    wallNormal = Flat(hit.normal).normalized;
                    if (wallNormal.sqrMagnitude < 0.01f) wallNormal = -direction;
                    if (jumpSpeed > 0f)
                    {
                        float jumpHeight = jumpSpeed * jumpSpeed / (-2f * gravity);
                        Vector3 high = position + Vector3.up * (jumpHeight + castRadius + 0.05f);
                        ledgeAhead = !Physics.SphereCast(new Ray(high, direction), castRadius, probe, blockMask, QueryTriggerInteraction.Ignore);
                    }
                    if (followTimer <= 0f)
                    {
                        Vector3 tangent = new Vector3(-wallNormal.z, 0f, wallNormal.x);
                        followSide = Vector3.Dot(tangent, direction) >= 0f ? 1f : -1f;
                        followTimer = 2.5f;
                    }
                }
            }
            if (!wallAhead) return desired;
            if (doorAhead)
            {
                Vector3 toDoor = Flat(doorPoint - position);
                return toDoor.sqrMagnitude > 0.04f ? toDoor.normalized * speed : desired;
            }
            if (ledgeAhead)
            {
                if (controller != null && controller.isGrounded) wantsJump = true;
                return desired;
            }
            Vector3 along = new Vector3(-wallNormal.z, 0f, wallNormal.x) * followSide;
            return (along * 0.9f + wallNormal * 0.25f).normalized * speed;
        }

        bool FindDoor(Collider hit, Vector3 position, Vector3 direction)
        {
            WorldDoors doors = WorldDoors.instance;
            if (doors == null || hit.gameObject.layer != Layers.world) return false;
            WorldDoor door = hit.GetComponentInParent<WorldDoor>();
            if (door == null) door = doors.Ahead(position, direction, 1.9f);
            if (door == null) return false;
            Vector3 through = door.doorway.rotation * Vector3.forward;
            if (Vector3.Dot(position - door.doorway.position, through) > 0f) through = -through;
            doorPoint = door.doorway.position + through * 0.7f;
            if (door.state == WorldDoors.closed) doors.ServerPush(door, this);
            return true;
        }

        Vector3 Separation(Vector3 position)
        {
            EnemyManager manager = Game.enemies;
            if (manager == null) return Vector3.zero;
            float range = radius * 2.2f;
            manager.QueryRadius(position, range + 1.2f, neighbours);
            Vector3 steer = Vector3.zero;
            for (int i = 0; i < neighbours.Count; i++)
            {
                Enemy other = neighbours[i];
                if (other == this) continue;
                Vector3 offset = Flat(position - other.transform.position);
                float reach = Mathf.Max(range, (radius + other.radius) * 1.15f);
                float sqr = offset.sqrMagnitude;
                if (sqr >= reach * reach) continue;
                float distance = Mathf.Sqrt(sqr);
                Vector3 away = distance > 0.0001f ? offset / distance : PlanarDirection(NetworkObjectId + (ulong)i);
                float push = 1f - distance / reach;
                if (distance < radius + other.radius) push *= 2f;
                steer += away * push;
            }
            neighbours.Clear();
            return Vector3.ClampMagnitude(steer, 1.5f);
        }

        Vector3 AvoidObstacles(Vector3 position, Vector3 desired)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return desired;
            obstacles.Clear();
            terrain.QueryObstacles(position, radius + 3f, obstacles);
            for (int i = 0; i < obstacles.Count; i++)
            {
                Obstacle obstacle = obstacles[i];
                Vector3 offset = Flat(position - obstacle.position);
                float distance = offset.magnitude;
                if (distance < 0.0001f) continue;
                Vector3 normal = offset / distance;
                float minimum = radius + obstacle.radius;
                float proximity = 1f - Mathf.Clamp01((distance - minimum) / 1.5f);
                if (proximity <= 0f) continue;
                float into = -Vector3.Dot(desired, normal);
                if (into <= 0f) continue;
                Vector3 tangent = new Vector3(-normal.z, 0f, normal.x);
                if (Vector3.Dot(tangent, desired) < 0f) tangent = -tangent;
                desired += (normal + tangent) * (into * proximity);
            }
            obstacles.Clear();
            return desired;
        }

        void Locomote(Vector3 position, Vector3 desired, float dt)
        {
            if (behaviour != null && behaviour.ServerMove(dt, position, desired)) return;
            if (controller == null || !controller.enabled) return;
            float speedScale = SpeedMultiplier() * WaterFactor(position);
            planarVelocity = Vector3.MoveTowards(planarVelocity, Flat(desired) * speedScale, acceleration * dt);
            knockback = Vector3.Lerp(knockback, Vector3.zero, 1f - Mathf.Exp(-knockbackDecay * dt));
            Vector3 step = KeepOnLand(position, (planarVelocity + knockback) * dt);
            if (step.sqrMagnitude > 0f && !IsSafe(position) && IsSafe(position + step * 8f))
            {
                step = Vector3.zero;
                planarVelocity = Vector3.zero;
                knockback = Vector3.zero;
            }
            if (controller.isGrounded)
            {
                if (verticalSpeed < 0f) verticalSpeed = -2f;
                if (wantsJump) verticalSpeed = jumpSpeed;
            }
            else
            {
                verticalSpeed = Mathf.Max(verticalSpeed + gravity * dt, -40f);
            }
            wantsJump = false;
            controller.Move(new Vector3(step.x, verticalSpeed * dt, step.z));
        }

        Vector3 KeepOnLand(Vector3 position, Vector3 step)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return step;
            if (Walkable(terrain, position + step) || !Walkable(terrain, position)) return step;
            var alongX = new Vector3(step.x, 0f, 0f);
            if (Walkable(terrain, position + alongX))
            {
                planarVelocity.z = 0f;
                knockback.z = 0f;
                return alongX;
            }
            var alongZ = new Vector3(0f, 0f, step.z);
            if (Walkable(terrain, position + alongZ))
            {
                planarVelocity.x = 0f;
                knockback.x = 0f;
                return alongZ;
            }
            planarVelocity = Vector3.zero;
            knockback = Vector3.zero;
            return Vector3.zero;
        }

        static bool Walkable(TerrainGenerator terrain, Vector3 point)
        {
            if (terrain.GetHeight(point.x, point.z) <= terrain.seaLevel - 1.1f) return false;
            return !terrain.IsCaveFootprint(point.x, point.z) || terrain.IsInsideCave(point + Vector3.up);
        }

        float WaterFactor(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return 1f;
            return terrain.GetHeight(position.x, position.z) < terrain.seaLevel - 0.2f ? 0.65f : 1f;
        }

        void Turn(float dt)
        {
            Vector3 direction = faceDirection;
            if (direction.sqrMagnitude < 0.0001f)
            {
                direction = Flat(planarVelocity);
                if (direction.sqrMagnitude < 0.25f) return;
            }
            float goal = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            yaw = Mathf.LerpAngle(yaw, goal, 1f - Mathf.Exp(-turnSharpness * dt));
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        void TrackProgress(float dt, Vector3 desired)
        {
            progressTimer += dt;
            if (progressTimer < 0.75f) return;
            Vector3 position = transform.position;
            float moved = Flat(position - progressAnchor).magnitude;
            if (desired.sqrMagnitude > 0.25f && moved < 0.35f) stuckTime += progressTimer;
            else stuckTime = Mathf.Max(0f, stuckTime - progressTimer);
            progressTimer = 0f;
            progressAnchor = position;
            if (stuckTime < 3f) return;
            if (target != null && !isRanged && bashTarget == null && FindBashTarget())
            {
                stuckTime = 0f;
                return;
            }
            followSide = -followSide;
            followTimer = 2.5f;
            hasPatrolPoint = false;
            if (stuckTime < 8f) return;
            stuckTime = 0f;
            knockback += Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * 3f;
        }

        void TrackFrustration(float dt, float distance, bool reachable)
        {
            if (reachable && distance <= attackRange + 0.5f)
            {
                frustration = 0f;
                bestApproach = distance;
                return;
            }
            if (distance < bestApproach - 0.5f)
            {
                bestApproach = distance;
                frustration = 0f;
                return;
            }
            frustration += dt;
            if (frustration < 4f) return;
            frustration = 1.5f;
            bestApproach = distance;
            if (distance < 16f && bashTarget == null && FindBashTarget()) return;
            followSide = -followSide;
            followTimer = 2.5f;
        }

        void Recover(float dt)
        {
            recoverTimer -= dt;
            if (recoverTimer > 0f) return;
            recoverTimer = 0.5f;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            Vector3 position = transform.position;
            if (terrain.IsBuriedInCave(position))
            {
                Place(new Vector3(position.x, terrain.SurfaceHeight(position.x, position.z) + 0.3f, position.z));
                return;
            }
            float ground = terrain.GetHeight(position.x, position.z);
            if (position.y > ground - 4f) return;
            Place(new Vector3(position.x, Mathf.Max(ground, terrain.seaLevel) + 0.3f, position.z));
        }

        void Place(Vector3 position)
        {
            bool wasEnabled = controller != null && controller.enabled;
            if (wasEnabled) controller.enabled = false;
            transform.position = position;
            verticalSpeed = 0f;
            if (wasEnabled) controller.enabled = true;
        }

        void UpdateAnimState()
        {
            EnemyAnim next;
            if (windupTimer > 0f) next = EnemyAnim.Windup;
            else if (attackHold > 0f || shotsLeft > 0) next = EnemyAnim.Attack;
            else
            {
                float speed = Flat(planarVelocity).sqrMagnitude;
                moving = moving ? speed > 0.09f : speed > 0.5f;
                next = moving ? EnemyAnim.Move : EnemyAnim.Idle;
            }
            if (behaviour != null) next = behaviour.ServerPose(next);
            byte value = (byte)next;
            if (animState.Value != value) animState.Value = value;
        }

        void TickStatuses(float dt)
        {
            if (slowTimer > 0f)
            {
                slowTimer -= dt;
                if (slowTimer <= 0f) slowFraction = 0f;
            }
            if (frostTimer > 0f)
            {
                frostTimer -= dt;
                if (frostTimer <= 0f) frostFraction = 0f;
            }
            if (poisonTimer > 0f)
            {
                poisonTimer -= dt;
                poisonTick -= dt;
                if (poisonTick <= 0f)
                {
                    poisonTick += 0.5f;
                    PoisonTick();
                }
            }
            RefreshStatus();
        }

        void PoisonTick()
        {
            var info = new DamageInfo(poisonRate * 0.5f, center, Vector3.zero, DamageSource.Poison);
            if (poisonSource != DamageInfo.noClient && Game.FindPlayer(poisonSource) != null) info = info.WithAttacker(AttackerKind.Player, poisonSource, 0);
            DamageSystem.Apply(this, info);
        }

        void RefreshStatus()
        {
            byte flags = 0;
            if (slowTimer > 0f) flags |= 1;
            if (poisonTimer > 0f) flags |= 2;
            if (frostTimer > 0f) flags |= 4;
            if (statusFlags.Value != flags) statusFlags.Value = flags;
        }

        float SpeedMultiplier() => Mathf.Max(0.15f, (1f - slowFraction) * (1f - frostFraction));

        float AttackSpeed() => Mathf.Max(0.3f, 1f - frostFraction * 0.6f);

        float Dart(float dt)
        {
            if (dartCycle <= 0f) return 1f;
            dartClock += dt;
            float phase = dartClock % dartCycle / dartCycle;
            return phase < 0.55f ? 1.45f : 0.12f;
        }

        void Stagger()
        {
            windupTimer = 0f;
            shotsLeft = 0;
            staggerTimer = 0.45f;
        }

        void ApplyKnockback(DamageInfo info)
        {
            if (knockbackScale <= 0f) return;
            Vector3 push = Flat(info.direction);
            if (push.sqrMagnitude < 0.0001f) push = Flat(transform.position - info.point);
            if (push.sqrMagnitude < 0.0001f) return;
            float strength = Mathf.Clamp(info.amount * 0.08f, 0.4f, 3f) * knockbackScale;
            if (info.source == DamageSource.Explosion) strength *= 2f;
            knockback = Vector3.ClampMagnitude(knockback + push.normalized * strength, 9f);
        }

        void Die(DamageInfo info)
        {
            windupTimer = 0f;
            shotsLeft = 0;
            bashTarget = null;
            target = null;
            animState.Value = (byte)EnemyAnim.Dead;
            statusFlags.Value = 0;
            deathTimer = despawnDelay;
            pendingHit = false;
            pendingCritical = false;
            if (controller != null) controller.enabled = false;
            DropLoot(ResolveKiller(info));
            if (behaviour != null) behaviour.ServerDied(info);
            DiedFxRpc(center, info.direction);
            if (camp != null) camp.Forget(this);
        }

        PlayerAgent ResolveKiller(DamageInfo info)
        {
            if (info.fromPlayer) return Game.FindPlayer(info.attackerClientId);
            if (lastAttackerClientId != DamageInfo.noClient && Time.time - lastAttackedTime < 15f) return Game.FindPlayer(lastAttackerClientId);
            return null;
        }

        void DropLoot(PlayerAgent killer)
        {
            ItemDatabase items = Game.items;
            if (items == null) return;
            Vector3 origin = center;
            float coinLuck = 1f;
            float lootLuck = 0f;
            if (killer != null && killer.stats != null)
            {
                coinLuck = Mathf.Max(0f, killer.stats.Multiplier(StatId.CoinLuckPercent));
                lootLuck = killer.stats.Get(StatId.LootLuckPercent);
            }
            int index = 0;
            int coins = Mathf.RoundToInt(Random.Range(coinMin, coinMax + 1) * coinLuck * rewardMultiplier);
            if (coins > 0) Drop(items.Create("coin", coins), origin, index++);
            if (!string.IsNullOrEmpty(lootTableId) && Game.data != null)
            {
                LootTable table = Game.data.FindLoot(lootTableId);
                if (table != null)
                {
                    lootBuffer.Clear();
                    table.Roll(lootBuffer, lootLuck);
                    for (int i = 0; i < lootBuffer.Count; i++) Drop(lootBuffer[i], origin, index++);
                    lootBuffer.Clear();
                }
            }
            if (drops != null)
            {
                for (int i = 0; i < drops.Length; i++) index = Roll(items, drops[i], origin, index);
            }
            EnemyGun current = gun;
            if (current == null) return;
            index = Roll(items, current.ammoDrop, origin, index);
            if (current.item == null || Random.value >= current.gunDropChance) return;
            int rounds = current.item.weapon != null ? Random.Range(0, Mathf.Max(1, current.item.weapon.magazineSize / 2) + 1) : 0;
            Drop(new ItemStack(items.IndexOf(current.item), 1, rounds), origin, index);
        }

        int Roll(ItemDatabase items, EnemyDrop drop, Vector3 origin, int index)
        {
            if (drop == null || string.IsNullOrEmpty(drop.itemId) || Random.value >= drop.chance) return index;
            int amount = Random.Range(Mathf.Max(1, drop.min), Mathf.Max(drop.min, drop.max) + 1);
            Drop(items.Create(drop.itemId, amount), origin, index);
            return index + 1;
        }

        static void Drop(ItemStack stack, Vector3 origin, int index)
        {
            if (stack.isEmpty) return;
            Vector2 scatter = Random.insideUnitCircle * Mathf.Min(1.3f, 0.25f + index * 0.25f);
            WorldItem.ServerSpawn(stack, origin + new Vector3(scatter.x, 0.3f, scatter.y));
        }

        void FlushHitFx()
        {
            if (!pendingHit) return;
            pendingHit = false;
            bool critical = pendingCritical;
            pendingCritical = false;
            if (isAlive) HitFxRpc(pendingPoint, pendingDirection, critical, pendingMelee);
        }

        bool IsSafe(Vector3 position) => Game.pois != null && Game.pois.IsSafeZone(position);

        Vector3 Forward() => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        static float Fraction(float percent) => Mathf.Clamp(percent > 1f ? percent / 100f : percent, 0f, 0.85f);

        static Vector3 Spread(Vector3 direction, float angle)
        {
            if (angle <= 0f) return direction;
            Vector2 offset = Random.insideUnitCircle * Mathf.Tan(angle * Mathf.Deg2Rad);
            Vector3 right = Vector3.Cross(Vector3.up, direction);
            if (right.sqrMagnitude < 0.0001f) right = Vector3.right;
            right.Normalize();
            Vector3 up = Vector3.Cross(direction, right);
            return (direction + right * offset.x + up * offset.y).normalized;
        }

        static Vector3 PlanarDirection(ulong seed)
        {
            float angle = (Scramble(seed) % 6283UL) * 0.001f;
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        }

        static ulong Scramble(ulong value)
        {
            value ^= value >> 33;
            value *= 0xff51afd7ed558ccdUL;
            value ^= value >> 33;
            value *= 0xc4ceb9fe1a85ec53UL;
            value ^= value >> 33;
            return value;
        }

        void ApplyGun()
        {
            EnemyGun current = gun;
            if (current == null) return;
            isRanged = true;
            pellets = Mathf.Max(1, current.pellets);
            projectileDamage = current.damage;
            spreadAngle = current.spread;
            burstCount = Mathf.Max(1, current.burst);
            burstInterval = Mathf.Max(0.05f, current.burstInterval);
            attackRange = Mathf.Max(4f, current.range);
            projectileSpeed = Mathf.Max(20f, current.speed);
            attackWindup = Mathf.Max(0.1f, current.windup);
            attackCooldown = Mathf.Max(0.2f, current.cooldown);
            muzzleOffset = current.muzzleOffset;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void HitFxRpc(Vector3 point, Vector3 direction, bool critical, bool melee)
        {
            if (animator != null) animator.PlayHit(point, direction, critical, melee);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void DiedFxRpc(Vector3 point, Vector3 direction)
        {
            if (animator != null) animator.PlayDeath(point, direction);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void MuzzleFxRpc()
        {
            if (animator != null) animator.PlayMuzzle();
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void AggroFxRpc()
        {
            if (animator != null) animator.PlayAggro();
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void VanishFxRpc()
        {
            if (animator != null) animator.PlayVanish();
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void StatusNoticeRpc(byte effect, RpcParams rpcParams)
        {
            if (animator != null) animator.PlayStatusHit(effect);
        }
    }
}
