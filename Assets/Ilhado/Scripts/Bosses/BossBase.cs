using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public enum BossSharedFx : byte
    {
        Summon,
        Dust,
        Arrival,
        Death,
        Shield,
        Roar,
        Hit
    }

    public struct BossVolley
    {
        public Vector3 origin;
        public Vector3 direction;
        public int count;
        public float spreadDegrees;
        public float speed;
        public float damage;
        public float gravity;
        public Color color;
        public float homing;
        public float size;
        public float splashRadius;
        public float lifetime;
        public float knockback;
        public byte tag;
        public bool forceOrbs;
    }

    public struct BossOrbVolley : INetworkSerializable
    {
        public Vector3 origin;
        public Vector3 direction;
        public byte count;
        public float spread;
        public float speed;
        public float gravity;
        public float homing;
        public float size;
        public float lifetime;
        public Color color;
        public int seed;
        public ushort firstId;
        public ulong target;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref origin);
            serializer.SerializeValue(ref direction);
            serializer.SerializeValue(ref count);
            serializer.SerializeValue(ref spread);
            serializer.SerializeValue(ref speed);
            serializer.SerializeValue(ref gravity);
            serializer.SerializeValue(ref homing);
            serializer.SerializeValue(ref size);
            serializer.SerializeValue(ref lifetime);
            serializer.SerializeValue(ref color);
            serializer.SerializeValue(ref seed);
            serializer.SerializeValue(ref firstId);
            serializer.SerializeValue(ref target);
        }
    }

    [NoAutoStaticsCleanup]
    public abstract partial class BossBase : NetworkBehaviour, IDamageable, IHeadshotTarget
    {
        public const byte animIdle = 0;
        public const byte animMove = 1;
        public const byte animDead = 255;
        public const float bulletSpeed = 55f;
        public const float gravityAcceleration = 9.81f;

        const float playerRadius = 0.4f;
        const float chestHeight = 1.1f;
        const float threatMemory = 12f;
        const float homingSeconds = 2.5f;
        const float homingCommit = 5f;
        const int orbBlockMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;

        struct Orb
        {
            public ushort id;
            public Vector3 position;
            public Vector3 velocity;
            public float gravity;
            public float homing;
            public float damage;
            public float size;
            public float splash;
            public float knockback;
            public float age;
            public float lifetime;
            public byte tag;
            public ulong target;
            public Color color;
            public GameObject visual;
        }

        struct Threat
        {
            public ulong clientId;
            public float value;
            public float time;
        }

        static readonly List<BossBase> registry = new List<BossBase>();
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static readonly WaitForSeconds hazardTick = new WaitForSeconds(0.5f);
        static MaterialPropertyBlock block;

        public string bossId;
        public string displayName = "Chefe";
        public string relicItemId;
        public string chestTitle;
        public float baseHealth = 6000f;
        public float baseDamage = 30f;
        public float moveSpeed = 4f;
        public float turnSpeed = 90f;
        public float radius = 4f;
        public float height = 10f;
        public float hoverHeight;
        public float aggroRange = 90f;
        public float leashRange = 150f;
        public float phaseTwoAt = 0.5f;
        public float retargetMin = 8f;
        public float retargetMax = 12f;
        public float introDuration = 3f;
        public float deathDuration = 5f;
        public float contactPush = 6f;
        public int maxSummons = 4;
        public float summonHealthMultiplier = 1f;
        public Vector3 headCenter;
        public float headRadius;
        public Transform rig;
        public Transform visual;
        public GameObject[] fx = new GameObject[0];
        public int deathFxIndex = -1;
        public SfxId roarSound = SfxId.BossRoar;
        public float roarPitch = 1f;
        public SfxId telegraphSound = SfxId.Whoosh;
        public float telegraphPitch = 0.55f;
        public Color telegraphColor = new Color(1f, 0.22f, 0.12f, 1f);
        public float roarDuration = 1.6f;

        public NetworkVariable<float> health = new NetworkVariable<float>(1f);
        public NetworkVariable<float> maxHealthValue = new NetworkVariable<float>(1f);
        public NetworkVariable<byte> phase = new NetworkVariable<byte>(0);
        public NetworkVariable<byte> animState = new NetworkVariable<byte>(animIdle);
        public NetworkVariable<ulong> targetClientId = new NetworkVariable<ulong>(DamageInfo.noClient);
        public NetworkVariable<Vector3> arenaPosition = new NetworkVariable<Vector3>();
        public NetworkVariable<double> spawnedAt = new NetworkVariable<double>();
        public NetworkVariable<bool> invulnerable = new NetworkVariable<bool>(false);

        readonly Dictionary<string, float> damageByName = new Dictionary<string, float>();
        readonly List<Threat> threats = new List<Threat>();
        readonly Dictionary<ulong, float> pushCooldown = new Dictionary<ulong, float>();
        readonly List<NetworkObject> summons = new List<NetworkObject>();
        readonly List<Orb> serverOrbs = new List<Orb>();
        readonly List<Orb> visualOrbs = new List<Orb>();
        readonly List<ushort> endedIds = new List<ushort>();
        readonly List<Vector3> endedPoints = new List<Vector3>();
        readonly List<PlayerAgent> targets = new List<PlayerAgent>(8);
        readonly List<PlayerAgent> victims = new List<PlayerAgent>(8);

        Renderer[] renderers = new Renderer[0];
        Color[] tints = new Color[0];
        Collider[] colliders = new Collider[0];
        bool initialized;
        bool collidersEnabled = true;
        float pendingHealthMultiplier = 1f;
        float pendingDamageMultiplier = 1f;
        float pendingHealth01 = 1f;
        Vector3 pendingArena;
        bool initPending;
        PlayerAgent currentTarget;
        Vector3 lastTargetPosition;
        Vector3 targetVelocity;
        float retargetTimer;
        float noTargetTime;
        float pushTimer;
        string lastAttackerName;
        float lastAttackerTime = -100f;
        bool dying;
        float deathTimer;
        float deathAge;
        bool pendingHit;
        bool pendingCritical;
        bool pendingBlocked;
        Vector3 pendingPoint;
        float hitCooldown;
        float flashTimer;
        float impact, impactSide, stepPhase, weightShift;
        Vector3 previousHeading;
        float lastFlash = -10f;
        bool flashing;
        Material[][] originalMaterials;
        Material[][] flashSets;
        readonly List<Material> worn = new List<Material>();
        Vector3 lastPosition;
        Vector3 smoothedVelocity;
        float stateClock;
        float roarTimer;
        float telegraphSoundTime;
        float animClock;
        bool rigSettled;
        int brainFaults;
        ushort nextOrbId = 1;

        public static IReadOnlyList<BossBase> all => registry;

        public float health01 => maxHealthValue.Value > 0f ? Mathf.Clamp01(health.Value / maxHealthValue.Value) : 0f;
        public bool isAlive => health.Value > 0f && animState.Value != animDead;
        public Vector3 center => transform.position + Vector3.up * (height * 0.5f);
        public Vector3 arena => arenaPosition.Value;
        public PlayerAgent target => IsServer ? currentTarget : Game.FindPlayer(targetClientId.Value);
        public bool hasTarget => target != null;
        public bool inPhaseTwo => phase.Value > 0;
        public float healthMultiplier { get; private set; } = 1f;
        public float damageScale { get; private set; } = 1f;
        public float animStateTime => stateClock;
        public float clock => animClock;
        public Vector3 velocity => smoothedVelocity;
        public float speed01 => moveSpeed > 0.01f ? Mathf.Clamp01(new Vector3(smoothedVelocity.x, 0f, smoothedVelocity.z).magnitude / moveSpeed) : 0f;
        public float roarBlend => roarDuration > 0f ? Mathf.Sin(Mathf.Clamp01(roarTimer / roarDuration) * Mathf.PI) : 0f;
        public float introProgress => introDuration > 0f ? Mathf.Clamp01((float)(Now() - spawnedAt.Value) / introDuration) : 1f;
        public float deathProgress => animState.Value == animDead ? Mathf.Clamp01(deathAge / Mathf.Max(0.1f, deathDuration)) : 0f;
        public bool isIntro => introProgress < 1f;
        public Vector3 forward
        {
            get
            {
                Vector3 value = transform.forward;
                value.y = 0f;
                return value.sqrMagnitude > 0.0001f ? value.normalized : Vector3.forward;
            }
        }
        public IReadOnlyDictionary<string, float> damageDealt => damageByName;
        public bool OwnsSummon(NetworkObject candidate) => candidate != null && summons.Contains(candidate);

        public int summonCount
        {
            get
            {
                PruneSummons();
                return summons.Count;
            }
        }
        public string topDamageDealer
        {
            get
            {
                string best = null;
                float most = 0f;
                foreach (KeyValuePair<string, float> entry in damageByName)
                {
                    if (entry.Value <= most) continue;
                    most = entry.Value;
                    best = entry.Key;
                }
                return best;
            }
        }

        protected virtual bool pushesPlayers => true;
        protected virtual bool floats => false;
        protected virtual bool breaksGround => true;
        public virtual bool unmarked => false;
        protected bool isFlashing => flashTimer > 0f;

        protected virtual bool growsFootprint => true;

        protected virtual bool Blinks(Renderer part) => true;

        protected virtual bool burstsInDeath => true;

        protected virtual void OnHitShown(Vector3 point, bool critical)
        {
        }
        protected virtual bool solidInDeath => false;
        protected virtual bool flashesWhole => true;
        public virtual bool isLurking => false;

        protected virtual bool growsFootprint => true;

        protected virtual bool Blinks(Renderer part) => true;

        protected virtual bool burstsInDeath => true;

        protected virtual bool TakesFlash(Renderer candidate) => true;

        protected abstract IEnumerator ServerBrain();

        protected virtual void ClientAnimate(float dt)
        {
        }

        protected virtual void OnBossSpawned()
        {
        }

        protected virtual void OnPhaseChanged(int newPhase)
        {
        }

        protected virtual void OnDamaged(DamageInfo info)
        {
        }

        protected virtual void OnDied(string killerName)
        {
        }

        protected virtual void OnOrbImpact(byte tag, Vector3 point, bool onGround)
        {
        }

        protected virtual void OnIdle(bool returningHome)
        {
            SetAnimState(returningHome ? animMove : animIdle);
        }

        protected virtual void OnBrainFault()
        {
            if (invulnerable.Value) invulnerable.Value = false;
        }

        protected virtual void AnimateIntro(float progress)
        {
            if (rig == null) return;
            float eased = 1f - Mathf.Pow(1f - progress, 3f);
            float shake = (1f - progress) * Mathf.Max(0.1f, radius * 0.05f);
            rig.localPosition = new Vector3(Mathf.Sin(animClock * 41f) * shake, -height * 0.9f * (1f - eased), Mathf.Cos(animClock * 37f) * shake);
            rig.localRotation = Quaternion.identity;
        }

        protected virtual void AnimateDeath(float progress)
        {
            if (rig == null) return;
            float eased = progress * progress;
            float shake = (1f - progress) * Mathf.Max(0.05f, radius * 0.03f);
            rig.localPosition = new Vector3(Mathf.Sin(animClock * 33f) * shake, -height * 0.65f * eased, 0f);
            rig.localRotation = Quaternion.Euler(progress * 18f, 0f, progress * 9f);
            float shrink = 1f - 0.25f * Mathf.Clamp01((progress - 0.6f) / 0.4f);
            rig.localScale = new Vector3(shrink, shrink, shrink);
        }

        void Awake()
        {
            EnsureInitialized();
        }

        void EnsureInitialized()
        {
            if (initialized) return;
            initialized = true;
            var found = new List<Renderer>(GetComponentsInChildren<Renderer>(true));
            found.RemoveAll(item => item == null || item is ParticleSystemRenderer || item is TrailRenderer || item is LineRenderer || !Blinks(item));
            found.RemoveAll(item => item == null || item is ParticleSystemRenderer || item is TrailRenderer || item is LineRenderer || !TakesFlash(item));
            renderers = found.ToArray();
            tints = new Color[renderers.Length];
            for (int i = 0; i < tints.Length; i++) tints[i] = Color.white;
            colliders = GetComponentsInChildren<Collider>(true);
            lastPosition = transform.position;
            MeasureFootprint();
        }

        public override void OnNetworkSpawn()
        {
            EnsureInitialized();
            animState.OnValueChanged += OnAnimStateChanged;
            if (!registry.Contains(this)) registry.Add(this);
            lastPosition = transform.position;
            if (IsServer)
            {
                ApplyInit();
                MarkHome();
                spawnedAt.Value = Now();
                animState.Value = animIdle;
                retargetTimer = 0f;
                StartCoroutine(BrainLoop());
            }
            if (introDuration > 0f && introProgress < 0.5f && breaksGround) PlayArrival();
            try
            {
                OnBossSpawned();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        public override void OnNetworkDespawn()
        {
            animState.OnValueChanged -= OnAnimStateChanged;
            registry.Remove(this);
            ClearVisualOrbs();
            HideWeakSpot();
            if (!IsServer) return;
            StopAllCoroutines();
            serverOrbs.Clear();
            NetworkManager manager = NetworkManager;
            if (manager == null || !manager.IsListening || manager.ShutdownInProgress)
            {
                summons.Clear();
                return;
            }
            VanishSummons();
        }

        public override void OnDestroy()
        {
            registry.Remove(this);
            ClearVisualOrbs();
            HideWeakSpot();
            base.OnDestroy();
        }

        public void ServerInit(float healthMultiplier, float damageMultiplier, Vector3 arenaPosition)
        {
            pendingHealthMultiplier = Mathf.Max(0.05f, healthMultiplier);
            pendingDamageMultiplier = Mathf.Max(0.05f, damageMultiplier);
            pendingArena = arenaPosition;
            initPending = true;
            if (IsSpawned && IsServer) ApplyInit();
        }

        public void ServerSetHealth01(float value)
        {
            pendingHealth01 = Mathf.Clamp(value, 0.01f, 1f);
            if (!IsSpawned || !IsServer || !isAlive) return;
            health.Value = Mathf.Max(1f, maxHealthValue.Value * pendingHealth01);
            if (phase.Value == 0 && phaseTwoAt > 0f && health01 <= phaseTwoAt && introProgress >= 1f) SetPhase(1);
        }

        void ApplyInit()
        {
            if (!initPending) pendingArena = transform.position;
            initPending = false;
            healthMultiplier = pendingHealthMultiplier;
            damageScale = pendingDamageMultiplier;
            float max = Mathf.Max(1f, baseHealth * healthMultiplier);
            maxHealthValue.Value = max;
            health.Value = Mathf.Max(1f, max * pendingHealth01);
            phase.Value = 0;
            arenaPosition.Value = pendingArena;
            eventBoss.Value = pendingEvent;
        }

        protected virtual void Update()
        {
            if (!IsSpawned) return;
            float dt = Time.deltaTime;
            animClock += dt;
            stateClock += dt;
            if (roarTimer > 0f) roarTimer = Mathf.Max(0f, roarTimer - dt);
            TrackMotion(dt);
            if (IsServer) ServerTick(dt);
            TickVisualOrbs(dt);
            bool dead = animState.Value == animDead;
            if (dead)
            {
                deathAge += dt;
                if (collidersEnabled && !solidInDeath) SetCollidersEnabled(false);
                AnimateDeath(deathProgress);
            }
            else
            {
                float intro = introProgress;
                if (intro < 1f)
                {
                    rigSettled = false;
                    AnimateIntro(intro);
                }
                else if (!rigSettled && rig != null)
                {
                    rigSettled = true;
                    rig.localPosition = Vector3.zero;
                    rig.localRotation = Quaternion.identity;
                    rig.localScale = Vector3.one;
                }
            }
            if (!dead && rigSettled && rig != null) AnimateWeight(dt);
            ClientAnimate(dt);
            UpdateFlash(dt);
            UpdateWeakSpot();
        }

        void AnimateWeight(float dt)
        {
            // Apply a secondary pose to the rig, leaving each boss's attack and collision root alone.
            float speed = speed01;
            float yaw = previousHeading == Vector3.zero ? 0 : Vector3.SignedAngle(previousHeading, transform.forward, Vector3.up);
            previousHeading = transform.forward;
            weightShift = Mathf.Lerp(weightShift, Mathf.Clamp(yaw / Mathf.Max(dt, .001f) / 110f, -1, 1), 1 - Mathf.Exp(-7 * dt));
            stepPhase += velocity.magnitude * dt * Mathf.PI / Mathf.Max(1, height * .32f);
            float stride = Mathf.Sin(stepPhase) * speed;
            float breath = Mathf.Sin(clock * (inPhaseTwo ? 3.7f : 2.3f));
            float sway = this is LoboAlfa || this is EscorpiaoImperador ? 3.2f : this is ArvoreAncia ? .65f : this is CervoBoreal || this is DragaoGeodo ? 0f : 1.5f;
            if (keeled) sway = 0f;
            if (this is VermeAreia || this is FaraoLich || floats) stride = Mathf.Sin(clock * 2.6f) * .75f;
            float sway = this is LoboAlfa || this is EscorpiaoImperador ? 3.2f : this is ArvoreAncia ? .65f : this is CervoBoreal || this is DragaoGeodo ? 0f : this is FortalezaViva ? .25f : 1.5f;
            if (this is VermeAreia || this is FaraoLich) stride = Mathf.Sin(clock * 2.6f) * .75f;
            float hit = Mathf.Sin(impact * Mathf.PI) * impact;
            impact = Mathf.Max(0, impact - dt * 4.2f);
            rig.localRotation = Quaternion.Euler(.55f * breath - hit * 4, hit * impactSide * 5, sway * (stride - weightShift));
            rig.localPosition = Vector3.up * (height * .004f * (breath + 1) * (1 - speed) - hit * height * .012f);
        }

        void OnAnimStateChanged(byte previous, byte current)
        {
            stateClock = 0f;
            if (current == animDead) deathAge = 0f;
        }

        void TrackMotion(float dt)
        {
            if (dt <= 0f) return;
            Vector3 position = transform.position;
            Vector3 raw = (position - lastPosition) / dt;
            lastPosition = position;
            if (raw.sqrMagnitude > 10000f) raw = Vector3.zero;
            smoothedVelocity = Vector3.Lerp(smoothedVelocity, raw, 1f - Mathf.Exp(-10f * dt));
        }

        void ServerTick(float dt)
        {
            if (dying)
            {
                deathTimer -= dt;
                if (deathTimer > 0f) return;
                dying = false;
                if (IsSpawned) NetworkObject.Despawn(true);
                return;
            }
            if (!isAlive) return;
            TickServerOrbs(dt);
            UpdateTargeting(dt);
            WorldTick(dt);
            PushPlayers(dt);
            MarchTick(dt);
            FlushHit(dt);
        }

        IEnumerator BrainLoop()
        {
            while (IsSpawned && isAlive && introProgress < 1f) yield return null;
            if (phase.Value == 0 && phaseTwoAt > 0f && health01 <= phaseTwoAt) SetPhase(1);
            while (IsSpawned && isAlive)
            {
                if (currentTarget == null)
                {
                    yield return Guard(Idle());
                    isMarching = false;
                    isRampaging = false;
                    continue;
                }
                int faults = brainFaults;
                float started = Time.time;
                yield return Guard(ServerBrain());
                if (exposed.Value) exposed.Value = false;
                if (brainFaults != faults)
                {
                    RecoverWorldState();
                    OnBrainFault();
                    SetAnimState(animIdle);
                    yield return new WaitForSeconds(1.5f);
                }
                else if (Time.time - started < 0.05f) yield return new WaitForSeconds(0.3f);
            }
        }

        IEnumerator Guard(IEnumerator routine)
        {
            var stack = new Stack<IEnumerator>();
            if (routine != null) stack.Push(routine);
            while (stack.Count > 0)
            {
                if (!isAlive) yield break;
                IEnumerator top = stack.Peek();
                bool moved;
                try
                {
                    moved = top.MoveNext();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    brainFaults++;
                    yield break;
                }
                if (!moved)
                {
                    stack.Pop();
                    continue;
                }
                object current = top.Current;
                if (current is IEnumerator nested)
                {
                    stack.Push(nested);
                    continue;
                }
                yield return current;
            }
        }

        IEnumerator ReturnHome()
        {
            float timer = 0f;
            while (timer < 0.5f && currentTarget == null && isAlive)
            {
                Vector3 home = homePoint;
                bool far = PlanarDistance(transform.position, home) > Mathf.Max(3f, radius);
                if (far) MoveTowards(home, 0.6f, Time.deltaTime);
                try
                {
                    OnIdle(far);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
                timer += Time.deltaTime;
                yield return null;
            }
        }

        public void SetAnimState(byte state)
        {
            if (!IsServer || !IsSpawned || animState.Value == animDead || animState.Value == state) return;
            animState.Value = state;
        }

        void UpdateTargeting(float dt)
        {
            retargetTimer -= dt;
            if (currentTarget != null && !IsValidTarget(currentTarget)) SetTarget(null);
            if (currentTarget == null || retargetTimer <= 0f) PickTarget();
            if (currentTarget == null)
            {
                targetVelocity = Vector3.zero;
                return;
            }
            Vector3 position = currentTarget.transform.position;
            if (dt > 0f)
            {
                Vector3 raw = (position - lastTargetPosition) / dt;
                if (raw.sqrMagnitude > 900f) raw = Vector3.zero;
                targetVelocity = Vector3.Lerp(targetVelocity, raw, 1f - Mathf.Exp(-6f * dt));
            }
            lastTargetPosition = position;
        }

        void PickTarget()
        {
            retargetTimer = Random.Range(retargetMin, Mathf.Max(retargetMin, retargetMax));
            CollectTargets(targets);
            if (targets.Count == 0)
            {
                SetTarget(null);
                return;
            }
            PlayerAgent top = null;
            float best = 0f;
            float now = Time.time;
            for (int i = 0; i < threats.Count; i++)
            {
                Threat entry = threats[i];
                float value = Decayed(entry, now);
                if (value <= best) continue;
                PlayerAgent candidate = FindIn(targets, entry.clientId);
                if (candidate == null) continue;
                best = value;
                top = candidate;
            }
            if (top != null && Random.value < 0.55f)
            {
                SetTarget(top);
                return;
            }
            float total = 0f;
            Vector3 origin = transform.position;
            for (int i = 0; i < targets.Count; i++) total += Weight(targets[i], origin);
            float roll = Random.value * total;
            for (int i = 0; i < targets.Count; i++)
            {
                roll -= Weight(targets[i], origin);
                if (roll > 0f) continue;
                SetTarget(targets[i]);
                return;
            }
            SetTarget(targets[targets.Count - 1]);
        }

        static float Weight(PlayerAgent player, Vector3 origin) => 1f / (8f + PlanarDistance(player.transform.position, origin));

        static PlayerAgent FindIn(List<PlayerAgent> list, ulong clientId)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && list[i].OwnerClientId == clientId) return list[i];
            }
            return null;
        }

        public void SetTarget(PlayerAgent player)
        {
            if (!IsServer) return;
            if (player != currentTarget && player != null) lastTargetPosition = player.transform.position;
            if (currentTarget == null && player != null) NoteContact();
            currentTarget = player;
            ulong id = player != null ? player.OwnerClientId : DamageInfo.noClient;
            if (IsSpawned && targetClientId.Value != id) targetClientId.Value = id;
        }

        public bool IsValidTarget(PlayerAgent player)
        {
            if (player == null || !player.IsSpawned || !player.isAlive || player.vitals.isAway) return false;
            Vector3 position = player.transform.position;
            if (PlanarDistance(position, arena) > aggroRange || Sulking(position)) return false;
            return Game.pois == null || !Game.pois.IsSafeZone(position);
        }

        public int CollectTargets(List<PlayerAgent> results)
        {
            results.Clear();
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                if (IsValidTarget(players[i])) results.Add(players[i]);
            }
            return results.Count;
        }

        public IReadOnlyList<PlayerAgent> Targets()
        {
            CollectTargets(targets);
            return targets;
        }

        public PlayerAgent RandomTarget()
        {
            CollectTargets(targets);
            return targets.Count > 0 ? targets[Random.Range(0, targets.Count)] : null;
        }

        void AddThreat(ulong clientId, float amount)
        {
            float now = Time.time;
            for (int i = 0; i < threats.Count; i++)
            {
                Threat entry = threats[i];
                if (entry.clientId != clientId) continue;
                entry.value = Decayed(entry, now) + amount;
                entry.time = now;
                threats[i] = entry;
                return;
            }
            threats.Add(new Threat { clientId = clientId, value = amount, time = now });
        }

        static float Decayed(Threat entry, float now) => entry.value * Mathf.Exp(-(now - entry.time) / threatMemory);

        void PushPlayers(float dt)
        {
            pushTimer -= dt;
            if (pushTimer > 0f || contactPush <= 0f || introProgress < 1f || exposed.Value || !pushesPlayers) return;
            pushTimer = 0.15f;
            Vector3 origin = transform.position;
            float reach = radius + playerRadius + 0.3f;
            float now = Time.time;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || player.motor == null || InGrace(player)) continue;
                Vector3 feet = player.transform.position;
                if (feet.y < origin.y - hoverHeight - 1.5f || feet.y > origin.y + height || InSafeZone(feet)) continue;
                Vector3 offset = feet - origin;
                offset.y = 0f;
                float distance = offset.magnitude;
                if (distance > reach) continue;
                ulong id = player.OwnerClientId;
                if (pushCooldown.TryGetValue(id, out float until) && now < until) continue;
                pushCooldown[id] = now + 0.5f;
                Vector3 away = distance > 0.01f ? offset / distance : -forward;
                player.motor.ServerKnock(away * contactPush + Vector3.up * 1.5f);
            }
        }

        public virtual void ApplyDamage(DamageInfo info)
        {
            if (!IsServer || !IsSpawned || !isAlive) return;
            bool debug = info.source == DamageSource.Debug;
            if (!debug && introProgress < 0.7f) return;
            float amount = info.amount;
            if (float.IsNaN(amount) || float.IsInfinity(amount)) return;
            if (debug) amount = Mathf.Max(amount, health.Value + 1f);
            if (amount <= 0f) return;
            if (!debug && invulnerable.Value)
            {
                pendingHit = true;
                pendingBlocked = true;
                pendingPoint = info.point;
                return;
            }
            PlayerAgent attacker = DamageSystem.Attacker(info);
            if (!debug && attacker != null && InSafeZone(attacker.transform.position))
            {
                pendingHit = true;
                pendingBlocked = true;
                pendingPoint = info.point;
                return;
            }
            if (attacker != null)
            {
                string name = attacker.displayName;
                if (!string.IsNullOrEmpty(name))
                {
                    damageByName.TryGetValue(name, out float total);
                    damageByName[name] = total + amount;
                    lastAttackerName = name;
                    lastAttackerTime = Time.time;
                }
                AddThreat(attacker.OwnerClientId, amount);
                NoteAttacker(attacker);
            }
            try
            {
                OnDamaged(info);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            float remaining = health.Value - amount;
            if (remaining <= 0f)
            {
                health.Value = 0f;
                Die(info);
                return;
            }
            health.Value = remaining;
            if (info.source != DamageSource.Poison && info.source != DamageSource.Fire)
            {
                pendingHit = true;
                pendingPoint = info.point;
                pendingCritical |= info.critical;
            }
            if (phase.Value == 0 && phaseTwoAt > 0f && health01 <= phaseTwoAt) SetPhase(1);
        }

        public bool IsHeadshot(Vector3 point)
        {
            if (headRadius <= 0f) return false;
            return (transform.InverseTransformPoint(point) - headCenter).sqrMagnitude <= headRadius * headRadius;
        }

        public void SetPhase(int value)
        {
            if (!IsServer || !IsSpawned) return;
            byte next = (byte)Mathf.Clamp(value, 0, 254);
            if (phase.Value == next) return;
            phase.Value = next;
            try
            {
                OnPhaseChanged(next);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        public void ServerKill()
        {
            if (!IsServer || !isAlive) return;
            ApplyDamage(new DamageInfo(health.Value + 1f, center, Vector3.up, DamageSource.Debug));
        }

        public void ServerVanish()
        {
            if (!IsServer || !IsSpawned) return;
            StopAllCoroutines();
            EndAllServerOrbs();
            VanishSummons();
            dying = false;
            NetworkObject.Despawn(true);
        }

        void Die(DamageInfo info)
        {
            animState.Value = animDead;
            SetTarget(null);
            invulnerable.Value = false;
            exposed.Value = false;
            StopAllCoroutines();
            EndAllServerOrbs();
            VanishSummons();
            string killer = ResolveKiller(info);
            dying = true;
            deathTimer = Mathf.Max(1f, deathDuration);
            DiedRpc(center);
            try
            {
                OnDied(killer);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            if (Game.bosses != null) Game.bosses.ServerOnBossKilled(this, killer);
        }

        string ResolveKiller(DamageInfo info)
        {
            PlayerAgent attacker = DamageSystem.Attacker(info);
            if (attacker != null && !string.IsNullOrEmpty(attacker.displayName)) return attacker.displayName;
            if (!string.IsNullOrEmpty(lastAttackerName) && Time.time - lastAttackerTime < 30f) return lastAttackerName;
            return topDamageDealer;
        }

        void FlushHit(float dt)
        {
            hitCooldown -= dt;
            if (!pendingHit || hitCooldown > 0f) return;
            hitCooldown = 0.08f;
            pendingHit = false;
            HitFxRpc(pendingPoint, pendingCritical, pendingBlocked);
            pendingCritical = false;
            pendingBlocked = false;
        }

        public float GroundHeight(Vector3 position)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return position.y;
            return Mathf.Max(terrain.GetHeight(position.x, position.z), terrain.seaLevel - 1.5f);
        }

        public Vector3 Ground(Vector3 position)
        {
            position.y = BossWorld.SurfaceHeight(position, surfaceLift);
            return position;
        }

        public static float PlanarDistance(Vector3 a, Vector3 b)
        {
            float x = a.x - b.x;
            float z = a.z - b.z;
            return Mathf.Sqrt(x * x + z * z);
        }

        public Vector3 ClampToLeash(Vector3 position)
        {
            Vector3 home = arena;
            Vector3 offset = position - home;
            offset.y = 0f;
            float limit = Mathf.Max(5f, leashRange);
            Vector3 clamped = position;
            if (offset.sqrMagnitude > limit * limit)
            {
                clamped = home + offset.normalized * limit;
                clamped.y = position.y;
            }
            if (Game.pois != null && Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader))
            {
                Vector3 away = clamped - trader.position;
                away.y = 0f;
                float keep = Game.pois.safeZoneRadius + radius + 2f;
                if (away.sqrMagnitude < keep * keep)
                {
                    Vector3 pushed = trader.position + (away.sqrMagnitude > 0.01f ? away.normalized : forward) * keep;
                    clamped = new Vector3(pushed.x, clamped.y, pushed.z);
                }
            }
            return clamped;
        }

        public void FaceTowards(Vector3 point, float dt)
        {
            FaceDirection(point - transform.position, dt, 1f);
        }

        public void FaceDirection(Vector3 direction, float dt, float speedMultiplier)
        {
            if (!IsServer) return;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;
            Quaternion goal = Quaternion.LookRotation(direction.normalized, Vector3.up);
            Quaternion turned = Quaternion.RotateTowards(transform.rotation, goal, turnSpeed * Mathf.Max(0f, speedMultiplier) * dt);
            if (TurnBlocked(turned)) return;
            transform.rotation = turned;
        }

        public void SnapFace(Vector3 point)
        {
            if (!IsServer) return;
            Vector3 direction = point - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f) TurnTo(Quaternion.LookRotation(direction.normalized, Vector3.up));
        }

        public float AngleTo(Vector3 point)
        {
            Vector3 direction = point - transform.position;
            direction.y = 0f;
            return direction.sqrMagnitude < 0.0001f ? 0f : Vector3.Angle(forward, direction);
        }

        public Vector3 TargetPosition()
        {
            PlayerAgent current = target;
            return current != null ? current.transform.position : arena;
        }

        public Vector3 PredictTargetPosition(float seconds)
        {
            PlayerAgent current = target;
            if (current == null) return arena;
            Vector3 lead = IsServer ? targetVelocity : Vector3.zero;
            lead.y = 0f;
            Vector3 predicted = current.transform.position + Vector3.ClampMagnitude(lead * Mathf.Max(0f, seconds), 12f);
            return Ground(predicted);
        }

        public float DistanceToTarget()
        {
            PlayerAgent current = target;
            return current != null ? PlanarDistance(current.transform.position, transform.position) : float.MaxValue;
        }

        public Vector3 RandomPointInArena(float maxRadius)
        {
            Vector2 offset = Random.insideUnitCircle * Mathf.Max(0f, maxRadius);
            return Ground(arena + new Vector3(offset.x, 0f, offset.y));
        }

        public Vector3 RandomPointNear(Vector3 point, float maxRadius)
        {
            Vector2 offset = Random.insideUnitCircle * Mathf.Max(0f, maxRadius);
            return Ground(ClampToLeash(point + new Vector3(offset.x, 0f, offset.y)));
        }

        public IEnumerator Chase(float seconds, float stopDistance)
        {
            SetAnimState(animMove);
            float timer = 0f;
            while (timer < seconds && isAlive)
            {
                PlayerAgent current = currentTarget;
                if (current == null) break;
                Vector3 goal = current.transform.position;
                if (PlanarDistance(goal, transform.position) <= stopDistance)
                {
                    FaceTowards(goal, Time.deltaTime);
                    break;
                }
                MoveTowards(goal, 1f, Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
            SetAnimState(animIdle);
        }

        public IEnumerator MoveTo(Vector3 point, float speedMultiplier, float maxSeconds)
        {
            SetAnimState(animMove);
            float timer = 0f;
            while (timer < maxSeconds && isAlive)
            {
                if (MoveTowards(point, speedMultiplier, Time.deltaTime)) break;
                timer += Time.deltaTime;
                yield return null;
            }
            SetAnimState(animIdle);
        }

        public IEnumerator TurnTowardsTarget(float seconds)
        {
            float timer = 0f;
            while (timer < seconds && isAlive)
            {
                PlayerAgent current = currentTarget;
                if (current == null) yield break;
                FaceTowards(current.transform.position, Time.deltaTime);
                if (AngleTo(current.transform.position) < 4f) yield break;
                timer += Time.deltaTime;
                yield return null;
            }
        }

        public IEnumerator Wait(float seconds)
        {
            float timer = 0f;
            while (timer < seconds && isAlive)
            {
                timer += Time.deltaTime;
                yield return null;
            }
        }

        public IEnumerator WaitFacingTarget(float seconds, float turnMultiplier)
        {
            float timer = 0f;
            while (timer < seconds && isAlive)
            {
                PlayerAgent current = currentTarget;
                if (current != null) FaceDirection(current.transform.position - transform.position, Time.deltaTime, turnMultiplier);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        public bool IsAirborne(PlayerAgent player) => IsAirborne(player, 0.45f);

        public bool IsAirborne(PlayerAgent player, float clearance)
        {
            if (player == null) return false;
            Vector3 feet = player.transform.position;
            float floor = GroundHeight(feet);
            if (Physics.Raycast(feet + Vector3.up * 0.3f, Vector3.down, out RaycastHit hit, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) floor = Mathf.Max(floor, hit.point.y);
            float above = feet.y - floor;
            bool grounded = player.motor == null || player.motor.isGrounded;
            return above > clearance && (!grounded || above > clearance * 2f);
        }

        public bool HitPlayer(PlayerAgent player, float damage, Vector3 from, float knockback)
        {
            return ApplyHit(player, damage * damageScale, from, knockback);
        }

        static bool InSafeZone(Vector3 position) => Game.pois != null && Game.pois.IsSafeZone(position);

        static bool IsShielded(PlayerAgent player) => InSafeZone(player.transform.position) || (player.vitals != null && (player.vitals.godMode || player.vitals.isProtected));

        bool ApplyHit(PlayerAgent player, float amount, Vector3 from, float knockback, bool hazard = false)
        {
            if (!IsServer || !isAlive || player == null || !player.isAlive || player.vitals == null || amount <= 0f) return false;
            if (IsShielded(player) || InGrace(player)) return false;
            NoteContact();
            if (!hazard) GrantGrace(player);
            amount = Mathf.Min(amount, maxHit * Mathf.Max(1f, damageScale));
            Vector3 chest = player.transform.position + Vector3.up * chestHeight;
            Vector3 push = chest - from;
            push.y = 0f;
            Vector3 direction = push.sqrMagnitude > 0.0001f ? push.normalized : forward;
            DamageInfo info = new DamageInfo(amount, chest, direction, DamageSource.Boss).WithAttacker(AttackerKind.Enemy, NetworkObjectId, 0);
            DamageSystem.Apply(player.vitals, info);
            if (knockback > 0f && player.motor != null && player.isAlive) player.motor.ServerKnock(direction * knockback + Vector3.up * (knockback * 0.45f));
            return true;
        }

        void CopyPlayers()
        {
            victims.Clear();
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player != null && player.isAlive) victims.Add(player);
            }
        }

        public int DamageCircle(Vector3 position, float circleRadius, float damage, bool hitsAirborne) => DamageCircle(position, circleRadius, damage, hitsAirborne, 0f);

        public int DamageCircle(Vector3 position, float circleRadius, float damage, bool hitsAirborne, float knockback)
        {
            return CircleHits(position, circleRadius, damage * damageScale, hitsAirborne, knockback, null);
        }

        int CircleHits(Vector3 position, float circleRadius, float amount, bool hitsAirborne, float knockback, PlayerAgent skip)
        {
            if (!IsServer || !IsSpawned) return 0;
            CopyPlayers();
            int hits = 0;
            float reach = circleRadius + playerRadius;
            float top = position.y + Mathf.Max(4f, circleRadius * 0.5f);
            for (int i = 0; i < victims.Count; i++)
            {
                PlayerAgent player = victims[i];
                if (player == skip) continue;
                Vector3 feet = player.transform.position;
                if (feet.y < position.y - 3f || feet.y > top) continue;
                if (PlanarDistance(feet, position) > reach) continue;
                if (!hitsAirborne && IsAirborne(player)) continue;
                if (ApplyHit(player, amount, position, knockback)) hits++;
            }
            victims.Clear();
            return hits;
        }

        public int DamageLine(Vector3 from, Vector3 to, float width, float damage) => DamageLine(from, to, width, damage, true, 0f);

        public int DamageLine(Vector3 from, Vector3 to, float width, float damage, bool hitsAirborne) => DamageLine(from, to, width, damage, hitsAirborne, 0f);

        public int DamageLine(Vector3 from, Vector3 to, float width, float damage, bool hitsAirborne, float knockback)
        {
            if (!IsServer || !IsSpawned) return 0;
            CopyPlayers();
            int hits = 0;
            float reach = width * 0.5f + playerRadius;
            float bottom = Mathf.Min(from.y, to.y) - 3f;
            float top = Mathf.Max(from.y, to.y) + 4f;
            var start = new Vector2(from.x, from.z);
            var end = new Vector2(to.x, to.z);
            float amount = damage * damageScale;
            for (int i = 0; i < victims.Count; i++)
            {
                PlayerAgent player = victims[i];
                Vector3 feet = player.transform.position;
                if (feet.y < bottom || feet.y > top) continue;
                Vector2 closest = ClosestOnSegment(new Vector2(feet.x, feet.z), start, end);
                if (Vector2.Distance(closest, new Vector2(feet.x, feet.z)) > reach) continue;
                if (!hitsAirborne && IsAirborne(player)) continue;
                var source = new Vector3(closest.x, feet.y, closest.y);
                if (ApplyHit(player, amount, source, knockback)) hits++;
            }
            victims.Clear();
            return hits;
        }

        public int DamageCone(Vector3 origin, Vector3 direction, float angle, float range, float damage) => DamageCone(origin, direction, angle, range, damage, 0f);

        public int DamageCone(Vector3 origin, Vector3 direction, float angle, float range, float damage, float knockback)
        {
            if (!IsServer || !IsSpawned) return 0;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) direction = forward;
            direction.Normalize();
            CopyPlayers();
            int hits = 0;
            float half = Mathf.Clamp(angle * 0.5f, 1f, 180f);
            float amount = damage * damageScale;
            for (int i = 0; i < victims.Count; i++)
            {
                PlayerAgent player = victims[i];
                Vector3 feet = player.transform.position;
                if (feet.y < origin.y - 3f || feet.y > origin.y + 6f) continue;
                Vector3 offset = feet - origin;
                offset.y = 0f;
                float distance = offset.magnitude;
                if (distance > range + playerRadius) continue;
                if (distance > 1.5f && Vector3.Angle(direction, offset) > half) continue;
                if (ApplyHit(player, amount, origin, knockback)) hits++;
            }
            victims.Clear();
            return hits;
        }

        static Vector2 ClosestOnSegment(Vector2 point, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lengthSquared = ab.sqrMagnitude;
            if (lengthSquared < 0.0001f) return a;
            float t = Mathf.Clamp01(Vector2.Dot(point - a, ab) / lengthSquared);
            return a + ab * t;
        }

        public void Explode(Vector3 position, float blastRadius, float damage)
        {
            if (!IsServer || !IsSpawned || !isAlive) return;
            DamageInfo template = new DamageInfo(0f, position, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Enemy, NetworkObjectId, 0);
            float amount = damage * damageScale;
            DamageSystem.Explode(position, blastRadius, 0f, amount * 2f, template);
            CircleHits(position, blastRadius, amount, true, 6f, null);
        }

        public void Shockwave(Vector3 position, float maxRadius, float speed, float damage) => Shockwave(position, maxRadius, speed, damage, telegraphColor);

        public void Shockwave(Vector3 position, float maxRadius, float speed, float damage, Color color)
        {
            if (!IsServer || !IsSpawned || !isAlive) return;
            Vector3 grounded = Ground(position);
            ShockwaveRpc(grounded, maxRadius, speed, color);
            StartCoroutine(ShockwaveRoutine(grounded, maxRadius, Mathf.Max(1f, speed), damage * damageScale));
        }

        IEnumerator ShockwaveRoutine(Vector3 position, float maxRadius, float speed, float amount)
        {
            var struck = new List<PlayerAgent>(4);
            float current = 0.4f;
            while (current < maxRadius && isAlive)
            {
                float previous = current;
                current = Mathf.Min(maxRadius, current + speed * Time.deltaTime);
                CopyPlayers();
                for (int i = 0; i < victims.Count; i++)
                {
                    PlayerAgent player = victims[i];
                    if (struck.Contains(player)) continue;
                    Vector3 feet = player.transform.position;
                    if (Mathf.Abs(feet.y - position.y) > 4f) continue;
                    float distance = PlanarDistance(feet, position);
                    if (distance < previous - 1.2f || distance > current + playerRadius) continue;
                    if (IsAirborne(player, 0.35f)) continue;
                    struck.Add(player);
                    ApplyHit(player, amount, position, 6f);
                }
                victims.Clear();
                yield return null;
            }
        }

        public void HazardZone(Vector3 position, float zoneRadius, float seconds, float dps, float slowPercent, Color color)
        {
            if (!IsServer || !IsSpawned || !isAlive) return;
            Vector3 grounded = Ground(position);
            TelegraphRpc(new BossTelegraphData { shape = BossTelegraphShape.Hazard, origin = grounded, size = zoneRadius, seconds = seconds, color = color });
            StartCoroutine(HazardRoutine(grounded, zoneRadius, seconds, dps * damageScale, slowPercent));
        }

        IEnumerator HazardRoutine(Vector3 position, float zoneRadius, float seconds, float dps, float slowPercent)
        {
            const float tick = 0.5f;
            float elapsed = 0f;
            while (elapsed < seconds && isAlive)
            {
                yield return hazardTick;
                elapsed += tick;
                CopyPlayers();
                for (int i = 0; i < victims.Count; i++)
                {
                    PlayerAgent player = victims[i];
                    Vector3 feet = player.transform.position;
                    if (Mathf.Abs(feet.y - position.y) > 2.5f || PlanarDistance(feet, position) > zoneRadius + playerRadius * 0.5f) continue;
                    if (IsAirborne(player, 0.8f) || IsShielded(player)) continue;
                    if (dps > 0f) ApplyHit(player, dps * tick, position, 0f, true);
                    if (slowPercent > 0f && player.vitals != null) player.vitals.ApplySlow(Mathf.Min(slowPercent, slowCap), 1f);
                }
                victims.Clear();
            }
        }

        public void TelegraphCircle(Vector3 position, float circleRadius, float seconds) => TelegraphCircle(position, circleRadius, seconds, telegraphColor);

        public void TelegraphCircle(Vector3 position, float circleRadius, float seconds, Color color, float linger = 0f)
        {
            if (!IsServer || !IsSpawned) return;
            TelegraphRpc(new BossTelegraphData { shape = BossTelegraphShape.Circle, origin = Ground(position), size = circleRadius, seconds = seconds, linger = linger, color = color });
        }

        public void TelegraphShadow(Vector3 position, float circleRadius, float seconds)
        {
            if (!IsServer || !IsSpawned) return;
            TelegraphRpc(new BossTelegraphData { shape = BossTelegraphShape.Shadow, origin = Ground(position), size = circleRadius, seconds = seconds, color = Color.black });
        }

        public void TelegraphLine(Vector3 from, Vector3 to, float width, float seconds) => TelegraphLine(from, to, width, seconds, telegraphColor);

        public void TelegraphLine(Vector3 from, Vector3 to, float width, float seconds, Color color, float linger = 0f)
        {
            if (!IsServer || !IsSpawned) return;
            TelegraphRpc(new BossTelegraphData { shape = BossTelegraphShape.Line, origin = Ground(from), target = Ground(to), size = width, seconds = seconds, linger = linger, color = color });
        }

        public void TelegraphCone(Vector3 origin, Vector3 direction, float angle, float range, float seconds) => TelegraphCone(origin, direction, angle, range, seconds, telegraphColor);

        public void TelegraphCone(
            Vector3 origin,
            Vector3 direction,
            float angle,
            float range,
            float seconds,
            Color color,
            float linger = 0f)
        {
            if (!IsServer || !IsSpawned) return;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) direction = forward;
            TelegraphRpc(new BossTelegraphData { shape = BossTelegraphShape.Cone, origin = Ground(origin), target = direction.normalized, size = range, angle = angle, seconds = seconds, linger = linger, color = color });
        }

        public static Vector3 LobVelocity(Vector3 from, Vector3 to, float gravity, float arcHeight)
        {
            float g = gravityAcceleration * Mathf.Max(0.05f, gravity);
            float apex = Mathf.Max(from.y, to.y) + Mathf.Max(0.5f, arcHeight);
            float up = Mathf.Sqrt(2f * g * Mathf.Max(0.01f, apex - from.y));
            float rise = up / g;
            float fall = Mathf.Sqrt(2f * Mathf.Max(0.01f, apex - to.y) / g);
            Vector3 planar = to - from;
            planar.y = 0f;
            Vector3 horizontal = planar / Mathf.Max(0.05f, rise + fall);
            return new Vector3(horizontal.x, up, horizontal.z);
        }

        public bool PredictLanding(Vector3 origin, Vector3 initialVelocity, float gravity, float maxSeconds, out Vector3 point, out float seconds)
        {
            const float step = 0.04f;
            Vector3 position = origin;
            Vector3 current = initialVelocity;
            float elapsed = 0f;
            while (elapsed < maxSeconds)
            {
                current.y -= gravityAcceleration * gravity * step;
                position += current * step;
                elapsed += step;
                if (position.y > GroundHeight(position)) continue;
                point = Ground(position);
                seconds = elapsed;
                return true;
            }
            point = Ground(position);
            seconds = maxSeconds;
            return false;
        }

        public float Lob(Vector3 origin, Vector3 destination, float arcHeight, BossVolley volley, bool telegraph)
        {
            if (!IsServer || !IsSpawned) return 0f;
            float gravity = volley.gravity > 0f ? volley.gravity : 1f;
            float needed = CircleEscape(Mathf.Max(volley.splashRadius, volley.size * 0.5f));
            Vector3 launch = LobVelocity(origin, destination, gravity, arcHeight);
            while (arcHeight < 40f && launch.y / (gravityAcceleration * gravity) * 2f < needed)
            {
                arcHeight += 2f;
                launch = LobVelocity(origin, destination, gravity, arcHeight);
            }
            volley.origin = origin;
            volley.direction = launch.normalized;
            volley.speed = launch.magnitude;
            volley.gravity = gravity;
            volley.count = 1;
            volley.spreadDegrees = 0f;
            volley.homing = 0f;
            volley.forceOrbs = true;
            if (volley.lifetime <= 0f) volley.lifetime = 12f;
            PredictLanding(origin, launch, gravity, volley.lifetime, out Vector3 landing, out float flight);
            if (telegraph) TelegraphCircle(landing, Mathf.Max(1.5f, volley.splashRadius > 0f ? volley.splashRadius : volley.size), Mathf.Max(0.8f, flight), volley.color);
            FireVolley(volley);
            return flight;
        }

        public void FireVolley(
            Vector3 origin,
            Vector3 direction,
            int count,
            float spreadDegrees,
            float speed,
            float damage,
            float gravity,
            Color color,
            float homing)
        {
            FireVolley(new BossVolley { origin = origin, direction = direction, count = count, spreadDegrees = spreadDegrees, speed = speed, damage = damage, gravity = gravity, color = color, homing = homing });
        }

        public void FireVolley(BossVolley volley)
        {
            if (!IsServer || !IsSpawned) return;
            volley.count = Mathf.Clamp(volley.count, 1, 48);
            if (volley.direction.sqrMagnitude < 0.0001f) volley.direction = forward;
            volley.direction.Normalize();
            volley.speed = Mathf.Max(1f, volley.speed);
            if (volley.size <= 0f) volley.size = 0.8f;
            if (volley.lifetime <= 0f) volley.lifetime = 7f;
            bool bullets = !volley.forceOrbs && volley.homing <= 0f && volley.splashRadius <= 0f && volley.speed >= bulletSpeed && Game.projectiles != null;
            if (bullets && BulletsCrossSafeZone(volley)) bullets = false;
            if (bullets) FireBullets(volley);
            else FireOrbs(volley);
        }

        static bool BulletsCrossSafeZone(BossVolley volley)
        {
            if (Game.pois == null || !Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader)) return false;
            float length = Mathf.Clamp(volley.speed * volley.lifetime, 30f, 220f);
            float margin = 2f + length * Mathf.Tan(Mathf.Min(volley.spreadDegrees, 60f) * 0.5f * Mathf.Deg2Rad);
            Vector2 start = new Vector2(volley.origin.x, volley.origin.z);
            Vector2 end = start + new Vector2(volley.direction.x, volley.direction.z) * length;
            Vector2 center = new Vector2(trader.position.x, trader.position.z);
            float limit = Game.pois.safeZoneRadius + margin;
            return (ClosestOnSegment(center, start, end) - center).sqrMagnitude <= limit * limit;
        }

        void FireBullets(BossVolley volley)
        {
            int count = Mathf.Min(volley.count, 64);
            int seed = Random.Range(1, int.MaxValue);
            float half = Mathf.Max(1f, Mathf.Ceil((count - 1) * 0.5f));
            var pattern = new ShotPattern { seed = seed, pellets = (byte)count, perSet = (byte)count, basePellets = 1, spread = Mathf.Min(2.5f, volley.spreadDegrees * 0.1f), fan = count > 1 ? volley.spreadDegrees * 0.5f / half : 0f };
            var spec = new ProjectileSpec
            {
                origin = volley.origin,
                velocity = volley.direction * volley.speed,
                gravity = Mathf.Max(0f, volley.gravity),
                range = Mathf.Clamp(volley.speed * volley.lifetime, 30f, 220f),
                damage = volley.damage * damageScale,
                headshotMultiplier = 1f,
                structureMultiplier = 0.25f,
                ownerClientId = NetworkObjectId,
                attackerKind = AttackerKind.Enemy,
                tracerColor = volley.color
            };
            for (int i = 0; i < count; i++)
            {
                ProjectileSpec pellet = spec;
                pellet.velocity = pattern.Direction(volley.direction, i) * volley.speed;
                Game.projectiles.SpawnServer(pellet);
            }
            Game.projectiles.BroadcastPattern(spec, pattern, DamageInfo.noClient);
        }

        void FireOrbs(BossVolley volley)
        {
            int seed = Random.Range(1, int.MaxValue);
            ushort first = nextOrbId;
            ulong prey = volley.homing > 0f ? targetClientId.Value : DamageInfo.noClient;
            float amount = volley.damage * damageScale;
            for (int i = 0; i < volley.count; i++)
            {
                Vector3 direction = VolleyDirection(volley.direction, i, volley.count, volley.spreadDegrees, seed);
                var orb = new Orb
                {
                    id = (ushort)(first + i),
                    position = volley.origin,
                    velocity = direction * volley.speed,
                    gravity = volley.gravity,
                    homing = volley.homing,
                    damage = amount,
                    size = volley.size,
                    splash = volley.splashRadius,
                    knockback = volley.knockback,
                    lifetime = volley.lifetime,
                    tag = volley.tag,
                    target = prey,
                    color = volley.color
                };
                serverOrbs.Add(orb);
            }
            nextOrbId = (ushort)(first + volley.count);
            if (nextOrbId == 0) nextOrbId = 1;
            var data = new BossOrbVolley
            {
                origin = volley.origin,
                direction = volley.direction,
                count = (byte)volley.count,
                spread = volley.spreadDegrees,
                speed = volley.speed,
                gravity = volley.gravity,
                homing = volley.homing,
                size = volley.size,
                lifetime = volley.lifetime,
                color = volley.color,
                seed = seed,
                firstId = first,
                target = prey
            };
            OrbVolleyRpc(data);
        }

        public static Vector3 VolleyDirection(Vector3 direction, int index, int count, float spread, int seed)
        {
            if (direction.sqrMagnitude < 0.000001f) direction = Vector3.forward;
            direction.Normalize();
            float yaw;
            float jitter;
            if (count > 1)
            {
                yaw = Mathf.Lerp(-spread * 0.5f, spread * 0.5f, index / (float)(count - 1));
                jitter = spread / count * 0.3f;
            }
            else
            {
                yaw = 0f;
                jitter = spread * 0.5f;
            }
            yaw += (ShotPattern.Hash01(seed, index * 2) - 0.5f) * 2f * jitter;
            float pitch = (ShotPattern.Hash01(seed, index * 2 + 1) - 0.5f) * Mathf.Min(8f, spread * 0.15f);
            Vector3 right = Vector3.Cross(Vector3.up, direction);
            if (right.sqrMagnitude < 0.0001f) right = Vector3.right;
            right.Normalize();
            return Quaternion.AngleAxis(yaw, Vector3.up) * (Quaternion.AngleAxis(pitch, right) * direction);
        }

        void SteerOrb(ref Orb orb, float dt)
        {
            if (orb.homing > 0f && orb.age < homingSeconds && orb.target != DamageInfo.noClient)
            {
                PlayerAgent prey = Game.FindPlayer(orb.target);
                if (prey != null && prey.isAlive)
                {
                    Vector3 aim = prey.transform.position + Vector3.up * chestHeight - orb.position;
                    float speed = orb.velocity.magnitude;
                    if (aim.sqrMagnitude > homingCommit * homingCommit && speed > 0.01f) orb.velocity = Vector3.RotateTowards(orb.velocity, aim.normalized * speed, orb.homing * 90f * Mathf.Deg2Rad * dt, 0f);
                }
            }
            if (orb.gravity != 0f) orb.velocity.y -= gravityAcceleration * orb.gravity * dt;
        }

        void TickServerOrbs(float dt)
        {
            if (serverOrbs.Count > 0)
            {
                DamageSystem.SyncPhysics();
                for (int i = serverOrbs.Count - 1; i >= 0; i--)
                {
                    if (i >= serverOrbs.Count) continue;
                    Orb orb = serverOrbs[i];
                    orb.age += dt;
                    SteerOrb(ref orb, dt);
                    Vector3 next = orb.position + orb.velocity * dt;
                    PlayerAgent struck = FindOrbVictim(orb.position, next, orb.size * 0.5f);
                    bool ended = true;
                    bool onGround = false;
                    Vector3 point = next;
                    if (struck != null)
                    {
                        point = struck.transform.position + Vector3.up * chestHeight;
                    }
                    else if (Physics.Linecast(orb.position, next, out RaycastHit hit, orbBlockMask, QueryTriggerInteraction.Ignore))
                    {
                        point = hit.point;
                        onGround = true;
                    }
                    else if (next.y <= GroundHeight(next))
                    {
                        point = Ground(next);
                        onGround = true;
                    }
                    else if (orb.age < orb.lifetime)
                    {
                        ended = false;
                    }
                    if (!ended)
                    {
                        orb.position = next;
                        serverOrbs[i] = orb;
                        continue;
                    }
                    int last = serverOrbs.Count - 1;
                    serverOrbs[i] = serverOrbs[last];
                    serverOrbs.RemoveAt(last);
                    ResolveOrb(orb, point, struck, onGround);
                }
            }
            if (endedIds.Count > 0) FlushEndedOrbs();
        }

        void FlushEndedOrbs()
        {
            if (endedIds.Count > 0 && IsSpawned) OrbEndRpc(endedIds.ToArray(), endedPoints.ToArray());
            endedIds.Clear();
            endedPoints.Clear();
        }

        PlayerAgent FindOrbVictim(Vector3 from, Vector3 to, float orbRadius)
        {
            List<PlayerAgent> players = Game.players;
            float reach = orbRadius + playerRadius;
            float reachSquared = reach * reach;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 feet = player.transform.position;
                if (InSafeZone(feet)) continue;
                for (int k = 0; k < 3; k++)
                {
                    Vector3 sample = feet + Vector3.up * (0.35f + 0.6f * k);
                    if ((ClosestOnSegment3(sample, from, to) - sample).sqrMagnitude <= reachSquared) return player;
                }
            }
            return null;
        }

        static Vector3 ClosestOnSegment3(Vector3 point, Vector3 a, Vector3 b)
        {
            Vector3 ab = b - a;
            float lengthSquared = ab.sqrMagnitude;
            if (lengthSquared < 0.000001f) return a;
            return a + ab * Mathf.Clamp01(Vector3.Dot(point - a, ab) / lengthSquared);
        }

        void ResolveOrb(Orb orb, Vector3 point, PlayerAgent struck, bool onGround)
        {
            if (struck != null) ApplyHit(struck, orb.damage, orb.position - orb.velocity.normalized, orb.knockback);
            if (orb.splash > 0f) CircleHits(point, orb.splash, orb.damage * 0.75f, true, Mathf.Max(2f, orb.knockback), struck);
            endedIds.Add(orb.id);
            endedPoints.Add(point);
            try
            {
                OnOrbImpact(orb.tag, point, onGround);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        void EndAllServerOrbs()
        {
            for (int i = 0; i < serverOrbs.Count; i++)
            {
                endedIds.Add(serverOrbs[i].id);
                endedPoints.Add(serverOrbs[i].position);
            }
            serverOrbs.Clear();
            FlushEndedOrbs();
        }

        void TickVisualOrbs(float dt)
        {
            for (int i = visualOrbs.Count - 1; i >= 0; i--)
            {
                if (i >= visualOrbs.Count) continue;
                Orb orb = visualOrbs[i];
                orb.age += dt;
                SteerOrb(ref orb, dt);
                Vector3 next = orb.position + orb.velocity * dt;
                bool landed = next.y <= GroundHeight(next);
                if (landed || orb.age > orb.lifetime + 0.4f)
                {
                    PopVisual(orb, landed ? Ground(next) : next);
                    int last = visualOrbs.Count - 1;
                    visualOrbs[i] = visualOrbs[last];
                    visualOrbs.RemoveAt(last);
                    continue;
                }
                orb.position = next;
                if (orb.visual != null) orb.visual.transform.position = next;
                visualOrbs[i] = orb;
            }
        }

        void PopVisual(Orb orb, Vector3 point)
        {
            if (orb.visual != null) Pools.Despawn(orb.visual);
            BossFx library = BossFx.instance;
            if (library == null) return;
            BossFx.SpawnTinted(library.orbPop, point, Mathf.Max(0.6f, orb.size), orb.color);
            BossFx.Sound(SfxId.Splash, point, 0.35f, Random.Range(0.8f, 1.2f), 70f);
        }

        void ClearVisualOrbs()
        {
            for (int i = 0; i < visualOrbs.Count; i++)
            {
                if (visualOrbs[i].visual != null) Pools.Despawn(visualOrbs[i].visual);
            }
            visualOrbs.Clear();
        }

        public Enemy Summon(string enemyId, Vector3 position)
        {
            if (!IsServer || !IsSpawned || !isAlive || Game.enemies == null || string.IsNullOrEmpty(enemyId)) return null;
            PruneSummons();
            if (summons.Count >= maxSummons) return null;
            Vector3 spot = Ground(ClampToLeash(position));
            if (Deadzone.Contains(spot, EnemyManager.zoneClearance)) return null;
            Enemy enemy = Game.enemies.ServerSpawn(enemyId, spot, SummonHealth());
            if (enemy == null) return null;
            Track(enemy.NetworkObject, enemy);
            return enemy;
        }

        public NetworkObject Summon(GameObject prefab, Vector3 position)
        {
            if (!IsServer || !IsSpawned || !isAlive || prefab == null) return null;
            PruneSummons();
            if (summons.Count >= maxSummons) return null;
            Vector3 spot = Ground(ClampToLeash(position));
            GameObject instance = Instantiate(prefab, spot, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            NetworkObject networkObject = instance.GetComponent<NetworkObject>();
            if (networkObject == null)
            {
                Destroy(instance);
                return null;
            }
            Enemy enemy = instance.GetComponent<Enemy>();
            if (enemy != null) enemy.ServerPrepare(SummonHealth(), spot);
            networkObject.Spawn(true);
            Track(networkObject, enemy);
            return networkObject;
        }

        float SummonHealth() => Mathf.Max(0.1f, summonHealthMultiplier * damageScale);

        void Track(NetworkObject networkObject, Enemy enemy)
        {
            if (networkObject == null) return;
            summons.Add(networkObject);
            if (isTrial && enemy != null) enemy.ServerJoinTrial();
            PlayerAgent prey = currentTarget;
            if (enemy != null && prey != null) enemy.ServerHunt(prey);
            PlaySharedFx(BossSharedFx.Summon, networkObject.transform.position, 1.2f);
        }

        void PruneSummons()
        {
            for (int i = summons.Count - 1; i >= 0; i--)
            {
                NetworkObject summoned = summons[i];
                if (summoned != null && summoned.IsSpawned)
                {
                    Enemy enemy = summoned.GetComponent<Enemy>();
                    if (enemy == null || enemy.isAlive) continue;
                }
                summons.RemoveAt(i);
            }
        }

        void VanishSummons()
        {
            for (int i = summons.Count - 1; i >= 0; i--)
            {
                NetworkObject summoned = summons[i];
                if (summoned == null || !summoned.IsSpawned) continue;
                Enemy enemy = summoned.GetComponent<Enemy>();
                if (enemy != null)
                {
                    if (enemy.isAlive) enemy.ServerVanish();
                    continue;
                }
                summoned.Despawn(true);
            }
            summons.Clear();
        }

        public void PlayFx(int index, Vector3 position, float scale) => PlayFx(index, position, scale, Vector3.zero);

        public void PlayFx(int index, Vector3 position, float scale, Vector3 direction)
        {
            if (!IsServer || !IsSpawned || fx == null || index < 0 || index >= fx.Length || index > 255) return;
            FxRpc((byte)index, position, scale, direction);
        }

        public void PlaySharedFx(BossSharedFx kind, Vector3 position, float scale)
        {
            if (!IsServer || !IsSpawned) return;
            SharedFxRpc(kind, position, scale);
        }

        public void PlaySound(SfxId id, Vector3 position, float volume, float pitch)
        {
            if (!IsServer || !IsSpawned) return;
            SoundRpc(id, position, volume, pitch);
        }

        public void ShakePlayers(Vector3 position, float shakeRadius, float trauma)
        {
            if (!IsServer || !IsSpawned) return;
            ShakeRpc(position, shakeRadius, trauma);
        }

        public void Roar()
        {
            if (!IsServer || !IsSpawned) return;
            RoarRpc();
        }

        public void SetCollidersEnabled(bool enabled)
        {
            EnsureInitialized();
            collidersEnabled = enabled;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] != null) colliders[i].enabled = enabled;
            }
        }

        public void SetTint(Color color)
        {
            EnsureInitialized();
            for (int i = 0; i < tints.Length; i++)
            {
                tints[i] = color;
                Paint(renderers[i], color);
            }
        }

        public void SetTint(Renderer target, Color color)
        {
            EnsureInitialized();
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != target) continue;
                tints[i] = color;
                Paint(target, color);
                return;
            }
        }

        public Color TintOf(Renderer target)
        {
            EnsureInitialized();
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == target) return tints[i];
            }
            return Color.white;
        }

        void UpdateFlash(float dt)
        {
            if (flashTimer > 0f)
            {
                flashTimer -= dt;
                if (!flashing && flashesWhole) BeginFlash();
                return;
            }
            if (flashing) EndFlash();
        }

        void BeginFlash()
        {
            BossFx library = BossFx.instance;
            Material flash = library != null ? library.flashMaterial : null;
            if (flash == null || !BossFx.canRender) return;
            flashing = true;
            if (originalMaterials == null || originalMaterials.Length != renderers.Length)
            {
                originalMaterials = new Material[renderers.Length][];
                flashSets = new Material[renderers.Length][];
            }
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer target = renderers[i];
                if (target == null) continue;
                target.GetSharedMaterials(worn);
                Material[] current = originalMaterials[i];
                if (current == null || current.Length != worn.Count)
                {
                    current = new Material[worn.Count];
                    originalMaterials[i] = current;
                    flashSets[i] = new Material[worn.Count];
                }
                Material[] replaced = flashSets[i];
                for (int k = 0; k < replaced.Length; k++)
                {
                    current[k] = worn[k];
                    replaced[k] = flash;
                }
                target.sharedMaterials = replaced;
            }
        }

        void EndFlash()
        {
            flashing = false;
            if (originalMaterials == null) return;
            for (int i = 0; i < renderers.Length && i < originalMaterials.Length; i++)
            {
                Renderer target = renderers[i];
                Material[] saved = originalMaterials[i];
                if (target != null && saved != null) target.sharedMaterials = saved;
            }
        }

        static void Paint(Renderer target, Color color)
        {
            if (target == null || !BossFx.canRender) return;
            if (block == null) block = new MaterialPropertyBlock();
            target.GetPropertyBlock(block);
            block.SetColor(baseColorId, color);
            target.SetPropertyBlock(block);
        }

        protected virtual void PlayArrival()
        {
            BossFx library = BossFx.instance;
            Vector3 position = transform.position;
            if (library != null) BossFx.Spawn(library.arrival, position, Quaternion.identity, Mathf.Max(1f, radius * 0.45f));
            BossFx.Shake(position, 80f, 0.6f);
            BossFx.Sound(SfxId.Burrow, position, 1f, 0.55f, 160f);
        }

        double Now()
        {
            NetworkManager manager = NetworkManager;
            return manager != null && manager.IsListening ? manager.ServerTime.Time : Time.timeAsDouble;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void TelegraphRpc(BossTelegraphData data)
        {
            BossFx.ShowTelegraph(data);
            if (data.shape == BossTelegraphShape.Hazard || data.shape == BossTelegraphShape.Shadow) return;
            float now = Time.time;
            if (now - telegraphSoundTime < 0.25f) return;
            telegraphSoundTime = now;
            BossFx.Sound(telegraphSound, data.origin, 0.55f, telegraphPitch * Random.Range(0.95f, 1.05f), 90f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ShockwaveRpc(Vector3 position, float maxRadius, float speed, Color color)
        {
            BossFx.LaunchShockwave(position, maxRadius, speed, color);
            BossFx.Sound(SfxId.BossSlam, position, 0.9f, 0.8f, 160f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void OrbVolleyRpc(BossOrbVolley data)
        {
            if (!BossFx.canRender) return;
            BossFx library = BossFx.instance;
            for (int i = 0; i < data.count; i++)
            {
                Vector3 direction = VolleyDirection(data.direction, i, data.count, data.spread, data.seed);
                GameObject shown = library != null ? Pools.Spawn(library.orb, data.origin, Quaternion.identity) : null;
                if (shown != null)
                {
                    shown.transform.localScale = Vector3.one * Mathf.Max(0.1f, data.size);
                    BossFx.Tint(shown, data.color);
                }
                var orb = new Orb
                {
                    id = (ushort)(data.firstId + i),
                    position = data.origin,
                    velocity = direction * data.speed,
                    gravity = data.gravity,
                    homing = data.homing,
                    size = data.size,
                    lifetime = data.lifetime,
                    target = data.target,
                    color = data.color,
                    visual = shown
                };
                visualOrbs.Add(orb);
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void OrbEndRpc(ushort[] ids, Vector3[] points)
        {
            if (ids == null || points == null) return;
            int count = Mathf.Min(ids.Length, points.Length);
            for (int k = 0; k < count; k++)
            {
                for (int i = visualOrbs.Count - 1; i >= 0; i--)
                {
                    if (visualOrbs[i].id != ids[k]) continue;
                    PopVisual(visualOrbs[i], points[k]);
                    int last = visualOrbs.Count - 1;
                    visualOrbs[i] = visualOrbs[last];
                    visualOrbs.RemoveAt(last);
                    break;
                }
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void FxRpc(byte index, Vector3 position, float scale, Vector3 direction)
        {
            if (fx == null || index >= fx.Length) return;
            Quaternion rotation = direction.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(direction.normalized, Vector3.up) : Quaternion.identity;
            BossFx.Spawn(fx[index], position, rotation, scale);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SharedFxRpc(BossSharedFx kind, Vector3 position, float scale)
        {
            BossFx library = BossFx.instance;
            if (library == null) return;
            GameObject prefab;
            switch (kind)
            {
                case BossSharedFx.Summon:
                    prefab = library.summon;
                    break;
                case BossSharedFx.Dust:
                    prefab = library.dust;
                    break;
                case BossSharedFx.Arrival:
                    prefab = library.arrival;
                    break;
                case BossSharedFx.Death:
                    prefab = library.death;
                    break;
                case BossSharedFx.Shield:
                    prefab = library.shield;
                    break;
                case BossSharedFx.Roar:
                    prefab = library.roar;
                    break;
                default:
                    prefab = library.hit;
                    break;
            }
            BossFx.Spawn(prefab, position, Quaternion.identity, scale);
            if (kind == BossSharedFx.Summon) BossFx.Sound(SfxId.EnemyGrowl, position, 0.6f, 0.8f, 80f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SoundRpc(SfxId id, Vector3 position, float volume, float pitch)
        {
            BossFx library = BossFx.instance;
            BossFx.Sound(id, position, volume, pitch, library != null ? library.soundRange : 230f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ShakeRpc(Vector3 position, float shakeRadius, float trauma)
        {
            BossFx.Shake(position, shakeRadius, trauma);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void RoarRpc()
        {
            roarTimer = roarDuration;
            Vector3 head = transform.position + Vector3.up * (height * 0.8f);
            BossFx library = BossFx.instance;
            BossFx.Sound(roarSound, head, 1f, roarPitch, library != null ? library.soundRange : 230f);
            BossFx.Shake(transform.position, 75f, 0.55f);
            if (library != null) BossFx.Spawn(library.roar, transform.position + Vector3.up * 0.3f, Quaternion.identity, Mathf.Max(1f, radius * 0.5f));
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void HitFxRpc(Vector3 point, bool critical, bool blocked)
        {
            BossFx library = BossFx.instance;
            if (blocked)
            {
                if (library != null) BossFx.Spawn(library.shield, point, Quaternion.identity, 1.4f);
                return;
            }
            float now = Time.time;
            if (critical || now - lastFlash >= 0.2f)
            {
                lastFlash = now;
                impact = critical ? 1f : .56f;
                impactSide = Vector3.Dot(point - transform.position, transform.right) < 0 ? 1 : -1;
                flashTimer = critical ? 0.1f : 0.06f;
            }
            if (library != null) BossFx.Spawn(library.hit, point, Quaternion.identity, critical ? 2.2f : 1.4f);
            OnHitShown(point, critical);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void DiedRpc(Vector3 position)
        {
            deathAge = 0f;
            BossFx library = BossFx.instance;
            float scale = deathBlast;
            if (deathFxIndex >= 0 && fx != null && deathFxIndex < fx.Length) BossFx.Spawn(fx[deathFxIndex], position, Quaternion.identity, scale);
            if (library != null && burstsInDeath) BossFx.Spawn(library.death, position, Quaternion.identity, scale);
            BossFx.Sound(SfxId.BossDeath, position, 1f, roarPitch, library != null ? library.soundRange : 230f);
            BossFx.Shake(position, 90f, 0.9f);
        }

        protected void SkipIntro(float share) => spawnedAt.Value = Now() - introDuration * share;

        protected virtual float deathBlast => Mathf.Max(1f, radius * 0.45f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            registry.Clear();
            graceUntil.Clear();
            ruins.Clear();
            raidedSpots.Clear();
            raidedTimes.Clear();
            block = null;
        }
    }
}
