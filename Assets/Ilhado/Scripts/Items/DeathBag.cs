using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class DeathBag : ContainerBase
    {
        const float gatherSeconds = 4f;
        const float gatherRadius = 1.4f;

        public float lifetimeMinutes = 20f;
        public int maxRows = 40;
        public string ownerName;
        public Transform bagModel;

        double spawnTime;
        float checkTimer = 1f;
        string checkedTitle;
        string checkedPlayer;
        bool checkedOwner;

        static readonly List<DeathBag> active = new List<DeathBag>();
        public static IReadOnlyList<DeathBag> all => active;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => active.Clear();

        public bool BelongsTo(PlayerAgent player)
        {
            if (player == null) return false;
            string shown = displayTitle;
            string name = player.displayName;
            if (!ReferenceEquals(shown, checkedTitle) || !ReferenceEquals(name, checkedPlayer))
            {
                checkedTitle = shown;
                checkedPlayer = name;
                checkedOwner = shown == "Mochila de " + name;
            }
            return checkedOwner;
        }

        public static DeathBag ServerSpawn(Vector3 position, List<ItemStack> items, string ownerName)
        {
            if (!Game.isServer || items == null || items.Count == 0) return null;
            GameObject prefab = ItemPrefabs.deathBag;
            if (prefab == null) return null;
            Vector3 ground = ItemPrefabs.GroundPoint(position);
            GameObject instance = Instantiate(prefab, ground, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            var bag = instance.GetComponent<DeathBag>();
            if (bag == null)
            {
                Destroy(instance);
                return null;
            }
            string owner = string.IsNullOrEmpty(ownerName) ? "Sobrevivente" : ownerName;
            bag.ownerName = owner;
            bag.title = "Mochila de " + owner;
            bag.networkTitle.Value = ItemText.Fixed64(bag.title);
            bag.NetworkObject.Spawn(true);
            bag.Fill(items);
            return bag;
        }

        public static void ServerRenameOwner(string old, string next)
        {
            if (!Game.isServer) return;
            for (int i = 0; i < active.Count; i++)
            {
                DeathBag bag = active[i];
                if (bag == null || !bag.IsSpawned || !NetText.SameName(bag.ownerName, old)) continue;
                bag.ownerName = next;
                bag.title = "Mochila de " + next;
                bag.networkTitle.Value = ItemText.Fixed64(bag.title);
            }
        }

        public static DeathBag ServerGather(Vector3 position, List<ItemStack> items, string ownerName)
        {
            if (!Game.isServer || items == null || items.Count == 0) return null;
            Vector3 ground = ItemPrefabs.GroundPoint(position);
            string wanted = "Mochila de " + (string.IsNullOrEmpty(ownerName) ? "Sobrevivente" : ownerName);
            for (int i = 0; i < active.Count; i++)
            {
                DeathBag bag = active[i];
                if (bag == null || !bag.IsSpawned || bag.title != wanted || Time.timeAsDouble - bag.spawnTime > gatherSeconds) continue;
                if ((bag.transform.position - ground).sqrMagnitude > gatherRadius * gatherRadius) continue;
                bag.Fill(items);
                return bag;
            }
            return ServerSpawn(position, items, ownerName);
        }

        public void ServerFall()
        {
            if (!IsServer || !IsSpawned) return;
            Vector3 position = transform.position + Vector3.down * 0.55f;
            ServerCloseAll();
            List<ItemStack> items = ServerTakeAll();
            NetworkObject.Despawn(true);
            ServerSpawn(position, items, ownerName);
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (IsServer) spawnTime = Time.timeAsDouble;
            if (!active.Contains(this)) active.Add(this);
            if (bagModel != null && CombatLibrary.canRender) WaterDrift.Attach(gameObject, bagModel, true);
        }

        public override void OnNetworkDespawn()
        {
            active.Remove(this);
            base.OnNetworkDespawn();
        }

        protected override void Update()
        {
            base.Update();
            if (!IsSpawned || !IsServer) return;
            checkTimer -= Time.deltaTime;
            if (checkTimer > 0f) return;
            checkTimer = 1f;
            bool expired = Time.timeAsDouble - spawnTime >= lifetimeMinutes * 60f;
            if (!expired && !EnsureGrid().isEmpty) return;
            ServerCloseAll();
            NetworkObject.Despawn(true);
        }

        void Fill(List<ItemStack> items)
        {
            var sorted = new List<ItemStack>(items);
            sorted.Sort(CompareSize);
            InventoryModel.Grid target = EnsureGrid();
            for (int i = 0; i < sorted.Count; i++)
            {
                ItemStack stack = sorted[i];
                if (stack.isEmpty) continue;
                int rest = target.Insert(stack);
                while (rest > 0 && target.height < maxRows)
                {
                    ServerResize(target.width, target.height + 2);
                    rest = target.Insert(stack.WithAmount(rest));
                }
                if (rest <= 0) continue;
                Vector2 offset = Random.insideUnitCircle * 1.2f;
                WorldItem.ServerSpawn(stack.WithAmount(rest), transform.position + new Vector3(offset.x, 0.4f, offset.y));
            }
        }

        static int CompareSize(ItemStack a, ItemStack b) => Area(b).CompareTo(Area(a));

        static int Area(ItemStack stack)
        {
            ItemDefinition definition = stack.definition;
            return definition != null ? Mathf.Max(1, definition.width) * Mathf.Max(1, definition.height) : 1;
        }
    }
}
