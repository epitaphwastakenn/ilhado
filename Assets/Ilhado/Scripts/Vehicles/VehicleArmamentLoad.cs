using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleArmament
    {
        public static bool IsAmmo(ItemDefinition item)
        {
            if (item == null || VehicleSystem.instance == null) return false;
            Vehicle[] prefabs = VehicleSystem.instance.prefabs;
            for (int i = 0; i < prefabs.Length; i++)
            {
                VehicleArmament arms = prefabs[i] != null ? prefabs[i].armament : null;
                for (int k = 0; arms != null && k < arms.stations.Length; k++)
                {
                    if (arms.stations[k].ammo == item.id) return true;
                }
            }
            return false;
        }

        bool Serves(PlayerAgent player) => vehicle.isRunnable && (player.seat != null && player.seat.isSeated && player.seat.vehicle == vehicle || vehicle.InReach(player, Vehicle.boardRange) && vehicle.IsAllowed(player));

        int Loadable(PlayerAgent player)
        {
            if (player == null || !vehicle.IsAllowed(player) || player.inventory == null || player.inventory.model == null || Game.items == null || !vehicle.isRunnable) return -1;
            for (int i = 0; i < stations.Length; i++)
            {
                if (rounds.Value[i] >= stations[i].capacity) continue;
                ushort item = AmmoIndex(stations[i]);
                if (item != 0 && player.inventory.model.Count(item) > 0) return i;
            }
            return -1;
        }

        public string LoadPrompt(PlayerAgent viewer)
        {
            int station = Loadable(viewer);
            return station < 0 ? null : "[E] Carregar " + AmmoName(stations[station]) + " (" + rounds.Value[station] + " de " + stations[station].capacity + ")";
        }

        public bool TryLoad(PlayerAgent viewer)
        {
            if (Loadable(viewer) < 0) return false;
            LoadRpc();
            return true;
        }

        [Rpc(SendTo.Server)]
        void LoadRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !Serves(player) || !(player.seat != null && player.seat.vehicle == vehicle) && !vehicle.ServerInReach(player)) return;
            int total = 0;
            string name = null;
            for (int i = 0; i < stations.Length; i++)
            {
                VehicleRounds held = rounds.Value;
                ushort item = AmmoIndex(stations[i]);
                int amount = item == 0 ? 0 : Mathf.Min(stations[i].capacity - held[i], player.inventory.model.Count(item));
                if (amount <= 0 || !player.inventory.ServerConsume(item, amount)) continue;
                held[i] = held[i] + amount;
                rounds.Value = held;
                total += amount;
                name = AmmoName(stations[i]) + ": " + held[i] + " de " + stations[i].capacity;
            }
            if (Game.chat == null) return;
            if (total == 0)
            {
                VehicleStation wanted = WantsAmmo(player);
                if (wanted != null) Game.chat.ServerNotify(player.OwnerClientId, "Você não tem " + AmmoName(wanted) + ". Procure em bases militares e na Zona Morta.", UiTheme.bad);
                return;
            }
            LoadedRpc(vehicle.NearestPoint(player.eyePosition));
            Game.chat.ServerNotify(player.OwnerClientId, name, UiTheme.good);
        }

        VehicleStation WantsAmmo(PlayerAgent player)
        {
            if (player.seat == null || player.seat.vehicle != vehicle) return null;
            int station = FirstStation(player.seat.index);
            return station >= 0 && rounds.Value[station] < stations[station].capacity ? stations[station] : null;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void LoadedRpc(Vector3 point)
        {
            Sfx.PlayAt(SfxId.RocketLoad, point, 0.9f, Random.Range(0.72f, 0.8f));
        }

        public void ServerFresh(int seed)
        {
            if (!IsServer || VehicleSystem.Roll(seed, 4) >= freshChance) return;
            VehicleRounds held = rounds.Value;
            for (int i = 0; i < stations.Length; i++) held[i] = Mathf.Max(1, Mathf.RoundToInt(stations[i].capacity * Mathf.Lerp(0.08f, 0.25f, VehicleSystem.Roll(seed, 5 + i))));
            rounds.Value = held;
        }

        public void ServerFill()
        {
            if (!IsServer) return;
            VehicleRounds held = rounds.Value;
            for (int i = 0; i < stations.Length; i++) held[i] = stations[i].capacity;
            rounds.Value = held;
        }

        public int[] ServerCapture()
        {
            var saved = new int[stations.Length];
            for (int i = 0; i < saved.Length; i++) saved[i] = rounds.Value[i];
            return saved;
        }

        public void ServerRestore(int[] saved)
        {
            if (!IsServer || saved == null) return;
            VehicleRounds held = rounds.Value;
            for (int i = 0; i < stations.Length && i < saved.Length; i++) held[i] = Mathf.Clamp(saved[i], 0, stations[i].capacity);
            rounds.Value = held;
        }
    }
}
