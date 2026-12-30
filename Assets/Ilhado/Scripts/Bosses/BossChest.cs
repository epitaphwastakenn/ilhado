using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class BossChest : ContainerBase
    {
        public float emptyDespawnMinutes = 10f;
        public Transform lid;
        public GameObject treasure;
        public Vector3 lidOpenEuler = new Vector3(110f, 0f, 0f);
        public float lidSpeed = 2.2f;
        public Transform beam;
        public Transform sparkle;
        public Light glow;
        public float glowIntensity = 3f;
        public float beamSpin = 25f;

        public NetworkVariable<bool> opened = new NetworkVariable<bool>();
        public NetworkVariable<bool> emptied = new NetworkVariable<bool>();

        LampShade shade;
        Quaternion lidClosed = Quaternion.identity;
        Vector3 beamScale = Vector3.one;
        bool cached;
        float lidBlend;
        double emptiedTime = -1;
        double openedTime = -1;
        float checkTimer;
        float clock;

        protected override SfxId openSound => SfxId.ChestOpen;

        public static BossChest ServerSpawn(GameObject prefab, Vector3 position, float yaw, string chestTitle, List<ItemStack> items)
        {
            if (!Game.isServer || prefab == null) return null;
            Vector3 ground = ItemPrefabs.GroundPoint(position + Vector3.up * 2f);
            GameObject instance = Instantiate(prefab, ground, Quaternion.Euler(0f, yaw, 0f));
            var chest = instance.GetComponent<BossChest>();
            if (chest == null || chest.NetworkObject == null)
            {
                Destroy(instance);
                return null;
            }
            chest.title = string.IsNullOrEmpty(chestTitle) ? "Baú do Chefe" : chestTitle;
            chest.NetworkObject.Spawn(true);
            chest.Fill(items);
            return chest;
        }

        void Awake()
        {
            Cache();
        }

        void Cache()
        {
            if (cached) return;
            cached = true;
            if (lid != null) lidClosed = lid.localRotation;
            if (beam != null) beamScale = beam.localScale;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            Cache();
            if (IsServer)
            {
                opened.Value = false;
                emptied.Value = false;
                emptiedTime = -1;
                openedTime = -1;
            }
            lidBlend = opened.Value ? 1f : 0f;
            ApplyLid();
            if (BossFx.canRender) Announce();
        }

        protected virtual void Announce()
        {
            BossFx library = BossFx.instance;
            if (library != null) BossFx.Spawn(library.summon, transform.position + Vector3.up * 0.6f, Quaternion.identity, 1.6f);
            BossFx.Sound(SfxId.RelicPickup, transform.position, 0.8f, 0.8f, 120f);
        }

        public void Fill(List<ItemStack> items)
        {
            if (items == null) return;
            InventoryModel.Grid target = EnsureGrid();
            for (int i = 0; i < items.Count; i++)
            {
                ItemStack stack = items[i];
                if (stack.isEmpty) continue;
                int rest = target.Insert(stack);
                if (rest <= 0) continue;
                Vector2 offset = Random.insideUnitCircle * 1.5f;
                WorldItem.ServerSpawn(stack.WithAmount(rest), transform.position + new Vector3(offset.x, 0.5f, offset.y));
            }
        }

        protected override void OnServerOpening(PlayerAgent player)
        {
            opened.Value = true;
            if (openedTime < 0) openedTime = Time.timeAsDouble;
        }

        protected override void Update()
        {
            base.Update();
            if (IsSpawned && IsServer) ServerTick();
            Animate();
        }

        void ServerTick()
        {
            checkTimer -= Time.deltaTime;
            if (checkTimer > 0f) return;
            checkTimer = 1f;
            if (openedTime >= 0 && Time.timeAsDouble - openedTime > emptyDespawnMinutes * 180f && !HoldsRelic())
            {
                List<ItemStack> leftovers = ServerTakeAll();
                for (int i = 0; i < leftovers.Count; i++)
                {
                    Vector2 offset = Random.insideUnitCircle * 1.5f;
                    WorldItem.ServerSpawn(leftovers[i], transform.position + new Vector3(offset.x, 1f, offset.y));
                }
                ServerCloseAll();
                NetworkObject.Despawn(true);
                return;
            }
            bool empty = EnsureGrid().isEmpty;
            if (emptied.Value != empty) emptied.Value = empty;
            if (!empty)
            {
                emptiedTime = -1;
                return;
            }
            double now = Time.timeAsDouble;
            if (emptiedTime < 0)
            {
                emptiedTime = now;
                return;
            }
            if (now - emptiedTime < emptyDespawnMinutes * 60f) return;
            ServerCloseAll();
            NetworkObject.Despawn(true);
        }

        bool HoldsRelic()
        {
            InventoryModel.Grid grid = EnsureGrid();
            for (int i = 0; i < grid.items.Count; i++)
            {
                ItemDefinition definition = grid.Definition(grid.items[i].stack.item);
                if (definition != null && definition.category == ItemCategory.Relic) return true;
            }
            return false;
        }

        void Animate()
        {
            if (!BossFx.canRender) return;
            float dt = Time.deltaTime;
            clock += dt;
            float target = opened.Value ? 1f : 0f;
            if (lidBlend != target)
            {
                lidBlend = Mathf.MoveTowards(lidBlend, target, dt * lidSpeed);
                ApplyLid();
            }
            bool full = IsSpawned && !emptied.Value;
            if (treasure != null && treasure.activeSelf != full) treasure.SetActive(full);
            float pulse = 0.75f + 0.25f * Mathf.Sin(clock * 2.4f);
            if (beam != null)
            {
                float shown = full ? 1f : 0.35f;
                beam.localScale = new Vector3(beamScale.x * (0.9f + 0.1f * pulse), beamScale.y * shown, beamScale.z * (0.9f + 0.1f * pulse));
                beam.localRotation = Quaternion.Euler(0f, clock * beamSpin, 0f);
            }
            if (sparkle != null) sparkle.localRotation = Quaternion.Euler(0f, -clock * beamSpin * 2f, 0f);
            if (glow != null)
            {
                if (shade == null) shade = LampShade.Of(glow, transform);
                shade.Shine(glowIntensity * (full ? pulse : 0.3f), shade.range);
            }
        }

        void ApplyLid()
        {
            if (lid == null) return;
            float eased = lidBlend * lidBlend * (3f - 2f * lidBlend);
            lid.localRotation = lidClosed * Quaternion.Euler(lidOpenEuler * eased);
        }
    }
}
