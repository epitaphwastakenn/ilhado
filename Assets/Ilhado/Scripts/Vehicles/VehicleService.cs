using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        public const string canItem = "galao_gasolina";
        public const string kitItem = "kit_reparo";
        public const float canLiters = 20f;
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
            if (held.id == canItem) return fuel.Value < tankLiters - 1f;
            return held.id == kitItem && health.Value < maxHealth - 1f;
        }

        public static bool IsService(ItemDefinition item) => item != null && (item.id == canItem || item.id == kitItem);

        ItemDefinition ServiceItem(PlayerAgent player)
        {
            ItemDefinition held = HeldBy(player);
            if (Serves(held)) return held;
            if (!isRunnable || fuel.Value >= 1f || player == null || player.inventory == null || player.inventory.model == null || Game.items == null) return null;
            ItemDefinition can = Game.items.Find(canItem);
            return can != null && player.inventory.model.Count(Game.items.IndexOf(can)) > 0 ? can : null;
        }

        string ServicePrompt(PlayerAgent viewer)
        {
            ItemDefinition held = ServiceItem(viewer);
            if (held == null) return armament != null ? armament.LoadPrompt(viewer) : null;
            if (held.id == canItem) return "[E] Abastecer (" + Mathf.FloorToInt(fuel.Value) + " de " + Mathf.RoundToInt(tankLiters) + " L)";
            return "[E] Consertar (" + Mathf.RoundToInt(health01 * 100f) + "%)";
        }

        bool TryService(PlayerAgent viewer)
        {
            if (ServiceItem(viewer) == null) return armament != null && armament.TryLoad(viewer);
            ServiceRpc();
            return true;
        }

        [Rpc(SendTo.Server)]
        void ServiceRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !InReach(player, boardRange)) return;
            ItemDefinition held = ServiceItem(player);
            if (held == null || !player.inventory.ServerConsume(Game.items.IndexOf(held), 1)) return;
            bool pour = held.id == canItem;
            if (pour) ServerFill(canLiters);
            else ServerRepair(maxHealth * kitShare);
            ServiceFxRpc(player.eyePosition, pour);
            Tell(player, pour ? "Tanque: " + Mathf.RoundToInt(fuel.Value) + " de " + Mathf.RoundToInt(tankLiters) + " L" : displayName + ": " + Mathf.RoundToInt(health01 * 100f) + "% inteiro", UiTheme.good);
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
