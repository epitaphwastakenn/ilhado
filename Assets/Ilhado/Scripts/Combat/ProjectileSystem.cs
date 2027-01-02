using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct ProjectileSpec : INetworkSerializable
    {
        public Vector3 origin;
        public Vector3 velocity;
        public float gravity;
        public float range;
        public float damage;
        public float headshotMultiplier;
        public float structureMultiplier;
        public ulong ownerClientId;
        public AttackerKind attackerKind;
        public ushort weaponItem;
        public Color tracerColor;
        public byte pierce;
        public byte ricochet;
        public byte bounces;
        public byte boomerang;
        public float homingStrength;
        public float homingRange;
        public float explosionRadius;
        public float explosionDamage;
        public float slowPercent;
        public float poisonDps;
        public float frostPercent;
        public byte chain;
        public bool seed;
        public float lifeOnHit;
        public bool hitscan;
        public byte electric;
        public float burnDps;
        public byte plasma;
        public float girth;
        public byte heavy;
        public int shot;
        public uint extra;
        public byte magic;
        public Vector3 guide;
        public float structureShare;
        public float blastShare;
        public bool isSurplus;
        public byte jelly;
        public bool piercesArmor;

        public float structurePart => structureShare > 0f ? structureShare : 1f;
        public float blastPart => blastShare > 0f ? blastShare : 1f;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref origin);
            serializer.SerializeValue(ref velocity);
            serializer.SerializeValue(ref gravity);
            serializer.SerializeValue(ref range);
            serializer.SerializeValue(ref damage);
            serializer.SerializeValue(ref headshotMultiplier);
            serializer.SerializeValue(ref structureMultiplier);
            serializer.SerializeValue(ref ownerClientId);
            serializer.SerializeValue(ref attackerKind);
            serializer.SerializeValue(ref weaponItem);
            serializer.SerializeValue(ref tracerColor);
            serializer.SerializeValue(ref pierce);
            serializer.SerializeValue(ref ricochet);
            serializer.SerializeValue(ref bounces);
            serializer.SerializeValue(ref boomerang);
            serializer.SerializeValue(ref homingStrength);
            serializer.SerializeValue(ref homingRange);
            serializer.SerializeValue(ref explosionRadius);
            serializer.SerializeValue(ref explosionDamage);
            serializer.SerializeValue(ref slowPercent);
            serializer.SerializeValue(ref poisonDps);
            serializer.SerializeValue(ref frostPercent);
            serializer.SerializeValue(ref chain);
            serializer.SerializeValue(ref seed);
            serializer.SerializeValue(ref lifeOnHit);
            serializer.SerializeValue(ref hitscan);
            serializer.SerializeValue(ref electric);
            serializer.SerializeValue(ref burnDps);
            serializer.SerializeValue(ref plasma);
            serializer.SerializeValue(ref girth);
            serializer.SerializeValue(ref heavy);
            serializer.SerializeValue(ref extra);
            serializer.SerializeValue(ref magic);
            if (magic > 0) serializer.SerializeValue(ref guide);
        }
    }

    public struct ShotPattern : INetworkSerializable
    {
        public int seed;
        public byte pellets;
        public byte perSet;
        public byte basePellets;
        public byte seedChance;
        public float spread;
        public float fan;
        public byte split;

        public const float splitDegrees = 2.2f;
        public const float splitBonus = 0.5f;
        public const int maxSplit = 4;

        public static ShotPattern single => new ShotPattern { pellets = 1, perSet = 1, basePellets = 1 };

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref seed);
            serializer.SerializeValue(ref pellets);
            serializer.SerializeValue(ref perSet);
            serializer.SerializeValue(ref basePellets);
            serializer.SerializeValue(ref seedChance);
            serializer.SerializeValue(ref spread);
            serializer.SerializeValue(ref fan);
            serializer.SerializeValue(ref split);
        }

        public int count => Mathf.Clamp(pellets, 1, 64);

        public int splitCount => Mathf.Clamp(split, 1, maxSplit);

        public float splitDamage => SplitDamage(splitCount);

        public static float SplitDamage(int branches) => branches <= 1 ? 1f : (1f + splitBonus * (branches - 1)) / branches;

        public bool IsExtra(int index) => index / splitCount % Mathf.Max(1, (int)perSet) >= Mathf.Max(1, (int)basePellets);

        public bool IsSeed(int index) => seedChance > 0 && Hash01(seed, 7919 + index) * 100f < seedChance;

        public Vector3 Direction(Vector3 forward, int index)
        {
            if (forward.sqrMagnitude < 0.000001f) return Vector3.forward;
            forward.Normalize();
            Basis(forward, out Vector3 right, out Vector3 up);
            int branches = splitCount;
            int source = index / branches;
            int setSize = Mathf.Max(1, (int)perSet);
            int set = source / setSize;
            int slot = source % setSize;
            float fanDegrees = 0f;
            if (basePellets <= 1 && slot > 0)
            {
                float side = Hash01(seed, 99991) < 0.5f ? -1f : 1f;
                fanDegrees = (slot + 1) / 2 * (slot % 2 == 1 ? side : -side) * fan;
            }
            float sideDegrees = set * 0.35f;
            float liftDegrees = set * 0.15f;
            float radius = Mathf.Sqrt(Hash01(seed, source * 2)) * Mathf.Tan(Mathf.Clamp(spread, 0f, 45f) * Mathf.Deg2Rad);
            float angle = Hash01(seed, source * 2 + 1) * Mathf.PI * 2f;
            float x = Mathf.Tan((fanDegrees + sideDegrees) * Mathf.Deg2Rad) + Mathf.Cos(angle) * radius;
            float y = Mathf.Tan(liftDegrees * Mathf.Deg2Rad) + Mathf.Sin(angle) * radius;
            Vector3 direction = (forward + right * x + up * y).normalized;
            if (branches <= 1) return direction;
            float offset = (index % branches - (branches - 1) * 0.5f) * splitDegrees;
            return Quaternion.AngleAxis(offset, up) * direction;
        }

        public static void Basis(Vector3 forward, out Vector3 right, out Vector3 up)
        {
            right = Vector3.Cross(Vector3.up, forward);
            if (right.sqrMagnitude < 0.0001f) right = Vector3.Cross(Vector3.forward, forward);
            right.Normalize();
            up = Vector3.Cross(forward, right);
        }

        public static float Hash01(int seed, int index)
        {
            unchecked
            {
                uint h = (uint)seed * 2654435761u ^ (uint)index * 2246822519u;
                h ^= h >> 15;
                h *= 2246822519u;
                h ^= h >> 13;
                h *= 3266489917u;
                h ^= h >> 16;
                return (h & 0xFFFFFFu) / 16777216f;
            }
        }
    }

    public partial class ProjectileSystem : NetworkBehaviour
    {
        struct Projectile
        {
            public ProjectileSpec spec;
            public Vector3 position;
            public Vector3 velocity;
            public Vector3 renderOffset;
            public float traveled;
            public float age;
            public float damage;
            public float turnDistance;
            public float nextSearch;
            public int pierceLeft;
            public int ricochetLeft;
            public int bouncesLeft;
            public bool returning;
            public bool passedOwner;
            public bool curved;
            public bool whizzed;
            public bool alive;
            public Component lastTarget;
            public Component earlierTarget;
            public float lag;
            public Collider homingTarget;
            public Collider prey;
            public Transform ignoreRoot;
            public Tracer tracer;
            public PlasmaBolt bolt;
            public bool lead;
            public int simulated;
        }

        struct Affliction
        {
            public BossBase boss;
            public float dps;
            public float until;
            public float tick;
            public ulong ownerClientId;
        }

        struct Contact
        {
            public Collider collider;
            public Component target;
            public IDamageable damageable;
            public DamageTargetKind kind;
            public StructurePiece piece;
            public Vector3 point;
            public Vector3 normal;
            public Vector3 direction;
        }

        const int enemyShotMask = Layers.shootMask & ~(Layers.enemyMask | Layers.bossMask);
        const float instantSegment = 40f;
        const int targetMask = Layers.enemyMask | Layers.bossMask | Layers.playerMask;

        public CombatLibrary library;
        public float gravityAcceleration = 9.81f;
        public float maxStepLength = 6f;
        public float curveStepLength = 1.25f;
        public float maxLifetime = 7f;
        public float pierceFalloff = 0.8f;
        public float ricochetRange = 16f;
        public float ricochetFalloff = 0.75f;
        public float bounceKeep = 0.82f;
        public float boomerangTurnDistance = 36f;
        public float boomerangTurnRate = 620f;
        public float homingTurnRate = 150f;
        public float homingCone = 21f;
        public float homingInterval = 0.05f;
        public float chainRange = 9f;
        public float chainFalloff = 0.45f;
        public float bossPoisonSeconds = 4f;
        public float poisonTickInterval = 0.5f;
        public int maxAfflictions = 16;
        public float explosiveStructureShare = 0.3f;
        public float renderBlendDistance = 7f;
        public float trailSeconds = 0.042f;
        public float minTrail = 3f;
        public float maxTrail = 36f;
        public float curvedTrailMultiplier = 2.2f;
        public float whizDistance = 3.5f;
        public float crackDistance = 6f;
        public float supersonicSpeed = 340f;
        public float effectInterval = 0.045f;
        public int maxProjectiles = 512;
        public float beamLifetime = 0.24f;
        public float beamEmphasis = 1.25f;
        public float maxRewind = 0.4f;
        public bool rewindEnabled = true;
        public Color chainColor = new Color(0.55f, 0.85f, 1f, 1f);

        readonly List<Projectile> serverProjectiles = new List<Projectile>(128);
        readonly List<Projectile> visualProjectiles = new List<Projectile>(128);
        readonly List<Affliction> afflictions = new List<Affliction>(16);
        readonly RaycastHit[] hits = new RaycastHit[24];
        readonly Collider[] nearby = new Collider[96];
        readonly Component[] chained = new Component[8];
        readonly HitRewind rewind = new HitRewind();
        float nextRicochetSound;
        float nextImpactSound;
        float nextExplosionSound;
        float nextWhizSound;
        Vector3 lastImpactPoint;
        float lastGenericFire = -10f;
        Vector3 lastGenericOrigin;

        public int activeServer => serverProjectiles.Count;
        public int activeVisual => visualProjectiles.Count;

        public override void OnNetworkSpawn()
        {
            Game.projectiles = this;
            DamageSystem.ResetSession();
        }

        public override void OnNetworkDespawn()
        {
            Release();
        }

        public override void OnDestroy()
        {
            Release();
            base.OnDestroy();
        }

        void Release()
        {
            if (Game.projectiles == this) Game.projectiles = null;
            serverProjectiles.Clear();
            afflictions.Clear();
            rewind.Clear();
            ReleaseSpecial();
            for (int i = 0; i < visualProjectiles.Count; i++)
            {
                Tracer tracer = visualProjectiles[i].tracer;
                if (tracer != null) Pools.Despawn(tracer.gameObject);
                PlasmaBolt bolt = visualProjectiles[i].bolt;
                if (bolt != null) Pools.Despawn(bolt.gameObject);
            }
            visualProjectiles.Clear();
        }

        CombatLibrary Library() => CombatLibrary.Resolve(library);

        public void SpawnServer(ProjectileSpec spec, float lag = 0f)
        {
            if (!IsServer || !IsValid(spec)) return;
            if (spec.hitscan)
            {
                Projectile instant = Create(spec, spec.origin, false);
                ResolveInstant(ref instant, true);
                if (spec.attackerKind == AttackerKind.Player) Reputation.ReportShot(spec.ownerClientId, spec.origin, instant.position);
                return;
            }
            if (serverProjectiles.Count >= maxProjectiles) return;
            Projectile projectile = Create(spec, spec.origin, false);
            projectile.lag = lag;
            serverProjectiles.Add(projectile);
        }

        public void BeginRewind(double shotTime, Transform shooter)
        {
            if (!IsServer || !rewindEnabled || NetworkManager == null) return;
            double now = NetworkManager.ServerTime.Time;
            rewind.Rewind(System.Math.Clamp(shotTime, now - maxRewind, now), shooter, NetworkManager.ServerTime.FixedDeltaTimeAsDouble);
        }

        public void EndRewind() => rewind.Restore();

        void ResolveInstant(ref Projectile projectile, bool server)
        {
            if (projectile.spec.heavy == railShot)
            {
                ResolveRail(ref projectile, server);
                return;
            }
            float range = projectile.spec.range;
            Vector3 direction = projectile.velocity.normalized;
            for (int i = 0; i < 64 && projectile.alive; i++)
            {
                float length = Mathf.Min(instantSegment, range - projectile.traveled);
                if (length <= 0.01f) break;
                bool wet = CrossesWater(projectile.position, projectile.position + direction * length, out Vector3 surface);
                if (wet) length = Vector3.Distance(projectile.position, surface);
                Vector3 before = projectile.position;
                float covered = projectile.traveled;
                bool stopped = Cast(ref projectile, direction, length, server);
                if (!server) WaterTouch.Strike(before, before + direction * (stopped ? Mathf.Clamp(projectile.traveled - covered, 0f, length) : length));
                if (stopped) continue;
                Vector3 next = projectile.position + direction * length;
                if (wet)
                {
                    if (!server) Splash(surface);
                    projectile.position = surface;
                    projectile.damage *= WaterRules.bulletKeep;
                    if (!Cast(ref projectile, direction, WaterRules.bulletReach, server)) projectile.position = surface + direction * (WaterRules.bulletReach * 0.4f);
                    break;
                }
                projectile.position = next;
                projectile.traveled += length;
            }
            projectile.alive = false;
        }

        void ShowInstant(ProjectileSpec spec, Vector3 renderOrigin, float strength)
        {
            DamageSystem.SyncPhysics();
            Projectile projectile = Create(spec, spec.origin, false);
            projectile.lead = strength >= 1f;
            ResolveInstant(ref projectile, false);
            if (spec.heavy == railShot)
            {
                ShowRail(spec, renderOrigin, projectile.position);
                if (!projectile.whizzed) CrackAlong(spec.origin, projectile.position);
                return;
            }
            if (IsBow(spec)) return;
            CombatLibrary lib = Library();
            if (OverCrystal.IsLit(spec.extra))
            {
                CrystalBeam(spec, lib, renderOrigin, projectile.position, strength);
                TrailSegment(spec, renderOrigin, projectile.position, strength >= 1f);
                if (!projectile.whizzed) CrackAlong(spec.origin, projectile.position);
                return;
            }
            Tracer beam = lib != null && lib.tracer != null ? Pools.Spawn(lib.tracer, renderOrigin, Quaternion.identity) : null;
            if (beam != null) beam.Beam(renderOrigin, projectile.position, spec.tracerColor, Thickness(spec) * beamEmphasis, strength, beamLifetime);
            TrailSegment(spec, renderOrigin, projectile.position, strength >= 1f);
            if (!projectile.whizzed) CrackAlong(spec.origin, projectile.position);
        }

        void CrackAlong(Vector3 from, Vector3 to)
        {
            PlayerAgent local = Game.localPlayer;
            Vector3 line = to - from;
            float length = line.magnitude;
            if (local == null || length < 1f || Time.time < nextWhizSound) return;
            Vector3 heading = line / length;
            Vector3 eye = local.eyePosition;
            Vector3 closest = from + heading * Mathf.Clamp(Vector3.Dot(eye - from, heading), 0f, length);
            float distance = Vector3.Distance(eye, closest);
            if (distance > crackDistance) return;
            nextWhizSound = Time.time + 0.06f;
            Sfx.PlayAt(SfxId.BulletCrack, closest, Mathf.Lerp(0.45f, 1f, 1f - distance / crackDistance), Random.Range(0.92f, 1.1f));
        }

        public void SpawnVisual(ProjectileSpec spec)
        {
            SpawnVisual(spec, spec.origin);
        }

        public void SpawnVisual(ProjectileSpec spec, Vector3 renderOrigin)
        {
            SpawnVisual(spec, renderOrigin, 1f, true);
        }

        void SpawnVisual(ProjectileSpec spec, Vector3 renderOrigin, float strength, bool flare)
        {
            if (!CombatLibrary.canRender || !IsValid(spec)) return;
            if (spec.hitscan)
            {
                ShowInstant(spec, renderOrigin, strength);
                return;
            }
            if (visualProjectiles.Count >= maxProjectiles) return;
            visualProjectiles.Add(Create(spec, renderOrigin, true, strength, flare));
        }

        public void SpawnVisualPattern(ProjectileSpec spec, ShotPattern pattern, Vector3 renderOrigin)
        {
            if (!CombatLibrary.canRender) return;
            float speed = spec.velocity.magnitude;
            if (speed < 0.01f) return;
            Vector3 forward = spec.velocity / speed;
            int count = pattern.count;
            for (int i = 0; i < count; i++)
            {
                ProjectileSpec pellet = spec;
                pellet.velocity = pattern.Direction(forward, i) * speed;
                pellet.seed = spec.seed || pattern.IsSeed(i);
                bool lead = count <= 2 || i % 3 == 0;
                SpawnVisual(pellet, renderOrigin, lead ? 1f : 0.38f, lead);
            }
        }

        public void BroadcastShot(ProjectileSpec spec, ulong excludeClientId)
        {
            BroadcastPattern(spec, ShotPattern.single, excludeClientId);
        }

        public void BroadcastPattern(ProjectileSpec spec, ShotPattern pattern, ulong excludeClientId)
        {
            if (!IsServer || !IsSpawned) return;
            if (Game.enemies != null) Game.enemies.ReportShot(spec.origin, spec.attackerKind, spec.ownerClientId, Loudness(spec), Flashes(spec));
            ShotFxRpc(spec, pattern, RpcTarget.Not(excludeClientId, RpcTargetUse.Temp));
        }

        public void BroadcastExplosion(Vector3 position, float radius)
        {
            if (!IsServer || !IsSpawned) return;
            if (Game.enemies != null) Game.enemies.ReportShot(position + Vector3.up * 0.6f, AttackerKind.World, DamageInfo.noClient);
            ExplosionFxRpc(position, radius);
        }

        public void BroadcastImpact(Vector3 position, Vector3 normal)
        {
            if (!IsServer || !IsSpawned) return;
            ImpactFxRpc(position, normal);
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void ShotFxRpc(ProjectileSpec spec, ShotPattern pattern, RpcParams rpcParams)
        {
            PlayShotFx(spec, pattern);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ExplosionFxRpc(Vector3 position, float radius)
        {
            PlayExplosion(position, Mathf.Abs(radius), true, radius < 0f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void ImpactFxRpc(Vector3 position, Vector3 normal)
        {
            CombatLibrary lib = Library();
            if (lib != null) SpawnEffect(lib.impactDirt, position, normal, 1f);
        }

        void PlayShotFx(ProjectileSpec spec, ShotPattern pattern)
        {
            if (!CombatLibrary.canRender) return;
            Vector3 renderOrigin = spec.origin;
            PlayerAgent shooter = spec.attackerKind == AttackerKind.Player ? Game.FindPlayer(spec.ownerClientId) : null;
            DefenseDevice device = spec.attackerKind == AttackerKind.World ? Defenses.Find(spec.ownerClientId) : null;
            if (device != null) renderOrigin = device.ShowShot(spec);
            else if (shooter != null && shooter.weapon != null)
            {
                if (shooter.weapon.TryGetWorldMuzzle(out Vector3 muzzle) && (muzzle - spec.origin).sqrMagnitude < 9f) renderOrigin = muzzle;
                shooter.weapon.PlayRemoteFire(spec, renderOrigin);
            }
            else
            {
                PlayGenericFire(spec);
            }
            SpawnVisualPattern(spec, pattern, renderOrigin);
        }

        void PlayGenericFire(ProjectileSpec spec)
        {
            float time = Time.time;
            if (time - lastGenericFire < 0.03f && (spec.origin - lastGenericOrigin).sqrMagnitude < 1f) return;
            lastGenericFire = time;
            lastGenericOrigin = spec.origin;
            Vector3 forward = spec.velocity.sqrMagnitude > 0.0001f ? spec.velocity.normalized : Vector3.forward;
            WeaponDefinition weapon = WeaponOf(spec);
            int emitter = GunAudio.EmitterOfObject(spec.ownerClientId);
            GameObject flash = ShotFx.FlashPrefab(weapon, false);
            float scale = weapon != null ? WeaponController.FlashScale(weapon) : 1.25f;
            if (flash != null && scale > 0f) Vfx.Spawn(flash, spec.origin, Quaternion.LookRotation(forward) * Quaternion.Euler(0f, 0f, ShotFx.FlashRoll(weapon)), scale);
            if (weapon != null) GunAudio.Remote(weapon, spec.origin, emitter);
            else GunAudio.Shot(GunVoice.Lmg, spec.origin, 0.8f, emitter, 1.2f);
        }

        public void PlayExplosion(Vector3 position, float radius, bool large, bool heavy = false)
        {
            if (!CombatLibrary.canRender) return;
            Explosions.Show(position, radius, large, heavy);
            float time = Time.time;
            if (large || time >= nextExplosionSound)
            {
                nextExplosionSound = time + effectInterval;
                GunAudio.Blast(position, radius, large);
            }
            LocalReaction(position, radius, large, heavy);
        }

        void LocalReaction(Vector3 position, float radius, bool large, bool heavy)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || !local.isAlive) return;
            Vector3 chest = local.transform.position + Vector3.up;
            Vector3 offset = chest - position;
            float distance = offset.magnitude;
            float reach = radius * (heavy ? 9f : large ? 5f : 2.5f) + 4f;
            if (distance > reach) return;
            float proximity = 1f - distance / reach;
            if (local.cameraRig != null) local.cameraRig.AddShake((heavy ? 1.1f : large ? 0.95f : 0.25f) * proximity * Mathf.Lerp(0.55f, 1f, proximity));
            float blast = radius * 1.4f;
            if (!large || local.motor == null || distance > blast) return;
            if (Physics.Linecast(position, chest, DamageSystem.coverMask, QueryTriggerInteraction.Ignore)) return;
            Vector3 away = distance > 0.01f ? offset / distance : Vector3.up;
            float push = Mathf.Lerp(3f, 12f, 1f - distance / blast);
            local.motor.AddImpulse((away + Vector3.up * 0.6f).normalized * push);
        }

        static bool IsValid(ProjectileSpec spec)
        {
            float speed = spec.velocity.sqrMagnitude;
            if (float.IsNaN(speed) || float.IsInfinity(speed) || speed < 1f) return false;
            if (float.IsNaN(spec.origin.x) || float.IsNaN(spec.origin.y) || float.IsNaN(spec.origin.z)) return false;
            return spec.range > 0f;
        }

        Projectile Create(ProjectileSpec spec, Vector3 renderOrigin, bool visual) => Create(spec, renderOrigin, visual, 1f, true);

        Projectile Create(ProjectileSpec spec, Vector3 renderOrigin, bool visual, float strength, bool flare)
        {
            var projectile = new Projectile { spec = spec, position = spec.origin, velocity = spec.velocity, damage = spec.damage, alive = true };
            projectile.pierceLeft = spec.pierce;
            projectile.ricochetLeft = spec.ricochet;
            projectile.bouncesLeft = spec.bounces;
            projectile.curved = spec.homingStrength > 0f || spec.boomerang > 0;
            projectile.turnDistance = spec.boomerang > 0 ? Mathf.Clamp(spec.range * 0.5f, 6f, boomerangTurnDistance) : 0f;
            projectile.ignoreRoot = ShooterRoot(spec);
            projectile.whizzed = spec.attackerKind == AttackerKind.Player && spec.ownerClientId == Game.localClientId;
            if (spec.magic > 0) Enchant(ref projectile);
            if (!visual) return projectile;
            projectile.renderOffset = renderOrigin - spec.origin;
            if (projectile.renderOffset.sqrMagnitude > 16f) projectile.renderOffset = Vector3.zero;
            projectile.lead = strength >= 1f;
            if (spec.magic > 0 && Conjure(ref projectile, flare)) return projectile;
            if (spec.plasma > 0 || spec.heavy == rocketShot)
            {
                projectile.bolt = spec.heavy == rocketShot ? SpawnRocket(spec, spec.origin + projectile.renderOffset) : SpawnPlasma(spec, spec.origin + projectile.renderOffset);
                return projectile;
            }
            CombatLibrary lib = Library();
            if (lib == null || lib.tracer == null) return projectile;
            Vector3 start = spec.origin + projectile.renderOffset;
            projectile.tracer = Pools.Spawn(lib.tracer, start, Quaternion.identity);
            if (projectile.tracer == null) return projectile;
            TracerStyle(spec, ref strength, ref flare);
            projectile.tracer.Begin(start, spec.tracerColor, TrailLength(spec, projectile.curved), Thickness(spec), strength, flare);
            if (projectile.whizzed && spec.attackerKind == AttackerKind.Player) projectile.tracer.Emphasize(1.3f);
            return projectile;
        }

        float TrailLength(ProjectileSpec spec, bool curved)
        {
            float length = Mathf.Clamp(spec.velocity.magnitude * trailSeconds, minTrail, maxTrail);
            if (curved || spec.bounces > 0 || spec.ricochet > 0) length *= curvedTrailMultiplier;
            return length;
        }

        static float Thickness(ProjectileSpec spec) => Mathf.Clamp(0.75f + spec.damage / 90f, 0.75f, 1.9f);

        static void TracerStyle(ProjectileSpec spec, ref float strength, ref bool flare)
        {
            ItemDefinition item = Game.items != null ? Game.items.Get(spec.weaponItem) : null;
            WeaponDefinition weapon = item != null ? item.weapon : null;
            if (weapon == null) return;
            if (weapon.weaponClass == WeaponClass.Bow)
            {
                strength *= 0.3f;
                flare = false;
                return;
            }
            if (weapon.weaponClass == WeaponClass.Shotgun && spec.attackerKind == AttackerKind.Enemy) strength *= 0.6f;
        }

        static Transform ShooterRoot(ProjectileSpec spec)
        {
            if (spec.attackerKind == AttackerKind.Player) return ShooterRoot(spec.ownerClientId);
            DefenseDevice device = spec.attackerKind == AttackerKind.World ? Defenses.Find(spec.ownerClientId) : null;
            return device != null ? device.transform : null;
        }

        static Transform ShooterRoot(ulong clientId)
        {
            PlayerAgent player = Game.FindPlayer(clientId);
            return player != null ? player.transform : null;
        }

        Vector3 RenderPosition(Projectile projectile)
        {
            float blend = Mathf.Clamp01(1f - projectile.traveled / Mathf.Max(0.1f, renderBlendDistance));
            return projectile.position + projectile.renderOffset * blend;
        }

        void Update()
        {
            if (IsServer && Game.players.Count > 1 && NetworkManager != null) rewind.Record(NetworkManager.ServerTime.Time);
            if (afflictions.Count > 0) TickAfflictions(Mathf.Min(Time.deltaTime, 0.1f));
            TickSpecial();
            TickMagic();
            if (serverProjectiles.Count == 0 && visualProjectiles.Count == 0) return;
            float dt = Mathf.Min(Time.deltaTime, 0.1f);
            if (dt <= 0f) return;
            DamageSystem.SyncPhysics();
            if (serverProjectiles.Count > 0) SimulateServer(dt);
            Simulate(visualProjectiles, dt, false, 0f, 0);
        }

        void SimulateServer(float dt)
        {
            Simulate(serverProjectiles, dt, true, 0f, 0);
            if (NetworkManager == null) return;
            double now = NetworkManager.ServerTime.Time;
            for (int guard = 0; guard < 16; guard++)
            {
                float lag = 0f;
                ulong shooter = 0;
                for (int i = 0; i < serverProjectiles.Count && lag <= 0f; i++)
                {
                    Projectile candidate = serverProjectiles[i];
                    if (candidate.lag <= 0f || candidate.simulated == Time.frameCount) continue;
                    lag = candidate.lag;
                    shooter = candidate.spec.ownerClientId;
                }
                if (lag <= 0f) return;
                BeginRewind(now - lag, ShooterRoot(shooter));
                Simulate(serverProjectiles, dt, true, lag, shooter);
                EndRewind();
            }
        }

        void Simulate(List<Projectile> list, float dt, bool server, float lag, ulong shooter)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (i >= list.Count) continue;
                Projectile projectile = list[i];
                if (server && (lag > 0f ? projectile.lag <= 0f || projectile.spec.ownerClientId != shooter || projectile.simulated == Time.frameCount : projectile.lag > 0f)) continue;
                projectile.simulated = Time.frameCount;
                Advance(ref projectile, dt, server);
                if (i >= list.Count) continue;
                if (projectile.alive)
                {
                    list[i] = projectile;
                    continue;
                }
                if (projectile.tracer != null) projectile.tracer.End(RenderPosition(projectile));
                if (projectile.bolt != null) projectile.bolt.End();
                int last = list.Count - 1;
                list[i] = list[last];
                list.RemoveAt(last);
            }
        }

        void Advance(ref Projectile projectile, float dt, bool server)
        {
            projectile.age += dt;
            if (projectile.age > maxLifetime)
            {
                Expire(ref projectile, server);
                return;
            }
            float limit = projectile.curved ? curveStepLength : maxStepLength;
            int steps = Mathf.Clamp(Mathf.CeilToInt(projectile.velocity.magnitude * dt / limit), 1, 16);
            float step = dt / steps;
            Vector3 before = server ? projectile.position : RenderPosition(projectile);
            for (int s = 0; s < steps && projectile.alive; s++) Step(ref projectile, step, server);
            if (server)
            {
                if (projectile.spec.attackerKind == AttackerKind.Player) Reputation.ReportShot(projectile.spec.ownerClientId, before, projectile.position);
                return;
            }
            Vector3 after = RenderPosition(projectile);
            TrailSegment(projectile.spec, before, after, projectile.lead);
            if (!projectile.alive) return;
            if (projectile.tracer != null) projectile.tracer.Advance(after);
            if (projectile.bolt != null) projectile.bolt.Follow(after, projectile.velocity);
            if (!projectile.whizzed) CheckWhiz(ref projectile);
        }

        void Step(ref Projectile projectile, float dt, bool server)
        {
            Steer(ref projectile, dt);
            Vector3 delta = projectile.velocity * dt;
            if (!projectile.returning)
            {
                float pull = gravityAcceleration * projectile.spec.gravity * dt;
                projectile.velocity.y -= pull;
                delta.y -= pull * dt * 0.5f;
            }
            float length = delta.magnitude;
            if (length < 0.00001f) return;
            Vector3 direction = delta / length;
            bool wet = CrossesWater(projectile.position, projectile.position + delta, out Vector3 surface);
            if (wet) length = Vector3.Distance(projectile.position, surface);
            Vector3 before = projectile.position;
            float covered = projectile.traveled;
            bool stopped = Cast(ref projectile, direction, length, server);
            if (!server) WaterTouch.Strike(before, before + direction * (stopped ? Mathf.Clamp(projectile.traveled - covered, 0f, length) : length));
            if (stopped)
            {
                if (!server && projectile.alive && projectile.tracer != null) projectile.tracer.Corner(RenderPosition(projectile));
                return;
            }
            Vector3 next = projectile.position + delta;
            if (wet)
            {
                if (!server) Splash(surface);
                projectile.position = surface + direction * 0.05f;
                projectile.alive = projectile.spec.boomerang == 0;
                projectile.velocity *= WaterRules.bulletSlow;
                projectile.damage *= WaterRules.bulletKeep;
                projectile.traveled = Mathf.Max(projectile.traveled, projectile.spec.range - WaterRules.bulletReach);
                projectile.whizzed = true;
                return;
            }
            projectile.position = next;
            projectile.traveled += length;
            if (!server && projectile.curved && projectile.tracer != null) projectile.tracer.Advance(RenderPosition(projectile));
            if (projectile.spec.boomerang > 0 && !projectile.returning && projectile.traveled >= projectile.turnDistance) projectile.returning = true;
            float limit = projectile.spec.boomerang > 0 ? projectile.turnDistance * 2.8f + 10f : projectile.spec.range;
            if (projectile.traveled >= limit) Expire(ref projectile, server);
        }

        void Steer(ref Projectile projectile, float dt)
        {
            if (projectile.spec.magic == lumeShot)
            {
                Bend(ref projectile, dt);
                return;
            }
            if (projectile.returning)
            {
                if (projectile.passedOwner || projectile.ignoreRoot == null) return;
                Vector3 to = projectile.ignoreRoot.position + Vector3.up * 1.2f - projectile.position;
                float distance = to.magnitude;
                if (distance < 2f || (distance < 8f && Vector3.Dot(projectile.velocity, to) < 0f))
                {
                    projectile.passedOwner = true;
                    return;
                }
                projectile.velocity = Vector3.RotateTowards(projectile.velocity, to / distance * projectile.velocity.magnitude, boomerangTurnRate * Mathf.Deg2Rad * dt, 0f);
                return;
            }
            if (projectile.spec.homingStrength <= 0f || projectile.spec.homingRange <= 0f) return;
            if (projectile.age >= projectile.nextSearch)
            {
                projectile.nextSearch = projectile.age + homingInterval;
                projectile.homingTarget = FindTarget(projectile, projectile.position, projectile.spec.homingRange, homingCone, projectile.lastTarget);
            }
            Collider target = projectile.homingTarget;
            if (target == null || !target.enabled) return;
            Vector3 aim = target.bounds.center - projectile.position;
            if (aim.sqrMagnitude < 0.0001f) return;
            float turn = homingTurnRate * projectile.spec.homingStrength * Mathf.Deg2Rad * dt;
            projectile.velocity = Vector3.RotateTowards(projectile.velocity, aim.normalized * projectile.velocity.magnitude, turn, 0f);
        }

        Collider FindTarget(in Projectile projectile, Vector3 position, float range, float cone, Component exclude)
        {
            ProjectileSpec spec = projectile.spec;
            Transform ignoreRoot = projectile.ignoreRoot;
            Vector3 velocity = projectile.velocity;
            if (spec.attackerKind != AttackerKind.Player || range <= 0f) return null;
            int count = Physics.OverlapSphereNonAlloc(position, range, nearby, targetMask, QueryTriggerInteraction.Ignore);
            Vector3 forward = velocity.sqrMagnitude > 0.0001f ? velocity.normalized : Vector3.forward;
            float minDot = cone >= 180f ? -2f : Mathf.Cos(cone * Mathf.Deg2Rad);
            PlayerAgent shooter = Game.FindPlayer(spec.ownerClientId);
            Collider best = null;
            float bestScore = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                Collider candidate = nearby[i];
                if (candidate == null || !candidate.enabled) continue;
                if (ignoreRoot != null && candidate.transform.IsChildOf(ignoreRoot)) continue;
                Vector3 to = candidate.bounds.center - position;
                float distance = to.magnitude;
                if (distance < 0.05f) continue;
                float dot = Vector3.Dot(forward, to / distance);
                if (dot < minDot) continue;
                float score = distance * (2f - dot);
                if (score >= bestScore || !IsTarget(candidate, spec, shooter, exclude)) continue;
                bestScore = score;
                best = candidate;
            }
            return best;
        }

        static bool IsTarget(Collider candidate, ProjectileSpec spec, PlayerAgent shooter, Component exclude)
        {
            IDamageable damageable = candidate.GetComponentInParent<IDamageable>();
            Component component = damageable as Component;
            if (component == null || !damageable.isAlive) return false;
            if (exclude != null && component == exclude) return false;
            if (component is WorldDoor || component.GetComponentInParent<StructurePiece>() != null) return false;
            PlayerAgent victim = component.GetComponentInParent<PlayerAgent>();
            if (victim == null) return !Enemy.IsBystander(component);
            if (victim.OwnerClientId == spec.ownerClientId) return false;
            return DamageSystem.PlayersHostile(shooter, victim);
        }

        bool Cast(ref Projectile projectile, Vector3 direction, float length, bool server)
        {
            int mask = projectile.spec.attackerKind == AttackerKind.Enemy && !Enemy.ShootsCreatures(projectile.spec.ownerClientId) ? enemyShotMask : Layers.shootMask;
            int count = Physics.RaycastNonAlloc(projectile.position, direction, hits, length, mask, QueryTriggerInteraction.Ignore);
            if (count > 0) SortHits(count);
            if (projectile.spec.girth > 0f && Sweep(ref projectile, direction, length, count, server)) return true;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = hits[i];
                Collider collider = hit.collider;
                if (collider == null) continue;
                if (projectile.ignoreRoot != null && (collider.transform.IsChildOf(projectile.ignoreRoot) || Vehicle.Carries(collider, projectile.ignoreRoot))) continue;
                if (Enemy.IsOuterFrame(hits, i, count)) continue;
                bool inside = hit.distance <= 0f;
                var contact = new Contact { collider = collider, point = inside ? projectile.position : hit.point, normal = inside ? -direction : hit.normal, direction = direction };
                contact.damageable = collider.GetComponentInParent<IDamageable>();
                contact.target = contact.damageable as Component;
                if (contact.target != null)
                {
                    contact.kind = DamageSystem.Classify(contact.target, out contact.piece);
                    if (contact.kind != DamageTargetKind.Structure && contact.kind != DamageTargetKind.Vehicle)
                    {
                        if (contact.target == projectile.lastTarget || contact.target == projectile.earlierTarget || !contact.damageable.isAlive) continue;
                        if (projectile.spec.attackerKind == AttackerKind.World && Defenses.PassesThrough(projectile.spec.ownerClientId, contact.target, contact.kind)) continue;
                        projectile.traveled += hit.distance;
                        HitCreature(ref projectile, contact, server);
                        return true;
                    }
                }
                else
                {
                    contact.damageable = null;
                }
                projectile.traveled += hit.distance;
                HitSurface(ref projectile, contact, server);
                return true;
            }
            return false;
        }

        void HitCreature(ref Projectile projectile, Contact contact, bool server)
        {
            if (projectile.spec.magic == voidShot)
            {
                Swallow(ref projectile, contact.point - contact.direction * 0.4f, server);
                return;
            }
            Component target = contact.target;
            Vector3 point = contact.point;
            Vector3 direction = contact.direction;
            projectile.earlierTarget = projectile.spec.girth > 0f || projectile.pierceLeft > 0 ? projectile.lastTarget : null;
            projectile.lastTarget = target;
            bool headshot = DamageSystem.IsHeadshot(target, point);
            float falloff = Falloff(projectile.spec, projectile.traveled);
            float amount = projectile.damage * falloff * (headshot ? Mathf.Max(1f, projectile.spec.headshotMultiplier) : 1f);
            PlayerAgent shooter = projectile.spec.attackerKind == AttackerKind.Player ? Game.FindPlayer(projectile.spec.ownerClientId) : null;
            bool blocked = DamageSystem.IsImmune(target, shooter);
            if (server)
            {
                DamageInfo info = new DamageInfo(amount, point, direction, DamageSource.Bullet, headshot).WithAttacker(projectile.spec.attackerKind, projectile.spec.ownerClientId, projectile.spec.weaponItem);
                info.piercing = projectile.spec.piercesArmor;
                bool landed = DamageSystem.Apply(contact.damageable, info, projectile.spec.lifeOnHit);
                blocked |= !landed && contact.kind == DamageTargetKind.Creature;
                if (landed)
                {
                    ApplyStatuses(target, projectile.spec);
                    ApplySpecial(target, point, projectile.damage * falloff, projectile.spec);
                    ReleaseJelly(target, point, amount, projectile.spec);
                }
            }
            else
            {
                ShotFx.Impact(ShotFx.CreatureOf(target), point, -direction, projectile.damage, null, ImpactSoundReady(point));
                CombatLibrary lib = Library();
                if (lib != null && projectile.spec.slowPercent > 0f) SpawnEffect(lib.impactGoo, point, -direction, 1f);
                SpecialImpact(projectile.spec, point, -direction, projectile.lead);
                if (projectile.spec.heavy == railShot) RailBody(point, -direction);
            }
            if (projectile.spec.explosionRadius > 0f) Burst(projectile, point, server);
            if (projectile.spec.chain > 0 && !blocked) Chain(projectile.spec, target, point, amount, server);
            if (projectile.pierceLeft > 0)
            {
                projectile.pierceLeft--;
                if (projectile.spec.heavy != railShot && projectile.spec.heavy != (byte)WeaponAction.Beam) projectile.damage *= pierceFalloff;
                projectile.position = point + direction * 0.05f;
                return;
            }
            if (projectile.ricochetLeft > 0 && Ricochet(ref projectile, point, target, server)) return;
            if (!server) StickBolt(projectile.spec, contact.collider, target, point, direction);
            else if (projectile.spec.magic == quarrelShot) LightFuse(projectile.spec, contact.collider, point);
            projectile.position = point;
            projectile.alive = false;
        }

        void HitSurface(ref Projectile projectile, Contact contact, bool server)
        {
            if (projectile.spec.magic == voidShot)
            {
                Swallow(ref projectile, contact.point + contact.normal * 1.1f, server);
                return;
            }
            StructurePiece piece = contact.piece;
            Vector3 point = contact.point;
            Vector3 normal = contact.normal;
            Vector3 direction = contact.direction;
            if (server && contact.damageable != null)
            {
                float amount = projectile.damage * Falloff(projectile.spec, projectile.traveled) * (contact.kind == DamageTargetKind.Structure ? projectile.spec.structurePart : 1f) * (piece != null ? projectile.spec.structureMultiplier : 1f);
                DamageInfo info = new DamageInfo(amount, point, direction, DamageSource.Bullet).WithAttacker(projectile.spec.attackerKind, projectile.spec.ownerClientId, projectile.spec.weaponItem);
                bool landed = DamageSystem.Apply(contact.damageable, info);
                if (landed && projectile.spec.burnDps > 0f && !projectile.spec.isSurplus && piece != null && piece.tier == BuildTier.Wood) Ignite(piece, projectile.spec);
            }
            if (server && projectile.spec.burnDps > 0f && contact.damageable == null) IgniteFoliage(contact.collider, point, projectile.spec);
            if (!server)
            {
                if (projectile.spec.plasma == 0 && projectile.spec.heavy != rocketShot && projectile.spec.magic != lumeShot && projectile.spec.magic != shardShot) SurfaceEffect(contact.collider, piece, point, normal, projectile.spec);
                SpecialImpact(projectile.spec, point, normal, projectile.lead);
            }
            if (projectile.bouncesLeft > 0)
            {
                projectile.bouncesLeft--;
                projectile.velocity = Vector3.Reflect(projectile.velocity, normal) * bounceKeep;
                projectile.position = point + normal * 0.03f;
                projectile.lastTarget = null;
                if (!server) Rebound(projectile, point, normal);
                return;
            }
            if (projectile.spec.explosionRadius > 0f) Burst(projectile, point + normal * 0.1f, server);
            if (projectile.spec.seed && IsTerrain(point, normal)) PlantSeed(point, server);
            if (!server) StickBolt(projectile.spec, contact.collider, null, point, direction);
            else if (projectile.spec.magic == quarrelShot) LightFuse(projectile.spec, contact.collider, point);
            projectile.position = point;
            projectile.alive = false;
        }

        void PlantSeed(Vector3 point, bool server)
        {
            if (server)
            {
                if (Game.resources != null) Game.resources.ServerPlantBush(point);
                return;
            }
            CombatLibrary lib = Library();
            if (lib != null) SpawnEffect(lib.seedSprout, point, Vector3.up, 1f);
        }

        void SurfaceEffect(Collider collider, StructurePiece piece, Vector3 point, Vector3 normal, ProjectileSpec spec)
        {
            CombatLibrary lib = Library();
            if (lib == null) return;
            ShotSurface surface = ShotFx.Classify(collider, piece, point);
            ShotFx.Impact(surface, point, normal, spec.damage, collider, ImpactSoundReady(point));
            if (spec.slowPercent > 0f) SpawnEffect(lib.impactGoo, point, normal, 0.8f);
        }

        bool ImpactSoundReady(Vector3 point)
        {
            float time = Time.time;
            if (time < nextImpactSound && (point - lastImpactPoint).sqrMagnitude < 9f) return false;
            nextImpactSound = time + 0.03f;
            lastImpactPoint = point;
            return true;
        }

        bool Ricochet(ref Projectile projectile, Vector3 from, Component exclude, bool server)
        {
            Collider next = FindTarget(projectile, from, ricochetRange, 180f, exclude);
            if (next == null) return false;
            Vector3 center = next.bounds.center;
            Vector3 to = center - from;
            if (to.sqrMagnitude < 0.01f) return false;
            if (Physics.Linecast(from, center, DamageSystem.coverMask, QueryTriggerInteraction.Ignore)) return false;
            float speed = Mathf.Max(projectile.velocity.magnitude, 80f);
            projectile.velocity = to.normalized * speed;
            projectile.position = from + projectile.velocity / speed * 0.05f;
            projectile.ricochetLeft--;
            projectile.damage *= ricochetFalloff;
            if (!server) PlayRicochet(from);
            return true;
        }

        void Burst(Projectile projectile, Vector3 point, bool server)
        {
            float radius = projectile.spec.explosionRadius;
            if (projectile.spec.heavy is rocketShot or shellShot)
            {
                if (server) ServerDetonate(projectile.spec, point);
                return;
            }
            if (!server)
            {
                PlayExplosion(point, radius, false);
                return;
            }
            float amount = projectile.spec.explosionDamage * Falloff(projectile.spec, projectile.traveled);
            if (amount <= 0f) return;
            DamageInfo template = new DamageInfo(0f, point, Vector3.up, DamageSource.Explosion).WithAttacker(projectile.spec.attackerKind, projectile.spec.ownerClientId, projectile.spec.weaponItem);
            bool rail = projectile.spec.heavy == railShot;
            DamageSystem.Explode(point, radius, amount, rail ? 0f : amount * explosiveStructureShare * projectile.spec.blastPart, template, false, rail);
        }

        void Chain(ProjectileSpec spec, Component first, Vector3 point, float amount, bool server)
        {
            int links = Mathf.Min(spec.chain, chained.Length - 1);
            int visited = 1;
            chained[0] = first;
            Vector3 from = point;
            float damage = amount;
            PlayerAgent shooter = Game.FindPlayer(spec.ownerClientId);
            CombatLibrary lib = server ? null : Library();
            for (int link = 0; link < links; link++)
            {
                int count = Physics.OverlapSphereNonAlloc(from, chainRange, nearby, Layers.enemyMask | Layers.bossMask, QueryTriggerInteraction.Ignore);
                Component best = null;
                IDamageable bestTarget = null;
                Vector3 bestCenter = from;
                float bestDistance = float.MaxValue;
                for (int i = 0; i < count; i++)
                {
                    Collider candidate = nearby[i];
                    if (candidate == null) continue;
                    Vector3 center = candidate.bounds.center;
                    float distance = (center - from).sqrMagnitude;
                    if (distance >= bestDistance || !IsTarget(candidate, spec, shooter, null) || DamageSystem.IsImmune(candidate, shooter)) continue;
                    IDamageable damageable = candidate.GetComponentInParent<IDamageable>();
                    Component component = damageable as Component;
                    if (component == null || Contains(component, visited)) continue;
                    bestDistance = distance;
                    best = component;
                    bestTarget = damageable;
                    bestCenter = center;
                }
                if (best == null) break;
                chained[visited++] = best;
                damage *= chainFalloff;
                if (server)
                {
                    Vector3 direction = (bestCenter - from).normalized;
                    DamageInfo info = new DamageInfo(damage, bestCenter, direction, DamageSource.Bullet).WithAttacker(spec.attackerKind, spec.ownerClientId, spec.weaponItem);
                    DamageSystem.Apply(bestTarget, info, spec.lifeOnHit);
                }
                else if (lib != null && lib.tracer != null)
                {
                    Tracer zap = Pools.Spawn(lib.tracer, from, Quaternion.identity);
                    if (zap != null) zap.Show(from, bestCenter, chainColor);
                    SpawnEffect(lib.sparks, bestCenter, from - bestCenter, 0.8f);
                }
                from = bestCenter;
            }
            for (int i = 0; i < chained.Length; i++) chained[i] = null;
        }

        bool Contains(Component component, int visited)
        {
            for (int i = 0; i < visited; i++)
            {
                if (chained[i] == component) return true;
            }
            return false;
        }

        void ApplyStatuses(Component target, ProjectileSpec spec)
        {
            if (spec.slowPercent <= 0f && spec.poisonDps <= 0f && spec.frostPercent <= 0f) return;
            Enemy enemy = target.GetComponentInParent<Enemy>();
            if (enemy == null)
            {
                if (spec.poisonDps > 0f && spec.attackerKind == AttackerKind.Player) PoisonBoss(target, spec);
                return;
            }
            if (!enemy.isAlive) return;
            if (spec.slowPercent > 0f) enemy.ApplySlow(spec.slowPercent, 2.5f);
            if (spec.poisonDps > 0f) enemy.ApplyPoison(spec.poisonDps, 4f);
            if (spec.frostPercent > 0f) enemy.ApplyFrost(spec.frostPercent, 3f);
        }

        void PoisonBoss(Component target, ProjectileSpec spec)
        {
            BossBase boss = target as BossBase;
            if (boss == null) boss = target.GetComponentInParent<BossBase>();
            if (boss == null || !boss.isAlive) return;
            float until = Time.time + bossPoisonSeconds;
            for (int i = 0; i < afflictions.Count; i++)
            {
                Affliction existing = afflictions[i];
                if (existing.boss != boss) continue;
                existing.dps = Mathf.Max(existing.until > Time.time ? existing.dps : 0f, spec.poisonDps);
                existing.until = until;
                existing.ownerClientId = spec.ownerClientId;
                afflictions[i] = existing;
                return;
            }
            if (afflictions.Count >= maxAfflictions) return;
            afflictions.Add(new Affliction { boss = boss, dps = spec.poisonDps, until = until, tick = poisonTickInterval, ownerClientId = spec.ownerClientId });
        }

        void TickAfflictions(float dt)
        {
            if (!IsServer)
            {
                afflictions.Clear();
                return;
            }
            float now = Time.time;
            for (int i = afflictions.Count - 1; i >= 0; i--)
            {
                Affliction affliction = afflictions[i];
                if (affliction.boss == null || !affliction.boss.IsSpawned || !affliction.boss.isAlive || now > affliction.until)
                {
                    afflictions.RemoveAt(i);
                    continue;
                }
                affliction.tick -= dt;
                if (affliction.tick <= 0f)
                {
                    affliction.tick += poisonTickInterval;
                    Vector3 point = affliction.boss.center;
                    DamageInfo info = new DamageInfo(affliction.dps * poisonTickInterval, point, Vector3.zero, DamageSource.Poison).WithAttacker(AttackerKind.Player, affliction.ownerClientId, 0);
                    PlayerAgent poisoner = Game.FindPlayer(affliction.ownerClientId);
                    if (poisoner == null) info = new DamageInfo(info.amount, point, Vector3.zero, DamageSource.Poison);
                    if (!DamageSystem.IsImmune(affliction.boss, poisoner)) DamageSystem.Apply(affliction.boss, info, 0f);
                }
                if (i < afflictions.Count) afflictions[i] = affliction;
            }
        }

        static float Falloff(in ProjectileSpec spec, float traveled)
        {
            WeaponDefinition weapon = WeaponOf(spec);
            if (weapon == null || weapon.falloffEnd <= weapon.falloffStart) return 1f;
            return Mathf.Lerp(1f, Mathf.Clamp01(weapon.falloffMinimum), Mathf.InverseLerp(weapon.falloffStart, weapon.falloffEnd, traveled));
        }

        static bool CrossesWater(Vector3 from, Vector3 to, out Vector3 surface)
        {
            surface = to;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return false;
            float sea = terrain.WaterLevelAt(to.x, to.z);
            if (from.y < sea || to.y >= sea) return false;
            float t = (from.y - sea) / Mathf.Max(0.0001f, from.y - to.y);
            surface = Vector3.Lerp(from, to, t);
            return terrain.GetHeight(surface.x, surface.z) < sea - 0.05f;
        }

        static bool IsTerrain(Vector3 point, Vector3 normal)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || normal.y < 0.5f) return false;
            float ground = terrain.GetHeight(point.x, point.z);
            return Mathf.Abs(point.y - ground) < 0.4f && ground > terrain.WaterLevelAt(point.x, point.z);
        }

        void Splash(Vector3 point)
        {
            CombatLibrary lib = Library();
            if (WaterFx.instance != null) WaterFx.Splash(point, 0.3f);
            else if (lib != null) SpawnEffect(lib.splash, point, Vector3.up, 1f);
            float time = Time.time;
            if (time < nextImpactSound) return;
            nextImpactSound = time + effectInterval;
            Sfx.PlayAt(SfxId.Splash, point, 0.35f, Random.Range(1.2f, 1.5f));
        }

        void PlayRicochet(Vector3 point)
        {
            CombatLibrary lib = Library();
            if (lib != null) SpawnEffect(lib.sparks, point, Vector3.up, 0.7f);
            float time = Time.time;
            if (time < nextRicochetSound) return;
            nextRicochetSound = time + effectInterval;
            Sfx.PlayAt(SfxId.Ricochet, point, 0.8f, Random.Range(0.9f, 1.3f));
        }

        void CheckWhiz(ref Projectile projectile)
        {
            PlayerAgent local = Game.localPlayer;
            float speed = projectile.velocity.magnitude;
            if (local == null || speed < 1f) return;
            Vector3 heading = projectile.velocity / speed;
            Vector3 offset = local.eyePosition - projectile.position;
            float along = Vector3.Dot(offset, heading);
            if (along > 0f) return;
            projectile.whizzed = true;
            bool supersonic = speed >= supersonicSpeed;
            float reach = supersonic ? crackDistance : whizDistance;
            float lateral = Mathf.Sqrt(Mathf.Max(0f, offset.sqrMagnitude - along * along));
            if (along < -40f || lateral > reach) return;
            float time = Time.time;
            if (time < nextWhizSound) return;
            nextWhizSound = time + 0.06f;
            float closeness = 1f - lateral / reach;
            Vector3 point = projectile.position + heading * along;
            if (supersonic) Sfx.PlayAt(SfxId.BulletCrack, point, Mathf.Lerp(0.45f, 1f, closeness), Random.Range(0.92f, 1.1f));
            else Sfx.PlayAt(SfxId.BulletWhiz, point, Mathf.Lerp(0.4f, 1f, closeness), Random.Range(0.85f, 1.15f) * Mathf.Lerp(0.85f, 1.2f, Mathf.InverseLerp(150f, 340f, speed)));
        }

        public static void SpawnEffect(GameObject prefab, Vector3 point, Vector3 normal, float scale)
        {
            if (prefab == null || !CombatLibrary.canRender) return;
            if (normal.sqrMagnitude < 0.0001f) normal = Vector3.up;
            normal.Normalize();
            Vector3 hint = Mathf.Abs(normal.y) > 0.95f ? Vector3.forward : Vector3.up;
            Vfx.Spawn(prefab, point + normal * 0.02f, Quaternion.LookRotation(normal, hint), scale);
        }

        void SortHits(int count)
        {
            for (int i = 1; i < count; i++)
            {
                RaycastHit key = hits[i];
                float distance = key.distance;
                int j = i - 1;
                while (j >= 0 && hits[j].distance > distance)
                {
                    hits[j + 1] = hits[j];
                    j--;
                }
                hits[j + 1] = key;
            }
        }
    }
}
