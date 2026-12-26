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

        static bool FillsCan(PlayerAgent viewer, Vehicle vehicle, out ItemStack can)
        {
            can = ItemStack.empty;
            PlayerInventory inventory = viewer != null ? viewer.inventory : null;
            if (inventory == null || inventory.model == null) return false;
            return (inventory.isFillingCan || vehicle == null || FuelCan.Is(inventory.heldStack)) && inventory.TryFuelCan(false, out _, out can);
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            Vehicle vehicle = Nearest(transform.position);
            if (FillsCan(viewer, vehicle, out ItemStack can)) return (viewer.inventory.isFillingCan ? "[E] Parar de encher (" : "[E] Encher o galão (") + FuelCan.Amount(can.definition, can) + ")";
            if (vehicle == null) return viewer != null && viewer.inventory != null && FuelCan.Is(viewer.inventory.heldStack) ? "Galão cheio" : "Bomba de gasolina: traga um veículo ou um galão";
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
            if (FillsCan(viewer, vehicle, out _))
            {
                viewer.inventory.AskFuel(FuelJob.Pump, null, transform.position);
                return;
            }
            if (vehicle == null)
            {
                GameEvents.Notify("Pare um veículo perto da bomba ou traga um galão para encher.", UiTheme.accent);
                return;
            }
            if (vehicle.fuel.Value < vehicle.tankLiters - 0.5f) VehicleSystem.instance.RequestFuelRpc(transform.position, vehicle.NetworkObjectId);
        }
    }
}
