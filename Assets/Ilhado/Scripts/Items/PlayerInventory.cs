using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerInventory : NetworkBehaviour
    {
        public const byte noSound = 255;

        public float dropForward = 1.1f;
        public float scrollCooldown = 0.09f;
        public int maxCraftBatch = 20;
        public float reloadServerFactor = 0.8f;

        public NetworkVariable<EquipmentVisuals> visuals = new NetworkVariable<EquipmentVisuals>();
        public NetworkVariable<byte> heldSlot = new NetworkVariable<byte>();

        readonly List<ItemStack> leftovers = new List<ItemStack>();
        readonly InventoryModel.Grid groundGrid = new InventoryModel.Grid(32, 32);
        ItemStack cachedHeldStack;
        ItemLocation cachedHeldLocation = ItemLocation.none;
        ItemLocation useLocation = ItemLocation.none;
        int resolvedVersion = int.MinValue;
        int resolvedSlot = -1;
        int flushedVersion = -1;
        int flushedStructure = -1;
        bool structureDirty = true;
        bool heldDataDirty;
        bool visualsDirty;
        ushort useItem;
        double useStart;
        double useEnd;
        int pendingSlot;
        float pendingTime = -10f;
        float lastScrollTime = -10f;
        float lastFullNotice = -10f;

        public InventoryModel model { get; private set; }
        public PlayerAgent player { get; private set; }
        public double serverReloadEndTime { get; private set; }

        public event Action changed;

        public ushort[] hotbar => model.hotbar;
        public bool isUsing => useItem != 0;
        public ushort usingItem => useItem;
        public bool serverReloading => IsServer && Time.timeAsDouble < serverReloadEndTime;
        public ItemDefinition heldItem => Game.items != null ? Game.items.Get(heldStack.item) : null;

        public float useProgress01
        {
            get
            {
                if (useItem == 0) return 0f;
                double duration = Math.Max(0.01, useEnd - useStart);
                return Mathf.Clamp01((float)((Time.timeAsDouble - useStart) / duration));
            }
        }

        public ItemStack heldStack
        {
            get
            {
                if (IsRemoteView()) return visuals.Value.held != 0 ? new ItemStack(visuals.Value.held, 1, 0, visuals.Value.heldExtra) : ItemStack.empty;
                Resolve();
                return cachedHeldStack;
            }
        }

        public ItemLocation heldLocation
        {
            get
            {
                if (IsRemoteView()) return ItemLocation.none;
                Resolve();
                return cachedHeldLocation;
            }
        }

        void Awake()
        {
            model = new InventoryModel();
            player = GetComponent<PlayerAgent>();
        }

        public override void OnNetworkSpawn()
        {
            if (player == null) player = GetComponent<PlayerAgent>();
            heldSlot.OnValueChanged += OnHeldSlotChanged;
            if (!IsServer) return;
            heldSlot.Value = 0;
            structureDirty = true;
        }

        public override void OnNetworkDespawn()
        {
            heldSlot.OnValueChanged -= OnHeldSlotChanged;
            useItem = 0;
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (IsServer && useItem != 0 && Time.timeAsDouble >= useEnd) ServerFinishUse();
            UpdateFuel();
            if (!IsServer && useItem != 0 && Time.timeAsDouble > useEnd + 3.0) useItem = 0;
            if (IsOwner) OwnerInput();
        }

        void LateUpdate()
        {
            if (!IsSpawned || !IsServer) return;
            if (structureDirty || model.structureVersion != flushedStructure) FlushFull();
            else if (model.version != flushedVersion) FlushData();
            else if (visualsDirty) UpdateVisuals();
        }

        public bool TryGetSlot(int slot, out ItemLocation location, out ItemStack stack)
        {
            return model.TryResolveSlot(slot, slot == heldSlot.Value ? heldLocation : ItemLocation.none, out location, out stack);
        }

        public int ServerAdd(ItemStack stack)
        {
            if (stack.isEmpty) return 0;
            int leftover = model.Add(stack, true);
            structureDirty = true;
            return leftover;
        }

        public int ServerAddOrDrop(ItemStack stack)
        {
            int leftover = ServerAdd(stack);
            int added = stack.amount - Mathf.Max(0, leftover);
            if (leftover <= 0) return added;
            WorldItem.ServerSpawn(stack.WithAmount(leftover), DropPoint());
            if (Time.unscaledTime - lastFullNotice < 4f) return added;
            lastFullNotice = Time.unscaledTime;
            ServerFeedback("Inventário cheio: " + ItemText.NameOf(stack.item) + " caiu no chão.", 2, (byte)SfxId.UiError);
            return added;
        }

        public bool ServerConsume(ushort item, int amount)
        {
            if (!model.Remove(item, amount)) return false;
            structureDirty = true;
            return true;
        }

        public int ServerCount(ushort item) => model.Count(item);

        public bool ServerTake(ItemLocation from, int amount, out ItemStack taken)
        {
            if (!model.Take(from, amount, out taken)) return false;
            structureDirty = true;
            return true;
        }

        public bool ServerSetHeldData(ushort data)
        {
            ItemLocation location = heldLocation;
            if (location.isNone || heldStack.isEmpty) return false;
            if (!model.TrySetData(location, data)) return false;
            heldDataDirty = true;
            return true;
        }

        public void ServerDropAllToDeathBag(Vector3 position)
        {
            ServerCancelUse();
            List<ItemStack> items = model.TakeAll();
            heldSlot.Value = 0;
            structureDirty = true;
            if (items.Count == 0) return;
            string owner = player != null ? player.displayName : "Sobrevivente";
            if (DeathBag.ServerSpawn(position, items, owner) != null) return;
            for (int i = 0; i < items.Count; i++)
            {
                Vector2 offset = UnityEngine.Random.insideUnitCircle * 1.2f;
                WorldItem.ServerSpawn(items[i], position + new Vector3(offset.x, 0.5f, offset.y));
            }
        }

        public void ServerClear()
        {
            ServerCancelUse();
            model.Clear();
            heldSlot.Value = 0;
            structureDirty = true;
        }

        public InventorySave ServerCapture() => model.ToSave(Game.items);

        public void ServerRestore(InventorySave save)
        {
            ServerCancelUse();
            leftovers.Clear();
            model.FromSave(save, Game.items, leftovers);
            RecalculateStats();
            heldSlot.Value = 0;
            structureDirty = true;
            for (int i = 0; i < leftovers.Count; i++) WorldItem.ServerSpawn(leftovers[i], DropPoint());
            leftovers.Clear();
        }

        public void ServerSelect(int slot)
        {
            if (slot <= 0 || slot > InventoryModel.hotbarSize || heldSlot.Value == slot)
            {
                heldSlot.Value = 0;
                return;
            }
            if (!model.TryResolveSlot(slot, ItemLocation.none, out ItemLocation location, out ItemStack stack)) return;
            heldSlot.Value = (byte)slot;
        }

        public bool ServerReload()
        {
            ItemStack stack = heldStack;
            ItemLocation location = heldLocation;
            if (stack.isEmpty || location.isNone) return false;
            ItemDefinition definition = model.Definition(stack.item);
            WeaponDefinition weapon = definition != null ? definition.weapon : null;
            ItemDatabase database = model.db;
            if (weapon == null || !weapon.isGun || weapon.ammoItem == null || database == null || ReloadPace.Singles(weapon)) return false;
            ushort ammo = database.IndexOf(weapon.ammoItem);
            if (ammo == 0) return false;
            int capacity = MagazineCapacity(weapon);
            int current = stack.data;
            if (current >= capacity) return false;
            bool endless = AdminSystem.endlessAmmo;
            bool sharp = Obsidian.TakesBolt(definition) && Obsidian.Bolts(model) > 0;
            if (sharp) ammo = Obsidian.bolt;
            int available = endless && !sharp ? capacity : model.Count(ammo);
            if (available <= 0)
            {
                ServerFeedback("Sem munição: " + ItemText.NameOf(weapon.ammoItem) + ".", 2, (byte)SfxId.DryFire);
                return false;
            }
            int load = Mathf.Min(capacity - current, available);
            if ((!endless || sharp) && !model.Remove(ammo, load)) return false;
            model.TrySetData(location, (ushort)(current + load));
            if (Obsidian.TakesBolt(definition)) Obsidian.ServerLoaded(OwnerClientId, location, sharp);
            float speed = player != null && player.stats != null ? player.stats.Multiplier(StatId.ReloadSpeedPercent) : 1f;
            serverReloadEndTime = Time.timeAsDouble + weapon.reloadTime / Mathf.Max(0.1f, speed) * reloadServerFactor;
            structureDirty = true;
            return true;
        }

        public bool ServerLoadRound()
        {
            ItemStack stack = heldStack;
            ItemLocation location = heldLocation;
            if (stack.isEmpty || location.isNone || model.db == null) return false;
            ItemDefinition definition = model.Definition(stack.item);
            WeaponDefinition weapon = definition != null ? definition.weapon : null;
            if (!ReloadPace.Singles(weapon) || stack.data >= MagazineCapacity(weapon)) return false;
            ushort ammo = model.db.IndexOf(weapon.ammoItem);
            if (ammo == 0 || !AdminSystem.endlessAmmo && !model.Remove(ammo, 1)) return false;
            model.TrySetData(location, (ushort)(stack.data + 1));
            structureDirty = true;
            return true;
        }

        [Rpc(SendTo.Server)]
        public void RequestSharpenRpc(RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams)) return;
            ItemStack stack = heldStack;
            if (stack.isEmpty || !Obsidian.IsDagger(model.Definition(stack.item)) || stack.data == 0) return;
            ushort shard = model.db.IndexOf(VolcanoDeposit.itemId);
            int wanted = Mathf.Min(Mathf.CeilToInt(Mathf.Min(stack.data, Obsidian.life) / (float)Obsidian.perShard), model.Count(shard));
            if (wanted <= 0)
            {
                ServerFeedback("Precisa de obsidiana para afiar.", 2, (byte)SfxId.UiError);
                return;
            }
            if (!model.Remove(shard, wanted)) return;
            model.TrySetData(heldLocation, (ushort)Mathf.Max(0, Mathf.Min(stack.data, Obsidian.life) - wanted * Obsidian.perShard));
            structureDirty = true;
            ServerFeedback("Adaga afiada.", 1, (byte)SfxId.SwordReady);
        }

        public int MagazineCapacity(WeaponDefinition weapon)
        {
            if (weapon == null) return 0;
            float multiplier = !weapon.ignoresMods && player != null && player.stats != null ? player.stats.Multiplier(StatId.MagazinePercent) : 1f;
            return Mathf.Clamp(Mathf.RoundToInt(weapon.magazineSize * Mathf.Max(0.1f, multiplier)), 1, ushort.MaxValue);
        }

        public void ServerNotify(string text, bool error)
        {
            ServerFeedback(text, (byte)(error ? 2 : 1), error ? (byte)SfxId.UiError : noSound);
        }

        public void ServerPickupFeedback(ItemStack picked)
        {
            ServerFeedback("Pegou " + ItemText.Describe(picked) + ".", 1, (byte)SfxId.Pickup);
        }

        public void ServerCancelUse()
        {
            if (useItem == 0) return;
            useItem = 0;
            if (IsSpawned && !IsOwner) UseStateRpc(0, 0f);
        }

        [Rpc(SendTo.Server)]
        public void RequestMoveRpc(ItemLocation from, ItemLocation to, ushort amount, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams)) return;
            ContainerBase fromContainer = null;
            ContainerBase toContainer = null;
            if (from.kind == LocationKind.Container && !TryAccess(from, out fromContainer)) return;
            if (to.kind == LocationKind.Container && !TryAccess(to, out toContainer)) return;
            InventoryModel.Grid fromGrid = fromContainer != null ? fromContainer.EnsureGrid() : null;
            InventoryModel.Grid toGrid = toContainer != null ? toContainer.EnsureGrid() : null;
            if (toContainer != null && toContainer != fromContainer && !Fits(toContainer, StackAt(from, fromGrid))) return;
            structureDirty = true;
            if (!model.Move(from, to, amount, fromGrid, toGrid))
            {
                if (!string.IsNullOrEmpty(model.lastError)) ServerFeedback(model.lastError, 2, (byte)SfxId.UiError);
                return;
            }
            if (fromContainer != null && to.isAuto && to.kind == LocationKind.Page)
                ServerFeedback("", 1, (byte)SfxId.Pickup);
            ServerFuseFeedback();
            ServerSpill();
            if (fromContainer is LootCrate && toContainer != fromContainer) PoliceWatch.ReportTheft(player, fromContainer.transform.position);
            if (fromContainer != null) fromContainer.ServerMarkChanged();
            if (toContainer != null && toContainer != fromContainer) toContainer.ServerMarkChanged();
        }

        [Rpc(SendTo.Server)]
        public void RequestSplitRpc(ItemLocation at, ushort amount, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams)) return;
            ContainerBase container = null;
            if (at.kind == LocationKind.Container && !TryAccess(at, out container)) return;
            structureDirty = true;
            if (!model.Split(at, amount, container != null ? container.EnsureGrid() : null))
            {
                ServerFeedback(model.lastError, 2, (byte)SfxId.UiError);
                return;
            }
            if (container != null) container.ServerMarkChanged();
        }

        [Rpc(SendTo.Server)]
        public void RequestDropRpc(ItemLocation from, ushort amount, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams)) return;
            ItemStack taken;
            if (from.kind == LocationKind.Container)
            {
                if (!TryAccess(from, out ContainerBase container) || !container.ServerTake(from.x, from.y, amount, out taken)) return;
                if (container is LootCrate) PoliceWatch.ReportTheft(player, container.transform.position);
            }
            else
            {
                structureDirty = true;
                bool worn = from.kind == LocationKind.Equipment;
                if (worn ? !model.TakeOff(from.slot, out taken) : !model.Take(from, amount, out taken))
                {
                    ServerFeedback(model.lastError, 2, (byte)SfxId.UiError);
                    return;
                }
            }
            WorldItem.ServerSpawn(taken, DropPoint());
            ServerFeedback(null, 0, (byte)SfxId.InventoryMove);
            if (from.kind == LocationKind.Equipment) ServerSpill();
        }

        [Rpc(SendTo.Server)]
        public void RequestTakeGroundRpc(GroundItemRef from, ItemLocation to, ushort amount, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams)) return;
            ContainerBase toContainer = null;
            if (to.kind == LocationKind.Container && !TryAccess(to, out toContainer)) return;
            GroundLoot loot = GroundLoot.instance;
            WorldItem dropped = from.isLoot ? null : from.ResolveItem();
            GroundLootEntry entry = default;
            bool reached = from.isLoot ? loot != null && loot.ServerReach(player, from.index, from.item, out entry) : dropped != null && dropped.ServerReach(player, from.item);
            if (!reached)
            {
                ServerFeedback("Esse item não está mais ao seu alcance.", 2, (byte)SfxId.UiError);
                return;
            }
            ItemStack stack = from.isLoot ? entry.stack : dropped.stack.Value;
            bool whole = amount == 0 || amount >= stack.amount;
            ItemStack moving = whole ? stack : stack.WithAmount(amount);
            int kept = stack.amount - moving.amount;
            if (toContainer != null && !Fits(toContainer, stack)) return;
            if (whole && from.isLoot) moving = GroundLoot.Lucky(player, stack);
            groundGrid.items.Clear();
            groundGrid.items.Add(new GridItem(0, 0, false, moving));
            structureDirty = true;
            if (!model.Move(ItemLocation.AtContainer(null, 0, 0), to, 0, groundGrid, toContainer != null ? toContainer.EnsureGrid() : null, true))
            {
                if (!string.IsNullOrEmpty(model.lastError)) ServerFeedback(model.lastError, 2, (byte)SfxId.UiError);
                return;
            }
            int left = groundGrid.Count(moving.item);
            int rest = left <= 0 ? kept : kept + Mathf.Max(0, stack.amount - kept - (moving.amount - left));
            if (from.isLoot) PoliceWatch.ReportTheft(player, entry.position);
            if (from.isLoot) loot.ServerLeave(from.index, rest);
            else dropped.ServerLeave(rest);
            if (toContainer != null) toContainer.ServerMarkChanged();
            if (!ServerFuseFeedback()) ServerFeedback(null, 0, (byte)SfxId.Pickup);
            ServerSpill();
        }

        [Rpc(SendTo.Server)]
        public void RequestUseRpc(ItemLocation at, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams)) return;
            if (at.kind == LocationKind.Container)
            {
                ServerFeedback("Pegue o item antes de usar.", 2, (byte)SfxId.UiError);
                return;
            }
            if (!model.TryGet(at, out ItemStack stack)) return;
            ItemDefinition definition = model.Definition(stack.item);
            if (definition == null) return;
            if (definition.isConsumable)
            {
                ServerBeginUse(at, stack.item, definition);
                return;
            }
            if (at.kind == LocationKind.Equipment || model.CanBeEquipped(definition))
            {
                structureDirty = true;
                if (model.ToggleEquip(at)) ServerFeedback(null, 0, (byte)SfxId.InventoryMove);
                else ServerFeedback(model.lastError, 2, (byte)SfxId.UiError);
                ServerSpill();
                return;
            }
            ServerFeedback("Não dá para usar " + ItemText.NameOf(definition) + ".", 2, (byte)SfxId.UiError);
        }

        [Rpc(SendTo.Server)]
        public void RequestSelectRpc(byte slot, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams)) return;
            ServerSelect(slot);
        }

        [Rpc(SendTo.Server)]
        public void RequestBindHotbarRpc(byte slot, ushort item, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams)) return;
            structureDirty = true;
            if (model.Bind(slot, item)) ServerFeedback(null, 0, (byte)SfxId.UiMove);
            else ServerFeedback(model.lastError, 2, (byte)SfxId.UiError);
        }

        [Rpc(SendTo.Server)]
        public void RequestCraftRpc(ushort recipeIndex, byte count, RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams)) return;
            CraftingDatabase crafting = Game.data != null ? Game.data.crafting : null;
            CraftingRecipe recipe = crafting != null ? crafting.Get(recipeIndex) : null;
            ItemDatabase database = Game.items;
            if (recipe == null || recipe.result == null || database == null) return;
            ushort result = database.IndexOf(recipe.result);
            if (result == 0) return;
            string name = ItemText.NameOf(recipe.result);
            if (!CraftingStation.IsReachable(recipe.station, player, CraftingStation.serverTolerance))
            {
                ServerFeedback("Chegue perto de " + CraftingStation.Article(recipe.station) + " " + CraftingStation.NameOf(recipe.station) + " para fabricar " + name + ".", 2, (byte)SfxId.UiError);
                return;
            }
            int times = Mathf.Clamp(count, 1, maxCraftBatch);
            if (ServerCook(recipe, recipeIndex, times)) return;
            int produced = Mathf.Max(1, recipe.amount);
            int crafted = 0;
            while (crafted < times && recipe.HasIngredients(model, database, 1))
            {
                if (!ConsumeIngredients(recipe, database, out float liters)) break;
                ServerAddOrDrop(new ItemStack(result, produced, FuelCan.Is(recipe.result) ? FuelCan.Used(recipe.result, liters) : 0));
                crafted++;
            }
            structureDirty = true;
            if (crafted == 0) ServerFeedback("Faltam materiais para " + name + ".", 2, (byte)SfxId.UiError);
            else ServerFeedback("Fabricou " + name + " x" + crafted * produced + ".", 1, (byte)CraftingStation.SoundOf(recipe.station));
        }

        [Rpc(SendTo.Server)]
        public void RequestReloadRpc(RpcParams rpcParams = default)
        {
            if (!ValidateSender(rpcParams)) return;
            ServerReload();
        }

        [Rpc(SendTo.Owner)]
        void SyncRpc(InventorySnapshot snapshot)
        {
            if (IsServer) return;
            model.Apply(snapshot);
            RecalculateStats();
            RaiseOwnerChanged();
        }

        [Rpc(SendTo.Owner)]
        void HeldDataRpc(ItemLocation location, ushort data)
        {
            if (IsServer) return;
            model.TrySetData(location, data);
            RaiseOwnerChanged();
        }

        [Rpc(SendTo.Owner)]
        void UseStateRpc(ushort item, float duration)
        {
            if (IsServer) return;
            useItem = item;
            useStart = Time.timeAsDouble;
            useEnd = useStart + duration;
        }

        [Rpc(SendTo.Owner)]
        void FeedbackRpc(FixedString128Bytes text, byte tone, byte sound)
        {
            ShowFeedback(text.ToString(), tone, sound);
        }

        [Rpc(SendTo.Everyone)]
        void UseDoneRpc(ushort item)
        {
            SfxId sound = UseSound(Game.items != null ? Game.items.Get(item) : null);
            if (IsOwner) Sfx.Play(sound, 0.85f);
            else Sfx.PlayAt(sound, transform.position + Vector3.up * 1.3f, 0.75f);
        }

        void ServerBeginUse(ItemLocation at, ushort item, ItemDefinition definition)
        {
            if (useItem != 0) return;
            float duration = Mathf.Max(0.1f, definition.useTime);
            useItem = item;
            useLocation = at;
            useStart = Time.timeAsDouble;
            useEnd = useStart + duration;
            if (!IsOwner) UseStateRpc(item, duration);
        }

        void ServerFinishUse()
        {
            ushort item = useItem;
            ItemLocation at = useLocation;
            ServerCancelUse();
            ItemDefinition definition = model.Definition(item);
            if (definition == null || (player != null && !player.isAlive)) return;
            bool consumed = ServerBite(definition, at, item) || model.TryGet(at, out ItemStack stack) && stack.item == item && model.Take(at, 1, out ItemStack eaten);
            if (!consumed) consumed = model.Remove(item, 1);
            if (!consumed) return;
            structureDirty = true;
            if (player != null && player.vitals != null) player.vitals.ServerConsume(definition);
            UseDoneRpc(item);
        }

        bool ConsumeIngredients(CraftingRecipe recipe, ItemDatabase database, out float liters)
        {
            liters = 0f;
            for (int i = 0; i < recipe.ingredients.Length; i++)
            {
                Ingredient ingredient = recipe.ingredients[i];
                if (ingredient == null || ingredient.item == null || ingredient.amount <= 0) continue;
                ushort index = database.IndexOf(ingredient.item);
                if (FuelCan.Is(ingredient.item))
                {
                    if (!FuelCan.ServerSpend(model, index, ingredient.amount, FuelCan.Is(recipe.result), out float spent)) return false;
                    liters += spent;
                }
                else if (!model.Remove(index, ingredient.amount)) return false;
            }
            return true;
        }

        bool ValidateSender(RpcParams rpcParams)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId) return false;
            return player == null || player.isAlive;
        }

        ItemStack StackAt(ItemLocation from, InventoryModel.Grid grid)
        {
            if (grid != null) return grid.TryGetAt(from.x, from.y, out GridItem item) ? item.stack : ItemStack.empty;
            return model.TryGet(from, out ItemStack stack) ? stack : ItemStack.empty;
        }

        bool Fits(ContainerBase container, ItemStack stack)
        {
            if (stack.isEmpty || container.Accepts(stack.definition)) return true;
            ServerFeedback(container.refusal, 2, (byte)SfxId.UiError);
            return false;
        }

        bool TryAccess(ItemLocation location, out ContainerBase container)
        {
            container = location.ResolveContainer();
            if (container == null || !container.IsSpawned) return false;
            if (container.ServerCanUse(player)) return true;
            ServerFeedback("Você está longe demais.", 2, (byte)SfxId.UiError);
            container = null;
            return false;
        }

        void ServerSpill()
        {
            List<ItemStack> spilled = model.spilled;
            int count = spilled.Count;
            if (count == 0) return;
            for (int i = 0; i < count; i++) WorldItem.ServerSpawn(spilled[i], DropPoint((i + 0.5f) / count * 120f - 60f, dropForward + (i % 3 - 1) * 0.3f));
            ServerFeedback(count == 1 ? "Sem espaço: " + ItemText.NameOf(spilled[0].item) + " caiu no chão." : "Sem espaço: " + count + " itens caíram no chão.", 2, (byte)SfxId.InventoryMove);
            spilled.Clear();
        }

        Vector3 DropPoint() => DropPoint(0f, dropForward);

        Vector3 DropPoint(float angle, float reach)
        {
            Vector3 feet = transform.position;
            Vector3 eye = player != null ? player.eyePosition : feet + Vector3.up * 1.6f;
            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
            forward = Quaternion.Euler(0f, angle, 0f) * forward.normalized;
            Vector2 jitter = UnityEngine.Random.insideUnitCircle * 0.25f;
            Vector3 target = feet + forward * reach + new Vector3(jitter.x, 0.6f, jitter.y);
            Vector3 delta = target - eye;
            float distance = delta.magnitude;
            if (distance > 0.01f && Physics.Raycast(eye, delta / distance, out RaycastHit hit, distance + 0.35f, Layers.groundMask, QueryTriggerInteraction.Ignore)) target = hit.point - delta / distance * 0.35f;
            return target;
        }

        void Resolve()
        {
            int version = model.version;
            int slot = heldSlot.Value;
            if (version == resolvedVersion && slot == resolvedSlot) return;
            resolvedVersion = version;
            resolvedSlot = slot;
            if (slot != 0 && model.TryResolveSlot(slot, cachedHeldLocation, out ItemLocation location, out ItemStack stack))
            {
                cachedHeldLocation = location;
                cachedHeldStack = stack;
                return;
            }
            cachedHeldLocation = ItemLocation.none;
            cachedHeldStack = ItemStack.empty;
        }

        bool IsRemoteView() => IsSpawned && !IsServer && !IsOwner;

        void OnHeldSlotChanged(byte previous, byte current)
        {
            if (IsServer) visualsDirty = true;
            if (IsOwner) RaiseOwnerChanged();
        }

        void FlushFull()
        {
            structureDirty = false;
            heldDataDirty = false;
            maskDataDirty = false;
            fuelDirtyAt = ItemLocation.none;
            if (heldSlot.Value != 0 && heldStack.isEmpty) heldSlot.Value = 0;
            flushedStructure = model.structureVersion;
            flushedVersion = model.version;
            UpdateVisuals();
            RecalculateStats();
            if (IsOwner)
            {
                RaiseOwnerChanged();
                return;
            }
            SyncRpc(model.ToSnapshot());
            changed?.Invoke();
        }

        void FlushData()
        {
            flushedVersion = model.version;
            bool heldOnly = heldDataDirty;
            bool maskOnly = maskDataDirty;
            ItemLocation fuelAt = fuelDirtyAt;
            bool fuelOnly = !fuelAt.isNone && model.TryGet(fuelAt, out _);
            heldDataDirty = false;
            maskDataDirty = false;
            fuelDirtyAt = ItemLocation.none;
            if (visualsDirty) UpdateVisuals();
            if (IsOwner)
            {
                RaiseOwnerChanged();
                return;
            }
            ItemLocation location = heldLocation;
            if (!heldOnly && !maskOnly && !fuelOnly || heldOnly && location.isNone) SyncRpc(model.ToSnapshot());
            else
            {
                if (heldOnly) HeldDataRpc(location, heldStack.data);
                if (maskOnly) MaskDataRpc(model.Equipped(EquipSlot.Mask).data);
                if (fuelOnly && model.TryGet(fuelAt, out ItemStack can)) HeldDataRpc(fuelAt, can.data);
            }
            changed?.Invoke();
        }

        void UpdateVisuals()
        {
            visualsDirty = false;
            EquipmentVisuals next = EquipmentVisuals.From(model, heldStack);
            if (!next.Equals(visuals.Value)) visuals.Value = next;
        }

        void RecalculateStats()
        {
            if (player != null && player.stats != null) player.stats.Recalculate(model);
        }

        void RaiseOwnerChanged()
        {
            changed?.Invoke();
            GameEvents.RaiseLocalInventoryChanged();
        }

        bool ServerFuseFeedback()
        {
            ItemStack fused = model.lastFused;
            ItemDefinition definition = fused.isEmpty ? null : Game.items.Get(fused.item);
            if (definition == null) return false;
            ServerFeedback(definition.displayName + " subiu para o nível " + ItemLevels.Level(definition, fused) + ".", 1, (byte)SfxId.ModMerge);
            return true;
        }

        void ServerFeedback(string text, byte tone, byte sound)
        {
            if ((string.IsNullOrEmpty(text) && sound == noSound) || !IsSpawned) return;
            if (IsOwner) ShowFeedback(text, tone, sound);
            else FeedbackRpc(ItemText.Fixed128(text), tone, sound);
        }

        static void ShowFeedback(string text, byte tone, byte sound)
        {
            if (!string.IsNullOrEmpty(text))
            {
                Color color = tone == 1 ? UiTheme.good : tone == 2 ? UiTheme.bad : UiTheme.text;
                InventoryScreen screen = Game.ui != null ? Game.ui.inventory : null;
                if (screen != null && screen.isOpen) screen.ShowNotice(text, color);
                else GameEvents.Notify(text, color);
            }
            if (sound != noSound) Sfx.Play((SfxId)sound, 0.7f);
        }

        static SfxId UseSound(ItemDefinition definition)
        {
            if (definition == null) return SfxId.Eat;
            if (definition.category == ItemCategory.Drink) return SfxId.Drink;
            return definition.category == ItemCategory.Medical ? SfxId.Bandage : Meals.BiteOf(definition);
        }

        void OwnerInput()
        {
            if (player != null && !player.isAlive) return;
            if (!GameInput.gameplayEnabled) return;
            for (int i = 0; i < GameInput.hotbarCount; i++)
            {
                if (!GameInput.HotbarPressed(i)) continue;
                SelectLocal(i + 1);
                break;
            }
            float scroll = GameInput.scroll;
            if (scroll != 0f && Time.unscaledTime - lastScrollTime >= scrollCooldown && CanScrollSelect())
            {
                lastScrollTime = Time.unscaledTime;
                int next = NextSlot(scroll < 0f ? 1 : -1);
                if (next > 0) SelectLocal(next);
            }
            if (!GameInput.dropPressed || BuildActive()) return;
            ItemStack held = heldStack;
            if (!held.isEmpty) RequestDropRpc(heldLocation, held.amount);
        }

        bool BuildActive() => player != null && player.buildTool != null && player.buildTool.isActive;

        void SelectLocal(int slot)
        {
            pendingSlot = slot;
            pendingTime = Time.unscaledTime;
            RequestSelectRpc((byte)slot);
        }

        bool CanScrollSelect()
        {
            if (BuildActive() || player != null && player.weapon != null && player.weapon.holdsWheel) return false;
            ItemDefinition held = heldItem;
            return held == null || held.category != ItemCategory.Placeable;
        }

        int NextSlot(int direction)
        {
            int current = Time.unscaledTime - pendingTime < 0.5f ? pendingSlot : heldSlot.Value;
            int positions = InventoryModel.hotbarSize + 1;
            for (int step = 1; step < positions; step++)
            {
                int candidate = ((current + step * direction) % positions + positions) % positions;
                if (candidate == 0 || candidate == current) continue;
                if (model.TryResolveSlot(candidate, ItemLocation.none, out ItemLocation location, out ItemStack stack)) return candidate;
            }
            return 0;
        }
    }
}
