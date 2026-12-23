using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class ProjectileSystem
    {
        struct RailSolid
        {
            public float enter;
            public float exit;
            public Collider entry;
            public Collider outlet;
            public Vector3 enterNormal;
            public Vector3 exitNormal;
            public bool open;
        }

        struct RailEdge
        {
            public float distance;
            public Vector3 normal;
            public Collider collider;
            public bool enters;
        }

        struct RailTarget
        {
            public float distance;
            public Contact contact;
        }

        const float railStep = 0.01f;
        const float railMerge = 0.03f;
        const int railFaces = 48;
        const int railMarks = 10;

        public float railKeep = 0.8f;
        public float railKeepMeters = 3f;
        public float railWeakest = 0.01f;

        readonly List<RailSolid> railSolids = new List<RailSolid>(32);
        readonly List<RailEdge> railEdges = new List<RailEdge>(32);
        readonly List<RailTarget> railTargets = new List<RailTarget>(16);
        readonly HashSet<Component> railSeen = new HashSet<Component>();
        RaycastHit[] railHits = new RaycastHit[128];

        void ResolveRail(ref Projectile projectile, bool server)
        {
            ProjectileSpec spec = projectile.spec;
            Vector3 origin = projectile.position;
            Vector3 direction = projectile.velocity.normalized;
            float limit = spec.range;
            float wet = float.MaxValue;
            if (CrossesWater(origin, origin + direction * limit, out Vector3 surface))
            {
                wet = Vector3.Distance(origin, surface);
                limit = Mathf.Min(limit, wet + WaterRules.bulletReach);
                if (!server) Splash(surface);
            }
            int mask = spec.attackerKind == AttackerKind.Enemy && !Enemy.ShootsCreatures(spec.ownerClientId) ? enemyShotMask : Layers.shootMask;
            GatherRail(projectile, origin, direction, limit, mask);
            limit = Mathf.Min(limit, RailReach());
            projectile.pierceLeft = int.MaxValue;
            for (int i = 0; i < railTargets.Count; i++)
            {
                RailTarget target = railTargets[i];
                if (target.distance > limit) break;
                float keep = RailPower(RailDepth(target.distance)) * (target.distance > wet ? WaterRules.bulletKeep : 1f);
                projectile.damage = spec.damage * keep;
                projectile.spec.explosionDamage = spec.explosionDamage * keep;
                projectile.traveled = target.distance;
                if (target.contact.kind == DamageTargetKind.Vehicle) RailVehicle(projectile, target.contact, server);
                else if (target.contact.damageable.isAlive) HitCreature(ref projectile, target.contact, server);
            }
            if (railSolids.Count > 0 && railSolids[0].enter <= limit)
            {
                RailSolid first = railSolids[0];
                projectile.traveled = first.enter;
                projectile.spec.explosionDamage = spec.explosionDamage;
                Vector3 point = origin + direction * first.enter;
                if (spec.explosionRadius > 0f) Burst(projectile, point + first.enterNormal * 0.1f, server);
                if (spec.seed && IsTerrain(point, first.enterNormal)) PlantSeed(point, server);
            }
            if (!server) MarkRail(spec, origin, direction, limit);
            projectile.traveled = limit;
            projectile.position = origin + direction * limit;
            projectile.alive = false;
            railTargets.Clear();
            railSolids.Clear();
            railEdges.Clear();
            railSeen.Clear();
        }

        float RailPower(float depth) => Mathf.Pow(railKeep, depth / Mathf.Max(0.1f, railKeepMeters));

        float RailDepth(float distance)
        {
            float depth = 0f;
            for (int i = 0; i < railSolids.Count && railSolids[i].enter < distance; i++) depth += Mathf.Min(distance, railSolids[i].exit) - railSolids[i].enter;
            return depth;
        }

        float RailReach()
        {
            float left = railKeepMeters * Mathf.Log(railWeakest) / Mathf.Log(railKeep);
            for (int i = 0; i < railSolids.Count; i++)
            {
                float thick = railSolids[i].exit - railSolids[i].enter;
                if (thick >= left) return railSolids[i].enter + left;
                left -= thick;
            }
            return float.MaxValue;
        }

        void GatherRail(in Projectile projectile, Vector3 origin, Vector3 direction, float range, int mask)
        {
            railTargets.Clear();
            railSolids.Clear();
            railEdges.Clear();
            railSeen.Clear();
            int count = CastRail(origin, direction, range, mask);
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = railHits[i];
                Collider collider = hit.collider;
                if (collider == null || projectile.ignoreRoot != null && (collider.transform.IsChildOf(projectile.ignoreRoot) || Vehicle.Carries(collider, projectile.ignoreRoot))) continue;
                bool inside = hit.distance <= 0f;
                var contact = new Contact { collider = collider, point = inside ? origin : hit.point, normal = inside ? -direction : hit.normal, direction = direction, damageable = collider.GetComponentInParent<IDamageable>() };
                contact.target = contact.damageable as Component;
                if (contact.target != null)
                {
                    contact.kind = DamageSystem.Classify(contact.target, out contact.piece);
                    if (contact.kind != DamageTargetKind.Structure)
                    {
                        if (contact.damageable.isAlive) railTargets.Add(new RailTarget { distance = hit.distance, contact = contact });
                        if (contact.kind != DamageTargetKind.Vehicle) continue;
                    }
                }
                if (IsEarth(collider)) continue;
                if (collider is MeshCollider mesh && !mesh.convex) AddShell(collider, origin, direction, range);
                else AddConvex(hit, direction);
            }
            AddEarth(origin, direction, range);
            railTargets.Sort((a, b) => a.distance.CompareTo(b.distance));
            int kept = 0;
            for (int i = 0; i < railTargets.Count; i++)
            {
                if (railSeen.Add(railTargets[i].contact.target)) railTargets[kept++] = railTargets[i];
            }
            railTargets.RemoveRange(kept, railTargets.Count - kept);
            MergeSolids();
        }

        int CastRail(Vector3 origin, Vector3 direction, float range, int mask)
        {
            int count = Physics.RaycastNonAlloc(origin, direction, railHits, range, mask, QueryTriggerInteraction.Ignore);
            while (count == railHits.Length && count < 4096)
            {
                railHits = new RaycastHit[count * 2];
                count = Physics.RaycastNonAlloc(origin, direction, railHits, range, mask, QueryTriggerInteraction.Ignore);
            }
            return count;
        }

        static bool IsEarth(Collider collider) => Game.terrain != null && collider is MeshCollider mesh && !mesh.convex && collider.transform.IsChildOf(Game.terrain.transform);

        void AddConvex(RaycastHit hit, Vector3 direction)
        {
            Collider collider = hit.collider;
            float span = collider.bounds.size.magnitude + 0.2f;
            var solid = new RailSolid { enter = hit.distance, exit = hit.distance, entry = collider, outlet = collider, enterNormal = hit.normal, exitNormal = direction };
            if (collider.Raycast(new Ray(hit.point + direction * span, -direction), out RaycastHit back, span + 0.1f))
            {
                solid.exit = Mathf.Max(hit.distance, hit.distance + span - back.distance);
                solid.exitNormal = back.normal;
            }
            railSolids.Add(solid);
        }

        void AddFaces(Collider collider, Vector3 origin, Vector3 direction, float range, bool enters)
        {
            Vector3 from = enters ? origin : origin + direction * range;
            Vector3 heading = enters ? direction : -direction;
            float gone = 0f;
            for (int i = 0; i < railFaces && gone < range; i++)
            {
                if (!collider.Raycast(new Ray(from + heading * gone, heading), out RaycastHit hit, range - gone)) return;
                gone += hit.distance;
                railEdges.Add(new RailEdge { distance = enters ? gone : range - gone, normal = hit.normal, collider = collider, enters = enters });
                gone += railStep;
            }
        }

        void SortEdges() => railEdges.Sort((a, b) => a.distance.CompareTo(b.distance));

        void AddShell(Collider collider, Vector3 origin, Vector3 direction, float range)
        {
            railEdges.Clear();
            AddFaces(collider, origin, direction, range, true);
            AddFaces(collider, origin, direction, range, false);
            SortEdges();
            for (int i = 0; i < railEdges.Count; i++)
            {
                RailEdge edge = railEdges[i];
                if (!edge.enters) continue;
                bool closed = i + 1 < railEdges.Count && !railEdges[i + 1].enters;
                RailEdge end = closed ? railEdges[i + 1] : edge;
                railSolids.Add(new RailSolid { enter = edge.distance, exit = end.distance, entry = collider, outlet = collider, enterNormal = edge.normal, exitNormal = closed ? end.normal : direction });
            }
        }

        void AddEarth(Vector3 origin, Vector3 direction, float range)
        {
            railEdges.Clear();
            int count = CastRail(origin, direction, range, Layers.worldMask);
            for (int i = 0; i < count; i++)
            {
                if (IsEarth(railHits[i].collider)) AddFaces(railHits[i].collider, origin, direction, range, true);
            }
            if (railEdges.Count == 0) return;
            count = CastRail(origin + direction * range, -direction, range, Layers.worldMask);
            for (int i = 0; i < count; i++)
            {
                if (IsEarth(railHits[i].collider)) AddFaces(railHits[i].collider, origin, direction, range, false);
            }
            SortEdges();
            bool buried = false;
            var solid = new RailSolid();
            for (int i = 0; i < railEdges.Count; i++)
            {
                RailEdge edge = railEdges[i];
                if (edge.enters == buried) continue;
                buried = edge.enters;
                if (edge.enters)
                {
                    solid = new RailSolid { enter = edge.distance, entry = edge.collider, enterNormal = edge.normal };
                    continue;
                }
                solid.exit = edge.distance;
                solid.outlet = edge.collider;
                solid.exitNormal = edge.normal;
                railSolids.Add(solid);
            }
            if (!buried) return;
            solid.exit = range;
            solid.open = true;
            railSolids.Add(solid);
        }

        void MergeSolids()
        {
            railSolids.Sort((a, b) => a.enter.CompareTo(b.enter));
            int kept = 0;
            for (int i = 0; i < railSolids.Count; i++)
            {
                RailSolid next = railSolids[i];
                if (kept == 0 || next.enter > railSolids[kept - 1].exit + railMerge)
                {
                    railSolids[kept++] = next;
                    continue;
                }
                RailSolid joined = railSolids[kept - 1];
                if (next.exit <= joined.exit) continue;
                joined.exit = next.exit;
                joined.outlet = next.outlet;
                joined.exitNormal = next.exitNormal;
                joined.open = next.open;
                railSolids[kept - 1] = joined;
            }
            railSolids.RemoveRange(kept, railSolids.Count - kept);
        }

        static void RailVehicle(Projectile projectile, Contact contact, bool server)
        {
            if (!server) return;
            float amount = projectile.damage * Falloff(projectile.spec, projectile.traveled);
            DamageInfo info = new DamageInfo(amount, contact.point, contact.direction, DamageSource.Bullet).WithAttacker(projectile.spec.attackerKind, projectile.spec.ownerClientId, projectile.spec.weaponItem);
            DamageSystem.Apply(contact.damageable, info);
        }

        void MarkRail(ProjectileSpec spec, Vector3 origin, Vector3 direction, float limit)
        {
            for (int i = 0; i < railSolids.Count && i < railMarks; i++)
            {
                RailSolid solid = railSolids[i];
                if (solid.enter > limit) return;
                MarkRailFace(spec, solid.entry, origin + direction * solid.enter, solid.enterNormal, i == 0, i < 3);
                if (solid.open || solid.exit > limit) return;
                MarkRailFace(spec, solid.outlet, origin + direction * solid.exit, solid.exitNormal, false, false);
            }
        }

        void MarkRailFace(ProjectileSpec spec, Collider collider, Vector3 point, Vector3 normal, bool strong, bool loud)
        {
            StructurePiece piece = collider != null ? collider.GetComponentInParent<StructurePiece>() : null;
            ShotFx.Impact(ShotFx.Classify(collider, piece, point), point, normal, spec.damage, collider, loud && ImpactSoundReady(point));
            ArsenalLibrary fx = ArsenalLibrary.instance;
            if (fx != null) SpawnEffect(strong ? fx.railHit : fx.railPierce, point, normal, 1f);
            if (loud) Sfx.PlayAt(SfxId.ElectricArc, point, strong ? 0.9f : 0.6f, Random.Range(0.7f, 0.85f));
        }
    }
}
