using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class DamageSystem
    {
        sealed class BlastScratch
        {
            public Collider[] buffer = new Collider[overlapSize];
            public readonly List<BlastTarget> targets = new List<BlastTarget>();
            public readonly Dictionary<Component, int> known = new Dictionary<Component, int>();
        }

        struct Cover
        {
            public StructurePiece piece;
            public bool plant;
        }

        struct BlastTarget
        {
            public IDamageable target;
            public Component component;
            public StructurePiece piece;
            public bool structure;
            public float share;
            public Vector3 point;
        }

        const int overlapSize = 512;
        const float coverSkin = 0.03f;
        const float coverLift = 0.04f;
        const float coverMargin = 0.06f;
        const float probeReach = 0.42f;
        public const float leastStructureHit = 0.02f;

        static readonly BlastScratch mainScratch = new BlastScratch();
        static readonly List<BlastScratch> deepScratch = new List<BlastScratch>();
        static readonly Dictionary<Collider, Cover> covers = new Dictionary<Collider, Cover>(128);
        static bool collecting;
        static readonly RaycastHit[] coverHits = new RaycastHit[32];
        static readonly Collider[] touching = new Collider[16];
        static readonly List<Vector3> slabVertices = new List<Vector3>();
        static readonly List<int> slabTriangles = new List<int>();

        static readonly Vector3[] probes =
        {
            Vector3.zero,
            new Vector3(0f, probeReach, 0f),
            new Vector3(0f, -probeReach, 0f),
            new Vector3(probeReach, 0f, 0f),
            new Vector3(-probeReach, 0f, 0f),
            new Vector3(0f, 0f, probeReach),
            new Vector3(0f, 0f, -probeReach),
            new Vector3(probeReach, probeReach, probeReach),
            new Vector3(-probeReach, probeReach, probeReach),
            new Vector3(probeReach, probeReach, -probeReach),
            new Vector3(-probeReach, probeReach, -probeReach),
            new Vector3(probeReach, -probeReach, probeReach),
            new Vector3(-probeReach, -probeReach, probeReach),
            new Vector3(probeReach, -probeReach, -probeReach),
            new Vector3(-probeReach, -probeReach, -probeReach)
        };

        static void Detonate(Blast blast, BlastScratch scratch)
        {
            Vector3 center = blast.center;
            float radius = blast.radius;
            int count = Physics.OverlapSphereNonAlloc(center, radius, scratch.buffer, explosionMask, QueryTriggerInteraction.Ignore);
            if (count == scratch.buffer.Length)
            {
                scratch.buffer = new Collider[count * 2];
                count = Physics.OverlapSphereNonAlloc(center, radius, scratch.buffer, explosionMask, QueryTriggerInteraction.Ignore);
            }
            covers.Clear();
            collecting = true;
            Collect(blast, scratch, count);
            collecting = false;
            for (int i = 0; i < scratch.targets.Count; i++)
            {
                BlastTarget entry = scratch.targets[i];
                if (entry.share <= 0f || entry.component == null || !entry.target.isAlive) continue;
                float amount = AirstrikeSystem.Limit(entry.component, (entry.structure ? blast.structureDamage : blast.damage) * entry.share);
                if (entry.piece != null && blast.pieceLimit != null) amount = blast.pieceLimit(entry.piece, amount);
                if (amount < (entry.structure ? leastStructureHit : 0.5f)) continue;
                Vector3 push = entry.point - center;
                DamageInfo info = blast.template;
                info.amount = amount;
                info.point = entry.point;
                info.direction = push.sqrMagnitude > 0.0001f ? push.normalized : Vector3.up;
                Apply(entry.target, info);
            }
            if (WorldDoors.instance != null) WorldDoors.instance.ServerBlast(center, radius, blast.structureDamage, blast.template);
        }

        static BlastScratch ScratchAt(int depth)
        {
            if (depth <= 0) return mainScratch;
            while (deepScratch.Count < depth) deepScratch.Add(new BlastScratch());
            return deepScratch[depth - 1];
        }

        static void Collect(Blast blast, BlastScratch scratch, int count)
        {
            Vector3 center = blast.center;
            float radius = blast.radius;
            List<BlastTarget> targets = scratch.targets;
            targets.Clear();
            scratch.known.Clear();
            Vector3 origin = ClearOf(center);
            for (int i = 0; i < count; i++)
            {
                Collider collider = scratch.buffer[i];
                if (collider == null) continue;
                IDamageable target = collider.GetComponentInParent<IDamageable>();
                var component = target as Component;
                if (component == null || !target.isAlive) continue;
                if (!scratch.known.TryGetValue(component, out int index))
                {
                    bool structure = IsStructure(component);
                    if (structure ? blast.sparePieces || blast.structureDamage <= 0f : blast.damage <= 0f) continue;
                    index = targets.Count;
                    scratch.known[component] = index;
                    targets.Add(new BlastTarget { target = target, component = component, piece = component as StructurePiece, structure = structure });
                }
                BlastTarget entry = targets[index];
                Bounds bounds = collider.bounds;
                Vector3 closest = entry.piece != null ? Closest(collider, center) : bounds.ClosestPoint(center);
                float share = 1f - Vector3.Distance(center, closest) / radius;
                if (share <= entry.share) continue;
                if (entry.piece != null ? !Reaches(origin, closest, entry.piece, null) : !entry.structure && Covered(origin, bounds)) continue;
                entry.share = share;
                entry.point = closest;
                targets[index] = entry;
            }
            for (int i = 0; i < targets.Count; i++)
            {
                BlastTarget entry = targets[i];
                if (entry.share > 0f || entry.piece == null || !Probe(origin, entry.piece, radius, null, out Vector3 seen)) continue;
                entry.share = 1f - Vector3.Distance(center, seen) / radius;
                entry.point = seen;
                targets[i] = entry;
            }
        }

        public static bool Exposed(Vector3 from, StructurePiece piece, StructurePiece source = null)
        {
            if (piece == null) return false;
            if (source == null) from = ClearOf(from);
            Collider[] parts = piece.colliders;
            for (int i = 0; parts != null && i < parts.Length; i++)
            {
                if (parts[i] != null && parts[i].enabled && Reaches(from, Closest(parts[i], from), piece, source)) return true;
            }
            return Probe(from, piece, float.MaxValue, source, out _);
        }

        public static bool Exposed(Vector3 from, Bounds bounds) => !Covered(ClearOf(from), bounds);

        static bool Probe(Vector3 from, StructurePiece piece, float radius, StructurePiece source, out Vector3 seen)
        {
            seen = Vector3.zero;
            float best = radius;
            bool found = false;
            for (int i = 0; i < probes.Length; i++)
            {
                Vector3 point = piece.transform.TransformPoint(piece.boundsCenter + Vector3.Scale(probes[i], piece.boundsSize));
                float distance = Vector3.Distance(from, point);
                if (distance >= best || !Reaches(from, point, piece, source)) continue;
                best = distance;
                seen = point;
                found = true;
            }
            return found;
        }

        static Vector3 Closest(Collider collider, Vector3 point)
        {
            var mesh = collider as MeshCollider;
            return mesh != null && !mesh.convex ? collider.bounds.ClosestPoint(point) : collider.ClosestPoint(point);
        }

        static bool Reaches(Vector3 from, Vector3 to, StructurePiece target, StructurePiece source)
        {
            Vector3 path = to - from;
            float distance = path.magnitude;
            if (distance <= coverMargin) return true;
            int count = Physics.RaycastNonAlloc(from, path / distance, coverHits, distance - coverMargin, coverMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (Shields(coverHits[i].collider, target, source)) return false;
            }
            return true;
        }

        static bool Shields(Collider collider, StructurePiece target, StructurePiece source)
        {
            if (collider == null) return false;
            if (!collecting || !covers.TryGetValue(collider, out Cover cover))
            {
                cover = new Cover { piece = collider.GetComponentInParent<StructurePiece>() };
                cover.plant = cover.piece == null && collider.GetComponentInParent<ResourceNode>() != null;
                if (collecting) covers[collider] = cover;
            }
            StructurePiece piece = cover.piece;
            if (piece != null) return piece != target && piece != source && piece.isAlive && piece.kind != PieceKind.Placeable;
            return !cover.plant;
        }

        static bool ClearOfSlab(MeshCollider slab, ref Vector3 center)
        {
            StructurePiece piece = slab.convex ? slab.GetComponentInParent<StructurePiece>() : null;
            if (piece == null || !piece.isAlive || piece.kind == PieceKind.Placeable) return false;
            Mesh mesh = slab.sharedMesh;
            if (mesh == null || !mesh.isReadable) return false;
            mesh.GetVertices(slabVertices);
            mesh.GetTriangles(slabTriangles, 0);
            Vector3 local = slab.transform.InverseTransformPoint(center);
            float depth = float.MaxValue;
            Vector3 exit = Vector3.zero;
            for (int i = 0; i < slabTriangles.Count; i += 3)
            {
                Vector3 corner = slabVertices[slabTriangles[i]];
                Vector3 normal = Vector3.Cross(slabVertices[slabTriangles[i + 1]] - corner, slabVertices[slabTriangles[i + 2]] - corner).normalized;
                float inside = Vector3.Dot(corner - local, normal);
                if (inside >= depth) continue;
                depth = inside;
                exit = normal;
            }
            center = slab.transform.TransformPoint(local + exit * (depth + coverLift));
            return true;
        }

        static Vector3 ClearOf(Vector3 center)
        {
            int count = Physics.OverlapSphereNonAlloc(center, coverSkin, touching, Layers.structureMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (touching[i] is MeshCollider slab && ClearOfSlab(slab, ref center)) return center;
                var box = touching[i] as BoxCollider;
                StructurePiece piece = box != null ? box.GetComponentInParent<StructurePiece>() : null;
                if (piece == null || !piece.isAlive || piece.kind == PieceKind.Placeable) continue;
                Vector3 local = box.transform.InverseTransformPoint(center) - box.center;
                Vector3 half = box.size * 0.5f;
                int axis = 0;
                float depth = float.MaxValue;
                for (int k = 0; k < 3; k++)
                {
                    float inside = half[k] - Mathf.Abs(local[k]);
                    if (inside >= depth) continue;
                    depth = inside;
                    axis = k;
                }
                local[axis] = (local[axis] < 0f ? -1f : 1f) * (half[axis] + coverLift);
                return box.transform.TransformPoint(local + box.center);
            }
            return center;
        }
    }
}
