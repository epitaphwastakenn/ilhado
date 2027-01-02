using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class WorldItem : NetworkBehaviour, IInteractable
    {
        static readonly List<WorldItem> active = new List<WorldItem>();
        static int headlessState;

        public float lifetimeMinutes = 15f;
        public float pickupRange = 4f;
        public float mergeRadius = 1.2f;
        public int maxItems = 300;
        public Transform visual;
        public MeshFilter meshFilter;
        public MeshRenderer meshRenderer;
        public BoxCollider pickupCollider;

        public NetworkVariable<ItemStack> stack = new NetworkVariable<ItemStack>();

        Mesh defaultMesh;
        Material defaultMaterial;
        bool defaultsCaptured;
        double spawnTime;
        float age;
        string prompt;
        ItemStack promptStack;
        FuelGauge gauge;

        public static IReadOnlyList<WorldItem> all => active;

        public ItemDefinition definition => Game.items != null ? Game.items.Get(stack.Value.item) : null;

        public static WorldItem ServerSpawn(ItemStack value, Vector3 position)
        {
            if (value.isEmpty || !Game.isServer) return null;
            Vector3 ground = WaterRules.Rest(value.definition, ItemPrefabs.GroundPoint(position));
            WorldItem merged = TryMerge(value, ground);
            if (merged != null) return merged;
            GameObject prefab = ItemPrefabs.worldItem;
            if (prefab == null) return null;
            GameObject instance = Instantiate(prefab, ground, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            var item = instance.GetComponent<WorldItem>();
            if (item == null)
            {
                Destroy(instance);
                return null;
            }
            item.stack.Value = value;
            item.NetworkObject.Spawn(true);
            return item;
        }

        public override void OnNetworkSpawn()
        {
            if (!active.Contains(this)) active.Add(this);
            stack.OnValueChanged += OnStackChanged;
            age = 0f;
            ApplyVisual(stack.Value);
            if (!IsHeadless()) WaterTouch.Drop(transform.position);
            if (!IsHeadless()) WaterDrift.Attach(gameObject, visual, WaterRules.Floats(definition));
            if (!IsServer) return;
            spawnTime = Time.timeAsDouble;
            EnforceCap();
        }

        public override void OnNetworkDespawn()
        {
            active.Remove(this);
            stack.OnValueChanged -= OnStackChanged;
        }

        void Update()
        {
            if (!IsSpawned) return;
            TickServed();
            if (IsServer && !served.Value && Time.timeAsDouble - spawnTime >= lifetimeMinutes * 60f)
            {
                ServerDespawn();
                return;
            }
            if (visual == null || age > 0.6f || IsHeadless()) return;
            age += Time.deltaTime;
            float pop = Mathf.Clamp01(age / 0.35f);
            float t = pop - 1f;
            float scale = 1f + 2.70158f * t * t * t + 1.70158f * t * t;
            if (!TryGetComponent(out WaterDrift _)) visual.localPosition = new Vector3(0f, (1f - pop) * 0.35f, 0f);
            visual.localScale = Vector3.one * Mathf.Max(0.05f, scale);
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (served.Value) return ServedPrompt();
            ItemStack value = stack.Value;
            if (prompt != null && value.Equals(promptStack)) return prompt;
            promptStack = value;
            ItemDefinition item = Game.items != null ? Game.items.Get(value.item) : null;
            string text = "[E] Pegar " + ItemText.NameOf(item);
            if (value.amount > 1) text += " x" + value.amount;
            if (item != null && item.weapon != null && item.weapon.usesAmmo) text += " (" + value.data + "/" + item.weapon.magazineSize + ")";
            text += GasMask.Tag(item, value) + FuelCan.Tag(item, value) + Meals.Tag(item, value);
            prompt = text;
            return prompt;
        }

        public bool CanInteract(PlayerAgent viewer) => IsSpawned && viewer != null && viewer.isAlive && !stack.Value.isEmpty;

        public void Interact(PlayerAgent viewer)
        {
            if (!IsSpawned) return;
            if (served.Value) pressed = Time.time;
            else RequestPickupRpc();
        }

        [Rpc(SendTo.Server)]
        public void RequestPickupRpc(RpcParams rpcParams = default)
        {
            if (!IsSpawned) return;
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || player.inventory == null) return;
            float range = pickupRange + 1f;
            if ((player.transform.position - transform.position).sqrMagnitude > range * range) return;
            if (GroundLoot.BehindGlass(player.eyePosition, transform.position) || !InteractSight.ServerReaches(player, this)) return;
            ItemStack value = stack.Value;
            if (value.isEmpty)
            {
                ServerDespawn();
                return;
            }
            int leftover = player.inventory.ServerAdd(value);
            int picked = value.amount - leftover;
            if (picked > 0) player.inventory.ServerPickupFeedback(value.WithAmount(picked));
            else player.inventory.ServerNotify("Sem espaço no inventário.", true);
            if (leftover <= 0) ServerDespawn();
            else stack.Value = value.WithAmount(leftover);
        }

        public bool ServerReach(PlayerAgent player, ushort item)
        {
            if (!IsSpawned || !IsServer || player == null || !player.isAlive || player.inventory == null) return false;
            if (stack.Value.isEmpty || stack.Value.item != item) return false;
            float range = pickupRange + 1f;
            return (player.transform.position - transform.position).sqrMagnitude <= range * range && !GroundLoot.Blocked(player, transform.position);
        }

        public void ServerLeave(int amount)
        {
            if (amount <= 0) ServerDespawn();
            else stack.Value = stack.Value.WithAmount(amount);
        }

        public void ServerFall()
        {
            if (!IsServer || !IsSpawned) return;
            ItemStack value = stack.Value;
            Vector3 position = transform.position + Vector3.down * 0.55f;
            ServerDespawn();
            ServerSpawn(value, position);
        }

        public void ServerDespawn()
        {
            if (IsSpawned && IsServer) NetworkObject.Despawn(true);
        }

        void OnStackChanged(ItemStack previous, ItemStack current)
        {
            prompt = null;
            if (previous.item != current.item || previous.extra != current.extra || previous.data != current.data && (FuelCan.Is(current) || Meals.Shares(definition))) ApplyVisual(current);
        }

        void ApplyVisual(ItemStack value)
        {
            if (meshFilter == null) return;
            if (!defaultsCaptured)
            {
                defaultsCaptured = true;
                defaultMesh = meshFilter.sharedMesh;
                defaultMaterial = meshRenderer != null ? meshRenderer.sharedMaterial : null;
            }
            ItemDefinition item = Game.items != null ? Game.items.Get(value.item) : null;
            Mesh mesh = Meals.Shares(item) ? Meals.MeshOf(item, value) : item != null && item.mesh != null ? WeaponFit.WholeMesh(item, value.extra) : defaultMesh;
            meshFilter.sharedMesh = mesh;
            if (meshRenderer != null) meshRenderer.sharedMaterial = item != null && item.material != null ? item.material : defaultMaterial;
            if (mesh == null) return;
            Bounds bounds = ItemPose.Place(meshFilter.transform, item, mesh);
            FuelGauge.Show(ref gauge, meshRenderer, item, FuelCan.Left01(item, value));
            if (Physics.Raycast(transform.position + Vector3.up * 0.15f, Vector3.down, out RaycastHit hit, 0.5f, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.7f && visual != null) visual.localRotation = Quaternion.Inverse(transform.rotation) * Quaternion.FromToRotation(Vector3.up, hit.normal) * transform.rotation;
            if (pickupCollider == null) return;
            float height = Mathf.Max(bounds.size.y + 0.06f, 0.25f);
            pickupCollider.center = new Vector3(0f, height * 0.5f, 0f);
            pickupCollider.size = new Vector3(Mathf.Max(0.35f, bounds.size.x + 0.08f), height, Mathf.Max(0.35f, bounds.size.z + 0.08f));
        }

        void EnforceCap()
        {
            int guard = 8;
            while (active.Count > Mathf.Max(1, maxItems) && guard-- > 0)
            {
                WorldItem oldest = null;
                for (int i = 0; i < active.Count; i++)
                {
                    WorldItem candidate = active[i];
                    if (candidate == null || candidate == this || !candidate.IsSpawned) continue;
                    if (oldest == null || candidate.spawnTime < oldest.spawnTime) oldest = candidate;
                }
                if (oldest == null) return;
                active.Remove(oldest);
                oldest.ServerDespawn();
            }
        }

        static WorldItem TryMerge(ItemStack value, Vector3 position)
        {
            ItemDefinition item = Game.items != null ? Game.items.Get(value.item) : null;
            if (item == null || item.maxStack <= 1) return null;
            for (int i = 0; i < active.Count; i++)
            {
                WorldItem other = active[i];
                if (other == null || !other.IsSpawned) continue;
                ItemStack current = other.stack.Value;
                if (other.served.Value || current.item != value.item || current.data != value.data || current.extra != value.extra || current.amount + value.amount > item.maxStack) continue;
                float radius = other.mergeRadius;
                if ((other.transform.position - position).sqrMagnitude > radius * radius) continue;
                other.stack.Value = current.WithAmount(current.amount + value.amount);
                other.spawnTime = Time.timeAsDouble;
                return other;
            }
            return null;
        }

        static bool IsHeadless()
        {
            if (headlessState == 0) headlessState = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null ? 1 : 2;
            return headlessState == 1;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            active.Clear();
            headlessState = 0;
        }
    }
}
