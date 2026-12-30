using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class ProjectileSystem
    {
        struct Discharge
        {
            public ProjectileSpec spec;
            public Component first;
            public Vector3 point;
            public float amount;
            public float time;
        }

        struct Strike
        {
            public Vector3 from;
            public Vector3 to;
            public float time;
        }

        const int shotMemory = 48;
        const int maxArcs = 3;

        public float arcRange = 10f;
        public float arcKeep = 0.8f;
        public float arcDelay = 0.05f;
        public float arcStep = 0.06f;
        public float shockSlow = 25f;
        public float shockSeconds = 0.5f;
        public float burnSeconds = 4f;
        public float foliageFireRadius = 0.7f;
        public float foliageFireInterval = 0.8f;
        public Color arcColor = new Color(0.12f, 0.58f, 1f, 1f);

        readonly List<Discharge> discharges = new List<Discharge>(16);
        readonly List<Strike> strikes = new List<Strike>(16);
        readonly RaycastHit[] sweeps = new RaycastHit[16];
        readonly int[] dischargedShots = new int[shotMemory];
        readonly Component[] shocked = new Component[maxArcs + 1];
        int dischargeCursor;
        int shotCounter;
        float nextFoliageFire;
        ShotTrail sparkTrail;
        ShotTrail emberTrail;

        public int NextShot() => ++shotCounter;

        void ReleaseSpecial()
        {
            discharges.Clear();
            strikes.Clear();
            ReleaseMagic();
            if (sparkTrail != null) Destroy(sparkTrail.gameObject);
            if (emberTrail != null) Destroy(emberTrail.gameObject);
        }

        void TickSpecial()
        {
            float now = Time.time;
            for (int i = 0; i < discharges.Count; i++)
            {
                if (discharges[i].time > now) continue;
                Discharge discharge = discharges[i];
                discharges.RemoveAt(i--);
                if (IsServer) Release(discharge);
            }
            for (int i = 0; i < strikes.Count; i++)
            {
                if (strikes[i].time > now) continue;
                Strike strike = strikes[i];
                strikes.RemoveAt(i--);
                ShowArc(strike.from, strike.to);
            }
        }

        void ApplySpecial(Component target, Vector3 point, float amount, ProjectileSpec spec)
        {
            if (spec.attackerKind != AttackerKind.Player) return;
            if (spec.burnDps > 0f) Ignite(target, spec);
            if (spec.electric > 0) Electrify(target, point, amount, spec);
        }

        void Ignite(Component target, ProjectileSpec spec) => Fire.ServerIgniteTarget(target, spec.burnDps, burnSeconds, spec.ownerClientId);

        void IgniteFoliage(Collider collider, Vector3 point, ProjectileSpec spec)
        {
            if (Time.time < nextFoliageFire || collider == null) return;
            ResourceNode node = collider.GetComponentInParent<ResourceNode>();
            if (node == null || node.kind != ResourceKind.Wood && node.kind != ResourceKind.Berry) return;
            nextFoliageFire = Time.time + foliageFireInterval;
            Fire.ServerIgniteArea(point, foliageFireRadius, spec.ownerClientId);
        }

        void Electrify(Component target, Vector3 point, float amount, ProjectileSpec spec)
        {
            Shock(target);
            if (spec.shot != 0)
            {
                for (int i = 0; i < discharges.Count; i++)
                {
                    if (discharges[i].spec.shot != spec.shot) continue;
                    Discharge pending = discharges[i];
                    if (pending.first != target) return;
                    pending.amount += amount;
                    discharges[i] = pending;
                    return;
                }
                if (System.Array.IndexOf(dischargedShots, spec.shot) >= 0) return;
                dischargedShots[dischargeCursor] = spec.shot;
                dischargeCursor = (dischargeCursor + 1) % shotMemory;
            }
            if (discharges.Count < maxAfflictions * 4) discharges.Add(new Discharge { spec = spec, first = target, point = point, amount = amount, time = Time.time + arcDelay });
        }

        void Shock(Component target)
        {
            Enemy enemy = target.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemy.ApplySlow(shockSlow, shockSeconds);
                return;
            }
            PlayerVitals vitals = target.GetComponentInParent<PlayerVitals>();
            if (vitals != null) vitals.ApplySlow(shockSlow, shockSeconds);
        }

        void Release(Discharge discharge)
        {
            ProjectileSpec spec = discharge.spec;
            PlayerAgent shooter = Game.FindPlayer(spec.ownerClientId);
            int jumps = Mathf.Min(spec.electric, maxArcs);
            float damage = discharge.amount;
            Vector3 from = discharge.point;
            Vector3 first = from;
            Vector3 second = from;
            Vector3 third = from;
            int count = 0;
            shocked[0] = discharge.first;
            DamageSystem.SyncPhysics();
            for (int jump = 0; jump < jumps; jump++)
            {
                Collider next = FindArcTarget(from, spec, shooter, count + 1);
                if (next == null) break;
                IDamageable target = next.GetComponentInParent<IDamageable>();
                var component = target as Component;
                Vector3 center = next.bounds.center;
                damage *= arcKeep;
                shocked[count + 1] = component;
                count++;
                if (count == 1) first = center;
                else if (count == 2) second = center;
                else third = center;
                DamageInfo info = new DamageInfo(damage, center, (center - from).normalized, DamageSource.Bullet).WithAttacker(spec.attackerKind, spec.ownerClientId, spec.weaponItem);
                if (DamageSystem.Apply(target, info, 0f)) Shock(component);
                from = center;
            }
            for (int i = 0; i < shocked.Length; i++) shocked[i] = null;
            if (count > 0) ElectricArcRpc(discharge.point, first, second, third, (byte)count);
        }

        Collider FindArcTarget(Vector3 from, ProjectileSpec spec, PlayerAgent shooter, int visited)
        {
            Collider nearest = null;
            float best = arcRange * arcRange;
            int count = Physics.OverlapSphereNonAlloc(from, arcRange, nearby, targetMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider candidate = nearby[i];
                if (candidate == null) continue;
                Bounds bounds = candidate.bounds;
                float distance = (bounds.center - from).sqrMagnitude;
                if (distance >= best || !IsTarget(candidate, spec, shooter, null) || DamageSystem.IsImmune(candidate, shooter)) continue;
                var owner = candidate.GetComponentInParent<IDamageable>() as Component;
                if (owner == null || System.Array.IndexOf(shocked, owner, 0, visited) >= 0) continue;
                if (!ArcReaches(from, bounds)) continue;
                best = distance;
                nearest = candidate;
            }
            return nearest;
        }

        static bool ArcReaches(Vector3 from, Bounds bounds)
        {
            if (!Physics.Linecast(from, bounds.center, DamageSystem.coverMask, QueryTriggerInteraction.Ignore)) return true;
            var top = new Vector3(bounds.center.x, bounds.max.y - 0.15f, bounds.center.z);
            return !Physics.Linecast(from + Vector3.up * 0.2f, top, DamageSystem.coverMask, QueryTriggerInteraction.Ignore);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void ElectricArcRpc(Vector3 origin, Vector3 first, Vector3 second, Vector3 third, byte count)
        {
            if (!CombatLibrary.canRender) return;
            float now = Time.time;
            strikes.Add(new Strike { from = origin, to = first, time = now });
            if (count > 1) strikes.Add(new Strike { from = first, to = second, time = now + arcStep });
            if (count > 2) strikes.Add(new Strike { from = second, to = third, time = now + arcStep * 2f });
        }

        void ShowArc(Vector3 from, Vector3 to)
        {
            SpecialShotLibrary fx = SpecialShotLibrary.instance;
            if (fx == null) return;
            ElectricArc arc = Pools.Spawn(fx.arc, from, Quaternion.identity);
            if (arc != null) arc.Strike(from, to, arcColor, 1f, 0.3f);
            SpawnEffect(fx.electricHit, to, from - to, 1f);
            Sfx.PlayAt(SfxId.ElectricArc, to, 0.9f, Random.Range(0.9f, 1.15f));
        }

        void SpecialImpact(ProjectileSpec spec, Vector3 point, Vector3 normal, bool lead)
        {
            SpecialShotLibrary fx = SpecialShotLibrary.instance;
            if (spec.magic > 0) MagicImpact(spec, point, normal);
            if (lead && OverCrystal.IsLit(spec.extra)) CrystalImpact(point, normal);
            if (fx == null) return;
            if (spec.plasma > 0)
            {
                bool charged = spec.plasma > 1;
                GameObject hit = charged ? fx.plasmaBurst : fx.plasmaHit;
                SpawnEffect(hit, point, normal, spec.plasma > 2 ? 1.45f : 1f);
                Sfx.PlayAt(SfxId.PlasmaHit, point, charged ? 1f : 0.6f, charged ? 0.72f : 1.15f);
            }
            if (!lead) return;
            if (spec.electric > 0)
            {
                SpawnEffect(fx.electricHit, point, normal, 0.8f);
                Sfx.PlayAt(SfxId.ElectricArc, point, 0.55f, Random.Range(1.1f, 1.3f));
            }
            if (spec.burnDps <= 0f) return;
            SpawnEffect(fx.fireHit, point, normal, 1.35f);
            Sfx.PlayAt(SfxId.FireHit, point, 0.8f, Random.Range(0.95f, 1.1f));
        }

        void TrailSegment(ProjectileSpec spec, Vector3 from, Vector3 to, bool lead)
        {
            if (!lead || spec.electric == 0 && spec.burnDps <= 0f) return;
            SpecialShotLibrary fx = SpecialShotLibrary.instance;
            if (fx == null) return;
            if (spec.electric > 0)
            {
                if (sparkTrail == null && fx.sparkTrail != null) sparkTrail = Instantiate(fx.sparkTrail);
                if (sparkTrail != null) sparkTrail.Trace(from, to);
                if (spec.hitscan)
                {
                    ElectricArc arc = Pools.Spawn(fx.arc, from, Quaternion.identity);
                    if (arc != null) arc.Beam(from, to, arcColor, 0.2f);
                }
            }
            if (spec.burnDps <= 0f) return;
            if (emberTrail == null && fx.emberTrail != null) emberTrail = Instantiate(fx.emberTrail);
            if (emberTrail != null) emberTrail.Trace(from, to);
        }

        PlasmaBolt SpawnPlasma(ProjectileSpec spec, Vector3 start)
        {
            SpecialShotLibrary fx = SpecialShotLibrary.instance;
            if (fx == null || fx.plasma == null || fx.plasma.Length == 0) return null;
            PlasmaBolt bolt = Pools.Spawn(fx.plasma[Mathf.Clamp(spec.plasma - 1, 0, fx.plasma.Length - 1)], start, Quaternion.LookRotation(spec.velocity));
            if (bolt != null) bolt.Launch(start, spec.velocity);
            return bolt;
        }

        bool Sweep(ref Projectile projectile, Vector3 direction, float length, int blockers, bool server)
        {
            float limit = length;
            for (int i = 0; i < blockers; i++)
            {
                Collider wall = hits[i].collider;
                if (wall == null || projectile.ignoreRoot != null && (wall.transform.IsChildOf(projectile.ignoreRoot) || Vehicle.Carries(wall, projectile.ignoreRoot))) continue;
                var solid = wall.GetComponentInParent<IDamageable>() as Component;
                if (solid != null && DamageSystem.Classify(solid, out _) != DamageTargetKind.Structure) continue;
                limit = Mathf.Min(limit, hits[i].distance);
            }
            int count = Physics.SphereCastNonAlloc(projectile.position, projectile.spec.girth, direction, sweeps, limit, targetMask, QueryTriggerInteraction.Ignore);
            var contact = new Contact();
            float best = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = sweeps[i];
                Collider collider = hit.collider;
                if (collider == null || hit.distance >= best || projectile.ignoreRoot != null && (collider.transform.IsChildOf(projectile.ignoreRoot) || Vehicle.Carries(collider, projectile.ignoreRoot))) continue;
                IDamageable damageable = collider.GetComponentInParent<IDamageable>();
                var target = damageable as Component;
                if (target == null || !damageable.isAlive || target == projectile.lastTarget || target == projectile.earlierTarget) continue;
                if (DamageSystem.Classify(target, out _) == DamageTargetKind.Structure) continue;
                Vector3 point = hit.distance <= 0f ? collider.bounds.ClosestPoint(projectile.position) : hit.point;
                if (Physics.Linecast(projectile.position + direction * hit.distance, point, DamageSystem.coverMask, QueryTriggerInteraction.Ignore)) continue;
                best = hit.distance;
                contact = new Contact { collider = collider, target = target, damageable = damageable, kind = DamageSystem.Classify(target, out _), point = point, normal = -direction, direction = direction };
            }
            if (contact.target == null) return false;
            Vector3 axis = projectile.position + direction * best;
            projectile.traveled += best;
            HitCreature(ref projectile, contact, server);
            if (projectile.alive && projectile.velocity.sqrMagnitude > 0f && Vector3.Dot(projectile.velocity.normalized, direction) > 0.999f) projectile.position = axis + direction * 0.02f;
            return true;
        }
    }
}
