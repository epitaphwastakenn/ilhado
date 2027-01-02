using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class BuildingSystem
    {
        const int bodyMask = Layers.playerMask | Layers.enemyMask | Layers.bossMask | Layers.vehicleMask | Layers.vehicleHullMask;
        const float natureReach = 2.6f;
        const float groundPoke = 0.2f;
        const float rockStep = 0.9f;
        const int minimumOpenSamples = 3;
        const float looseReach = 2.3f;

        SaveSystem watchedSave;

        public static bool canGrief => DamageSystem.pvpEnabled;

        public bool IsBuiltNear(Vector3 position, float radius)
        {
            QueryNearby(position, radius, supportScratch);
            return supportScratch.Count > 0;
        }

        internal static bool IsBarrier(Collider collider) => !IsTerrainCollider(collider) && !IsNature(collider);

        static bool IsNature(Collider collider)
        {
            if (collider == null) return false;
            if (collider.GetComponentInParent<ResourceNode>() != null) return true;
            return Game.terrain != null && Game.terrain.IsCaveCollider(collider) && collider.GetComponentInParent<ContainerBase>() == null;
        }

        static string Obstacle(Collider collider)
        {
            int layer = collider.gameObject.layer;
            if (layer == Layers.player || layer == Layers.enemy || layer == Layers.boss) return "Tem alguém no caminho";
            if (layer == Layers.vehicle || layer == Layers.vehicleHull) return "Tem um veículo no caminho";
            if (layer == Layers.structure) return null;
            if (collider.GetComponentInParent<ContainerBase>() != null) return "Tem uma caixa no caminho";
            return collider.GetComponentInParent<WorldDoor>() != null ? "Tem uma porta no caminho" : null;
        }

        void WatchSave(bool watch)
        {
            if (watchedSave != null)
            {
                watchedSave.capturing -= DeathBag.CaptureAll;
                watchedSave.restored -= DeathBag.RestoreAll;
                watchedSave.capturing -= WorldItem.CaptureServed;
                watchedSave.restored -= WorldItem.RestoreServed;
            }
            watchedSave = watch ? Game.save : null;
            if (watchedSave == null) return;
            watchedSave.capturing += DeathBag.CaptureAll;
            watchedSave.restored += DeathBag.RestoreAll;
            watchedSave.capturing += WorldItem.CaptureServed;
            watchedSave.restored += WorldItem.RestoreServed;
        }

        static void DropLoose(Vector3 origin, float height)
        {
            for (int i = DeathBag.all.Count - 1; i >= 0; i--)
            {
                DeathBag bag = DeathBag.all[i];
                if (bag != null && bag.IsSpawned && Hangs(bag.transform.position, origin, height)) bag.ServerFall();
            }
            for (int i = WorldItem.all.Count - 1; i >= 0; i--)
            {
                WorldItem item = WorldItem.all[i];
                if (item != null && item.IsSpawned && Hangs(item.transform.position, origin, height)) item.ServerFall();
            }
        }

        static bool Hangs(Vector3 place, Vector3 origin, float height)
        {
            float above = place.y - origin.y;
            if (above < -0.4f || above > height || HorizontalDistance(place, origin) > looseReach) return false;
            return ItemPrefabs.GroundPoint(place + Vector3.down * 0.55f).y < place.y - 0.25f;
        }

        void CaptureTrees(List<StructureSave> saves)
        {
            TerrainGenerator terrain = Game.terrain;
            if (saves.Count == 0 || terrain == null || !terrain.isGenerated) return;
            SyncPhysics();
            IReadOnlyList<ResourceNode> nodes = terrain.resourceNodes;
            for (int i = 0; i < nodes.Count; i++)
            {
                ResourceNode node = nodes[i];
                if (node == null || node.kind == ResourceKind.Berry || node.isDepleted) continue;
                Vector3 root = node.center - Vector3.up * node.vfxHeight;
                QueryNearby(root, cellSize, supportScratch);
                if (supportScratch.Count == 0 || !ResourceSystem.UnderStructure(node)) continue;
                Vector3 owner = supportScratch[0].transform.position;
                StructureSave keeper = saves.Find(save => save.position == owner);
                (keeper ?? saves[0]).trees.Add(node.nodeId);
            }
        }

        static HashSet<int> KeptTrees(List<StructureSave> saves)
        {
            var kept = new HashSet<int>();
            for (int i = 0; i < saves.Count; i++)
            {
                if (saves[i] != null && saves[i].trees != null) kept.UnionWith(saves[i].trees);
            }
            return kept;
        }

        bool IsMostlyForeign(Vector3 position, float radius, PlayerAgent player)
        {
            QueryNearby(position, radius, supportScratch);
            int mine = 0;
            int foreign = 0;
            for (int i = 0; i < supportScratch.Count; i++)
            {
                StructurePiece piece = supportScratch[i];
                if (piece.kind == PieceKind.Door || piece.kind == PieceKind.Placeable) continue;
                if (IsAlly(piece, player)) mine++;
                else foreign++;
            }
            return foreign > mine;
        }

        void SampleTerrain(PieceKind kind, Vector3 center, Quaternion rotation, float rockHeight, out float lowest, out float highest)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated)
            {
                lowest = center.y - foundationThickness;
                highest = center.y - foundationThickness;
                return;
            }
            bool cave = false;
            bool triangle = BuildText.IsTriangle(kind);
            for (int x = -2; x <= 2 && !cave; x++)
            {
                for (int z = -2; z <= 2 && !cave; z++)
                {
                    Vector3 offset = rotation * new Vector3(x * 0.7f, 0f, z * 0.7f);
                    cave = terrain.IsInsideCave(center + offset + Vector3.up);
                }
            }
            lowest = float.MaxValue;
            highest = float.MinValue;
            float tallest = float.MinValue;
            int open = 0;
            for (int x = -2; x <= 2; x++)
            {
                for (int z = -2; z <= 2; z++)
                {
                    if (triangle && x + z > 0) continue;
                    Vector3 offset = rotation * new Vector3(x * 0.7f, 0f, z * 0.7f);
                    float height = terrain.GroundHeight(center.x + offset.x, center.z + offset.z, center.y);
                    if (height > tallest) tallest = height;
                    if (cave && height > center.y + rockHeight) continue;
                    open++;
                    if (height < lowest) lowest = height;
                    if (height > highest) highest = height;
                }
            }
            if (open >= minimumOpenSamples) return;
            highest = tallest;
            if (lowest > tallest) lowest = tallest;
        }
    }
}
