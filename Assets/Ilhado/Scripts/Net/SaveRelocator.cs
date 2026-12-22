using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class SaveRelocator
    {
        const float joinDistance = 4.6f;
        const float joinHeight = 4.4f;
        const float attachDistance = 6f;
        const float buriedTolerance = 0.2f;
        const float boxMargin = 0.14f;
        const float searchRadius = 180f;
        const float searchStep = 4f;
        const float looseRadius = 48f;
        const float stiltCost = 6f;
        const float placeCost = 45f;
        const float placeMargin = 8f;
        const float hostileMargin = 12f;

        sealed class Part
        {
            public StructureSave save;
            public PieceKind kind;
            public Vector3 center;
            public Vector3 half;
            public Part below;
            public Cluster cluster;
            public Vector3 original;
            public bool settled;
        }

        sealed class Cluster
        {
            public readonly List<Part> parts = new List<Part>();
            public readonly List<Part> feet = new List<Part>();
            public Bounds bounds;
            public bool hasFoundation;
            public bool inCave;
        }

        readonly WorldSave world;
        readonly TerrainGenerator terrain;
        readonly PoiGenerator pois;
        readonly BuildingSystem building;
        readonly List<Part> parts = new List<Part>();
        readonly List<Cluster> clusters = new List<Cluster>();
        readonly Dictionary<string, Vector3> movedOwners = new Dictionary<string, Vector3>(StringComparer.OrdinalIgnoreCase);
        readonly Collider[] overlaps = new Collider[64];
        readonly RaycastHit[] hits = new RaycastHit[32];
        string obstacle = string.Empty;

        public static int lastMoved { get; private set; }
        public static int lastAdjusted { get; private set; }
        public static int lastStuck { get; private set; }

        SaveRelocator(WorldSave save)
        {
            world = save;
            terrain = Game.terrain;
            pois = Game.pois;
            building = Game.building;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            lastMoved = 0;
            lastAdjusted = 0;
            lastStuck = 0;
        }

        public static string Adapt(WorldSave save)
        {
            lastMoved = 0;
            lastAdjusted = 0;
            lastStuck = 0;
            var relocator = new SaveRelocator(save);
            relocator.Run();
            string origin = string.IsNullOrEmpty(save.importedFrom) ? "de uma versão antiga" : "da versão " + save.importedFrom;
            Debug.Log("[Save] Mundo " + origin + " adaptado ao mapa novo: " + lastAdjusted + " peças ajustadas, " + lastMoved + " bases mudaram de lugar, " + lastStuck + " ficaram sem lugar livre.");
            if (lastAdjusted == 0) return "Mundo " + origin + " aberto no mapa novo. Suas construções continuam no mesmo lugar.";
            string moved = lastMoved == 0 ? string.Empty : lastMoved == 1 ? " Uma base mudou de lugar porque a cidade cresceu ali." : " " + lastMoved + " bases mudaram de lugar porque a cidade cresceu ali.";
            return "Mundo " + origin + ": encaixamos " + (lastAdjusted == 1 ? "uma construção" : lastAdjusted + " construções") + " no mapa novo, sem perder nada." + moved;
        }

        void Run()
        {
            Physics.SyncTransforms();
            Collect();
            BuildClusters();
            var playerClusters = new Dictionary<PlayerSave, Cluster>();
            foreach (PlayerSave player in world.players)
            {
                Cluster home = clusters.Find(cluster => Contains(cluster.bounds, player.position, 1f));
                if (home != null) playerClusters[player] = home;
            }
            foreach (Cluster cluster in clusters)
            {
                Vector3 offset = Settle(cluster);
                foreach (KeyValuePair<PlayerSave, Cluster> pair in playerClusters)
                {
                    if (pair.Value == cluster) pair.Key.position += offset;
                }
            }
            parts.Sort((a, b) => a.original.y.CompareTo(b.original.y));
            foreach (Part part in parts)
            {
                if (!part.settled) SettleLoose(part);
            }
            foreach (Part part in parts)
            {
                if ((part.save.position - part.original).sqrMagnitude > 0.0004f) lastAdjusted++;
            }
            foreach (PlayerSave player in world.players)
            {
                if (!playerClusters.ContainsKey(player)) FreePlayer(player);
                if (movedOwners.TryGetValue(player.name, out Vector3 delta)) player.pendingNotice = Describe(delta);
            }
        }

        void Collect()
        {
            BuildCatalog catalog = building.catalog;
            foreach (StructureSave save in world.structures)
            {
                BuildPiece piece = catalog != null ? catalog.Find(save.pieceId) : null;
                StructurePiece template = piece != null && piece.prefab != null ? piece.prefab.GetComponent<StructurePiece>() : null;
                if (template == null) continue;
                parts.Add(new Part { save = save, kind = piece.kind, center = template.boundsCenter, half = template.boundsSize * 0.5f, original = save.position });
            }
        }

        void BuildClusters()
        {
            var queue = new Queue<Part>();
            foreach (Part seed in parts)
            {
                if (seed.kind == PieceKind.Placeable || seed.cluster != null) continue;
                var cluster = new Cluster();
                clusters.Add(cluster);
                seed.cluster = cluster;
                queue.Enqueue(seed);
                while (queue.Count > 0)
                {
                    Part current = queue.Dequeue();
                    cluster.parts.Add(current);
                    foreach (Part other in parts)
                    {
                        if (other.cluster != null || other.kind == PieceKind.Placeable || !Near(current, other, joinDistance)) continue;
                        other.cluster = cluster;
                        queue.Enqueue(other);
                    }
                }
            }
            foreach (Part part in parts)
            {
                if (part.kind != PieceKind.Placeable) continue;
                part.below = FindBelow(part);
                Part anchor = null;
                float best = attachDistance;
                foreach (Part other in parts)
                {
                    if (other.kind == PieceKind.Placeable || !Near(part, other, best)) continue;
                    best = Flat(part.original, other.original);
                    anchor = other;
                }
                if (anchor == null) continue;
                part.cluster = anchor.cluster;
                part.cluster.parts.Add(part);
            }
            foreach (Cluster cluster in clusters) Measure(cluster);
            clusters.Sort((a, b) => b.parts.Count.CompareTo(a.parts.Count));
        }

        void Measure(Cluster cluster)
        {
            float lowest = float.MaxValue;
            bool first = true;
            foreach (Part part in cluster.parts)
            {
                if (part.kind == PieceKind.Foundation) cluster.hasFoundation = true;
                if (part.kind != PieceKind.Placeable) lowest = Mathf.Min(lowest, part.original.y);
                Bounds box = Box(part, part.original);
                if (first) cluster.bounds = box;
                else cluster.bounds.Encapsulate(box);
                first = false;
            }
            foreach (Part part in cluster.parts)
            {
                if (cluster.hasFoundation ? part.kind == PieceKind.Foundation : part.kind != PieceKind.Placeable && part.original.y < lowest + 0.5f) cluster.feet.Add(part);
            }
            cluster.inCave = cluster.feet.Exists(foot => terrain.IsInsideCave(foot.original + Vector3.up * 0.5f));
        }

        Part FindBelow(Part part)
        {
            Part best = null;
            foreach (Part other in parts)
            {
                if (other == part) continue;
                float height = part.original.y - other.original.y;
                if (other.kind == PieceKind.Foundation || other.kind == PieceKind.Floor)
                {
                    Vector3 local = Quaternion.Inverse(other.save.rotation) * (part.original - other.original);
                    if (Mathf.Abs(local.x) < 1.7f && Mathf.Abs(local.z) < 1.7f && Mathf.Abs(height) < 0.25f) return other;
                }
                else if (other.kind == PieceKind.Placeable && height > 0.2f && height < 1.8f && Flat(part.original, other.original) < 0.75f && (best == null || other.original.y > best.original.y)) best = other;
            }
            return best;
        }

        Vector3 Settle(Cluster cluster)
        {
            Vector3 offset = Vector3.zero;
            bool fits = FitsHere(cluster, out float lift);
            obstacle = "telhado";
            bool hostile = IsHostile(cluster.bounds.center, 0f);
            bool stays = fits && !hostile && IsFree(cluster, new Vector3(0f, lift, 0f));
            string blocker = obstacle;
            if (stays) offset.y = lift;
            else if (Search(cluster, out Vector3 found))
            {
                offset = found;
                lastMoved++;
            }
            else
            {
                offset.y = lift;
                lastStuck++;
            }
            foreach (Part part in cluster.parts)
            {
                part.save.position = part.original + offset;
                if (!Grounded(part))
                {
                    part.settled = true;
                    continue;
                }
                part.save.position.y = SurfaceBelow(part.save.position, part.save.position.y);
            }
            if (offset != Vector3.zero) Debug.Log("[Save] Base de " + cluster.parts.Count + " peças em " + cluster.bounds.center + ": " + (hostile ? "virou território inimigo" : !fits ? "o terreno mudou" : !stays ? "tem uma construção no lugar (" + blocker + ")" : "acertada na altura") + ", deslocada " + offset + ".");
            cluster.bounds.center += offset;
            if (new Vector2(offset.x, offset.z).sqrMagnitude > 1f)
            {
                foreach (Part part in cluster.parts)
                {
                    if (!string.IsNullOrEmpty(part.save.ownerName)) movedOwners[part.save.ownerName] = offset;
                }
            }
            return offset;
        }

        static bool Grounded(Part part)
        {
            Part current = part;
            for (int guard = 0; guard < 8 && current.kind == PieceKind.Placeable; guard++)
            {
                if (current.below == null) return true;
                current = current.below;
            }
            return false;
        }

        bool FitsHere(Cluster cluster, out float lift)
        {
            float minimum = float.MinValue;
            float maximum = float.MaxValue;
            float wanted = float.MinValue;
            foreach (Part foot in cluster.feet)
            {
                Sample(foot.original, foot.save.rotation, foot.original.y, out float lowest, out float highest);
                minimum = Mathf.Max(minimum, highest - buriedTolerance - foot.original.y);
                wanted = Mathf.Max(wanted, highest + 0.12f - foot.original.y);
                if (cluster.hasFoundation) maximum = Mathf.Min(maximum, lowest + BuildingSystem.foundationThickness + building.maxStiltLength - foot.original.y);
            }
            lift = minimum <= 0f && maximum >= 0f ? 0f : wanted;
            return lift <= maximum;
        }

        bool Search(Cluster cluster, out Vector3 best)
        {
            best = Vector3.zero;
            float bestCost = float.MaxValue;
            for (float radius = searchStep; radius <= searchRadius && radius < bestCost; radius += searchStep)
            {
                int turns = Mathf.Clamp(Mathf.CeilToInt(radius * 2f * Mathf.PI / searchStep), 8, 40);
                for (int turn = 0; turn < turns; turn++)
                {
                    float angle = turn * Mathf.PI * 2f / turns;
                    var offset = new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);
                    if (!FitsAt(cluster, ref offset, out float stilts)) continue;
                    float cost = radius + stilts * stiltCost;
                    if (cost >= bestCost) continue;
                    if (pois != null && pois.IsInsidePoi(cluster.bounds.center + offset, placeMargin + Mathf.Max(cluster.bounds.extents.x, cluster.bounds.extents.z))) cost += placeCost;
                    if (cost >= bestCost || !IsFree(cluster, offset) || !IsAllowed(cluster, offset)) continue;
                    bestCost = cost;
                    best = offset;
                }
            }
            return bestCost < float.MaxValue;
        }

        bool FitsAt(Cluster cluster, ref Vector3 offset, out float stilts)
        {
            stilts = 0f;
            float wanted = float.MinValue;
            float floor = float.MaxValue;
            foreach (Part foot in cluster.feet)
            {
                Vector3 position = foot.original + offset;
                Sample(position, foot.save.rotation, cluster.inCave ? foot.original.y : float.MaxValue, out float lowest, out float highest);
                if (!cluster.inCave && lowest < terrain.seaLevel + 0.3f) return false;
                wanted = Mathf.Max(wanted, highest + 0.12f - foot.original.y);
                floor = Mathf.Min(floor, lowest - foot.original.y);
            }
            stilts = Mathf.Max(0f, wanted - floor - BuildingSystem.foundationThickness);
            if (stilts > building.maxStiltLength) return false;
            offset.y = wanted;
            return true;
        }

        bool IsAllowed(Cluster cluster, Vector3 offset)
        {
            foreach (Part foot in cluster.feet)
            {
                Vector3 position = foot.original + offset;
                Vector3 inside = terrain.ClampToBounds(position);
                if (Flat(inside, position) > 0.5f || terrain.IsInsideCave(position + Vector3.up * 0.5f) != cluster.inCave) return false;
                if (pois == null) continue;
                if (pois.IsSafeZone(position) || IsHostile(position, hostileMargin)) return false;
            }
            Bounds area = cluster.bounds;
            area.center += offset;
            area.Expand(0.6f);
            foreach (Cluster other in clusters)
            {
                if (other != cluster && other.bounds.Intersects(area)) return false;
            }
            return true;
        }

        bool IsHostile(Vector3 position, float margin)
        {
            if (pois == null) return false;
            foreach (PoiInfo place in pois.pois)
            {
                bool hostile = place.kind == PoiKind.Camp || place.kind == PoiKind.Military || place.kind == PoiKind.Outpost || place.kind == PoiKind.BossArena || place.kind == PoiKind.DeadZone;
                if (hostile && Flat(place.position, position) < place.radius + margin) return true;
            }
            return false;
        }

        bool IsFree(Cluster cluster, Vector3 offset)
        {
            foreach (Part foot in cluster.feet)
            {
                if (Covered(foot.original + offset)) return false;
            }
            foreach (Part part in cluster.parts)
            {
                if (!Grounded(part) && Blocked(part, part.original + offset, 0f, false)) return false;
            }
            return true;
        }

        bool Covered(Vector3 position)
        {
            int count = Physics.RaycastNonAlloc(new Ray(position + Vector3.up * 60f, Vector3.down), hits, 59.5f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (IsPlaceCollider(hits[i].collider)) return true;
            }
            return false;
        }

        bool Blocked(Part part, Vector3 position, float raise, bool crates)
        {
            Vector3 half = part.half - Vector3.one * boxMargin;
            half = Vector3.Max(half, Vector3.one * 0.05f);
            half.y = Mathf.Max(0.05f, half.y - raise * 0.5f);
            Vector3 middle = position + part.save.rotation * part.center + Vector3.up * (raise * 0.5f);
            if (part.kind == PieceKind.Foundation)
            {
                half = new Vector3(BuildingSystem.halfCell - 0.1f, 1f, BuildingSystem.halfCell - 0.1f);
                middle = position + Vector3.up * 1.15f;
            }
            int count = Physics.OverlapBoxNonAlloc(middle, half, overlaps, part.save.rotation, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (!IsPlaceCollider(overlaps[i]) && !(crates && overlaps[i].GetComponentInParent<LootCrate>() != null)) continue;
                obstacle = overlaps[i].name;
                return true;
            }
            return false;
        }

        bool IsPlaceCollider(Collider collider) => collider != null && pois != null && collider.transform.IsChildOf(pois.transform);

        void SettleLoose(Part part)
        {
            part.settled = true;
            Part support = part.below;
            if (support != null && support.settled)
            {
                part.save.position = part.original + (support.save.position - support.original);
                return;
            }
            Vector3 position = part.save.position;
            position.y = SurfaceBelow(position, position.y);
            if (Blocked(part, position, 0.12f, true) || Occupied(part, position))
            {
                if (SearchLoose(part, position, out Vector3 found)) position = found;
                else lastStuck++;
            }
            part.save.position = position;
            Vector3 moved = position - part.original;
            if (Flat(position, part.original) > 1f && !string.IsNullOrEmpty(part.save.ownerName) && !movedOwners.ContainsKey(part.save.ownerName)) movedOwners[part.save.ownerName] = moved;
        }

        bool SearchLoose(Part part, Vector3 from, out Vector3 found)
        {
            for (float radius = 1f; radius <= looseRadius; radius += radius < 8f ? 1f : 2f)
            {
                int turns = Mathf.Clamp(Mathf.CeilToInt(radius * 4f), 8, 32);
                for (int turn = 0; turn < turns; turn++)
                {
                    float angle = turn * Mathf.PI * 2f / turns;
                    found = from + new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);
                    Sample(found, part.save.rotation, from.y, out float lowest, out float highest);
                    if (highest - lowest > 0.9f || lowest < terrain.seaLevel + 0.1f) continue;
                    found.y = SurfaceBelow(found, terrain.GroundHeight(found.x, found.z, from.y));
                    if (!Covered(found) && !Blocked(part, found, 0.12f, true) && !Occupied(part, found)) return true;
                }
            }
            found = from;
            return false;
        }

        bool Occupied(Part part, Vector3 position)
        {
            Bounds box = Box(part, position);
            box.Expand(-0.2f);
            foreach (Part other in parts)
            {
                if (other == part || !other.settled || other == part.below) continue;
                if ((other.save.position - position).sqrMagnitude > 36f || !Box(other, other.save.position).Intersects(box)) continue;
                if (other.kind != PieceKind.Foundation && other.kind != PieceKind.Floor || Mathf.Abs(other.save.position.y - position.y) > 0.3f) return true;
            }
            return false;
        }

        float SurfaceBelow(Vector3 position, float reference)
        {
            float ground = terrain.GroundHeight(position.x, position.z, reference);
            float best = ground;
            float from = Mathf.Max(reference, ground) + 0.6f;
            int count = Physics.RaycastNonAlloc(new Ray(new Vector3(position.x, from, position.z), Vector3.down), hits, from - ground + 0.1f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].collider.GetComponentInParent<ResourceNode>() == null && hits[i].collider.GetComponentInParent<LootCrate>() == null) best = Mathf.Max(best, hits[i].point.y);
            }
            return best;
        }

        void Sample(Vector3 center, Quaternion rotation, float reference, out float lowest, out float highest)
        {
            lowest = float.MaxValue;
            highest = float.MinValue;
            for (int x = -2; x <= 2; x++)
            {
                for (int z = -2; z <= 2; z++)
                {
                    Vector3 corner = center + rotation * new Vector3(x * 0.7f, 0f, z * 0.7f);
                    float height = terrain.GroundHeight(corner.x, corner.z, reference);
                    lowest = Mathf.Min(lowest, height);
                    highest = Mathf.Max(highest, height);
                }
            }
        }

        void FreePlayer(PlayerSave player)
        {
            if (!InsideWall(player.position)) return;
            Vector3 from = player.position;
            for (float radius = 1f; radius <= looseRadius; radius += 1f)
            {
                for (int turn = 0; turn < 16; turn++)
                {
                    float angle = turn * Mathf.PI / 8f;
                    Vector3 position = from + new Vector3(Mathf.Sin(angle) * radius, 0f, Mathf.Cos(angle) * radius);
                    position.y = terrain.GroundHeight(position.x, position.z, from.y) + 0.1f;
                    if (position.y < terrain.seaLevel || Covered(position) || InsideWall(position)) continue;
                    player.position = position;
                    return;
                }
            }
        }

        bool InsideWall(Vector3 feet)
        {
            int count = Physics.OverlapCapsuleNonAlloc(feet + Vector3.up * 0.6f, feet + Vector3.up * 1.5f, 0.28f, overlaps, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (IsPlaceCollider(overlaps[i])) return true;
            }
            return false;
        }

        static string Describe(Vector3 delta)
        {
            string[] winds = { "norte", "nordeste", "leste", "sudeste", "sul", "sudoeste", "oeste", "noroeste" };
            int wind = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(delta.x, delta.z) * Mathf.Rad2Deg, 360f) / 45f) % 8;
            return "As cidades mudaram nesta versão, então sua base foi levada inteira " + Mathf.RoundToInt(new Vector2(delta.x, delta.z).magnitude) + " m para o " + winds[wind] + ". Nada foi perdido.";
        }

        static bool Near(Part a, Part b, float distance) => Mathf.Abs(a.original.y - b.original.y) < joinHeight && Flat(a.original, b.original) < distance;

        static bool Contains(Bounds bounds, Vector3 point, float margin)
        {
            bounds.Expand(margin * 2f);
            return bounds.Contains(point);
        }

        static Bounds Box(Part part, Vector3 position)
        {
            Quaternion rotation = part.save.rotation;
            Vector3 right = rotation * new Vector3(part.half.x, 0f, 0f);
            Vector3 forward = rotation * new Vector3(0f, 0f, part.half.z);
            var extents = new Vector3(Mathf.Abs(right.x) + Mathf.Abs(forward.x), part.half.y, Mathf.Abs(right.z) + Mathf.Abs(forward.z));
            return new Bounds(position + rotation * part.center, extents * 2f);
        }

        static float Flat(Vector3 a, Vector3 b)
        {
            float x = a.x - b.x;
            float z = a.z - b.z;
            return Mathf.Sqrt(x * x + z * z);
        }
    }
}
