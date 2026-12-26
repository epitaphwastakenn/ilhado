using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6VEIC
    {
        public static void CastleHour(float phase)
        {
            if (Game.world == null) return;
            float wanted = phase < 1f ? Game.world.dayLength.Value * phase : Game.world.dayLength.Value + Game.world.nightLength.Value * (phase - 1f);
            Game.world.cycleAnchor.Value += Game.world.cycleTime - wanted;
        }

        static IEnumerator Pedals()
        {
            while (true)
            {
                GameInput.simulatedMove = move;
                GameInput.simulatedRise = brake;
                yield return null;
            }
        }

        public static IEnumerator BridgeDrive(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            Coroutine pedals = pilot.StartCoroutine(Pedals());
            for (int way = 0; way < 2; way++)
            {
                float side = way == 0 ? 1f : -1f;
                var path = new List<Vector3>();
                for (float z = 62f; z >= -74f; z -= 4f)
                {
                    Vector3 point = stand.World(new Vector3(-1.1f, 0f, z * side));
                    path.Add(new Vector3(point.x, 0f, point.z));
                }
                Vector3 start = stand.World(new Vector3(-1.1f, 0.5f, 66f * side));
                Vehicle vehicle = VehicleSystem.instance.Spawn("jipe", start, Quaternion.Euler(0f, stand.yaw + (side > 0f ? 180f : 0f), 0f), Swatch.ClothBlue);
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                yield return new WaitForSeconds(1.5f);
                yield return Board(pilot, player, vehicle);
                var ride = new Ride();
                var places = new StringBuilder();
                yield return Cruise(pilot, player, (VehicleCar)vehicle, path, 60f, ride, places);
                Vector3 local = stand.Local(vehicle.transform.position);
                Check(pilot, "carro na ponte " + (way == 0 ? "norte a sul" : "sul a norte"), local.z * side < -54f && ride.flips == 0, Tell(ride) + $", parou em ({local.x:0.0}, {local.y:0.0}, {local.z:0.0})" + places);
                move = Vector2.zero;
                yield return new WaitForSeconds(0.6f);
                vehicle.Interact(player);
                yield return new WaitForSeconds(0.8f);
                if (player.seat.isSeated) GameInput.SimulatePress(GameButton.Interact);
                yield return new WaitForSeconds(0.8f);
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            pilot.StopCoroutine(pedals);
            GameInput.simulatedMove = Vector2.zero;
        }
    }
}
