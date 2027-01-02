using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        public const string canItem = FuelCan.smallId;
        public const string kitItem = "kit_reparo";
        public const float kitShare = 0.3f;

        public VehicleTrunk trunk;

        static ItemDefinition HeldBy(PlayerAgent player)
        {
            if (player == null || player.inventory == null || Game.items == null) return null;
            ItemStack held = player.inventory.heldStack;
            return held.isEmpty ? null : Game.items.Get(held.item);
        }

        bool Serves(ItemDefinition held)
        {
            if (held == null || !isRunnable) return false;
            return held.id == kitItem && health.Value < maxHealth - 1f;
        }

        public static bool IsService(ItemDefinition item) => item != null && (item.id == kitItem || FuelCan.Is(item));

        bool TakesFuel(PlayerAgent player)
        {
            PlayerInventory inventory = player != null ? player.inventory : null;
            if (inventory == null || inventory.model == null || !isRunnable || tankLiters <= 0f) return false;
            if (inventory.fuelJob == FuelJob.Vehicle) return true;
            if (fuel.Value >= tankLiters - 1f) return false;
            ItemStack held = inventory.heldStack;
            if (FuelCan.Is(held)) return inventory.TryFuelCan(true, out _, out _);
            return fuel.Value < 1f && !Serves(HeldBy(player)) && FuelCan.TryBest(inventory.model, true, out _, out _);
        }

        protected string ServicePrompt(PlayerAgent viewer)
        {
            if (TakesFuel(viewer)) return (viewer.inventory.isFueling ? "[E] Parar de abastecer (" : "[E] Abastecer (") + FuelCan.Whole(fuel.Value) + " de " + Mathf.RoundToInt(tankLiters) + " L)";
            if (!Serves(HeldBy(viewer))) return armament != null ? armament.LoadPrompt(viewer) : null;
            return "[E] Consertar (" + Mathf.RoundToInt(health01 * 100f) + "%)";
        }

        protected bool TryService(PlayerAgent viewer)
        {
            if (TakesFuel(viewer))
            {
                viewer.inventory.AskFuel(FuelJob.Vehicle, this, default);
                return true;
            }
            if (!Serves(HeldBy(viewer))) return armament != null && armament.TryLoad(viewer);
            ServiceRpc();
            return true;
        }

        [Rpc(SendTo.Server)]
        void ServiceRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !ServerInReach(player)) return;
            ItemDefinition held = HeldBy(player);
            if (!Serves(held) || !player.inventory.ServerConsume(Game.items.IndexOf(held), 1)) return;
            ServerRepair(maxHealth * kitShare);
            ServiceFxRpc(player.eyePosition, false);
            Tell(player, displayName + ": " + Mathf.RoundToInt(health01 * 100f) + "% inteiro", UiTheme.good);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        public void ServiceFxRpc(Vector3 from, bool pour)
        {
            Vector3 point = NearestPoint(from);
            Sfx.PlayAt(pour ? SfxId.FuelPour : SfxId.WrenchFix, point, 0.8f, Random.Range(0.96f, 1.04f));
            if (!pour && CombatLibrary.canRender) ShotFx.Impact(ShotSurface.Metal, point, (from - point).normalized, 14f, null, false);
        }

        public InventorySave ServerCaptureStorage() => trunk != null ? trunk.ServerCapture() : null;

        public void ServerRestoreStorage(InventorySave save)
        {
            if (trunk != null && save != null) trunk.ServerRestore(save);
        }
    }
}
