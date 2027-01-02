using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class Trader : NetworkBehaviour, IInteractable
    {
        public const string coinId = "coin";

        public string shopId;
        public float tradeRange = 6.5f;
        public float sellRatio = 0.4f;
        public int maxQuantity = 20;
        public float lookRange = 9f;
        public Transform visual;
        public CharacterModel model;
        public NetworkVariable<FixedString32Bytes> syncedShopId = new NetworkVariable<FixedString32Bytes>();

        string prompt = "[E] Negociar";
        Transform lookTarget;
        float lookYaw;
        float scanTimer;
        float fidgetTimer = 4f;
        float idleSeed;
        bool watched;

        public ShopCatalog catalog { get; private set; }
        public string traderName => catalog != null && !string.IsNullOrEmpty(catalog.traderName) ? catalog.traderName : "Mercador";
        public string greeting => catalog != null && !string.IsNullOrEmpty(catalog.greeting) ? catalog.greeting : "Dá uma olhada, tem de tudo!";
        public float sellPercent => sellRatio * 100f;

        public event System.Action<bool, string> traded;

        void Awake()
        {
            if (model == null) model = GetComponentInChildren<CharacterModel>(true);
            if (visual == null && model != null) visual = model.transform;
            idleSeed = Random.Range(0f, 100f);
        }

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                if (string.IsNullOrEmpty(shopId) && Game.world != null && Game.world.map != null) shopId = Game.world.map.shopId;
                var id = new FixedString32Bytes();
                id.CopyFromTruncated(shopId ?? string.Empty);
                syncedShopId.Value = id;
            }
            syncedShopId.OnValueChanged += OnShopChanged;
            Resolve();
        }

        public override void OnNetworkDespawn()
        {
            syncedShopId.OnValueChanged -= OnShopChanged;
        }

        void OnShopChanged(FixedString32Bytes previous, FixedString32Bytes current)
        {
            Resolve();
        }

        void Resolve()
        {
            string id = syncedShopId.Value.ToString();
            if (string.IsNullOrEmpty(id)) id = shopId;
            else shopId = id;
            catalog = Game.data != null && !string.IsNullOrEmpty(id) ? Game.data.FindShop(id) : null;
            prompt = "[E] Negociar com " + traderName;
            DressUp();
        }

        void DressUp()
        {
            if (model == null || catalog == null) return;
            model.ApplyProfile(catalog.traderProfile.Sanitized());
            if (catalog.traderOutfit != null)
            {
                for (int i = 0; i < catalog.traderOutfit.Length; i++)
                {
                    ItemDefinition item = catalog.traderOutfit[i];
                    if (item != null && item.isClothing) model.SetClothing(ItemRules.SlotFor(item.clothingSlot), item);
                }
            }
            model.SetHeldItem(catalog.traderHeldItem);
        }

        public string GetPrompt(PlayerAgent viewer) => catalog != null ? prompt : traderName + " (fechado)";

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && catalog != null && IsSpawned;

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer) || Game.ui == null) return;
            Game.ui.OpenTrader(this);
            Sfx.Play(SfxId.UiOpen);
        }

        public int BuyPrice(int entryIndex, int quantity) => catalog != null ? catalog.BuyPrice(entryIndex, quantity) : 0;

        public int PriceFor(PlayerAgent customer, int entryIndex, int quantity)
        {
            int full = BuyPrice(entryIndex, quantity);
            int discount = customer != null ? Reputation.Discount(customer.reputation.Value) : 0;
            if (discount <= 0 || full <= 0) return full;
            ShopEntry entry = catalog.Get(entryIndex);
            if (entry.item.category == ItemCategory.Material) return full;
            long units = (long)entry.amount * quantity;
            int price = (int)(((long)full * (100 - discount) + 99) / 100);
            int resale = Mathf.FloorToInt(SellPrice(entry.item, units > int.MaxValue ? int.MaxValue : (int)units) * MafiaRules.SellFactor(customer));
            return Mathf.Clamp(price, Mathf.Min(resale, full), full);
        }

        public bool CanSell(ItemDefinition item) => catalog != null && item != null && catalog.Buys(item);

        public int SellPrice(ItemDefinition item, int amount) => catalog != null ? catalog.SellValue(item, amount, sellRatio) : 0;

        public bool InRange(PlayerAgent player)
        {
            if (player == null) return false;
            float range = tradeRange + 1.5f;
            return (player.transform.position - transform.position).sqrMagnitude <= range * range;
        }

        [Rpc(SendTo.Server)]
        public void RequestBuyRpc(int entryIndex, int quantity, RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            PlayerAgent player = Customer(sender);
            if (player == null) return;
            ItemDatabase items = Game.items;
            ShopEntry entry = catalog.Get(entryIndex);
            if (entry == null || items == null)
            {
                Reply(sender, 0, "Esse item não está à venda.");
                return;
            }
            ushort coin = items.IndexOf(coinId);
            ushort item = items.IndexOf(entry.item);
            if (coin == 0 || item == 0)
            {
                Reply(sender, 0, "Esse item não está à venda.");
                return;
            }
            int count = Mathf.Clamp(quantity, 1, Mathf.Max(1, maxQuantity));
            int price = PriceFor(player, entryIndex, count);
            PlayerInventory inventory = player.inventory;
            int owned = inventory.ServerCount(coin);
            if (owned < price)
            {
                Reply(sender, 0, "Moedas insuficientes: custa " + price + ", você tem " + owned + ".");
                return;
            }
            if (price > 0 && !inventory.ServerConsume(coin, price))
            {
                Reply(sender, 0, "Não deu para pagar agora.");
                return;
            }
            long units = (long)entry.amount * count;
            bool dropped = Give(player, item, entry.item, units > 100000L ? 100000 : (int)units);
            string text = "Comprou " + units + "x " + entry.item.displayName + " por " + price + " moedas.";
            if (dropped) text += " Sem espaço: parte caiu no chão.";
            Reply(sender, 1, text);
            if (price < catalog.BuyPrice(entryIndex, count)) Reputation.ServerTempt(player);
        }

        [Rpc(SendTo.Server)]
        public void RequestSellRpc(ItemLocation at, RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            PlayerAgent player = Customer(sender);
            if (player == null) return;
            PlayerInventory inventory = player.inventory;
            ItemDatabase items = Game.items;
            if (items == null || inventory.model == null) return;
            if (at.kind != LocationKind.Page || !inventory.model.TryGet(at, out ItemStack stack) || stack.isEmpty)
            {
                Reply(sender, 0, "Não tem nada para vender aí.");
                return;
            }
            ItemDefinition definition = items.Get(stack.item);
            if (definition == null || !catalog.Buys(definition))
            {
                Reply(sender, 0, traderName + " não compra isso.");
                return;
            }
            int value = SellOffer(player, definition, stack);
            ushort coin = items.IndexOf(coinId);
            ItemDefinition coinDefinition = items.Get(coin);
            if (value <= 0 || coinDefinition == null)
            {
                Reply(sender, 0, "Isso não vale nada aqui.");
                return;
            }
            if (!inventory.ServerTake(at, stack.amount, out ItemStack sold))
            {
                Reply(sender, 0, "Não deu para vender agora.");
                return;
            }
            bool dropped = Give(player, coin, coinDefinition, value);
            string text = "Vendeu " + sold.amount + "x " + definition.displayName + " por " + value + " moedas.";
            if (dropped) text += " Sem espaço: moedas no chão.";
            Reply(sender, 2, text);
        }

        public int SellOffer(PlayerAgent customer, ItemDefinition definition, ItemStack stack)
        {
            if (definition == null || catalog == null) return 0;
            float value = catalog.SellValue(definition, stack.amount * ItemLevels.Copies(definition, stack), sellRatio) * ChargeLeft(definition, stack) + Attachments.ValueOf(definition, stack.extra) * sellRatio;
            return Mathf.FloorToInt(value * MafiaRules.SellFactor(customer) + 0.001f);
        }

        static float ChargeLeft(ItemDefinition definition, ItemStack stack)
        {
            if (Meals.Shares(definition)) return Meals.Left01(definition, stack);
            WeaponDefinition weapon = definition.weapon;
            return weapon != null && weapon.action == WeaponAction.Beam ? Mathf.Clamp01(stack.data / (float)Mathf.Max(1, weapon.magazineSize)) : GasMask.Worth(definition, stack) * Obsidian.Worth(definition, stack) * FuelCan.Worth(definition, stack) * OverCrystal.Worth(definition, stack);
        }

        PlayerAgent Customer(ulong clientId)
        {
            PlayerAgent player = Game.FindPlayer(clientId);
            if (player == null || !player.isAlive || player.inventory == null) return null;
            if (catalog == null)
            {
                Reply(clientId, 0, traderName + " está fechado.");
                return null;
            }
            if (InRange(player) && InteractSight.ServerReaches(player, this)) return player;
            Reply(clientId, 0, "Chegue mais perto de " + traderName + " para negociar.");
            return null;
        }

        public static bool Give(PlayerAgent player, ushort item, ItemDefinition definition, int units)
        {
            int stackSize = Mathf.Max(1, definition.maxStack);
            int data = definition.weapon != null && definition.weapon.isGun ? definition.weapon.magazineSize : 0;
            Vector3 dropPoint = player.transform.position + player.transform.forward * 0.7f + Vector3.up * 0.4f;
            bool dropped = false;
            while (units > 0)
            {
                int chunk = Mathf.Min(units, stackSize);
                units -= chunk;
                var stack = new ItemStack(item, chunk, data);
                int left = player.inventory != null && player.isAlive ? player.inventory.ServerAdd(stack) : chunk;
                if (left <= 0) continue;
                dropped = true;
                WorldItem.ServerSpawn(stack.WithAmount(left), dropPoint);
            }
            return dropped;
        }

        void Reply(ulong clientId, byte result, string text)
        {
            var message = new FixedString128Bytes();
            message.CopyFromTruncated(text);
            TradeResultRpc(result, message, RpcTarget.Single(clientId, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void TradeResultRpc(byte result, FixedString128Bytes message, RpcParams rpcParams)
        {
            string text = message.ToString();
            bool success = result != 0;
            GameEvents.Notify(text, success ? UiTheme.good : UiTheme.bad);
            Sfx.Play(result == 2 ? SfxId.Coin : success ? SfxId.Buy : SfxId.UiError);
            if (success && model != null && watched) model.PlayAction(AvatarAction.Use);
            traded?.Invoke(success, text);
        }

        void Update()
        {
            if (model == null || visual == null) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            scanTimer -= dt;
            if (scanTimer <= 0f)
            {
                scanTimer = 0.4f;
                Scan();
            }
            if (!watched) return;
            float goal = Mathf.Sin(Time.time * 0.25f + idleSeed) * 25f;
            if (lookTarget != null)
            {
                Vector3 local = transform.InverseTransformPoint(lookTarget.position);
                goal = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -80f, 80f);
            }
            lookYaw = Mathf.LerpAngle(lookYaw, goal, 1f - Mathf.Exp(-3f * dt));
            visual.localRotation = Quaternion.Euler(0f, lookYaw, 0f);
            model.Follow(Vector3.zero, false, false);
            fidgetTimer -= dt;
            if (fidgetTimer > 0f) return;
            fidgetTimer = Random.Range(6f, 12f);
            model.PlayAction(AvatarAction.Use);
        }

        void Scan()
        {
            PlayerAgent local = Game.localPlayer;
            watched = local != null && (local.transform.position - transform.position).sqrMagnitude < 3600f;
            lookTarget = null;
            if (!watched) return;
            float best = lookRange * lookRange;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                float sqr = (player.transform.position - transform.position).sqrMagnitude;
                if (sqr >= best) continue;
                best = sqr;
                lookTarget = player.transform;
            }
        }
    }
}
