using UnityEngine;

namespace Ilhado
{
    public class FuelPump : MonoBehaviour, IInteractable
    {
        public const float reach = 7f;

        string prompt;
        Vehicle shown;
        int shownLiters = -1;

        public static Vehicle Nearest(Vector3 position)
        {
            Vehicle best = null;
            float limit = reach;
            for (int i = 0; i < Vehicle.all.Count; i++)
            {
                Vehicle vehicle = Vehicle.all[i];
                if (vehicle == null || !vehicle.isRunnable || vehicle.tankLiters <= 0f) continue;
                float distance = Vector3.Distance(vehicle.NearestPoint(position), position);
                if (distance >= limit) continue;
                limit = distance;
                best = vehicle;
            }
            return best;
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            Vehicle vehicle = Nearest(transform.position);
            if (vehicle == null) return "Bomba de gasolina: traga um veículo para perto";
            int liters = Mathf.FloorToInt(vehicle.fuel.Value);
            if (vehicle == shown && liters == shownLiters) return prompt;
            shown = vehicle;
            shownLiters = liters;
            string amount = liters + " de " + Mathf.RoundToInt(vehicle.tankLiters) + " L";
            prompt = vehicle.fuel.Value >= vehicle.tankLiters - 0.5f ? vehicle.displayName + ": tanque cheio" : "[E] Abastecer " + vehicle.displayName + " (" + amount + ")";
            return prompt;
        }

        public bool CanInteract(PlayerAgent viewer) => VehicleSystem.instance != null && VehicleSystem.instance.IsSpawned;

        public void Interact(PlayerAgent viewer)
        {
            Vehicle vehicle = Nearest(transform.position);
            if (vehicle == null)
            {
                GameEvents.Notify("Pare um veículo perto da bomba para abastecer.", UiTheme.accent);
                return;
            }
            if (vehicle.fuel.Value < vehicle.tankLiters - 0.5f) VehicleSystem.instance.RequestFuelRpc(transform.position, vehicle.NetworkObjectId);
        }
    }
}
