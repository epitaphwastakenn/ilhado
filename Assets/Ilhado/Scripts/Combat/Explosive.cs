using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum ExplosiveKind : byte
    {
        Grenade,
        Sticky,
        Fire
    }

    public partial class Explosive : NetworkBehaviour
    {
        const byte flying = 0;
        const byte stuck = 1;
        const byte burning = 2;
        const float deliberateSeconds = 1f;
        const int burnMask = Layers.playerMask | Layers.enemyMask | Layers.bossMask | Layers.structureMask;

        public ExplosiveKind kind;
        public CombatLibrary library;
        public Rigidbody body;
        public GameObject visual;
        public ParticleSystem trail;
        public ParticleSystem fireLoop;
        public Light glow;
        public LightFlash blink;
        public ParticleSystem flare;
        public TrailRenderer streak;
        public float shownScale = 1f;
        public float fuseTime = 3f;
        public float explosionRadius = 5f;
        public float explosionDamage = 90f;
        public float explosionStructureDamage = 120f;
        public float burnDuration = 6f;
        public float burnDps = 12f;
        public float burnStructureDps = 40f;
        public float burnTick = 0.5f;
        public float burnHeight = 2.5f;
        public float igniteTimeout = 8f;
        public float stickOffset = 0.035f;
        public float glowIntensity = 2.5f;
        public float spinSpeed = 9f;
        public float bounceSoundInterval = 0.07f;

        public NetworkVariable<byte> state = new NetworkVariable<byte>(flying);
        public NetworkVariable<double> detonateTime = new NetworkVariable<double>(0.0);

        readonly Collider[] burnBuffer = new Collider[48];
        readonly HashSet<Object> burned = new HashSet<Object>();
        ulong throwerClientId = DamageInfo.noClient;
        ushort weaponItem;
        Vector3 launchVelocity;
        bool exploded;
        double nextBeep;
        float nextTick;
        float ignitedAt;
        float nextBounceSound;
        bool burningShown;

        public ulong thrower => throwerClientId;
        public bool isArmed => state.Value == stuck;
        public bool isBurning => state.Value == burning;

        CombatLibrary Library() => CombatLibrary.Resolve(library);

        void Awake()
        {
            if (body == null) body = GetComponent<Rigidbody>();
        }

        public void Arm(WeaponDefinition weapon, ushort item, ulong throwerId, Vector3 velocity)
        {
            if (weapon != null)
            {
                if (weapon.fuseTime > 0f) fuseTime = weapon.fuseTime;
                if (weapon.explosionRadius > 0f) explosionRadius = weapon.explosionRadius;
                if (weapon.explosionDamage > 0f) explosionDamage = weapon.explosionDamage;
                if (weapon.explosionStructureDamage > 0f) explosionStructureDamage = weapon.explosionStructureDamage;
            }
            weaponItem = item;
            throwerClientId = throwerId;
            launchVelocity = velocity;
        }

        public override void OnNetworkSpawn()
        {
            if (body != null) body.isKinematic = !IsServer;
            BeginImpact();
            BeginMotion();
            if (IsServer)
            {
                double now = NetworkManager.ServerTime.Time;
                detonateTime.Value = now + (kind == ExplosiveKind.Fire ? igniteTimeout : fuseTime);
                if (body != null)
                {
                    body.linearVelocity = launchVelocity;
                    body.angularVelocity = LaunchSpin();
                }
            }
            nextBeep = 0.0;
            state.OnValueChanged += OnStateChanged;
            ApplyState(state.Value, false);
        }

        public override void OnNetworkDespawn()
        {
            state.OnValueChanged -= OnStateChanged;
            armed.Remove(this);
        }

        void OnStateChanged(byte previous, byte current)
        {
            ApplyState(current, true);
        }

        void ApplyState(byte current, bool live)
        {
            if (trail != null)
            {
                if (current == flying && !trail.isPlaying) trail.Play();
                else if (current != flying && trail.isPlaying) trail.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            if (streak != null) streak.emitting = current == flying;
            if (current != burning || burningShown) return;
            burningShown = true;
            if (visual != null) visual.SetActive(false);
            if (fireLoop != null) fireLoop.Play();
            if (glow != null) glow.enabled = true;
            if (!live || !CombatLibrary.canRender) return;
            Vector3 position = transform.position;
            Explosions.Show(position + Vector3.up * 0.3f, 2.6f, false, false);
            Sfx.PlayAt(SfxId.Explosion, position, 0.5f, 1.6f);
        }

        void Update()
        {
            if (!IsSpawned) return;
            double now = NetworkManager.ServerTime.Time;
            UpdateEffects(now);
            GrowVisual();
            if (flare != null && flare.isPlaying) FaceFlare();
            if (IsServer) ServerUpdate(now);
        }

        void UpdateEffects(double now)
        {
            if (kind != ExplosiveKind.Fire && !exploded && !IsLauncherRound(now))
            {
                double left = detonateTime.Value - now;
                if (left > 0.0 && now >= nextBeep)
                {
                    float urgency = 1f - Mathf.Clamp01((float)(left / Mathf.Max(0.1f, fuseTime)));
                    bool sticky = kind == ExplosiveKind.Sticky;
                    nextBeep = now + Mathf.Lerp(sticky ? 1f : 0.45f, sticky ? 0.11f : 0.08f, urgency * urgency);
                    if (sticky) Sfx.PlayAt(SfxId.C4Beep, transform.position, 0.8f, 1f + urgency * 0.35f);
                    if (blink != null) blink.Play();
                    if (flare != null) Flash();
                }
            }
            if (kind == ExplosiveKind.Fire && state.Value == burning && glow != null)
            {
                float time = Time.time;
                float left = Mathf.Clamp01((float)(detonateTime.Value - now) / 1.2f);
                glow.intensity = glowIntensity * left * (0.75f + 0.5f * Mathf.PerlinNoise(time * 7f, 0.37f));
                FxLights.Submit(glow.transform.position, glow.range, glow.color, glow.intensity * 1.2f);
                if (left < 0.6f && fireLoop != null && fireLoop.isPlaying) fireLoop.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        void ServerUpdate(double now)
        {
            if (exploded) return;
            if (kind == ExplosiveKind.Fire)
            {
                if (state.Value == burning)
                {
                    if (Time.time >= nextTick)
                    {
                        nextTick = Time.time + burnTick;
                        Burn();
                    }
                    if (now >= detonateTime.Value) Finish();
                    return;
                }
                if (BelowWater()) Finish();
                else if (now >= detonateTime.Value) Ignite(transform.position, Vector3.up);
                return;
            }
            if (BelowWater())
            {
                if (impact) Detonate();
                else Finish();
                return;
            }
            if (now >= detonateTime.Value || impact && Touches()) Detonate();
        }

        bool BelowWater()
        {
            TerrainGenerator terrain = Game.terrain;
            return terrain != null && terrain.isGenerated && transform.position.y < terrain.WaterLevelAt(transform.position.x, transform.position.z) - (impact ? 0f : 1.5f);
        }

        void OnCollisionEnter(Collision collision)
        {
            if (!IsServer || !IsSpawned || exploded || impact || state.Value != flying) return;
            Vector3 point = transform.position;
            Vector3 normal = Vector3.up;
            if (collision.contactCount > 0)
            {
                ContactPoint contact = collision.GetContact(0);
                point = contact.point;
                normal = contact.normal;
            }
            switch (kind)
            {
                case ExplosiveKind.Sticky:
                    Stick(point, normal);
                    Cling(collision.collider);
                    break;
                case ExplosiveKind.Fire:
                    Ignite(point, normal);
                    break;
                default:
                    float hit = Mathf.Abs(Vector3.Dot(collision.relativeVelocity, normal));
                    Grip(normal, hit);
                    if (Time.time >= nextBounceSound && hit > 0.7f)
                    {
                        nextBounceSound = Time.time + bounceSoundInterval;
                        BounceFxRpc(point, Mathf.Clamp01(hit / 9f));
                    }
                    break;
            }
        }

        void Stick(Vector3 point, Vector3 normal)
        {
            if (body != null)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.isKinematic = true;
            }
            if (normal.sqrMagnitude < 0.0001f) normal = Vector3.up;
            Vector3 hint = Mathf.Abs(normal.y) > 0.95f ? Vector3.forward : Vector3.up;
            transform.SetPositionAndRotation(point + normal * stickOffset, Quaternion.LookRotation(hint, normal));
            state.Value = stuck;
            BounceFxRpc(point, 0.4f);
        }

        void Ignite(Vector3 point, Vector3 normal)
        {
            if (state.Value == burning) return;
            if (body != null)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.isKinematic = true;
            }
            Vector3 ground = point + normal * 0.05f;
            if (Physics.Raycast(point + Vector3.up * 0.6f, Vector3.down, out RaycastHit hit, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) ground = hit.point + Vector3.up * 0.05f;
            transform.SetPositionAndRotation(ground, Quaternion.identity);
            detonateTime.Value = NetworkManager.ServerTime.Time + burnDuration;
            nextTick = Time.time + 0.1f;
            ignitedAt = Time.time;
            state.Value = burning;
            Fire.ServerIgniteArea(ground, explosionRadius * 0.85f, throwerClientId);
        }

        void Burn()
        {
            float tick = burnTick;
            Vector3 center = transform.position;
            DamageSystem.SyncPhysics();
            int count = Physics.OverlapSphereNonAlloc(center + Vector3.up * 0.5f, explosionRadius, burnBuffer, burnMask, QueryTriggerInteraction.Ignore);
            burned.Clear();
            Vector3 heart = center + Vector3.up * 0.6f;
            DamageInfo template = Template(DamageSource.Fire);
            for (int i = 0; i < count; i++)
            {
                Collider collider = burnBuffer[i];
                if (collider == null) continue;
                IDamageable target = collider.GetComponentInParent<IDamageable>();
                Component component = target as Component;
                if (component == null || !burned.Add(component) || !target.isAlive) continue;
                Bounds bounds = collider.bounds;
                if (bounds.min.y > center.y + burnHeight) continue;
                Vector3 closest = bounds.ClosestPoint(center);
                Vector3 flat = closest - center;
                flat.y = 0f;
                if (flat.sqrMagnitude > explosionRadius * explosionRadius) continue;
                DamageTargetKind targetKind = DamageSystem.Classify(component, out PlayerAgent victim, out StructurePiece piece);
                float amount;
                if (targetKind == DamageTargetKind.Structure)
                {
                    if (piece == null || piece.tier != BuildTier.Wood || !DamageSystem.Exposed(heart, piece)) continue;
                    amount = burnStructureDps * tick;
                }
                else
                {
                    if (!DamageSystem.Exposed(heart, bounds)) continue;
                    amount = burnDps * tick;
                }
                DamageInfo info = template;
                info.amount = amount;
                info.point = closest;
                info.direction = Vector3.up;
                bool landed = DamageSystem.Apply(target, info);
                if (landed && targetKind != DamageTargetKind.Structure && Time.time - ignitedAt < deliberateSeconds) PoliceWatch.ReportHurt(info, victim, component);
                if (targetKind != DamageTargetKind.Structure && target.isAlive) Fire.ServerIgniteTarget(component, 5f, 3f, throwerClientId);
            }
            burned.Clear();
        }

        void Detonate()
        {
            if (exploded) return;
            exploded = true;
            Vector3 center = transform.position + transform.up * 0.15f;
            if (kind != ExplosiveKind.Sticky) center = transform.position + Vector3.up * 0.2f;
            DamageSystem.Explode(center, explosionRadius, explosionDamage, explosionStructureDamage, Template(DamageSource.Explosion));
            Finish();
        }

        void Finish()
        {
            exploded = true;
            if (IsSpawned && NetworkObject != null) NetworkObject.Despawn(true);
        }

        DamageInfo Template(DamageSource source)
        {
            AttackerKind attacker = throwerClientId != DamageInfo.noClient ? AttackerKind.Player : AttackerKind.World;
            return new DamageInfo(0f, transform.position, Vector3.up, source).WithAttacker(attacker, throwerClientId, weaponItem);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void BounceFxRpc(Vector3 point, float strength)
        {
            if (!CombatLibrary.canRender) return;
            Sfx.PlayAt(SfxId.ImpactMetal, point, 0.12f + strength * 0.88f, Random.Range(0.95f, 1.05f) * Mathf.Lerp(1.15f, 0.8f, strength));
        }
    }
}
