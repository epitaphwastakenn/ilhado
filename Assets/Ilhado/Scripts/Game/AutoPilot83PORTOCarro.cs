using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6VEIC
    {
        public static IEnumerator CityDrive(AutoPilot pilot, PlayerAgent player, string kind, List<Vector3> path, float height)
        {
            Coroutine pedals = pilot.StartCoroutine(Pedals());
            Vector3 way = path[1] - path[0];
            Vehicle vehicle = VehicleSystem.instance.Spawn(kind, path[0] + Vector3.up * height, Quaternion.LookRotation(way), Swatch.ClothBlue);
            vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
            yield return new WaitForSeconds(1.5f);
            yield return Board(pilot, player, vehicle);
            var ride = new Ride();
            var places = new StringBuilder();
            yield return Cruise(pilot, player, (VehicleCar)vehicle, path, 170f, ride, places);
            Vector3 left = path[path.Count - 1] - vehicle.transform.position;
            left.y = 0f;
            Check(pilot, kind + " pela cidade", left.magnitude < 20f && ride.flips == 0 && ride.stuck < 2f, Tell(ride) + ", falta " + left.magnitude.ToString("F0") + " m, vida " + vehicle.health.Value.ToString("F0") + "/" + vehicle.maxHealth.ToString("F0") + places);
            move = Vector2.zero;
            yield return new WaitForSeconds(0.6f);
            vehicle.Interact(player);
            yield return new WaitForSeconds(0.8f);
            if (player.seat.isSeated) GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.8f);
            vehicle.NetworkObject.Despawn(true);
            pilot.StopCoroutine(pedals);
            GameInput.simulatedMove = Vector2.zero;
        }
    }
}
