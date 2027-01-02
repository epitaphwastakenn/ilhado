using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class ResourceSystem : NetworkBehaviour
    {
        struct PendingRespawn
        {
            public int nodeId;
            public double time;
        }

        const double structureRetryDelay = 60.0;
        const float charredYield = 0.85f;

        bool quiet;
        public NetworkList<int> depletedNodes = new NetworkList<int>();
        public GameObject plantedBushPrefab;
        public int maxPlantedBushes = 40;
        public float respawnMin = 360f;
        public float respawnMax = 600f;
        public float berryRespawnMin = 150f;
        public float berryRespawnMax = 270f;
        public float fistPower = 0.75f;
        public float damagePerPower = 10f;
        public float hitReach = 6f;
        public float interactReach = 4.5f;
        public string berryItemId = "frutinhas";

        static readonly Collider[] fellHits = new Collider[64];

        readonly Dictionary<int, float> health = new Dictionary<int, float>();
        readonly List<PendingRespawn> respawns = new List<PendingRespawn>();
        readonly List<NetworkObject> planted = new List<NetworkObject>();
        float respawnCheckTimer;

        public override void OnNetworkSpawn()
        {
            Game.resources = this;
            depletedNodes.OnListChanged += OnDepletedChanged;
            GameEvents.worldReady += ApplyAll;
            if (Game.worldReady) ApplyAll();
        }

        public override void OnNetworkDespawn()
        {
            depletedNodes.OnListChanged -= OnDepletedChanged;
            GameEvents.worldReady -= ApplyAll;
            if (Game.resources == this) Game.resources = null;
            health.Clear();
            respawns.Clear();
            planted.Clear();
        }

        public ResourceNode GetNode(int nodeId) => Game.terrain != null ? Game.terrain.GetNode(nodeId) : null;

        public bool IsDepleted(int nodeId) => depletedNodes.Contains(nodeId);

        public bool ServerHit(int nodeId, WeaponDefinition tool, PlayerAgent player)
        {
            if (!IsServer || player == null || !player.isAlive) return false;
            ResourceNode node = GetNode(nodeId);
            if (node == null || IsDepleted(nodeId) || !CanGather(tool, node.kind)) return false;
            Vector3 nodePosition = node.transform.position;
            Vector3 playerPosition = player.transform.position;
            if (FlatDistanceSquared(nodePosition, playerPosition) > hitReach * hitReach) return false;
            if (node.kind == ResourceKind.Berry)
            {
                return ServerHarvestBerries(nodeId, player);
            }
            Vector3 direction = nodePosition - playerPosition;
            direction.y = 0f;
            direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;
            float power = GatherPower(tool, node.kind);
            bool charred = FireSystem.Charred(nodeId);
            float current = health.TryGetValue(nodeId, out float stored) ? stored : Mathf.Max(1f, node.maxHealth);
            current -= power * damagePerPower * (charred ? 1.2f : 1f);
            float exact = node.yieldPerHit * power / 3f * GatherMultiplier(player) * (charred ? charredYield : 1f);
            int amount = Mathf.FloorToInt(exact);
            if (Random.value < exact - amount) amount++;
            Vector3 point = nodePosition - direction * 0.45f + Vector3.up * (node.kind == ResourceKind.Wood ? 1.1f : 0.5f);
            GiveShown(player, node.yieldItemId, amount, point + Vector3.up * 0.25f);
            NodeFxRpc(nodeId, point, direction);
            if (current > 0.01f)
            {
                health[nodeId] = current;
                return true;
            }
            health.Remove(nodeId);
            if (!charred && !string.IsNullOrEmpty(node.bonusItemId) && Random.value < node.bonusChance) GiveShown(player, node.bonusItemId, 1, point + Vector3.up * 0.7f);
            Deplete(nodeId, respawnMin, respawnMax);
            return true;
        }

        public bool ServerFell(int nodeId, Vector3 direction)
        {
            if (!IsServer) return false;
            ResourceNode node = GetNode(nodeId);
            if (node == null || node.kind != ResourceKind.Wood || IsDepleted(nodeId)) return false;
            direction.y = 0f;
            direction = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;
            health.Remove(nodeId);
            node.PrepareFell(direction);
            FellRpc(nodeId, direction);
            Deplete(nodeId, respawnMin, respawnMax);
            return true;
        }

        public bool ServerCrush(int nodeId)
        {
            ResourceNode node = IsServer ? GetNode(nodeId) : null;
            if (node == null || node.kind != ResourceKind.Stone && node.kind != ResourceKind.Metal || IsDepleted(nodeId)) return false;
            health.Remove(nodeId);
            Deplete(nodeId, respawnMin, respawnMax);
            return true;
        }

        public int ServerFellRadius(Vector3 center, float radius, int maxCount)
        {
            if (!IsServer || radius <= 0f || maxCount <= 0) return 0;
            int count = Physics.OverlapSphereNonAlloc(center + Vector3.up * 1.2f, radius, fellHits, Layers.worldMask, QueryTriggerInteraction.Ignore);
            int felled = 0;
            for (int i = 0; i < count && felled < maxCount; i++)
            {
                ResourceNode node = fellHits[i].GetComponentInParent<ResourceNode>();
                if (node == null || node.kind != ResourceKind.Wood || node.isDepleted) continue;
                Vector3 away = node.transform.position - center;
                away.y = 0f;
                if (away.sqrMagnitude < 0.01f) away = new Vector3(Mathf.Cos(node.nodeId), 0f, Mathf.Sin(node.nodeId));
                if (ServerFell(node.nodeId, away)) felled++;
            }
            return felled;
        }

        public bool ServerHarvestBerries(int nodeId, PlayerAgent player)
        {
            if (!IsServer || player == null || !player.isAlive) return false;
            ResourceNode node = GetNode(nodeId);
            if (node == null || node.kind != ResourceKind.Berry || IsDepleted(nodeId) || FireSystem.Charred(nodeId)) return false;
            float reach = interactReach + 1f;
            if (FlatDistanceSquared(node.transform.position, player.transform.position) > reach * reach) return false;
            int amount = Mathf.Max(1, Mathf.RoundToInt(node.yieldPerHit * GatherMultiplier(player)));
            string itemId = string.IsNullOrEmpty(node.yieldItemId) ? berryItemId : node.yieldItemId;
            GiveShown(player, itemId, amount, node.center + Vector3.up * 0.4f);
            FarmSystem.ServerWildSeed(player, node.center + Vector3.up * 0.8f);
            NodeFxRpc(nodeId, node.center, Vector3.zero);
            Deplete(nodeId, berryRespawnMin, berryRespawnMax);
            return true;
        }

        public void ServerPlantBush(Vector3 position)
        {
            if (!IsServer) return;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            GameObject prefab = plantedBushPrefab != null ? plantedBushPrefab : terrain.plantedBushPrefab;
            if (prefab == null) return;
            if (!terrain.IsLand(position.x, position.z)) return;
            float ground = terrain.GetHeight(position.x, position.z);
            if (Mathf.Abs(position.y - ground) > 2f) return;
            PrunePlanted();
            for (int i = 0; i < planted.Count; i++)
            {
                if (FlatDistanceSquared(planted[i].transform.position, position) < 1.4f * 1.4f) return;
            }
            while (planted.Count >= Mathf.Max(1, maxPlantedBushes))
            {
                NetworkObject oldest = planted[0];
                planted.RemoveAt(0);
                if (oldest != null && oldest.IsSpawned) oldest.Despawn(true);
            }
            float turn = Random.Range(0f, 360f);
            var place = new Vector3(position.x, ground, position.z);
            Quaternion facing = Quaternion.Euler(0f, turn, 0f);
            ScatterSeat seat = ScatterSeat.Of(prefab);
            if (seat != null)
            {
                TerrainGenerator.Seating seating = terrain.Settle(seat, position.x, position.z, turn, Vector3.one, new TerrainGenerator.SeatStyle { follow = 0.8f, sink = 0.04f });
                place = seating.position;
                facing = seating.rotation;
            }
            GameObject instance = Instantiate(prefab, place, facing);
            var networkObject = instance.GetComponent<NetworkObject>();
            if (networkObject == null)
            {
                Destroy(instance);
                return;
            }
            networkObject.Spawn(true);
            if (instance.TryGetComponent(out PlantedBush bush)) bush.PlantedFxRpc();
            planted.Add(networkObject);
        }

        [Rpc(SendTo.Server)]
        public void RequestInteractNodeRpc(int nodeId, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            ResourceNode node = GetNode(nodeId);
            if (player == null || node == null || !InteractSight.ServerReaches(player, node.center, 0.6f)) return;
            ServerHarvestBerries(nodeId, player);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void NodeFxRpc(int nodeId, Vector3 point, Vector3 direction)
        {
            ResourceNode node = GetNode(nodeId);
            if (node != null) node.PlayHit(point, direction);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void FellRpc(int nodeId, Vector3 direction)
        {
            ResourceNode node = GetNode(nodeId);
            if (node != null) node.PlayFell(direction);
        }

        void Update()
        {
            if (!IsServer || respawns.Count == 0) return;
            respawnCheckTimer -= Time.deltaTime;
            if (respawnCheckTimer > 0f) return;
            respawnCheckTimer = 1f;
            double now = Time.timeAsDouble;
            for (int i = respawns.Count - 1; i >= 0; i--)
            {
                PendingRespawn entry = respawns[i];
                if (entry.time > now) continue;
                ResourceNode node = GetNode(entry.nodeId);
                if (node != null && node.kind != ResourceKind.Berry)
                {
                    bool blocked = UnderStructure(node);
                    if (blocked || PlayerNear(node.transform.position, 2.5f) || BossNear(node.transform.position))
                    {
                        entry.time = now + (blocked ? structureRetryDelay : 15.0);
                        respawns[i] = entry;
                        continue;
                    }
                }
                respawns.RemoveAt(i);
                health.Remove(entry.nodeId);
                depletedNodes.Remove(entry.nodeId);
            }
        }

        public void ServerClearUnderStructures(HashSet<int> kept = null)
        {
            if (!IsServer) return;
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            Physics.SyncTransforms();
            quiet = true;
            IReadOnlyList<ResourceNode> all = terrain.resourceNodes;
            for (int i = 0; i < all.Count; i++)
            {
                ResourceNode node = all[i];
                if (node == null || node.kind == ResourceKind.Berry || IsDepleted(node.nodeId) || (kept != null && kept.Contains(node.nodeId)) || !UnderStructure(node)) continue;
                health.Remove(node.nodeId);
                Deplete(node.nodeId, respawnMin, respawnMax);
            }
            quiet = false;
        }

        public static bool UnderStructure(ResourceNode node)
        {
            Vector3 root = node.center - Vector3.up * node.vfxHeight;
            return Physics.CheckCapsule(root + Vector3.up * 0.3f, root + Vector3.up * 2.2f, 0.9f, Layers.structureMask, QueryTriggerInteraction.Ignore);
        }

        void Deplete(int nodeId, float minimum, float maximum)
        {
            if (!depletedNodes.Contains(nodeId)) depletedNodes.Add(nodeId);
            for (int i = 0; i < respawns.Count; i++)
            {
                if (respawns[i].nodeId == nodeId) return;
            }
            respawns.Add(new PendingRespawn { nodeId = nodeId, time = Time.timeAsDouble + Random.Range(minimum, Mathf.Max(minimum, maximum)) });
        }

        void ApplyAll()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated) return;
            IReadOnlyList<ResourceNode> all = terrain.resourceNodes;
            for (int i = 0; i < all.Count; i++)
            {
                ResourceNode node = all[i];
                if (node != null && node.isDepleted && !depletedNodes.Contains(node.nodeId)) node.SetDepleted(false, true);
            }
            for (int i = 0; i < depletedNodes.Count; i++)
            {
                ResourceNode node = terrain.GetNode(depletedNodes[i]);
                if (node != null) node.SetDepleted(true, true);
            }
        }

        void OnDepletedChanged(NetworkListEvent<int> change)
        {
            switch (change.Type)
            {
                case NetworkListEvent<int>.EventType.Add:
                    SetNode(change.Value, true);
                    break;
                case NetworkListEvent<int>.EventType.Remove:
                    SetNode(change.Value, false);
                    break;
                default:
                    ApplyAll();
                    break;
            }
        }

        void SetNode(int nodeId, bool depleted)
        {
            ResourceNode node = GetNode(nodeId);
            if (node != null) node.SetDepleted(depleted, quiet);
        }

        public static bool CanGather(WeaponDefinition tool, ResourceKind kind) => kind != ResourceKind.Metal || (tool != null && tool.gatherMetal > 0f);

        float GatherPower(WeaponDefinition tool, ResourceKind kind)
        {
            float toolPower = 0f;
            if (tool != null)
            {
                switch (kind)
                {
                    case ResourceKind.Wood:
                        toolPower = tool.gatherWood;
                        break;
                    case ResourceKind.Stone:
                        toolPower = tool.gatherStone;
                        break;
                    case ResourceKind.Metal:
                        toolPower = tool.gatherMetal;
                        break;
                }
            }
            return Mathf.Max(fistPower, toolPower);
        }

        static float GatherMultiplier(PlayerAgent player)
        {
            if (player.stats == null) return 1f;
            return Mathf.Max(0.1f, player.stats.Multiplier(StatId.GatherPercent));
        }

        public static int Give(PlayerAgent player, string itemId, int amount)
        {
            if (player == null || Game.items == null || player.inventory == null || amount <= 0) return 0;
            ItemStack stack = Game.items.Create(itemId, amount);
            return stack.isEmpty ? 0 : player.inventory.ServerAddOrDrop(stack);
        }

        public static void GiveShown(PlayerAgent player, string itemId, int amount, Vector3 point)
        {
            int added = Give(player, itemId, amount);
            if (added > 0) player.inventory.ServerShowGain(Game.items.IndexOf(itemId), added, point);
        }

        static bool PlayerNear(Vector3 position, float radius)
        {
            float limit = radius * radius;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && FlatDistanceSquared(player.transform.position, position) < limit) return true;
            }
            return false;
        }

        static bool BossNear(Vector3 position)
        {
            IReadOnlyList<BossBase> bosses = BossBase.all;
            for (int i = 0; i < bosses.Count; i++)
            {
                BossBase boss = bosses[i];
                if (boss == null || !boss.isAlive) continue;
                float reach = boss.radius + 3f;
                if (FlatDistanceSquared(boss.transform.position, position) < reach * reach) return true;
            }
            return false;
        }

        void PrunePlanted()
        {
            for (int i = planted.Count - 1; i >= 0; i--)
            {
                if (planted[i] == null || !planted[i].IsSpawned) planted.RemoveAt(i);
            }
        }

        static float FlatDistanceSquared(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dz = a.z - b.z;
            return dx * dx + dz * dz;
        }
    }
}
