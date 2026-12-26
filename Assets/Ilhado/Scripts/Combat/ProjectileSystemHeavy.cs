using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class ProjectileSystem
    {
        const byte railShot = (byte)WeaponAction.Charge;
        const byte rocketShot = (byte)WeaponAction.Rocket;
        public const byte shellShot = 200;
        const int streamMask = Layers.enemyMask | Layers.bossMask | Layers.playerMask | Layers.structureMask | Layers.worldMask | Layers.vehicleHullMask;

        public float streamFalloff = 0.55f;
        public float streamGroundInterval = 0.4f;
        public float streamGroundRadius = 0.85f;
        public float streamBurnSeconds = 4f;

        readonly Collider[] streamColliders = new Collider[96];
        readonly HashSet<Component> streamSeen = new HashSet<Component>();
        readonly Dictionary<ulong, float> nextGroundFire = new Dictionary<ulong, float>();

        public static bool MeetsWater(Vector3 from, Vector3 to, out Vector3 surface) => CrossesWater(from, to, out surface);

        public void ReportNoise(Vector3 origin, ulong shooter)
        {
            if (IsServer && Game.enemies != null) Game.enemies.ReportShot(origin, AttackerKind.Player, shooter);
        }

        static WeaponDefinition WeaponOf(in ProjectileSpec spec)
        {
            ItemDefinition item = Game.items != null ? Game.items.Get(spec.weaponItem) : null;
            return WeaponFit.Of(item, spec.extra);
        }

        static float NoiseOf(in ProjectileSpec spec)
        {
            WeaponDefinition weapon = WeaponOf(spec);
            return weapon != null ? weapon.noise : 1f;
        }

        static bool Flashes(in ProjectileSpec spec)
        {
            WeaponDefinition weapon = WeaponOf(spec);
            return weapon == null || weapon.flashScale > 0f;
        }

        void ServerDetonate(ProjectileSpec spec, Vector3 point)
        {
            if (spec.heavy == shellShot)
            {
                DamageInfo shell = new DamageInfo(0f, point, Vector3.up, DamageSource.Explosion).WithAttacker(spec.attackerKind, spec.ownerClientId, spec.weaponItem);
                DamageSystem.Explode(point, spec.explosionRadius, spec.explosionDamage, spec.damage * spec.structureMultiplier, shell, true);
                return;
            }
            WeaponDefinition weapon = WeaponOf(spec);
            if (weapon == null) return;
            float power = spec.attackerKind == AttackerKind.World ? 0f : spec.explosionDamage / Mathf.Max(1f, weapon.explosionDamage);
            DamageInfo template = new DamageInfo(0f, point, Vector3.up, DamageSource.Explosion).WithAttacker(spec.attackerKind, spec.ownerClientId, spec.weaponItem);
            DamageSystem.Explode(point, spec.explosionRadius, spec.explosionDamage, weapon.explosionStructureDamage * power * spec.blastPart, template, true);
        }

        void Expire(ref Projectile projectile, bool server)
        {
            projectile.alive = false;
            if (projectile.spec.magic == voidShot)
            {
                Swallow(ref projectile, projectile.position, server);
                return;
            }
            if (server && projectile.spec.heavy is rocketShot or shellShot) ServerDetonate(projectile.spec, projectile.position);
        }

        PlasmaBolt SpawnRocket(ProjectileSpec spec, Vector3 start)
        {
            ArsenalLibrary fx = ArsenalLibrary.instance;
            if (fx == null || fx.rocket == null) return null;
            PlasmaBolt rocket = Pools.Spawn(fx.rocket, start, Quaternion.LookRotation(spec.velocity));
            if (rocket != null) rocket.Launch(start, spec.velocity);
            return rocket;
        }

        void ShowRail(ProjectileSpec spec, Vector3 from, Vector3 to)
        {
            ArsenalLibrary fx = ArsenalLibrary.instance;
            if (fx == null || fx.railTrail == null) return;
            RailTrail trail = Pools.Spawn(fx.railTrail, from, Quaternion.identity);
            if (trail != null) trail.Trace(from, to, spec.ownerClientId == Game.localClientId);
        }

        static void RailBody(Vector3 point, Vector3 normal)
        {
            ArsenalLibrary fx = ArsenalLibrary.instance;
            if (fx != null) SpawnEffect(fx.railPierce, point, normal, 1f);
        }

        public void ServerStream(WeaponDefinition weapon, ProjectileSpec spec, Transform shooter)
        {
            if (!IsServer) return;
            Vector3 origin = spec.origin;
            Vector3 direction = spec.velocity.normalized;
            float reach = StreamReach(origin, direction, spec.range, out Vector3 ground, out bool grounded, out bool drowned);
            float slope = Mathf.Tan(Mathf.Max(2f, weapon.coneAngle) * Mathf.Deg2Rad);
            float limit = Mathf.Min(spec.range, reach + 0.6f);
            int count = Physics.OverlapCapsuleNonAlloc(origin + direction * 0.5f, origin + direction * limit, limit * slope + 0.4f, streamColliders, streamMask, QueryTriggerInteraction.Ignore);
            streamSeen.Clear();
            for (int i = 0; i < count; i++)
            {
                Collider collider = streamColliders[i];
                streamColliders[i] = null;
                if (collider == null || shooter != null && (collider.transform.IsChildOf(shooter) || Vehicle.Carries(collider, shooter))) continue;
                IDamageable target = collider.GetComponentInParent<IDamageable>();
                var component = target as Component;
                if (component == null || !target.isAlive || streamSeen.Contains(component)) continue;
                Bounds bounds = collider.bounds;
                float along = Mathf.Clamp(Vector3.Dot(bounds.center - origin, direction), 0.4f, limit);
                Vector3 axis = origin + direction * along;
                Vector3 point = bounds.ClosestPoint(axis);
                along = Vector3.Dot(point - origin, direction);
                if (along < 0f || along > limit) continue;
                if ((point - (origin + direction * along)).magnitude > 0.35f + along * slope) continue;
                if (!StreamTouches(origin, point, component)) continue;
                streamSeen.Add(component);
                Scald(weapon, spec, target, component, point, direction, along / Mathf.Max(1f, spec.range));
            }
            if (spec.attackerKind == AttackerKind.World || drowned || !grounded && limit < spec.range - 0.5f) return;
            float now = Time.time;
            if (nextGroundFire.TryGetValue(spec.ownerClientId, out float next) && now < next) return;
            if (!grounded)
            {
                if (!Physics.Raycast(origin + direction * (limit * 0.85f), Vector3.down, out RaycastHit below, 2.6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return;
                ground = below.point;
            }
            nextGroundFire[spec.ownerClientId] = now + streamGroundInterval;
            Fire.ServerIgniteArea(ground, streamGroundRadius, spec.ownerClientId);
        }

        static float StreamReach(Vector3 origin, Vector3 direction, float range, out Vector3 ground, out bool grounded, out bool drowned)
        {
            float reach = range;
            ground = origin + direction * range;
            grounded = Physics.Raycast(origin, direction, out RaycastHit hit, range, DamageSystem.coverMask, QueryTriggerInteraction.Ignore);
            if (grounded)
            {
                reach = hit.distance;
                ground = hit.point;
            }
            drowned = CrossesWater(origin, origin + direction * reach, out Vector3 surface);
            return drowned ? Vector3.Distance(origin, surface) : reach;
        }

        static bool StreamTouches(Vector3 origin, Vector3 point, Component target)
        {
            if (!Physics.Linecast(origin, point, out RaycastHit block, DamageSystem.coverMask, QueryTriggerInteraction.Ignore)) return true;
            return block.collider.transform.IsChildOf(target.transform) || (block.point - point).sqrMagnitude < 0.04f;
        }

        void Scald(
            WeaponDefinition weapon,
            ProjectileSpec spec,
            IDamageable target,
            Component component,
            Vector3 point,
            Vector3 direction,
            float distance01
        )
        {
            DamageTargetKind kind = DamageSystem.Classify(component, out StructurePiece piece);
            float amount = spec.damage * Mathf.Lerp(1f, streamFalloff, distance01);
            if (kind == DamageTargetKind.Structure) amount *= piece == null || piece.tier == BuildTier.Wood ? spec.structureMultiplier : spec.structureMultiplier * 0.12f;
            DamageInfo info = new DamageInfo(amount, point, direction, DamageSource.Fire).WithAttacker(spec.attackerKind, spec.ownerClientId, spec.weaponItem);
            if (!DamageSystem.Apply(target, info) || kind == DamageTargetKind.Vehicle) return;
            Fire.ServerIgniteTarget(component, weapon.burnDps + spec.burnDps, streamBurnSeconds, spec.attackerKind == AttackerKind.World ? DamageInfo.noClient : spec.ownerClientId);
            if (kind == DamageTargetKind.Structure) return;
            ApplyStatuses(component, spec);
            if (spec.electric > 0 && Random.value < 0.15f) Electrify(component, point, spec.damage * 3f, spec);
        }
    }
}
