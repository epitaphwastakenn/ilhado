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
        const int reachMask = blockMask | 1 << Layers.pane;
        const int walkMask = blockMask | Layers.vehicleHullMask;
        const float giveUpSeconds = 24f;
        const float weakSpotRange = 9f;
        const float fighterSpacing = 1.7f;

        static readonly List<Enemy> neighbours = new List<Enemy>(32);
        static readonly List<Obstacle> obstacles = new List<Obstacle>(16);
        static readonly List<ItemStack> lootBuffer = new List<ItemStack>(16);
        static readonly Collider[] overlapBuffer = new Collider[48];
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
        public Collider headHit;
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
        public float corpseTime;

        public NetworkVariable<float> health = new NetworkVariable<float>(45f);
        public NetworkVariable<float> healthMax = new NetworkVariable<float>(45f);
        public NetworkVariable<byte> animState = new NetworkVariable<byte>(0);
        public NetworkVariable<byte> statusFlags = new NetworkVariable<byte>(0);

        CharacterController controller;
        GameObject hitbox;
        EnemyAnimator animator;
        Vector3 planarVelocity;
        Vector3 perchSlide;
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
        float patrolLimit;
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
        Vector3 intended;
        float frustration;
        float bestApproach = float.MaxValue;
        StructurePiece bashTarget;
        Vector3 bashPoint;
        Vector3 bashContact;
        float bashTimer;
        float siegeTimer;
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
        Vector3 doorSlide;
        float dodgeTimer;
        Vector3 dodgeDirection;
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
        bool corpseSettled;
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

        public Transform body { get; private set; }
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
        public float stuckSeconds => stuckTime;
        public bool targetInReach => targetReachable;
        public static float serverMilliseconds { get; set; }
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
            body = transform;
            controller = GetComponent<CharacterController>();
            animator = GetComponent<EnemyAnimator>();
            behaviour = GetComponent<EnemyBehaviour>();
            family = behaviour as EnemyBehaviourHenchman;
            animal = behaviour as AnimalBehaviour;
            Transform shell = transform.Find("Hitbox");
            hitbox = shell != null ? shell.gameObject : null;
            yaw = transform.eulerAngles.y;
        }

        public override void OnNetworkSpawn()
        {
            variant = guns != null && guns.Length > 0 ? (int)(Scramble(NetworkObjectId) % (ulong)guns.Length) : -1;
            ApplyGun();
            BeginChampion();
            if (Game.enemies != null) Game.enemies.Register(this);
            if (isPolice) marksmen.Add(NetworkObjectId);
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
            VistaFade.Enter(gameObject);
        }

        public override void OnNetworkDespawn()
        {
            if (Game.enemies != null) Game.enemies.Unregister(this);
            champion.OnValueChanged -= OnChampionChanged;
            if (IsServer && camp != null) camp.Forget(this);
            marksmen.Remove(NetworkObjectId);
        }

        public override void OnDestroy()
        {
            if (Game.enemies != null) Game.enemies.Unregister(this);
            base.OnDestroy();
        }

        public void ServerPrepare(float healthMultiplier, Vector3 homePosition)
        {
            prepared = true;
            zoneNative = Deadzone.Contains(homePosition, 0f);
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

        public void ServerFace(float angle)
        {
            yaw = angle;
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            faceDirection = transform.forward;
        }

        public void ServerMakeRoamer(PlayerAgent prey)
        {
            isRoamer = true;
            nearestPlayer = prey;
            leashRange = 0f;
            sleeping = false;
            thinkTimer = 0f;
        }

        public void ServerHunt(PlayerAgent player)
        {
            if (!IsServer || player == null || isAnimal) return;
            hunted = player;
            sleeping = false;
            returning = false;
            thinkTimer = 0f;
        }

        public void ServerAlert(PlayerAgent player)
        {
            if (!IsServer || isAnimal || !isAlive || player == null || !player.isAlive || engaged || returning || dismissed) return;
            if (IsSafe(player.transform.position) || IsWarded(player.transform.position)) return;
            suspect = player;
            suspicion = Mathf.Max(suspicion, 0.8f);
            Vector2 blur = Random.insideUnitCircle * 2.5f;
            Investigate(player.transform.position + new Vector3(blur.x, 0f, blur.y), true);
        }

        public void ServerFace(Vector3 direction)
        {
            direction.y = 0f;
            if (!IsServer || direction.sqrMagnitude < 0.0001f) return;
            yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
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
            if (isChampion && info.source != DamageSource.Debug)
            {
                amount = ChampionGuard(info, amount);
                if (amount <= 0f) return;
            }
            sleeping = false;
            lastHurtTime = Time.time;
            if (isAnimal) NoteAttacker(info);
            else if (info.fromPlayer && !(isPolice && info.accidental)) ProvokeBy(info);
            else if (info.attackerKind == AttackerKind.Enemy) ProvokeByCreature(FromAttacker(info));
            else if (Defenses.IsDevice(info)) Resent(info);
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

        void Soften()
        {
            if (controller != null && controller.enabled) controller.enabled = false;
            if (hitbox != null && hitbox.activeSelf) hitbox.SetActive(false);
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (sleeping && SleepsOn(Time.deltaTime)) return;
            if (animState.Value == (byte)EnemyAnim.Dead) Soften();
            float dt = Time.deltaTime;
            if (resting && RestsOn(ref dt)) return;
            TickPass(dt);
            if (!IsServer) return;
            long started = System.Diagnostics.Stopwatch.GetTimestamp();
            ServerTick(dt);
            serverMilliseconds += (System.Diagnostics.Stopwatch.GetTimestamp() - started) * 1000f / System.Diagnostics.Stopwatch.Frequency;
        }

        void ServerTick(float dt)
        {
            if (dt <= 0f) return;
            if (!isAlive)
            {
                if (!corpseSettled) SettleCorpse(dt);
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
                if (animal != null) ThinkAnimal();
                else Think();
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
            if (isTossed)
            {
                TossTick(dt);
                FlushHitFx();
                return;
            }
            if (!sleeping)
            {
                if (staggerTimer > 0f) staggerTimer -= dt;
                if (attackHold > 0f) attackHold -= dt;
                Vector3 position = transform.position;
                if (TickLeap(dt, position))
                {
                    FlushHitFx();
                    return;
                }
                faceDirection = Vector3.zero;
                navigating = false;
                calmTurn = false;
                Vector3 desired = Vector3.zero;
                bool special = behaviour != null && behaviour.ServerSteer(dt, position, out desired);
                if (!isAlive) return;
                if (!special) TakeGrudge(position);
                if (special) DropBash();
                else if (bashTarget != null) desired = Bash(dt, position);
                else if (engaged) desired = isRanged ? Shoot(dt, position) : Chase(dt, position);
                else desired = Wander(dt, position);
                if (desired.sqrMagnitude > 0.0001f && !(special && behaviour.holdsCourse)) desired = AvoidWalls(position, desired, dt);
                bool free = special && behaviour.ownsSpace;
                if (!free) desired += Separation(position) * (moveSpeed * (navigating ? 0.6f : 1f));
                if (!navigating && !free) desired = AvoidObstacles(position, desired);
                if (dodgeTimer > 0f)
                {
                    dodgeTimer -= dt;
                    if (!special && desired.sqrMagnitude > 0.25f) desired = dodgeDirection * moveSpeed;
                }
                Locomote(position, desired, dt);
                Turn(dt);
                if (!special) TrackProgress(dt, desired);
                if (!free) Recover(dt);
                UpdateAnimState();
                resting = CanRest(position);
            }
            FlushHitFx();
        }

        void SetTarget(PlayerAgent player, bool alertCamp)
        {
            bool fresh = target == null && player != null;
            bool changed = target != player;
            target = player;
            targetReachable = false;
            bashTarget = null;
            frustration = 0f;
            bestApproach = float.MaxValue;
            if (changed)
            {
                spotKind = SpotKind.None;
                windupTimer = 0f;
                shotsLeft = 0;
                hasSight = false;
                ForgetRoute();
            }
            if (player == null) return;
            sleeping = false;
            SetFoe(null);
            mood = EnemyMood.Combat;
            Remember(player, Game.enemies.TraceOf(player));
            if (!fresh) return;
            flanked = false;
            acquireTimer = Random.Range(0.25f, 0.55f);
            AggroFxRpc();
            if (alertCamp && camp != null) camp.Alert(player, transform.position);
        }

        void LoseTarget() => SetTarget(null, false);

        void ProvokeBy(DamageInfo info)
        {
            PlayerAgent attacker = Game.FindPlayer(info.attackerClientId);
            Vector3 direction = info.source == DamageSource.Bullet || info.source == DamageSource.Melee ? info.direction : Vector3.zero;
            Provoke(info.attackerClientId, direction, attacker != null ? Vector3.Distance(attacker.transform.position, transform.position) : 30f);
        }

        void Provoke(ulong clientId, Vector3 direction, float distance)
        {
            lastAttackerClientId = clientId;
            lastAttackedTime = Time.time;
            ignoreUntil = 0f;
            thinkTimer = Mathf.Min(thinkTimer, 0.05f);
            if (dismissed) return;
            PlayerAgent attacker = Game.FindPlayer(clientId);
            if (attacker == null || !attacker.isAlive || IsSafe(attacker.transform.position)) return;
            if (IsWarded(attacker.transform.position))
            {
                Withdraw();
                return;
            }
            if (returning && (leashRange <= 0f || Flat(attacker.transform.position - home).magnitude <= leashRange + 20f)) returning = false;
            if (target != null || returning) return;
            if (foe != null) SetFoe(null);
            suspicion = 1f;
            suspect = attacker;
            if (distance < 4f)
            {
                SetTarget(attacker, true);
                return;
            }
            Vector3 back = Flat(-direction);
            Vector3 truth = Flat(attacker.transform.position - transform.position);
            if (back.sqrMagnitude < 0.01f || Vector3.Angle(back, truth) > 75f) back = truth;
            back.Normalize();
            Vector2 error = Random.insideUnitCircle * (1f + distance * 0.1f);
            Investigate(transform.position + back * Mathf.Min(distance, 45f) + new Vector3(error.x, 0f, error.y), true);
            reactTimer = 0.15f;
            if (camp != null) camp.Alarm(this, interest);
        }

        Vector3 Chase(float dt, Vector3 position)
        {
            bool knows = knowsPrey;
            Vector3 believed = target != null ? believedPosition : PreyFeet();
            Vector3 offset = believed - position;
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
                cooldownTimer = RestAfterStrike();
                attackHold = attackHoldTime;
                Strike(distance, vertical, direction);
                return Vector3.zero;
            }
            if (foe != null && target == null) distance = Mathf.Max(0f, distance - foe.radius);
            if (cooldownTimer > 0f) cooldownTimer -= dt * AttackSpeed();
            else if (targetReachable && distance <= attackRange && Mathf.Abs(vertical) <= height + 1.5f && staggerTimer <= 0f)
            {
                windupTimer = Mathf.Max(0.05f, attackWindup);
                return Vector3.zero;
            }
            if (targetReachable && distance <= attackRange * 0.7f)
            {
                navigating = false;
                return Vector3.zero;
            }
            Vector3 step = Travel(position, believed, dt);
            if (navigating && navEnded || distance < 0.8f && Mathf.Abs(vertical) < 2.2f)
            {
                if (!knows && target != null && route != NavRoute.Partial)
                {
                    BeginSearch();
                    return Vector3.zero;
                }
                if (!targetReachable && route == NavRoute.Partial && target != null)
                {
                    siegeTimer -= dt;
                    if (siegeTimer <= 0f)
                    {
                        siegeTimer = 0.8f;
                        if (FindBashTarget()) return Vector3.zero;
                    }
                }
                return Vector3.zero;
            }
            if (navigating && step.sqrMagnitude > 0.01f && (distance > 4f || !targetReachable)) faceDirection = step;
            return step * (moveSpeed * Dart(dt));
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
            if (victim == null && foe != null)
            {
                StrikeFoe(distance, vertical, direction);
                return;
            }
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
            if (!Physics.Linecast(from, feet + Vector3.up * 1.1f, reachMask, QueryTriggerInteraction.Ignore)) return true;
            return !Physics.Linecast(from, feet + Vector3.up * 1.6f, reachMask, QueryTriggerInteraction.Ignore);
        }

        void AfterHit(PlayerAgent victim, Vector3 direction)
        {
            PlayerVitals vitals = victim.vitals;
            if (vitals == null || !vitals.isAlive) return;
            if (behaviour != null) behaviour.ServerStruck(victim, direction);
            byte effect = 0;
            if (poisonDps > 0f && poisonSeconds > 0f)
            {
                vitals.ApplyPoison(isTrial ? poisonDps * trialDamage : poisonDps, poisonSeconds);
                effect = 1;
            }
            if (slowOnHit > 0f && slowSeconds > 0f)
            {
                vitals.ApplySlow(Fraction(slowOnHit) * 100f, slowSeconds);
                effect = 2;
            }
            if (hitKnockback > 0f && victim.motor != null) victim.motor.ServerKnock(direction * hitKnockback + Vector3.up * (hitKnockback * 0.3f));
            if (effect != 0) StatusNoticeRpc(effect, RpcTarget.Single(victim.OwnerClientId, RpcTargetUse.Temp));
        }

        Vector3 Bash(float dt, Vector3 position)
        {
            bashTimer += dt;
            blockedTime += dt;
            if (bashTarget == null || !bashTarget.IsSpawned || !bashTarget.isAlive || target == null && bashTarget != grudge || bashTimer > 15f)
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
                cooldownTimer = RestAfterStrike();
                attackHold = attackHoldTime;
                HitStructure(direction);
                return Vector3.zero;
            }
            if (cooldownTimer > 0f) cooldownTimer -= dt * AttackSpeed();
            else if (distance <= reach && staggerTimer <= 0f)
            {
                if (!ClearBash()) return Vector3.zero;
                windupTimer = Mathf.Max(0.05f, attackWindup);
                return Vector3.zero;
            }
            return distance > reach * 0.8f ? direction * (moveSpeed * (distance > 3f ? 1f : 0.6f)) : Vector3.zero;
        }

        void HitStructure(Vector3 direction)
        {
            if (bashTarget == null || !bashTarget.IsSpawned || !bashTarget.isAlive || !ClearBash()) return;
            StructurePiece piece = bashTarget;
            var info = new DamageInfo(damage * structureDamageMultiplier * (isChampion ? championPower : 1f), bashPoint, direction, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, attackerId, 0);
            piece.ApplyDamage(info);
            blockedTime = 0f;
            lastSensed = Mathf.Max(lastSensed, Time.time - 1f);
            if (!piece.isAlive) DropBash();
        }

        void DropBash()
        {
            bashTarget = null;
            frustration = 0f;
            bestApproach = float.MaxValue;
        }

        bool BehindWall(StructurePiece piece, Vector3 contact, out StructurePiece cover, out Vector3 at)
        {
            cover = null;
            at = contact;
            if (BuildText.IsFoundation(piece.kind)) return false;
            bool loose = piece.kind == PieceKind.Placeable;
            Vector3 from = transform.position + Vector3.up * Mathf.Clamp(height * 0.6f, 0.3f, 1.5f);
            Vector3 offset = (loose ? Vector3.MoveTowards(contact, piece.center, 0.15f) : contact) - from;
            float distance = offset.magnitude - 0.05f;
            if (distance <= 0f) return false;
            int count = Physics.RaycastNonAlloc(from, offset.normalized, coverHits, distance, loose ? reachMask : Layers.structureMask, QueryTriggerInteraction.Ignore);
            float nearest = float.MaxValue;
            bool blocked = false;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = coverHits[i];
                if (hit.distance >= nearest) continue;
                StructurePiece found = hit.collider.GetComponentInParent<StructurePiece>();
                if (found != null ? found == piece || !found.isAlive || found.kind == PieceKind.Placeable || !loose && found.kind != PieceKind.Door && !BuildText.IsWallLike(found.kind) : !loose || !BuildingSystem.IsBarrier(hit.collider)) continue;
                nearest = hit.distance;
                blocked = true;
                cover = found;
                at = hit.point;
            }
            return blocked;
        }

        bool ClearBash()
        {
            if (!BehindWall(bashTarget, bashContact, out StructurePiece cover, out Vector3 at)) return true;
            if (!BuildingSystem.CommonEnemyCanBreak(cover))
            {
                DropBash();
                return false;
            }
            if (bashTarget == grudge) grudge = cover;
            bashTarget = cover;
            bashPoint = at;
            bashContact = at;
            return true;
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
                Vector3 contact = hit.ClosestPoint(origin);
                float distance = (contact - origin).sqrMagnitude;
                if (distance >= best || BehindWall(piece, contact, out _, out _)) continue;
                best = distance;
                choice = piece;
                choicePoint = contact;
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
                if (back.magnitude < 0.5f) return Vector3.zero;
                faceDirection = Travel(position, home, dt);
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
            if (watched != null) return Shadow(dt, position);
            if (mood == EnemyMood.Suspicious || mood == EnemyMood.Search) return FollowInterest(dt, position);
            if (onBeat && patrol != null || isPolice && glanceHold > 0f)
            {
                if (Glance(dt, position)) return Vector3.zero;
                if (onBeat) return WalkBeat(dt, position);
            }
            if (isRoamer && Time.time >= ignoreUntil) return Prowl(dt, position);
            if (!hasPatrolPoint)
            {
                patrolTimer -= dt;
                if (isPolice && Glance(dt, position)) return Vector3.zero;
                if (patrolTimer > 0f)
                {
                    if (patrolRadius > 0f || isFamily) LookAround(dt);
                    return Vector3.zero;
                }
                Vector2 offset = Random.insideUnitCircle * patrolRadius;
                patrolPoint = home + new Vector3(offset.x, 0f, offset.y);
                if (Game.enemies.nav.Sample(patrolPoint, 2.5f, bodySize, out Vector3 snapped)) patrolPoint = snapped;
                hasPatrolPoint = true;
                patrolLimit = Time.time + 14f;
            }
            Vector3 toPoint = Flat(patrolPoint - position);
            float distance = toPoint.magnitude;
            Vector3 step = distance < 0.8f ? Vector3.zero : Travel(position, patrolPoint, dt);
            if (distance < 0.8f || navigating && navEnded || Time.time > patrolLimit)
            {
                hasPatrolPoint = false;
                patrolTimer = Random.Range(2.5f, 7.5f);
                return Vector3.zero;
            }
            faceDirection = step;
            return faceDirection * (moveSpeed * (distance > patrolRadius * 2f + 6f ? 0.7f : 0.4f));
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
                wallAhead = Physics.SphereCast(low, castRadius, direction, out RaycastHit hit, probe, walkMask, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.6f && hit.point.y - position.y > stepHeight;
                if (wallAhead && isPolice && SqueezePast(hit.collider)) wallAhead = false;
                ledgeAhead = false;
                doorAhead = false;
                if (wallAhead)
                {
                    wallNormal = Flat(hit.normal).normalized;
                    if (wallNormal.sqrMagnitude < 0.01f) wallNormal = -direction;
                    doorAhead = (engaged || navigating) && FindDoor(hit.collider, position, direction);
                    if (jumpSpeed > 0f)
                    {
                        float jumpHeight = jumpSpeed * jumpSpeed / (-2f * gravity);
                        Vector3 high = position + Vector3.up * (jumpHeight + castRadius + 0.05f);
                        ledgeAhead = !Physics.SphereCast(new Ray(high, direction), castRadius, probe, walkMask, QueryTriggerInteraction.Ignore);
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
                if (doorSlide.sqrMagnitude > 0.01f) return doorSlide * speed;
                Vector3 toDoor = Flat(doorPoint - position);
                return toDoor.sqrMagnitude > 0.04f ? toDoor.normalized * speed : desired;
            }
            if (navigating) return desired;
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
            bool leaf = door != null;
            if (door == null && !navigating) door = doors.Ahead(position, direction, 1.9f);
            if (door == null) return false;
            Vector3 through = door.doorway.rotation * Vector3.forward;
            doorSlide = Vector3.zero;
            if (door.isOpen && leaf)
            {
                doorSlide = AroundLeaf(door, position, through);
                return true;
            }
            if (Vector3.Dot(position - door.doorway.position, through) > 0f) through = -through;
            doorPoint = door.doorway.position + through * 0.7f;
            if (door.state == WorldDoors.closed) doors.ServerPush(door, this);
            return true;
        }

        Vector3 AroundLeaf(WorldDoor door, Vector3 position, Vector3 through)
        {
            Vector3 offset = Flat(position - door.doorway.position);
            if (Mathf.Abs(Vector3.Dot(wallNormal, through)) < 0.7f) return Vector3.Dot(offset, through) >= 0f ? through : -through;
            Vector3 side = door.doorway.rotation * Vector3.right;
            return Vector3.Dot(offset, side) >= 0f ? -side : side;
        }

        void Dodge(Vector3 desired)
        {
            followSide = -followSide;
            dodgeDirection = Quaternion.Euler(0f, followSide * Random.Range(55f, 125f), 0f) * desired.normalized;
            dodgeTimer = 0.45f;
            if (jumpSpeed > 0f) wantsJump = true;
        }

        Vector3 Separation(Vector3 position)
        {
            if (isAnimal) return Vector3.zero;
            EnemyManager manager = Game.enemies;
            if (manager == null) return Vector3.zero;
            float range = isRanged && engaged && !navigating ? Mathf.Max(fighterSpacing, radius * 2.2f) : radius * 2.2f;
            manager.QueryRadius(position, range + 1.2f, neighbours);
            Vector3 steer = Vector3.zero;
            for (int i = 0; i < neighbours.Count; i++)
            {
                Enemy other = neighbours[i];
                if (other == this) continue;
                Vector3 offset = Flat(position - other.body.position);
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
            Vector3 step = KeepOnLand(position, (planarVelocity + knockback + perchSlide) * dt);
            perchSlide = Vector3.zero;
            if (step.sqrMagnitude > 0f && (!roamsFree && !IsSafe(position) && IsSafe(position + step * 8f) || IsBarred(position, step)))
            {
                step = IsBarred(position, step) ? Skirt(position, step, Mathf.Max(Flat(step).magnitude, Flat(desired).magnitude * speedScale * dt)) : Vector3.zero;
                planarVelocity = dt > 0f ? Flat(step) / dt : Vector3.zero;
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
            Duck(position, step, dt);
            controller.Move(new Vector3(step.x, verticalSpeed * dt, step.z));
        }

        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (hit.normal.y < 0.4f || hit.gameObject.layer != Layers.player) return;
            Vector3 away = Flat(transform.position - hit.transform.position);
            perchSlide = (away.sqrMagnitude > 0.004f ? away.normalized : Forward()) * 3.5f;
        }

        Vector3 KeepOnLand(Vector3 position, Vector3 step)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || isAnimal && animal.swims) return step;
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
            float water = terrain.WaterLevelAt(point.x, point.z);
            if (terrain.GetHeight(point.x, point.z) <= water - 1.1f) return point.y > water + 0.3f && OverFloor(point);
            return !terrain.IsCaveFootprint(point.x, point.z) || terrain.IsInsideCave(point + Vector3.up);
        }

        static bool OverFloor(Vector3 point) => Physics.Raycast(point + Vector3.up * 0.6f, Vector3.down, 2.4f, Layers.groundMask, QueryTriggerInteraction.Ignore);

        float WaterFactor(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return 1f;
            float water = terrain.WaterLevelAt(position.x, position.z);
            return terrain.GetHeight(position.x, position.z) < water - 0.2f && position.y < water + 0.3f ? 0.65f : 1f;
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
            yaw = Mathf.LerpAngle(yaw, goal, 1f - Mathf.Exp(-turnSharpness * (calmTurn ? 0.35f : 1f) * dt));
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        void TrackProgress(float dt, Vector3 desired)
        {
            progressTimer += dt;
            intended += Flat(desired) * (SpeedMultiplier() * dt);
            if (progressTimer < 0.75f) return;
            Vector3 position = transform.position;
            float moved = Flat(position - progressAnchor).magnitude;
            float expected = intended.magnitude;
            intended = Vector3.zero;
            if (expected > 0.4f && moved < Mathf.Min(0.35f, expected * 0.45f)) stuckTime += progressTimer;
            else stuckTime = Mathf.Max(0f, stuckTime - progressTimer);
            progressTimer = 0f;
            progressAnchor = position;
            if (stuckTime < 1.5f) return;
            if (navigating && stuckTime < 3f)
            {
                routeTimer = 0f;
                Dodge(desired);
                return;
            }
            if (stuckTime < 3f) return;
            if (navigating) routePause = 1.2f;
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
            if (reachable && distance <= attackRange + 0.5f || navigating && route == NavRoute.Complete)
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
            if (position.y > ground - 4f || camp is CastleGarrison && isGrounded) return;
            Place(new Vector3(position.x, Mathf.Max(ground, terrain.WaterLevelAt(position.x, position.z)) + 0.3f, position.z));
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
            if (isPolice && target != null) flags |= alertFlag;
            if (watched != null) flags |= watchFlag;
            if (isPolice && (engaged || isAlerted && PoliceWatch.wantedCount > 0) || isFamily && (engaged || isAlerted)) flags |= drawnFlag;
            if (statusFlags.Value != flags) statusFlags.Value = flags;
        }

        float SpeedMultiplier() => Mathf.Max(isChampion ? 0.6f : 0.15f, (1f - slowFraction) * (1f - frostFraction)) * ChampionPace();

        float AttackSpeed() => Mathf.Max(0.3f, 1f - frostFraction * 0.6f) * ChampionPace();

        float Dart(float dt)
        {
            if (dartCycle <= 0f) return 1f;
            dartClock += dt;
            float phase = dartClock % dartCycle / dartCycle;
            return phase < 0.55f ? 1.45f : 0.12f;
        }

        void Stagger()
        {
            if (ResistsStagger()) return;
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
            foe = null;
            spotKind = SpotKind.None;
            animState.Value = (byte)EnemyAnim.Dead;
            statusFlags.Value = 0;
            deathTimer = despawnDelay + corpseTime;
            pendingHit = false;
            pendingCritical = false;
            if (controller != null) controller.enabled = false;
            DropFromLeap();
            if (animal == null || animal.LeavesLoot(info)) DropLoot(ResolveKiller(info));
            if (behaviour != null) behaviour.ServerDied(info);
            DiedFxRpc(center, info.direction);
            if (camp != null) camp.Forget(this);
        }

        void SettleCorpse(float dt)
        {
            Vector3 position = transform.position;
            bool found = Physics.Raycast(position + Vector3.up * 0.3f, Vector3.down, out RaycastHit hit, 40f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            float gap = found ? position.y - hit.point.y : 0f;
            corpseSettled = moveStyle == MoveStyle.Fly || gap < 0.05f;
            if (corpseSettled) return;
            verticalSpeed = Mathf.Max(Mathf.Min(verticalSpeed, 0f) + gravity * dt, -30f);
            transform.position = position + Vector3.down * Mathf.Min(gap, -verticalSpeed * dt);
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
            int coins = CoinsFor(Random.Range(coinMin, coinMax + 1) * coinLuck * rewardMultiplier, Game.world != null ? Game.world.map : null);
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
            DropChampionPrize(items, origin, lootLuck, ref index);
            EnemyGun current = gun;
            if (current == null) return;
            index = Roll(items, current.ammoDrop, origin, index);
            if (current.item == null || Random.value >= current.gunDropChance) return;
            int rounds = current.item.weapon != null ? Random.Range(0, Mathf.Max(1, current.item.weapon.magazineSize / 2) + 1) : 0;
            Drop(new ItemStack(items.IndexOf(current.item), 1, rounds), origin, index);
        }

        public static int CoinsFor(float amount, MapDefinition map)
        {
            int full = Mathf.RoundToInt(amount);
            return full <= 0 || map == null ? full : Mathf.Max(1, Mathf.RoundToInt(amount * map.enemyCoins));
        }

        int Roll(ItemDatabase items, EnemyDrop drop, Vector3 origin, int index)
        {
            if (drop == null || string.IsNullOrEmpty(drop.itemId) || Random.value >= drop.chance) return index;
            int amount = Random.Range(Mathf.Max(1, drop.min), Mathf.Max(drop.min, drop.max) + 1);
            Drop(items.Create(drop.itemId, amount), origin, index);
            return index + 1;
        }

        bool FromMilitaryBase() => Game.pois != null && (Game.pois.IsMilitaryBase(home, 12f) || Game.pois.IsMilitaryBase(transform.position, 12f));

        static bool IsLegendaryWeapon(ItemStack stack)
        {
            ItemDefinition item = Game.items.Get(stack.item);
            return item != null && item.weapon != null && item.rarity >= Rarity.Legendary;
        }

        void Drop(ItemStack stack, Vector3 origin, int index)
        {
            if (stack.isEmpty || IsLegendaryWeapon(stack) && FromMilitaryBase()) return;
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
