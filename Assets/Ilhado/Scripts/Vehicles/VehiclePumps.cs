using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleSystem
    {
        const float litersPerSecond = 5f;
        const float hoseLength = 8.5f;

        struct Pouring
        {
            public Vehicle vehicle;
            public Vector3 pump;
            public float soundTimer;
        }

        readonly List<Pouring> pourings = new List<Pouring>();

        [Rpc(SendTo.Server)]
        public void RequestFuelRpc(Vector3 pump, ulong vehicleId, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (!ServerPumpAt(player, pump)) return;
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(vehicleId, out NetworkObject found) || !found.TryGetComponent(out Vehicle vehicle)) return;
            if (!vehicle.isRunnable || Vector3.Distance(vehicle.NearestPoint(pump), pump) > FuelPump.reach + 1f) return;
            for (int i = 0; i < pourings.Count; i++)
            {
                if (pourings[i].vehicle == vehicle) return;
            }
            pourings.Add(new Pouring { vehicle = vehicle, pump = pump });
        }

        public static bool ServerPumpAt(PlayerAgent player, Vector3 pump)
        {
            if (player == null || !player.isAlive || Game.pois == null || (player.eyePosition - pump).sqrMagnitude > 25f || !InteractSight.ServerReaches(player, pump + Vector3.up * 0.6f, 0.9f)) return false;
            IReadOnlyList<Vector3> pumps = Game.pois.fuelPumps;
            for (int i = 0; i < pumps.Count; i++)
            {
                if ((pumps[i] - pump).sqrMagnitude < 1f) return true;
            }
            return false;
        }

        void TickPumps(float step)
        {
            for (int i = pourings.Count - 1; i >= 0; i--)
            {
                Pouring pouring = pourings[i];
                Vehicle vehicle = pouring.vehicle;
                bool full = vehicle == null || !vehicle.isRunnable || vehicle.fuel.Value >= vehicle.tankLiters - 0.01f;
                if (full || vehicle.speed > 1.2f || Vector3.Distance(vehicle.NearestPoint(pouring.pump), pouring.pump) > hoseLength)
                {
                    pourings.RemoveAt(i);
                    continue;
                }
                vehicle.ServerFill(litersPerSecond * step);
                pouring.soundTimer -= step;
                if (pouring.soundTimer <= 0f)
                {
                    pouring.soundTimer = 1.6f;
                    vehicle.ServiceFxRpc(pouring.pump, true);
                }
                pourings[i] = pouring;
            }
        }
    }
}
