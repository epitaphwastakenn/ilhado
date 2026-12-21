using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum BossSurface : byte
    {
        Ignore,
        Terrain,
        Tree,
        Rock,
        Structure,
        Solid,
        Thin
    }

    [NoAutoStaticsCleanup]
    public static class BossWorld
    {
        public const int surfaceMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;
        public const float supportNormal = 0.55f;
        public const float seaFloorDepth = 1.5f;
        const float thinLimit = 0.9f;

        static readonly Dictionary<Collider, BossSurface> classes = new Dictionary<Collider, BossSurface>(2048);
        static readonly Dictionary<Collider, StructurePiece> pieces = new Dictionary<Collider, StructurePiece>(256);
        static readonly Dictionary<Collider, ResourceNode> nodes = new Dictionary<Collider, ResourceNode>(512);
        static readonly RaycastHit[] rayHits = new RaycastHit[32];
        static int cachedGeneration = -1;
        static TerrainGenerator cachedTerrain;

        public static bool ready => Game.terrain != null && Game.terrain.isGenerated;

        public static float TerrainHeight(Vector3 point)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return point.y;
            return Mathf.Max(terrain.GetHeight(point.x, point.z), terrain.seaLevel - seaFloorDepth);
        }

        public static float SurfaceHeight(Vector3 point, float lift)
        {
            float floor = TerrainHeight(point);
            return TryElevated(point, lift, floor, out float raised) ? raised : floor;
        }

        public static bool TryElevated(Vector3 point, float lift, float floor, out float height)
        {
            height = floor;
            if (!ready) return false;
            float top = Mathf.Max(point.y, floor) + lift;
            float length = top - floor + 0.05f;
            if (length <= 0.05f) return false;
            int count = Physics.RaycastNonAlloc(new Vector3(point.x, top, point.z), Vector3.down, rayHits, length, surfaceMask, QueryTriggerInteraction.Ignore);
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = rayHits[i];
                float y = hit.point.y;
                if (y <= height + 0.02f || hit.normal.y < supportNormal) continue;
                if (!IsSupport(Classify(hit.collider))) continue;
                height = y;
                found = true;
            }
            return found;
        }

        public static float ObstacleTop(Vector3 point, float fromHeight, float floor)
        {
            if (!ready || fromHeight <= floor) return floor;
            int count = Physics.RaycastNonAlloc(new Vector3(point.x, fromHeight, point.z), Vector3.down, rayHits, fromHeight - floor + 0.05f, surfaceMask, QueryTriggerInteraction.Ignore);
            float best = floor;
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = rayHits[i];
                if (hit.point.y <= best) continue;
                BossSurface kind = Classify(hit.collider);
                if (kind == BossSurface.Ignore || kind == BossSurface.Terrain || kind == BossSurface.Tree) continue;
                best = hit.point.y;
            }
            return best;
        }

        public static bool IsSupport(BossSurface kind) => kind == BossSurface.Solid || kind == BossSurface.Rock || kind == BossSurface.Structure;

        public static bool IsStatic(BossSurface kind) => kind == BossSurface.Solid || kind == BossSurface.Rock || kind == BossSurface.Thin;

        public static BossSurface Classify(Collider collider)
        {
            if (collider == null) return BossSurface.Ignore;
            Refresh();
            if (classes.TryGetValue(collider, out BossSurface known)) return known;
            BossSurface value = Resolve(collider);
            classes[collider] = value;
            return value;
        }

        public static StructurePiece PieceOf(Collider collider)
        {
            if (collider == null) return null;
            Refresh();
            if (pieces.TryGetValue(collider, out StructurePiece piece) && piece != null) return piece;
            piece = collider.GetComponentInParent<StructurePiece>();
            if (piece != null) pieces[collider] = piece;
            return piece;
        }

        public static ResourceNode NodeOf(Collider collider)
        {
            if (collider == null) return null;
            Refresh();
            if (nodes.TryGetValue(collider, out ResourceNode node) && node != null) return node;
            node = collider.GetComponentInParent<ResourceNode>();
            if (node != null) nodes[collider] = node;
            return node;
        }

        static BossSurface Resolve(Collider collider)
        {
            if (collider.isTrigger) return BossSurface.Ignore;
            int layer = collider.gameObject.layer;
            if (layer == Layers.boss || layer == Layers.player || layer == Layers.enemy || layer == Layers.item || layer == Layers.viewModel) return BossSurface.Ignore;
            if (layer == Layers.structure)
            {
                StructurePiece piece = collider.GetComponentInParent<StructurePiece>();
                if (piece == null) return BossSurface.Solid;
                pieces[collider] = piece;
                return BossSurface.Structure;
            }
            ResourceNode node = collider.GetComponentInParent<ResourceNode>();
            if (node != null)
            {
                if (node.kind == ResourceKind.Berry) return BossSurface.Ignore;
                nodes[collider] = node;
                return node.kind == ResourceKind.Wood ? BossSurface.Tree : BossSurface.Rock;
            }
            if (collider.GetComponentInParent<BossBase>() != null) return BossSurface.Ignore;
            if (collider is MeshCollider || collider is TerrainCollider)
            {
                TerrainGenerator terrain = Game.terrain;
                if (terrain != null && collider.transform.parent == terrain.transform) return BossSurface.Terrain;
                Vector3 size = collider.bounds.size;
                if (size.x > 40f || size.z > 40f) return BossSurface.Terrain;
            }
            return IsThin(collider) ? BossSurface.Thin : BossSurface.Solid;
        }

        static bool IsThin(Collider collider)
        {
            Transform frame = collider.transform;
            if (Mathf.Abs(frame.up.y) < 0.7f) return false;
            Vector3 scale = frame.lossyScale;
            switch (collider)
            {
                case BoxCollider box:
                    return Mathf.Min(Mathf.Abs(box.size.x * scale.x), Mathf.Abs(box.size.z * scale.z)) < thinLimit;
                case CapsuleCollider capsule:
                    return capsule.direction == 1 && capsule.radius * 2f * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z)) < thinLimit;
                case SphereCollider sphere:
                    return sphere.radius * 2f * Mathf.Abs(scale.x) < thinLimit * 0.5f;
                default:
                    return false;
            }
        }

        static void Refresh()
        {
            TerrainGenerator terrain = Game.terrain;
            int generation = terrain != null ? terrain.generation : -1;
            if (generation == cachedGeneration && terrain == cachedTerrain) return;
            cachedGeneration = generation;
            cachedTerrain = terrain;
            classes.Clear();
            pieces.Clear();
            nodes.Clear();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            classes.Clear();
            pieces.Clear();
            nodes.Clear();
            cachedGeneration = -1;
            cachedTerrain = null;
        }
    }
}
