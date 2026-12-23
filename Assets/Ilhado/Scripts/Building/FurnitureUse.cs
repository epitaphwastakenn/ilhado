using UnityEngine;

namespace Ilhado
{
    public class FurnitureUse : MonoBehaviour, IInteractable
    {
        public string sitPrompt = "[E] Sentar";
        public string takenPrompt = "Ocupado";
        public string drawPrompt = "[E] Fechar a cortina";
        public string gatherPrompt = "[E] Abrir a cortina";

        Furniture furniture;

        void Awake()
        {
            furniture = GetComponent<Furniture>();
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (viewer == null || furniture == null || !furniture.isUsable) return null;
            if (furniture.seats.Length > 0)
            {
                int free = furniture.FreeSeat(viewer.eyePosition);
                return free < 0 ? takenPrompt : furniture.IsWalledOff(free, viewer.transform.position) ? null : sitPrompt;
            }
            if (furniture.opens) return furniture.gathered.Value ? drawPrompt : gatherPrompt;
            return furniture.isClock ? furniture.timeText : null;
        }

        public bool CanInteract(PlayerAgent viewer)
        {
            if (viewer == null || !viewer.isAlive || furniture == null || !furniture.isUsable) return false;
            if (furniture.opens) return true;
            if (furniture.seats.Length == 0 || viewer.seat == null || viewer.seat.isBusy) return false;
            int free = furniture.FreeSeat(viewer.eyePosition);
            return free >= 0 && !furniture.IsWalledOff(free, viewer.transform.position);
        }

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer)) return;
            if (furniture.opens) furniture.AskOpening();
            else viewer.seat.AskSit(furniture);
        }
    }
}
