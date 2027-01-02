using UnityEngine;

namespace Ilhado
{
    public class BoatBunk : MonoBehaviour, IInteractable
    {
        public VehicleBoat boat;

        public string GetPrompt(PlayerAgent viewer) => boat != null ? boat.BunkPrompt(viewer) : null;

        public bool CanInteract(PlayerAgent viewer) => boat != null && boat.BunkOpen(viewer);

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) boat.BunkRpc();
        }
    }
}
