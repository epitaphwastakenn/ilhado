using UnityEngine;

namespace Ilhado
{
    public class BoatWinch : MonoBehaviour, IInteractable
    {
        public VehicleBoat boat;

        public string GetPrompt(PlayerAgent viewer) => boat != null && boat.hasNet ? boat.NetPrompt() : null;

        public bool CanInteract(PlayerAgent viewer) => boat != null && boat.isRunnable && boat.IsAllowed(viewer);

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) boat.NetRpc(!boat.netDown.Value);
        }
    }
}
